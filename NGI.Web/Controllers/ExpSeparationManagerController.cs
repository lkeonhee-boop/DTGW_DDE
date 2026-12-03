using NGI.Core.WebInterfaces;
using NGI.Web.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PagedList;
using NGI.Core.Models;
using NGI.Common.Resources;

namespace NGI.Web.Controllers
{
    [LoginCheck]
    public class ExpSeparationManagerController : BaseController
    {
        private readonly IServiceAuth _authDB;
        private readonly IExpSeparation _separateDB;

        public ExpSeparationManagerController(IServiceAuth authDB, IExpSeparation separateDB) {
            _authDB = authDB;

            _separateDB = separateDB;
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
            ViewBag.FirstSeparationID = _separateDB.GetFirstExpSeparationID();//Name순
            return View();
        }

        [AjaxOnly]
        public ActionResult SeparationList(int? page, string searchStr) {
            if (page == null || page == 0) { page = 1; }
            ViewBag.page = page;

            var saparations = _separateDB.GetExpSeparationAll();
            if (!string.IsNullOrEmpty(searchStr))
            {
                saparations = saparations.Where(m => m.Name.Contains(searchStr));
            }
            ViewBag.SearchStr = searchStr;


            int totalCount = saparations.Count();
            ViewBag.totalCount = totalCount;
            int pageSize = 20; // (pageCount ?? 10);
            int pageNumber = (page ?? 1);
            int maxPage = (totalCount / pageSize) + (totalCount % pageSize > 0 ? 1 : 0);
            ViewBag.MaxPage = maxPage;

            return View(saparations.ToPagedList(pageNumber, pageSize));
        }

        [AjaxOnly]
        public ActionResult SeparationView(long separationID)
        {
            ViewBag.MenuAuth = CheckAuth("Index");
            ViewBag.SeparationID = separationID;
            var es = _separateDB.GetExpSeparationByCode(separationID);
            return View(es);
        }

        [AjaxOnly]
        public ActionResult SeparationSubList(long separationID)
        {
            var standRemarks = _separateDB.GetExpSeparateStandRemarksBySeparationCode(separationID);
            return View(standRemarks);
        }

        #region 분개유형 CUD
        [AjaxOnly]
        public ActionResult CreateSeparation()
        {
            ExpSeparation es = new ExpSeparation
            {
                Name = ""
            };
            return View(es);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateSeparation(ExpSeparation es)
        {
            if (ModelState.IsValid)
            {
                _separateDB.AddExpSeparation(es);
                string s = "separationManagerCallSeparationList();";
                return JavaScript(s);
            }

            return View(es);
        }

        [AjaxOnly]
        public ActionResult EditSeparation(long separationID)
        {
            var sep = _separateDB.GetExpSeparationByCode(separationID);
            return View(sep);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditSeparation(ExpSeparation es)
        {
            if (ModelState.IsValid)
            {
                _separateDB.EditExpSeparation(es);
                string s = "separationManagerCallSeparationList();";
                return JavaScript(s);
            }

            return View(es);
        }

        [AjaxOnly]
        [HttpPost]
        public long DeleteExpSeparation(long separationID) {
            long result = 0;
            _separateDB.DeleteExpSeparation(separationID);
            result = _separateDB.GetFirstExpSeparationID();
            return result;
        }

        #endregion

        #region 분개유형적요 CUD
        [AjaxOnly]
        public ActionResult CreateExpSeparateStandRemark(long separationID)
        {
            ExpSeparateStandRemark essr = new ExpSeparateStandRemark
            {
                SeparationID = separationID,
                StandRemark = "",
                ExpAccountID = 1,
                CorporationNecessary = false,
                CostCenterNecessary = false,
                IsType = false,
                
            };

            var ea = _separateDB.GetExpAccountByCode(essr.ExpAccountID);
            ViewBag.Ea = ea;
            return View(essr);
        }

        [AjaxOnly]
        [HttpPost]
        public ActionResult CreateExpSeparateStandRemark(ExpSeparateStandRemark essr)
        {
            if (ModelState.IsValid)
            {
                if (essr.ExpAccountID != 0 && essr.ExpAccountID != 1)
                {

                    _separateDB.AddExpSeparateStandRemark(essr);
                    string s = "SeparationSubList();";
                    return JavaScript(s);
                }
                else {
                    ModelState.AddModelError("ExpAccountID", _Language.Get("계정과목을 선택하세요"));
                }
            }

            var ea = _separateDB.GetExpAccountByCode(essr.ExpAccountID);
            ViewBag.Ea = ea;
            return View(essr);
        }

        [AjaxOnly]
        public ActionResult EditExpSeparateStandRemark(long separateStandRemarkID)
        {
            var essr = _separateDB.GetExpSeparateStandRemarkByCode(separateStandRemarkID);
            var ea = _separateDB.GetExpAccountByCode(essr.ExpAccountID);
            ViewBag.Ea = ea;

            return View(essr);
        }

        [AjaxOnly]
        [HttpPost]
        public ActionResult EditExpSeparateStandRemark(ExpSeparateStandRemark essr)
        {
            if (ModelState.IsValid)
            {
                _separateDB.EditExpSeparateStandRemark(essr);
                string s = "SeparationSubList();";
                return JavaScript(s);
            }
            var ea = _separateDB.GetExpAccountByCode(essr.ExpAccountID);
            ViewBag.Ea = ea;
            return View(essr);
        }

        [AjaxOnly]
        [HttpPost]
        public void DeleteExpSeparateStandRemark(long esID)
        {
            _separateDB.DeleteExpSeparateStandRemark(esID);
        }
        #endregion


    }
}