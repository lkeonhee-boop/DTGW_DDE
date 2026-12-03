using NGI.Core.WebInterfaces;
using NGI.Web.Filters;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using PagedList;
using NGI.Common.Enums;
using NGI.Core.Models;

namespace NGI.Web.Controllers
{
    [LoginCheck]
    public class ExpAccountManagerController : BaseController
    {
        private readonly IServiceAuth _authDB;
        private readonly IExpAccount _expAccountDB;
        public ExpAccountManagerController(IServiceAuth authDB, IExpAccount expAccountDB)
        {
            _authDB = authDB;
            _expAccountDB = expAccountDB;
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

            var cors = _expAccountDB.GetCompanies();
            var firstCorID = 0;
            if (cors.Count() > 0) {
                firstCorID = cors.Select(m => m.ID).FirstOrDefault();
            }
            ViewBag.FirstCorID = firstCorID;

            var corporationLists = from corporation in cors
                                   select new SelectListItem
                                   {
                                       Value = corporation.ID.ToString(),
                                       Text = corporation.Name
                                   };
            ViewBag.CorporationLists = corporationLists.ToList();
            return View();
        }

        [AjaxOnly]
        public ActionResult ExpAccountList(int? page, string useType,int expAccountManagerCorporationID, string searchStr, string sorting) {
            if (page == null || page == 0) { page = 1; }
            ViewBag.page = page;

            ViewBag.ExpAccountManagerCorporationID = expAccountManagerCorporationID;

            var expaccounts = _expAccountDB.GetExpAccountsByCorporationID(expAccountManagerCorporationID);
  
            if (useType != "all")
            {
                bool chk = false;
                if (useType == "1")
                {
                    chk = true;
                }   

                if (!string.IsNullOrEmpty(useType))
                {
                    expaccounts = expaccounts.Where(m => m.UseYn == chk);
                }
            }
            ViewBag.UseType = useType;

            if (!string.IsNullOrEmpty(searchStr))
            {
                expaccounts = expaccounts.Where(m => m.NameEng.Contains(searchStr) || m.Name.Contains(searchStr) || m.MainAccountID.Contains(searchStr));
            }
            ViewBag.SearchStr = searchStr;

            if (!string.IsNullOrEmpty(sorting))
            {
                switch (sorting)
                {
                    case "expManagerAccountCode":
                        expaccounts = expaccounts.OrderBy(m => m.MainAccountID);
                        break;
                    case "expManagerAccountCode_desc":
                        expaccounts = expaccounts.OrderByDescending(m => m.MainAccountID);
                        break;
                    case "expManagerAccountName":
                        expaccounts = expaccounts.OrderBy(m => m.Name);
                        break;
                    case "expManagerAccountName_desc":
                        expaccounts = expaccounts.OrderByDescending(m => m.Name);
                        break;
                    case "expManagerAccountEName":
                        expaccounts = expaccounts.OrderBy(m => m.NameEng);
                        break;
                    case "expManagerAccountEName_desc":
                        expaccounts = expaccounts.OrderByDescending(m => m.NameEng);
                        break;
                    case "expManagerAccountType":
                        expaccounts = expaccounts.OrderBy(m => m.TaxYn);
                        break;
                    case "expManagerAccountType_desc":
                        expaccounts = expaccounts.OrderByDescending(m => m.TaxYn);
                        break;
                    case "expManagerAccountUse":
                        expaccounts = expaccounts.OrderBy(m => m.UseYn);
                        break;
                    case "expManagerAccountUse_desc":
                        expaccounts = expaccounts.OrderByDescending(m => m.UseYn);
                        break;
                    default:
                        expaccounts = expaccounts.OrderBy(m => m.MainAccountID);
                        break;
                }
            }
            ViewBag.Sorting = sorting;

            int totalCount = expaccounts.Count();
            ViewBag.totalCount = totalCount;
            int pageSize = 10; // (pageCount ?? 10);
            int pageNumber = (page ?? 1);
            int maxPage = (totalCount / pageSize) + (totalCount % pageSize > 0 ? 1 : 0);
            ViewBag.MaxPage = maxPage;

            return View(expaccounts.ToPagedList(pageNumber, pageSize));
        }

        [AjaxOnly]
        public ActionResult EditExpAccount(int accountID)
        {
            var account = _expAccountDB.GetExpAccountByCode(accountID);
            return View(account);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditExpAccount(ExpAccount account)
        {
            if (ModelState.IsValid)
            {
                _expAccountDB.EditExpAccount(account);

                string s = "expAccountManagerPageWithCallExpAccountList();";
                return JavaScript(s);

            }
                return View(account);
        }
    }
}