using NGI.Common.Enums;
using NGI.Common.Resources;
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
    public class DepartmentController : BaseController
    {
        private readonly IServiceAuth _authDB;
        private readonly IAccount _accountDB;
        public DepartmentController(IServiceAuth authDB, IAccount accountDB)
        {
            _authDB = authDB;
            _accountDB = accountDB;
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

        #region 부서관리 텝
        [AjaxOnly]
        public ActionResult DepartmentTab()
        {
            ViewBag.MenuAuth = CheckAuth("Index");
            return View();
        }

        [AjaxOnly]
        public ActionResult DeptPath(int deptID)
        {
            var dept = _accountDB.GetDepartmentByCode(deptID);

            if (dept != null)
            {
                if (dept.TreeLevel > 0)
                {
                    string[] parts = dept.DirectLine.Split('/');
                    List<int> deptIDs = new List<int>();
                    for (int i = 0; i < parts.Count(); i++)
                    {
                        int id = Convert.ToInt32(parts[i].Replace("p", ""));
                        deptIDs.Add(id);
                    }
                    ViewBag.Departments = _accountDB.GetDepartmentsByCodes(deptIDs);
                }
            }
            return View(dept);
        }

        [AjaxOnly]
        public ActionResult DeptDepartmentTree(int deptID)
        {
            var depts = _accountDB.GetDepartmentsByParentCode(deptID);
            var deptIDs = depts.Select(m => m.ID).ToList();
            var childCheckDepartment = _accountDB.GetChildCheckDepartment(deptIDs);
            ViewBag.ChildCheckDepartment = childCheckDepartment;
            return View(depts);
        }

        [AjaxOnly]
        public ActionResult DeptListView(int? page, int deptID, string searchingStr)
        {
            if (page == null || page == 0) { page = 1; }
            ViewBag.page = page;
            ViewBag.SearchingStr = searchingStr;
            ViewBag.DeptID = deptID;

            var dept = _accountDB.GetDepartmentByCode(deptID);
            string titleName = _Language.Get("최상위");
            bool parentStateFlag = true;
            if (dept != null)
            {
                titleName = dept.DepartmentName;
                parentStateFlag = dept.StateFlag;
            }
            ViewBag.TitleName = titleName;
            ViewBag.ParentStateFlag = parentStateFlag;

            var depts = _accountDB.GetChildDepartmentsByParentCode(deptID);

            if (!string.IsNullOrEmpty(searchingStr))
            {
                depts = depts.Where(m => m.DepartmentName.Contains(searchingStr)).OrderBy(m => m.OrderNo);
            }

            int totalCount = depts.Count();
            ViewBag.totalCount = totalCount;

            int pageSize = 10;//(pageCount ?? 5);
            int pageNumber = (page ?? 1);
            int maxPage = (totalCount / pageSize) + (totalCount % pageSize > 0 ? 1 : 0);
            ViewBag.MaxPage = maxPage;

            return View(depts.ToPagedList(pageNumber, pageSize));
        }
        [AjaxOnly]
        public ActionResult DeptCreate(int deptID)
        {

            Department dept = new Department
            {
                ParentID = 0,
                OrderNo = _accountDB.GetDeptMaxOrderNo(deptID),
                StateFlag = true,
                TreeLevel = 0,
                ViewState = true,
                DirectLine = "",
                IsFixed = false
            };

            string parentName = _Language.Get("최상위");
            if (deptID != 0)
            {
                var parentDept = _accountDB.GetDepartmentByCode(deptID);
                parentName = parentDept.DepartmentName;
                dept.ParentID = deptID;
                dept.TreeLevel = parentDept.TreeLevel + 1;
                dept.DirectLine = parentDept.DirectLine;
            }
            ViewBag.parentName = parentName;
            return View(dept);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.생성, DirectObject = (int)ServiceDirectObject.부서정보)]
        public ActionResult DeptCreate(Department dept)
        {
            dept.RegDate = DateTime.Now;
            if (dept.DirectLine == null)
            {
                dept.DirectLine = "";
            }

            if (ModelState.IsValid)
            {
                dept.OrderNo = _accountDB.GetDeptMaxOrderNo(dept.ParentID);
                _accountDB.AddDepartment(dept, true, _accountID);
                if (dept.TreeLevel == 0)
                {
                    dept.DirectLine = "p" + dept.ID;
                    dept.ParentID = 0;
                }
                else
                {
                    dept.DirectLine = dept.DirectLine + "/p" + dept.ID;
                }
                _accountDB.EditDepartment(dept, false, _accountID);

                string s = "resetDeptManagerAfterAddTreeContent();";
                return JavaScript(s);
            }

            string parentName = _Language.Get("최상위");
            if (dept.ParentID != 0)
            {
                var parentDept = _accountDB.GetDepartmentByCode(dept.ParentID);
                parentName = parentDept.DepartmentName;
            }
            ViewBag.parentName = parentName;

            return View(dept);
        }

        [AjaxOnly]
        public ActionResult DeptEdit(int deptID)
        {
            var dept = _accountDB.GetDepartmentByCode(deptID);

            string parentName = _Language.Get("최상위");
            if (dept.ParentID != 0)
            {
                var parentDept = _accountDB.GetDepartmentByCode(dept.ParentID);
                parentName = parentDept.DepartmentName;
            }
            ViewBag.parentName = parentName;

            return View(dept);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.부서정보)]
        public ActionResult DeptEdit(Department dept)
        {
            if (ModelState.IsValid)
            {
                if (!dept.IsFixed)
                {
                    if (dept.TreeLevel == 0)
                    {
                        dept.ParentID = 0;
                    }
                    _accountDB.EditDepartment(dept, true, _accountID);

                    string s = "resetDeptManagerAfterEditTreeContent();";
                    return JavaScript(s);
                }
                else
                {
                    ModelState.AddModelError("DepartmentName", _Language.Get("고정부서는 수정불가 합니다"));
                }
            }

            string parentName = _Language.Get("최상위");
            if (dept.ParentID != 0)
            {
                var parentDept = _accountDB.GetDepartmentByCode(dept.ParentID);
                parentName = parentDept.DepartmentName;
            }
            ViewBag.parentName = parentName;

            return View(dept);
        }


        #endregion

        #region 직급관리 텝
        [AjaxOnly]
        public ActionResult PositionTab()
        {
            ViewBag.MenuAuth = CheckAuth("Index");
            return View();
        }

        [AjaxOnly]
        public ActionResult PositionList()
        {
            var positions = _accountDB.GetPositionAll();
            return View(positions);
        }


        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 1, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.직급정보)]
        public void ChangeSortingPosition(int positionID, int newOrderNo)
        {
            _accountDB.ChangeSortingPosition(positionID, newOrderNo, false, _accountID);
        }

        [AjaxOnly]
        public ActionResult CreatePosition()
        {
            Position position = new Position
            {
                OrderNo = _accountDB.GetPositionMaxOrderNo(),
                StateFlag = true,
                ViewState = true,
                IsFixed = false
            };

            return View(position);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.생성, DirectObject = (int)ServiceDirectObject.직급정보)]
        public ActionResult CreatePosition(Position position)
        {
            position.RegDate = DateTime.Now;
            if (ModelState.IsValid)
            {
                position.OrderNo = _accountDB.GetPositionMaxOrderNo();
                _accountDB.AddPosition(position, true, _accountID);
                string s = "positionManagerGetList();";
                return JavaScript(s);
            }

            return View(position);
        }

        [AjaxOnly]
        public ActionResult EditPosition(int positionID)
        {
            var position = _accountDB.GetPositionByCode(positionID);
            return View(position);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.직급정보)]
        public ActionResult EditPosition(Position position)
        {
            if (ModelState.IsValid)
            {
                _accountDB.EditPosition(position, true, _accountID);
                string s = "positionManagerGetList();";
                return JavaScript(s);
            }

            return View(position);
        }
        #endregion

        [AjaxOnly]
        public ActionResult Clear()
        {
            return View();
        }


    }
}
