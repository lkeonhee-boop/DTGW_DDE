using NGI.Common.Enums;
using NGI.Common.Helpers;
using NGI.Common.Resources;
using NGI.Core.Models;
using NGI.Core.ViewModels;
using NGI.Core.WebInterfaces;
using NGI.Web.Filters;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using NETS.SSO.Client.AuthCheck;
using NETS.SSO.Client.Common;
using NETS.SSO.Client.Configuration;
using NETS.SSO.Client;
using NGI.Web.Models;
using NETS.SSO.MVC.Client.Web.SSO.ViewModels;

namespace NGI.Web.Controllers
{
    public class AccountController : BaseController
    {
        private readonly IAccount _db;
        private readonly IServiceAudit _auditDB;
        public AccountController(IAccount db, IServiceAudit auditDB)
        {
            _db = db;
            _auditDB = auditDB;
        }
        
        public ActionResult LogOff()
        {
            try
            {
                var toDay = DateTime.Now;
                var account = _db.GetAccountByCode(_accountID);
                //로그인 로그
                ServiceAudit audit = new ServiceAudit
                {
                    AccountID = _accountID,
                    Name = account.AccountName,
                    WhenDate = toDay,
                    WhereString = "LogOff",
                    DirectObject = (int)ServiceDirectObject.로그아웃,
                    Act = (int)ServiceAct.시행,
                    LogLevel = 1,
                    IPAddress = GetUserIP()
                };

                _auditDB.AddServiceAudit(audit);
                Session["accountCode"] = null;

                string returnUrlValue = "";
                switch (_serverType)
                {
                    case "LOCAL":
                        //local 배포시
                        return RedirectToAction("Login", "Account");
                    case "QA":
                        //qa 배포시
                        returnUrlValue = HttpUtility.UrlDecode("https://eacdev.jejudreamtower.com/Account/Login");
                        return Redirect("https://sso.jejudreamtower.com/portal/main.do?elogoff=true&returnURL=" + returnUrlValue);
                    case "LIVE":
                        //Live배포시
                        returnUrlValue = HttpUtility.UrlDecode("https://eac.jejudreamtower.com/Account/Login");
                        return Redirect("https://sso.jejudreamtower.com/portal/main.do?elogoff=true&returnURL=" + returnUrlValue);
                }
            }catch
            {
                string returnUrlValue = "";
                switch (_serverType)
                {
                    case "LOCAL":
                        //local 배포시
                        return RedirectToAction("Login", "Account");
                    case "QA":
                        //qa 배포시
                        returnUrlValue = HttpUtility.UrlDecode("https://eacdev.jejudreamtower.com/Account/Login");
                        return Redirect("https://sso.jejudreamtower.com/portal/main.do?elogoff=true&returnURL=" + returnUrlValue);
                    case "LIVE":
                        //Live배포시
                        returnUrlValue = HttpUtility.UrlDecode("https://eac.jejudreamtower.com/Account/Login");
                        return Redirect("https://sso.jejudreamtower.com/portal/main.do?elogoff=true&returnURL=" + returnUrlValue);
                }
            }
            return RedirectToAction("Login", "Account");
        }

