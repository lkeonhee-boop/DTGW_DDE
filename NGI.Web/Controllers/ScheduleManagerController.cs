using NGI.Common.Enums;
using NGI.Core.Models;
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
    public class ScheduleManagerController : BaseController
    {
        private readonly IServiceAuth _authDB;
        private readonly IScheduleManager _scheduleDB;
        public ScheduleManagerController(IServiceAuth authDB, IScheduleManager scheduleDB)
        {
            _authDB = authDB;
            _scheduleDB = scheduleDB;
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
        public ActionResult ScheduleBaseHolidayView()
        {
            var baseHolidays = _scheduleDB.GetScheduleBaseHoliday();
            return View(baseHolidays);
        }

        [AjaxOnly]
        public ActionResult ScheduleHolidayView(string selectYear)
        {
            if (string.IsNullOrEmpty(selectYear))
            {
                selectYear = DateTime.Now.ToString("yyyy");
            }
            var holidays = _scheduleDB.GetScheduleHoliday(selectYear);
            return View(holidays);
        }

        [AjaxOnly]
        public ActionResult CreateScheduleBaseHoliday()
        {
            ScheduleBaseHoliday sb = new ScheduleBaseHoliday
            {
                HolidayType = 0,
                StartDate = DateTime.Now
            };
            return View(sb);
        }

        [AjaxOnly]
        [ValidateAntiForgeryToken]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.생성, DirectObject = (int)ServiceDirectObject.스케쥴관리)]
        public ActionResult CreateScheduleBaseHoliday(ScheduleBaseHoliday sb)
        {
            if (ModelState.IsValid)
            {
                sb.StartDate = Convert.ToDateTime(sb.StartDate.ToString("yyyy-MM-dd") + " 00:00:01");
                sb.EndDate = Convert.ToDateTime(sb.StartDate.ToString("yyyy-MM-dd") + " 23:59:59");

                _scheduleDB.AddScheduleBaseHoliday(sb, true, _accountID);
                string s = "scheduleManagerCallScheduleBaseHolidayView();";
                return JavaScript(s);
            }

            return View(sb);
        }

        [AjaxOnly]
        public ActionResult EditScheduleBaseHoliday(int scheduleBaseHolidayID)
        {
            var sbh = _scheduleDB.GetScheduleBaseHolidayByCode(scheduleBaseHolidayID);
            return View(sbh);
        }

        [AjaxOnly]
        [ValidateAntiForgeryToken]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.스케쥴관리)]
        public ActionResult EditScheduleBaseHoliday(ScheduleBaseHoliday sb)
        {
            if (ModelState.IsValid)
            {
                sb.StartDate = Convert.ToDateTime(sb.StartDate.ToString("yyyy-MM-dd") + " 00:00:01");
                sb.EndDate = Convert.ToDateTime(sb.StartDate.ToString("yyyy-MM-dd") + " 23:59:59");

                _scheduleDB.EditScheduleBaseHoliday(sb, true, _accountID);
                string s = "scheduleManagerCallScheduleBaseHolidayView();";
                return JavaScript(s);
            }

            return View(sb);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.삭제, DirectObject = (int)ServiceDirectObject.스케쥴관리)]
        public string DeleteScheduleBaseHoliday(int[] scheduleBaseHolidayIDs)
        {
            string result = "fail";
            _scheduleDB.DeleteScheduleBaseHoliday(scheduleBaseHolidayIDs, true, _accountID);
            result = "success";
            return result;
        }

        [AjaxOnly]
        public ActionResult CreateScheduleHoliday(string selectYear)
        {
            var toDay = DateTime.Now;
            ScheduleHoliday sh = new ScheduleHoliday
            {
                HolidayType = 0,
                StartDate = Convert.ToDateTime(selectYear + "-" + toDay.ToString("MM-dd") + " 00:00:01")
            };
            ViewBag.SelectYear = selectYear;
            return View(sh);
        }

        [AjaxOnly]
        [ValidateAntiForgeryToken]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.생성, DirectObject = (int)ServiceDirectObject.스케쥴관리)]
        public ActionResult CreateScheduleHoliday(ScheduleHoliday sb, string selectYear)
        {
            if (ModelState.IsValid)
            {
                sb.StartDate = Convert.ToDateTime(selectYear + "-" + sb.StartDate.ToString("MM-dd") + " 00:00:01");
                sb.EndDate = Convert.ToDateTime(selectYear + "-" + sb.StartDate.ToString("MM-dd") + " 23:59:59");

                _scheduleDB.AddScheduleHoliday(sb, true, _accountID);
                string s = "scheduleManagerCallScheduleHolidayView();";
                return JavaScript(s);
            }

            ViewBag.SelectYear = selectYear;

            return View(sb);
        }

        [AjaxOnly]
        public ActionResult EditScheduleHoliday(string selectYear, int scheduleHolidayID)
        {
            var sh = _scheduleDB.GetScheduleHolidayByCode(scheduleHolidayID);
            ViewBag.SelectYear = selectYear;

            return View(sh);
        }

        [AjaxOnly]
        [ValidateAntiForgeryToken]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.스케쥴관리)]
        public ActionResult EditScheduleHoliday(ScheduleHoliday sb, string selectYear)
        {
            if (ModelState.IsValid)
            {
                sb.StartDate = Convert.ToDateTime(selectYear + "-" + sb.StartDate.ToString("MM-dd") + " 00:00:01");
                sb.EndDate = Convert.ToDateTime(selectYear + "-" + sb.StartDate.ToString("MM-dd") + " 23:59:59");

                _scheduleDB.EditScheduleHoliday(sb, true, _accountID);
                string s = "scheduleManagerCallScheduleHolidayView();";
                return JavaScript(s);
            }

            ViewBag.SelectYear = selectYear;
            return View(sb);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.삭제, DirectObject = (int)ServiceDirectObject.스케쥴관리)]
        public string DeleteScheduleHoliday(int[] scheduleHolidayIDs)
        {
            string result = "fail";
            _scheduleDB.DeleteScheduleHoliday(scheduleHolidayIDs, true, _accountID);
            result = "success";
            return result;
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.생성, DirectObject = (int)ServiceDirectObject.스케쥴관리)]
        public string CopyScheduleBaseHoliday(string selectYear)
        {
            string result = "fail";
            _scheduleDB.CopyScheduleBaseHoliday(selectYear, true, _accountID);
            result = "success";
            return result;
        }

    }
}