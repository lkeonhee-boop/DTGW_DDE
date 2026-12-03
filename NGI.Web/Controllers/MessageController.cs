using NGI.Common.Enums;
using NGI.Common.Resources;
using NGI.Core.Models;
using NGI.Core.WebInterfaces;
using NGI.Web.Filters;
using PagedList;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NGI.Web.Controllers
{
    [LoginCheck]
    public class MessageController : BaseController
    {
        private readonly IServiceAuth _authDB;
        private readonly IAccount _accountDB;
        private readonly IMessage _messageDB;
        public MessageController(IServiceAuth authDB, IMessage messageDB, IAccount accountDB)
        {
            _authDB = authDB;
            _messageDB = messageDB;
            _accountDB = accountDB;
        }

        private List<bool> CheckAuth(string viewName)
        {
            string controllerName = ControllerContext.RouteData.Values["controller"].ToString();
            string actionName = viewName;
            var menuAuth = _authDB.GetAuthsOfMenu(controllerName, actionName, _accountID);
            return menuAuth;
        }

        [DynamicAjaxOnly]
        [CheckAuth]
        public ActionResult Index()
        {
            ViewBag.MenuAuth = CheckAuth("Index");
            return View();
        }

        [AjaxOnly]
        public ActionResult MessageBoxList()
        {
            ViewBag.MenuAuth = CheckAuth("Index");
            return View();
        }

        [AjaxOnly]
        [AuditTrail(AuditLevel = 1, Act = (int)ServiceAct.시행, DirectObject = (int)ServiceDirectObject.쪽지)]
        public ActionResult MessageBoxAll(int? page, int? pageCount, string searchStr, string startDateStr, string endDateStr, string sorting)
        {
            ViewBag.MenuAuth = CheckAuth("Index");

            if (page == null || page == 0) { page = 1; }
            ViewBag.page = page;
            if (pageCount == null)
            {
                pageCount = 10;
            }
            ViewBag.PageCount = pageCount;
            var toDay = DateTime.Now;
            var endDay = Convert.ToDateTime(toDay.AddDays(1).ToShortDateString());
            var startDay = Convert.ToDateTime(toDay.AddMonths(-1).ToShortDateString());

            if (!string.IsNullOrEmpty(startDateStr))
            {
                startDay = Convert.ToDateTime(startDateStr);
            }
            ViewBag.StartDateStr = startDateStr;
            if (!string.IsNullOrEmpty(endDateStr))
            {
                endDay = Convert.ToDateTime(endDateStr).AddDays(1);
            }
            ViewBag.EndDateStr = endDateStr;

            var meassages = _messageDB.GetMessagesAll(_accountID);
            meassages = meassages.Where(m => m.SendDate < endDay && m.SendDate > startDay);

            if (!string.IsNullOrEmpty(searchStr))
            {
                meassages = meassages.Where(m => m.Content.Contains(searchStr) || m.Account.AccountName.Contains(searchStr));
            }
            ViewBag.SearchStr = searchStr;

            //정렬사용안함
            ViewBag.Sorting = sorting;

            var meassageIDs = meassages.Where(m => m.MessageAccount.Where(p => p.AccountID == _accountID && !p.IsRead).Any()).Select(m => m.ID).ToList();
            if (meassageIDs.Count() > 0)
            {
                _messageDB.ReadMessages(meassageIDs, _accountID, false);
            }

            int totalCount = meassages.Count();
            ViewBag.totalCount = totalCount;
            int pageSize = (pageCount ?? 10); // (pageCount ?? 10);
            int pageNumber = (page ?? 1);
            int maxPage = (totalCount / pageSize) + (totalCount % pageSize > 0 ? 1 : 0);
            ViewBag.MaxPage = maxPage;

            return View(meassages.ToPagedList(pageNumber, pageSize));
        }

        [AjaxOnly]
        public ActionResult MessageBoxSend(int? page, int? pageCount, string searchStr, string startDateStr, string endDateStr, string sorting)
        {
            ViewBag.MenuAuth = CheckAuth("Index");

            if (page == null || page == 0) { page = 1; }
            ViewBag.page = page;
            if (pageCount == null)
            {
                pageCount = 10;
            }
            ViewBag.PageCount = pageCount;
            var toDay = DateTime.Now;
            var endDay = Convert.ToDateTime(toDay.AddDays(1).ToShortDateString());
            var startDay = Convert.ToDateTime(toDay.AddMonths(-1).ToShortDateString());

            if (!string.IsNullOrEmpty(startDateStr))
            {
                startDay = Convert.ToDateTime(startDateStr);
            }
            ViewBag.StartDateStr = startDateStr;
            if (!string.IsNullOrEmpty(endDateStr))
            {
                endDay = Convert.ToDateTime(endDateStr).AddDays(1);
            }
            ViewBag.EndDateStr = endDateStr;

            var sendMeassages = _messageDB.GetSendMessages(_accountID);
            sendMeassages = sendMeassages.Where(m => m.SendDate < endDay && m.SendDate > startDay);

            if (!string.IsNullOrEmpty(searchStr))
            {
                sendMeassages = sendMeassages.Where(m => m.Content.Contains(searchStr));
            }
            ViewBag.SearchStr = searchStr;
            if (!string.IsNullOrEmpty(sorting))
            {
                switch (sorting)
                {
                    case "sendDate":
                        sendMeassages = sendMeassages.OrderBy(m => m.SendDate);
                        break;
                    case "sendDate_desc":
                        sendMeassages = sendMeassages.OrderByDescending(m => m.SendDate);
                        break;
                    default:
                        sendMeassages = sendMeassages.OrderByDescending(m => m.SendDate);
                        break;
                }
            }
            ViewBag.Sorting = sorting;

            int totalCount = sendMeassages.Count();
            ViewBag.totalCount = totalCount;
            int pageSize = (pageCount ?? 10); // (pageCount ?? 10);
            int pageNumber = (page ?? 1);
            int maxPage = (totalCount / pageSize) + (totalCount % pageSize > 0 ? 1 : 0);
            ViewBag.MaxPage = maxPage;

            return View(sendMeassages.ToPagedList(pageNumber, pageSize));
        }

        [AjaxOnly]
        public ActionResult MessageBoxReceive(int? page, int? pageCount, string searchStr, string startDateStr, string endDateStr, string sorting)
        {
            ViewBag.MenuAuth = CheckAuth("Index");

            if (page == null || page == 0) { page = 1; }
            ViewBag.page = page;
            if (pageCount == null)
            {
                pageCount = 10;
            }
            ViewBag.PageCount = pageCount;
            var toDay = DateTime.Now;
            var endDay = Convert.ToDateTime(toDay.AddDays(1).ToShortDateString());
            var startDay = Convert.ToDateTime(toDay.AddMonths(-1).ToShortDateString());

            if (!string.IsNullOrEmpty(startDateStr))
            {
                startDay = Convert.ToDateTime(startDateStr);
            }
            ViewBag.StartDateStr = startDateStr;
            if (!string.IsNullOrEmpty(endDateStr))
            {
                endDay = Convert.ToDateTime(endDateStr).AddDays(1);
            }
            ViewBag.EndDateStr = endDateStr;

            var sendMeassages = _messageDB.GetReceiveMessages(_accountID);
            sendMeassages = sendMeassages.Where(m => m.SendDate < endDay && m.SendDate > startDay);

            if (!string.IsNullOrEmpty(searchStr))
            {
                sendMeassages = sendMeassages.Where(m => m.Content.Contains(searchStr) || m.Account.AccountName.Contains(searchStr));
            }
            ViewBag.SearchStr = searchStr;

            if (!string.IsNullOrEmpty(sorting))
            {
                switch (sorting)
                {
                    case "sendDate":
                        sendMeassages = sendMeassages.OrderBy(m => m.SendDate);
                        break;
                    case "sendDate_desc":
                        sendMeassages = sendMeassages.OrderByDescending(m => m.SendDate);
                        break;
                    case "name":
                        sendMeassages = sendMeassages.OrderBy(m => m.Account.AccountName);
                        break;
                    case "name_desc":
                        sendMeassages = sendMeassages.OrderByDescending(m => m.Account.AccountName);
                        break;
                    default:
                        sendMeassages = sendMeassages.OrderByDescending(m => m.SendDate);
                        break;
                }
            }
            ViewBag.Sorting = sorting;

            int totalCount = sendMeassages.Count();
            ViewBag.totalCount = totalCount;
            int pageSize = (pageCount ?? 10); // (pageCount ?? 10);
            int pageNumber = (page ?? 1);
            int maxPage = (totalCount / pageSize) + (totalCount % pageSize > 0 ? 1 : 0);
            ViewBag.MaxPage = maxPage;

            return View(sendMeassages.ToPagedList(pageNumber, pageSize));
        }

        [AjaxOnly]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.시행, DirectObject = (int)ServiceDirectObject.쪽지)]
        public ActionResult MessageView(long messageID)
        {
            ViewBag.MenuAuth = CheckAuth("Index");
            var message = _messageDB.GetMessageByCode(messageID, _accountID, true);
            return View(message);
        }


        [AjaxOnly]
        public ActionResult CreateMessage()
        {
            Message message = new Message
            {
                AccountID = _accountID,
                SaveTemporary = false,
                IsDelete = false
            };
            ViewBag.MessageSendAccountID = null;
            return View(message);
        }

        [ValidateInput(false)]
        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.생성, DirectObject = (int)ServiceDirectObject.게시판)]
        public ActionResult CreateMessage(Message message, int[] messageSendAccountID)
        {
            var toDay = DateTime.Now;
            message.SendDate = toDay;
            if (ModelState.IsValid)
            {
                foreach (var id in messageSendAccountID)
                {
                    MessageAccount ma = new MessageAccount
                    {
                        AccountID = id,
                        IsRead = false,
                        IsDelete = false,
                        ReadDate = toDay
                    };
                    message.MessageAccount.Add(ma);
                }

                _messageDB.AddMessage(message, true, _accountID);
                string s = "checkFileUploader(" + message.ID + ");";
                return JavaScript(s);
            }
            ViewBag.MessageSendAccountID = messageSendAccountID;
            return View(message);
        }

        [AjaxOnly]
        public ActionResult ReceiveAccountsView(int?[] messageSendAccountID, bool allAccount)
        {
            List<Account> accounts = new List<Account>();
            if (messageSendAccountID != null && messageSendAccountID.Length > 0)
            {
                int[] chkIDs = messageSendAccountID.Cast<int>().ToArray();
                List<int> ids = new List<int>(chkIDs);
                accounts = _accountDB.GetAccountsByCodes(ids);
            }

            if (allAccount)
            {
                accounts = _accountDB.GetAccountUseAll().OrderBy(m => m.Position.OrderNo).ToList();
            }

            return View(accounts);
        }

        [ValidateInput(false)]
        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.생성, DirectObject = (int)ServiceDirectObject.쪽지)]
        public JavaScriptResult SaveTemporary(string saveTemporaryContents)
        {
            try
            {
                var toDay = DateTime.Now;
                Message message = new Message
                {
                    AccountID = _accountID,
                    Content = saveTemporaryContents,
                    SaveTemporary = true,
                    IsDelete = false,
                    SendDate = toDay
                };

                _messageDB.AddMessageSaveTemporary(message, true, _accountID);
            }
            catch
            {
                return JavaScript("alert(" + _Language.Get("양식저장중에 에러가 발생하였습니다") + ")");
            }

            return JavaScript("alert(" + _Language.Get("양식이 저장되었습니다") + ")");
        }


        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.삭제, DirectObject = (int)ServiceDirectObject.쪽지)]
        public string DeleteMessage(long messageID, string flag)
        {
            //flag : send , receive
            string result = "fail";
            _messageDB.DeleteMessageOne(messageID, _accountID, flag, true);
            DeleteRealMessageAfterCheck(messageID);
            result = "success";
            return result;
        }


        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.삭제, DirectObject = (int)ServiceDirectObject.쪽지)]
        public string DeleteMessages(string[] idKey, string flag)
        {
            //flag : send , receive
            string result = "fail";
            _messageDB.DeleteMessages(idKey, _accountID, flag, true);

            //보낸사람-받는사람들 모두삭제면 레코드 삭제 및 물리적 파일도 삭제할것
            List<string> list = new List<string>(idKey);
            var messageIDs = list.Select(long.Parse).ToList();

            foreach (var messageID in messageIDs)
            {
                DeleteRealMessageAfterCheck(messageID);
            }

            result = "success";
            return result;
        }

        private void DeleteRealMessageAfterCheck(long messageID)
        {
            var delChk = _messageDB.CheckDeleteMessage(messageID);
            if (delChk)
            {
                _messageDB.DeleteRealMessage(messageID, true, _accountID);

                string folderPath = Server.MapPath("~/UploadResource/Message/Message_" + messageID);
                bool existFolder = Directory.Exists(folderPath);
                if (existFolder)
                {
                    Directory.Delete(folderPath, true);
                }
            }
        }


        #region 대쉬보드UI
        [AjaxOnly]
        public ActionResult DashBoard()
        {
            return View();
        }

        [AjaxOnly]
        public ActionResult DashBoardReceiveMessageList()
        {
            var sendMeassages = _messageDB.GetReceiveMessages(_accountID);
            var list = sendMeassages.Skip(0).Take(5).ToList();
            return View(list);
        }
        #endregion

    }
}