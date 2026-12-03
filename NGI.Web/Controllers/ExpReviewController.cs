using NGI.Common.Enums;
using NGI.Common.Resources;
using NGI.Core.ViewModels;
using NGI.Core.WebInterfaces;
using NGI.Web.Filters;
using PagedList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace NGI.Web.Controllers
{
    /// <summary>
    /// 2026-12-03 지출결의서 검토 (재경팀)
    /// - 상신된 지출결의서(일반, 법인카드) / E-Tax(거래처, 임직원)의 결의서(master) / 라인(detail) 조회
    /// - 손익 라인의 비용계정(표준적요) / 코스트센터 / 손익범주 / 검토 여부 수정
    /// - 반려(전자결재 반려) / 저장 / 검토 승인 = 이 메뉴의 수정 권한(UpdateAuth)
    /// 메뉴: Sql/2026-12-03_ExpReview.sql 로 등록
    /// </summary>
    [LoginCheck]
    public class ExpReviewController : BaseController
    {
        private const int PageSize = 10;

        private readonly IServiceAuth _authDB;
        private readonly IExpReview _reviewDB;

        public ExpReviewController(IServiceAuth authDB, IExpReview reviewDB)
        {
            _authDB = authDB;
            _reviewDB = reviewDB;
        }

        private List<bool> CheckAuth(string viewName)
        {
            string controllerName = ControllerContext.RouteData.Values["controller"].ToString();
            return _authDB.GetAuthsOfMenu(controllerName, viewName, _accountID);
        }

        private bool CanUpdate()
        {
            var menuAuth = CheckAuth("Index");
            return menuAuth != null && menuAuth.Count > 1 && menuAuth[1];
        }

        private long? CurrentAuditID()
        {
            return HttpContext.Items["AuditTrail.AuditID"] as long?;   // [AuditTrail] 이 남긴 이번 요청의 감사로그
        }

        [DynamicAjaxOnly]
        [CheckAuth]
        public ActionResult Index()
        {
            ViewBag.MenuAuth = CheckAuth("Index");
            ViewBag.DocTypes = _reviewDB.GetDocTypeOptions();
            ViewBag.Corporations = _reviewDB.GetCorporationOptions();

            var today = DateTime.Today;
            ViewBag.FromDate = new DateTime(today.Year, today.Month, 1).ToString("yyyy-MM-dd");
            ViewBag.ToDate = today.ToString("yyyy-MM-dd");
            return View();
        }

        [AjaxOnly]
        public ActionResult DocList(int? page, string fromDate, string toDate, int? docTypeID, int? corpID, int? status, int? plCategory, string searchStr)
        {
            DateTime from, to;
            if (!DateTime.TryParse(fromDate, out from)) from = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            if (!DateTime.TryParse(toDate, out to)) to = DateTime.Today;
            if (to < from) { var t = from; from = to; to = t; }

            var list = _reviewDB.GetDocs(from, to, docTypeID, corpID, status, plCategory, searchStr);

            int pageNo = page ?? 1;
            int maxPage = Math.Max(1, (int)Math.Ceiling(list.Count / (double)PageSize));
            if (pageNo < 1) pageNo = 1;
            if (pageNo > maxPage) pageNo = maxPage;

            ViewBag.FromDate = from.ToString("yyyy-MM-dd");
            ViewBag.ToDate = to.ToString("yyyy-MM-dd");
            ViewBag.DocTypeID = docTypeID;
            ViewBag.CorpID = corpID;
            ViewBag.Status = status;
            ViewBag.PLCategory = plCategory;
            ViewBag.SearchStr = searchStr;
            ViewBag.page = pageNo;
            ViewBag.MaxPage = maxPage;
            ViewBag.totalCount = list.Count;
            return View(list.ToPagedList(pageNo, PageSize));
        }

        [AjaxOnly]
        public ActionResult LineList(long docID)
        {
            var doc = _reviewDB.GetDoc(docID);
            if (doc == null) return Content("");

            bool canUpdate = CanUpdate();
            bool editable = doc.Status == ExpReviewStatus.Reviewing;
            ViewBag.Doc = doc;
            ViewBag.CanUpdate = canUpdate;
            ViewBag.CanEdit = canUpdate && editable;
            ViewBag.CanReject = canUpdate && (doc.Status == ExpReviewStatus.Reviewing || doc.Status == ExpReviewStatus.Approved);

            var lines = _reviewDB.GetLines(docID);
            if (canUpdate && editable)   // 비손익 라인도 표준적요 변경으로 손익 라인이 될 수 있음
            {
                ViewBag.StandRemarks = _reviewDB.GetStandRemarkOptions(docID);
                ViewBag.CostCenters = _reviewDB.GetCostCenterOptions(docID);
            }
            return View(lines);
        }

        [AjaxOnly]
        public ActionResult LineHistory(long docID, string key)
        {
            ViewBag.Key = key;
            return View(_reviewDB.GetLineHistory(docID, key));
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.지출결의서검토)]
        public string Save(long docID, List<ExpReviewLineSaveVM> items)
        {
            if (!CanUpdate()) return _Language.Get("권한이 없습니다");
            if (items == null || items.Count == 0) return _Language.Get("저장할 라인이 없습니다");

            string message;
            int saved = _reviewDB.SaveLines(docID, items, _accountID, CurrentAuditID(), out message);
            if (message != null) return _Language.Get(message);
            if (saved == 0) return _Language.Get("변경된 내용이 없습니다");
            return "success";
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.시행, DirectObject = (int)ServiceDirectObject.지출결의서검토)]
        public string Approve(long docID)
        {
            if (!CanUpdate()) return _Language.Get("권한이 없습니다");
            var message = _reviewDB.ApproveDoc(docID, _accountID, CurrentAuditID());
            return message == null ? "success" : _Language.Get(message);
        }

        /// <summary>
        /// 반려 준비: 권한/상태 확인 후 현재 결재 라인 ID 반환.
        /// 화면은 이 ID 로 기존 전자결재 반려(/Approval/ActiveApproval, flag=back)를 호출 → 결재선/알림/연계 데이터 처리는 기존 반려와 동일
        /// </summary>
        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult RejectPrepare(long docID)
        {
            if (!CanUpdate()) return Json(new { result = _Language.Get("권한이 없습니다") });
            var doc = _reviewDB.GetDoc(docID);
            if (doc == null || (doc.Status != ExpReviewStatus.Reviewing && doc.Status != ExpReviewStatus.Approved))
            {
                return Json(new { result = _Language.Get("결재 진행 중인 결의서만 반려할 수 있습니다") });
            }
            long alID = _reviewDB.GetCurrentApprovalLineID(docID);
            if (alID == 0) return Json(new { result = _Language.Get("현재 결재 차례인 결재자가 없어 반려할 수 없습니다") });
            return Json(new { result = "success", alID });
        }

        /// <summary>반려 완료 후: 반려가 반영됐으면 검토 승인 기록을 지움 (재상신 시 다시 검토)</summary>
        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public string RejectComplete(long docID)
        {
            if (!CanUpdate()) return _Language.Get("권한이 없습니다");
            var doc = _reviewDB.GetDoc(docID);
            if (doc != null && doc.Status == ExpReviewStatus.Returned)
            {
                _reviewDB.ClearReviewApproval(docID);
            }
            return "success";
        }
    }
}
