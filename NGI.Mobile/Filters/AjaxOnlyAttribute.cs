using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace NGI.Mobile.Filters
{
    public class AjaxOnlyAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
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