        [AllowAnonymous]
        public ActionResult Login(string returnUrl)
        {

            //쿠키값 확인후 없으면 영어
            //추가개발건 : 2021-05-20 언어설정 DB로 구조변경
            var accountLang = _db.GetAccountByCode(_accountID);
            if (accountLang != null)
            {
                LCookie = accountLang.Language;
            }

            //쿠키값 확인후 SDI면 리디렉션
            HttpCookie cookie = Request.Cookies["_mdioption"];
            if (cookie == null)
            {
                cookie = new HttpCookie("_mdioption")
                {
                    Value = "0",
                    Expires = DateTime.Now.AddDays(15)
                };
                Response.Cookies.Add(cookie);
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
            else
            {
                var chkDate = DateTime.Now.AddDays(2);
                if (cookie2.Expires <= chkDate)
                {
                    Response.Cookies.Remove("_menuoption");
                    cookie2.Expires = DateTime.Now.AddDays(-10);
                    cookie2.Value = null;
                    Response.SetCookie(cookie2);

                    HttpCookie newCookie = new HttpCookie("_menuoption")
                    {
                        Value = "1",
                        Expires = DateTime.Now.AddDays(15)
                    };
                    Response.SetCookie(newCookie);
                }
            }

            if (Request.Browser.IsMobileDevice)
            {
                switch (_serverType)
                {
                    case "LOCAL":
                        return Redirect("http://localhost:7088/Account/Login");
                    case "QA":
                        //return Redirect("https://meacdev.jejudreamtower.com/Account/Login?returnUrl=" + returnUrl);
                        return Redirect("https://meacdev.jejudreamtower.com/Account/Login");
                    case "LIVE":
                        //return Redirect("https://meac.jejudreamtower.com/Account/Login?returnUrl=" + returnUrl);
                        return Redirect("https://meac.jejudreamtower.com/Account/Login");
                }
            }

            ViewBag.returnUrl = returnUrl;

            if (_serverType != "LOCAL") {
                //인증 부분은 qa 배포시 풀고 처리.
                //인증 체크하고, 인증이 유효하면 사용자 계정 만들어서 메인으로 이동,
                //인증이 유효하지 않으면 통합사이트로 이동(그때 리턴 URL정보 추가)
                //게시해서 테스트 해야함, Live 셋팅시 라이브 도메인으로 모두 변경해야함

                try
                {
                    HomeIndexViewModel model = new HomeIndexViewModel();

                    AuthCheck auth = new AuthCheck(Request, Response);
                    AuthStatus status = auth.CheckLogon();

                    if (status == AuthStatus.SSOFirstAccess)
                    {
                        // SSO 인증 검사 결과 사용자가 처음으로 이 웹 응용 프로그램을 요청한 경우이다.
                        // 이 경우는 현재 사용자가 사용하는 웹 브라우저가 SSO에 인증을 받았는지를 확인하기 위해서
                        // 하기의 TrySSO 메소드를 호출하여, SSO 인증 서버로 인증을 확인하기 위해서 웹 브라우저를 SSO 인증 서버에
                        // 있는 SSO 인증 확인 URL로 이동한다.
                        auth.TrySSO();
                        //이부분은 엔지아이테크 관여할 필요없음
                    }
                    else if (status == AuthStatus.SSOSuccess)
                    {
                        // SSO 인증 검사 결과가 성공하였기 때문에 HomeIndexViewModel에 정의되어 있는 
                        // SSO 인증 정보 수집 메소드를 호출한다.
                        model.SetSSOSuccessData(auth);
                        //그룹웨어로 이동
                        //CODE=0000113; ILOGINID=clean_brain; IUSERID=p53mi8tTYu8FXQbG4mlC8g==; LASTLOGONDT=20200319180543; PWDCHANGEDT=20200317174159; username=Sanghyun Noh;
                        string[] values = model.UserAttribute.Split(';');
                        //Response.Write("정상이동" + model.UserID + auth.UserInfoCollection["ICODE"]);

                        var empCode = auth.UserInfoCollection["ICODE"];
                        if (!string.IsNullOrEmpty(empCode))
                        {
                            var account = _db.GetAccountByEmpCode(empCode);
                            Session["accountCode"] = account.ID;
                            Session["chat"] = false;
                            if (!string.IsNullOrEmpty(returnUrl))
                            {
                                string returnUrlValue = HttpUtility.UrlDecode(returnUrl);
                                return Redirect(returnUrlValue);
                            }
                            else
                            {
                                return RedirectToAction("Index", "Main", new { initType = 1 });
                            }
                        }
                        else
                        {
                            Response.Write("인증정보는 있으나 EmpCode가 존재하지 않음");
                        }
                    }
                    else if (status == AuthStatus.SSOFail)
                    {
                        if (auth.ErrorCode == (int)AgentExceptionCode.NoException)
                        {
                            // 오류코드 확인 결과 특별한 이유 없이 인증에 실패했다는 것은 
                            // 사용자의 인증 상태가 로그오프되어 있다는 것이다. 이 경우는 
                            // 로그온 페이지로 이동한다.
                            //인증사이트로 이동

                            if (_serverType == "QA")
                            {
                                //qa 배포시
                                if (!string.IsNullOrEmpty(returnUrl))
                                {
                                    return Redirect("https://sso.jejudreamtower.com/portal/main.do?returnURL=" + returnUrl);
                                }
                                else {
                                    string returnUrlValue = HttpUtility.UrlEncode("https://eacdev.jejudreamtower.com/Account/Login");
                                    return Redirect("https://sso.jejudreamtower.com/portal/main.do?returnURL=" + returnUrlValue);
                                }
                            }
                            else {
                                //Live배포시
                                if (!string.IsNullOrEmpty(returnUrl))
                                {
                                    return Redirect("https://sso.jejudreamtower.com/portal/main.do?returnURL=" + returnUrl);
                                }
                                else {
                                    string returnUrlValue = HttpUtility.UrlEncode("https://eac.jejudreamtower.com/Account/Login");
                                    return Redirect("https://sso.jejudreamtower.com/portal/main.do?returnURL=" + returnUrlValue);
                                }
                            }
                        }
                        else
                        {

                            // SSO 인증 검사 결과가 실패하였기 때문에 적절한 오류 처리를 위해서
                            if (_serverType == "QA")
                            {
                                //qa 배포시
                                return Redirect("https://sso.jejudreamtower.com/nsso-authweb/logoff.do?ssosite=eacdev.jejudreamtower.com&returnURL=https%3A%2F%2Fsso.jejudreamtower.com%2Fportal%2Fmain.do%3FreturnURL%3Dhttps%253A%252F%252Feacdev.jejudreamtower.com");
                            }
                            else {
                                //Live배포시
                                return Redirect("https://sso.jejudreamtower.com/nsso-authweb/logoff.do?ssosite=eac.jejudreamtower.com&returnURL=https%3A%2F%2Fsso.jejudreamtower.com%2Fportal%2Fmain.do%3FreturnURL%3Dhttps%253A%252F%252Feac.jejudreamtower.com");
                            }   
                            //Response.Write(errorMessage);
                        }

                    }
                    else if (status == AuthStatus.SSOUnAvailable)
                    {
                        // 현재 인증 체크를 수행하였지만, SSO 서버가 서비스를 정상적으로 제공하지 못 하는 상황이다.
                        // 이 웹 응용 프로그램에서 제공하는 자체 로그온 기능으로 이동한다.
                        Response.Write("인증사이트가 이상함");
                    }
                }
                catch (AgentException aex)
                {
                    //HomeIndexViewModel errModel = new HomeIndexViewModel();
                    Response.Write(aex.ToString() + "////" + Request.Url + "////" + aex.ExceptionCode.ToString());
                }
            }
            

            return View();
        }

        [AllowAnonymous]
        [AjaxOnly]
        public ActionResult CheckLogin(string returnUrl) {
            LoginVM vm = new LoginVM
            {
                ReturnURL = returnUrl
            };

            if (Request.Cookies["saveID"] != null)
            {
                vm.Email = HttpUtility.UrlDecode(Request.Cookies["saveID"].Value.ToString());
                vm.RememberMe = true;
            }

            return View(vm);
        }


        [AllowAnonymous]
        [AjaxOnly]
        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult CheckLogin(LoginVM vm)
        {
            SetCookies(vm.Email, vm.RememberMe);
            bool returnValue = false;

            if (ModelState.IsValid)
            {
                var account = _db.GetAccountByLoginfo(vm.Email, Encrypts.EncryptSHA256(vm.Password));//QPlex 256
                if (account != null)
                {
                    var chk = _db.CheckLoginUser(account.ID);
                    var chk2 = 0;

                    string returnUrl = "/Main/Index?initType=1";

                    //1: 이미 로그인한 사용자가 있는경우
                    //2: 로그인한 사용자가 없는 경우
                    //3: 이미 로그인한 사용자가 있으나, 비밀키값이 맞는 경우
                    //4: 이미 로그인한 사용자가 있고, 비밀키값이 틀린 경우

                    if (chk && string.IsNullOrEmpty(vm.SecurityKey))
                    {
                        chk2 = 1;
                    }

                    if (!chk)
                    {
                        chk2 = 2;
                    }

                    if (!string.IsNullOrEmpty(vm.SecurityKey) && vm.SecurityKey == account.SecurityWord)
                    {
                        chk2 = 3;
                    }

                    if (!string.IsNullOrEmpty(vm.SecurityKey) && vm.SecurityKey != account.SecurityWord)
                    {
                        chk2 = 4;
                    }

                    switch (chk2)
                    {
                        case 1:
                            returnValue = true;
                            ModelState.AddModelError("Email", _Language.Get("이미 로그인한 정보가 있습니다"));
                            break;
                        case 2:
                        case 3:
                            Session["accountCode"] = account.ID;

                            Session["chat"] = false;

                            var toDay = DateTime.Now;
                            ServiceAudit audit = new ServiceAudit
                            {
                                AccountID = account.ID,
                                Name = account.AccountName,
                                WhenDate = toDay,
                                WhereString = "LogIn",
                                DirectObject = (int)ServiceDirectObject.로그인,
                                Act = (int)ServiceAct.시행,
                                LogLevel = 1,
                                IPAddress = GetUserIP()
                            };

                            _auditDB.AddServiceAudit(audit);

                            bool isMobile = false;
                            if (Request.Browser.IsMobileDevice)
                            {
                                isMobile = true;
                            }

                            _db.EditLoginAccount(account.ID, isMobile);

                            RefreshChatRoom(account.ID);//채팅룸 쓰레기 정리

                            if (!string.IsNullOrEmpty(vm.ReturnURL))
                            {
                                returnUrl = HttpUtility.UrlDecode(vm.ReturnURL);
                            }

                            ViewBag.callJavascript = string.Format("MoveUrl('{0}');", returnUrl);

                            break;
                        case 4:
                            returnValue = true;
                            ModelState.AddModelError("SecurityKey", _Language.Get("비밀키값이 틀렸습니다"));
                            break;
                    }
                }
                else
                {
                    //비밀번호가 틀린지 아이디가 존재하지 않는지 상세하게 기술
                    var stateInt = _db.CheckLoginFail(vm.Email, Encrypts.EncryptSHA256(vm.Password));
                    if (stateInt == 1)
                    {
                        ModelState.AddModelError("Email", _Language.Get("존재하지 않는 계정입니다"));
                    }
                    else {
                        ModelState.AddModelError("Password", _Language.Get("입력하신 암호가 틀립니다"));
                    }
                }
            }

            ViewBag.ReturnValue = returnValue;
            return View(vm);
        }

        private void RefreshChatRoom(int accountID)
        {
            //db 일자 지난것 정리
            //폴더 정리
            _db.RefreshChatRoom(accountID);
            var toDay = DateTime.Now;
            toDay = toDay.AddDays(-1);
            string fpath = Server.MapPath("~/UploadResource/ChatRoom");
            IEnumerable<string> dirList = Directory.EnumerateDirectories(fpath);
            foreach (string dir in dirList)
            {
                DirectoryInfo d = new DirectoryInfo(dir);
                if (d.LastWriteTime < toDay)
                {
                    bool existFolder = Directory.Exists(dir);
                    if (existFolder)
                    {
                        Directory.Delete(dir, true);
                    }
                }
            }
        }

        private void SetCookies(string id, bool? saveChk)
        {
            if (saveChk == true)
            {
                HttpCookie saveIDCookie = new HttpCookie("saveID")
                {
                    Value = HttpUtility.UrlEncode(id),
                    Expires = DateTime.Now.AddDays(10)
                };
                Response.SetCookie(saveIDCookie);
            }
            else
            {
                HttpCookie saveIDCookie = new HttpCookie("saveID");
                Response.Cookies.Remove("saveID");
                saveIDCookie.Expires = DateTime.Now.AddDays(-10);
                saveIDCookie.Value = null;
                Response.SetCookie(saveIDCookie);
            }

        }

        [AjaxOnly]
        public string ChangeLanguage(string language)
        {
            string chk = "fail";
            //추가개발건 2021-05-20 언어설정 DB로 구조변경
            var account = _db.GetAccountByCode(_accountID);
            account.Language = language;
            _db.EditAccount(account, false, _accountID);
            LCookie = language;

            chk = "success";

            return chk;
        }

    }
}