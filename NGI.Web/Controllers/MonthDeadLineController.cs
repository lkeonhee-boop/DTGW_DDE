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
    public class MonthDeadLineController : BaseController
    {
        private readonly IServiceAuth _authDB;
        private readonly IServiceAudit _auditDB;
        private readonly IAccount _accountDB;
        private readonly IMonthDeadLine _deadLineDB;


        public MonthDeadLineController(IServiceAuth authDB, IServiceAudit auditDB, IAccount accountDB, IMonthDeadLine deadLineDB)
        {
            _authDB = authDB;
            _accountDB = accountDB;
            _deadLineDB = deadLineDB;
            _auditDB = auditDB;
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
        public ActionResult MonthDeadLineList(int selectedYear)
        {
            ViewBag.MenuAuth = CheckAuth("Index");
            var monthYear = _deadLineDB.GetMonthDeadLineByYear(selectedYear);
            ViewBag.SelectedYear = selectedYear;
            return View(monthYear);
        }

        [AjaxOnly]
        public void CreateDeadLine(int selectYear)
        {
            var toDay = DateTime.Now;
            var account = _accountDB.GetAccountByCode(_accountID);
            var monthYear = _deadLineDB.GetMonthDeadLineByYear(selectYear);
            var cdlStr = selectYear.ToString();
            var act = (int)ServiceAct.검색;
            if (monthYear.Count() < 13)
            {
                _deadLineDB.CreateDeadLine(selectYear);
                act = (int)ServiceAct.생성;
            }

            ServiceAudit audit = new ServiceAudit
            {
                AccountID = _accountID,
                Name = account.AccountName,
                WhenDate = toDay,
                WhereString = cdlStr,
                DirectObject = (int)ServiceDirectObject.월마감관리,
                Act = act,
                LogLevel = 2,
                IPAddress = GetUserIP()
            };
            _auditDB.AddServiceAudit(audit);

         
        }

        [AjaxOnly]
        public void EditDeadLine(int mdID, int selectStatus, DateTime deadLineDate)
        {
            string selectStatusStr = "Close";
            if (selectStatus == 2) {
                selectStatusStr = "Open";
            }

            var md = _deadLineDB.GetMonthDeadLineByCode(mdID);
            string changeVal = md.PerMonth.ToString("yyyy-MM")+" : ";

            if (md.Status != selectStatus)
            {
                changeVal = changeVal + md.StatusStr + " => " + selectStatusStr;
            }
            else {
                string oldDeadLineDate = "Empty";
                if (md.DeadLineDate != null)
                {
                    oldDeadLineDate = md.DeadLineDate.Value.ToString("yyyy-MM-dd");
                }
                changeVal = changeVal + oldDeadLineDate + " => " + deadLineDate.ToString("yyyy-MM-dd");
            }

            var toDay = DateTime.Now;
            var account = _accountDB.GetAccountByCode(_accountID);
            ServiceAudit audit = new ServiceAudit
            {
                AccountID = _accountID,
                Name = account.AccountName,
                WhenDate = toDay,
                WhereString = changeVal,
                DirectObject = (int)ServiceDirectObject.월마감관리,
                Act = (int)ServiceAct.수정,
                LogLevel = 2,
                IPAddress = GetUserIP()
            };
            _auditDB.AddServiceAudit(audit);

            _deadLineDB.EditDeadLine(mdID, selectStatus, deadLineDate, _accountID);
        }
    }
}