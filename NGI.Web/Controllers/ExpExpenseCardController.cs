using NGI.Common.Resources;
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
    public class ExpExpenseCardController : BaseController
    {
        private readonly IServiceAuth _authDB;
        private readonly IExpCard _expCardDB;
        private readonly IExpGeneral _generalDB;


        public ExpExpenseCardController(IServiceAuth authDB, IExpCard expCardDB, IExpGeneral generalDB)
        {
            _authDB = authDB;
            _expCardDB = expCardDB;
            _generalDB = generalDB;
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

            var apvStatus = _expCardDB.GetComCode("ApvStatus");
            var firstCorID = "";

            if (apvStatus.Count() > 0)
            {
                firstCorID = apvStatus.Select(m => m.ComCode).FirstOrDefault();
            }
            ViewBag.FirstCorID = firstCorID;

            List<SelectListItem> apvStatusLists = (from expComCode in apvStatus
                                   select new SelectListItem
                                   {
                                       Value = expComCode.ComCode.ToString(),
                                       Text = expComCode.ComName.ToString()
                                   }).ToList();
            apvStatusLists.Insert(0, new SelectListItem { Text = _Language.Get("전체"), Value = "" });

            ViewBag.ApvStatusLists = apvStatusLists.ToList();
            return View();

        }

        [AjaxOnly]
        public ActionResult ExpExpenseCardList(int? page, string expExpenseCardStatusCD, string searchStr, string startDateStr, string endDateStr, string sorting) {
            if (page == null || page == 0) { page = 1; }
            ViewBag.page = page;

            var cardExpenses = _generalDB.GetExpCardExpensesByAccountCode(3);

            if (!string.IsNullOrEmpty(expExpenseCardStatusCD))
            {
                cardExpenses = cardExpenses.Where(m => m.ApvStatus.ToString() == expExpenseCardStatusCD);
            }
            ViewBag.ExpExpenseCardStatusCD = expExpenseCardStatusCD;

            var toDay = DateTime.Now;
            var endDay = Convert.ToDateTime(toDay.ToShortDateString());
            var startDay = Convert.ToDateTime(toDay.AddMonths(-1).ToShortDateString());

            if (!string.IsNullOrEmpty(startDateStr))
            {
                startDay = Convert.ToDateTime(startDateStr);
            }
            ViewBag.StartDateStr = startDateStr;
            if (!string.IsNullOrEmpty(endDateStr))
            {
                endDay = Convert.ToDateTime(endDateStr).AddDays(1);
            }
            ViewBag.EndDateStr = endDateStr;

            cardExpenses = cardExpenses.Where(m => m.AppDate <= endDay && m.AppDate >= startDay);

            if (!string.IsNullOrEmpty(searchStr))
            {
                cardExpenses = cardExpenses.Where(m => m.Cardno.Contains(searchStr) || m.Mestnm.Contains(searchStr));
            }
            ViewBag.SearchStr = searchStr;


            ViewBag.Sorting = sorting;

            int totalCount = cardExpenses.Count();
            ViewBag.totalCount = totalCount;
            int pageSize = 5; // (pageCount ?? 10);
            int pageNumber = (page ?? 1);
            int maxPage = (totalCount / pageSize) + (totalCount % pageSize > 0 ? 1 : 0);
            ViewBag.MaxPage = maxPage;

            return View(cardExpenses.ToPagedList(pageNumber, pageSize));
        }

        [AjaxOnly]
        public ActionResult EditExpenseCard() {
            return View();
        }

        [AjaxOnly]
        public ActionResult PassExpenseCard() {
            return View();
        }

    }
}