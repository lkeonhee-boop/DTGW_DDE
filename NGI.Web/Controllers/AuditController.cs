using NGI.Common.Enums;
using NGI.Core.WebInterfaces;
using NGI.Web.Filters;
using NReco.PdfGenerator;
using OfficeOpenXml;
using PagedList;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace NGI.Web.Controllers
{
    [LoginCheck]
    public class AuditController : BaseController
    {
        private readonly IServiceAudit _auditDB;
        private readonly IAccount _accountDB;
        private readonly IServiceMenu _menuDB;
        public AuditController(IServiceAudit auditDB, IAccount accountDB, IServiceMenu menuDB)
        {
            _auditDB = auditDB;
            _accountDB = accountDB;
            _menuDB = menuDB;
        }

        [DynamicAjaxOnly]
        [CheckAuth]
        public ActionResult Index()
        {
            return View();
        }

        #region 직원별 감사로그
        [AjaxOnly]
        public ActionResult AuditAccountTab()
        {
            var values = from ServiceDirectObject e in Enum.GetValues(typeof(ServiceDirectObject))
                         select new { ID = (int)e, Name = e.ToString() };
            ViewBag.DirectObjects = new SelectList(values, "ID", "Name");

            var values2 = from ServiceAct e in Enum.GetValues(typeof(ServiceAct))
                          select new { ID = (int)e, Name = e.ToString() };
            ViewBag.Acts = new SelectList(values2, "ID", "Name");
            return View();
        }

        [AjaxOnly]
        public ActionResult AccountList(int? useFlag)
        {
            int useChk = 0;
            if (useFlag != null && useFlag != 0)
            {
                useChk = (int)useFlag;
            }
            ViewBag.UseFlag = useChk;

            var emps = _accountDB.GetAccountAll();
            if (useChk != 0)
            {
                if (useChk == 1)
                {
                    emps = emps.Where(m => m.StateFlag == true).ToList();
                }
                else
                {
                    emps = emps.Where(m => m.StateFlag == false).ToList();
                }
            }
            return View(emps.ToList());
        }

        [AjaxOnly]
        public ActionResult AuditList(int? page, int? act, int? directObject, int? accountID, int? menuID, string startDateStr, string endDateStr, string searchStr, string sorting)
        {
            if (page == null || page == 0) { page = 1; }
            ViewBag.page = page;

            var toDay = DateTime.Now;
            var endDay = Convert.ToDateTime(toDay.AddDays(1).ToShortDateString());
            var startDay = Convert.ToDateTime(toDay.AddMonths(-1).ToShortDateString());

            if (!string.IsNullOrEmpty(startDateStr))
            {
                startDay = Convert.ToDateTime(startDateStr);
            }
            ViewBag.StartDateStr = startDateStr;
            if (!string.IsNullOrEmpty(endDateStr))
            {
                endDay = Convert.ToDateTime(endDateStr).AddDays(1);
            }
            ViewBag.EndDateStr = endDateStr;

            var audits = _auditDB.GetAuditsAll();
            if (accountID != null && accountID != 0)
            {
                audits = audits.Where(m => m.AccountID == (int)accountID);
            }
            ViewBag.AccountID = accountID;

            if (menuID != null && menuID != 0)
            {
                //로그인 = 1,로그아웃,사용자정보,부서정보,직급정보,그룹권한,그룹,직원정보,비밀번호초기화
                switch (menuID)
                {
                    case 2:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.직원정보 || m.DirectObject == (int)ServiceDirectObject.비밀번호초기화);
                        break;
                    case 4:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.부서정보 || m.DirectObject == (int)ServiceDirectObject.직급정보);
                        break;
                    case 5:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.그룹권한 || m.DirectObject == (int)ServiceDirectObject.그룹);
                        break;
                    case 12:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.개인주소그룹 || m.DirectObject == (int)ServiceDirectObject.개인주소록 || m.DirectObject == (int)ServiceDirectObject.공유주소그룹 || m.DirectObject == (int)ServiceDirectObject.공유주소록);
                        break;
                    case 18:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.게시판관리);
                        break;
                    case 9:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.게시판);
                        break;
                    case 17:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.설문조사관리);
                        break;
                    case 15:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.설문조사);
                        break;
                    case 19:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.자원예약관리);
                        break;
                    case 11:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.자원예약);
                        break;
                    case 20:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.스케쥴관리);
                        break;

                    case 10:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.스케쥴);
                        break;
                    case 14:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.쪽지);
                        break;
                    case 13:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.자료실);
                        break;
                    case 21:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.웹메일관리);
                        break;
                    case 8:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.웹메일);
                        break;
                    case 26:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.프로젝트 || m.DirectObject == (int)ServiceDirectObject.프로젝트이벤트);
                        break;
                    case 22:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.전자결재관리 || m.DirectObject == (int)ServiceDirectObject.결재선관리 || m.DirectObject == (int)ServiceDirectObject.법인정보 || m.DirectObject == (int)ServiceDirectObject.문서서식);
                        break;
                    case 7:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.전자결재 || m.DirectObject == (int)ServiceDirectObject.알림설정 || m.DirectObject == (int)ServiceDirectObject.대리결재 || m.DirectObject == (int)ServiceDirectObject.결재문서회수 || m.DirectObject == (int)ServiceDirectObject.결재처리 || m.DirectObject == (int)ServiceDirectObject.전자결재알림);
                        break;

                    default:
                        audits = audits.Where(m => m.DirectObject == 0);
                        break;
                }
            }
            ViewBag.MenuID = menuID;

            if (directObject != null && directObject != 0)
            {
                audits = audits.Where(m => m.DirectObject == (int)directObject);
            }
            ViewBag.DirectObject = directObject;

            if (act != null && act != 0)
            {
                switch (act)
                {
                    case 8:
                        audits = audits.Where(m => m.Act == 1 && m.WhereString.Contains("D365") && !m.WhereString.Contains("success") && !m.WhereString.Contains("정상"));
                        break;
                    default:
                        audits = audits.Where(m => m.Act == (int)act);
                        break;
                }
                
            }
            ViewBag.Act = act;

            audits = audits.Where(m => m.WhenDate > startDay && m.WhenDate < endDay);

            if (!string.IsNullOrEmpty(searchStr))
            {
                audits = audits.Where(m => m.WhereString.Contains(searchStr) || m.Name.Contains(searchStr) || m.IPAddress.Contains(searchStr));
            }
            ViewBag.SearchStr = searchStr;

            if (!string.IsNullOrEmpty(sorting))
            {
                switch (sorting)
                {
                    case "accountName":
                        audits = audits.OrderBy(m => m.Name).ThenByDescending(m => m.ID);
                        break;
                    case "accountName_desc":
                        audits = audits.OrderByDescending(m => m.Name).ThenByDescending(m => m.ID);
                        break;
                    case "whenDate":
                        audits = audits.OrderBy(m => m.WhenDate);
                        break;
                    case "whenDate_desc":
                        audits = audits.OrderByDescending(m => m.WhenDate);
                        break;
                    case "whereString":
                        audits = audits.OrderBy(m => m.WhereString).ThenByDescending(m => m.ID);
                        break;
                    case "whereString_desc":
                        audits = audits.OrderByDescending(m => m.WhereString).ThenByDescending(m => m.ID);
                        break;
                    case "directObject":
                        audits = audits.OrderBy(m => m.DirectObject).ThenByDescending(m => m.ID);
                        break;
                    case "directObject_desc":
                        audits = audits.OrderByDescending(m => m.DirectObject).ThenByDescending(m => m.ID);
                        break;
                    case "act":
                        audits = audits.OrderBy(m => m.Act).ThenByDescending(m => m.ID);
                        break;
                    case "act_desc":
                        audits = audits.OrderByDescending(m => m.Act).ThenByDescending(m => m.ID);
                        break;
                    case "logLevel":
                        audits = audits.OrderBy(m => m.LogLevel).ThenByDescending(m => m.ID);
                        break;
                    case "logLevel_desc":
                        audits = audits.OrderByDescending(m => m.LogLevel).ThenByDescending(m => m.ID);
                        break;
                    case "ipAddress":
                        audits = audits.OrderBy(m => m.IPAddress).ThenByDescending(m => m.ID);
                        break;
                    case "ipAddress_desc":
                        audits = audits.OrderByDescending(m => m.IPAddress).ThenByDescending(m => m.ID);
                        break;
                    default:
                        audits = audits.OrderByDescending(m => m.ID);
                        break;
                }
            }
            ViewBag.Sorting = sorting;

            int totalCount = audits.Count();
            ViewBag.totalCount = totalCount;

            int pageSize = 12;//(pageCount ?? 5);
            HttpCookie cookie = Request.Cookies["_mdioption"];
            if (cookie != null)
            {
                if (Request.Cookies["_mdioption"]?.Value == "0")
                {
                    pageSize = 15;//(pageCount ?? 5);
                }
            }
            int pageNumber = (page ?? 1);
            int maxPage = (totalCount / pageSize) + (totalCount % pageSize > 0 ? 1 : 0);
            ViewBag.MaxPage = maxPage;

            return View(audits.ToPagedList(pageNumber, pageSize));
        }
        #endregion

        #region 메뉴별 감사로그
        [AjaxOnly]
        public ActionResult AuditMenuTab()
        {
            var values2 = from ServiceAct e in Enum.GetValues(typeof(ServiceAct))
                          select new { ID = (int)e, Name = e.ToString() };
            ViewBag.Acts = new SelectList(values2, "ID", "Name");
            return View();
        }

        [AjaxOnly]
        public ActionResult MenuList(int? useFlag)
        {
            int useChk = 0;
            if (useFlag != null && useFlag != 0)
            {
                useChk = (int)useFlag;
            }
            ViewBag.UseFlag = useChk;

            var menus = _menuDB.GetClickMenuAll();
            if (useChk != 0)
            {
                if (useChk == 1)
                {
                    menus = menus.Where(m => m.StateFlag == true).ToList();
                }
                else
                {
                    menus = menus.Where(m => m.StateFlag == false).ToList();
                }
            }

            return View(menus);
        }
        #endregion

        #region 상세부분뷰들
        [AjaxOnly]
        public ActionResult AuditDetailView(long auditID)
        {
            var directObject = _auditDB.GetDirectObjectByCode(auditID);
            switch (directObject)
            {
                case 3:
                    return RedirectToAction("AuditProfile", "Audit", new { auditID });
                case 4:
                    return RedirectToAction("AuditDepartment", "Audit", new { auditID });
                case 5:
                    return RedirectToAction("AuditPosition", "Audit", new { auditID });
                case 6:
                    return RedirectToAction("AuditAuthority", "Audit", new { auditID });
                case 7:
                    return RedirectToAction("AuditAccountGroup", "Audit", new { auditID });
                case 8:
                case 9:
                    return RedirectToAction("AuditAccount", "Audit", new { auditID });
                case 10:
                case 11:
                case 12:
                case 13:
                    return RedirectToAction("AuditAddressBook", "Audit", new { auditID });
                case 14:
                    return RedirectToAction("AuditBoardManger", "Audit", new { auditID });
                case 22:
                    return RedirectToAction("AuditBoard", "Audit", new { auditID });
                case 15:
                    return RedirectToAction("AuditSurveyManger", "Audit", new { auditID });
                case 25:
                    return RedirectToAction("AuditSurvey", "Audit", new { auditID });
                case 16:
                    return RedirectToAction("AuditResourceManager", "Audit", new { auditID });
                case 26:
                    return RedirectToAction("AuditResource", "Audit", new { auditID });
                case 17:
                    return RedirectToAction("AuditScheduleManager", "Audit", new { auditID });
                case 23:
                    return RedirectToAction("AuditSchedule", "Audit", new { auditID });
                case 24:
                    return RedirectToAction("AuditMessage", "Audit", new { auditID });
                case 28:
                    return RedirectToAction("AuditReferenceRoom", "Audit", new { auditID });
                case 18:
                    return RedirectToAction("AuditWebMailManager", "Audit", new { auditID });
                case 21:
                    return RedirectToAction("AuditWebMail", "Audit", new { auditID });
                case 29:
                case 30:
                    return RedirectToAction("AuditProject", "Audit", new { auditID });
                case 19:
                case 31:
                case 32:
                case 33:
                    return RedirectToAction("AuditApprovalManager", "Audit", new { auditID });
                case 20:
                case 34:
                case 35:
                case 36:
                case 37:
                case 38:
                case 45:
                    return RedirectToAction("AuditApproval", "Audit", new { auditID });
                case 41:
                    return RedirectToAction("AccessAuthority", "Audit", new { auditID });
                case 42:
                    return RedirectToAction("AuditFundExe", "Audit", new { auditID });
                case (int)ServiceDirectObject.표준적요관리:
                    return RedirectToAction("AuditStandRemarkPL", "Audit", new { auditID });
                case (int)ServiceDirectObject.지출결의서검토:
                    return RedirectToAction("AuditExpReview", "Audit", new { auditID });
            }

            return View();
        }


        /// <summary>표준적요관리(손익범주) 저장: 변경된 표준적요별 변경 전/후</summary>
        [AjaxOnly]
        public ActionResult AuditStandRemarkPL(long auditID)
        {
            var audit = _auditDB.GetServiceAuditByCode(auditID);
            // 저장 시 남긴 변경 전/후 (ServiceAuditDetail SaveType 5, JSON)
            var changes = new List<NGI.Core.ViewModels.ExpStandRemarkPLChangeVM>();
            var detail = audit == null ? null : audit.ServiceAuditDetail.Where(m => m.SaveType == 5).OrderBy(m => m.ID).FirstOrDefault();
            if (detail != null && !string.IsNullOrEmpty(detail.Detail))
            {
                try
                {
                    changes = Newtonsoft.Json.JsonConvert.DeserializeObject<List<NGI.Core.ViewModels.ExpStandRemarkPLChangeVM>>(detail.Detail)
                              ?? changes;
                }
                catch (Newtonsoft.Json.JsonException) { }
            }
            ViewBag.Changes = changes;
            return View(audit);
        }

        /// <summary>2026-12-03 지출결의서 검토: 라인 저장(변경 전/후) / 검토 승인</summary>
        [AjaxOnly]
        public ActionResult AuditExpReview(long auditID)
        {
            var audit = _auditDB.GetServiceAuditByCode(auditID);
            var changes = new List<NGI.Core.ViewModels.ExpReviewChangeVM>();
            var detail = audit == null ? null : audit.ServiceAuditDetail.Where(m => m.SaveType == 5).OrderBy(m => m.ID).FirstOrDefault();
            if (detail != null && !string.IsNullOrEmpty(detail.Detail))
            {
                try
                {
                    changes = Newtonsoft.Json.JsonConvert.DeserializeObject<List<NGI.Core.ViewModels.ExpReviewChangeVM>>(detail.Detail)
                              ?? changes;
                }
                catch (Newtonsoft.Json.JsonException) { }
            }
            ViewBag.Changes = changes;
            return View(audit);
        }

        [AjaxOnly]
        public ActionResult AuditFundExe(long auditID)
        {
            var audit = _auditDB.GetServiceAuditByCode(auditID);
            return View(audit);
        }

        [AjaxOnly]
        public ActionResult AccessAuthority(long auditID)
        {
            var audit = _auditDB.GetServiceAuditByCode(auditID);
            return View(audit);
        }

        [AjaxOnly]
        public ActionResult AuditApproval(long auditID)
        {
            var audit = _auditDB.GetServiceAuditByCode(auditID);
            return View(audit);
        }
        [AjaxOnly]
        public ActionResult AuditApprovalManager(long auditID)
        {
            var audit = _auditDB.GetServiceAuditByCode(auditID);
            return View(audit);
        }
        [AjaxOnly]
        public ActionResult AuditProject(long auditID)
        {
            var audit = _auditDB.GetServiceAuditByCode(auditID);
            return View(audit);
        }
        [AjaxOnly]
        public ActionResult AuditWebMail(long auditID)
        {
            var audit = _auditDB.GetServiceAuditByCode(auditID);
            return View(audit);
        }
        [AjaxOnly]
        public ActionResult AuditWebMailManager(long auditID)
        {
            var audit = _auditDB.GetServiceAuditByCode(auditID);
            return View(audit);
        }
        [AjaxOnly]
        public ActionResult AuditReferenceRoom(long auditID)
        {
            var audit = _auditDB.GetServiceAuditByCode(auditID);
            return View(audit);
        }
        [AjaxOnly]
        public ActionResult AuditMessage(long auditID)
        {
            var audit = _auditDB.GetServiceAuditByCode(auditID);
            return View(audit);
        }
        [AjaxOnly]
        public ActionResult AuditSchedule(long auditID)
        {
            var audit = _auditDB.GetServiceAuditByCode(auditID);
            return View(audit);
        }
        [AjaxOnly]
        public ActionResult AuditScheduleManager(long auditID)
        {
            var audit = _auditDB.GetServiceAuditByCode(auditID);
            return View(audit);
        }
        [AjaxOnly]
        public ActionResult AuditResource(long auditID)
        {
            var audit = _auditDB.GetServiceAuditByCode(auditID);
            return View(audit);
        }
        [AjaxOnly]
        public ActionResult AuditResourceManager(long auditID)
        {
            var audit = _auditDB.GetServiceAuditByCode(auditID);
            return View(audit);
        }

        [AjaxOnly]
        public ActionResult AuditSurvey(long auditID)
        {
            var audit = _auditDB.GetServiceAuditByCode(auditID);
            return View(audit);
        }

        [AjaxOnly]
        public ActionResult AuditSurveyManger(long auditID)
        {
            var audit = _auditDB.GetServiceAuditByCode(auditID);
            return View(audit);
        }

        [AjaxOnly]
        public ActionResult AuditBoard(long auditID)
        {
            var audit = _auditDB.GetServiceAuditByCode(auditID);
            return View(audit);
        }

        [AjaxOnly]
        public ActionResult AuditBoardManger(long auditID)
        {
            var audit = _auditDB.GetServiceAuditByCode(auditID);
            return View(audit);
        }
        [AjaxOnly]
        public ActionResult AuditAddressBook(long auditID)
        {
            var audit = _auditDB.GetServiceAuditByCode(auditID);
            return View(audit);
        }

        [AjaxOnly]
        public ActionResult AuditAccount(long auditID)
        {
            var audit = _auditDB.GetServiceAuditByCode(auditID);
            return View(audit);
        }

        [AjaxOnly]
        public ActionResult AuditAccountGroup(long auditID)
        {
            var audit = _auditDB.GetServiceAuditByCode(auditID);
            return View(audit);
        }

        [AjaxOnly]
        public ActionResult AuditAuthority(long auditID)
        {
            var audit = _auditDB.GetServiceAuditByCode(auditID);
            return View(audit);
        }

        [AjaxOnly]
        public ActionResult AuditPosition(long auditID)
        {
            var audit = _auditDB.GetServiceAuditByCode(auditID);
            return View(audit);
        }

        [AjaxOnly]
        public ActionResult AuditDepartment(long auditID)
        {
            var audit = _auditDB.GetServiceAuditByCode(auditID);
            return View(audit);
        }

        [AjaxOnly]
        public ActionResult AuditProfile(long auditID)
        {
            var audit = _auditDB.GetServiceAuditByCode(auditID);
            return View(audit);
        }
        #endregion

        #region [ 엑셀다운로드 직원 ]
        public FileResult ConvertorExcelAccount(int? act, int? directObject, int? accountID, int? menuID, string startDateStr, string endDateStr, string searchStr, string sorting)
        {

            var toDay = DateTime.Now;
            var endDay = Convert.ToDateTime(toDay.AddDays(1).ToShortDateString());
            var startDay = Convert.ToDateTime(toDay.AddMonths(-1).ToShortDateString());

            if (!string.IsNullOrEmpty(startDateStr))
            {
                startDay = Convert.ToDateTime(startDateStr);
            }
            ViewBag.StartDateStr = startDateStr;
            if (!string.IsNullOrEmpty(endDateStr))
            {
                endDay = Convert.ToDateTime(endDateStr).AddDays(1);
            }
            ViewBag.EndDateStr = endDateStr;

            var audits = _auditDB.GetAuditsAll();
            if (accountID != null && accountID != 0)
            {
                audits = audits.Where(m => m.AccountID == (int)accountID);
            }
            ViewBag.AccountID = accountID;

            if (menuID != null && menuID != 0)
            {
                //로그인 = 1,로그아웃,사용자정보,부서정보,직급정보,그룹권한,그룹,직원정보,비밀번호초기화
                switch (menuID)
                {
                    case 2:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.직원정보 || m.DirectObject == (int)ServiceDirectObject.비밀번호초기화);
                        break;
                    case 4:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.부서정보 || m.DirectObject == (int)ServiceDirectObject.직급정보);
                        break;
                    case 5:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.그룹권한 || m.DirectObject == (int)ServiceDirectObject.그룹);
                        break;
                    case 12:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.개인주소그룹 || m.DirectObject == (int)ServiceDirectObject.개인주소록 || m.DirectObject == (int)ServiceDirectObject.공유주소그룹 || m.DirectObject == (int)ServiceDirectObject.공유주소록);
                        break;
                    case 18:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.게시판관리);
                        break;
                    case 9:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.게시판);
                        break;
                    case 17:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.설문조사관리);
                        break;
                    case 15:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.설문조사);
                        break;
                    case 19:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.자원예약관리);
                        break;
                    case 11:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.자원예약);
                        break;
                    case 20:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.스케쥴관리);
                        break;

                    case 10:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.스케쥴);
                        break;
                    case 14:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.쪽지);
                        break;
                    case 13:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.자료실);
                        break;
                    case 21:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.웹메일관리);
                        break;
                    case 8:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.웹메일);
                        break;
                    case 26:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.프로젝트 || m.DirectObject == (int)ServiceDirectObject.프로젝트이벤트);
                        break;
                    case 22:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.전자결재관리 || m.DirectObject == (int)ServiceDirectObject.결재선관리 || m.DirectObject == (int)ServiceDirectObject.법인정보 || m.DirectObject == (int)ServiceDirectObject.문서서식);
                        break;
                    case 7:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.전자결재 || m.DirectObject == (int)ServiceDirectObject.알림설정 || m.DirectObject == (int)ServiceDirectObject.대리결재 || m.DirectObject == (int)ServiceDirectObject.결재문서회수 || m.DirectObject == (int)ServiceDirectObject.결재처리 || m.DirectObject == (int)ServiceDirectObject.전자결재알림);
                        break;

                    default:
                        audits = audits.Where(m => m.DirectObject == 0);
                        break;
                }
            }
            ViewBag.MenuID = menuID;

            if (directObject != null && directObject != 0)
            {
                audits = audits.Where(m => m.DirectObject == (int)directObject);
            }
            ViewBag.DirectObject = directObject;

            if (act != null && act != 0)
            {
                switch (act)
                {
                    case 8:
                        audits = audits.Where(m => m.Act == 1 && m.WhereString.Contains("D365") && !m.WhereString.Contains("success") && !m.WhereString.Contains("정상"));
                        break;
                    default:
                        audits = audits.Where(m => m.Act == (int)act);
                        break;
                }

            }
            ViewBag.Act = act;

            audits = audits.Where(m => m.WhenDate > startDay && m.WhenDate < endDay);

            if (!string.IsNullOrEmpty(searchStr))
            {
                audits = audits.Where(m => m.WhereString.Contains(searchStr) || m.Name.Contains(searchStr) || m.IPAddress.Contains(searchStr));
            }
            ViewBag.SearchStr = searchStr;

            if (!string.IsNullOrEmpty(sorting))
            {
                switch (sorting)
                {
                    case "accountName":
                        audits = audits.OrderBy(m => m.Name).ThenByDescending(m => m.ID);
                        break;
                    case "accountName_desc":
                        audits = audits.OrderByDescending(m => m.Name).ThenByDescending(m => m.ID);
                        break;
                    case "whenDate":
                        audits = audits.OrderBy(m => m.WhenDate);
                        break;
                    case "whenDate_desc":
                        audits = audits.OrderByDescending(m => m.WhenDate);
                        break;
                    case "whereString":
                        audits = audits.OrderBy(m => m.WhereString).ThenByDescending(m => m.ID);
                        break;
                    case "whereString_desc":
                        audits = audits.OrderByDescending(m => m.WhereString).ThenByDescending(m => m.ID);
                        break;
                    case "directObject":
                        audits = audits.OrderBy(m => m.DirectObject).ThenByDescending(m => m.ID);
                        break;
                    case "directObject_desc":
                        audits = audits.OrderByDescending(m => m.DirectObject).ThenByDescending(m => m.ID);
                        break;
                    case "act":
                        audits = audits.OrderBy(m => m.Act).ThenByDescending(m => m.ID);
                        break;
                    case "act_desc":
                        audits = audits.OrderByDescending(m => m.Act).ThenByDescending(m => m.ID);
                        break;
                    case "logLevel":
                        audits = audits.OrderBy(m => m.LogLevel).ThenByDescending(m => m.ID);
                        break;
                    case "logLevel_desc":
                        audits = audits.OrderByDescending(m => m.LogLevel).ThenByDescending(m => m.ID);
                        break;
                    case "ipAddress":
                        audits = audits.OrderBy(m => m.IPAddress).ThenByDescending(m => m.ID);
                        break;
                    case "ipAddress_desc":
                        audits = audits.OrderByDescending(m => m.IPAddress).ThenByDescending(m => m.ID);
                        break;
                    default:
                        audits = audits.OrderByDescending(m => m.ID);
                        break;
                }
            }

            var excelList = audits.ToList();


            var fileName = string.Format("감사로그({0}).xlsx", DateTime.Now.ToString("yyyyMMddHHmmss"));
            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.FirstOrDefault(x => x.Name == "Audit");
                worksheet = package.Workbook.Worksheets.Add("Audit");

                var totalCount = excelList.Count();

                worksheet.Column(1).Width = 10;
                worksheet.Column(2).Width = 30;
                worksheet.Column(3).Width = 40;
                worksheet.Column(4).Width = 80;
                worksheet.Column(5).Width = 50;
                worksheet.Column(6).Width = 25;
                worksheet.Column(7).Width = 30;
                worksheet.Column(8).Width = 15;

                worksheet.Cells[1, 1].Value = "No.";
                worksheet.Cells[1, 2].Value = "직원";
                worksheet.Cells[1, 3].Value = "일시";
                worksheet.Cells[1, 4].Value = "장소/메뉴";
                worksheet.Cells[1, 5].Value = "대상";
                worksheet.Cells[1, 6].Value = "행위";
                worksheet.Cells[1, 7].Value = "IP주소";
                worksheet.Cells[1, 8].Value = "레벨";
                

                worksheet.Row(1).Height = 30;
                worksheet.Row(1).Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                worksheet.Row(1).Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;
                worksheet.Row(1).Style.Font.Name = "맑은 고딕";
                //worksheet.Column(5).Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                //worksheet.Column(5).Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;

                ExcelRange cells = worksheet.Cells[1, 1, 1, 8];
                cells.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                cells.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                cells.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                cells.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;

                Color colFromHex = ColorTranslator.FromHtml("#e2efda");
                cells.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                cells.Style.Fill.BackgroundColor.SetColor(colFromHex);
                cells.Style.Font.Bold = true;
                //worksheet.View.FreezePanes(2, 6);

                for (int i = 2; i <= (totalCount + 1); i++)
                {
                    int j = i - 2;

                    worksheet.Row(i).Height = 20;
                    var item = excelList[j];


                    worksheet.Cells[i, 1].Value = (i - 1).ToString();
                    worksheet.Cells[i, 2].Value = item.Name;
                    worksheet.Cells[i, 3].Value = item.WhenDate.ToString();
                    worksheet.Cells[i, 4].Value = item.WhereString;

                    worksheet.Cells[i, 5].Value = (ServiceDirectObject)item.DirectObject;
                    worksheet.Cells[i, 6].Value = (ServiceAct)item.Act; 

                    worksheet.Cells[i, 7].Value = item.IPAddress; 
                    worksheet.Cells[i, 8].Value = item.LogLevel;

                    cells = worksheet.Cells[i, 1, i, 8];
                    cells.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    cells.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    cells.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    cells.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;

                    cells.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    colFromHex = ColorTranslator.FromHtml("#ffffff");
                    cells.Style.Fill.BackgroundColor.SetColor(colFromHex);
                    cells.Style.Font.Name = "맑은 고딕";
                }

                var FileBytesArray = package.GetAsByteArray();
                Response.SetCookie(new HttpCookie("fileDownload", "true") { Path = "/" });
                FileResult fileResult = new FileContentResult(FileBytesArray, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
                {
                    FileDownloadName = fileName
                };
                return fileResult;
            }
        }
        #endregion


        #region PDF 다운로드
        public FileResult ConvertorPDF(int? act, int? directObject, int? accountID, int? menuID, string startDateStr, string endDateStr, string searchStr, string sorting)
        {

            var toDay = DateTime.Now;
            var endDay = Convert.ToDateTime(toDay.AddDays(1).ToShortDateString());
            var startDay = Convert.ToDateTime(toDay.AddMonths(-1).ToShortDateString());

            if (!string.IsNullOrEmpty(startDateStr))
            {
                startDay = Convert.ToDateTime(startDateStr);
            }
            
            if (!string.IsNullOrEmpty(endDateStr))
            {
                endDay = Convert.ToDateTime(endDateStr).AddDays(1);
            }
            

            var audits = _auditDB.GetAuditsAll();
            if (accountID != null && accountID != 0)
            {
                audits = audits.Where(m => m.AccountID == (int)accountID);
            }
            ViewBag.AccountID = accountID;

            if (menuID != null && menuID != 0)
            {
                //로그인 = 1,로그아웃,사용자정보,부서정보,직급정보,그룹권한,그룹,직원정보,비밀번호초기화
                switch (menuID)
                {
                    case 2:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.직원정보 || m.DirectObject == (int)ServiceDirectObject.비밀번호초기화);
                        break;
                    case 4:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.부서정보 || m.DirectObject == (int)ServiceDirectObject.직급정보);
                        break;
                    case 5:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.그룹권한 || m.DirectObject == (int)ServiceDirectObject.그룹);
                        break;
                    case 12:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.개인주소그룹 || m.DirectObject == (int)ServiceDirectObject.개인주소록 || m.DirectObject == (int)ServiceDirectObject.공유주소그룹 || m.DirectObject == (int)ServiceDirectObject.공유주소록);
                        break;
                    case 18:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.게시판관리);
                        break;
                    case 9:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.게시판);
                        break;
                    case 17:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.설문조사관리);
                        break;
                    case 15:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.설문조사);
                        break;
                    case 19:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.자원예약관리);
                        break;
                    case 11:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.자원예약);
                        break;
                    case 20:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.스케쥴관리);
                        break;

                    case 10:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.스케쥴);
                        break;
                    case 14:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.쪽지);
                        break;
                    case 13:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.자료실);
                        break;
                    case 21:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.웹메일관리);
                        break;
                    case 8:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.웹메일);
                        break;
                    case 26:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.프로젝트 || m.DirectObject == (int)ServiceDirectObject.프로젝트이벤트);
                        break;
                    case 22:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.전자결재관리 || m.DirectObject == (int)ServiceDirectObject.결재선관리 || m.DirectObject == (int)ServiceDirectObject.법인정보 || m.DirectObject == (int)ServiceDirectObject.문서서식);
                        break;
                    case 7:
                        audits = audits.Where(m => m.DirectObject == (int)ServiceDirectObject.전자결재 || m.DirectObject == (int)ServiceDirectObject.알림설정 || m.DirectObject == (int)ServiceDirectObject.대리결재 || m.DirectObject == (int)ServiceDirectObject.결재문서회수 || m.DirectObject == (int)ServiceDirectObject.결재처리 || m.DirectObject == (int)ServiceDirectObject.전자결재알림);
                        break;

                    default:
                        audits = audits.Where(m => m.DirectObject == 0);
                        break;
                }
            }
            if (directObject != null && directObject != 0)
            {
                audits = audits.Where(m => m.DirectObject == (int)directObject);
            }
            
            if (act != null && act != 0)
            {
                switch (act)
                {
                    case 8:
                        audits = audits.Where(m => m.Act == 1 && m.WhereString.Contains("D365") && !m.WhereString.Contains("success") && !m.WhereString.Contains("정상"));
                        break;
                    default:
                        audits = audits.Where(m => m.Act == (int)act);
                        break;
                }
            }

            audits = audits.Where(m => m.WhenDate > startDay && m.WhenDate < endDay);

            if (!string.IsNullOrEmpty(searchStr))
            {
                audits = audits.Where(m => m.WhereString.Contains(searchStr) || m.Name.Contains(searchStr) || m.IPAddress.Contains(searchStr));
            }

            if (!string.IsNullOrEmpty(sorting))
            {
                switch (sorting)
                {
                    case "accountName":
                        audits = audits.OrderBy(m => m.Name).ThenByDescending(m => m.ID);
                        break;
                    case "accountName_desc":
                        audits = audits.OrderByDescending(m => m.Name).ThenByDescending(m => m.ID);
                        break;
                    case "whenDate":
                        audits = audits.OrderBy(m => m.WhenDate);
                        break;
                    case "whenDate_desc":
                        audits = audits.OrderByDescending(m => m.WhenDate);
                        break;
                    case "whereString":
                        audits = audits.OrderBy(m => m.WhereString).ThenByDescending(m => m.ID);
                        break;
                    case "whereString_desc":
                        audits = audits.OrderByDescending(m => m.WhereString).ThenByDescending(m => m.ID);
                        break;
                    case "directObject":
                        audits = audits.OrderBy(m => m.DirectObject).ThenByDescending(m => m.ID);
                        break;
                    case "directObject_desc":
                        audits = audits.OrderByDescending(m => m.DirectObject).ThenByDescending(m => m.ID);
                        break;
                    case "act":
                        audits = audits.OrderBy(m => m.Act).ThenByDescending(m => m.ID);
                        break;
                    case "act_desc":
                        audits = audits.OrderByDescending(m => m.Act).ThenByDescending(m => m.ID);
                        break;
                    case "logLevel":
                        audits = audits.OrderBy(m => m.LogLevel).ThenByDescending(m => m.ID);
                        break;
                    case "logLevel_desc":
                        audits = audits.OrderByDescending(m => m.LogLevel).ThenByDescending(m => m.ID);
                        break;
                    case "ipAddress":
                        audits = audits.OrderBy(m => m.IPAddress).ThenByDescending(m => m.ID);
                        break;
                    case "ipAddress_desc":
                        audits = audits.OrderByDescending(m => m.IPAddress).ThenByDescending(m => m.ID);
                        break;
                    default:
                        audits = audits.OrderByDescending(m => m.ID);
                        break;
                }
            }

            var excelList = audits.ToList();

            var fileName = string.Format("감사로그({0}).PDF", DateTime.Now.ToString("yyyyMMddHHmmss"));

            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE html>");
            sb.Append("<html>");
            sb.Append("<head><meta http-equiv='Content-Type' content='text/html;charset=utf-8'/></head><body>");
            string url = Request.Url.GetLeftPart(UriPartial.Authority);
            sb.Append("<link href='" + url  +"/Content/Audit/Index.css' rel='stylesheet' />");
            sb.Append("<link href = \"" + url + "/Content/Shared/_LayoutSDI.css?a=20211102\" rel = \"stylesheet\" >");
            sb.Append("<link href = \"" + url + "/Content/bootstrap.min.css\" rel = \"stylesheet\">");

            sb.Append("<table class=\"table table-bordered\">");
            sb.Append("<colgroup>");
            sb.Append("<col width = \"5%\" >");
            sb.Append("<col width = \"10%\" >");
            sb.Append("<col width=\"20%\">");
            sb.Append("<col width = \"*\" >");
            sb.Append("<col width=\"14%\">");
            sb.Append("<col width = \"12%\" >");
            sb.Append("<col width=\"10%\">");
            sb.Append("<col width = \"7%\" >");            
            sb.Append("</colgroup>");
            sb.Append("<thead>");
            sb.Append("<tr class=\"auditTR\" style=\"height:30px\">");
            sb.Append("<th style = \"text-align:center;vertical-align:middle;height:30px;\" >");
            sb.Append("<span>No.</span>");
            sb.Append("</th>");
            sb.Append("<th style = \"text-align:center;vertical-align:middle;\" >");
            sb.Append("<span>직원</span>");
            sb.Append("</th>");
            sb.Append("<th style = \"text-align:center;\" >");
            sb.Append("<span>일시</span>");
            sb.Append("</th>");
            sb.Append("<th style = \"text-align:center;\" >");
            sb.Append("<span>장소/메뉴</span>");
            sb.Append("</th>");
            sb.Append("<th style = \"text-align:center;\" >");
            sb.Append("<span>대상</span>");
            sb.Append("</th>");
            sb.Append("<th style = \"text-align:center;\" >");
            sb.Append("<span>행위</span>");
            sb.Append("</th>");
            sb.Append("<th style = \"text-align:center;\" >");
            sb.Append("<span>IP주소</span>");
            sb.Append("</th>");
            sb.Append("<th style = \"text-align:center;\" >");
            sb.Append("<span>레벨</span>");
            sb.Append("</th>");          
            sb.Append("</ tr >");
            sb.Append("</ thead >");
            sb.Append("<tbody >");

            int i = 1;
            foreach(var item in excelList)
            {
                sb.Append("<tr style=\"height: 30px;\">");
                sb.Append("<td style=\"text-align:center;\">");
                sb.Append("<span>");
                sb.Append((i).ToString());
                sb.Append("</span></td>");
                sb.Append("<td style=\"text-align:center;\">");
                sb.Append("<span>");
                sb.Append(item.Name);
                sb.Append("</span></td>");
                sb.Append("<td style=\"text-align:center;\">");
                sb.Append("<span>");
                sb.Append(item.WhenDate);
                sb.Append("</span></td>");
                sb.Append("<td style=\"text-align:left;\">");
                sb.Append("<span>");
                sb.Append(item.WhereString);
                sb.Append("</span></td>");

                sb.Append("<td style=\"text-align:left;\">");
                sb.Append("<span>");
                sb.Append((ServiceDirectObject)item.DirectObject);
                sb.Append("</span></td>");

                sb.Append("<td style=\"text-align:center;\">");
                sb.Append("<span>");
                sb.Append((ServiceAct)item.Act);
                sb.Append("</span></td>");

                sb.Append("<td style=\"text-align:center;\">");
                sb.Append("<span>");
                sb.Append(item.IPAddress);
                sb.Append("</span></td>");

                sb.Append("<td style=\"text-align:center;\">");
                sb.Append("<span>");
                sb.Append(item.LogLevel);
                sb.Append("</span></td>");
                sb.Append("</tr>");

                i++;    
            }
            sb.Append("</tbody>");
            sb.Append("</body></html>");


            var htmlToPdf = new HtmlToPdfConverter();

            htmlToPdf.Margins.Left = 10;
            htmlToPdf.Margins.Right = 10;
            htmlToPdf.Margins.Top = 20;
            htmlToPdf.Margins.Bottom = 10;

            var pageOrientation = PageOrientation.Portrait;

            //if (checkPage == "Landscape")
            //{
            //    pageOrientation = PageOrientation.Landscape;
            //    htmlToPdf.Margins.Left = 20;
            //    htmlToPdf.Margins.Right = 10;
            //    htmlToPdf.Margins.Top = 10;
            //    htmlToPdf.Margins.Bottom = 10;
            //}

            htmlToPdf.Size = PageSize.A4;
            htmlToPdf.Orientation = pageOrientation;

            Response.SetCookie(new HttpCookie("fileDownload", "true") { Path = "/" });

            FileResult fileResult = new FileContentResult(htmlToPdf.GeneratePdf(sb.ToString(), null), "application/pdf");


            fileResult.FileDownloadName = fileName;
            return fileResult;


         
        }
        #endregion
    }
}