using NGI.Common.Enums;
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
    public class AccessAuthorityController : BaseController
    {
        private readonly IServiceAuth _authDB;
        private readonly IAccount _accountDB;
        public AccessAuthorityController(IServiceAuth authDB, IAccount accountDB)
        {
            _authDB = authDB;
            _accountDB = accountDB;
        }

        [DynamicAjaxOnly]
        [CheckAuth]
        public ActionResult Index()
        {
            var firstID = _accountDB.GetFirstAccountID();
            ViewBag.FirstID = firstID;
            return View();
        }

        [AjaxOnly]
        public ActionResult AccountList(int? page, string searchStr) {
            if (page == null || page == 0) { page = 1; }
            ViewBag.page = page;

            var accounts = _accountDB.GetAccountQueryableAll();
            if (!string.IsNullOrEmpty(searchStr))
            {
                accounts = accounts.Where(m => m.AccountName.Contains(searchStr) || m.Email.Contains(searchStr));
            }
            ViewBag.SearchStr = searchStr;

            int totalCount = accounts.Count();
            ViewBag.totalCount = totalCount;

            int pageSize = 10;//(pageCount ?? 5);
            int pageNumber = (page ?? 1);
            int maxPage = (totalCount / pageSize) + (totalCount % pageSize > 0 ? 1 : 0);
            ViewBag.MaxPage = maxPage;

            return View(accounts.ToPagedList(pageNumber, pageSize));
        }

        [AjaxOnly]
        public ActionResult AccessAuthorityView(int accountID)
        {
            var account = _accountDB.GetAccountByCode(accountID);

            var asta = account.ApprovalSecurityTypeAccount.FirstOrDefault();
            string securityLevel = "D";
            if (asta != null)
            {
                securityLevel = asta.ApprovalSecurityType.Name;
                if (securityLevel != "D")
                {
                    if (asta.IsSecurity)
                    {
                        securityLevel = securityLevel + "S";
                    }
                    else
                    {
                        securityLevel = securityLevel + "C";
                    }
                }
            }
            ViewBag.SecurityLevel = securityLevel;


            return View(account);
        }

        [AjaxOnly]
        public ActionResult PermissionAccessView(int accountID)
        {
            var deptAuths = _accountDB.GetDepartmentAuthoritiesByAccountCode(accountID);
            return View(deptAuths);
        }
        

        [AjaxOnly]
        public ActionResult DepartmentTreeView(int accountID)
        {
            ViewBag.AccountID = accountID;
            return View();
        }

        [AjaxOnly]
        public ActionResult DepartmentTree(int accountID, int deptID, string flag)
        {

            //deptID = 0 최상위 부서들 호출
            var depts = _accountDB.GetDepartmentsByParentCode(deptID);
            depts = depts.Where(m => m.StateFlag).ToList();

            var deptIDs = depts.Select(m => m.ID).ToList();
            var childCheckDepartment = _accountDB.GetChildCheckDepartment(deptIDs);
            ViewBag.ChildCheckDepartment = childCheckDepartment;

            //선택직원의 부서접근권한 리스트
            var account = _accountDB.GetAccountByCode(accountID);
            var deptAuths = account.DepartmentAuthority.ToList();
            ViewBag.DeptAuths = deptAuths;

            ViewBag.Flag = flag;

            return View(depts);
        }

        [AjaxOnly]
        public ActionResult AccessLevelView(int deptID, int accountID)
        {
            var account = _accountDB.GetAccountByCode(accountID);
            ViewBag.Account = account;

            //원래 자기부서인지 바뀐부서인지 체크 필요
            ViewBag.DeptID = deptID;

            var depts = _accountDB.GetParentDeptsByDefaultCode(deptID);
            return View(depts);
        }

        [AjaxOnly]
        [HttpPost]
        public string CheckDeptAuthority(int accountID, int deptID)
        {
            string result = "fail";
            //부모가 존재하는지 체크 >>> fail 리턴

            var chk = _accountDB.CheckParentDeptAuthorityByChildCode(accountID, deptID);
            if (chk)
            {
                result = "fail";
            }
            else
            {
                result = "success";
            }

            return result;
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.생성, DirectObject = (int)ServiceDirectObject.접근권한관리)]
        public string AddDeptAuthority(int accountID, int deptID)
        {
            string result = "fail";
            //부모-자식이 존재하면 모두 삭제처리 , 리턴값 부모존재:0/부모키, 자식존재 1
            string returnVal = _accountDB.AddDeptAuthority(accountID, deptID,true,_accountID);
            if (!string.IsNullOrEmpty(returnVal))
            {
                result = returnVal;
            }
            else
            {
                result = "success";
            }
            return result;
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.삭제, DirectObject = (int)ServiceDirectObject.접근권한관리)]
        public string DeleteDeptAuthority(int accountID, int deptID)
        {
            string result = "fail";
            _accountDB.DeleteDeptAuthority(accountID, deptID, true, _accountID);
            result = "success";
            return result;
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.접근권한관리)]
        public void EditAccessAuthority(int accountID, int accessLevel, string baseLevel, string flag)
        {
            _accountDB.EditAccessAuthority(accountID, accessLevel, baseLevel, flag, true, _accountID);
        }

    }
}