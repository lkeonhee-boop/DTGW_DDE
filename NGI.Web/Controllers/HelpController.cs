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
    public class HelpController : BaseController
    {
        private readonly IServiceAuth _authDB;
        private readonly IHelp _helpDB;
        public HelpController(IServiceAuth authDB, IHelp helpDB)
        {
            _authDB = authDB;
            _helpDB = helpDB;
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
        public ActionResult SearchingHelpList(string searchStr)
        {
            var helps = _helpDB.GetHelpAll();
            helps = helps.Where(m => m.Name.Contains(searchStr) || m.Content.Contains(searchStr));
            ViewBag.SearchStr = searchStr;
            var helpsList = helps.OrderBy(m => m.HelpGroupID).ThenBy(m => m.OrderNo).ToList();
            return View(helpsList);
        }

        [AjaxOnly]
        public ActionResult HelpGroupList(string searchStr)
        {
            if (!string.IsNullOrEmpty(searchStr))
            {
                return RedirectToAction("SearchingHelpList", "Help", new { searchStr });
            }

            var topHelpGroups = _helpDB.GetTopHelpGroups();

            var groupIDs = topHelpGroups.Select(m => m.ID).ToList();
            var menuChildExistChkList = _helpDB.GetChildCheckList(groupIDs);
            ViewBag.ChildExistChkList = menuChildExistChkList;
            return View(topHelpGroups);
        }

        [AjaxOnly]
        public ActionResult HelpGroupSubList(int groupID)
        {
            ViewBag.GroupID = groupID;
            var groups = _helpDB.GetHelpGroupsByParentCode(groupID);
            var groupIDs = groups.Select(m => m.ID).ToList();
            var menuChildExistChkList = _helpDB.GetChildCheckList(groupIDs);
            ViewBag.ChildExistChkList = menuChildExistChkList;

            return View(groups);
        }

        [AjaxOnly]
        public ActionResult HelpList(int groupID)
        {
            var helps = _helpDB.GetHelpsByGroupCode(groupID);
            return View(helps);
        }

        [AjaxOnly]
        public ActionResult HelpView(int helpID)
        {
            var help = _helpDB.GetHelpByCode(helpID);
            return View(help);
        }

        [AjaxOnly]
        public ActionResult Clear()
        {
            return View();
        }

    }
}