using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace NGI.Web.Filters
{
    public class LoginCheck : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var sessionChk = filterContext.HttpContext.Session["accountCode"];
            bool chk = false;
            if (sessionChk == null)
            {
                chk = true;
            }
            else
            {
                string chkLogin = (string)filterContext.HttpContext.Session["accountCode"].ToString();
                if (chkLogin == "0")
                {
                    chk = true;
                }
            }

            if (chk)
            {
                var httpContext = filterContext.HttpContext;
                var request = httpContext.Request;
                var returnUrl = HttpUtility.UrlEncode(request.Url.ToString());

                filterContext.Result = new RedirectToRouteResult(
                    new RouteValueDictionary(
                       new
                       {
                           controller = "Account",
                           action = "Login",
                           returnUrl = returnUrl
                       })
                   );

            }
        }
    }
}