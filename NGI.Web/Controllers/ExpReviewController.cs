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
    /// - 대상자: 결의서 결재선의 검토 단계(검토그룹)에 있는 사람. 목록에는 내가 검토자인 결의서만 보임
    /// - 반려 / 저장 / 검토 승인: 결재선의 검토 단계가 현재 차례이고 내가 그 검토 대상일 때만
    ///   검토 승인 = 기존 전자결재의 검토 단계 결재(다음 결재자로 진행), 반려 = 기존 전자결재 반려
    /// - 메뉴(화면) 권한은 화면을 여는 데만 사용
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

        private static readonly int[] PageSizes = { 10, 20, 50, 100 };

        private static void ParseDates(string fromDate, string toDate, out DateTime from, out DateTime to)
        {
            if (!DateTime.TryParse(fromDate, out from)) from = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            if (!DateTime.TryParse(toDate, out to)) to = DateTime.Today;
            if (to < from) { var t = from; from = to; to = t; }
        }

        /// <summary>결의서 목록 정렬: key 또는 key_desc (없으면 조회 순서 그대로 = 결의일자 최신순)</summary>
        private static List<ExpReviewDocVM> SortDocs(List<ExpReviewDocVM> list, string sorting)
        {
            if (string.IsNullOrEmpty(sorting)) return list;
            bool desc = sorting.EndsWith("_desc");
            string key = desc ? sorting.Substring(0, sorting.Length - 5) : sorting;
            Func<ExpReviewDocVM, object> sel;
            switch (key)
            {
                case "docNo": sel = d => d.DocumentNo; break;
                case "docType": sel = d => d.DocTypeName; break;
                case "writer": sel = d => d.WriterName; break;
                case "corp": sel = d => d.CorporationName; break;
                case "regDate": sel = d => d.RegDate; break;
                case "amount": sel = d => d.TotalAmt; break;
                case "review": sel = d => d.PLLineCount == 0 ? -1d : d.ReviewedCount / (double)d.PLLineCount; break;
                case "status": sel = d => d.Status; break;
                case "reviewer": sel = d => d.ReviewerName; break;
                case "comment": sel = d => d.ReviewComment; break;
                default: return list;
            }
            return (desc ? list.OrderByDescending(sel) : list.OrderBy(sel)).ToList();   // 안정 정렬: 같은 값은 기존 순서 유지
        }

        [AjaxOnly]
        public ActionResult DocList(int? page, int? pageCount, string fromDate, string toDate, int? docTypeID, int? corpID, int? status, int? plCategory, string searchStr, string sorting)
        {
            DateTime from, to;
            ParseDates(fromDate, toDate, out from, out to);

            var list = SortDocs(_reviewDB.GetDocs(_accountID, from, to, docTypeID, corpID, status, plCategory, searchStr), sorting);
            ViewBag.Sorting = sorting;

            int pageSize = pageCount != null && PageSizes.Contains(pageCount.Value) ? pageCount.Value : PageSize;
            int pageNo = page ?? 1;
            int maxPage = Math.Max(1, (int)Math.Ceiling(list.Count / (double)pageSize));
            if (pageNo < 1) pageNo = 1;
            if (pageNo > maxPage) pageNo = maxPage;

            ViewBag.PageCount = pageSize;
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
            return View(list.ToPagedList(pageNo, pageSize));
        }

        /// <summary>결의서 목록 Excel 다운로드: 화면 조회조건 그대로, 페이지 구분 없이 전체 (내가 검토자인 결의서만)</summary>
        public FileResult ExcelDownload(string fromDate, string toDate, int? docTypeID, int? corpID, int? status, int? plCategory, string searchStr, string sorting)
        {
            DateTime from, to;
            ParseDates(fromDate, toDate, out from, out to);
            var list = SortDocs(_reviewDB.GetDocs(_accountID, from, to, docTypeID, corpID, status, plCategory, searchStr), sorting);

            Func<int, string> statusText = s => s == ExpReviewStatus.Reviewing ? "회계 검토중"
                                              : s == ExpReviewStatus.Approved ? "검토 승인"
                                              : s == ExpReviewStatus.Returned ? "반려"
                                              : s == ExpReviewStatus.Waiting ? "검토 전"
                                              : "결재완료";
            string[] headers = { "No.", "문서번호", "문서서식", "작성자", "사업부", "결의일자", "금액", "손익 라인", "검토완료 라인", "문서상태", "검토자", "검토 의견" };
            int[] widths = { 8, 22, 40, 22, 22, 13, 16, 11, 13, 13, 18, 60 };

            using (var package = new OfficeOpenXml.ExcelPackage())
            {
                var ws = package.Workbook.Worksheets.Add("지출결의서 검토");
                for (int c = 0; c < headers.Length; c++)
                {
                    ws.Column(c + 1).Width = widths[c];
                    ws.Cells[1, c + 1].Value = headers[c];
                }
                var head = ws.Cells[1, 1, 1, headers.Length];
                head.Style.Font.Bold = true;
                head.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                head.Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;
                head.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                head.Style.Fill.BackgroundColor.SetColor(System.Drawing.ColorTranslator.FromHtml("#e2efda"));
                ws.Row(1).Height = 26;

                int r = 2;
                foreach (var d in list)
                {
                    ws.Cells[r, 1].Value = r - 1;
                    ws.Cells[r, 2].Value = d.DocumentNo;
                    ws.Cells[r, 3].Value = d.DocTypeName;
                    ws.Cells[r, 4].Value = d.WriterName;
                    ws.Cells[r, 5].Value = d.CorporationName;
                    ws.Cells[r, 6].Value = d.RegDate.ToString("yyyy-MM-dd");
                    ws.Cells[r, 7].Value = d.TotalAmt;
                    ws.Cells[r, 7].Style.Numberformat.Format = "#,##0";
                    ws.Cells[r, 8].Value = d.PLLineCount;
                    ws.Cells[r, 9].Value = d.ReviewedCount;
                    ws.Cells[r, 10].Value = statusText(d.Status);
                    ws.Cells[r, 11].Value = d.ReviewerName;
                    ws.Cells[r, 12].Value = d.ReviewComment;
                    r++;
                }

                var all = ws.Cells[1, 1, Math.Max(1, r - 1), headers.Length];
                all.Style.Font.Name = "맑은 고딕";
                all.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                all.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                all.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                all.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                if (r > 2)
                {
                    ws.Cells[2, 1, r - 1, 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                    ws.Cells[2, 6, r - 1, 6].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                    ws.Cells[2, 8, r - 1, 10].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                }
                ws.View.FreezePanes(2, 1);

                var fileName = "지출결의서검토_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xlsx";
                return File(package.GetAsByteArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
        }

        [AjaxOnly]
        public ActionResult LineList(long docID)
        {
            var doc = _reviewDB.GetDoc(docID, _accountID);
            if (doc == null) return Content("");

            ViewBag.Doc = doc;
            ViewBag.CanEdit = doc.IsMyTurn;     // 수정 / 저장 / 검토 승인 / 반려 모두 내 검토 차례일 때만

            // 2026-12-07 비용계정(표준적요) / 코스트센터는 작성화면과 같은 선택 팝업(/ExpSharedUI)으로 변경
            var lines = _reviewDB.GetLines(docID);
            ViewBag.PLPopups = _reviewDB.GetPLPopupStandRemarkIDs();   // 2026-12-07 손익범주 기본값 (팝업 미사용: 영업, 사용: 선택 필수)
            return View(lines);
        }

        /// <summary>2026-12-07 표준적요를 바꾸면 손익범주 입력을 작성화면과 같은 손익범주 팝업 설정으로 다시 그림</summary>
        [AjaxOnly]
        public JsonResult StandRemarkPL(long docID, int standRemarkID)
        {
            if (_reviewDB.GetDoc(docID, _accountID) == null) return Json(null, JsonRequestBehavior.AllowGet);
            return Json(_reviewDB.GetStandRemarkPL(standRemarkID, (string)ViewBag.LCookie != "ko-KR"), JsonRequestBehavior.AllowGet);
        }

        [AjaxOnly]
        public ActionResult LineHistory(long docID, string key)
        {
            if (_reviewDB.GetDoc(docID, _accountID) == null) return Content("");
            ViewBag.Key = key;
            return View(_reviewDB.GetLineHistory(docID, key));
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.지출결의서검토)]
        public string Save(long docID, List<ExpReviewLineSaveVM> items)
        {
            if (items == null || items.Count == 0) return _Language.Get("저장할 라인이 없습니다");

            string message;
            int saved = _reviewDB.SaveLines(docID, items, _accountID, CurrentAuditID(), out message);
            if (message != null) return _Language.Get(message);
            if (saved == 0) return _Language.Get("변경된 내용이 없습니다");
            return "success";
        }

        /// <summary>
        /// 검토 승인 준비: 내 검토 차례 + 손익 라인 모두 검토완료 확인 후 검토 단계 결재 라인 ID 반환.
        /// 화면은 이 ID 로 기존 전자결재 결재(/Approval/ActiveApproval, flag=front)를 호출 → 검토 단계 결재 후 다음 결재자로 진행
        /// </summary>
        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult ApprovePrepare(long docID)
        {
            long alID;
            var message = _reviewDB.PrepareApprove(docID, _accountID, out alID);
            if (message != null) return Json(new { result = _Language.Get(message) });
            return Json(new { result = "success", alID });
        }

        /// <summary>검토 단계 결재 후: 결재가 반영됐으면 검토 승인 기록 + 감사로그</summary>
        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.시행, DirectObject = (int)ServiceDirectObject.지출결의서검토)]
        public string ApproveComplete(long docID)
        {
            return _reviewDB.CompleteApprove(docID, _accountID, CurrentAuditID()) ? "success" : _Language.Get("검토 단계 결재가 반영되지 않았습니다");
        }

        /// <summary>
        /// 반려 준비: 내 검토 차례인지 확인 후 검토 단계 결재 라인 ID 반환.
        /// 화면은 이 ID 로 기존 전자결재 반려(/Approval/ActiveApproval, flag=back)를 호출 → 결재선/알림/연계 데이터 처리는 기존 반려와 동일
        /// </summary>
        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult RejectPrepare(long docID)
        {
            var message = _reviewDB.CheckMyTurn(docID, _accountID);
            if (message != null) return Json(new { result = _Language.Get(message) });
            long alID = _reviewDB.GetMyReviewLineID(docID, _accountID);
            if (alID == 0) return Json(new { result = _Language.Get("검토 단계 결재 라인을 찾을 수 없습니다") });
            return Json(new { result = "success", alID });
        }

        /// <summary>반려 완료 후: 반려가 반영됐으면 검토 승인 기록을 지움 (재상신 시 다시 검토)</summary>
        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public string RejectComplete(long docID)
        {
            var doc = _reviewDB.GetDoc(docID, _accountID);
            if (doc != null && doc.Status == ExpReviewStatus.Returned)
            {
                _reviewDB.ClearReviewApproval(docID);
            }
            return "success";
        }
    }
}
