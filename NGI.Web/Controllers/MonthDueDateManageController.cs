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
    public class MonthDueDateManageController : BaseController
    {
        private readonly IServiceAuth _authDB;
        private readonly IServiceAudit _auditDB;
        private readonly IAccount _accountDB;
        private readonly IMonthDeadLine _deadLineDB;


        public MonthDueDateManageController(IServiceAuth authDB, IServiceAudit auditDB, IAccount accountDB, IMonthDeadLine deadLineDB)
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
        public ActionResult MonthDueDateManageList(int selectedYear)
        {
            ViewBag.MenuAuth = CheckAuth("Index");
            var monthYear = _deadLineDB.GetMonthDueDateManageByYear(selectedYear);
            ViewBag.SelectedYear = selectedYear;
            return View(monthYear);
        }

        [AjaxOnly]
        public void CreateDueDateManage(int selectYear)
        {
            var toDay = DateTime.Now;
            var account = _accountDB.GetAccountByCode(_accountID);
            var monthYear = _deadLineDB.GetMonthDueDateManageByYear(selectYear);
            var cdlStr = selectYear.ToString();
            var act = (int)ServiceAct.검색;
            if (monthYear.Count() < 13)
            {
                _deadLineDB.CreateDueDateManage(selectYear);
                act = (int)ServiceAct.생성;
            }

            ServiceAudit audit = new ServiceAudit
            {
                AccountID = _accountID,
                Name = account.AccountName,
                WhenDate = toDay,
                WhereString = cdlStr,
                DirectObject = (int)ServiceDirectObject.지급요청일관리,
                Act = act,
                LogLevel = 2,
                IPAddress = GetUserIP()
            };
            _auditDB.AddServiceAudit(audit);

         
        }

        [AjaxOnly]
        public void EditDueDate(int mdID, string pID , DateTime dueDate)
        {
            
            var md = _deadLineDB.GetMonthDueDateManageByCode(mdID);
            string changeVal = md.PerMonth.ToString("yyyy-MM")+" : ";

    
            string oldDeadLineDate = "Empty";
            switch (pID)
            {
                case "1":
                    if (md.DueDate1 != null)
                    {
                        oldDeadLineDate = md.DueDate1.Value.ToString("yyyy-MM-dd");
                    }
                    changeVal = changeVal + oldDeadLineDate + " => " + dueDate.ToString("yyyy-MM-dd");
                    break;
                case "2":
                    if (md.DueDate2 != null)
                    {
                        oldDeadLineDate = md.DueDate2.Value.ToString("yyyy-MM-dd");
                    }
                    changeVal = changeVal + oldDeadLineDate + " => " + dueDate.ToString("yyyy-MM-dd");
                    break;
                case "3":
                    if (md.DueDate3 != null)
                    {
                        oldDeadLineDate = md.DueDate3.Value.ToString("yyyy-MM-dd");
                    }
                    changeVal = changeVal + oldDeadLineDate + " => " + dueDate.ToString("yyyy-MM-dd");
                    break;
                case "4":
                    if (md.DueDate4 != null)
                    {
                        oldDeadLineDate = md.DueDate4.Value.ToString("yyyy-MM-dd");
                    }
                    changeVal = changeVal + oldDeadLineDate + " => " + dueDate.ToString("yyyy-MM-dd");
                    break;

                case "5":
                    if (md.DueDate5 != null)
                    {
                        oldDeadLineDate = md.DueDate5.Value.ToString("yyyy-MM-dd");
                    }
                    changeVal = changeVal + oldDeadLineDate + " => " + dueDate.ToString("yyyy-MM-dd");
                    break;
                case "6":
                    if (md.DueDate6 != null)
                    {
                        oldDeadLineDate = md.DueDate6.Value.ToString("yyyy-MM-dd");
                    }
                    changeVal = changeVal + oldDeadLineDate + " => " + dueDate.ToString("yyyy-MM-dd");
                    break;
                case "7":
                    if (md.DueDate7 != null)
                    {
                        oldDeadLineDate = md.DueDate7.Value.ToString("yyyy-MM-dd");
                    }
                    changeVal = changeVal + oldDeadLineDate + " => " + dueDate.ToString("yyyy-MM-dd");
                    break;
                case "8":
                    if (md.DueDate8 != null)
                    {
                        oldDeadLineDate = md.DueDate8.Value.ToString("yyyy-MM-dd");
                    }
                    changeVal = changeVal + oldDeadLineDate + " => " + dueDate.ToString("yyyy-MM-dd");
                    break;
                case "9":
                    if (md.DueDate9 != null)
                    {
                        oldDeadLineDate = md.DueDate9.Value.ToString("yyyy-MM-dd");
                    }
                    changeVal = changeVal + oldDeadLineDate + " => " + dueDate.ToString("yyyy-MM-dd");
                    break;
                case "10":
                    if (md.DueDate10 != null)
                    {
                        oldDeadLineDate = md.DueDate10.Value.ToString("yyyy-MM-dd");
                    }
                    changeVal = changeVal + oldDeadLineDate + " => " + dueDate.ToString("yyyy-MM-dd");
                    break;
            }
            
    
            var toDay = DateTime.Now;
            var account = _accountDB.GetAccountByCode(_accountID);
            ServiceAudit audit = new ServiceAudit
            {
                AccountID = _accountID,
                Name = account.AccountName,
                WhenDate = toDay,
                WhereString = changeVal,
                DirectObject = (int)ServiceDirectObject.지급요청일관리,
                Act = (int)ServiceAct.수정,
                LogLevel = 2,
                IPAddress = GetUserIP()
            };
            _auditDB.AddServiceAudit(audit);

            _deadLineDB.EditDueDate(mdID, pID, dueDate, _accountID);
        }


        [AjaxOnly]
        public void DeleteDueDate(int mdID)
        {

            var md = _deadLineDB.GetMonthDueDateManageByCode(mdID);
            string changeVal = md.PerMonth.ToString("yyyy-MM") + " : ";
           
            changeVal = changeVal +  " => " + "Empty";
             

            var toDay = DateTime.Now;
            var account = _accountDB.GetAccountByCode(_accountID);
            ServiceAudit audit = new ServiceAudit
            {
                AccountID = _accountID,
                Name = account.AccountName,
                WhenDate = toDay,
                WhereString = changeVal,
                DirectObject = (int)ServiceDirectObject.지급요청일관리,
                Act = (int)ServiceAct.수정,
                LogLevel = 2,
                IPAddress = GetUserIP()
            };
            _auditDB.AddServiceAudit(audit);

            _deadLineDB.DeleteDueDateText(mdID, _accountID);
        }

        [AjaxOnly]
        public void DueDateUseYn(int mdID, bool useYn )
        {
            string Eventstr = "사용안함 => 사용";
            bool changeUseYn = true;
            if(useYn)
            {
                Eventstr = "사용 => 사용안함";
                changeUseYn = false;
            }
            var md = _deadLineDB.GetMonthDueDateManageByCode(mdID);
            string changeVal = md.PerMonth.ToString("yyyy-MM") + " : ";

            changeVal = changeVal + " => " + Eventstr;


            var toDay = DateTime.Now;
            var account = _accountDB.GetAccountByCode(_accountID);
            ServiceAudit audit = new ServiceAudit
            {
                AccountID = _accountID,
                Name = account.AccountName,
                WhenDate = toDay,
                WhereString = changeVal,
                DirectObject = (int)ServiceDirectObject.지급요청일관리,
                Act = (int)ServiceAct.수정,
                LogLevel = 2,
                IPAddress = GetUserIP()
            };
            _auditDB.AddServiceAudit(audit);

            _deadLineDB.EditUseYnDueDate(mdID, changeUseYn, _accountID);
        }
    }  
}
