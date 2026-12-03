using NGI.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NGI.Mobile.Controllers
{
    public class BaseController : Controller
    {
        protected int _accountID = 0;
        protected string LCookie = "en-US";
        protected string _serverType = "";//LOCAL,QA,LIVE

        protected override void Initialize(System.Web.Routing.RequestContext requestContext)
        {
            base.Initialize(requestContext);

            if (Session["accountCode"] != null)
            {
                _accountID = (int)Session["accountCode"];
            }

            ViewBag.USERID = _accountID;

            // 설정 언어 체크
            //추가개발건 : 2021-05-20 직원별 언어설정 DB로 구조변경
            using (var db = new GroupwareEntities())
            {
                var account = db.Account.Find(_accountID);
                if (account != null)
                {
                    LCookie = account.Language;
                }
            }
            ViewBag.LCookie = LCookie;

            HttpCookie languageCookie = base.Request.Cookies["Language"];
            if (languageCookie == null)
            {
                languageCookie = new HttpCookie("Language")
                {
                    Value = LCookie,
                    Expires = DateTime.Now.AddDays(10)
                };
                Response.SetCookie(languageCookie);
            }
            else
            {
                HttpCookie saveLanguageCookie = new HttpCookie("Language");
                Response.Cookies.Remove("Language");
                saveLanguageCookie.Expires = DateTime.Now.AddDays(-10);
                saveLanguageCookie.Value = null;
                Response.SetCookie(saveLanguageCookie);

                HttpCookie langCookie = new HttpCookie("Language")
                {
                    Value = LCookie,
                    Expires = DateTime.Now.AddDays(10)
                };
                Response.SetCookie(langCookie);
            }

            //url
            string url = Request.Url.GetLeftPart(UriPartial.Authority);
            url = url.Replace("http://", "");
            url = url.Replace("https://", "");
            switch (url.ToLower())
            {
                case "localhost:7088":
                    _serverType = "LOCAL";
                    break;
                case "meacdev.jejudreamtower.com":
                    _serverType = "QA";
                    break;
                case "meac.jejudreamtower.com":
                    _serverType = "LIVE";
                    break;
            }

            ViewBag.ServerType = _serverType;

        }


        public string GetUserIP()
        {
            string VisitorsIPAddr = string.Empty;
            if (System.Web.HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"] != null)
            {
                VisitorsIPAddr = System.Web.HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"].ToString();
            }
            else if (System.Web.HttpContext.Current.Request.UserHostAddress.Length != 0)
            {
                VisitorsIPAddr = System.Web.HttpContext.Current.Request.UserHostAddress;
            }

            string myip = VisitorsIPAddr;
            return myip;
        }

    }
}