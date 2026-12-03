using NGI.Common.Helpers;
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
    public class ExpCardUserController : BaseController
    {
        private readonly IServiceAuth _authDB;
        private readonly IExpCard _cardDB;
        public ExpCardUserController(IServiceAuth authDB, IExpCard cardDB)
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
        public ActionResult ExpCardUserList(int? page, string searchStr, string sorting)
        {
            if (page == null || page == 0) { page = 1; }
                ViewBag.page = page;


            //0: 소유자, 1: 사용자, 2: 작성자
            var cardUsers = _cardDB.GetExpCardUsersAll();

            if (!string.IsNullOrEmpty(searchStr))
            {

                //2022-07-26 : 카드번호 암호화로 인해서 일단 리스트 만들어서 복호화하고, 비교해서 해당 카드이면 카드 넘버를 이용해서 검색
                var cardLists = cardUsers.Select(m => m.ExpCard).Distinct().ToList();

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

                cardUsers = cardUsers.Where(m => cardSearchIDs.Contains(m.ExpCardID) || m.ExpCard.Name.Contains(searchStr) || m.ExpCard.NameEng.Contains(searchStr));
            }
            ViewBag.SearchStr = searchStr;

            int totalCount = cardUsers.Count() / 2;
            ViewBag.totalCount = totalCount;
            int pageSize = 20; //반드시 짝수여야함 사용자/작성자를 모두 부르고 있으므로 리스트에서는 1/2씩 리스트 업 하고 있음
            int pageNumber = (page ?? 1);
            int maxPage = (totalCount / (pageSize / 2)) + (totalCount % (pageSize / 2) > 0 ? 1 : 0);
            ViewBag.MaxPage = maxPage;

            return View(cardUsers.ToPagedList(pageNumber, pageSize));
        }

    }
}