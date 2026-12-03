using NGI.Common.Resources;
using NGI.Core.Models;
using NGI.Core.ViewModels;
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
    public class ExpStandRemarkController : BaseController
    {
        private readonly IServiceAuth _authDB;
        private readonly IExpAccount _expAccountDB;
        private readonly IAccount _accountDB;
        private readonly IApprovalManager _appManager;
        public ExpStandRemarkController(IServiceAuth authDB, IExpAccount expAccountDB, IAccount accountDB, IApprovalManager appManager)
        {
            _authDB = authDB;
            _expAccountDB = expAccountDB;
            _accountDB = accountDB;
            _appManager = appManager;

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
            if (cors.Count() > 0)
            {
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
        public ActionResult StandRemarkList(int? page, string useType, int expStandRemarkCorporationID, string searchStr, string sorting) {
            if (page == null || page == 0) { page = 1; }
            ViewBag.page = page;

            ViewBag.ExpStandRemarkCorporationID = expStandRemarkCorporationID;
            var standRemarks = _expAccountDB.GetExpStandRemarks(expStandRemarkCorporationID);

            if (useType != "all")
            {
                bool chk = false;
                if (useType == "yes")
                {
                    chk = true;
                }

                if (!string.IsNullOrEmpty(useType))
                {
                    standRemarks = standRemarks.Where(m => m.UseYn == chk);
                }
            }
            ViewBag.UseType = useType;

            if (!string.IsNullOrEmpty(searchStr))
            {
                standRemarks = standRemarks.Where(m => m.NameEng.Contains(searchStr) || m.Name.Contains(searchStr));
            }
            ViewBag.SearchStr = searchStr;

            if (!string.IsNullOrEmpty(sorting))
            {
                switch (sorting)
                {
                    case "expStandRemarkCode":
                        standRemarks = standRemarks.OrderBy(m => m.Code);
                        break;
                    case "expStandRemarkCode_desc":
                        standRemarks = standRemarks.OrderByDescending(m => m.Code);
                        break;
                    case "expStandRemarkName":
                        standRemarks = standRemarks.OrderBy(m => m.Name);
                        break;
                    case "expStandRemarkName_desc":
                        standRemarks = standRemarks.OrderByDescending(m => m.Name);
                        break;
                    case "expStandRemarkNameEng":
                        standRemarks = standRemarks.OrderBy(m => m.NameEng);
                        break;
                    case "expStandRemarkNameEng_desc":
                        standRemarks = standRemarks.OrderByDescending(m => m.NameEng);
                        break;
                    case "expStandRemarkC":
                        standRemarks = standRemarks.OrderBy(m => m.ExpAccountStandRemark.Where(p => p.PartType == "C").FirstOrDefault().ExpAccount.Name);
                        break;
                    case "expStandRemarkC_desc":
                        standRemarks = standRemarks.OrderByDescending(m => m.ExpAccountStandRemark.Where(p => p.PartType == "C").FirstOrDefault().ExpAccount.Name);
                        break;
                    case "expStandRemarkD":
                        standRemarks = standRemarks.OrderBy(m => m.ExpAccountStandRemark.Where(p => p.PartType == "D").FirstOrDefault().ExpAccount.Name);
                        break;
                    case "expStandRemarkD_desc":
                        standRemarks = standRemarks.OrderByDescending(m => m.ExpAccountStandRemark.Where(p => p.PartType == "D").FirstOrDefault().ExpAccount.Name);
                        break;
                    case "expStandRemarkV":
                        standRemarks = standRemarks.OrderBy(m => m.ExpAccountStandRemark.Where(p => p.PartType == "V").FirstOrDefault().ExpAccount.Name);
                        break;
                    case "expStandRemarkV_desc":
                        standRemarks = standRemarks.OrderByDescending(m => m.ExpAccountStandRemark.Where(p => p.PartType == "V").FirstOrDefault().ExpAccount.Name);
                        break;
                    default:
                        standRemarks = standRemarks.OrderByDescending(m => m.Code);
                        break;
                }
            }
            ViewBag.Sorting = sorting;

            int totalCount = standRemarks.Count();
            ViewBag.totalCount = totalCount;
            int pageSize = 7; // (pageCount ?? 10);
            int pageNumber = (page ?? 1);
            int maxPage = (totalCount / pageSize) + (totalCount % pageSize > 0 ? 1 : 0);
            ViewBag.MaxPage = maxPage;

            return View(standRemarks.ToPagedList(pageNumber, pageSize));
        }

        [AjaxOnly]
        public ActionResult CreateStandRemark(int corID) {
            var cors = _expAccountDB.GetCompanies();
            var corporationLists = from corporation in cors
                                   select new SelectListItem
                                   {
                                       Value = corporation.ID.ToString(),
                                       Text = corporation.Name,
                                       Selected = corporation.ID == corID ? true : false
                                   };
            ViewBag.CorporationLists = corporationLists.ToList();

            //2020-06-17 적요카테고리 추가
            var standCategories = _expAccountDB.GetExpStandRemarkCategoryAll();

            int firstID = 0;
            if (standCategories.Count() > 0) {
                firstID = standCategories.Select(m => m.ID).FirstOrDefault();
            }

            var standCategoryList = from ag in standCategories
                               select new SelectListItem
                               {
                                   Value = ag.ID.ToString(),
                                   Text = ag.Name_Eng
                               };

            ViewBag.StandCategoryList = standCategoryList;

            ExpStandRemarkVM vm = new ExpStandRemarkVM
            { 
                ExpCompanyID = corID,
                Name = "",
                NameEng = "",
                UseExp = true,
                UseCard = true,
                UseTrip = true,
                UseTax = true,
                VatRate = 0,
                UseYn = true,
                UsePre = true,
                ExpVatCategoryID = 1,
                ExpStandRemarkCategoryID = firstID
            };

            //표준적요는 2020-05-15 이후 다중으로 사업장과 관계하기로 하고, 경비부분에서 적요를 선택하기위해 필터링시 등록된 사업장으로 구분해서 필터링 해준다
            var corLists = _appManager.GetApprovalCorporationList("use");
            List<int> corporationIDs = new List<int>();
            if (corLists != null) {
                corporationIDs.Add(corLists.Select(m => m.ID).FirstOrDefault());
            }
            ViewBag.CorporationIDs = corporationIDs;
            ViewBag.CorLists = corLists;

            var vatCategory = _expAccountDB.GetExpVatCategoryAll(corID);
            var vatCategorys = from ag in vatCategory
                               select new SelectListItem
                             {
                                 Value = ag.ID.ToString(),
                                 Text = ag.Name
                             };
            ViewBag.ExpVatCategoryList = vatCategorys.ToList();

            return View(vm);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateStandRemark(ExpStandRemarkVM vm, List<int> corporationIDs)
        {
            if (ModelState.IsValid)
            {
                if (corporationIDs != null && corporationIDs.Count() > 0)
                {
                    //_expAccountDB.EditExpAccount(account);
                    var maxCode = _expAccountDB.GetExpStandRemarkMaxCodeByCorID(vm.ExpCompanyID);

                    int maxCodeInt = 1;
                    if (!string.IsNullOrEmpty(maxCode))
                    {
                        maxCodeInt = Convert.ToInt32(maxCode);
                        maxCodeInt = maxCodeInt + 1;
                    }

                    ExpStandRemark esr = new ExpStandRemark
                    {
                        ExpCompanyID = vm.ExpCompanyID,
                        Code = maxCodeInt.ToString("D4"),
                        Name = vm.Name,
                        NameEng = vm.NameEng,
                        UseExp = vm.UseExp,
                        UseCard = vm.UseCard,
                        UseTrip = vm.UseTrip,
                        UseTax = vm.UseTax,
                        VatRate = vm.VatRate,
                        UseYn = vm.UseYn,
                        UsePre = vm.UsePre,
                        ExpVatCategoryID = vm.ExpVatCategoryID,
                        ExpStandRemarkCategoryID = vm.ExpStandRemarkCategoryID
                    };

                    //2020-05-15 표준적요를 사업장에 중복하여 허용하는 로직추가
                    foreach (var item in corporationIDs) {
                        ExpStandRemarkCorporation esrc = new ExpStandRemarkCorporation
                        {
                            CorporationID = item
                        };
                        esr.ExpStandRemarkCorporation.Add(esrc);
                    }

                    ExpAccountStandRemark easrC = new ExpAccountStandRemark
                    {
                        ExpAccountID = vm.ExpStandRemarkCCode,
                        PartType = "C"
                    };

                    esr.ExpAccountStandRemark.Add(easrC);

                    ExpAccountStandRemark easrD = new ExpAccountStandRemark
                    {
                        ExpAccountID = vm.ExpStandRemarkDCode,
                        PartType = "D"
                    };

                    esr.ExpAccountStandRemark.Add(easrD);

                    ExpAccountStandRemark easrV = new ExpAccountStandRemark
                    {
                        ExpAccountID = vm.ExpStandRemarkVCode,
                        PartType = "V"
                    };

                    esr.ExpAccountStandRemark.Add(easrV);

                    _expAccountDB.AddExpStandRemark(esr);

                    string s = "expStandRemarkCallStandRemarkList();";
                    return JavaScript(s);
                }
                else {
                    ModelState.AddModelError("UseTrip", _Language.Get("적요를 사용할 사업장을 선택하세요"));
                }
                
            }

            var cors = _expAccountDB.GetCompanies();
            var corporationLists = from corporation in cors
                                   select new SelectListItem
                                   {
                                       Value = corporation.ID.ToString(),
                                       Text = corporation.Name,
                                       Selected = corporation.ID == vm.ExpCompanyID ? true : false
                                   };
            ViewBag.CorporationLists = corporationLists.ToList();
            var corLists = _appManager.GetApprovalCorporationList("use");
            ViewBag.CorporationIDs = corporationIDs;
            ViewBag.CorLists = corLists;

            var vatCategory = _expAccountDB.GetExpVatCategoryAll(vm.ExpCompanyID);
            var vatCategorys = from ag in vatCategory
                               select new SelectListItem
                               {
                                   Value = ag.ID.ToString(),
                                   Text = ag.Name,
                                   Selected = ag.ID == vm.ExpVatCategoryID ? true : false
                               };
            ViewBag.ExpVatCategoryList = vatCategorys.ToList();


            //2020-06-17 적요카테고리 추가
            var standCategories = _expAccountDB.GetExpStandRemarkCategoryAll();
            var standCategoryList = from ag in standCategories
                                    select new SelectListItem
                                    {
                                        Value = ag.ID.ToString(),
                                        Text = ag.Name_Eng,
                                        Selected = ag.ID == vm.ExpStandRemarkCategoryID ? true : false
                                    };

            ViewBag.StandCategoryList = standCategoryList;

            return View(vm);
        }

        [AjaxOnly]
        public ActionResult EditStandRemark(int standRemarkID) {

            var standRemark = _expAccountDB.GetExpStandRemarkByCode(standRemarkID);

            var expStandRemarkCID = 0;
            var expStandRemarkDID = 0;
            var expStandRemarkVID = 0;
            var expStandRemarkCCode = 0;
            var expStandRemarkDCode = 0;
            var expStandRemarkVCode = 0;
            var standRemarkCName = "";
            var standRemarkDName = "";
            var standRemarkVName = "";

            var standRemarkC = standRemark.ExpAccountStandRemark.Where(m => m.PartType == "C").FirstOrDefault();
            var standRemarkD = standRemark.ExpAccountStandRemark.Where(m => m.PartType == "D").FirstOrDefault();
            var standRemarkV = standRemark.ExpAccountStandRemark.Where(m => m.PartType == "V").FirstOrDefault();

            if (standRemarkC != null) {
                var accountC = _expAccountDB.GetExpAccountByCode(standRemarkC.ExpAccountID);
                expStandRemarkCID = standRemarkC.ID;
                expStandRemarkCCode = accountC.ID;
                if (LCookie == "ko-KR")
                {
                    standRemarkCName = accountC.Name;
                }
                else
                {
                    standRemarkCName = accountC.NameEng;
                }
            }

            if (standRemarkD != null)
            {
                var accountD = _expAccountDB.GetExpAccountByCode(standRemarkD.ExpAccountID);
                expStandRemarkDID = standRemarkD.ID;
                expStandRemarkDCode = accountD.ID;
                if (LCookie == "ko-KR")
                {
                    standRemarkDName = accountD.Name;
                }
                else
                {
                    standRemarkDName = accountD.NameEng;
                }
            }

            if (standRemarkV != null)
            {
                var accountV = _expAccountDB.GetExpAccountByCode(standRemarkV.ExpAccountID);
                expStandRemarkVID = standRemarkV.ID;
                expStandRemarkVCode = accountV.ID;
                if (LCookie == "ko-KR")
                {
                    standRemarkVName = accountV.Name;
                }
                else
                {
                    standRemarkVName = accountV.NameEng;
                }
            }

            ExpStandRemarkVM vm = new ExpStandRemarkVM
            {
                ExpStandRemarkID = standRemarkID,
                ExpCompanyID = standRemark.ExpCompanyID,
                Name = standRemark.Name,
                NameEng = standRemark.NameEng,
                UseExp = standRemark.UseExp,
                UseCard = standRemark.UseCard,
                UseTrip = standRemark.UseTrip,
                UseTax = standRemark.UseTax,
                UseYn = standRemark.UseYn,
                UsePre = standRemark.UsePre,
                VatRate = standRemark.VatRate,
                ExpStandRemarkCID = expStandRemarkCID,
                ExpStandRemarkDID = expStandRemarkDID,
                ExpStandRemarkVID = expStandRemarkVID,
                ExpStandRemarkCCode = expStandRemarkCCode,
                ExpStandRemarkDCode = expStandRemarkDCode,
                ExpStandRemarkVCode = expStandRemarkVCode,
                ExpStandRemarkC = standRemarkCName,
                ExpStandRemarkD = standRemarkDName,
                ExpStandRemarkV = standRemarkVName,
                ExpVatCategoryID = standRemark.ExpVatCategoryID,
                ExpStandRemarkCategoryID = standRemark.ExpStandRemarkCategoryID
            };

            var cor = _expAccountDB.GetExpCompanyByCode(vm.ExpCompanyID);
            ViewBag.CorName = cor.Name;

            //표준적요는 2020-05-15 이후 다중으로 사업장과 관계하기로 하고, 경비부분에서 적요를 선택하기위해 필터링시 등록된 사업장으로 구분해서 필터링 해준다
            List<int> corporationIDs = new List<int>();
            if (standRemark.ExpStandRemarkCorporation.Count() > 0)
            {
                var lists = standRemark.ExpStandRemarkCorporation.ToList();
                foreach (var item in lists) {
                    corporationIDs.Add(item.CorporationID);
                }
            }
            var corLists = _appManager.GetApprovalCorporationList("use");
            ViewBag.CorporationIDs = corporationIDs;
            ViewBag.CorLists = corLists;

            var vatCategory = _expAccountDB.GetExpVatCategoryAll(vm.ExpCompanyID);
            var vatCategorys = from ag in vatCategory
                               select new SelectListItem
                               {
                                   Value = ag.ID.ToString(),
                                   Text = ag.Name,
                                   Selected = ag.ID == vm.ExpVatCategoryID ? true : false
                               };
            ViewBag.ExpVatCategoryList = vatCategorys.ToList();

            //2020-06-17 적요카테고리 추가
            var standCategories = _expAccountDB.GetExpStandRemarkCategoryAll();
            var standCategoryList = from ag in standCategories
                                    select new SelectListItem
                                    {
                                        Value = ag.ID.ToString(),
                                        Text = ag.Name_Eng,
                                        Selected = ag.ID == vm.ExpStandRemarkCategoryID ? true : false
                                    };

            ViewBag.StandCategoryList = standCategoryList;

            return View(vm);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditStandRemark(ExpStandRemarkVM vm,List<int> corporationIDs)
        {
            if (ModelState.IsValid)
            {
                if (corporationIDs != null && corporationIDs.Count() > 0)
                {
                    var standRemark = _expAccountDB.GetExpStandRemarkByCode(vm.ExpStandRemarkID);
                    standRemark.Name = vm.Name;
                    standRemark.NameEng = vm.NameEng;
                    standRemark.UseExp = vm.UseExp;
                    standRemark.UseCard = vm.UseCard;
                    standRemark.UseTrip = vm.UseTrip;
                    standRemark.UseTax = vm.UseTax;
                    standRemark.UseYn = vm.UseYn;
                    standRemark.UsePre = vm.UsePre;
                    standRemark.VatRate = vm.VatRate;
                    standRemark.ExpVatCategoryID = vm.ExpVatCategoryID;
                    standRemark.ExpStandRemarkCategoryID = vm.ExpStandRemarkCategoryID;

                    _expAccountDB.EditExpStandRemark(standRemark);

                    _expAccountDB.RestoreExpStandRemarkCorporation(vm.ExpStandRemarkID, corporationIDs);

                    var standRemarkC = _expAccountDB.GetExpAccountStandRemarkByCode(vm.ExpStandRemarkCID);
                    standRemarkC.ExpAccountID = vm.ExpStandRemarkCCode;
                    _expAccountDB.EditExpAccountStandRemark(standRemarkC);

                    var standRemarkD = _expAccountDB.GetExpAccountStandRemarkByCode(vm.ExpStandRemarkDID);
                    standRemarkD.ExpAccountID = vm.ExpStandRemarkDCode;
                    _expAccountDB.EditExpAccountStandRemark(standRemarkD);

                    var standRemarkV = _expAccountDB.GetExpAccountStandRemarkByCode(vm.ExpStandRemarkVID);
                    standRemarkV.ExpAccountID = vm.ExpStandRemarkVCode;
                    _expAccountDB.EditExpAccountStandRemark(standRemarkV);

                    string s = "expStandRemarkPageWithCallStandRemarkList();";
                    return JavaScript(s);
                }
                else
                {
                    ModelState.AddModelError("UseTrip", _Language.Get("적요를 사용할 사업장을 선택하세요"));
                }
            }

            var cor = _expAccountDB.GetExpCompanyByCode(vm.ExpCompanyID);
            ViewBag.CorName = cor.Name;

            var corLists = _appManager.GetApprovalCorporationList("use");
            ViewBag.CorporationIDs = corporationIDs;
            ViewBag.CorLists = corLists;

            var vatCategory = _expAccountDB.GetExpVatCategoryAll(vm.ExpCompanyID);
            var vatCategorys = from ag in vatCategory
                               select new SelectListItem
                               {
                                   Value = ag.ID.ToString(),
                                   Text = ag.Name,
                                   Selected = ag.ID == vm.ExpVatCategoryID ? true : false
                               };
            ViewBag.ExpVatCategoryList = vatCategorys.ToList();

            //2020-06-17 적요카테고리 추가
            var standCategories = _expAccountDB.GetExpStandRemarkCategoryAll();
            var standCategoryList = from ag in standCategories
                                    select new SelectListItem
                                    {
                                        Value = ag.ID.ToString(),
                                        Text = ag.Name_Eng,
                                        Selected = ag.ID == vm.ExpStandRemarkCategoryID ? true : false
                                    };

            ViewBag.StandCategoryList = standCategoryList;

            return View(vm);
        }

        [AjaxOnly]
        [HttpPost]
        public string DeleteStandRemark(int standRemarkID) {
            string result = _Language.Get("이미 사용처리된 표준적요는 삭제할 수 없습니다");
            //추후 반드시 표준적요를 결재문서에서 사용하였다면... 삭제 불가처리 해야함
            var chk = _expAccountDB.DeleteStandRemark(standRemarkID);
            if (chk) {
                result = "success";
            }
            return result;
        }


    }
}