using NGI.Common.Enums;
using NGI.Common.Resources;
using NGI.Core.Models;
using NGI.Core.ViewModels;
using NGI.Core.WebInterfaces;
using NGI.Web.Filters;
using OpenPop.Pop3;
using PagedList;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace NGI.Web.Controllers
{
    [LoginCheck]
    public class WebMailController : BaseController
    {
        private readonly IWebMail _mailDB;
        private readonly IServiceAudit _auditDB;
        private readonly IAccount _accountDB;
        private readonly IAddressBook _addressDB;
        private readonly IWebMailManager _webMailManagerDB;

        public WebMailController(IWebMail mailDB, IServiceAudit auditDB, IAccount accountDB, IAddressBook addressDB, IWebMailManager webMailManagerDB)
        {
            _mailDB = mailDB;
            _auditDB = auditDB;
            _accountDB = accountDB;
            _addressDB = addressDB;
            _webMailManagerDB = webMailManagerDB;
        }

        [DynamicAjaxOnly]
        [CheckAuth]
        public ActionResult Index()
        {
            //쿠키값 확인후 풀화면(0)/분할화면(1) 면 해당 _mailViewState 처리 기본값 풀화면
            HttpCookie cookie = Request.Cookies["_mailViewState"];
            if (cookie != null)
            {
                cookie.Expires = DateTime.Now.AddDays(10);
            }
            else
            {
                cookie = new HttpCookie("_mailViewState")
                {
                    Value = "0",
                    Expires = DateTime.Now.AddDays(10)
                };
            }
            Response.Cookies.Add(cookie);

            //직원별로 메일함이 구성되어 있지 않은 경우 생성
            var chkBox = _mailDB.CheckMailBox(_accountID);
            if (chkBox < 1)
            {
                var toDay = DateTime.Now;
                var account = _accountDB.GetAccountByCode(_accountID);
                ServiceAudit audit = new ServiceAudit
                {
                    AccountID = _accountID,
                    Name = account.AccountName,
                    WhenDate = toDay,
                    WhereString = "/WebMail/CreateMailBox",
                    DirectObject = (int)ServiceDirectObject.웹메일,
                    Act = (int)ServiceAct.생성,
                    LogLevel = 2,
                    IPAddress = GetUserIP()
                };
                _auditDB.AddServiceAudit(audit);

                _mailDB.CreateMailBoxByAccountID(_accountID, true);
            }

            //직원의 받은메일함 ID 얻기
            var firstBoxID = _mailDB.GetReceiveBoxIDByAccountID(_accountID);
            ViewBag.FirstBoxID = firstBoxID;
            var firstMailID = _mailDB.GetFirstMailIDFromByMailBoxID(firstBoxID);
            ViewBag.FirstMailID = firstMailID;

            //직원의 메일계정 여부 얻기
            bool checkMailAccount = _mailDB.CheckAccountMail(_accountID);
            ViewBag.CheckMailAccount = checkMailAccount;
            return View();
        }
        [AjaxOnly]
        public ActionResult MailBoxList()
        {
            //고정메일함 : 중요메일함, 안읽은 메일함, 태그처리 메일 카운트 가져가기
            var userTags = _mailDB.GetMailTagsByAccountID(_accountID);
            ViewBag.Tags = userTags;
            int priorityCount = _mailDB.GetPriorityCountByAccountID(_accountID);
            ViewBag.PriorityCount = priorityCount;
            int notReadCount = _mailDB.GetNotReadCountByAccountID(_accountID);
            ViewBag.NotReadCount = notReadCount;
            var boxes = _mailDB.GetMailBoxesByAccountID(_accountID);
            return View(boxes);
        }

        [AjaxOnly]
        public ActionResult MailMemoryGageView()
        {
            int lc = _mailDB.GetLimitedCapacity(_accountID);
            //설정된 값이 없으면 1GB 기본
            long maxStorage = 1000000000;//1GB
            if (lc > 0)
            {
                maxStorage = lc * maxStorage;
            }
            long useStorage = UseMailStorage();
            ViewBag.MaxStorage = maxStorage;
            ViewBag.UseStorage = useStorage;
            return View();
        }

        [AjaxOnly]
        public ActionResult MailList(int? page, int? pageCount, int? boxID, string boxType, string searchStr, bool? detailSearch, bool? searchAttachment, string sendName, string receiveName)
        {
            if (detailSearch == null) { detailSearch = false; }
            if (searchAttachment == null) { searchAttachment = false; }

            if (boxType == "config")
            {
                return RedirectToAction("MailConfig", "WebMail");
            }

            if (((bool)detailSearch && boxType != "config" && (!string.IsNullOrEmpty(searchStr) || !string.IsNullOrEmpty(sendName) || !string.IsNullOrEmpty(receiveName))) || (!string.IsNullOrEmpty(searchStr) && boxType != "config"))
            {
                return RedirectToAction("MailSearchList", "WebMail", new { page, pageCount, boxID, boxType, searchStr, detailSearch, searchAttachment, sendName, receiveName });
            }

            if (page == null || page == 0) { page = 1; }
            ViewBag.Page = page;
            ViewBag.PageCount = pageCount;
            ViewBag.BoxID = boxID;
            ViewBag.BoxType = boxType;
            //boxType
            //중요메일함 : important, 안읽은메일함 : notRead, 상단받은메일함 : receive1, 태그 : tag / mailBox_tag_tag.ID, 하단받은메일함 : receive2, 
            // 사용자받은메일함 : childBox / mailBox_receive_item.ID, 그외메일함 : mailBox / mailBox_mailBox_item.ID, 웹메일 설정 : config / mailBox_config

            //메일이동 => 메일함들 리스트 가져가기, 보낸메일함/임시보관함은 메일이동 불가
            //스팸메일함인지 체크
            var boxes = _mailDB.GetMailBoxesByAccountID(_accountID);
            ViewBag.MailBoxes = boxes;
            bool CheckSpamBox = _mailDB.CheckSpamMailBox(boxID, _accountID);
            ViewBag.CheckSpamBox = CheckSpamBox;
            bool CheckMoveBox = _mailDB.CheckMoveMailBox(boxID, _accountID);
            ViewBag.CheckMoveBox = CheckMoveBox;
            bool CheckWeasteBox = _mailDB.CheckWeasteMailBox(boxID, _accountID);
            ViewBag.CheckWeasteBox = CheckWeasteBox;

            if (boxType == "tag")
            {
                ViewBag.CheckSpamBox = false;
                ViewBag.CheckMoveBox = false;
            }

            var mails = _mailDB.GetMailsByBoxType(boxType, boxID, _accountID);
            mails = mails.OrderByDescending(m => m.SendDate);
            int totalCount = mails.Count();
            ViewBag.totalCount = totalCount;
            int pageSize = (pageCount ?? 10); // (pageCount ?? 10);
            int pageNumber = (page ?? 1);
            int maxPage = (totalCount / pageSize) + (totalCount % pageSize > 0 ? 1 : 0);
            ViewBag.MaxPage = maxPage;

            return View(mails.ToPagedList(pageNumber, pageSize));
        }

        [AjaxOnly]
        public ActionResult MailSearchList(int? page, int? pageCount, int? boxID, string boxType, string searchStr, bool? detailSearch, bool? searchAttachment, string sendName, string receiveName)
        {
            if (page == null || page == 0) { page = 1; }
            ViewBag.Page = page;
            ViewBag.PageCount = pageCount;
            ViewBag.BoxID = boxID;
            ViewBag.BoxType = boxType;
            ViewBag.SearchStr = searchStr;
            ViewBag.DetailSearch = detailSearch;
            ViewBag.SearchAttachment = searchAttachment;
            ViewBag.SendName = sendName;
            ViewBag.ReceiveName = receiveName;
            //boxType
            //중요메일함 : important, 안읽은메일함 : notRead, 상단받은메일함 : receive1, 태그 : tag / mailBox_tag_tag.ID, 하단받은메일함 : receive2, 
            // 사용자받은메일함 : childBox / mailBox_receive_item.ID, 그외메일함 : mailBox / mailBox_mailBox_item.ID, 웹메일 설정 : config / mailBox_config

            //메일이동 => 메일함들 리스트 가져가기, 보낸메일함/임시보관함은 메일이동 불가
            //스팸메일함인지 체크
            var boxes = _mailDB.GetMailBoxesByAccountID(_accountID);
            ViewBag.MailBoxes = boxes;
            bool CheckSpamBox = _mailDB.CheckSpamMailBox(boxID, _accountID);
            ViewBag.CheckSpamBox = CheckSpamBox;
            bool CheckMoveBox = _mailDB.CheckMoveMailBox(boxID, _accountID);
            ViewBag.CheckMoveBox = CheckMoveBox;
            bool CheckWeasteBox = _mailDB.CheckWeasteMailBox(boxID, _accountID);
            ViewBag.CheckWeasteBox = CheckWeasteBox;


            if (boxType == "tag")
            {
                ViewBag.CheckSpamBox = false;
                ViewBag.CheckMoveBox = false;
            }

            var mails = _mailDB.GetMailsByBoxType(boxType, boxID, _accountID);
            mails = mails.OrderByDescending(m => m.SendDate);

            if (!string.IsNullOrEmpty(searchStr))
            {
                if ((bool)detailSearch && (bool)searchAttachment)
                {
                    mails = mails.Where(m => m.Title.Contains(searchStr) || m.TextContent.Contains(searchStr) || m.Content.Contains(searchStr) || m.WebMailAttachment.Where(p => p.FileName.Contains(searchStr)).Any());
                }
                else
                {
                    mails = mails.Where(m => m.Title.Contains(searchStr) || m.TextContent.Contains(searchStr) || m.Content.Contains(searchStr));
                }
            }

            if ((bool)detailSearch)
            {
                if (!string.IsNullOrEmpty(sendName) && !string.IsNullOrEmpty(receiveName))
                {
                    mails = mails.Where(m => m.SendName.Contains(sendName) || m.Sends.Contains(sendName) || m.Receives.Contains(receiveName));
                }
                else if (!string.IsNullOrEmpty(sendName))
                {
                    mails = mails.Where(m => m.SendName.Contains(sendName) || m.Sends.Contains(sendName));
                }
                else if (!string.IsNullOrEmpty(receiveName))
                {
                    mails = mails.Where(m => m.Receives.Contains(receiveName));
                }
            }

            int totalCount = mails.Count();
            ViewBag.totalCount = totalCount;
            int pageSize = (pageCount ?? 10); // (pageCount ?? 10);
            int pageNumber = (page ?? 1);
            int maxPage = (totalCount / pageSize) + (totalCount % pageSize > 0 ? 1 : 0);
            ViewBag.MaxPage = maxPage;

            return View(mails.ToPagedList(pageNumber, pageSize));
        }

        [AjaxOnly]
        public ActionResult MailConfig()
        {
            return View();
        }

        #region 답장/전달/임시보관메일수정 저장 및 메일보내기관련
        [AjaxOnly]
        [HttpPost]
        public void RemoveMailAttachment(long fileID)
        {
            var file = _mailDB.GetWebMailAttachmentByCode(fileID);
            string mailFilePath = Server.MapPath(file.FilePath);
            bool existFile = System.IO.File.Exists(mailFilePath);
            if (existFile)
            {
                System.IO.File.Delete(mailFilePath);
            }

            var mailID = file.MailID;
            _mailDB.DeleteWebMailAttachment(file);

            var mail = _mailDB.GetWebMailByCode(mailID);
            mail.MailSize = mail.WebMailAttachment.Sum(m => m.FileSize);
            _mailDB.EditWebMail(mail);
        }

        [AjaxOnly]
        public ActionResult ReCreateWebMail(long mailID, string sendType)
        {
            //sendType : fw, re, temp
            int sendBoxID = _mailDB.GetSendMailBoxID(_accountID);
            var account = _accountDB.GetAccountByCode(_accountID);

            int capacityLimitPerCase = _webMailManagerDB.GetCapacityLimitPerCaseByCompanyCode();
            ViewBag.CapacityLimitPerCase = capacityLimitPerCase;

            var oriMail = _mailDB.GetWebMailByCode(mailID);
            ViewBag.SendType = sendType;
            if (sendType != "temp")
            {
                ViewBag.OriMail = oriMail;
                WebMail mail = new WebMail
                {
                    MailBoxID = sendBoxID,
                    Sends = account.Email,
                    SendName = account.AccountName,
                    MailPriority = 0,
                    IsBodyHtml = true,
                    IsSaveTemporary = false,
                    IsReceive = false,
                    IsWaste = false,
                    IsDelete = false,
                    IsOpen = true,
                    MailSize = 0
                };
                return View(mail);
            }

            return View(oriMail);
        }

        [ValidateInput(false)]
        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuditTrail(AuditLevel = 1, Act = (int)ServiceAct.생성, DirectObject = (int)ServiceDirectObject.웹메일)]
        public ActionResult ReCreateWebMail(WebMail mail, bool isTempMail, string[] mailArrays_receive, string[] mailArrays_cc, string[] mailArrays_bcc, string exceptAttachs, string sendType, long oriMailID)
        {
            if (ModelState.IsValid)
            {
                var toDay = DateTime.Now;
                mail.SendDate = toDay;
                mail.ReceiveDate = toDay;
                mail.MailID = toDay.ToString("yyyyMMdd HHmmss") + "_" + _accountID;
                //보내는 메일 => 서버오류시 => 임시보관함으로 변경, 임시보관메일 => 임시보관함
                if (isTempMail)
                {
                    int tempBoxID = _mailDB.GetTempMailBoxID(_accountID);
                    mail.MailBoxID = tempBoxID;
                }
                else
                {
                    int sendBoxID = _mailDB.GetSendMailBoxID(_accountID);
                    mail.MailBoxID = sendBoxID;
                }

                if (string.IsNullOrEmpty(mail.Title))
                {
                    mail.Title = _Language.Get("제목없음");
                }

                if (string.IsNullOrEmpty(mail.Content))
                {
                    mail.Content = "";
                }
                else
                {
                    mail.TextContent = Regex.Replace(mail.Content, @"<[^>]*>", string.Empty);
                    mail.TextContent = mail.TextContent.Replace("\n", "");
                    mail.TextContent = mail.TextContent.Replace("\r", "");
                    mail.TextContent = mail.TextContent.Replace("\t", " ");
                }

                if (mailArrays_receive == null)
                {
                    mail.Receives = "";
                }
                else
                {
                    mail.Receives = string.Join("/", mailArrays_receive);
                }


                if (mailArrays_cc == null)
                {
                    mail.CCs = "";
                }
                else
                {
                    mail.CCs = string.Join("/", mailArrays_cc);
                }

                if (mailArrays_bcc == null)
                {
                    mail.Bccs = "";
                }
                else
                {
                    mail.Bccs = string.Join("/", mailArrays_bcc);
                }

                switch (sendType)
                {
                    case "temp":
                        _mailDB.EditWebMail(mail);
                        break;
                    case "re":
                        _mailDB.AddWebMail(mail);
                        break;
                    case "fw":
                        _mailDB.AddWebMailWithFile(mail, oriMailID, _accountID);
                        MoveAttachmentFiles(oriMailID, mail.ID);
                        break;
                }

                string s = "checkFileUploader(" + mail.ID + ");";
                return JavaScript(s);
            }

            int capacityLimitPerCase = _webMailManagerDB.GetCapacityLimitPerCaseByCompanyCode();
            ViewBag.CapacityLimitPerCase = capacityLimitPerCase;

            ViewBag.SendType = sendType;
            if (sendType != "temp")
            {
                var oriMail = _mailDB.GetWebMailByCode(oriMailID);
                ViewBag.OriMail = oriMail;

            }
            return View(mail);
        }

        private void MoveAttachmentFiles(long oriMailID, long newMailID)
        {
            var oriFiles = _mailDB.GetWebMailAttachmentsByMailCode(oriMailID);
            if (oriFiles.Count() > 0)
            {
                try
                {
                    var boardStr = "/WebMail/WebMail_" + _accountID + "/Mail_" + newMailID;
                    var folderPath = Server.MapPath("~/UploadResource" + boardStr);

                    bool exists_SubFolder = Directory.Exists(folderPath);
                    if (!exists_SubFolder)
                    {
                        Directory.CreateDirectory(folderPath);
                    }

                    foreach (var file in oriFiles)
                    {
                        string fileName = file.FileName;
                        var filePath = Server.MapPath("~/UploadResource" + boardStr + "/" + fileName);
                        bool existFile = System.IO.File.Exists(filePath);
                        if (!existFile)
                        {
                            var oldFilePath = Server.MapPath("~" + file.FilePath);
                            bool oldExistFile = System.IO.File.Exists(oldFilePath);
                            if (oldExistFile)
                            {
                                System.IO.File.Copy(oldFilePath, filePath);
                            }
                        }
                    }
                }
                catch
                {
                }
            }
        }
        #endregion

        #region 웹메일저장 및 최초 메일보내기관련
        [AjaxOnly]
        [HttpPost]
        public string GetAddressID(string emailAddress)
        {
            string result = "0";
            if (!string.IsNullOrEmpty(emailAddress))
            {
                int chkID = 0;
                chkID = _accountDB.GetAccountIDByEmailAddress(emailAddress);
                if (chkID == 0)
                {
                    chkID = _addressDB.GetAddressEBookIDByEmailAddress(emailAddress);

                    if (chkID == 0)
                    {
                        chkID = _addressDB.GetAddressSBookIDByEmailAddress(emailAddress);
                        if (chkID != 0)
                        {
                            result = "2," + chkID;
                        }
                    }
                    else
                    {
                        result = "1," + chkID;
                    }
                }
                else
                {
                    result = "0," + chkID;
                }


            }
            return result;
        }

        [AjaxOnly]
        [HttpPost]
        public string GetEmailAddressByIDs(int flag, int[] idKey)
        {
            string result = "";
            string[] resultArr = new string[idKey.Length];
            //flag 0/1/2 조직도/개인주소록/공유주소록
            switch (flag)
            {
                case 0:
                    for (int i = 0; i < idKey.Length; i++)
                    {
                        int id = idKey[i];
                        var account = _accountDB.GetAccountByCode(id);
                        resultArr[i] = account.Email + "/" + account.AccountName;
                    }
                    result = string.Join(",", resultArr);
                    break;
                case 1:
                    for (int i = 0; i < idKey.Length; i++)
                    {
                        int id = idKey[i];
                        var addEBook = _addressDB.GetAddressEBookByCode(id);
                        if (!string.IsNullOrEmpty(addEBook.Email))
                        {
                            resultArr[i] = addEBook.Email + "/" + addEBook.Name;
                        }
                        else
                        {
                            resultArr[i] = "";
                        }
                    }
                    result = string.Join(",", resultArr);
                    break;
                case 2:
                    for (int i = 0; i < idKey.Length; i++)
                    {
                        int id = idKey[i];
                        var addSBook = _addressDB.GetAddressSBookByCode(id);
                        if (!string.IsNullOrEmpty(addSBook.Email))
                        {
                            resultArr[i] = addSBook.Email + "/" + addSBook.Name;
                        }
                        else
                        {
                            resultArr[i] = "";
                        }
                    }
                    result = string.Join(",", resultArr);
                    break;
            }

            return result;
        }


        [AjaxOnly]
        public ActionResult CreateWebMail()
        {
            int sendBoxID = _mailDB.GetSendMailBoxID(_accountID);
            var account = _accountDB.GetAccountByCode(_accountID);
            WebMail mail = new WebMail
            {
                MailBoxID = sendBoxID,
                Sends = account.Email,
                SendName = account.AccountName,
                MailPriority = 0,
                IsBodyHtml = true,
                IsSaveTemporary = false,
                IsReceive = false,
                IsWaste = false,
                IsDelete = false,
                IsOpen = true,
                MailSize = 0
            };

            int capacityLimitPerCase = _webMailManagerDB.GetCapacityLimitPerCaseByCompanyCode();
            ViewBag.CapacityLimitPerCase = capacityLimitPerCase;
            return View(mail);
        }
        [ValidateInput(false)]
        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuditTrail(AuditLevel = 1, Act = (int)ServiceAct.생성, DirectObject = (int)ServiceDirectObject.웹메일)]
        public ActionResult CreateWebMail(WebMail mail, bool isTempMail, string[] mailArrays_receive, string[] mailArrays_cc, string[] mailArrays_bcc)
        {
            if (ModelState.IsValid)
            {
                var toDay = DateTime.Now;
                mail.SendDate = toDay;
                mail.ReceiveDate = toDay;
                mail.MailID = toDay.ToString("yyyyMMdd HHmmss") + "_" + _accountID;
                //보내는 메일 => 서버오류시 => 임시보관함으로 변경, 임시보관메일 => 임시보관함
                if (isTempMail)
                {
                    int tempBoxID = _mailDB.GetTempMailBoxID(_accountID);
                    mail.MailBoxID = tempBoxID;
                }

                if (string.IsNullOrEmpty(mail.Title))
                {
                    mail.Title = _Language.Get("제목없음");
                }

                if (string.IsNullOrEmpty(mail.Content))
                {
                    mail.Content = "";
                }
                else
                {
                    mail.TextContent = Regex.Replace(mail.Content, @"<[^>]*>", string.Empty);
                    mail.TextContent = mail.TextContent.Replace("\n", "");
                    mail.TextContent = mail.TextContent.Replace("\r", "");
                    mail.TextContent = mail.TextContent.Replace("\t", " ");
                }

                if (mailArrays_receive == null)
                {
                    mail.Receives = "";
                }
                else
                {
                    mail.Receives = string.Join("/", mailArrays_receive);
                }

                if (mailArrays_cc == null)
                {
                    mail.CCs = "";
                }
                else
                {
                    mail.CCs = string.Join("/", mailArrays_cc);
                }

                if (mailArrays_bcc == null)
                {
                    mail.Bccs = "";
                }
                else
                {
                    mail.Bccs = string.Join("/", mailArrays_bcc);
                }

                _mailDB.AddWebMail(mail);

                string s = "checkFileUploader(" + mail.ID + ");";
                return JavaScript(s);
            }

            return View(mail);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 1, Act = (int)ServiceAct.시행, DirectObject = (int)ServiceDirectObject.웹메일)]
        public async Task<ActionResult> SendWebMail(long mailID)
        {
            //메일사이즈 첨부파일 계산해서 입력
            //임시보관함 메일인 경우 메일송부 안하고 패스
            //메일 보내기 실패한 경우 => 임시보관함으로 변경처리
            var mail = _mailDB.GetWebMailByCode(mailID);
            //의심상황 : 비동기 처리로 인한 오류현상?
            int accountID = mail.WebMailBox.AccountID;

            if (mail.WebMailAttachment.Count() > 0)
            {
                mail.MailSize = mail.WebMailAttachment.Sum(m => m.FileSize);
                _mailDB.EditWebMail(mail);
            }

            int mailState = 0;//정상 보내는 메일:0, 임시보관함 메일 : 1, 메일보내다가 에러 : 2 
            int tempBoxID = _mailDB.GetTempMailBoxID(accountID);
            if (mail.MailBoxID == tempBoxID)
            {
                mailState = 1;//정상 보내는 메일:0, 임시보관함 메일 : 1, 메일보내다가 에러 : 2 
            }
            else
            {
                string returnRecieves = mail.Receives;
                string returnCCs = mail.CCs;
                string returnBCCs = mail.Bccs;
                string returnContent = mail.Content;
                try
                {
                    var message = new MailMessage();
                    var mailRecieves = mail.Receives;
                    var receiveAllArrs = mailRecieves.Split('/');
                    string[] reRecieves = new string[receiveAllArrs.Length];
                    int i = 0;
                    foreach (var receiveAllArr in receiveAllArrs)
                    {
                        var reArr = receiveAllArr.Split(',');
                        if (reArr[0] == "0")
                        {
                            message.To.Add(new MailAddress(reArr[4], reArr[3]));
                            reRecieves[i] = reArr[3] + "<" + reArr[4] + ">";
                        }
                        else
                        {
                            message.To.Add(new MailAddress(reArr[1]));
                            reRecieves[i] = "<" + reArr[1] + ">";
                        }
                        i = i + 1;
                    }

                    if (!string.IsNullOrEmpty(mail.CCs))
                    {
                        var mailCCs = mail.CCs;
                        var ccAllArrs = mailCCs.Split('/');
                        string[] reCCs = new string[ccAllArrs.Length];
                        i = 0;
                        foreach (var ccAllArr in ccAllArrs)
                        {
                            var reArr = ccAllArr.Split(',');
                            if (reArr[0] == "0")
                            {
                                message.CC.Add(new MailAddress(reArr[4], reArr[3]));
                                reCCs[i] = reArr[3] + "<" + reArr[4] + ">";
                            }
                            else
                            {
                                message.CC.Add(new MailAddress(reArr[1]));
                                reCCs[i] = "<" + reArr[1] + ">";
                            }
                            i = i + 1;
                        }
                        mail.CCs = string.Join(",", reCCs);
                    }

                    if (!string.IsNullOrEmpty(mail.Bccs))
                    {
                        var mailBCCs = mail.Bccs;
                        var bccAllArrs = mailBCCs.Split('/');
                        string[] reBCCs = new string[bccAllArrs.Length];
                        i = 0;
                        foreach (var bccAllArr in bccAllArrs)
                        {
                            var reArr = bccAllArr.Split(',');
                            if (reArr[0] == "0")
                            {
                                message.Bcc.Add(new MailAddress(reArr[4], reArr[3]));
                                reBCCs[i] = reArr[3] + "|" + reArr[4];
                            }
                            else
                            {
                                message.Bcc.Add(new MailAddress(reArr[1]));
                                reBCCs[i] = reArr[1];
                            }
                            i = i + 1;
                        }
                        mail.Bccs = string.Join(",", reBCCs);
                    }

                    mail.Receives = string.Join(",", reRecieves);
                    _mailDB.EditWebMail(mail);

                    //메일 보내기 시도
                    message.From = new MailAddress(mail.Sends, mail.SendName);
                    message.Subject = mail.Title;

                    //대용량 파일이 있는 경우 대용량 링크 본문표시
                    var files = _mailDB.GetWebMailAttachmentsByMailCode(mail.ID);
                    if (files.Count() > 0)
                    {
                        if (files.Where(m => m.IsBigData).Any())
                        {
                            var smallFiles = files.Where(m => !m.IsBigData).ToList();
                            foreach (var file in smallFiles)
                            {
                                string path = Server.MapPath("~" + file.FilePath);

                                Attachment at = new Attachment(path);
                                message.Attachments.Add(at);
                            }

                            files = files.Where(m => m.IsBigData).ToList();

                            string body = "{0} {1}";

                            string html = "<div style='padding-bottom: 18px; padding-top: 14px; border-bottom: 1px solid #eee;margin-bottom:15px;'><div style='padding: 0 5px 0 5px;'><div style=height: 30px; line-height: 1; font-size: 12px;><span style='font-weight: bold; font-size: 12px;'>&#128317;" + _Language.Get("대용량 첨부파일") + "(" + files.Count() + ")</span></div></div><div style='padding-top:'>";

                            var urlBuilder = new UriBuilder(Request.Url.AbsoluteUri)
                            {
                                Path = Request.ApplicationPath,
                                Query = null,
                                Fragment = null
                            };
                            string url = urlBuilder.ToString();

                            foreach (var file in files)
                            {

                                int counter = 0;
                                decimal number = (decimal)file.FileSize;
                                while (Math.Round(number / 1024) >= 1)
                                {
                                    number = number / 1024;
                                    counter++;
                                }

                                var imgUrl = url + "Content/Images/board/zip2.png";
                                var downloadUrl = url + "WebMailAttachment/DownloadZipFile?longID=" + file.ID;

                                string[] suffixes = { "Bytes", "KB", "MB", "GB", "TB", "PB" };
                                string fileSize = string.Format("{0:n1} {1}", number, suffixes[counter]);

                                html += "<div style='width: 207px; height: 62px; border: 1px solid #d1d1d1; padding: 8px 6px 8px 8px; float: left; margin: 5px; background: #fff; line-height: 1;'><table style='width:100%;height:100%; border-collapse: collapse; border-spacing: 0;'><tr><td rowspan='2' scope='col' width='53px' style=' text-align: left; line-height: 1;'> <img src='" + imgUrl + "' style=' width: 45px; height: 45px; vertical-align: middle' /></td><td scope='col' width='*' style=' text-align: left; vertical-align: bottom; font-size: 12px; padding: 4px 0; max-width: 0; overflow: hidden; text-overflow: ellipsis; white-space: nowrap;'>" + file.FileName + "</td><td rowspan='2' scope='col' width='30px'> <a target='_blank' href='" + downloadUrl + "'><button type='button' style=' width: 30px; height: 30px; border: 1px solid transparent; color: #bdbec3; font-size: 20px; background: transparent; cursor: pointer;'>&#11123;</button></a></td></tr><tr><td style=' text-align: left; vertical-align: top; font-size: 12px; padding: 4px 0; max-width: 0; overflow: hidden; text-overflow: ellipsis; white-space: nowrap;'> <span style='font-size: 11px; color: #808080;'>" + fileSize + "</span></td></tr></table></div>";

                            }

                            html += "<div style='clear:both; height:0; overflow:hidden;'></div></div></div>";

                            message.Body = string.Format(body, html, mail.Content);
                            mail.Content = message.Body;
                            _mailDB.EditWebMail(mail);
                        }
                        else
                        {
                            foreach (var file in files)
                            {
                                string path = Server.MapPath("~" + file.FilePath);

                                Attachment at = new Attachment(path);
                                message.Attachments.Add(at);
                            }
                            message.Body = mail.Content;
                        }

                    }
                    else
                    {
                        message.Body = mail.Content;
                    }

                    //서명사용인 경우, 사용하는 서명이 존재하는 경우 메일하단에 추가
                    var ac = _mailDB.GetAccountMailByAccountID(accountID);
                    string signStr = "";
                    if (ac.IsSign)
                    {
                        var sign = ac.AccountMailSign.Where(m => m.UseSign).FirstOrDefault();
                        if (sign != null)
                        {
                            signStr = sign.SignContent;
                            message.Body = message.Body + "<br/><br/><br/>" + signStr;
                            mail.Content = message.Body;
                        }
                    }

                    message.IsBodyHtml = true;
                    if (mail.MailPriority == 2)
                    {
                        message.Priority = MailPriority.High;
                    }
                    message.SubjectEncoding = System.Text.Encoding.UTF8;
                    message.BodyEncoding = System.Text.Encoding.UTF8;
                    message.Headers.Add("Message-Id",mail.MailID);

                    using (var smtp = new SmtpClient())
                    {
                        var cmt = _webMailManagerDB.GetCompanyMailTypeByCompanyCode();
                        string emailAccount = ac.Account.Email;
                        if (!cmt.AccountType)
                        {
                            var arr = emailAccount.Split('@');
                            emailAccount = arr[0];
                        }
                        var credential = new NetworkCredential
                        {
                            UserName = emailAccount,  // replace with valid value
                            Password = ac.Password  // replace with valid value
                        };

                        smtp.Credentials = credential;
                        smtp.Host = cmt.SMTPDomain;
                        smtp.Port = cmt.SendPort;
                        smtp.EnableSsl = cmt.IsSSL;
                        smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                        await smtp.SendMailAsync(message);
                    }

                    mailState = 0;//정상 보내는 메일:0, 임시보관함 메일 : 1, 메일보내다가 에러 : 2 

                    int sendBoxID = _mailDB.GetSendMailBoxID(accountID);
                    mail.MailBoxID = sendBoxID;

                    var toDay = DateTime.Now;
                    mail.SendDate = toDay;
                    mail.ReceiveDate = toDay;

                    _mailDB.EditWebMail(mail);

                }
                catch (Exception e)
                {
                    mailState = 2;//정상 보내는 메일:0, 임시보관함 메일 : 1, 메일보내다가 에러 : 2 

                    mail.Receives = returnRecieves;
                    mail.CCs = returnCCs;
                    mail.Bccs = returnBCCs;
                    mail.Content = returnContent;

                    //메일 보내기 실패시 임시보관함으로 변경, 로그기록 남기기
                    ViewBag.MailError = e.Message;
                    ServiceAuditDetail sd = new ServiceAuditDetail
                    {
                        ServiceAuditID = _auditDB.GetMaxIDByAccountCode(accountID),
                        Detail = e.Message,
                        SaveType = 5
                    };
                    _auditDB.AddServiceAuditDetail(sd);

                    mail.MailBoxID = tempBoxID;
                    _mailDB.EditWebMail(mail);
                }
            }

            ViewBag.MailState = mailState;

            return View(mail);
        }

        [AjaxOnly]
        [HttpPost]
        public JsonResult GetWebMailAddress(string phrase)
        {
            List<EmailAddressVM> results = new List<EmailAddressVM>();
            if (!string.IsNullOrEmpty(phrase))
            {
                var addressEs = _addressDB.GetAddressEbooksByGroupCode(0, _accountID);
                addressEs = addressEs.Where(m => !string.IsNullOrEmpty(m.Email));
                if (!string.IsNullOrEmpty(phrase))
                {
                    addressEs = addressEs.Where(m => m.Name.Contains(phrase) || m.Email.Contains(phrase));
                }
                results.AddRange(from addressE in addressEs.ToList()
                                 select new EmailAddressVM
                                 {
                                     AddressType = 1,
                                     ID = addressE.ID,
                                     Name = addressE.Name,
                                     Email = addressE.Email,
                                     Company = addressE.CompanyName
                                 });

                var addressSs = _addressDB.GetAddressSbooksByGroupCode(0);
                addressSs = addressSs.Where(m => !string.IsNullOrEmpty(m.Email));
                if (!string.IsNullOrEmpty(phrase))
                {
                    addressSs = addressSs.Where(m => m.Name.Contains(phrase) || m.Email.Contains(phrase));
                }
                results.AddRange(from addressS in addressSs.ToList()
                                 select new EmailAddressVM
                                 {
                                     AddressType = 2,
                                     ID = addressS.ID,
                                     Name = addressS.Name,
                                     Email = addressS.Email,
                                     Company = addressS.CompanyName
                                 });

                var accounts = _accountDB.GetAccountQueryableUseAll();
                accounts = accounts.Where(m => !string.IsNullOrEmpty(m.Email) && m.AccountGroup.IsAdmin == false);
                if (!string.IsNullOrEmpty(phrase))
                {
                    accounts = accounts.Where(m => m.AccountName.Contains(phrase) || m.Email.Contains(phrase));
                }
                results.AddRange(from account in accounts.ToList()
                                 select new EmailAddressVM
                                 {
                                     AddressType = 0,
                                     ID = account.ID,
                                     Name = account.AccountName,
                                     Email = account.Email,
                                     Company = _Language.Get("본사")
                                 });
            }

            return Json(results, JsonRequestBehavior.AllowGet);
        }

        [ValidateInput(false)]
        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.생성, DirectObject = (int)ServiceDirectObject.웹메일)]
        public ActionResult SaveTemporary(string saveTemporaryTitle, string saveTemporaryContents)
        {
            try
            {
                var toDay = DateTime.Now;
                int tempBoxID = _mailDB.GetTempMailBoxID(_accountID);
                WebMail mail = new WebMail
                {
                    MailBoxID = tempBoxID,
                    MailID = toDay.ToString("yyyyMMdd HHmmss") + "_" + _accountID,
                    Sends = "",
                    SendName = "",
                    Receives = "",
                    CCs = "",
                    Bccs = "",
                    Title = saveTemporaryTitle,
                    MailPriority = 0,
                    IsBodyHtml = true,
                    Content = saveTemporaryContents,
                    TextContent = "",
                    IsSaveTemporary = true,
                    IsReceive = false,
                    IsWaste = false,
                    IsDelete = false,
                    IsOpen = true,
                    SendDate = toDay,
                    ReceiveDate = toDay,
                    MailSize = 0
                };

                _mailDB.AddWebMailSaveTemporary(mail, true, _accountID);
            }
            catch
            {
                return JavaScript("alert(" + _Language.Get("양식저장중에 에러가 발생하였습니다") + ")");
            }

            return JavaScript("alert(" + _Language.Get("양식이 저장되었습니다") + ")");
        }
        #endregion

        #region 메일받기 수동
        [AjaxOnly]
        [HttpPost]
        public string ReceiveMail(int callInt)
        {
            string result = "fail?" + _Language.Get("메일계정 정보 또는 암호를 확인하세요");
            var ac = _mailDB.GetAccountMailByAccountID(_accountID);
            if (ac != null)
            {
                //설정된 값이 없으면 1GB 기본 : 실제 디렉토리 용량 비교
                long maxStorage = 1073741824;//1GB > 메일첨부파일용량 + UseMailStorage 면 메일수령불가
                if (ac.LimitedCapacity > 0)
                {
                    maxStorage = ac.LimitedCapacity * maxStorage;
                }
                long useStorage = UseMailStorage();
                //CompanyMailType 값으로 메일 받기
                var cmt = _webMailManagerDB.GetCompanyMailTypeByCompanyCode();
                try
                {
                    using (Pop3Client client = new Pop3Client())
                    {
                        client.Connect(cmt.POPDomain, cmt.ReceivePort, cmt.IsSSL);//useSsl

                        string emailAccount = ac.Account.Email;
                        if (!cmt.AccountType)
                        {
                            var arr = emailAccount.Split('@');
                            emailAccount = arr[0];
                        }

                        client.Authenticate(emailAccount, ac.Password, AuthenticationMethod.UsernameAndPassword); //서버인증
                        var header = client.GetMessageHeaders(callInt);
                        string messageID = header.MessageId;

                        if (string.IsNullOrEmpty(messageID))
                        {
                            messageID = _accountID.ToString() + "_" + DateTime.Now.ToString("yyyyMMdd HHmmss.fffffffK");
                        }

                        bool duplicateChk = _mailDB.CheckDuplicateMail(messageID, _accountID);
                        if (!duplicateChk)
                        {
                            long mailSize = client.GetMessageSize(callInt);
                            bool storageChk = false;
                            if (maxStorage < (useStorage + mailSize))
                            {
                                storageChk = true;
                            }

                            if (!storageChk)
                            {
                                WebMail mail = new WebMail();
                                var message = client.GetMessage(callInt);
                                mail.IsSaveTemporary = false;
                                mail.IsReceive = true;
                                mail.IsWaste = false;
                                mail.IsDelete = false;
                                mail.IsOpen = false;
                                mail.SendDate = header.DateSent;
                                mail.ReceiveDate = DateTime.Now;
                                mail.MailSize = mailSize;
                                mail.MailID = messageID;
                                mail.Sends = header.From.Address.ToString();
                                mail.SendName = "" + header.From.DisplayName.ToString();
                                mail.MailBoxID = _mailDB.GetReceiveMailBoxID(mail.Sends, _accountID);

                                mail.Receives = "";
                                for (var i = 0; i < header.To.Count(); i++)
                                {
                                    if (i == 0)
                                    {
                                        mail.Receives = header.To[i].MailAddress.ToString();
                                    }
                                    else
                                    {
                                        mail.Receives = mail.Receives + "," + header.To[i].MailAddress.ToString();
                                    }
                                }

                                mail.CCs = "";
                                for (var j = 0; j < header.Cc.Count(); j++)
                                {
                                    if (j == 0)
                                    {
                                        mail.CCs = header.Cc[j].MailAddress.ToString();
                                    }
                                    else
                                    {
                                        mail.CCs = mail.CCs + "," + header.Cc[j].MailAddress.ToString();
                                    }
                                }

                                mail.Bccs = "";
                                mail.Title = "" + header.Subject;
                                mail.MailPriority = 0;
                                var priority = header.Importance.ToString();
                                switch (priority.ToLower())
                                {
                                    case "high":
                                        mail.MailPriority = 2;
                                        break;
                                    case "low":
                                        mail.MailPriority = 1;
                                        break;
                                }

                                var messageBody = String.Empty;
                                string plainBody = String.Empty;

                                var plainText = message.FindFirstPlainTextVersion();
                                if (plainText == null)
                                {
                                    var html = message.FindFirstHtmlVersion();
                                    mail.IsBodyHtml = true;
                                    if (html != null)
                                    {
                                        messageBody = html.GetBodyAsText();
                                    }
                                    plainBody = Regex.Replace(messageBody, @"<[^>]*>", string.Empty);
                                    messageBody = messageBody.Replace(Environment.NewLine, "<br />");
                                    messageBody = messageBody.Replace("\t", " ");
                                    plainBody = plainBody.Replace("\n", "");
                                    plainBody = plainBody.Replace("\r", "");
                                    plainBody = plainBody.Replace("\t", " ");
                                    mail.Content = messageBody;
                                    mail.TextContent = plainBody;
                                }
                                else
                                {
                                    var html = message.FindFirstHtmlVersion();
                                    if (html != null)
                                    {
                                        messageBody = html.GetBodyAsText();
                                    }
                                    messageBody = messageBody.Replace(Environment.NewLine, "<br />");
                                    messageBody = messageBody.Replace("\t", " ");
                                    mail.IsBodyHtml = true;
                                    mail.Content = messageBody;
                                    plainBody = plainText.GetBodyAsText();
                                    plainBody = Regex.Replace(plainBody, @"<[^>]*>", string.Empty);
                                    plainBody = plainBody.Replace("\n", "");
                                    plainBody = plainBody.Replace("\r", "");
                                    plainBody = plainBody.Replace("\t", " ");

                                    mail.TextContent = plainBody;
                                }
                                mail.TextContent = mail.TextContent.Replace("p{margin-top:0;margin-bottom:0}", "");

                                _mailDB.AddWebMail(mail);

                                //메일저장 => ID값 필요
                                var attachments = message.FindAllAttachments();
                                string mainPath = "/UploadResource/WebMail/WebMail_" + _accountID + "/Mail_" + mail.ID;
                                foreach (var file in attachments)
                                {
                                    string fileName = Path.GetFileName(file.FileName);

                                    //파일명 . 들어가는것 방지
                                    string newFileName = Path.GetFileNameWithoutExtension(file.FileName);
                                    newFileName = newFileName.Replace(".", "_");
                                    string filExt = Path.GetExtension(file.FileName);
                                    fileName = newFileName + filExt;

                                    string folderPath = Server.MapPath("~" + mainPath);
                                    bool existsFolder = Directory.Exists(folderPath);
                                    if (!existsFolder)
                                    {
                                        Directory.CreateDirectory(folderPath);
                                    }
                                    string filePath = Server.MapPath("~" + mainPath + "/" + fileName);
                                    bool chkExist = true;


                                    int i = 0;
                                    //동일명 파일이름 재구성
                                    while (chkExist)
                                    {
                                        bool existFile = System.IO.File.Exists(filePath);
                                        if (!existFile)
                                        {
                                            var attachFileInfo = new FileInfo(@"" + filePath);
                                            file.Save(attachFileInfo);
                                            chkExist = false;

                                            if (file.ContentId == null)
                                            {
                                                WebMailAttachment wa = new WebMailAttachment
                                                {
                                                    MailID = mail.ID,
                                                    FileName = fileName,
                                                    FilePath = mainPath + "/" + fileName,
                                                    IncludeContent = false,
                                                    FileSize = file.Body.Length
                                                };
                                                _mailDB.AddWebMailAttachment(wa);
                                            }
                                            else
                                            {
                                                if (filExt.ToLower() != ".jpg" && filExt.ToLower() != ".jpeg" && filExt.ToLower() != ".png" && filExt.ToLower() != ".gif")
                                                {
                                                    WebMailAttachment wa = new WebMailAttachment
                                                    {
                                                        MailID = mail.ID,
                                                        FileName = fileName,
                                                        FilePath = mainPath + "/" + fileName,
                                                        IncludeContent = false,
                                                        FileSize = file.Body.Length
                                                    };
                                                    _mailDB.AddWebMailAttachment(wa);
                                                }
                                                else
                                                {
                                                    string fileVewPath = mainPath + "/" + fileName;
                                                    string cidStr = "cid:" + file.ContentId;
                                                    messageBody = messageBody.Replace(cidStr, fileVewPath);
                                                    mail.Content = messageBody;
                                                }
                                            }
                                        }
                                        i = i + 1;
                                        //파일명에 _i를 더함
                                        fileName = newFileName + "_" + i + filExt;
                                        filePath = Server.MapPath("~" + mainPath + "/" + fileName);
                                    }

                                }

                                _mailDB.EditWebMail(mail);

                                if (client.GetMessageCount() == callInt)
                                {
                                    client.DeleteAllMessages();
                                }

                                client.Disconnect();
                                result = "success?" + callInt;
                            }
                            else
                            {
                                result = "fail?" + _Language.Get("메일 용량이 초과됩니다") + "\n" + _Language.Get("메일용량을 정리하세요");
                            }
                        }
                    }
                }
                catch (Exception e)
                {
                    result = "fail?" + _Language.Get("메일서버 오류리턴") + ":" + e.Message;
                }
            }
            else
            {
                result = "fail?" + _Language.Get("메일계정값이 존재하지 않습니다");
            }
            return result;
        }

        [AjaxOnly]
        public string GetCountReceiveMail()
        {
            string result = "fail?" + _Language.Get("메일계정 정보 또는 암호를 확인하세요");
            int count = 0;
            var ac = _mailDB.GetAccountMailByAccountID(_accountID);
            if (ac != null)
            {
                var cmt = _webMailManagerDB.GetCompanyMailTypeByCompanyCode();
                try
                {
                    using (Pop3Client client = new Pop3Client())
                    {
                        string emailAccount = ac.Account.Email;
                        if (!cmt.AccountType)
                        {
                            var arr = emailAccount.Split('@');
                            emailAccount = arr[0];
                        }

                        client.Connect(cmt.POPDomain, cmt.ReceivePort, cmt.IsSSL);//useSsl
                        client.Authenticate(emailAccount, ac.Password, AuthenticationMethod.UsernameAndPassword); //서버인증
                        count = client.GetMessageCount(); //받은메일의 메시지 개수
                        client.Disconnect();
                    }
                    result = "success?" + count;
                }
                catch (Exception e)
                {
                    result = "fail?" + _Language.Get("메일서버 오류리턴") + ":" + e.Message;
                }
            }
            else
            {
                result = "fail?" + _Language.Get("메일계정값이 존재하지 않습니다");
            }


            return result;
        }
        #endregion

        #region 메일보기
        [AjaxOnly]
        public ActionResult ReadWebMail(long mailID)
        {
            var mail = _mailDB.GetWebMailByCode(mailID);
            _mailDB.ChangeMailReadOrNot(mailID, true);
            var tags = _mailDB.GetWebMailTagAll(_accountID);
            ViewBag.Tags = tags;
            var boxes = _mailDB.GetMailBoxesByAccountID(_accountID);
            ViewBag.MailBoxes = boxes;
            return View(mail);
        }
        [AjaxOnly]
        public ActionResult ReadWebMailPreviousNext(long mailID, int boxID, string boxType)
        {
            var mails = _mailDB.GetMailsByBoxType(boxType, boxID, _accountID);
            mails = mails.OrderByDescending(m => m.SendDate);
            var mailSendDate = mails.Where(m => m.ID == mailID).Select(m => m.SendDate).FirstOrDefault();
            var mailn = mails.Where(m => m.SendDate > mailSendDate && m.ID != mailID).OrderBy(m => m.SendDate).FirstOrDefault();
            var mailp = mails.Where(m => m.SendDate < mailSendDate && m.ID != mailID).FirstOrDefault();
            ViewBag.Mailn = mailn;
            ViewBag.Mailp = mailp;
            return View();
        }

        #endregion

        #region 태그 CUD
        [AjaxOnly]
        public ActionResult CreateTag()
        {
            WebMailTag tag = new WebMailTag
            {
                AccountID = _accountID,
                TagColor = "#f60300"
            };
            return View(tag);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.생성, DirectObject = (int)ServiceDirectObject.웹메일)]
        public ActionResult CreateTag(WebMailTag tag)
        {
            if (ModelState.IsValid)
            {
                bool chkDuplicate = _mailDB.CheckDuplicateTag(tag.Name, _accountID);
                if (!chkDuplicate)
                {
                    _mailDB.AddWebMailTag(tag, true, _accountID);
                    string s = "layerCloseMain();callMailBoxList();";
                    return JavaScript(s);
                }
                else
                {
                    ModelState.AddModelError("Name", _Language.Get("중복된 태그명이 있습니다"));
                }
            }
            return View(tag);
        }

        [AjaxOnly]
        public ActionResult EditTag(int tagID)
        {
            var tag = _mailDB.GetWebMailTagByCode(tagID);
            return View(tag);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.웹메일)]
        public ActionResult EditTag(WebMailTag tag)
        {
            if (ModelState.IsValid)
            {
                bool chkDuplicate = _mailDB.CheckDuplicateTag2(tag.Name, tag.ID, _accountID);
                if (!chkDuplicate)
                {
                    _mailDB.EditWebMailTag(tag, true, _accountID);
                    string s = "layerCloseMain();callMailBoxListWithMailList();";
                    return JavaScript(s);
                }
                else
                {
                    ModelState.AddModelError("Name", _Language.Get("중복된 태그명이 있습니다"));
                }
            }

            return View(tag);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.삭제, DirectObject = (int)ServiceDirectObject.웹메일)]
        public string DeleteTag(int tagID)
        {
            string result = "fail";
            _mailDB.DeleteWebMailTag(tagID, true, _accountID);
            result = "success";
            return result;
        }
        #endregion

        #region 사용자메일함 CUD
        [AjaxOnly]
        public ActionResult CreateMailBox()
        {
            WebMailBox box = new WebMailBox
            {
                AccountID = _accountID,
                MailBoxTypeID = 1,//항상 고정값으로 받은메일함(Type)은 1값이어야 함
                ParentID = _mailDB.GetReceiveBoxIDByAccountID(_accountID),
                StateFlag = true,
                OrderNo = 0
            };
            return View(box);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.생성, DirectObject = (int)ServiceDirectObject.웹메일)]
        public ActionResult CreateMailBox(WebMailBox box)
        {
            if (ModelState.IsValid)
            {
                bool chkDuplicate = _mailDB.CheckDuplicateMailBox(box.Name, 0, _accountID);
                if (!chkDuplicate)
                {
                    _mailDB.AddWebMailBox(box, true, _accountID);
                    string s = "layerCloseMain();callMailBoxList();";
                    return JavaScript(s);
                }
                else
                {
                    ModelState.AddModelError("Name", _Language.Get("중복된 메일함명이 있습니다"));
                }
            }
            return View(box);
        }

        [AjaxOnly]
        public ActionResult EditMailBox(int boxID)
        {
            var box = _mailDB.GetWebMailBoxByCode(boxID);
            return View(box);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.웹메일)]
        public ActionResult EditMailBox(WebMailBox box)
        {
            //이름중복 막기
            if (ModelState.IsValid)
            {
                bool chkDuplicate = _mailDB.CheckDuplicateMailBox(box.Name, box.ID, _accountID);
                if (!chkDuplicate)
                {
                    _mailDB.EditWebMailBox(box, true, _accountID);
                    string s = "layerCloseMain();callMailBoxListWithMailList();";
                    return JavaScript(s);
                }
                else
                {
                    ModelState.AddModelError("Name", _Language.Get("중복된 메일함명이 있습니다"));
                }
            }

            return View(box);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.삭제, DirectObject = (int)ServiceDirectObject.웹메일)]
        public string DeleteMailBox(int boxID)
        {
            string result = "fail";
            //소속된 메일들을 받은메일함으로 변경 처리 우선, 삭제후 메일함 정렬번호 재셋팅
            _mailDB.DeleteWebMailBox(boxID, true, _accountID);
            result = "success";
            return result;
        }


        #endregion

        #region 웹메일설정UI
        [AjaxOnly]
        public ActionResult BaseConfigWebMail()
        {
            return View();
        }

        [AjaxOnly]
        public ActionResult WebMailBoxManager()
        {
            var boxes = _mailDB.GetAllMailBoxesByAccountID(_accountID);
            return View(boxes);
        }

        [AjaxOnly]
        public ActionResult AutomaticClassification()
        {
            var boxes = _mailDB.GetMailBoxesByAccountID(_accountID);
            return View(boxes);
        }

        [AjaxOnly]
        public ActionResult AutomaticClassificationView(int boxID)
        {
            var filters = _mailDB.GetWebMailBoxFilterByBoxCode(boxID);
            return View(filters);
        }

        [AjaxOnly]
        public ActionResult AnotherMailAccount()
        {
            //var mailServers = _commonMailDB.GetCompanyMailTypes();
            var companyMail = _webMailManagerDB.GetCompanyMailTypeByCompanyCode();
            //ViewBag.CompanyMailID = companyMail.ID;
            var accountMail = _mailDB.GetAccountMailByAccountID(_accountID);
            ViewBag.AccountMail = accountMail;
            var accountEmail = _accountDB.GetAccountByCode(_accountID).Email;
            ViewBag.AccountEmail = accountEmail;
            return View(companyMail);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.웹메일)]
        public void CreateEditMailAccountPassword(string mailPassword)
        {
            _mailDB.CreateEditMailAccountPassword(mailPassword, _accountID, true);
        }

        [AjaxOnly]
        public ActionResult SignatureManagement()
        {
            var ams = _mailDB.GetAccountMailByAccountID(_accountID);
            var account = _accountDB.GetAccountByCode(_accountID);
            ViewBag.Account = account;
            return View(ams);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.생성, DirectObject = (int)ServiceDirectObject.웹메일)]
        public void UseAccountMailSign(int mailSignID)
        {
            _mailDB.UseAccountMailSign(mailSignID, true, _accountID);
        }

        [ValidateInput(false)]
        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.생성, DirectObject = (int)ServiceDirectObject.웹메일)]
        public void CreateAccountMailSign(int accountMailID, string signContent)
        {
            _mailDB.AddAccountMailSign(accountMailID, signContent, true, _accountID);
        }

        [ValidateInput(false)]
        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.웹메일)]
        public void EditAccountMailSign(int mailSignID, string signContent)
        {
            _mailDB.EditAccountMailSign(mailSignID, signContent, true, _accountID);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.웹메일)]
        public void AccountMailUseSign(int accountMailID, bool useSign)
        {
            _mailDB.EditAccountMailUseSign(accountMailID, useSign, true, _accountID);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.삭제, DirectObject = (int)ServiceDirectObject.웹메일)]
        public void DeleteAccountMailSign(int mailSignID)
        {
            _mailDB.DeleteAccountMailSign(mailSignID, true, _accountID);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.생성, DirectObject = (int)ServiceDirectObject.웹메일)]
        public void CreateWebMailBoxFilter(int boxID, string mailAddress)
        {
            _mailDB.AddWebMailBoxFilter(boxID, mailAddress, true, _accountID);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.웹메일)]
        public void EditWebMailBoxFilter(int filterID, string mailAddress)
        {
            _mailDB.EditWebMailBoxFilter(filterID, mailAddress, true, _accountID);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.삭제, DirectObject = (int)ServiceDirectObject.웹메일)]
        public void DeleteWebMailBoxFilter(int filterID)
        {
            _mailDB.DeleteWebMailBoxFilter(filterID, true, _accountID);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.웹메일)]
        public void ChangeSortingWebMailBox(int currentID, int newOrderNo)
        {
            _mailDB.ChangeSortingWebMailBox(currentID, newOrderNo, _accountID, true);
        }

        [AjaxOnly]
        [HttpPost]
        public string DeleteAllMailInMailBox(int boxID)
        {
            string result = "fail";
            try
            {
                List<long> delIDs = _mailDB.DeleteAllMailInMailBox(boxID, _accountID);
                foreach (var mailID in delIDs)
                {
                    string folderPath = Server.MapPath("~/UploadResource/WebMail/WebMail_" + _accountID + "/Mail_" + mailID);
                    bool existFolder = Directory.Exists(folderPath);
                    if (existFolder)
                    {
                        Directory.Delete(folderPath, true);
                    }
                }

                result = "success";
            }
            catch
            {
                result = "fail";
            }

            return result;
        }

        #endregion

        [AjaxOnly]
        [HttpPost]
        public string WebMailChangeTagMail(long mailID, int tagID, bool isTag)
        {
            string result = "fail";
            _mailDB.ChangeMailTagOrNot(mailID, tagID, isTag);
            result = "success";
            return result;
        }

        [AjaxOnly]
        [HttpPost]
        public string WebMailImportanceOrNot(long mailID, int importance)
        {
            string result = "fail";
            _mailDB.ChangeMailImportanceOrNot(mailID, importance);
            result = "success";
            return result;
        }

        [AjaxOnly]
        [HttpPost]
        public string MoveSelectMail(long[] idKey, int boxID)
        {
            string result = "fail";
            _mailDB.MoveSelectMail(idKey, boxID, _accountID);
            result = "success";
            return result;
        }
        [AjaxOnly]
        [HttpPost]
        public string WebMailReadOrNot(long mailID, bool isRead)
        {
            string result = "fail";
            _mailDB.ChangeMailReadOrNot(mailID, isRead);
            result = "success";
            return result;
        }
        [AjaxOnly]
        [HttpPost]
        public string WeasteWebMail(long[] idKey)
        {
            string result = "fail";
            try
            {
                List<long> delIDs = _mailDB.WeasteWebMail(idKey, _accountID);
                foreach (var mailID in delIDs)
                {
                    string folderPath = Server.MapPath("~/UploadResource/WebMail/WebMail_" + _accountID + "/Mail_" + mailID);
                    bool existFolder = Directory.Exists(folderPath);
                    if (existFolder)
                    {
                        Directory.Delete(folderPath, true);
                    }
                }

                result = "success";
            }
            catch
            {
                result = "fail";
            }

            return result;
        }

        [AjaxOnly]
        [HttpPost]
        public string WeasteOneWebMail(long mailID)
        {
            string result = "fail";
            try
            {
                long delID = _mailDB.WeasteOneWebMail(mailID, _accountID);
                if (delID != 0)
                {
                    string folderPath = Server.MapPath("~/UploadResource/WebMail/WebMail_" + _accountID + "/Mail_" + delID);
                    bool existFolder = Directory.Exists(folderPath);
                    if (existFolder)
                    {
                        Directory.Delete(folderPath, true);
                    }
                }
                result = "success";
            }
            catch
            {
                result = "fail";
            }

            return result;
        }

        [AjaxOnly]
        [HttpPost]
        public string DeleteWeasteBox()
        {
            string result = "fail";
            try
            {
                List<long> delIDs = _mailDB.DeleteWeasteBox(_accountID);
                foreach (var mailID in delIDs)
                {
                    string folderPath = Server.MapPath("~/UploadResource/WebMail/WebMail_" + _accountID + "/Mail_" + mailID);
                    bool existFolder = Directory.Exists(folderPath);
                    if (existFolder)
                    {
                        Directory.Delete(folderPath, true);
                    }
                }

                result = "success";
            }
            catch
            {
                result = "fail";
            }

            return result;
        }
        [AjaxOnly]
        [HttpPost]
        public string DeleteSpamBox()
        {
            string result = "fail";
            try
            {
                List<long> delIDs = _mailDB.DeleteSpamBox(_accountID);
                foreach (var mailID in delIDs)
                {
                    string folderPath = Server.MapPath("~/UploadResource/WebMail/WebMail_" + _accountID + "/Mail_" + mailID);
                    bool existFolder = Directory.Exists(folderPath);
                    if (existFolder)
                    {
                        Directory.Delete(folderPath, true);
                    }
                }

                result = "success";
            }
            catch
            {
                result = "fail";
            }

            return result;
        }
        [AjaxOnly]
        [HttpPost]
        public string SpamWebMail(long[] idKey)
        {
            string result = "fail";
            _mailDB.SpamWebMail(idKey, _accountID);
            result = "success";
            return result;
        }
        [AjaxOnly]
        [HttpPost]
        public string SpamMail(long mailID)
        {
            string result = "fail";
            _mailDB.SpamMail(mailID, _accountID);
            result = "success";
            return result;
        }
        [AjaxOnly]
        [HttpPost]
        public string ChangeReadMail(long[] idKey)
        {
            string result = "fail";
            _mailDB.ChangeReadMail(idKey);
            result = "success";
            return result;
        }


        private long UseMailStorage()
        {
            long useStorage = 0;
            string ChkfolderPath = Server.MapPath("~/UploadResource/WebMail/WebMail_" + _accountID);
            bool exists_SubFolder = Directory.Exists(ChkfolderPath);
            if (!exists_SubFolder)
            {
                Directory.CreateDirectory(ChkfolderPath);
            }

            DirectoryInfo dir = new DirectoryInfo(ChkfolderPath);
            useStorage = dir.EnumerateFiles("*.*", SearchOption.AllDirectories).Sum(fi => fi.Length);
            return useStorage;
        }

        [AjaxOnly]
        [HttpPost]
        public string WebMailChangeView(string viewState)
        {
            string result = "success";
            try
            {
                HttpCookie cookie = Request.Cookies["_mailViewState"];
                if (cookie != null)
                {
                    Response.Cookies.Remove("_mailViewState");
                    cookie.Expires = DateTime.Now.AddDays(-10);
                    cookie.Value = null;
                    Response.SetCookie(cookie);

                    HttpCookie newCookie = new HttpCookie("_mailViewState")
                    {
                        Value = viewState,
                        Expires = DateTime.Now.AddDays(10)
                    };
                    Response.SetCookie(newCookie);
                }
                else
                {
                    cookie = new HttpCookie("_mailViewState")
                    {
                        Value = viewState,
                        Expires = DateTime.Now.AddDays(15)
                    };
                    Response.Cookies.Add(cookie);
                }
                
            }
            catch
            {
                result = "fail";
            }
            return result;
        }

    }
}