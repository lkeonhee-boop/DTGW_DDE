using NGI.Common.Enums;
using NGI.Core.Models;
using NGI.Core.WebInterfaces;
using NGI.Web.Filters;
using PagedList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NGI.Web.Controllers
{
    [LoginCheck]
    public class AuthManagerController : BaseController
    {
        private readonly IServiceAuth _authDB;
        private readonly IAccount _accountDB;
        private readonly IServiceMenu _menuDB;
        public AuthManagerController(IServiceAuth authDB, IAccount accountDB, IServiceMenu menuDB)
        {
            _authDB = authDB;
            _accountDB = accountDB;
            _menuDB = menuDB;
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
        public ActionResult CreateAccountGroup()
        {
            AccountGroup group = new AccountGroup
            {
                FixedAuthority = false,
                IsAdmin = false,
                StateFlag = true
            };
            return View(group);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.생성, DirectObject = (int)ServiceDirectObject.그룹)]
        public ActionResult CreateAccountGroup(AccountGroup group)
        {
            if (ModelState.IsValid)
            {
                _accountDB.AddAccountGroup(group, true, _accountID);
                string s = "AfterCreateEdit(" + group.ID + ");";
                return JavaScript(s);
            }

            return View(group);
        }

        [AjaxOnly]
        public ActionResult EditAccountGroup(int groupID)
        {
            var group = _accountDB.GetAccountGroupByCode(groupID);
            return View(group);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.그룹)]
        public ActionResult EditAccountGroup(AccountGroup group)
        {
            if (ModelState.IsValid)
            {
                _accountDB.EditAccountGroup(group, true, _accountID);
                string s = "AfterCreateEdit(" + group.ID + ");";
                return JavaScript(s);
            }

            return View(group);
        }


        #region 그룹권한 텝

        [AjaxOnly]
        public ActionResult AuthGroup()
        {
            ViewBag.MenuAuth = CheckAuth("Index");
            int firstGroupID = _accountDB.GetFirstAccountGroupID();
            ViewBag.FirstGroupID = firstGroupID;
            return View();
        }

        [AjaxOnly]
        public ActionResult AccountGroupList(string searchStr)
        {
            var groups = _accountDB.GetAccountGroupAll();
            if (!string.IsNullOrEmpty(searchStr))
            {
                groups = groups.Where(m => m.AccountGroupName.Contains(searchStr)).ToList();
            }
            ViewBag.SearchStr = searchStr;
            return View(groups);
        }

        [AjaxOnly]
        public ActionResult GroupControllView(int groupID)
        {
            var group = _accountDB.GetAccountGroupByCode(groupID);
            return View(group);
        }

        [AjaxOnly]
        public ActionResult ControllAccountByGroup(int groupID)
        {
            ViewBag.GroupID = groupID;

            ViewBag.MenuAuth = CheckAuth("Index");
            var fixedGroup = _accountDB.GetAccountGroupByCode(groupID).FixedAuthority;
            ViewBag.FixedGroup = fixedGroup;

            return View();
        }

        [AjaxOnly]
        public ActionResult ControllAccountByGroupSelectedAccounts(int? page, int groupID, string searchStr)
        {
            if (page == null || page == 0) { page = 1; }
            ViewBag.page = page;

            ViewBag.GroupID = groupID;

            var selectedAccounts = _accountDB.GetAccountsByGroupCode(groupID);

            if (!string.IsNullOrEmpty(searchStr)) {
                selectedAccounts = selectedAccounts.Where(m => m.AccountName.Contains(searchStr));
            }
            ViewBag.SearchStr = searchStr;

            int totalCount = selectedAccounts.Count();
            ViewBag.totalCount = totalCount;
            int pageSize = 10; // (pageCount ?? 10); 10-20-50-100
            int pageNumber = (page ?? 1);
            int maxPage = (totalCount / pageSize) + (totalCount % pageSize > 0 ? 1 : 0);
            ViewBag.MaxPage = maxPage;

            return View(selectedAccounts.ToPagedList(pageNumber, pageSize));
        }

        [AjaxOnly]
        public ActionResult ControllAccountByGroupAccountsAll(int? page, int groupID, string searchStr) {
            if (page == null || page == 0) { page = 1; }
            ViewBag.page = page;

            ViewBag.GroupID = groupID;

            var accounts = _accountDB.GetAccountQueryableAll();
            if (!string.IsNullOrEmpty(searchStr))
            {
                accounts = accounts.Where(m => m.AccountName.Contains(searchStr));
            }
            ViewBag.SearchStr = searchStr;

            int totalCount = accounts.Count();
            ViewBag.totalCount = totalCount;
            int pageSize = 10; // (pageCount ?? 10); 10-20-50-100
            int pageNumber = (page ?? 1);
            int maxPage = (totalCount / pageSize) + (totalCount % pageSize > 0 ? 1 : 0);
            ViewBag.MaxPage = maxPage;

            return View(accounts.ToPagedList(pageNumber, pageSize));
        }

        [AjaxOnly]
        public ActionResult ControllMenuByGroup(int groupID)
        {
            ViewBag.MenuAuth = CheckAuth("Index");
            var selectedMenus = _menuDB.GetGroupMenuAuthsByGroupCode(groupID);
            ViewBag.Menus = _menuDB.GetClickMenusUseAll();

            var fixedGroup = _accountDB.GetAccountGroupByCode(groupID).FixedAuthority;
            ViewBag.FixedGroup = fixedGroup;
            return View(selectedMenus);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.그룹권한)]
        public void AddAccountsToGroup(string[] idKey, int groupID)
        {
            _authDB.AddAccountsToGroup(idKey, groupID, true, _accountID);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.그룹권한)]
        public void DeleteAccountsFromGroup(string[] idKey, int groupID)
        {
            _authDB.DeleteAccountsFromGroup(idKey, true, _accountID);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.그룹권한)]
        public void AddMenusToGroup(string[] idKey, int groupID)
        {
            _authDB.AddMenusToGroup(idKey, groupID, true, _accountID);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.그룹권한)]
        public void DeleteMenusFromGroup(string[] idKey, int groupID)
        {
            _authDB.DeleteMenusFromGroup(idKey, groupID, true, _accountID);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.그룹권한)]
        public void UpdateGroupMenuAuth(int gmaID, bool createAuth, bool updateAuth, bool deleteAuth)
        {
            _authDB.UpdateGroupMenuAuth(gmaID, createAuth, updateAuth, deleteAuth, true, _accountID);
        }

        #endregion

        #region 메뉴권한 텝
        [AjaxOnly]
        public ActionResult AuthMenu()
        {
            int firstMenuID = _menuDB.GetFirstClickMenuID();
            ViewBag.FirstMenuID = firstMenuID;
            return View();
        }

        [AjaxOnly]
        public ActionResult MenuList()
        {
            var menus = _menuDB.GetClickMenusUseAll();
            return View(menus);
        }

        [AjaxOnly]
        public ActionResult MenuControllView(int menuID)
        {
            var menu = _menuDB.GetMenuByCode(menuID);
            return View(menu);
        }

        [AjaxOnly]
        public ActionResult ControllGroupByMenu(int menuID)
        {
            ViewBag.MenuAuth = CheckAuth("Index");
            var selectedGroups = _menuDB.GetGroupsByMenuCode(menuID);
            var groups = _accountDB.GetAccountGroupAll();
            ViewBag.GroupList = groups;
            ViewBag.MenuID = menuID;

            return View(selectedGroups);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.그룹권한)]
        public void AddGroupsToMenu(string[] idKey, int menuID)
        {
            _authDB.AddGroupsToMenu(idKey, menuID, true, _accountID);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.그룹권한)]
        public void DeleteGroupsFromMenu(string[] idKey, int menuID)
        {
            _authDB.DeleteGroupsFromMenu(idKey, menuID, true, _accountID);
        }

        #endregion
    }
}