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
    public class VOCManagerController : BaseController
    {
        private readonly IAccount _db;
        private readonly IServiceAuth _authDB;
        private readonly IVocManager _vocDB;

        public VOCManagerController(IAccount db, IServiceAuth authDB, IVocManager vocDB)
        {
            _db = db;
            _authDB = authDB;
            _vocDB = vocDB;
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
        public ActionResult VOCManagerList()
        {
            var managers = _vocDB.GetVOCManagerListAll();

            return View(managers);
        }


        [AjaxOnly]
        [HttpPost]
        public void AddVOCManager(int[] idKey)
        {
            _vocDB.AddVOCManager(idKey);
        }

        [AjaxOnly]
        [HttpPost]
        public void DeleteVOCManager(int idKey)
        {
            _vocDB.DeleteVOCManager(idKey);
        }


    }
}