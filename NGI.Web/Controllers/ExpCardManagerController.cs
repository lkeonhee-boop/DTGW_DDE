using NGI.Common.Helpers;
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
    public class ExpCardManagerController : BaseController
    {
        private readonly IServiceAuth _authDB;
        private readonly IExpCard _cardDB;
        public ExpCardManagerController(IServiceAuth authDB, IExpCard cardDB)
        {
            _authDB = authDB;
            _cardDB = cardDB;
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
        public ActionResult ExpCardView(int? page, string useType, string searchStr, string sorting) {
            if (page == null || page == 0) { page = 1; }
            ViewBag.page = page;
            ViewBag.UseType = useType;
            ViewBag.SearchStr = searchStr;
            ViewBag.Sorting = sorting;
            var firstCardID = _cardDB.GetFirstExpCardID(useType);
            ViewBag.FirstCardID = firstCardID;
            return View();
        }

        [AjaxOnly]
        public ActionResult ExpCardList(int? page, string useType, string searchStr, string sorting) {
            if (page == null || page == 0) { page = 1; }
            ViewBag.page = page;

            var cards = _cardDB.GetExpCardsAll();
            if (useType != "all")
            {
                bool chk = false;
                if (useType == "yes")
                {
                    chk = true;
                }

                if (!string.IsNullOrEmpty(useType))
                {
                    cards = cards.Where(m => m.UseYn == chk);
                }
            }
            ViewBag.UseType = useType;
            if (!string.IsNullOrEmpty(searchStr))
            {
                //2022-07-26 : 카드번호 암호화로 인해서 일단 리스트 만들어서 복호화하고, 비교해서 해당 카드이면 카드 넘버를 이용해서 검색
                var cardLists = cards.ToList();
                List<int> cardSearchIDs = new List<int>();
                foreach (var card in cardLists)
                {
                    var encCardNum = card.CardNoEnc;
                    var cardNum = ClsCrypto.Decrypt(encCardNum, _cardNumKey);
                    if (cardNum.Contains(searchStr))
                    {
                        cardSearchIDs.Add(card.ID);
                    }
                }
                cards = cards.Where(m => m.NameEng.Contains(searchStr) || m.Name.Contains(searchStr) || cardSearchIDs.Contains(m.ID));
            }
            ViewBag.SearchStr = searchStr;

            if (!string.IsNullOrEmpty(sorting))
            {
                switch (sorting)
                {
                    case "expCardManagerCom":
                        cards = cards.OrderBy(m => m.ExpComCode.ComName);
                        break;
                    case "expCardManagerCom_desc":
                        cards = cards.OrderByDescending(m => m.ExpComCode.ComName);
                        break;
                    case "expCardManagerCardNo":
                        cards = cards.OrderBy(m => m.CardNo);
                        break;
                    case "expCardManagerCardNo_desc":
                        cards = cards.OrderByDescending(m => m.CardNo);
                        break;
                    case "expCardManagerOwner":
                        cards = cards.OrderBy(m => m.NameEng);
                        break;
                    case "expCardManagerOwner_desc":
                        cards = cards.OrderByDescending(m => m.NameEng);
                        break;
                    case "expCardManagerIssueDate":
                        cards = cards.OrderBy(m => m.IssueDate);
                        break;
                    case "expCardManagerIssueDate_desc":
                        cards = cards.OrderByDescending(m => m.IssueDate);
                        break;
                    case "expCardManagerValidity":
                        cards = cards.OrderBy(m => m.ExprTrm);
                        break;
                    case "expCardManagerValidity_desc":
                        cards = cards.OrderByDescending(m => m.ExprTrm);
                        break;
                    case "expCardManagerLimit":
                        cards = cards.OrderBy(m => m.CardLmtAmt);
                        break;
                    case "expCardManagerLimit_desc":
                        cards = cards.OrderByDescending(m => m.CardLmtAmt);
                        break;
                    case "expCardManagerAppDate":
                        cards = cards.OrderBy(m => m.ApprDate);
                        break;
                    case "expCardManagerAppDate_desc":
                        cards = cards.OrderByDescending(m => m.ApprDate);
                        break;
                    default:
                        cards = cards.OrderByDescending(m => m.CardNo);
                        break;
                }
            }
            ViewBag.Sorting = sorting;

            int totalCount = cards.Count();
            ViewBag.totalCount = totalCount;
            int pageSize = 7; // (pageCount ?? 10);

            int start = ((int)page - 1) * pageSize;
            var cust_codes = cards.Skip(start).Take(pageSize).Select(m => m.AccountNum).ToList();
            var custs = _cardDB.GetExpCustomersByCodes(cust_codes);
            ViewBag.Custs = custs;

            int pageNumber = (page ?? 1);
            int maxPage = (totalCount / pageSize) + (totalCount % pageSize > 0 ? 1 : 0);
            ViewBag.MaxPage = maxPage;

            return View(cards.ToPagedList(pageNumber, pageSize));
        }

        [AjaxOnly]
        public ActionResult ExpCardUserList(int? page,int cardID)
        {
            if (page == null || page == 0) { page = 1; }
            ViewBag.page = page;
            ViewBag.CardID = cardID;

            var card = _cardDB.GetExpCardByCode(cardID);
            ViewBag.Card = card;

            //0: 소유자, 1: 사용자, 2: 작성자
            var cardUsers = _cardDB.GetExpCardUsersByCardID(cardID);
            int totalCount = cardUsers.Count();
            ViewBag.totalCount = totalCount;
            int pageSize = 14; //반드시 짝수여야함 사용자/작성자를 모두 부르고 있으므로 리스트에서는 1/2씩 리스트 업 하고 있음
            int pageNumber = (page ?? 1);
            int maxPage = (totalCount / pageSize) + (totalCount % pageSize > 0 ? 1 : 0);
            ViewBag.MaxPage = maxPage;

            ViewBag.MenuAuth = CheckAuth("Index");

            return View(cardUsers.ToPagedList(pageNumber, pageSize));
        }

        [AjaxOnly]
        public ActionResult EditCard(int cardID) {
            var card = _cardDB.GetExpCardByCode(cardID);

            ExpCardVM vm = new ExpCardVM
            {
                ExpCardID = cardID,
                UseYn = card.UseYn
            };

            var user = card.ExpCardUser.Where(m => m.UserType == 0).FirstOrDefault();
            if (user != null)
            {
                vm.OwnerName = user.Account.AccountName;
                vm.AccountID = user.AccountID;
            }

            var cust = card.ExpCardCustomer.FirstOrDefault();
            if (cust != null)
            {
                vm.CustomerName = cust.ExpCustomer.VendName;
                vm.CustomerID = cust.ExpCustomerID;
            }
            ViewBag.Card = card;

            return View(vm);
        }


        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditCard(ExpCardVM vm)
        {
            if (ModelState.IsValid) {
                ExpCard ec = new ExpCard
                {
                    ID = vm.ExpCardID,
                    UseYn = vm.UseYn
                };

                _cardDB.EditExpCard(ec);

                ExpCardUser ecu = new ExpCardUser {
                    ExpCardID = vm.ExpCardID,
                    AccountID = vm.AccountID,
                    UserType = 0
                };

                _cardDB.EditExpCardUser(ecu);

                ExpCardCustomer ecc = new ExpCardCustomer {
                    ExpCardID = vm.ExpCardID,
                    ExpCustomerID = vm.CustomerID
                };

                _cardDB.EditExpCardCustomer(ecc);

                string s = "expCardManagerPageWithCallStandRemarkList();";
                return JavaScript(s);
            }

            var card = _cardDB.GetExpCardByCode(vm.ExpCardID);
            ViewBag.Card = card;

            return View(vm);
        }

        [AjaxOnly]
        [HttpPost]
        public string CheckCreateCardUser(int cardID)
        {
            string result = "success";
            //2021-09-17 체크사항 추가 : 카드의 소유자사원명/지출거래처가 등록되지 않은 카드입니다.
            var card = _cardDB.GetExpCardByCode(cardID);

            bool isOwner = true;
            //0: 소유자, 1: 사용자, 2: 작성자
            var user = card.ExpCardUser.Where(m => m.UserType == 0).FirstOrDefault();
            if (user == null)
            {
                isOwner = false;
            }

            bool isCustomer = true;
            var cust = card.ExpCardCustomer.FirstOrDefault();
            if (cust == null)
            {
                isCustomer = false;
            }

            if (isOwner == false && isCustomer == false)
            {
                result = _Language.Get("카드정보에 카드소유자/지급거래처 정보가 등록되어 있지 않습니다");
            }
            else if (isOwner == false && isCustomer == true)
            {
                result = _Language.Get("카드정보에 카드소유자 정보가 등록되어 있지 않습니다");
            }
            else if (isOwner == true && isCustomer == false)
            {
                result = _Language.Get("카드정보에 지급거래처 정보가 등록되어 있지 않습니다");
            }

            return result;
        }

        [AjaxOnly]
        public ActionResult CreateCardUser(int cardID)
        {
            var card = _cardDB.GetExpCardByCode(cardID);
            ViewBag.Card = card;

            ExpCardUserVM vm = new ExpCardUserVM { 
                ExpCardID = cardID,
                SameAccount = true
            };

            return View(vm);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateCardUser(ExpCardUserVM vm)
        {
            var chk = true;
            if (!vm.SameAccount && string.IsNullOrEmpty(vm.WriterName))
            {
                chk = false;
                ModelState.AddModelError("WriterName", _Language.Get("작성자에 값을 입력하세요"));
            }

            if (ModelState.IsValid)
            {
                //기간 값 체크 : 시작일과 종료일이 기존의 데이터와 겹치면 안됨
                var chkDate = _cardDB.CheckDateExpCardUser(vm.ExpCardID, vm.StartDate,vm.EndDate);
                if (chkDate) {
                    chk = false;
                    ModelState.AddModelError("StartDate", _Language.Get("설정 기간에 이미 사용자가 존재 합니다"));
                }

                if (chk) {

                    ExpCardUser ecu = new ExpCardUser { 
                        ExpCardID = vm.ExpCardID,
                        UserType = 1,
                        AccountID = vm.UserID
                    };

                    ExpCardUsePeriod ecup = new ExpCardUsePeriod
                    {
                        StartDate = vm.StartDate,
                        EndDate = vm.EndDate
                    };
                    ecu.ExpCardUsePeriod.Add(ecup);
                    _cardDB.AddExpCardUse(ecu);

                    ExpCardUser ecu2 = new ExpCardUser();
                    ecu2.ExpCardID = vm.ExpCardID;
                    ecu2.UserType = 2;
                    if (vm.SameAccount)
                    {
                        ecu2.AccountID = vm.UserID;
                    }
                    else {
                        ecu2.AccountID = vm.WriterID;
                    }
                    _cardDB.AddExpCardUse(ecu2);

                    string s = "expCardManagerCallExpCardUserList();";
                    return JavaScript(s);
                }
            }

            var card = _cardDB.GetExpCardByCode(vm.ExpCardID);
            ViewBag.Card = card;

            return View(vm);
        }

        public string DeleteCardUser(int cardUserID) {
            string result = "fail";
            _cardDB.GetDeleteExpCardUser(cardUserID);
            result = "success";
            return result;
        }

    }
}