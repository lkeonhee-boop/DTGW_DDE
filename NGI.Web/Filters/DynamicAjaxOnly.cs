using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace NGI.Web.Filters
{
    public class DynamicAjaxOnly : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var cookie = filterContext.HttpContext.Request.Cookies["_mdioption"];

            if (cookie == null)
            {
                cookie = new HttpCookie("_mdioption")
                {
                    Value = "0",
                    Expires = DateTime.Now.AddDays(15)
                };

                filterContext.HttpContext.Response.Cookies.Add(cookie);
            }
            else
            {
                if (cookie.Value == "1")
                {
                    string param1 = filterContext.HttpContext.Request.QueryString["doctype"];
                    string param2 = filterContext.HttpContext.Request.QueryString["refno"];
                    string param3 = filterContext.HttpContext.Request.QueryString["linktype"];
                    if (!string.IsNullOrEmpty(param3))
                    {
                        cookie = new HttpCookie("_mdioption")
                        {
                            Value = "0",//fixed Menu
                            Expires = DateTime.Now.AddDays(15)
                        };
                        filterContext.HttpContext.Response.Cookies.Add(cookie);

                        switch (param3)
                        {
                            case "1":
                                filterContext.Result = new RedirectToRouteResult(
                                    new RouteValueDictionary(
                                       new
                                       {
                                           controller = "Approval",
                                           action = "Index",
                                           doctype = param1,
                                           refno = param2
                                       })
                                   );
                                break;
                            case "2":
                                filterContext.Result = new RedirectToRouteResult(
                                    new RouteValueDictionary(
                                       new
                                       {
                                           controller = "ApprovalLink",
                                           action = "Index",
                                           refno = param2
                                       })
                                   );
                                break;
                            case "3":
                                filterContext.Result = new RedirectToRouteResult(
                                    new RouteValueDictionary(
                                       new
                                       {
                                           controller = "ApprovalLink",
                                           action = "DocumentView",
                                           refno = param2
                                       })
                                   );
                                break;
                        }

                    }
                    else
                    {
                        if (!filterContext.HttpContext.Request.IsAjaxRequest() && !filterContext.IsChildAction)
                        {
                            filterContext.Result = new RedirectToRouteResult(
                            new RouteValueDictionary(
                               new
                               {
                                   controller = "Hurdles",
                                   action = "Error",
                                   errorState = "ajaxOnly"
                               })
                           );
                        }



                    }

                }
            }
        }
    }
}