using ICSharpCode.SharpZipLib.Zip;
using NGI.Common.Enums;
using NGI.Common.Helpers;
using NGI.Common.Resources;
using NGI.Core.Models;
using NGI.Core.WebInterfaces;
using NGI.Web.Filters;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NGI.Web.Controllers
{
    [LoginCheck]
    public class MainController : BaseController
    {
        private readonly IAccount _accountDB;
        private readonly IServiceAuth _authDB;
        private readonly IChat _chatDB;
        private readonly IServiceMenu _menuDB;
        private readonly IWebMailManager _mailManagerDB;

        public MainController(IAccount accountDB, IChat chatDB, IServiceAuth authDB, IServiceMenu menuDB, IWebMailManager mailManagerDB)
        {
            _chatDB = chatDB;
            _accountDB = accountDB;
            _authDB = authDB;
            _menuDB = menuDB;
            _mailManagerDB = mailManagerDB;
        }
        public ActionResult Index(int? initType)
        {
            //쿠키값 확인후 SDI면 리디렉션
            HttpCookie cookie = Request.Cookies["_mdioption"];
            if (cookie != null)
            {
                if (Request.Cookies["_mdioption"]?.Value == "0")
                {
                    return RedirectToAction("SDIIndex", "Main", new { initType });
                }
            }
            else
            {
                cookie = new HttpCookie("_mdioption")
                {
                    Value = "0",
                    Expires = DateTime.Now.AddDays(15)
                };
                Response.Cookies.Add(cookie);

                return RedirectToAction("SDIIndex", "Main");
            }

            //쿠키값 확인후 없으면 메뉴 쿠키 생성
            HttpCookie cookie2 = Request.Cookies["_menuoption"];
            if (cookie2 == null)
            {
                cookie2 = new HttpCookie("_menuoption")
                {
                    Value = "1",//fixed Menu
                    Expires = DateTime.Now.AddDays(15)
                };
                Response.Cookies.Add(cookie2);
            }

            return View();
        }

        public ActionResult SDIIndex(int? initType)
        {
            //쿠키값 확인후 없으면 메뉴 쿠키 생성
            HttpCookie cookie2 = Request.Cookies["_menuoption"];
            if (cookie2 == null)
            {
                cookie2 = new HttpCookie("_menuoption")
                {
                    Value = "1",//fixed Menu
                    Expires = DateTime.Now.AddDays(15)
                };
                Response.Cookies.Add(cookie2);
            }

            HttpCookie cookie = Request.Cookies["_mdioption"];
            if (cookie != null)
            {
                if (Request.Cookies["_mdioption"]?.Value == "1")
                {
                    return RedirectToAction("Index", "Main");
                }
            }

            if (initType == 1)
            {//로그인 페이지에서 넘어온 경우
                HttpCookie initPage = Request.Cookies["initPage"];
                if (initPage != null)
                {
                    int menuID = Convert.ToInt32(initPage.Value);
                    if (menuID != 0)
                    {//Home 페이지가 아닌 경우, 권한체크 해서 권한없으면 쿠키값 = 0, 권한 있으면 해당페이지로 이동
                        var chkAuth = _authDB.CheckAuthWindow(menuID, _accountID);
                        if (chkAuth)
                        {
                            var menu = _menuDB.GetMenuByCode(menuID);
                            initPage.Expires = DateTime.Now.AddDays(10);
                            Response.Cookies.Add(initPage);
                            return RedirectToAction(menu.ActionName, menu.ControllerName);
                        }
                        else
                        {
                            //권한없으면 쿠키값 = 0
                            initPage.Value = "0";
                            initPage.Expires = DateTime.Now.AddDays(10);
                            Response.Cookies.Add(initPage);
                        }
                    }
                }
                else
                {
                    initPage = new HttpCookie("initPage")
                    {
                        Value = "0",
                        Expires = DateTime.Now.AddDays(10)
                    };
                    Response.Cookies.Add(initPage);
                }
            }

            return View();
        }

        [AjaxOnly]
        public ActionResult DashBoard()
        {
            //개인정보 변경, 초기 리딩페이지 설정, 그외 기타정보
            var account = _accountDB.GetAccountByCode(_accountID);
            var groupID = account.AccountGroupID;
            var group = _accountDB.GetAccountGroupByCode(groupID);
            ViewBag.Group = group;
            var menus = _authDB.GetMenusByGroupCode(groupID);
            ViewBag.Menus = menus;

            return View(account);
        }

        #region 프로필수정
        [AjaxOnly]
        public ActionResult EditProfile()
        {
            var account = _accountDB.GetAccountByCode(_accountID);
            var group = _accountDB.GetAccountGroupByAccountCode(_accountID);
            ViewBag.Group = group;
            ViewBag.DeptName = account.Department.DepartmentName;
            ViewBag.AccountDetail = account.AccountDetail.FirstOrDefault();
            return View(account);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.사용자정보)]
        public ActionResult EditProfile(Account account, string changePassword, string confirmPassword, string mailPassword, HttpPostedFileBase file1, HttpPostedFileBase file2)
        {
            if (!ModelState.IsValid)
            {
                var group = _accountDB.GetAccountGroupByAccountCode(account.ID);
                ViewBag.Group = group;
                var account2 = _accountDB.GetAccountByCode(_accountID);
                ViewBag.DeptName = account2.Department.DepartmentName;
                ViewBag.AccountDetail = account2.AccountDetail.FirstOrDefault();
                return View(account);
            }

            var chkEmail = _accountDB.CheckEmailDuplication(account.Email, account.ID);
            if (chkEmail)
            {
                var group = _accountDB.GetAccountGroupByAccountCode(account.ID);
                ViewBag.Group = group;
                var account2 = _accountDB.GetAccountByCode(_accountID);
                ViewBag.DeptName = account2.Department.DepartmentName;
                ViewBag.AccountDetail = account2.AccountDetail.FirstOrDefault();
                ModelState.AddModelError("Email", _Language.Get("중복된 이메일이 존재합니다"));
                return View(account);
            }

            bool chkChangeLogPW = false;
            if (!string.IsNullOrEmpty(changePassword))
            {
                if (changePassword != confirmPassword)
                {
                    var group = _accountDB.GetAccountGroupByAccountCode(account.ID);
                    ViewBag.Group = group;
                    var account2 = _accountDB.GetAccountByCode(_accountID);
                    ViewBag.DeptName = account2.Department.DepartmentName;
                    ViewBag.AccountDetail = account2.AccountDetail.FirstOrDefault();
                    ModelState.AddModelError("LogPW", _Language.Get("신규암호와 암호확인 값이 일치하지 않습니다"));
                    return View(account);
                }
                else
                {
                    chkChangeLogPW = true;
                }
            }

            if (chkChangeLogPW)
            {
                account.LogPW = Encrypts.EncryptSHA256(changePassword);
            }

            //_accountDB.EditAccount(account, true);

            var ad = _accountDB.GetAccountDetailByAccountCode(account.ID);
            //파일이 존재하면 파일저장, 저장후 AccountDetail 경로 수정
            string fileName = account.AccountName + "_" + account.ID;
            string fileFullName = "";
            string filePath = "";
            string filExt = "";
            if (file1 != null && file1.ContentLength > 0)
            {
                filExt = Path.GetExtension(file1.FileName);
                fileFullName = fileName + filExt;

                filePath = Server.MapPath("~/UploadResource/MemberImages/" + fileFullName);
                ad.ImagePath = "/UploadResource/MemberImages/" + fileFullName;


                bool existFile = System.IO.File.Exists(filePath);
                if (existFile)
                {
                    System.IO.File.Delete(filePath);
                }
                file1.SaveAs(filePath);
            }

            if (file2 != null && file2.ContentLength > 0)
            {
                filExt = Path.GetExtension(file2.FileName);
                fileFullName = fileName + filExt;

                filePath = Server.MapPath("~/UploadResource/MemberSigns/" + fileFullName);
                ad.SignPath = "/UploadResource/MemberSigns/" + fileFullName;


                bool existFile = System.IO.File.Exists(filePath);
                if (existFile)
                {
                    System.IO.File.Delete(filePath);
                }
                file2.SaveAs(filePath);
            }

            _accountDB.EditAccountDetail(ad, true, _accountID);

            //mailPassword 값이 존재하는 경우 => AccountEmail 존재여부에 따라 신규생성 하거나, 수정
            if (!string.IsNullOrEmpty(mailPassword))
            {
                var ac = _mailManagerDB.GetAccountMailByAccountID(_accountID);
                if (ac == null)
                {
                    AccountMail accountMail = new AccountMail
                    {
                        AccountID = _accountID,
                        Password = mailPassword,
                        LimitedCapacity = 2,
                        NotificationCapacity = 90,
                        IsSign = false
                    };
                    _mailManagerDB.AddAccountMail(accountMail, true, _accountID);
                }
                else
                {
                    ac.Password = mailPassword;
                    _mailManagerDB.EditAccountMail(ac, true, _accountID);
                }
            }

            string s = "window.location.reload(true);";
            return JavaScript(s);
        }
        #endregion

        [AjaxOnly]
        [HttpPost]
        public ActionResult AccountInformation(int accountID)
        {
            var account = _accountDB.GetAccountByCode(accountID);
            return View(account);
        }


        #region Chatting관련
        [AjaxOnly]
        public ActionResult LoginAccountsView()
        {
            return View();
        }

        [AjaxOnly]
        public ActionResult LoginAccounts()
        {
            return View();
        }
        
        [AjaxOnly]
        public ActionResult LoginAccountsList(string searchStr)
        {
            var loginAccounts = _accountDB.GetLoginAccounts();

            if (!string.IsNullOrEmpty(searchStr))
            {
                loginAccounts = loginAccounts.Where(m => m.Account.AccountName.Contains(searchStr) || m.Account.Email.Contains(searchStr)).ToList();
            }
            ViewBag.SearchStr = searchStr;
            var ids = loginAccounts.Select(m => m.AccountID).ToList();
            var accounts = _accountDB.GetAccountsByCodes(ids);
            ViewBag.Accounts = accounts;
            return View(loginAccounts);
        }

        [AjaxOnly]
        public ActionResult LoginAccountsOrganization()
        {
            var loginAccountCounter = _accountDB.GetLoginAccounts().Count();
            ViewBag.LoginAccountCounter = loginAccountCounter;
            return View();
        }


        [AjaxOnly]
        public ActionResult LoginAccountsOrganizationDeptTree(int deptID)
        {
            //deptID = 0 최상위 부서들 호출
            var depts = _accountDB.GetDepartmentsByParentCode(deptID);
            var deptIDs = depts.Select(m => m.ID).ToList();
            var childCheckDepartment = _accountDB.GetChildCheckDepartment(deptIDs);
            ViewBag.ChildCheckDepartment = childCheckDepartment;

            var accounts = _accountDB.GetAccountsByDepartmentCode(deptID);
            accounts = accounts.Where(m => m.StateFlag && m.DepartmentID == deptID);
            ViewBag.Accounts = accounts.ToList();
            var loginAccounts = _accountDB.GetLoginAccounts();
            ViewBag.LoginAccounts = loginAccounts;

            return View(depts);
        }

        
        public ActionResult ChatRoom(int roomID, int? accountID)
        {
            var room = _chatDB.GetRoomServiceByCode(roomID);
            if (room != null)
            {
                ViewBag.AccountID = accountID;
            }
            else
            {
                ViewBag.Message = _Language.Get("이미 대화방이 폐쇄되었습니다");
            }
            return View(room);
        }

        [AjaxOnly]
        public ActionResult MessangerLoginAccount(int roomID)
        {
            var room = _chatDB.GetRoomServiceByCode(roomID);
            //AccountState == 2 거절한 직원도 다시 리스트업 해야함
            var ids = room.RoomAccount.Where(m => m.AccountState != 2).Select(m => m.AccountID).ToList();
            var loginAccounts = _accountDB.GetLoginAccounts();
            loginAccounts = loginAccounts.Where(m => !ids.Contains(m.AccountID)).ToList();
            var accountIDs = loginAccounts.Select(m => m.AccountID).ToList();
            var accounts = _accountDB.GetAccountsByCodes(accountIDs);
            ViewBag.Accounts = accounts;
            return View(loginAccounts);
        }

        [AjaxOnly]
        public ActionResult RoomInfoView(int roomID)
        {
            var room = _chatDB.GetRoomServiceByCode(roomID);
            var ids = room.RoomAccount.Select(m => m.AccountID).ToList();
            var accounts = _accountDB.GetAccountsByCodes(ids);
            ViewBag.Accounts = accounts;
            return View(room);
        }

        [HttpPost]
        public FileResult DownloadZipFiles(int roomID, string attachIDs)
        {
            string boardStr = "/No_" + roomID;
            string fpath = Server.MapPath("~/UploadResource/ChatRoom" + boardStr);
            bool exists_SubFolder = Directory.Exists(fpath);
            if (!exists_SubFolder)
            {
                Directory.CreateDirectory(fpath);
            }

            var fileName = string.Format("{0}_Files.zip", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
            var tempOutPutPath = Server.MapPath(Url.Content("/UploadResource/ChatRoom/No_" + roomID + "/")) + fileName;

            using (ZipOutputStream s = new ZipOutputStream(System.IO.File.Create(tempOutPutPath)))
            {
                s.SetLevel(9); // 0-9, 9 being the highest compression  

                byte[] buffer = new byte[4096];

                List<int> attachIDLists = new List<int>();
                if (!string.IsNullOrEmpty(attachIDs))
                {
                    List<string> listofIDs = attachIDs.Split(',').ToList();
                    attachIDLists = listofIDs.Select(m => int.Parse(m)).ToList();
                }

                var filePaths = _chatDB.GetAttachmentsOfRoomService(roomID, attachIDLists);
                List<string> files = new List<string>();

                foreach (var item in filePaths)
                {
                    files.Add(Server.MapPath(item));
                }

                for (int i = 0; i < files.Count; i++)
                {
                    ZipEntry entry = new ZipEntry(Path.GetFileName(files[i]))
                    {
                        DateTime = DateTime.Now,
                        IsUnicodeText = true
                    };
                    s.PutNextEntry(entry);

                    using (FileStream fs = System.IO.File.OpenRead(files[i]))
                    {
                        int sourceBytes;
                        do
                        {
                            sourceBytes = fs.Read(buffer, 0, buffer.Length);
                            s.Write(buffer, 0, sourceBytes);
                        } while (sourceBytes > 0);
                    }
                }
                s.Finish();
                s.Flush();
                s.Close();

            }

            byte[] finalResult = System.IO.File.ReadAllBytes(tempOutPutPath);
            if (System.IO.File.Exists(tempOutPutPath))
                System.IO.File.Delete(tempOutPutPath);

            if (finalResult == null || !finalResult.Any())
                throw new Exception(String.Format("No Files found with Image"));

            return File(finalResult, "application/zip", fileName);
        }


        [HttpPost]
        public FileResult DownloadZipFile(int roomID)
        {

            string boardStr = "/No_" + roomID;
            string fpath = Server.MapPath("~/UploadResource/ChatRoom" + boardStr);
            bool exists_SubFolder = Directory.Exists(fpath);
            if (!exists_SubFolder)
            {
                Directory.CreateDirectory(fpath);
            }


            var fileName = string.Format("{0}_Files.zip", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
            var tempOutPutPath = Server.MapPath(Url.Content("/UploadResource/ChatRoom/No_" + roomID + "/")) + fileName;

            using (ZipOutputStream s = new ZipOutputStream(System.IO.File.Create(tempOutPutPath)))
            {
                s.SetLevel(9); // 0-9, 9 being the highest compression  

                byte[] buffer = new byte[4096];

                var filePaths = _chatDB.GetAttachmentsOfRoomServiceByRoomCode(roomID);
                List<string> files = new List<string>();
                foreach (var item in filePaths)
                {
                    files.Add(Server.MapPath(item));
                }

                for (int i = 0; i < files.Count; i++)
                {
                    ZipEntry entry = new ZipEntry(Path.GetFileName(files[i]))
                    {
                        DateTime = DateTime.Now,
                        IsUnicodeText = true
                    };
                    s.PutNextEntry(entry);

                    using (FileStream fs = System.IO.File.OpenRead(files[i]))
                    {
                        int sourceBytes;
                        do
                        {
                            sourceBytes = fs.Read(buffer, 0, buffer.Length);
                            s.Write(buffer, 0, sourceBytes);
                        } while (sourceBytes > 0);
                    }
                }
                s.Finish();
                s.Flush();
                s.Close();

            }

            byte[] finalResult = System.IO.File.ReadAllBytes(tempOutPutPath);
            if (System.IO.File.Exists(tempOutPutPath))
                System.IO.File.Delete(tempOutPutPath);

            if (finalResult == null || !finalResult.Any())
                throw new Exception(String.Format("No Files found with Image"));

            return File(finalResult, "application/zip", fileName);
        }

        [HttpPost]
        public FileResult Download(int id)
        {
            string filePath = "";
            string fileName = "";

            var file = _chatDB.GetAttachmentOfRoomService(id);
            filePath = file.FilePath;
            fileName = file.FileName;

            var tempOutPutPath = Server.MapPath(Url.Content(filePath));
            byte[] finalResult = System.IO.File.ReadAllBytes(tempOutPutPath);

            if (finalResult == null || !finalResult.Any())
                throw new Exception(String.Format("No Files found with Image"));

            return File(finalResult, "application/plain", fileName);
        }

        [AjaxOnly]
        public ActionResult FileUpload(int roomID, int accountID)
        {
            ViewBag.RoomID = roomID;
            ViewBag.AccountID = accountID;
            return View();
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult FileUpload(IEnumerable<HttpPostedFileBase> files, string fileNames, int roomID, int accountID)
        {
            try
            {
                string[] chkFileName = fileNames.Split(',');
                string fileName = "";
                int chkFirst = 0;


                if (files != null)
                {
                    string boardStr = "/No_" + roomID;
                    string fpath = Server.MapPath("~/UploadResource/ChatRoom" + boardStr);
                    bool exists_SubFolder = Directory.Exists(fpath);
                    if (!exists_SubFolder)
                    {
                        Directory.CreateDirectory(fpath);
                    }

                    var rcID = _chatDB.GetRoomAccountId(roomID, accountID);

                    foreach (var file in files)
                    {
                        if (file != null && file.ContentLength > 0)
                        {
                            fileName = Path.GetFileName(file.FileName);
                            int delFileChk = 0;
                            for (int i = 0; i < chkFileName.Length; i++)
                            {
                                if (fileName == chkFileName[i].ToString())
                                {
                                    delFileChk = delFileChk + 1;
                                }
                            }

                            if (delFileChk == 0)
                            {
                                bool chkExist = true;
                                string newFileName = Path.GetFileNameWithoutExtension(file.FileName);
                                newFileName = newFileName.Replace(".", "_");
                                newFileName = Server.UrlDecode(newFileName);
                                string filExt = Path.GetExtension(file.FileName);
                                fileName = newFileName + filExt;

                                string filePath = Server.MapPath("~/UploadResource/ChatRoom" + boardStr + "/" + fileName);
                                int i = 0;

                                while (chkExist)
                                {
                                    bool existFile = System.IO.File.Exists(filePath);
                                    if (!existFile)
                                    {
                                        file.SaveAs(filePath);
                                        chkExist = false;

                                        RoomAccountAttachment ra = new RoomAccountAttachment
                                        {
                                            RoomAccountID = rcID,
                                            FilePath = "/UploadResource/ChatRoom" + boardStr + "/" + fileName,
                                            FileName = fileName
                                        };
                                        _chatDB.AddRoomAccountAttachment(ra);

                                        if (chkFirst == 0)
                                        {
                                            chkFirst = ra.ID;//첫번째 저장되는ID 기억해서 이번호 이후부터 마지막까지 표시
                                        }
                                    }

                                    i = i + 1;
                                    //파일명에 _i를 더함
                                    fileName = newFileName + "_" + i + filExt;
                                    filePath = Server.MapPath("~/UploadResource/ChatRoom" + boardStr + "/" + fileName);
                                }
                            }



                        }
                    }


                }

                string s = "closeUpload(" + chkFirst + ");";
                return JavaScript(s);
            }
            catch
            {
            }

            return View();
        }
        #endregion

        [AjaxOnly]
        [HttpPost]
        public string CheckAuthWindow(string menuID)
        {
            string result = "false";
            if (Int32.TryParse(menuID, out int numValue))
            {
                if (numValue != 0)
                {
                    var chk = _authDB.CheckAuthWindow(numValue, _accountID);
                    if (chk)
                    {
                        result = "true";
                    }
                }
                else
                {
                    result = "true";
                }
            }
            return result;
        }

        [AjaxOnly]
        [HttpPost]
        public void ChangeUI(string mdioption)
        {

            HttpCookie cookie = Request.Cookies["_mdioption"];
            if (cookie != null)
            {
                Response.Cookies.Remove("_mdioption");
                cookie.Expires = DateTime.Now.AddDays(-10);
                cookie.Value = null;
                Response.SetCookie(cookie);

                HttpCookie newCookie = new HttpCookie("_mdioption")
                {
                    Value = mdioption,
                    Expires = DateTime.Now.AddDays(10)
                };
                Response.SetCookie(newCookie);
            }
            else
            {
                cookie = new HttpCookie("_mdioption")
                {
                    Value = mdioption,
                    Expires = DateTime.Now.AddDays(15)
                };
                Response.Cookies.Add(cookie);
            }

        }

        [AjaxOnly]
        [HttpPost]
        public void ChangeMenuUI(string menuoption)
        {

            HttpCookie cookie = Request.Cookies["_menuoption"];
            if (cookie != null)
            {
                Response.Cookies.Remove("_menuoption");
                cookie.Expires = DateTime.Now.AddDays(-10);
                cookie.Value = null;
                Response.SetCookie(cookie);

                HttpCookie newCookie = new HttpCookie("_menuoption")
                {
                    Value = menuoption,
                    Expires = DateTime.Now.AddDays(10)
                };
                Response.SetCookie(newCookie);
            }
            else
            {
                cookie = new HttpCookie("_menuoption")
                {
                    Value = menuoption,
                    Expires = DateTime.Now.AddDays(15)
                };
                Response.Cookies.Add(cookie);
            }
            

        }

        [AjaxOnly]
        [HttpPost]
        public void ChangeInitPage(string menuID)
        {
            HttpCookie cookie = Request.Cookies["initPage"];
            if (cookie != null)
            {
                Response.Cookies.Remove("initPage");
                cookie.Expires = DateTime.Now.AddDays(-10);
                cookie.Value = null;
                Response.SetCookie(cookie);

                HttpCookie newCookie = new HttpCookie("initPage")
                {
                    Value = menuID,
                    Expires = DateTime.Now.AddDays(10)
                };
                Response.SetCookie(newCookie);
            }
            else
            {
                cookie = new HttpCookie("initPage")
                {
                    Value = menuID,
                    Expires = DateTime.Now.AddDays(15)
                };
                Response.Cookies.Add(cookie);
            }
            
        }

        [HttpPost]
        [AllowAnonymous]
        public string CheckConnection()
        {
            string result = "success";
            //if (Session["accountCode"] == null)
            //{
            //    result = "fail";
            //}
            //else
            //{
            //    int accountID = (Int32)Session["accountCode"];
            //    if (accountID == 0)
            //    {
            //        result = "fail";
            //    }
            //    else
            //    {
            //        try
            //        {
            //            _accountDB.CheckDateLoginAccount(accountID);
            //        }
            //        catch
            //        {
            //            result = "fail";
            //        }
            //    }
            //}

            return result;
        }


        [AjaxOnly]
        public ActionResult Clear()
        {
            return View();
        }

        [AjaxOnly]
        public string ChangeLanguage(string language)
        {
            string chk = "fail";

            //추가개발건 2021-05-20 언어설정 DB로 구조변경
            var account = _accountDB.GetAccountByCode(_accountID);
            account.Language = language;
            _accountDB.EditAccount(account, false, _accountID);
            LCookie = language;

            HttpCookie languageCookie = Request.Cookies["Language"];
            if (languageCookie == null)
            {
                HttpCookie langCookie = new HttpCookie("Language")
                {
                    Value = language,
                    Expires = DateTime.Now.AddDays(10)
                };
                Response.SetCookie(langCookie);
            }
            else
            {
                HttpCookie saveIDCookie = new HttpCookie("Language");
                Response.Cookies.Remove("Language");
                saveIDCookie.Expires = DateTime.Now.AddDays(-10);
                saveIDCookie.Value = null;
                Response.SetCookie(saveIDCookie);

                HttpCookie langCookie = new HttpCookie("Language")
                {
                    Value = language,
                    Expires = DateTime.Now.AddDays(10)
                };
                Response.SetCookie(langCookie);
            }

            chk = "success";

            return chk;
        }

    }
}