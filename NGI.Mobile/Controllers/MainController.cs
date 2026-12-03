using NGI.Core.WebInterfaces;
using NGI.Mobile.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NGI.Mobile.Controllers
{
    public class MainController : BaseController
    {
        private readonly IAccount _accountDB;
        private readonly IServiceMenu _menuDB;
        public MainController(IAccount accountDB, IServiceMenu menuDB)
        {
            _accountDB = accountDB;
            _menuDB = menuDB;
        }

        [AjaxOnly]
        public ActionResult HeaderMenu() {
            var account = _accountDB.GetAccountByCode(_accountID);
            string accountName = account.AccountName;
            ViewBag.AccountName = accountName;
            return View();
        }

        [AjaxOnly]
        public ActionResult Footer()
        {
            return View();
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
        public string ChangeLanguage(string language)
        {
            string chk = "fail";
            //추가개발건 : 2021-05-20 직원별 언어설정 DB로 구조변경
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