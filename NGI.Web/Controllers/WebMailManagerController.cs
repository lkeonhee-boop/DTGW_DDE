using NGI.Common.Enums;
using NGI.Core.WebInterfaces;
using NGI.Web.Filters;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NGI.Web.Controllers
{
    [LoginCheck]
    public class WebMailManagerController : BaseController
    {
        private readonly IServiceAuth _authDB;
        private readonly IWebMail _mailDB;
        private readonly IAccount _accountDB;
        private readonly IWebMailManager _mailManagerDB;
        public WebMailManagerController(IServiceAuth authDB, IWebMail mailDB, IAccount accountDB, IWebMailManager mailManagerDB)
        {
            _authDB = authDB;
            _mailDB = mailDB;
            _accountDB = accountDB;
            _mailManagerDB = mailManagerDB;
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
            ViewBag.MasterAccountID = _accountDB.GetMasterAccountID();
            ViewBag.MasterDeptID = _accountDB.GetMasterDeptID();
            return View();
        }

        [AjaxOnly]
        public ActionResult AccountMailMemoryStatusOfUse(int accountID)
        {
            ViewBag.MenuAuth = CheckAuth("Index");
            var account = _accountDB.GetAccountByCode(accountID);
            ViewBag.AccountName = account.AccountName;

            var companyMail = _mailManagerDB.GetCompanyMailByCode();
            int cc = 100;
            if (companyMail != null)
            {
                cc = companyMail.LimitedCapacity;
            }
            long companyMaxStorage = 1000000000;//1GB
            if (cc > 0)
            {
                companyMaxStorage = cc * companyMaxStorage;
            }
            long useCompanyStorage = UseMailCompanyStorage();
            ViewBag.MaxCompanyStorage = companyMaxStorage;
            ViewBag.UseCompanyStorage = useCompanyStorage;
            ViewBag.CompanyNotificationCapacity = companyMail.NotificationCapacity;

            var am = _mailDB.GetAccountMailByAccountID(accountID);
            int lc = 1;
            if (am != null)
            {
                lc = am.LimitedCapacity;
            }
            //설정된 값이 없으면 1GB 기본
            long maxStorage = 1000000000;//1GB
            if (lc > 0)
            {
                maxStorage = lc * maxStorage;
            }
            long useStorage = UseMailStorage(accountID);
            ViewBag.MaxStorage = maxStorage;
            ViewBag.UseStorage = useStorage;

            return View(am);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 1, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.웹메일관리)]
        public void ChangeCompanyNotificationCapacity(int notiCapacity)
        {
            _mailManagerDB.ChangeCompanyNotificationCapacity(notiCapacity);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.웹메일관리)]
        public void ChangeAccountMail(int accountID, int capacity, int notiCapacity)
        {
            _mailManagerDB.ChangeAccountMail(accountID, capacity, notiCapacity, true, _accountID);
        }

        private long UseMailCompanyStorage()
        {
            long useStorage = 0;
            string ChkfolderPath = Server.MapPath("~/UploadResource/WebMail");
            bool exists_SubFolder = Directory.Exists(ChkfolderPath);
            if (!exists_SubFolder)
            {
                Directory.CreateDirectory(ChkfolderPath);
            }

            DirectoryInfo dir = new DirectoryInfo(ChkfolderPath);
            useStorage = dir.EnumerateFiles("*.*", SearchOption.AllDirectories).Sum(fi => fi.Length);
            return useStorage;
        }

        private long UseMailStorage(int accountID)
        {
            long useStorage = 0;
            string ChkfolderPath = Server.MapPath("~/UploadResource/WebMail/WebMail_" + accountID);
            bool exists_SubFolder = Directory.Exists(ChkfolderPath);
            if (!exists_SubFolder)
            {
                Directory.CreateDirectory(ChkfolderPath);
            }

            DirectoryInfo dir = new DirectoryInfo(ChkfolderPath);
            useStorage = dir.EnumerateFiles("*.*", SearchOption.AllDirectories).Sum(fi => fi.Length);
            return useStorage;
        }
    }
}