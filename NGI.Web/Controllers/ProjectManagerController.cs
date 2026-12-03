using NGI.Core.WebInterfaces;
using NGI.Web.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NGI.Web.Controllers
{
    [LoginCheck]
    public class ProjectManagerController : BaseController
    {
        private readonly IServiceAuth _authDB;
        private readonly IProject _projectDB;
        private readonly IProjectManager _projectManagerDB;
        public ProjectManagerController(IServiceAuth authDB, IProject projectDB, IProjectManager projectManagerDB)
        {
            _authDB = authDB;
            _projectDB = projectDB;
            _projectManagerDB = projectManagerDB;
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
    }
}