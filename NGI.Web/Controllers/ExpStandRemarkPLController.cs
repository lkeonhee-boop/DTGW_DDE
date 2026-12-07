using NGI.Common.Enums;
using NGI.Common.Resources;
using NGI.Core.ViewModels;
using NGI.Core.WebInterfaces;
using NGI.Web.Filters;
using PagedList;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace NGI.Web.Controllers
{
    /// <summary>
    /// 2026-12-03 표준적요관리(손익범주) - 표준적요별 손익범주 선택안내 팝업 설정 (재경팀)
    /// 메뉴: 경비기준정보관리 > 표준적요관리(손익범주)  (Sql/2026-12-03_ExpStandRemarkPLPopup.sql 로 등록)
    /// </summary>
    [LoginCheck]
    public class ExpStandRemarkPLController : BaseController
    {
        private const int PageSize = 15;

        private readonly IServiceAuth _authDB;
        private readonly IExpAccount _expAccountDB;

        public ExpStandRemarkPLController(IServiceAuth authDB, IExpAccount expAccountDB)
        {
            _authDB = authDB;
            _expAccountDB = expAccountDB;
        }

        private List<bool> CheckAuth(string viewName)
        {
            string controllerName = ControllerContext.RouteData.Values["controller"].ToString();
            return _authDB.GetAuthsOfMenu(controllerName, viewName, _accountID);
        }

        [DynamicAjaxOnly]
        [CheckAuth]
        public ActionResult Index()
        {
            ViewBag.MenuAuth = CheckAuth("Index");

            var cors = _expAccountDB.GetCompanies();
            ViewBag.FirstCorID = cors.Select(m => m.ID).FirstOrDefault();
            ViewBag.CorporationLists = cors.Select(m => new SelectListItem { Value = m.ID.ToString(), Text = m.Name }).ToList();
            return View();
        }

        [AjaxOnly]
        public ActionResult PLList(int? page, int corID, string searchStr, string popupUse, string sorting, string plAccount)
        {
            ViewBag.MenuAuth = CheckAuth("Index");

            IEnumerable<ExpStandRemarkPLPopupVM> list = _expAccountDB.GetExpStandRemarkPLPopups(corID, searchStr, popupUse);
            // 2026-12-07 조회조건 손익계정여부: yes = Y(1), no = N(0 또는 저장 안 함)
            if (plAccount == "yes") list = list.Where(m => m.IsPLAccount);
            else if (plAccount == "no") list = list.Where(m => !m.IsPLAccount);
            bool en = LCookie != "ko-KR";

            switch (sorting)
            {
                case "plpCode": list = list.OrderBy(m => m.Code); break;
                case "plpCode_desc": list = list.OrderByDescending(m => m.Code); break;
                case "plpName": list = list.OrderBy(m => en ? m.NameEng : m.Name); break;
                case "plpName_desc": list = list.OrderByDescending(m => en ? m.NameEng : m.Name); break;
                case "plpAccount": list = list.OrderBy(m => m.MainAccountID); break;
                case "plpAccount_desc": list = list.OrderByDescending(m => m.MainAccountID); break;
                case "plpPL": list = list.OrderByDescending(m => m.IsPLAccount).ThenBy(m => m.Code); break;
                case "plpPL_desc": list = list.OrderBy(m => m.IsPLAccount).ThenBy(m => m.Code); break;
                case "plpUse": list = list.OrderByDescending(m => m.UsePopup).ThenBy(m => m.Code); break;
                case "plpUse_desc": list = list.OrderBy(m => m.UsePopup).ThenBy(m => m.Code); break;
                case "plpMsg": list = list.OrderBy(m => m.GuideMessage ?? "￿").ThenBy(m => m.Code); break;
                case "plpMsg_desc": list = list.OrderByDescending(m => m.GuideMessage ?? "").ThenBy(m => m.Code); break;
                default: list = list.OrderBy(m => m.Code); sorting = ""; break;
            }

            var all = list.ToList();
            int totalCount = all.Count;
            int maxPage = (totalCount / PageSize) + (totalCount % PageSize > 0 ? 1 : 0);
            int pageNumber = page ?? 1;
            if (pageNumber < 1) pageNumber = 1;
            if (maxPage > 0 && pageNumber > maxPage) pageNumber = maxPage;

            ViewBag.CorID = corID;
            ViewBag.SearchStr = searchStr;
            ViewBag.PopupUse = popupUse;
            ViewBag.PLAccount = plAccount;
            ViewBag.Sorting = sorting;
            ViewBag.page = pageNumber;
            ViewBag.totalCount = totalCount;
            ViewBag.MaxPage = maxPage;
            ViewBag.PopupCount = all.Count(m => m.UsePopup);

            return View(all.ToPagedList(pageNumber, PageSize));
        }

        /// <summary>선택(체크)된 표준적요의 팝업 설정을 저장</summary>
        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.표준적요관리)]
        public string Save(int corID, List<ExpStandRemarkPLPopupVM> items)
        {
            var menuAuth = CheckAuth("Index");
            if (menuAuth == null || menuAuth.Count < 2 || !menuAuth[1])
            {
                return _Language.Get("권한이 없습니다");
            }

            if (items == null || items.Count == 0)
            {
                return _Language.Get("저장할 표준적요를 선택하세요");
            }

            if (items.Any(m => !string.IsNullOrEmpty(m.GuideMessage) && m.GuideMessage.Trim().Length > 200))
            {
                return _Language.Get("팝업 안내 문구는 200자 이내로 입력하세요");
            }

            // 값이 바뀐 항목만 저장되고, 변경 전/후는 이번 요청의 감사로그 상세에 함께 기록됨
            long? auditID = HttpContext.Items["AuditTrail.AuditID"] as long?;   // [AuditTrail] 이 남긴 이번 요청의 감사로그
            int saved = _expAccountDB.SaveExpStandRemarkPLPopups(corID, items, _accountID, auditID);
            if (saved == 0)
            {
                return _Language.Get("변경된 내용이 없습니다");
            }
            return "success";
        }
    }
}
