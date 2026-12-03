using NGI.Core;
using NGI.Web.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace NGI.Web.Filters
{
    public class CheckAuthAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            string actionName = filterContext.ActionDescriptor.ActionName;
            string controllerName = filterContext.ActionDescriptor.ControllerDescriptor.ControllerName;

            var accountID = (int)(filterContext.Controller as BaseController).ViewBag.USERID;
            var chk = false;
            using (var _db = new GroupwareEntities())
            {
                var groupID = _db.Account.Where(m => m.ID == accountID).Select(m => m.AccountGroupID).FirstOrDefault();
                if (groupID != 0)
                {
                    chk = _db.GroupMenuAuth.Where(m => m.Menu.ControllerName == controllerName && m.Menu.ActionName == actionName && m.AccountGroupID == groupID && m.AccountGroup.StateFlag).Any();
                }
            }

            if (!chk)
            {
                var action = filterContext.ActionDescriptor;

                if (!action.IsDefined(typeof(AllowAnonymousAttribute), true))
                {
                    filterContext.Result = new RedirectToRouteResult(
                    new RouteValueDictionary(
                       new
                       {
                           controller = "Hurdles",
                           action = "Error",
                           errorState = "noPermission"
                       })
                   );


                }

            }
        }

    }
}