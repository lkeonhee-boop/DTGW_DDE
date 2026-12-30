using Microsoft.IdentityModel.Clients.ActiveDirectory;
using NGI.Common.Enums;
using NGI.Common.Resources;
using NGI.Core.Models;
using NGI.Core.WebInterfaces;
using NGI.Mobile.Filters;
using NGI.Mobile.OutConfig;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace NGI.Mobile.Controllers
{
    [LoginCheck]
    public class ApprovalController : BaseController
    {
        private readonly IServiceAuth _authDB;
        private readonly IApprovalManager _approvalManagerDB;
        private readonly IApproval _approvalDB;
        private readonly IAccount _accountDB;
        private readonly IServiceAudit _auditDB;
        private readonly IMessage _messageDB;
        private readonly IWebMail _mailDB;
        private readonly IWebMailManager _webMailManagerDB;
        private readonly IExpPurchase _purchaseDB;
        private readonly ICustomApproval _customApprovalDB;
        private readonly IExpGeneral _generalDB;
        private readonly IExpVendor _vendorDB;
        private readonly ITaxBill _taxBillDB;
        private readonly IExpTaxBill _expTaxBillDB;
        private readonly IExpPrepayment _prepaymentDB;
        private readonly IExpSeparation _separateDB;
        private readonly IMonthDeadLine _deadLineDB;

        public ApprovalController(IServiceAuth authDB, IApprovalManager approvalManagerDB, IApproval approvalDB, IAccount accountDB, IServiceAudit auditDB, IMessage messageDB, IWebMail mailDB, IWebMailManager webMailManagerDB, IExpPurchase purchaseDB, ICustomApproval customApprovalDB, IExpGeneral generalDB, IExpVendor vendorDB, ITaxBill taxBillDB, IExpTaxBill expTaxBillDB, IExpPrepayment prepaymentDB, IExpSeparation separateDB, IMonthDeadLine deadLineDB)
        {
            _authDB = authDB;
            _approvalManagerDB = approvalManagerDB;
            _approvalDB = approvalDB;
            _accountDB = accountDB;
            _messageDB = messageDB;
            _mailDB = mailDB;
            _webMailManagerDB = webMailManagerDB;

            _auditDB = auditDB;
            _purchaseDB = purchaseDB;

            _customApprovalDB = customApprovalDB;
            _generalDB = generalDB;
            _vendorDB = vendorDB;
            _taxBillDB = taxBillDB;
            _expTaxBillDB = expTaxBillDB;
            _prepaymentDB = prepaymentDB;
            _separateDB = separateDB;
            _deadLineDB = deadLineDB;
        }

        private List<bool> CheckAuth(string viewName)
        {
            string controllerName = ControllerContext.RouteData.Values["controller"].ToString();
            string actionName = viewName;
            var menuAuth = _authDB.GetAuthsOfMenu(controllerName, actionName, _accountID);
            return menuAuth;
        }


        public ActionResult Index()
        {
            return View();
        }

        [AjaxOnly]
        public ActionResult SubMenu() {
            //내가 결재할 수 있는 모든문서(반려문서 제외)
            var myBoxCount = _approvalDB.GetApprovalMyBoxCount(_accountID);
            //내가 결재할 수 있는 반려문서
            var returnBoxCount = _approvalDB.GetApprovalReturnBoxCount(_accountID);
            //내결재진행중인 문서(내가 작성하고 다른사람이 갖고 있는 문서)
            var approvalIngCount = _approvalDB.GetApprovalIngCount(_accountID);
            //결재진행중인 문서(내가 작성하지않았고 합의/결재/결재완료에 내가 존재하는 문서이고 결재완료되지 않은 문서)
            var approvalIngCount2 = _approvalDB.GetApprovalOtherIngCount(_accountID);
            //참조문서 : 참조로 내가 등록된 문서
            //var approvalRefCount = _approvalDB.GetApprovalRefCount(_accountID);
            //결재완료문서 : 내가 작성하고, 결재가 완료된 문서
            //var approvalEndCount = _approvalDB.GetApprovalEndCount(_accountID);

            ViewBag.MyBoxCount = myBoxCount;
            ViewBag.ApprovalReturnBoxCount = returnBoxCount;
            ViewBag.ApprovalIngCount = approvalIngCount;
            ViewBag.approvalIngCount2 = approvalIngCount2;
            //ViewBag.ApprovalRefCount = approvalRefCount;
            //ViewBag.ApprovalEndCount = approvalEndCount;
            return View();
        }

        [AjaxOnly]
        public ActionResult ApprovalDocumentList(string boxType, int? page, string searchStr, string startDateStr, string endDateStr, string sorting, int? dateCheck) {

            //전체결재함 보기인경우 경로변경처리
            if (boxType == "total") {
                return RedirectToAction("ApprovalAllDocumentList", "Approval", new { boxType , page, searchStr , startDateStr , endDateStr , sorting, dateCheck});
            }

            ViewBag.BoxType = boxType;
            if (page == null || page == 0) { page = 1; }
            ViewBag.page = page;

            var ads = _approvalDB.GetApprovalDocumentsByBoxType(boxType, 0, _accountID);
            if (dateCheck == 1)
            {
                var toDay = DateTime.Now;
                var endDay = Convert.ToDateTime(toDay.AddDays(1).ToShortDateString());
                var startDay = Convert.ToDateTime(toDay.AddMonths(-1).ToShortDateString());
                if (!string.IsNullOrEmpty(startDateStr))
                {
                    startDay = Convert.ToDateTime(startDateStr + " 00:00:01");
                }
                if (!string.IsNullOrEmpty(endDateStr))
                {
                    endDay = Convert.ToDateTime(endDateStr + " 23:59:59");
                }

                ads = ads.Where(m => startDay < m.RegDate && m.RegDate < endDay);
            }
            ViewBag.StartDateStr = startDateStr;
            ViewBag.EndDateStr = endDateStr;

            if (!string.IsNullOrEmpty(searchStr))
            {
                ads = ads.Where(m => m.Title.Contains(searchStr) || m.TextContent.Contains(searchStr) || m.DocumentNo.Contains(searchStr));
            }
            ViewBag.SearchStr = searchStr;

            if (!string.IsNullOrEmpty(sorting))
            {
                switch (sorting)
                {
                    case "docNo":
                        ads = ads.OrderBy(m => m.DocumentNo);
                        break;
                    case "docNo_desc":
                        ads = ads.OrderByDescending(m => m.DocumentNo);
                        break;
                    case "docType":
                        ads = ads.OrderBy(m => m.ApprovalDocumentType.Name);
                        break;
                    case "docType_desc":
                        ads = ads.OrderByDescending(m => m.ApprovalDocumentType.Name);
                        break;
                    case "title":
                        ads = ads.OrderBy(m => m.Title);
                        break;
                    case "title_desc":
                        ads = ads.OrderByDescending(m => m.Title);
                        break;
                    default:
                        ads = ads.OrderByDescending(m => m.ApprovalLine.OrderBy(p => p.OrderNo).FirstOrDefault().ApprovalLineHistory.OrderBy(w => w.RegDate).Select(w => w.RegDate));
                        break;
                }
            }
            ViewBag.Sorting = sorting;

            int totalCount = ads.Count();
            ViewBag.totalCount = totalCount;
            int pageSize = 7; // (pageCount ?? 10);
            int pageNumber = (page ?? 1);
            int maxPage = (totalCount / pageSize) + (totalCount % pageSize > 0 ? 1 : 0);
            ViewBag.MaxPage = maxPage;

            int start = ((int)page - 1) * pageSize;
            var docList = ads.Skip(start).Take(pageSize).ToList();

            return View(docList);
        }

        [AjaxOnly]
        public ActionResult ApprovalAllDocumentList(string boxType, int? page, string searchStr, string startDateStr, string endDateStr, string sorting, int? dateCheck) {

            ViewBag.BoxType = boxType;
            if (page == null || page == 0) { page = 1; }
            ViewBag.page = page;

            //문서보기 권한: SS , SC, AS , AC, D => S면 모든 부서 표시, A면 자신의 부서만 표시, D도 자신의 부서만 표시
            var asc = _approvalDB.GetApprovalSecurityTypeAccountByAccountCode(_accountID);
            var account2 = _accountDB.GetAccountByCode(_accountID);
            if (account2.AccessLevel == 9)
            {

                string returnJSFuncion = "";
                returnJSFuncion = "alert('조회 권한이 없습니다.');";
                return JavaScript(returnJSFuncion);
            }
            var ads = _approvalDB.GetApprovalDocumentsAll();
            if (dateCheck == 1)
            {
                var toDay = DateTime.Now;
                var endDay = Convert.ToDateTime(toDay.AddDays(1).ToShortDateString());
                var startDay = Convert.ToDateTime(toDay.AddMonths(-1).ToShortDateString());

                if (!string.IsNullOrEmpty(startDateStr))
                {
                    startDay = Convert.ToDateTime(startDateStr + " 00:00:01");
                }
                if (!string.IsNullOrEmpty(endDateStr))
                {
                    endDay = Convert.ToDateTime(endDateStr + " 23:59:59");
                }
                ads = ads.Where(m => startDay < m.RegDate && m.RegDate < endDay);
            }
            ViewBag.StartDateStr = startDateStr;
            ViewBag.EndDateStr = endDateStr;

            if (asc.ApprovalSecurityType.Name != "S")
            {
                var account = _accountDB.GetAccountByCode(_accountID);
                if (account.AccessLevel != -1)
                {

                    var meDept = account.Department;
                    var depts = _accountDB.GetDepartmentUseAll();

                    var dept1s = depts.Where(m => m.ID == -1).ToList();

                    if (account.AccessLevel == 9)
                    {

                        string returnJSFuncion = "";
                        returnJSFuncion = "alert('조회 권한이 없습니다.');";
                        return JavaScript(returnJSFuncion);
                    }

                    //부서레벨에 따른 부서 리스트 얻기
                    var chkLevel = false;
                    if (meDept.TreeLevel != account.AccessLevel)
                    {
                        chkLevel = true;
                    }

                    if (chkLevel)
                    {
                        var meDirectLine = meDept.DirectLine;
                        var parentDept = depts.Where(m => meDirectLine.Contains(m.DirectLine) && m.TreeLevel == account.AccessLevel).FirstOrDefault();

                        dept1s = depts.Where(m => m.DirectLine.Contains(parentDept.DirectLine) && m.TreeLevel >= parentDept.TreeLevel).ToList();
                    }

                    //부서접근권한
                    var deptIDs = account.DepartmentAuthority.Select(m => m.DepartmentID).ToList();
                    List<Department> dept2s = new List<Department>();
                    foreach (var item in deptIDs)
                    {
                        var parentDept = depts.Where(m => m.ID == item).FirstOrDefault();
                        if (parentDept != null)
                        {
                            var childs = depts.Where(m => m.DirectLine.Contains(parentDept.DirectLine) && m.TreeLevel >= parentDept.TreeLevel).ToList();
                            dept2s.AddRange(childs);
                        }
                    }

                    foreach (var item in dept2s)
                    {
                        var chk = dept1s.Where(m => m.ID == item.ID).Any();
                        if (!chk)
                        {
                            dept1s.Add(item);
                        }
                    }

                    depts = dept1s.OrderBy(m => m.DepartmentName).ToList();

                    var deptID2s = depts.Select(m => m.ID).ToList();


                    switch (asc.ApprovalSecurityType.Name)
                    {
                        case "A":
                            if (asc.IsSecurity)
                            {
                                ads = ads.Where(m => (m.DepartmentID == account.DepartmentID) || deptID2s.Contains(m.DepartmentID));
                            }
                            else
                            {
                                ads = ads.Where(m => (m.DepartmentID == account.DepartmentID && m.IsSecurity == 0) || deptID2s.Contains(m.DepartmentID));
                            }
                            break;
                        case "D":
                            ads = ads.Where(m => (m.AccountID == _accountID || m.ApprovalLine.Where(p => p.AccountID == _accountID).Any()) || deptID2s.Contains(m.DepartmentID));
                            break;
                    }
                }
            }

            ads = ads.Where(m => m.IsSecurity == 0 || m.IsSecurity == 1 || (m.IsSecurity == 2 && m.ApprovalLine.Where(p => p.AccountID == _accountID).Any()));

            if (!string.IsNullOrEmpty(searchStr))
            {
                ads = ads.Where(m => m.Title.Contains(searchStr) || m.TextContent.Contains(searchStr) || m.Account.AccountName.Contains(searchStr) || m.DocumentNo.Contains(searchStr));
            }
            ViewBag.SearchStr = searchStr;


            if (!string.IsNullOrEmpty(sorting))
            {
                switch (sorting)
                {
                    case "docNo":
                        ads = ads.OrderBy(m => m.DocumentNo);
                        break;
                    case "docNo_desc":
                        ads = ads.OrderByDescending(m => m.DocumentNo);
                        break;
                    case "docType":
                        ads = ads.OrderBy(m => m.ApprovalDocumentType.Name);
                        break;
                    case "docType_desc":
                        ads = ads.OrderByDescending(m => m.ApprovalDocumentType.Name);
                        break;
                    case "title":
                        ads = ads.OrderBy(m => m.Title);
                        break;
                    case "title_desc":
                        ads = ads.OrderByDescending(m => m.Title);
                        break;
                    default:
                        ads = ads.OrderByDescending(m => m.ApprovalLine.OrderBy(p => p.OrderNo).FirstOrDefault().ApprovalLineHistory.OrderBy(w => w.RegDate).Select(w => w.RegDate));
                        break;
                }
            }
            ViewBag.Sorting = sorting;

            int totalCount = ads.Count();
            ViewBag.totalCount = totalCount;
            int pageSize = 7; // (pageCount ?? 10);
            int pageNumber = (page ?? 1);
            int maxPage = (totalCount / pageSize) + (totalCount % pageSize > 0 ? 1 : 0);
            ViewBag.MaxPage = maxPage;

            int start = ((int)page - 1) * pageSize;
            var docList = ads.Skip(start).Take(pageSize).ToList();

            return View(docList);
        }

        [AjaxOnly]
        public ActionResult ApprovalDocumentView(long docID, string boxType, string callType)
        {
            //참조자인 경우 참조처리
            _approvalDB.CheckRefferenceAccount(docID, _accountID);

            var doc = _approvalDB.GetApprovalDocumentByCode(docID);
            
            ViewBag.BoxType = boxType;
            ViewBag.CallType = callType;

            //2022-06-17 : 결재라인에 사용중지된 직원이 있는경우 알림처리
            var checkAccounts = _approvalDB.CheckAccountUseNot(docID);
            ViewBag.CheckAccounts = checkAccounts;

            return View(doc);
        }

        [AjaxOnly]
        public ActionResult ApprovalLineView(long docID)
        {
            var applines = _approvalDB.GetApprovalLinesByDocumentCode(docID);
            return View(applines);
        }

        #region 첫번째 결재시 문서별 / 금액제한 필수결재자 Validate
        [AjaxOnly]
        public string CheckLimitAmount(long docID, long alID, int?[] appLineAccounts, int?[] appTypes, int? docType, string etcData, int corporationID)
        {
            string result = "success";
            decimal totalAmt = 0;
            //1. 해당 문서의 총금액[부가세 포함금액]을 얻는다
            //2. 총금액보다 같거나 작은 가장큰 금액의 제한과 결재자 리스트를 얻는다
            //3. 2항의 결재자가 본 문서의 결재라인에 없다면 필수 처리한다.
            //docID = 0 : ActiveApproval Call, CreateDocument
            //alID = 0 : EditApprovalDocument,CreateDocument
            //docID != 0 : EditApprovalDocument

            var chkMdl = CheckMonthDeadLine(docID, alID, appLineAccounts, appTypes, docType, etcData);
            result = chkMdl;

            if (result == "success")
            {
                if (appLineAccounts != null && appTypes != null)
                {
                    //CreateDocument
                    int tempType = docType.Value - 1;
                    var accountID = appLineAccounts.FirstOrDefault();
                    var tempAccount = _vendorDB.GetExpTempAccountByAccountCode(accountID.Value, tempType);
                    var appDocType = _customApprovalDB.GetApprovalTypeByDocType(docType.Value);
                    if (tempAccount != null)
                    {
                     //문서의 액수
                        totalAmt = _customApprovalDB.GetApprovalTempAmountByCode(tempAccount.ID, docType.Value, etcData);
                    }
                    if (totalAmt > 0)
                    {
                        //appType = 1:참조/2:합의/4:결재/5:결재완료 를 의미                        
                        var anas = _customApprovalDB.GetNecessaryAccountByCode(totalAmt, appDocType.ID, corporationID);
                        if (anas != null && appDocType.ID != 2022)
                        {
                            string alertStr = "";
                            string limitAmtStr = anas.OrderByDescending(m => m.ApprovalLimitAmount.Amount).Select(m => m.ApprovalLimitAmount.Amount).FirstOrDefault().ToString("#,##0");
                            int i = 0;
                            foreach (var item in anas)
                            {
                                var chk = appLineAccounts.Contains(item.AccountID);
                                if (item.AppType == 5)
                                {
                                    //ii.	결재유형을 ‘최종결재’로 설정하면 해당 결재자가 최종결재자로 입력되었는지 체크
                                    var anaAccountID = item.AccountID;
                                    var arrayIndex = Array.IndexOf(appLineAccounts, anaAccountID);
                                    if (arrayIndex > 0)
                                    {
                                        var isFinal = (int)appTypes.GetValue(arrayIndex);
                                        if (isFinal != 5)
                                        {
                                            chk = false;
                                        }
                                    }
                                }
                                if (!chk)
                                {
                                    string appTypeStr = "";
                                    switch (item.AppType)
                                    {
                                        case 2:
                                            appTypeStr = _Language.Get("합의");
                                            break;
                                        case 4:
                                            appTypeStr = _Language.Get("결재");
                                            break;
                                        case 5:
                                            appTypeStr = _Language.Get("최종결재");
                                            break;
                                    }
                                    if (i == 0)
                                    {
                                        alertStr = item.Account.AccountName + " : " + appTypeStr;
                                    }
                                    else
                                    {
                                        alertStr = alertStr + ", " + item.Account.AccountName + " : " + appTypeStr;
                                    }
                                    i = i + 1;
                                }
                            }
                            if (!string.IsNullOrEmpty(alertStr))
                            {
                                result = _Language.Get("결재요청시") + " " + limitAmtStr + _Language.Get("원 이상일 경우") + " [ " + alertStr + " ] " + _Language.Get("가 포함되어야 합니다") + "\n" + _Language.Get("임시 저장 후 결재선 재구성 하여 상신 바랍니다");
                            }
                        }
                    }
                }
                else if (docID > 0)
                {
                    //EditApprovalDocument

                    var appDoc = _approvalDB.GetApprovalDocumentByCode(docID);
                    var appLine = _approvalDB.GetApprovalLinesByDocumentCode(docID);
                    if (appDoc != null)
                    {
                        //외화금액인 경우??
                        totalAmt = _customApprovalDB.GetApprovalAmountByCode(docID, appDoc.ApprovalDocumentType.CustomType, etcData);
                    }

                    if (totalAmt > 0)
                    {
                        //appType = 1:참조/2:합의/4:결재/5:결재완료 를 의미
                        var anas = _customApprovalDB.GetNecessaryAccountByCode(totalAmt, appDoc.ApprovalDocumentTypeID, corporationID);
                        if (anas != null && appDoc.ApprovalDocumentTypeID != 2022)
                        {
                            string alertStr = "";
                            string limitAmtStr = anas.OrderByDescending(m => m.ApprovalLimitAmount.Amount).Select(m => m.ApprovalLimitAmount.Amount).FirstOrDefault().ToString("#,##0");
                            int i = 0;
                            foreach (var item in anas)
                            {
                                var chk = appLine.Select(m => m.AccountID).Contains(item.AccountID);
                                if (item.AppType == 5)
                                {
                                    //ii.	결재유형을 ‘최종결재’로 설정하면 해당 결재자가 최종결재자로 입력되었는지 체크
                                    chk = appLine.Where(m => m.ApprovalType == 5).Select(m => m.AccountID).Contains(item.AccountID);
                                }
                                if (!chk)
                                {
                                    string appTypeStr = "";
                                    switch (item.AppType)
                                    {
                                        case 2:
                                            appTypeStr = _Language.Get("합의");
                                            break;
                                        case 4:
                                            appTypeStr = _Language.Get("결재");
                                            break;
                                        case 5:
                                            appTypeStr = _Language.Get("최종결재");
                                            break;
                                    }
                                    if (i == 0)
                                    {
                                        alertStr = item.Account.AccountName + " : " + appTypeStr;
                                    }
                                    else
                                    {
                                        alertStr = alertStr + ", " + item.Account.AccountName + " : " + appTypeStr;
                                    }
                                    i = i + 1;
                                }
                            }
                            if (!string.IsNullOrEmpty(alertStr))
                            {
                                result = _Language.Get("결재요청시") + " " + limitAmtStr + _Language.Get("원 이상일 경우") + " [ " + alertStr + " ] " + _Language.Get("가 포함되어야 합니다") + "\n" + _Language.Get("임시 저장 후 결재선 재구성 하여 상신 바랍니다");
                            }
                        }
                    }
                }
                else if (alID > 0)
                {
                    //ActiveApproval Call
                    docID = _approvalDB.GetApprovalDocumentIDByApprovalLineID(alID);
                    var appDoc = _approvalDB.GetApprovalDocumentByCode(docID);
                    var appLine = _approvalDB.GetApprovalLinesByDocumentCode(docID);
                    if (appDoc != null)
                    {
                        var prepayments = _prepaymentDB.GetExpPrepaymentIDsByDocCode(docID);
                        etcData = string.Join(",", prepayments);
                        totalAmt = _customApprovalDB.GetApprovalAmountByCode(docID, appDoc.ApprovalDocumentType.CustomType, etcData);
                    }
                    if (totalAmt > 0)
                    {
                        //appType = 1:참조/2:합의/4:결재/5:결재완료 를 의미
                        var anas = _customApprovalDB.GetNecessaryAccountByCode(totalAmt, appDoc.ApprovalDocumentTypeID, corporationID);
                        if (anas != null && appDoc.ApprovalDocumentTypeID != 2022)
                        {
                            string alertStr = "";
                            string limitAmtStr = anas.OrderByDescending(m => m.ApprovalLimitAmount.Amount).Select(m => m.ApprovalLimitAmount.Amount).FirstOrDefault().ToString("#,##0");
                            int i = 0;
                            foreach (var item in anas)
                            {
                                var chk = appLine.Select(m => m.AccountID).Contains(item.AccountID);
                                if (item.AppType == 5)
                                {
                                    //ii.	결재유형을 ‘최종결재’로 설정하면 해당 결재자가 최종결재자로 입력되었는지 체크
                                    chk = appLine.Where(m => m.ApprovalType == 5).Select(m => m.AccountID).Contains(item.AccountID);
                                }
                                if (!chk)
                                {
                                    string appTypeStr = "";
                                    switch (item.AppType)
                                    {
                                        case 2:
                                            appTypeStr = _Language.Get("합의");
                                            break;
                                        case 4:
                                            appTypeStr = _Language.Get("결재");
                                            break;
                                        case 5:
                                            appTypeStr = _Language.Get("최종결재");
                                            break;
                                    }

                                    if (i == 0)
                                    {
                                        alertStr = item.Account.AccountName + " : " + appTypeStr;
                                    }
                                    else
                                    {
                                        alertStr = alertStr + ", " + item.Account.AccountName + " : " + appTypeStr;
                                    }
                                    i = i + 1;
                                }
                            }
                            if (!string.IsNullOrEmpty(alertStr))
                            {
                                result = _Language.Get("결재요청시") + " " + limitAmtStr + _Language.Get("원 이상일 경우") + " [ " + alertStr + " ] " + _Language.Get("가 포함되어야 합니다") /*+ "\n" + _Language.Get("임시 저장 후 결재선 재구성 하여 상신 바랍니다")*/;
                            }
                        }
                    }
                }
            }
            return result;
        }

        private string CheckMonthDeadLine(long docID, long alID, int?[] appLineAccounts, int?[] appTypes, int? docType, string etcData)
        {
            string result = "success";
            if (appLineAccounts != null && appTypes != null)
            {
                //CreateDocument
                int tempType = docType.Value - 1;
                var accountID = appLineAccounts.FirstOrDefault();
                var tempAccount = _vendorDB.GetExpTempAccountByAccountCode(accountID.Value, tempType);
                var dates = _customApprovalDB.GetApprovalTempAccountingDatesByCode(tempAccount.ID, docType.Value, etcData);
                var deadLine = _deadLineDB.ChkValidateMonthDeadLinesbyList(dates);
                result = deadLine;

            }
            else if (docID > 0)
            {
                //EditApprovalDocument
                int tempType = docType.Value - 1;
                var appDoc = _approvalDB.GetApprovalDocumentByCode(docID);
                var tempAccount = _vendorDB.GetExpTempAccountByAccountCode(appDoc.AccountID, tempType);
                var dates = _customApprovalDB.GetApprovalTempAccountingDatesByCode(tempAccount.ID, docType.Value, etcData);
                var deadLine = _deadLineDB.ChkValidateMonthDeadLinesbyList(dates);
                result = deadLine;
            }
            else if (alID > 0)
            {
                //ActiveApproval Call
                docID = _approvalDB.GetApprovalDocumentIDByApprovalLineID(alID);
                var appDoc = _approvalDB.GetApprovalDocumentByCode(docID);
                var dates = _customApprovalDB.GetApprovalAccountingDatesByCode(docID, appDoc.ApprovalDocumentType.CustomType, etcData);
                var deadLine = _deadLineDB.ChkValidateMonthDeadLinesbyList(dates);
                result = deadLine;
            }

            return result;
        }
        #endregion

        [AjaxOnly]
        public ActionResult ApprovalLineFormat(long docID)
        {
            var doc = _approvalDB.GetApprovalDocumentByCode(docID);
            ViewBag.ApprovalLineType = doc.ApprovalLineType;
            ViewBag.IsSign = doc.IsSign;
            var als = _approvalDB.GetApprovalLinesByDocumentCode(docID);
            var aps = _approvalDB.GetApprovalParalleLineByDocumentCode(docID);
            ViewBag.ApprovalParalleLine = aps;//.ToArray();
            ViewBag.USERID = _accountID;
            return View(als);
        }

        [AjaxOnly]
        public ActionResult ApprovalComment(long docID)
        {
            var alhs = _approvalDB.GetApprovalLineHistoriesByDocumentCode(docID);
            var alhs2 = _approvalDB.GetApprovalLineHistoriesByDocumentCode2(docID);
            var apls = _approvalDB.GetApprovalLinesByDocumentCode(docID);
            var appls = _approvalDB.GetApprovalParalleLineByDocumentCode(docID);
            ViewBag.Apls = apls;
            ViewBag.Appls = appls;
            ViewBag.AppLineHis = alhs2;
            return View(alhs);
        }

        [AjaxOnly]
        public ActionResult ApprovalAttachmentDoc(long docID)
        {
            var doc = _approvalDB.GetApprovalDocumentByCode(docID);
            var currentAl = doc.ApprovalLine.Where(m => m.IsCurrent).FirstOrDefault();
            bool chkDelegator = false;
            if (currentAl != null)
            {
                if (currentAl.DelegatorID == _accountID)
                {
                    chkDelegator = true;
                }
            }

            string isDelegator = "approval";
            if (chkDelegator || doc.IsApprovalEnd)
            {
                isDelegator = "approved";
            }

            var meChk = false;
            if (doc.AccountID == _accountID)
            {
                meChk = true;
            }
            ViewBag.MeChk = meChk;

            var refDocs = _approvalDB.GetRefferenceDocumentsByParentDocumentCode(docID);
            var docs = _approvalDB.GetApprovalDocumentsByCodes(refDocs.Select(m => m.RefferenceID).ToList());
            ViewBag.Docs = docs;
            ViewBag.CallType = isDelegator;
            List<int> ids2 = new List<int>();
            if (refDocs.Count() > 0)
            {
                ids2 = refDocs.Select(m => m.AccountID).ToList();
            }
            var accounts = _accountDB.GetAccountsByCodes(ids2);
            ViewBag.Accounts = accounts;
            return View(refDocs);
        }

        [AjaxOnly]
        public ActionResult ApprovalAttachmentFile(long docID)
        {
            var doc = _approvalDB.GetApprovalDocumentByCode(docID);
            var currentAl = doc.ApprovalLine.Where(m => m.IsCurrent).FirstOrDefault();
            bool chkDelegator = false;
            if (currentAl != null)
            {
                if (currentAl.DelegatorID == _accountID)
                {
                    chkDelegator = true;
                }
            }

            string isDelegator = "approval";
            if (chkDelegator || doc.IsApprovalEnd)
            {
                isDelegator = "approved";
            }

            var meChk = false;
            if (doc.AccountID == _accountID)
            {
                meChk = true;
            }
            ViewBag.MeChk = meChk;

            var files = _approvalDB.GetApprovalAttachmentsByDocumentCode(docID);
            ViewBag.CallType = isDelegator;
            return View(files);
        }

        [AjaxOnly]
        public ActionResult ApprovedDocumentView(long docID, string callType)
        {
            //참조자인 경우 참조처리
            _approvalDB.CheckRefferenceAccount(docID, _accountID);

            var doc = _approvalDB.GetApprovalDocumentByCode(docID);
            var alhs = _approvalDB.GetApprovalLineHistoriesByDocumentCode(docID);
            if (doc.ApprovalDocumentTypeID == 7)
            {

                var accountName = _accountDB.GetAccountByCode(_accountID).AccountName;

                var vender = doc.ExpVendor.FirstOrDefault();
                ServiceAudit audit = new ServiceAudit
                {
                    AccountID = _accountID,
                    Name = accountName,
                    WhenDate = DateTime.Now,
                    WhereString = "구매처등록문서 조회 (" + docID + ") [" + doc.DocumentNo + "] " + "회사명 : " + vender.VendorName + " / 대표자 : " + vender.RepresentName,
                    DirectObject = (int)ServiceDirectObject.개인정보,
                    Act = (int)ServiceAct.검색,
                    LogLevel = 1,
                    IPAddress = GetUserIP()
                };

                _auditDB.AddServiceAudit(audit);
            }
            ViewBag.Alhs = alhs;
            return View(doc);
        }

        [AjaxOnly]
        [HttpPost]
        public string DeleteApprovalRefferenceDocument(long refID)
        {
            string result = "fail";
            _approvalDB.DeleteApprovalRefferenceDocument(refID);
            result = "success";
            return result;
        }

        #region 결재문서회수 : 내가 작성하고, 나 다음사람이 결재 안한경우, 타인이 작성하고 내가결재 한다음에 그 다음사람이 결재를 안한경우
        [AjaxOnly]
        [HttpPost]
        public string ReturnApprovalDocument(long alID)
        {
            string result = "fail";
            var chk = "success";

            var docID = _approvalDB.GetApprovalDocumentIDByApprovalLineID(alID);
            var doc = _approvalDB.GetApprovalDocumentByCode(docID);
            int customType = doc.ApprovalDocumentType.CustomType;

            //지급기안서는 회수될때 D365에 삭제로직 추가해 준다.
            if (customType == 9)
            {
                //작성자가 문서회수 했을때만 D365에 Reject 처리한다. 중간결재자가 문서회수시에는 패스한다.
                if (doc.AccountID == _accountID)
                {
                    chk = WebServiceCreateVendor(docID, customType, 0, 0, 1);
                }
            }

            if (chk == "success")
            {
                _approvalDB.ReturnApprovalDocument(alID, true, _accountID);
                result = "success";
            }
            else
            {
                result = chk;
            }
            return result;
        }
        #endregion

        #region 임시저장문서 삭제, 반려(회수)된 내가 작성한 문서 삭제
        [AjaxOnly]
        [HttpPost]
        public string DeleteApprovalDocument(long docID)
        {
            string result = "fail";
            try
            {
                //CustomDocument인 경우 => 연동정보(상태값 되돌리기등 롤백처리 해야함)
                _customApprovalDB.RollBackRelationData(docID);
                //물리적 경로도 삭제처리
                _approvalDB.DeleteApprovalDocument(docID, true, _accountID);
                string folderPath = Server.MapPath("~/UploadResource/Approval/Document_" + docID);
                bool existFolder = Directory.Exists(folderPath);
                if (existFolder)
                {
                    Directory.Delete(folderPath, true);
                }

                result = "success";
            }
            catch
            {
                result = "fail";
            }
            return result;
        }
        #endregion

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.시행, DirectObject = (int)ServiceDirectObject.결재처리)]
        public string ActiveApproval(long alID, string flag, string comment)
        {
            string result = "fail";
            //flag : back, front
            var chk = "success";
            var docID = _approvalDB.GetApprovalDocumentIDByApprovalLineID(alID);
            var doc = _approvalDB.GetApprovalDocumentByCode(docID);
            var al = _approvalDB.GetApprovalLineByCode(alID);

            //문서회수가 일어나면 커런트 값이 변경되므로 최우선적으로 문서결재 커런트를 확인해야함
            if (al.IsCurrent)
            {
                if (!doc.IsApprovalEnd)
                {
                    if (flag == "front")
                    {
                        int customType = doc.ApprovalDocumentType.CustomType;

                        //2	    합의
                        //4     결재
                        //5     결재완료

                        switch (customType)
                        {
                            case 4:
                                //4:거래처 등록인 경우 AND 결재완료인 경우 먼저 웹서비스의 성공을 체크한다.
                                if (al.ApprovalType != 1 && al.ApprovalType != 3)
                                {
                                    chk = WebServiceCreateVendor(docID, customType, 0, al.ApprovalType, 0);
                                    if (chk != "success")
                                    {
                                        result = chk;
                                    }
                                }
                                break;
                            case 1:
                            case 2:
                            case 5:
                            case 6:
                            case 7:
                            case 8:
                            case 9:
                                //지출결의서 6 종 최종 승인시 처리 지점.
                                if (al.ApprovalType != 1 && al.ApprovalType != 3)
                                {
                                    chk = WebServiceCreateVendor(docID, customType, 0, al.ApprovalType, 0);
                                    if (chk != "success")
                                    {
                                        result = chk;
                                    }
                                }
                                break;
                            case 10://선급금정산
                                if (al.ApprovalType != 1 && al.ApprovalType != 3)
                                {
                                    //상태값 변경 => 작성-수정시에는 Repository에서 문서상태를 판단해서 하고 있으므로 결재액션에서만 처리하면됨
                                    //상태값 변경 : 임시저장 => 결재인경우 1=>2 , 결재완료인 경우 2 => 3

                                    chk = WebServiceCreateVendor(docID, customType, 0, al.ApprovalType, 0);
                                    if (chk != "success")
                                    {
                                        result = chk;
                                    }
                                    else
                                    {
                                        _prepaymentDB.ChangeExpAdjustmentStatus(docID, al.ApprovalType);
                                    }

                                }
                                break;
                        }
                    }
                    else if (flag == "back")
                    {
                        int customType = doc.ApprovalDocumentType.CustomType;

                        //2	    합의
                        //4     결재
                        //5     결재완료

                        switch (customType)
                        {

                            case 9:
                                //지급기안서는 반려시 반려처리 전달 한다.
                                chk = WebServiceCreateVendor(docID, customType, 0, 3, 0);
                                if (chk != "success")
                                {
                                    result = chk;
                                }

                                break;
                        }
                    }

                    if (chk == "success")
                    {
                        _approvalDB.ActiveApproval(alID, flag, comment, _accountID, true);
                        SendNoticeApprovalDocument(docID, flag);
                        result = "success";
                    }
                }
                else
                {
                    result = "success";
                }
            }
            else
            {
                result = _Language.Get("본 문서는 반려 또는 회수 된 문서 입니다");
            }
           
            
            return result;
        }

        private void SendNoticeApprovalDocument(long docID, string isBack)
        {
            //CreateApprovalAlertOfAllAccount();//모든 직원의 알림설정 생성여부 체크
            //전자결재 문서 알리처리 함수
            var doc = _approvalDB.GetApprovalDocumentByCode(docID);
            List<ApprovalLine> als = new List<ApprovalLine>();
            List<ApprovalParalleLine> apls = new List<ApprovalParalleLine>();
            List<int> ids = new List<int>();
            List<int> mailIDs = new List<int>();
            List<int> messageIDs = new List<int>();
            als = _approvalDB.GetApprovalLinesByDocumentCode(docID);
            apls = _approvalDB.GetApprovalParalleLineByDocumentCode(docID);

            string appType = "";
            int appTypeInt = 0;
            int sendAccountID = 0;
            if (doc.IsApprovalEnd)
            {

                ids = als.Where(m => m.ApprovalType != 5 && m.ApprovalType != 6).Select(m => m.AccountID).ToList();
                if (apls.Count() > 0)
                {
                    foreach (var item in apls)
                    {
                        ids.Add(item.AccountID);
                        if (item.DelegatorID != 0)
                        {
                            ids.Add(item.DelegatorID);
                        }
                    }
                }
                appTypeInt = 5;
                appType = _Language.Get("결재완료");
                var endAl = als.Where(m => m.ApprovalType == 5).FirstOrDefault();
                sendAccountID = endAl.AccountID;
            }
            else
            {
                var currentAl = als.Where(m => m.IsCurrent).FirstOrDefault();

                if (currentAl.ApprovalType == 6)  //검토이면
                {
                    var currentAPl = apls.Where(m => m.IsCurrent).ToList();
                    foreach (var item in currentAPl)
                    {
                        ids.Add(item.AccountID);
                        if (item.DelegatorID != 0)
                        {
                            ids.Add(item.DelegatorID);
                        }
                    }
                }
                else
                {
                    ids.Add(currentAl.AccountID);
                    if (currentAl.DelegatorID != 0)
                    {
                        ids.Add(currentAl.DelegatorID);
                    }
                }
                var refAls = als.Where(m => m.ApprovalType == 1 && !m.IsNotice).ToList();
                if (refAls.Count() > 0)
                {
                    var accountIDs = refAls.Select(m => m.AccountID).ToArray();
                    var aas = _approvalDB.GetApprovalAlertsByAccountCodes(accountIDs);
                    foreach (var item in accountIDs)
                    {
                        var aa = aas.Where(m => m.AccountID == item).FirstOrDefault();
                        if (aa.IsMail)
                        {
                            mailIDs.Add(item);
                        }
                        if (aa.IsMessage)
                        {
                            messageIDs.Add(item);
                        }

                        var refAl = als.Where(m => m.ApprovalType == 1 && m.AccountID == item).FirstOrDefault();
                        if (refAl != null)
                        {
                            refAl.IsNotice = true;
                            _approvalDB.EditApprovalLine(refAl);
                        }
                    }
                }

                if (isBack == "back")
                {
                    //var preAl = als.Where(m => m.OrderNo == (currentAl.OrderNo + 1)).FirstOrDefault();
                    //가장최근에 반려기록을 가진 사람이 반려한 사람이므로 마지막 레코드를 찾아 해당 직원의 ID를 sendAccountID로 설정
                    var alIDs = als.Select(m => m.ID).ToList();
                    var sAccountID = _approvalDB.GetAccountIdOnReturn(alIDs);

                    appType = _Language.Get("반려");
                    appTypeInt = 3;
                    sendAccountID = sAccountID;
                }
                else
                {
                    //일반결재, 합의
                    var preAl = als.Where(m => m.OrderNo == (currentAl.OrderNo - 1)).FirstOrDefault();
                    appType = preAl.ApprovalTypeStr;
                    appTypeInt = preAl.ApprovalType;
                    if (appTypeInt == 6)
                    {
                        var preApl = apls.Where(m => m.IsApproval).FirstOrDefault();

                        sendAccountID = preApl.AccountID;
                    }
                    else
                    {
                        sendAccountID = preAl.AccountID;
                    }
                }

            }

            string docTypeName = _approvalManagerDB.GetApprovalDocumentTypeByCode(doc.ApprovalDocumentTypeID).Name;
            string accountName = _accountDB.GetAccountByCode(doc.AccountID).AccountName;
            var html1 = MakeNoticeHtml(doc, appType, docTypeName, accountName, "message");
            var html2 = MakeNoticeHtml(doc, appType, docTypeName, accountName, "mail");


            foreach (var id in ids)
            {
                var aa = _approvalDB.GetApprovalAlertByAccountCode(id);
                switch (appTypeInt)
                {
                    case 1:
                        if (aa.IsMail)
                        {
                            mailIDs.Add(id);
                        }
                        if (aa.IsMessage)
                        {
                            messageIDs.Add(id);
                        }
                        break;
                    case 2:
                        if (aa.IsMail2)
                        {
                            mailIDs.Add(id);
                        }
                        if (aa.IsMessage2)
                        {
                            messageIDs.Add(id);
                        }
                        break;
                    case 3:
                        if (aa.IsMail3)
                        {
                            mailIDs.Add(id);
                        }
                        if (aa.IsMessage3)
                        {
                            messageIDs.Add(id);
                        }
                        break;
                    case 4:
                        if (aa.IsMail4)
                        {
                            mailIDs.Add(id);
                        }
                        if (aa.IsMessage4)
                        {
                            messageIDs.Add(id);
                        }
                        break;
                    case 6:
                        if (aa.IsMail4)
                        {
                            mailIDs.Add(id);
                        }
                        if (aa.IsMessage4)
                        {
                            messageIDs.Add(id);
                        }
                        break;
                    case 5:
                        if (aa.IsMail5)
                        {
                            mailIDs.Add(id);
                        }
                        if (aa.IsMessage5)
                        {
                            messageIDs.Add(id);
                        }
                        break;
                }
                mailIDs = mailIDs.Distinct().ToList();
                messageIDs = messageIDs.Distinct().ToList();
            }
            //메일전송
            SendMailAndMessage(sendAccountID, mailIDs, messageIDs, html1, html2);
        }

        private void CreateApprovalAlertOfAllAccount()
        {
            var accounts = _accountDB.GetAccountUseAll();
            foreach (var account in accounts)
            {
                _approvalDB.CheckExistApprovalAlert(account.ID);
            }
        }

        private string MakeNoticeHtml(ApprovalDocument doc, string appType, string docTypeName, string accountName, string noticeType)
        {
            var toDay = DateTime.Now;

            string url = "https://eac.jejudreamtower.com/ApprovalLink/Index?linktype=2&refno=" + doc.ID;
            string url2 = "https://meac.jejudreamtower.com/ApprovalLink/Index?refno=" + doc.ID;

            if (_serverType == "QA")
            {
                url = "https://eacdev.jejudreamtower.com/ApprovalLink/Index?linktype=2&refno=" + doc.ID;
                url2 = "https://meacdev.jejudreamtower.com/ApprovalLink/Index?refno=" + doc.ID;
            }

            StringBuilder sb = new StringBuilder();
            sb.Append("<table style='width:700px;border-collapse: collapse;border-spacing: 0;'>");
            sb.Append("<tr>");
            sb.Append("<td>");
            sb.Append("<table style='width:680px;border-collapse: collapse;border-spacing: 0;'>");
            sb.Append("<tr>");
            sb.Append("<td style='max-width:680px;margin:0 auto;padding:0 10px 10px 10px;border:2px solid #44546a;'>");
            sb.Append("<table style='width:100%;border-collapse: collapse;border-spacing: 0;border-bottom: 1px solid #d9d9d9;'>");
            sb.Append("<tr>");
            sb.Append("<td style='line-height:20px;font-size:18px;padding: 10px 0 0 5px;color:#1f4e78;font-weight: bold;'>e-Approval Notification</td>");
            sb.Append("<td style='width:140px;  text-align: right;padding: 10px 5px 5px 0px'>");
            sb.Append("<img src='data:image/png;base64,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' style='height:34px;' />");
            sb.Append("</td></tr></table>");
            sb.Append("<table style='width:100%;border-collapse: collapse;border-spacing: 0;'><tr><td style='padding: 20px 5px 20px 5px;font-size:14px;font-weight: bold;'>");
            if (!doc.IsApprovalEnd)
            {
                sb.Append("The document for approval has arrived.</td></tr></table>");
            }
            else {
                sb.Append("Your document has been approved.</td></tr></table>");
            }

            //문서번호
            sb.Append("<table style='width:100%;border-collapse:collapse;border-spacing: 0;border:2px solid #44546a;'><tr><th style='width:30%;font-size: 14px;background: #d9d9d9;border-bottom: 1px solid #44546a;border-right: 1px solid #44546a;height:32px;vertical-align: middle;padding: 2px 8px;text-align: left;font-weight: bold;'>Doc. Number</th>");
            sb.Append("<td style='width:70%;font-size: 14px;border-bottom: 1px solid #44546a;border-left: 1px solid #44546a;height:32px;vertical-align: middle;padding: 2px 8px;text-align: left;'>" + doc.DocumentNo + "</td></tr>");
            //문서서식명
            sb.Append("<tr><th style='width:30%;font-size: 14px;background: #d9d9d9;border-bottom: 1px solid #44546a;border-right: 1px solid #44546a;height:32px;vertical-align: middle;padding: 2px 8px;text-align: left;font-weight: bold;'>Document Type</th>");
            sb.Append("<td style='width:70%;font-size: 14px;border-bottom: 1px solid #44546a;border-left: 1px solid #44546a;height:32px;vertical-align: middle;padding: 2px 8px;text-align: left;'>" + docTypeName + "</td></tr>");
            //문서제목
            sb.Append("<tr><th style='width:30%;font-size: 14px;background: #d9d9d9;border-bottom: 1px solid #44546a;border-right: 1px solid #44546a;height:32px;vertical-align: middle;padding: 2px 8px;text-align: left;font-weight: bold;'>Document title</th>");
            sb.Append("<td style='width:70%;font-size: 14px;border-bottom: 1px solid #44546a;border-left: 1px solid #44546a;height:32px;vertical-align: middle;padding: 2px 8px;text-align: left;'>" + doc.Title + "</td></tr>");
            //작성자
            sb.Append("<tr><th style='width:30%;font-size: 14px;background: #d9d9d9;border-bottom: 1px solid #44546a;border-right: 1px solid #44546a;height:32px;vertical-align: middle;padding: 2px 8px;text-align: left;font-weight: bold;'>Creator</th>");
            sb.Append("<td style='width:70%;font-size: 14px;border-bottom: 1px solid #44546a;border-left: 1px solid #44546a;height:32px;vertical-align: middle;padding: 2px 8px;text-align: left;'>" + accountName + "</td></tr>");
            //결재 유형
            sb.Append("<tr><th style='width:30%;font-size: 14px;background: #d9d9d9;border-bottom: 1px solid #44546a;border-right: 1px solid #44546a;height:32px;vertical-align: middle;padding: 2px 8px;text-align: left;font-weight: bold;'>Type</th>");
            sb.Append("<td style='width:70%;font-size: 14px;border-bottom: 1px solid #44546a;border-left: 1px solid #44546a;height:32px;vertical-align: middle;padding: 2px 8px;text-align: left;'>" + appType + "</td></tr>");

            if (!doc.IsApprovalEnd)
            {
                //결재 요청일
                sb.Append("<tr><th style='width:30%;font-size: 14px;background: #d9d9d9;border-bottom: 1px solid #44546a;border-right: 1px solid #44546a;height:32px;vertical-align: middle;padding: 2px 8px;text-align: left;font-weight: bold;'>Request date</th>");
                sb.Append("<td style='width:70%;font-size: 14px;border-bottom: 1px solid #44546a;border-left: 1px solid #44546a;height:32px;vertical-align: middle;padding: 2px 8px;text-align: left;'>" + toDay.ToString("yyyy-MM-dd HH:mm") + "</td></tr>");
            }
            else
            {
                //결재 완료일
                sb.Append("<tr><th style='width:30%;font-size: 14px;background: #d9d9d9;border-bottom: 1px solid #44546a;border-right: 1px solid #44546a;height:32px;vertical-align: middle;padding: 2px 8px;text-align: left;font-weight: bold;'>Completed date</th>");
                sb.Append("<td style='width:70%;font-size: 14px;border-bottom: 1px solid #44546a;border-left: 1px solid #44546a;height:32px;vertical-align: middle;padding: 2px 8px;text-align: left;'>" + toDay.ToString("yyyy-MM-dd HH:mm") + "</td></tr>");
            }

            sb.Append("</table>");

            sb.Append("<table style='width:100%;border-collapse: collapse;border-spacing: 0;'>");
            sb.Append("<tr><td style='padding: 15px 0px 5px 0;font-size:14px;'>");
            sb.Append("<table style='width:100%;border-collapse: collapse;border-spacing: 0;'><tr><td style='background: #d9d9d9; text-align: right; padding: 2px 20px 5px 0'>Direct link for your Approval: ");

            switch (noticeType)
            {
                case "mail":
                    sb.Append("<a href='" + url + "' style='text-decoration: none; border-bottom: 1px solid #1e4e9b;color:#1e4e9b; cursor:pointer;font-weight: bold;' target='_blank' id='approvalLinkBtn'>[PC]</a>");
                    sb.Append("<a href='" + url2 + "' style='text-decoration: none; border-bottom: 1px solid #1e4e9b;color:#1e4e9b; cursor:pointer;font-weight: bold;margin-left:15px;' target='_blank' id='approvalLinkBtn'>[Mobile]</a>");
                    break;
                case "message":
                    sb.Append("<a href='javascript:CallSharedUIViewer(&#39;approval&#39;, &#39;0&#39;, &#39;" + doc.ID + "&#39;);' style='text-decoration: none; border-bottom: 1px solid #1e4e9b;color:#1e4e9b; cursor:pointer;font-weight: bold;' target='_blank' id='approvalLinkBtn'>[Mobile]</a>");
                    break;
            }

            sb.Append("</td></tr></table></td></tr></table></td></tr></table></td></tr></table>");

            string result = sb.ToString();
            return result;
        }

        private void SendMailAndMessage(int sendAccountID, List<int> mailIDs, List<int> messageIDs, string html1, string html2)
        {
            var toDay = DateTime.Now;
            if (messageIDs.Count() > 0)
            {
                Message message = new Message
                {
                    AccountID = sendAccountID,
                    Content = html1,
                    SaveTemporary = false,
                    SendDate = toDay
                };

                foreach (var id in messageIDs)
                {
                    MessageAccount ma = new MessageAccount
                    {
                        AccountID = id,
                        IsRead = false,
                        IsDelete = false,
                        ReadDate = toDay
                    };
                    message.MessageAccount.Add(ma);
                }
                _messageDB.AddMessage(message, false,_accountID);
            }

            if (mailIDs.Count() > 0)
            {
                //보내는 메일 : 일단은 결재요청자가 보낸사람이 되는걸로 => 추후 시스템메일을 설정할 수 있게끔 처리 예정
                var message = new MailMessage();
                foreach (var id in mailIDs)
                {
                    var receiveAccount = _accountDB.GetAccountByCode(id);
                    message.To.Add(new MailAddress(receiveAccount.Email, receiveAccount.AccountName));
                }

                var account = _accountDB.GetAccountByCode(sendAccountID);
                var chkMail = account.Email.Split('@');
                var chkMailDomain = chkMail[1];
                if (chkMailDomain.Trim().ToLower() == "hyatt.com")
                {
                    message.From = new MailAddress("EAC-Hyatt@jejudreamtower.com", "SystemManager");
                    //EAC-Hyatt@jejudreamtower.com
                }
                else
                {
                    message.From = new MailAddress(account.Email, account.AccountName);
                }

                //2020-07-23 : 결재자가 보내는 사람이 되게끔 다시 수정
                //message.From = new MailAddress("jisanhong@jejudreamtower.com", "master");
                message.Subject = "[e-Approval notification]";
                message.Body = html2;
                message.IsBodyHtml = true;
                message.Priority = MailPriority.Normal;
                var mailID = toDay.ToString("yyyyMMdd HHmmss") + "_" + _accountID;
                message.Headers.Add("Message-Id", mailID);

                var cmt = _webMailManagerDB.GetCompanyMailTypeByCompanyCode();
                if (cmt != null)
                {
                    try
                    {
                        using (var smtp = new SmtpClient())
                        {
                            var chkEmail = account.Email;
                            if (chkMailDomain.Trim().ToLower() == "hyatt.com")
                            {
                                chkEmail = "EAC-Hyatt@jejudreamtower.com";
                            }
                            else
                            {
                                chkEmail = account.Email;
                            }
                            var credential = new NetworkCredential
                            {
                                UserName = chkEmail  // replace with valid value
                                //Password = "tank4198!QAZ"  // replace with valid value
                            };

                            smtp.Credentials = credential;
                            smtp.UseDefaultCredentials = true;
                            smtp.Host = cmt.SMTPDomain;
                            smtp.Port = cmt.SendPort;
                            smtp.EnableSsl = cmt.IsSSL;
                            smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                            smtp.Send(message);
                        }
                    }
                    catch
                    {
                        var accountName = _accountDB.GetAccountByCode(_accountID).AccountName;
                        ServiceAudit audit = new ServiceAudit
                        {
                            AccountID = _accountID,
                            Name = accountName,
                            WhenDate = DateTime.Now,
                            WhereString = "/Approval/ApprovalSendMail",
                            DirectObject = 38,
                            Act = 1,
                            LogLevel = 1,
                            IPAddress = GetUserIP()
                        };
                        _auditDB.AddServiceAudit(audit);
                    }
                }
            }
        }

        [HttpPost]
        public FileResult Download(int fileID)
        {
            var mailFile = _approvalDB.GetApprovalAttachmentByCode(fileID);
            string filePath = mailFile.FilePath;
            string fileName = mailFile.FileName;

            var tempOutPutPath = Server.MapPath(Url.Content(filePath));
            byte[] finalResult = System.IO.File.ReadAllBytes(tempOutPutPath);

            if (finalResult == null || !finalResult.Any())
                throw new Exception(String.Format("No Files found with Image"));

            return File(finalResult, "application/plain", fileName);
        }

        #region 웹서비스 전송
        // reCall : 회수여부 확인
        //지급기안서는 회수될때 D365에 삭제로직 추가해 준다.
        private string WebServiceCreateVendor(long docID, int customType, int tempType, int approvalType, int reCall)
        {
            string chk = "success";//validation Return 값

            string aosUri;
            string activeDirectoryTenant;
            string activeDirectoryClientAppId;
            string activeDirectoryClientAppSecret;
            string activeDirectoryResource;
            string username;
            string password;
            String RESULT = "";

            bool useWebAppAuthentication = false;   // True:AAD Auth, False:AD On-Prem
            int ClientConfigure = 1;                // 0:Azure or Local VM, 1:TEST On-prem, 2:Live On-prem
            switch (_serverType)
            {
                case "LOCAL":
                    ClientConfigure = 1;
                    break;
                case "QA":
                    ClientConfigure = 1;
                    break;
                case "LIVE":
                    ClientConfigure = 2;
                    break;
            }

            var oAuthHeader = GetAuthenticationHeader(useWebAppAuthentication, ClientConfigure);
            // Client Configure
            switch (ClientConfigure)
            {
                case 1:
                    aosUri = ClientConfiguration.TEST.UriString;
                    activeDirectoryTenant = ClientConfiguration.TEST.ActiveDirectoryTenant;
                    activeDirectoryClientAppId = ClientConfiguration.TEST.ActiveDirectoryClientAppId;
                    activeDirectoryClientAppSecret = ClientConfiguration.TEST.ActiveDirectoryClientAppSecret;
                    activeDirectoryResource = ClientConfiguration.TEST.ActiveDirectoryResource;
                    username = ClientConfiguration.TEST.UserName;
                    password = ClientConfiguration.TEST.UserPassWord;
                    break;
                case 2:
                    aosUri = ClientConfiguration.LIVE.UriString;
                    activeDirectoryTenant = ClientConfiguration.LIVE.ActiveDirectoryTenant;
                    activeDirectoryClientAppId = ClientConfiguration.LIVE.ActiveDirectoryClientAppId;
                    activeDirectoryClientAppSecret = ClientConfiguration.LIVE.ActiveDirectoryClientAppSecret;
                    activeDirectoryResource = ClientConfiguration.LIVE.ActiveDirectoryResource;
                    username = ClientConfiguration.LIVE.UserName;
                    password = ClientConfiguration.LIVE.UserPassWord;
                    break;
                default:
                    aosUri = ClientConfiguration.Default.UriString;
                    activeDirectoryTenant = ClientConfiguration.Default.ActiveDirectoryTenant;
                    activeDirectoryClientAppId = ClientConfiguration.Default.ActiveDirectoryClientAppId;
                    activeDirectoryClientAppSecret = ClientConfiguration.Default.ActiveDirectoryClientAppSecret;
                    activeDirectoryResource = ClientConfiguration.Default.ActiveDirectoryResource;
                    username = ClientConfiguration.Default.UserName;
                    password = ClientConfiguration.Default.UserPassWord;
                    break;
            }

            if (useWebAppAuthentication == false)
            {
                // Service configure
                String serviceName = "DT_EAGroup"; // Service Group Name
                String soapServiceUriString = GetSoapServiceUriString(serviceName, aosUri);

                System.ServiceModel.EndpointAddress endpointAddress = new System.ServiceModel.EndpointAddress(soapServiceUriString);
                System.ServiceModel.Channels.Binding binding = GetBinding();

                var client = new DTIRWebService.DT_EAClient(binding, endpointAddress);
                var channel = client.InnerChannel;

                DTIRWebService.CallContext callContext;
                callContext = new DTIRWebService.CallContext();

                callContext.Company = "DTIR";
                callContext.MessageId = Guid.NewGuid().ToString();
                //callContext.PartitionKey = "initial";   // Option
                //callContext.Language = "ko-KR";         // Option

                using (System.ServiceModel.OperationContextScope shipmetServiceOperContext = new System.ServiceModel.OperationContextScope(channel))
                {
                    System.ServiceModel.Channels.HttpRequestMessageProperty requestMessage = new System.ServiceModel.Channels.HttpRequestMessageProperty();
                    requestMessage.Headers["Authorization"] = oAuthHeader;
                    System.ServiceModel.OperationContext.Current.OutgoingMessageProperties[System.ServiceModel.Channels.HttpRequestMessageProperty.Name] = requestMessage;

                    if (docID != 0)
                    {
                        //결재완료시 호출되는 영역
                        switch (customType)
                        {
                            case 4:

                                if (approvalType == 5)
                                {
                                    chk = WebServiceVendorCreate(callContext, client, docID);
                                }
                                else
                                {
                                    chk = WebServiceCheckVendor(callContext, client, docID);
                                }

                                break;

                            case 9:

                                var doc14 = _approvalDB.GetApprovalDocumentByCode(docID);
                                var ev14 = _approvalDB.GetExpPaymentReqByDocCode(docID);

                                DTIRWebService.CreateEAPaymentJournalApproval requestPaymentJournal = new DTIRWebService.CreateEAPaymentJournalApproval();
                                //DTIRWebService.CreateVendorBankAccount request = new DTIRWebService.CreateVendorBankAccount();
                                requestPaymentJournal.CallContext = callContext;

                                // Parameters
                                requestPaymentJournal._DataArea = "DTIR";
                                requestPaymentJournal._JournalID = ev14.Journalnum;
                                requestPaymentJournal._EA_DocNo = doc14.DocumentNo;
                                requestPaymentJournal._RequestKey = ev14.Requestkey;

                                // reCall : 회수여부 확인
                                //지급기안서는 회수될때 D365에 삭제로직 추가해 준다.  

                                if (reCall == 1)
                                {
                                    try
                                    {
                                        requestPaymentJournal._Approval = "N";
                                        DTIRWebService.Infolog infologPaymentJournalRe = new DTIRWebService.Infolog();
                                        DTIRWebService.CreateEAPaymentJournalApprovalResponse responsePaymentJournalRe = new DTIRWebService.CreateEAPaymentJournalApprovalResponse(infologPaymentJournalRe, RESULT);
                                        responsePaymentJournalRe = ((DTIRWebService.DT_EA)channel).CreateEAPaymentJournalApproval(requestPaymentJournal);

                                    }

                                    catch (Exception e)
                                    {
                                    }

                                    requestPaymentJournal._Approval = "D";
                                    DTIRWebService.Infolog infologPaymentJournal = new DTIRWebService.Infolog();
                                    DTIRWebService.CreateEAPaymentJournalApprovalResponse responsePaymentJournal = new DTIRWebService.CreateEAPaymentJournalApprovalResponse(infologPaymentJournal, RESULT);
                                    try
                                    {
                                        responsePaymentJournal = ((DTIRWebService.DT_EA)channel).CreateEAPaymentJournalApproval(requestPaymentJournal);
                                        //Response 실패시 chk = false; 처리할 것
                                        // Result
                                        //Console.WriteLine("Result : {0}, InfoLog : {1}", response.result, response.Infolog.ToString());

                                        //Response 실패시 chk = false; 처리할 것
                                        //정상일 경우 True##발생거래처코드(*******)
                                        //오류일경우 오류코드
                                        //0000 가 포함되지 않을 경우 모두 오류로 본다.
                                        if (responsePaymentJournal.result.ToUpper().Contains("0000") != true)
                                        {
                                            chk = WebServicCreateEAPaymentJournalMsg(responsePaymentJournal.result);
                                        }

                                    }


                                    catch (Exception e)
                                    {
                                        var chkMessage = e.Message;
                                        chk = responsePaymentJournal.result;
                                    }
                                }

                                else if (approvalType == 5)
                                {
                                    try
                                    {
                                        requestPaymentJournal._Approval = "N";
                                        DTIRWebService.Infolog infologPaymentJournalRe = new DTIRWebService.Infolog();
                                        DTIRWebService.CreateEAPaymentJournalApprovalResponse responsePaymentJournalRe = new DTIRWebService.CreateEAPaymentJournalApprovalResponse(infologPaymentJournalRe, RESULT);
                                        responsePaymentJournalRe = ((DTIRWebService.DT_EA)channel).CreateEAPaymentJournalApproval(requestPaymentJournal);

                                    }

                                    catch (Exception e)
                                    {
                                    }

                                    requestPaymentJournal._Approval = "Y";
                                    DTIRWebService.Infolog infologPaymentJournal = new DTIRWebService.Infolog();
                                    DTIRWebService.CreateEAPaymentJournalApprovalResponse responsePaymentJournal = new DTIRWebService.CreateEAPaymentJournalApprovalResponse(infologPaymentJournal, RESULT);
                                    try
                                    {
                                        responsePaymentJournal = ((DTIRWebService.DT_EA)channel).CreateEAPaymentJournalApproval(requestPaymentJournal);
                                        //Response 실패시 chk = false; 처리할 것
                                        // Result
                                        //Console.WriteLine("Result : {0}, InfoLog : {1}", response.result, response.Infolog.ToString());

                                        //Response 실패시 chk = false; 처리할 것
                                        //정상일 경우 True##발생거래처코드(*******)
                                        //오류일경우 오류코드
                                        //0000 가 포함되지 않을 경우 모두 오류로 본다.
                                        if (responsePaymentJournal.result.ToUpper().Contains("0000") != true)
                                        {
                                            chk = WebServicCreateEAPaymentJournalMsg(responsePaymentJournal.result);
                                        }

                                    }


                                    catch (Exception e)
                                    {
                                        var chkMessage = e.Message;
                                        chk = responsePaymentJournal.result;
                                    }
                                }
                                else if (approvalType == 4 && doc14.AccountID == _accountID)
                                {
                                    requestPaymentJournal._Approval = "N";
                                    DTIRWebService.Infolog infologPaymentJournal = new DTIRWebService.Infolog();
                                    DTIRWebService.CreateEAPaymentJournalApprovalResponse responsePaymentJournal = new DTIRWebService.CreateEAPaymentJournalApprovalResponse(infologPaymentJournal, RESULT);
                                    try
                                    {
                                        responsePaymentJournal = ((DTIRWebService.DT_EA)channel).CreateEAPaymentJournalApproval(requestPaymentJournal);
                                        //Response 실패시 chk = false; 처리할 것
                                        // Result
                                        //Console.WriteLine("Result : {0}, InfoLog : {1}", response.result, response.Infolog.ToString());

                                        //Response 실패시 chk = false; 처리할 것
                                        //정상일 경우 True##발생거래처코드(*******)
                                        //오류일경우 오류코드
                                        //0000 가 포함되지 않을 경우 모두 오류로 본다.
                                        if (responsePaymentJournal.result.ToUpper().Contains("0000") != true)
                                        {
                                            chk = WebServicCreateEAPaymentJournalMsg(responsePaymentJournal.result);
                                        }

                                    }


                                    catch (Exception e)
                                    {
                                        var chkMessage = e.Message;
                                        chk = responsePaymentJournal.result;
                                    }
                                }
                                else if (approvalType == 3)
                                {
                                    try
                                    {
                                        requestPaymentJournal._Approval = "N";
                                        DTIRWebService.Infolog infologPaymentJournalRe = new DTIRWebService.Infolog();
                                        DTIRWebService.CreateEAPaymentJournalApprovalResponse responsePaymentJournalRe = new DTIRWebService.CreateEAPaymentJournalApprovalResponse(infologPaymentJournalRe, RESULT);
                                        responsePaymentJournalRe = ((DTIRWebService.DT_EA)channel).CreateEAPaymentJournalApproval(requestPaymentJournal);

                                    }

                                    catch (Exception e)
                                    {
                                    }

                                    requestPaymentJournal._Approval = "D";
                                    DTIRWebService.Infolog infologPaymentJournal = new DTIRWebService.Infolog();
                                    DTIRWebService.CreateEAPaymentJournalApprovalResponse responsePaymentJournal = new DTIRWebService.CreateEAPaymentJournalApprovalResponse(infologPaymentJournal, RESULT);
                                    try
                                    {
                                        responsePaymentJournal = ((DTIRWebService.DT_EA)channel).CreateEAPaymentJournalApproval(requestPaymentJournal);
                                        //Response 실패시 chk = false; 처리할 것
                                        // Result
                                        //Console.WriteLine("Result : {0}, InfoLog : {1}", response.result, response.Infolog.ToString());

                                        //Response 실패시 chk = false; 처리할 것
                                        //정상일 경우 True##발생거래처코드(*******)
                                        //오류일경우 오류코드
                                        //0000 가 포함되지 않을 경우 모두 오류로 본다.
                                        if (responsePaymentJournal.result.ToUpper().Contains("0000") != true)
                                        {
                                            chk = WebServicCreateEAPaymentJournalMsg(responsePaymentJournal.result);
                                        }

                                    }


                                    catch (Exception e)
                                    {
                                        var chkMessage = e.Message;
                                        chk = responsePaymentJournal.result;
                                    }
                                }
                                else
                                {


                                }

                                break;

                            case 1:
                            case 2:
                            case 5:
                            case 6:
                            case 7:
                            case 8:
                            case 10:
                                if (approvalType == 5)
                                {
                                    chk = WebServiceMakeBill(callContext, client, docID);
                                }
                                else
                                {
                                    chk = WebServiceCheckBill(callContext, client, docID, -1);
                                }
                                break;
                        }

                    }
                    else
                    {
                        //작성 및 수정에서 호출되는 영역
                        switch (tempType)
                        {

                            case 0:
                            case 1:
                            case 4:
                            case 5:
                            case 6:
                            case 7:
                            case 9:
                                chk = WebServiceCheckBill(callContext, client, 0, tempType);
                                break;

                            case 3://거래처등록

                                chk = WebServiceBeforeCheckVendor(callContext, client);
                                break;
                        }



                    }



                }
                client.Close();
            }
            else
            {

            }

            if (docID != 0)
            {
                var toDay = DateTime.Now;
                var account = _accountDB.GetAccountByCode(_accountID);

                var docuNo = "";
                var chkRec = _approvalDB.GetApprovalDocumentByCode(docID);
                if (chkRec != null)
                {
                    docuNo = chkRec.DocumentNo;
                    ServiceAudit audit = new ServiceAudit
                    {
                        AccountID = _accountID,
                        Name = account.AccountName,
                        WhenDate = toDay,
                        WhereString = "D365연동 (" + docID + ") [" + docuNo + "] " + chk,
                        DirectObject = (int)ServiceDirectObject.D365연동,
                        Act = (int)ServiceAct.시행,
                        LogLevel = 1,
                        IPAddress = GetUserIP()
                    };

                    _auditDB.AddServiceAudit(audit);
                }
            }

            return chk;
        }
        #endregion

        #region 거래처 정보 등록 사전 검증
        private string WebServiceBeforeCheckVendor(DTIRWebService.CallContext callContext, DTIRWebService.DT_EAClient client)
        {
            String RESULT = "";
            string chk = "success";//validation Return 값
            var evta = _vendorDB.GetExpVendorTemp(_accountID);
            //4:거래처 등록인 경우 AND 결재완료인 경우 먼저 웹서비스의 성공을 체크한다.

            DTIRWebService.CheckVendorAndBankAccount request = new DTIRWebService.CheckVendorAndBankAccount();
            request.CallContext = callContext;

            var channel = client.InnerChannel;

            // Parameters
            string custCode = "";
            try
            {
                if (evta.CustomerID != 0 && evta.CustomerID != null)
                {
                    var cust = _vendorDB.GetExpCustomerByCode((int)evta.CustomerID);
                    custCode = cust.AccountNum;
                }

                request._Dataarea = "DTIR";
                request._VendAccount = custCode;//거래처코드
                request._VendName = evta.VendorName;
                request._Vendorgroup = evta.ExpVendGroup.VendorGroup;
                request._CurrencyCode = evta.ExpCurrency.Code;
                request._BizReqno = evta.BizReqno;
                request._IsCheckVATNum = evta.IsCheckVATNum;
                request._BankIBAN = evta.BankIban;
            }
            catch (Exception e)
            {
                string chkException = e.Message;
            }

            DTIRWebService.Infolog infolog = new DTIRWebService.Infolog();
            DTIRWebService.CheckVendorAndBankAccountResponse response = new DTIRWebService.CheckVendorAndBankAccountResponse(infolog, RESULT);

            try
            {
                response = ((DTIRWebService.DT_EA)channel).CheckVendorAndBankAccount(request);
                //Response 실패시 chk = false; 처리할 것
                // Result
                //Console.WriteLine("Result : {0}, InfoLog : {1}", response.result, response.Infolog.ToString());

                //Response 실패시 chk = false; 처리할 것
                //정상일 경우 True##발생거래처코드(*******)
                //오류일경우 오류코드
                //true 가 포함되지 않을 경우 모두 오류로 본다.
                if (response.result.ToUpper().Contains("TRUE") != true)
                {
                    chk = WebServiceCheckVendorAndBankAccountMsg(response.result);
                }

            }
            catch (Exception e)
            {
                var chkMessage = e.Message;
                chk = response.result;
            }
            return chk;

        }
        #endregion

        #region 거래처 정보 등록 검증
        private string WebServiceCheckVendor(DTIRWebService.CallContext callContext, DTIRWebService.DT_EAClient client, long docID)
        {
            String RESULT = "";
            string chk = "success";//validation Return 값
            var doc = _approvalDB.GetApprovalDocumentByCode(docID);
            var ev = doc.ExpVendor.FirstOrDefault();

            DTIRWebService.CheckVendorAndBankAccount request = new DTIRWebService.CheckVendorAndBankAccount();
            request.CallContext = callContext;

            var channel = client.InnerChannel;

            // Parameters
            string custCode = "";
            try
            {
                if (ev.CustomerID != 0 && ev.CustomerID != null)
                {
                    var cust = _vendorDB.GetExpCustomerByCode((int)ev.CustomerID);
                    custCode = cust.AccountNum;
                }

                request._Dataarea = "DTIR";
                request._VendAccount = custCode;//거래처코드
                request._VendName = ev.VendorName;
                request._Vendorgroup = ev.ExpVendGroup.VendorGroup;
                request._CurrencyCode = ev.ExpCurrency.Code;
                request._BizReqno = ev.BizReqno;
                request._IsCheckVATNum = ev.IsCheckVATNum;
                request._BankIBAN = ev.BankIban;
            }
            catch (Exception e)
            {
                string chkException = e.Message;
            }

            DTIRWebService.Infolog infolog = new DTIRWebService.Infolog();
            DTIRWebService.CheckVendorAndBankAccountResponse response = new DTIRWebService.CheckVendorAndBankAccountResponse(infolog, RESULT);

            try
            {
                response = ((DTIRWebService.DT_EA)channel).CheckVendorAndBankAccount(request);
                //Response 실패시 chk = false; 처리할 것
                // Result
                //Console.WriteLine("Result : {0}, InfoLog : {1}", response.result, response.Infolog.ToString());

                //Response 실패시 chk = false; 처리할 것
                //정상일 경우 True##발생거래처코드(*******)
                //오류일경우 오류코드
                //true 가 포함되지 않을 경우 모두 오류로 본다.
                if (response.result.ToUpper().Contains("TRUE") != true)
                {
                    chk = WebServiceCheckVendorAndBankAccountMsg(response.result);
                }

            }
            catch (Exception e)
            {
                var chkMessage = e.Message;
                chk = response.result;
            }
            return chk;

        }
        #endregion

        #region 거래처 정보 등록 최종승인
        private string WebServiceVendorCreate(DTIRWebService.CallContext callContext, DTIRWebService.DT_EAClient client, long docID)
        {
            String RESULT = "";
            var channel = client.InnerChannel;

            string chk = "success";//validation Return 값
            var doc = _approvalDB.GetApprovalDocumentByCode(docID);
            var ev = doc.ExpVendor.FirstOrDefault();
            DTIRWebService.CreateVendor request = new DTIRWebService.CreateVendor();
            request.CallContext = callContext;

            // Parameters
            string custCode = "";
            string bankAccount = "";
            var empCode = "";

            try
            {
                if (ev.CustomerID != 0 && ev.CustomerID != null)
                {
                    var cust = _vendorDB.GetExpCustomerByCode((int)ev.CustomerID);
                    custCode = cust.AccountNum;
                    bankAccount = cust.BankAccount;
                }
                empCode = doc.Account.EmpCd;
                if (string.IsNullOrEmpty(empCode))
                {
                    empCode = "";
                }

                request._Dataarea = "DTIR";
                request._AccountNum = custCode;//거래처코드
                request._Name = ev.VendorName;
                request._VendGroup = ev.ExpVendGroup.VendorGroup;
                request._CurrencyCode = ev.ExpCurrency.Code;
                request._BizReqNo = ev.BizReqno;
                request._RepresentName = ev.RepresentName;
                request._Phone = ev.PhoneNo;
                request._Address = ev.AddressText;
                request._FaxNo = ev.FaxNo;
                request._MobileNo = ev.MobileNo;
                request._Email = ev.Email;
                request._ReasonOfRegistration = ev.InputText;
                request._CreatedByBusinessArea = "";
                request._CreatedByEmpl = empCode;
                request._IsCheckVATNum = ev.IsCheckVATNum;
                request._IsHold = ev.IsHold;
                request._ZipCode = ev.ZipCode;
                request._RetailGroup = ev.ExpRetailGroup.Lineofbusinessid;
            }
            catch (Exception e)
            {
                string chkException = e.Message;
            }

            DTIRWebService.Infolog infolog = new DTIRWebService.Infolog();
            DTIRWebService.CreateVendorResponse response = new DTIRWebService.CreateVendorResponse(infolog, RESULT);

            try
            {
                response = ((DTIRWebService.DT_EA)channel).CreateVendor(request);
                //Response 실패시 chk = false; 처리할 것
                // Result
                //Console.WriteLine("Result : {0}, InfoLog : {1}", response.result, response.Infolog.ToString());

                //Response 실패시 chk = false; 처리할 것
                //정상일 경우 True##발생거래처코드(*******)
                //오류일경우 오류코드
                //true 가 포함되지 않을 경우 모두 오류로 본다.
                if (response.result.ToUpper().Contains("TRUE") != true)
                {
                    chk = WebServiceCreateVendorMsg(response.result);
                }

            }
            catch (Exception e)
            {
                var chkMessage = e.Message;
                chk = response.result;
            }

            //상위 전송이 실패하지 않았고, 계좌정보가 존재하는 경우, 중지가 아닌경우
            if (chk == "success" && !string.IsNullOrEmpty(ev.AccountNum) && ev.InputType != 1)
                //계좌번호에 마스킹이 없을 경우만 은행 정보 전달
                if (ev.AccountNum.Contains("*") == false)
                {
                    {
                        DTIRWebService.CreateVendorBankAccount request2 = new DTIRWebService.CreateVendorBankAccount();

                        try
                        {
                            request2._Dataarea = "DTIR";

                            if (custCode == "")
                            {
                                request2._VendAccount = response.result.Substring(response.result.IndexOf("##") + 2); ;
                            }
                            else
                            {
                                request2._VendAccount = custCode;
                            }

                            request2._BankCurrency = null;
                            if (ev.BankCurrencyID != 0 && ev.BankCurrencyID != null)
                            {
                                var backCur = _vendorDB.GetExpCurrencyByCode((int)ev.BankCurrencyID);
                                request2._BankCurrency = backCur.Code;
                            }

                            request2._Bankgroup = null;
                            request2._RegistrationNum = null;

                            if (ev.BankgroupID != 0 && ev.BankgroupID != null)
                            {
                                var bankGroup = _vendorDB.GetExpBankGroupByCode((int)ev.BankgroupID);
                                request2._Bankgroup = bankGroup.BankGroupID;
                                request2._RegistrationNum = bankGroup.RegistrationNum;
                            }
                            //request2._AccountNum = ev.AccountNum;
                            try
                            {
                                request2._AccountNum = NGI.Common.Helpers.Encrypts.DecryptByAES256(ev.AccountNum);
                            }
                            catch
                            {
                                request2._AccountNum = ev.AccountNum;
                            }
                            request2._SWIFTNo = ev.SwiftNo;
                            request2._BankIBAN = ev.BankIban;
                            request2._BankAccountOwner = ev.BankAccountOwner;
                            //request2._BankAddress = ev.BankAddress;
                            //신규이고 ev.AccountNum 값이 존재할때 ALL, 업데이트시에는 ev.AccountNum 존재하면 상기위의VANKACCOUNT 입력
                            if (ev.InputType == 0)
                            {
                                request2._AccountID = "#ALL#";
                            }
                            else if (bankAccount != "")
                            {
                                request2._AccountID = bankAccount;
                            }
                            else
                            {
                                request2._AccountID = null;
                            }
                        }
                        catch (Exception e)
                        {
                            string chkException = e.Message;
                        }



                        DTIRWebService.Infolog infologBankAccount = new DTIRWebService.Infolog();
                        DTIRWebService.CreateVendorBankAccountResponse response2 = new DTIRWebService.CreateVendorBankAccountResponse(infologBankAccount, RESULT);

                        try
                        {
                            response2 = ((DTIRWebService.DT_EA)channel).CreateVendorBankAccount(request2);
                            //Response 실패시 chk = false; 처리할 것
                            // Result
                            //Console.WriteLine("Result : {0}, InfoLog : {1}", response2.result, response2.Infolog.ToString());
                            //Response 실패시 chk = false; 처리할 것  
                            if (response2.result.ToUpper().Contains("TRUE") != true)
                            {
                                chk = WebServiceCreateVendorBankAccountMsg(response2.result);
                            }
                        }
                        catch (Exception e)
                        {
                            var chkMessage = e.Message;
                            chk = response2.result;
                        }

                    }
                }

                    

            return chk;

        }
        #endregion

        #region 비용지출 항목 사전 검증
        private string WebServiceCheckBill(DTIRWebService.CallContext callContext, DTIRWebService.DT_EAClient client, long docID, int tempType)
        {
            String RESULT = "";

            var channel = client.InnerChannel;

            string chk = "success";//validation Return 값    
            chk = WebServiceCheckBillDelete(callContext, client, docID, tempType);

            chk = "success";

            //프로시저 호출 docID, tempAccountID
            int tempAccountID = _generalDB.GetExpTempAccountID(_accountID, tempType);
            var adPA = _generalDB.GetExpGeneralPMA(_accountID, tempAccountID, docID);
            var adPM = _generalDB.GetExpGeneralPM(_accountID, tempAccountID, docID, "");

            foreach (var id in adPA)
            {
                DTIRWebService.CreateEALedgerjournalTable requestExpHeader = new DTIRWebService.CreateEALedgerjournalTable();
                requestExpHeader.CallContext = callContext;

                requestExpHeader._Dataarea = id.DataArea;
                requestExpHeader._Name = id.Name;
                requestExpHeader._EA_DocNo = id.EA_DocNo;
                requestExpHeader._EADocType = id.EADocType;
                requestExpHeader._CostCenter_Writer = id.CostCenter_Writer;
                requestExpHeader._Writer = id.Writer;
                requestExpHeader._TotalRowCount = adPM.Count;

                DTIRWebService.Infolog infologHeader = new DTIRWebService.Infolog();
                DTIRWebService.CreateEALedgerjournalTableResponse responseHeader = new DTIRWebService.CreateEALedgerjournalTableResponse(infologHeader, RESULT);


                try
                {
                    responseHeader = ((DTIRWebService.DT_EA)channel).CreateEALedgerjournalTable(requestExpHeader);
                    if (responseHeader.result.ToUpper().Contains("TRUE") != true)
                    {
                        responseHeader = ((DTIRWebService.DT_EA)channel).CreateEALedgerjournalTable(requestExpHeader);
                    }
                    //Response 실패시 chk = false; 처리할 것
                    // Result
                    //Console.WriteLine("Result : {0}, InfoLog : {1}", response.result, response.Infolog.ToString());

                    //Response 실패시 chk = false; 처리할 것
                    //정상일 경우 True##발생거래처코드(*******)
                    //오류일경우 오류코드
                    //true 가 포함되지 않을 경우 모두 오류로 본다.
                    if (responseHeader.result.ToUpper().Contains("TRUE") != true)
                    {
                        chk = WebServicCreateEALedgerjournalTableMsg(responseHeader.result);
                    }

                }
                catch (Exception e)
                {
                    var chkMessage = e.Message;
                    chk = responseHeader.result;
                }



                foreach (var iexp in adPM)
                {
                    DTIRWebService.CreateEALedgerjournalTrans requestjournal = new DTIRWebService.CreateEALedgerjournalTrans();
                    requestjournal.CallContext = callContext;

                    try
                    {
                        requestjournal._Dataarea = iexp.DataArea;
                        requestjournal._EA_DocNo = iexp.EA_DocNo;
                        requestjournal._LineNumber = iexp.LineNumber;
                        requestjournal._TransDate = iexp.TransDate;
                        requestjournal._DocumentDate = iexp.DocumentDate;
                        requestjournal._CurrencyCode = iexp.CurrencyCode;
                        requestjournal._ExchRate = iexp.ExchRate;
                        requestjournal._InvoiceId = iexp.InvoiceId;
                        requestjournal._TaxNumber = iexp.TaxNumber;
                        requestjournal._CardNo = iexp.CardNo;
                        requestjournal._EmployeeId = iexp.EmployeeId;
                        requestjournal._Costcenter = iexp.Costcenter;
                        requestjournal._AccountType = iexp.AccountType;
                        requestjournal._ExpenseType = iexp.ExpenseType;
                        requestjournal._Credit_AccountNum = iexp.Credit_AccountNum;
                        requestjournal._Credit_AmountMST = iexp.Credit_AmountMST;
                        requestjournal._Credit_AmountCur = iexp.Credit_AmountCur;
                        requestjournal._Credit_Txt = iexp.Credit_Txt;
                        requestjournal._Credit_DueDate = iexp.Credit_DueDate;
                        requestjournal._Debit_AccountNum = iexp.Debit_AccountNum;
                        requestjournal._Debit_MainAccount = iexp.Debit_MainAccount;
                        requestjournal._Debit_PostingProfile = iexp.Debit_PostingProfile;
                        requestjournal._Debit_VATAccount = iexp.Debit_VATAccount;
                        requestjournal._Debit_AmountMST = iexp.Debit_AmountMST;
                        requestjournal._Debit_AmountCur = iexp.Devit_AmountCur;
                        requestjournal._Debit_TXT = iexp.Debit_TXT;
                        requestjournal._IsVAT = iexp.IsVAT;
                        requestjournal._VATCategory = iexp.VATCategory;
                        requestjournal._BaseAmountMST = iexp.BaseAmountMST;
                        requestjournal._BaseAmountCur = iexp.BaseAmountCur;
                        requestjournal._VAT_AmountMST = iexp.VAT_AmountMST;
                        requestjournal._VAT_AmountCur = iexp.VAT_AmountCur;
                        requestjournal._VAT_TXT = iexp.VAT_TXT;
                        requestjournal._VAT_MainAccount = iexp.VAT_MainAccount;
                        requestjournal._FinancingCategory = iexp.FinancingCategory;
                    }
                    catch (Exception e)
                    {
                        string chkException = e.Message;
                    }


                    DTIRWebService.Infolog infologjournal = new DTIRWebService.Infolog();
                    DTIRWebService.CreateEALedgerjournalTransResponse responsejournal = new DTIRWebService.CreateEALedgerjournalTransResponse(infologjournal, RESULT);

                    try
                    {
                        responsejournal = ((DTIRWebService.DT_EA)channel).CreateEALedgerjournalTrans(requestjournal);
                        //Response 실패시 chk = false; 처리할 것
                        // Result
                        //Console.WriteLine("Result : {0}, InfoLog : {1}", response.result, response.Infolog.ToString());

                        //Response 실패시 chk = false; 처리할 것
                        //정상일 경우 True##발생거래처코드(*******)
                        //오류일경우 오류코드
                        //true 가 포함되지 않을 경우 모두 오류로 본다.
                        if (responsejournal.result.ToUpper().Contains("TRUE") != true)
                        {
                            chk = WebServicCreateEALedgerjournalTransMsg(responsejournal.result);
                            break;
                        }

                    }
                    catch (Exception e)
                    {
                        var chkMessage = e.Message;
                        chk = responsejournal.result;
                    }
                }


                DTIRWebService.CreateLedgerjournal requestExpSumit = new DTIRWebService.CreateLedgerjournal();
                requestExpSumit.CallContext = callContext;

                requestExpSumit._Dataarea = id.DataArea;
                requestExpSumit._EA_DocNo = id.EA_DocNo;
                requestExpSumit._Approval = "N";
                requestExpSumit._FinalApprovedEmplId = "";

                //_Approval
                //N: 상신 , Y: 승인
                //(N일 경우, 생성된 분개장이 지워짐)
                //D: 반려
                //(최종 승인후 반려시 생성된 분개장이 지워짐, 전기 처리 이후에는 반려 불가)
                //상신시 검증에서는 _Approval = 'N' 처리 후 'D' 한다.

                DTIRWebService.Infolog infologExpSumit = new DTIRWebService.Infolog();
                DTIRWebService.CreateLedgerjournalResponse responseExpSumit = new DTIRWebService.CreateLedgerjournalResponse(infologExpSumit, RESULT);

                try
                {
                    responseExpSumit = ((DTIRWebService.DT_EA)channel).CreateLedgerjournal(requestExpSumit);
                    //Response 실패시 chk = false; 처리할 것
                    // Result
                    //Console.WriteLine("Result : {0}, InfoLog : {1}", response.result, response.Infolog.ToString());

                    //Response 실패시 chk = false; 처리할 것 
                    //정상일 경우 True##발생거래처코드(*******)
                    //오류일경우 오류코드
                    //true 가 포함되지 않을 경우 모두 오류로 본다.
                    if (responseExpSumit.result.ToUpper().Contains("TRUE") != true)
                    {
                        chk = WebServicCreateLedgerjournalMsg(responseExpSumit.result);
                    }

                }
                catch (Exception e)
                {
                    var chkMessage = e.Message;
                    chk = responseExpSumit.result;
                }

            }

            return chk;

        }
        #endregion

        #region 비용 결의서 사전검증 항목 삭제
        private string WebServiceCheckBillDelete(DTIRWebService.CallContext callContext, DTIRWebService.DT_EAClient client, long docID, int tempType)
        {
            String RESULT = "";

            var channel = client.InnerChannel;

            string chk = "success";//validation Return 값    
            //프로시저 호출 docID, tempAccountID
            int tempAccountID = _generalDB.GetExpTempAccountID(_accountID, tempType);
            var adPA = _generalDB.GetExpGeneralPMA(_accountID, tempAccountID, docID);

            foreach (var id in adPA)
            {
                DTIRWebService.CreateLedgerjournal requestExpSumit = new DTIRWebService.CreateLedgerjournal();
                requestExpSumit.CallContext = callContext;

                requestExpSumit._Dataarea = id.DataArea;
                requestExpSumit._EA_DocNo = id.EA_DocNo;
                requestExpSumit._Approval = "N";
                requestExpSumit._FinalApprovedEmplId = "";

                //_Approval
                //N: 상신 , Y: 승인
                //(N일 경우, 생성된 분개장이 지워짐)
                //D: 반려
                //(최종 승인후 반려시 생성된 분개장이 지워짐, 전기 처리 이후에는 반려 불가)
                //상신시 검증에서는 _Approval = 'N' 처리 후 'D' 한다.

                DTIRWebService.Infolog infologExpSumit = new DTIRWebService.Infolog();
                DTIRWebService.CreateLedgerjournalResponse responseExpSumit = new DTIRWebService.CreateLedgerjournalResponse(infologExpSumit, RESULT);

                try
                {
                    responseExpSumit = ((DTIRWebService.DT_EA)channel).CreateLedgerjournal(requestExpSumit);
                    //Response 실패시 chk = false; 처리할 것
                    // Result
                    //Console.WriteLine("Result : {0}, InfoLog : {1}", response.result, response.Infolog.ToString());

                    //Response 실패시 chk = false; 처리할 것 
                    //정상일 경우 True##발생거래처코드(*******)
                    //오류일경우 오류코드
                    //true 가 포함되지 않을 경우 모두 오류로 본다.
                    if (responseExpSumit.result.ToUpper().Contains("TRUE") != true)
                    {
                        chk = WebServicCreateLedgerjournalMsg(responseExpSumit.result);
                    }

                }
                catch (Exception e)
                {
                    var chkMessage = e.Message;
                    chk = responseExpSumit.result;
                }

            }

            return chk;

        }
        #endregion

        #region 비용지출 항목 최종승인
        private string WebServiceMakeBill(DTIRWebService.CallContext callContext, DTIRWebService.DT_EAClient client, long docID)
        {
            String RESULT = "";

            var channel = client.InnerChannel;

            string chk = "success";//validation Return 값
            chk = WebServiceCheckBillDelete(callContext, client, docID, -1);
            chk = "success";

            var docExp = _approvalDB.GetApprovalDocumentByCode(docID);
            var adPA = _generalDB.GetExpGeneralPMA(_accountID, 0, docID);
            var adPM = _generalDB.GetExpGeneralPM(_accountID, 0, docID, "");

            foreach (var id in adPA)
            {
                DTIRWebService.CreateEALedgerjournalTable requestExpHeader = new DTIRWebService.CreateEALedgerjournalTable();
                requestExpHeader.CallContext = callContext;

                requestExpHeader._Dataarea = id.DataArea;
                requestExpHeader._Name = id.Name;
                requestExpHeader._EA_DocNo = id.EA_DocNo;
                requestExpHeader._EADocType = id.EADocType;
                requestExpHeader._CostCenter_Writer = id.CostCenter_Writer;
                requestExpHeader._Writer = id.Writer;
                requestExpHeader._TotalRowCount = adPM.Count;

                DTIRWebService.Infolog infologHeader = new DTIRWebService.Infolog();
                DTIRWebService.CreateEALedgerjournalTableResponse responseHeader = new DTIRWebService.CreateEALedgerjournalTableResponse(infologHeader, RESULT);

                try
                {
                    responseHeader = ((DTIRWebService.DT_EA)channel).CreateEALedgerjournalTable(requestExpHeader);

                    if (responseHeader.result.ToUpper().Contains("TRUE") != true)
                    {
                        responseHeader = ((DTIRWebService.DT_EA)channel).CreateEALedgerjournalTable(requestExpHeader);
                    }
                    //Response 실패시 chk = false; 처리할 것
                    // Result
                    //Console.WriteLine("Result : {0}, InfoLog : {1}", response.result, response.Infolog.ToString());

                    //Response 실패시 chk = false; 처리할 것
                    //정상일 경우 True##발생거래처코드(*******)
                    //오류일경우 오류코드
                    //true 가 포함되지 않을 경우 모두 오류로 본다.
                    if (responseHeader.result.ToUpper().Contains("TRUE") != true)
                    {
                        chk = WebServicCreateEALedgerjournalTableMsg(responseHeader.result);
                    }

                }
                catch (Exception e)
                {
                    var chkMessage = e.Message;
                    chk = responseHeader.result;
                }



                foreach (var iexp in adPM)
                {
                    DTIRWebService.CreateEALedgerjournalTrans requestjournal = new DTIRWebService.CreateEALedgerjournalTrans();
                    requestjournal.CallContext = callContext;

                    try
                    {
                        requestjournal._Dataarea = iexp.DataArea;
                        requestjournal._EA_DocNo = iexp.EA_DocNo;
                        requestjournal._LineNumber = iexp.LineNumber;
                        requestjournal._TransDate = iexp.TransDate;
                        requestjournal._DocumentDate = iexp.DocumentDate;
                        requestjournal._CurrencyCode = iexp.CurrencyCode;
                        requestjournal._ExchRate = iexp.ExchRate;
                        requestjournal._InvoiceId = iexp.InvoiceId;
                        requestjournal._TaxNumber = iexp.TaxNumber;
                        requestjournal._CardNo = iexp.CardNo;
                        requestjournal._EmployeeId = iexp.EmployeeId;
                        requestjournal._Costcenter = iexp.Costcenter;
                        requestjournal._AccountType = iexp.AccountType;
                        requestjournal._ExpenseType = iexp.ExpenseType;
                        requestjournal._Credit_AccountNum = iexp.Credit_AccountNum;
                        requestjournal._Credit_AmountMST = iexp.Credit_AmountMST;
                        requestjournal._Credit_AmountCur = iexp.Credit_AmountCur;
                        requestjournal._Credit_Txt = iexp.Credit_Txt;
                        requestjournal._Credit_DueDate = iexp.Credit_DueDate;
                        requestjournal._Debit_AccountNum = iexp.Debit_AccountNum;
                        requestjournal._Debit_MainAccount = iexp.Debit_MainAccount;
                        requestjournal._Debit_PostingProfile = iexp.Debit_PostingProfile;
                        requestjournal._Debit_VATAccount = iexp.Debit_VATAccount;
                        requestjournal._Debit_AmountMST = iexp.Debit_AmountMST;
                        requestjournal._Debit_AmountCur = iexp.Devit_AmountCur;
                        requestjournal._Debit_TXT = iexp.Debit_TXT;
                        requestjournal._IsVAT = iexp.IsVAT;
                        requestjournal._VATCategory = iexp.VATCategory;
                        requestjournal._BaseAmountMST = iexp.BaseAmountMST;
                        requestjournal._BaseAmountCur = iexp.BaseAmountCur;
                        requestjournal._VAT_AmountMST = iexp.VAT_AmountMST;
                        requestjournal._VAT_AmountCur = iexp.VAT_AmountCur;
                        requestjournal._VAT_TXT = iexp.VAT_TXT;
                        requestjournal._VAT_MainAccount = iexp.VAT_MainAccount;
                        requestjournal._FinancingCategory = iexp.FinancingCategory;
                    }
                    catch (Exception e)
                    {
                        string chkException = e.Message;
                    }


                    DTIRWebService.Infolog infologjournal = new DTIRWebService.Infolog();
                    DTIRWebService.CreateEALedgerjournalTransResponse responsejournal = new DTIRWebService.CreateEALedgerjournalTransResponse(infologjournal, RESULT);

                    try
                    {
                        responsejournal = ((DTIRWebService.DT_EA)channel).CreateEALedgerjournalTrans(requestjournal);
                        //Response 실패시 chk = false; 처리할 것
                        // Result
                        //Console.WriteLine("Result : {0}, InfoLog : {1}", response.result, response.Infolog.ToString());

                        //Response 실패시 chk = false; 처리할 것
                        //정상일 경우 True##발생거래처코드(*******)
                        //오류일경우 오류코드
                        //true 가 포함되지 않을 경우 모두 오류로 본다.
                        if (responsejournal.result.ToUpper().Contains("TRUE") != true)
                        {
                            chk = WebServicCreateEALedgerjournalTransMsg(responsejournal.result);
                            break;
                        }

                    }
                    catch (Exception e)
                    {
                        var chkMessage = e.Message;
                        chk = responsejournal.result;
                    }
                }


                DTIRWebService.CreateLedgerjournal requestExpSumit = new DTIRWebService.CreateLedgerjournal();
                requestExpSumit.CallContext = callContext;

                requestExpSumit._Dataarea = id.DataArea;
                requestExpSumit._EA_DocNo = id.EA_DocNo;




                if (chk == "success")
                {
                    requestExpSumit._Approval = "Y";
                    requestExpSumit._FinalApprovedEmplId = docExp.Account.EmpCd;
                }
                else
                {
                    requestExpSumit._Approval = "N";
                    requestExpSumit._FinalApprovedEmplId = "";
                }

                //_Approval
                //N: 상신 , Y: 승인
                //(N일 경우, 생성된 분개장이 지워짐)
                //D: 반려
                //(최종 승인후 반려시 생성된 분개장이 지워짐, 전기 처리 이후에는 반려 불가)
                //상신시 검증에서는 _Approval = 'N' 처리 후 'D' 한다.

                DTIRWebService.Infolog infologExpSumit = new DTIRWebService.Infolog();
                DTIRWebService.CreateLedgerjournalResponse responseExpSumit = new DTIRWebService.CreateLedgerjournalResponse(infologExpSumit, RESULT);

                try
                {
                    responseExpSumit = ((DTIRWebService.DT_EA)channel).CreateLedgerjournal(requestExpSumit);
                    //Response 실패시 chk = false; 처리할 것
                    // Result
                    //Console.WriteLine("Result : {0}, InfoLog : {1}", response.result, response.Infolog.ToString());

                    //Response 실패시 chk = false; 처리할 것 
                    //정상일 경우 True##발생거래처코드(*******)
                    //오류일경우 오류코드
                    //true 가 포함되지 않을 경우 모두 오류로 본다.
                    if (responseExpSumit.result.ToUpper().Contains("TRUE") != true)
                    {
                        chk = WebServicCreateLedgerjournalMsg(responseExpSumit.result);
                    }

                }
                catch (Exception e)
                {
                    var chkMessage = e.Message;
                    chk = responseExpSumit.result;
                }

            }

            return chk;

        }
        #endregion

        #region 단계별 검증 항목 삭제
        private string WebServiceDeleteBill(DTIRWebService.CallContext callContext, DTIRWebService.DT_EAClient client, long docID)
        {
            String RESULT = "";

            var channel = client.InnerChannel;

            string chk = "success";//validation Return 값
            var docExp = _approvalDB.GetApprovalDocumentByCode(docID);
            var adPA = _generalDB.GetExpGeneralPMA(_accountID, 0, docID);
            var adPM = _generalDB.GetExpGeneralPM(_accountID, 0, docID, "");

            foreach (var id in adPA)
            {
                DTIRWebService.CreateLedgerjournal requestExpSumit = new DTIRWebService.CreateLedgerjournal();
                requestExpSumit.CallContext = callContext;

                requestExpSumit._Dataarea = id.DataArea;
                requestExpSumit._EA_DocNo = id.EA_DocNo;
                requestExpSumit._Approval = "N";
                requestExpSumit._FinalApprovedEmplId = "";

                //_Approval
                //N: 상신 , Y: 승인
                //(N일 경우, 생성된 분개장이 지워짐)
                //D: 반려
                //(최종 승인후 반려시 생성된 분개장이 지워짐, 전기 처리 이후에는 반려 불가)
                //상신시 검증에서는 _Approval = 'N' 처리 후 'D' 한다.

                DTIRWebService.Infolog infologExpSumit = new DTIRWebService.Infolog();
                DTIRWebService.CreateLedgerjournalResponse responseExpSumit = new DTIRWebService.CreateLedgerjournalResponse(infologExpSumit, RESULT);

                try
                {
                    responseExpSumit = ((DTIRWebService.DT_EA)channel).CreateLedgerjournal(requestExpSumit);
                    //Response 실패시 chk = false; 처리할 것
                    // Result
                    //Console.WriteLine("Result : {0}, InfoLog : {1}", response.result, response.Infolog.ToString());

                    //Response 실패시 chk = false; 처리할 것 
                    //정상일 경우 True##발생거래처코드(*******)
                    //오류일경우 오류코드
                    //true 가 포함되지 않을 경우 모두 오류로 본다.
                    if (responseExpSumit.result.ToUpper().Contains("TRUE") != true)
                    {
                        chk = responseExpSumit.result;
                    }

                }
                catch (Exception e)
                {
                    var chkMessage = e.Message;
                    chk = responseExpSumit.result;
                }

            }

            return chk;

        }
        #endregion

        #region 거래처 정보 등록 사전 검증 오류메세지
        private string WebServiceCheckVendorAndBankAccountMsg(string D365Msg)
        {
            string chk = D365Msg;//validation Return 값

            try
            {
                switch (D365Msg)
                {
                    case "E999":
                        chk = _Language.Get("오류가 없습니다.");
                        break;
                    case "E991":
                        chk = _Language.Get("사업자번호 중복입니다.");
                        break;
                    case "E992":
                        chk = _Language.Get("거래처명 중복입니다.");
                        break;
                    case "E993":
                        chk = _Language.Get("거래처그룹을 확인해주세요");
                        break;
                    case "E994":
                        chk = _Language.Get("IBAN 형식을 확인해주세요");
                        break;
                    case "E995":
                        chk = _Language.Get("거래처코드를 확인해주세요");
                        break;
                    case "E996":
                        chk = _Language.Get("통화를 확인해주세요");
                        break;
                    case "E997":
                        chk = _Language.Get("사업자번호를 확인해주세요");
                        break;
                    case "E998":
                        chk = _Language.Get("사업자번호를 입력해주세요");
                        break;
                    case "E988":
                        chk = _Language.Get("사업자번호를 등록해주세요");
                        break;
                }
            }
            catch (Exception e)
            {
                chk = e.ToString();
            }
            return chk;

        }
        #endregion

        #region 거래처 정보 등록 최종승인 오류메세지
        private string WebServiceCreateVendorMsg(string D365Msg)
        {
            string chk = D365Msg;//validation Return 값

            try
            {
                switch (D365Msg)
                {
                    case "E999":
                        chk = _Language.Get("오류가 없습니다.");
                        break;
                    case "E991":
                        chk = _Language.Get("사업자번호 중복입니다.");
                        break;
                    case "E992":
                        chk = _Language.Get("통화를 확인해주세요");
                        break;
                    case "E993":
                        chk = _Language.Get("은행을 확인해주세요");
                        break;
                    case "E994":
                        chk = _Language.Get("IBAN 형식을 확인해주세요");
                        break;
                    case "E996":
                        chk = _Language.Get("거래처그룹을 확인해주세요");
                        break;
                    case "E989":
                        chk = _Language.Get("거래처코드를 확인해주세요");
                        break;
                    case "E988":
                        chk = _Language.Get("사업자번호를 확인해주세요");
                        break;
                    case "E997":
                        chk = _Language.Get("사업자번호를 확인해주세요");
                        break;
                }
            }
            catch (Exception e)
            {
                chk = e.ToString();
            }
            return chk;

        }
        #endregion

        #region 거래처 정보 등록 은행등록 오류메세지
        private string WebServiceCreateVendorBankAccountMsg(string D365Msg)
        {
            string chk = D365Msg;//validation Return 값

            try
            {
                switch (D365Msg)
                {
                    case "E999":
                        chk = _Language.Get("오류가 없습니다.");
                        break;
                    case "E991":
                        chk = _Language.Get("사업자번호 중복입니다.");
                        break;
                    case "E992":
                        chk = _Language.Get("거래처명 중복입니다.");
                        break;
                    case "E993":
                        chk = _Language.Get("거래처그룹을 확인해주세요");
                        break;
                    case "E994":
                        chk = _Language.Get("IBAN 형식을 확인해주세요");
                        break;
                    case "E995":
                        chk = _Language.Get("거래처코드를 확인해주세요");
                        break;
                    case "E997":
                        chk = _Language.Get("거래처코드를 확인해주세요");
                        break;
                    case "E998":
                        chk = _Language.Get("은행 통화는 변경 불가입니다.");
                        break;
                }
            }
            catch (Exception e)
            {
                chk = e.ToString();
            }
            return chk;

        }
        #endregion

        #region 결의서 헤더 등록 메세지
        private string WebServicCreateEALedgerjournalTableMsg(string D365Msg)
        {
            string chk = D365Msg;//validation Return 값

            try
            {
                switch (D365Msg)
                {
                    case "E100":
                        chk = _Language.Get("지출결의서 헤더 생성 중 오류 발생"); ;
                        break;
                }
            }
            catch (Exception e)
            {
                chk = e.ToString();
            }
            return chk;

        }
        #endregion

        #region 결의서 라인 등록 메세지
        private string WebServicCreateEALedgerjournalTransMsg(string D365Msg)
        {
            string chk = D365Msg;//validation Return 값

            try
            {
                switch (D365Msg)
                {
                    case "E200":
                        chk = _Language.Get("E-Accounting Header정보가 존재하지 않습니다."); ;
                        break;
                    case "E201":
                        chk = _Language.Get("지출결의서 라인 생성시 오류 발생"); ;
                        break;
                }
            }
            catch (Exception e)
            {
                chk = e.ToString();
            }
            return chk;

        }
        #endregion

        #region 결의서 생성 등록 메세지
        private string WebServicCreateLedgerjournalMsg(string D365Msg)
        {
            string chk = D365Msg;//validation Return 값

            try
            {
                switch (D365Msg)
                {
                    case "E301":
                        chk = _Language.Get("ledgerJournalTable 생성시 오류 발생"); ;
                        break;
                    case "E302":
                        chk = _Language.Get("지출결의서 차변 라인 생성시 오류 발생"); ;
                        break;
                    case "E303":
                        chk = _Language.Get("지출결의서 부가세 생성시 오류 발생"); ;
                        break;
                    case "E304":
                        chk = _Language.Get("지출결의서 대변 라인 생성시 오류 발생"); ;
                        break;
                    case "E305":
                        chk = _Language.Get("데이터 검증 오류 발생"); ;
                        break;
                    case "E306":
                        chk = _Language.Get("지출결의서 검증 오류"); ;
                        break;
                    case "E307":
                        chk = _Language.Get("Header의 총 라인 수와,  Line의 총 데이터 수가 불일치"); ;
                        break;
                    case "E308":
                        chk = _Language.Get("지출결의서 라인 Exception 에러 발생"); ;
                        break;
                    case "E309":
                        chk = _Language.Get("승인 상태가 잘못되었습니다."); ;
                        break;
                    case "E310":
                        chk = _Language.Get("이미 분개장이 전기 처리 되어 반려 처리 할 수 없습니다."); ;
                        break;
                    case "ED399":
                        chk = _Language.Get("E-Accounting 에서 넘어온 데이터 삭제시 Exception 에러 발생"); ;
                        break;
                    case "E399":
                        chk = _Language.Get("예기치 못 한 오류"); ;
                        break;
                }
            }
            catch (Exception e)
            {
                chk = e.ToString();

                switch (e.ToString())
                {
                    case "E399":
                        chk = _Language.Get("예기치 못 한 오류"); ;
                        break;
                }
            }
            return chk;

        }
        #endregion

        #region 지급기안서 메세지
        private string WebServicCreateEAPaymentJournalMsg(string D365Msg)
        {
            string chk = D365Msg;//validation Return 값

            try
            {
                switch (D365Msg)
                {
                    case "E001":
                        chk = _Language.Get("법인코드 오류"); ;
                        break;
                    case "E002":
                        chk = _Language.Get("EADoc NO 오류"); ;
                        break;
                    case "E003":
                        chk = _Language.Get("승인상태가 잘못되었습니다."); ;
                        break;
                    case "E004":
                        chk = _Language.Get("데이터가 없습니다."); ;
                        break;
                    case "E005":
                        chk = _Language.Get("이미 상신처리 된 데이터 입니다."); ;
                        break;
                    case "E999":
                        chk = _Language.Get("예기치 못 한 오류"); ;
                        break;
                }
            }
            catch (Exception e)
            {
                chk = e.ToString();

                switch (e.ToString())
                {
                    case "E399":
                        chk = _Language.Get("예기치 못 한 오류"); ;
                        break;
                }
            }
            return chk;

        }
        #endregion

        #region 웹서비스 전송관련 함수들
        private string GetAuthenticationHeader(bool useWebAppAuthentication, int ClientConfigure)
        {

            // AuthenticationHeader ClientConfigure

            // Client Configure 0:Azure or Local VM , 1:TEST , 2:Live
            string activeDirectoryTenant = ClientConfiguration.Default.ActiveDirectoryTenant;
            string activeDirectoryClientAppId = ClientConfiguration.Default.ActiveDirectoryClientAppId;
            string activeDirectoryResource = ClientConfiguration.Default.ActiveDirectoryResource;
            string activeDirectoryClientAppSecret = ClientConfiguration.Default.ActiveDirectoryClientAppSecret;
            string username = ClientConfiguration.Default.UserName;
            string password = ClientConfiguration.Default.UserPassWord;

            // useWebAppAuthentication True 일경우 ClientConfigure 의 값은 무조건 0 이며 AAD 사용
            if (useWebAppAuthentication)
            {
                ClientConfigure = 0;
            }
            switch (ClientConfigure)
            {
                case 1:
                    activeDirectoryTenant = ClientConfiguration.TEST.ActiveDirectoryTenant;
                    activeDirectoryClientAppId = ClientConfiguration.TEST.ActiveDirectoryClientAppId;
                    activeDirectoryResource = ClientConfiguration.TEST.ActiveDirectoryResource;
                    activeDirectoryClientAppSecret = ClientConfiguration.TEST.ActiveDirectoryClientAppSecret;
                    username = ClientConfiguration.TEST.UserName;
                    password = ClientConfiguration.TEST.UserPassWord;
                    break;
                case 2:
                    activeDirectoryTenant = ClientConfiguration.LIVE.ActiveDirectoryTenant;
                    activeDirectoryClientAppId = ClientConfiguration.LIVE.ActiveDirectoryClientAppId;
                    activeDirectoryResource = ClientConfiguration.LIVE.ActiveDirectoryResource;
                    activeDirectoryClientAppSecret = ClientConfiguration.LIVE.ActiveDirectoryClientAppSecret;
                    username = ClientConfiguration.LIVE.UserName;
                    password = ClientConfiguration.LIVE.UserPassWord;
                    break;
                default:
                    break;
            }

            AuthenticationContext authenticationContext = new AuthenticationContext(activeDirectoryTenant, false);
            AuthenticationResult authenticationResult;

            if (useWebAppAuthentication)
            {
                if (string.IsNullOrEmpty(activeDirectoryClientAppSecret))
                {
                    Console.WriteLine("Please fill AAD application secret in ClientConfiguration if you choose authentication by the application.");
                    throw new Exception("Failed OAuth by empty application secret.");
                }

                try
                {
                    // OAuth through application by application id and application secret.
                    var creadential = new ClientCredential(activeDirectoryClientAppId, activeDirectoryClientAppSecret);
                    authenticationResult = authenticationContext.AcquireTokenAsync(activeDirectoryResource, creadential).Result;
                }
                catch (Exception ex)
                {
                    Console.WriteLine(string.Format("Failed to authenticate with AAD by application with exception {0} and the stack trace {1}", ex.ToString(), ex.StackTrace));
                    throw new Exception("Failed to authenticate with AAD by application.");
                }
            }
            else
            {
                // OAuth through username and password.

                if (string.IsNullOrEmpty(password))
                {
                    Console.WriteLine("Please fill user password in ClientConfiguration if you choose authentication by the credential.");
                    throw new Exception("Failed OAuth by empty password.");
                }

                try
                {
                    // Get token object
                    var userCredential = new UserPasswordCredential(username, password); ;
                    authenticationResult = authenticationContext.AcquireTokenAsync(activeDirectoryResource, activeDirectoryClientAppId, userCredential).Result;
                }
                catch (Exception ex)
                {
                    Console.WriteLine(string.Format("Failed to authenticate with AAD or AD by the credential with exception {0} and the stack trace {1}", ex.ToString(), ex.StackTrace));
                    throw new Exception("Failed to authenticate with AAD or AD by the credential.");
                }
            }

            // Create and get JWT token
            return authenticationResult.CreateAuthorizationHeader();
        }

        private string GetSoapServiceUriString(string serviceName, string aosUriString)
        {
            var soapServiceUriStringTemplate = "{0}/soap/services/{1}";
            var soapServiceUriString = string.Format(soapServiceUriStringTemplate, aosUriString.TrimEnd('/'), serviceName);
            return soapServiceUriString;
        }

        private System.ServiceModel.Channels.Binding GetBinding()
        {
            var binding = new System.ServiceModel.BasicHttpBinding(System.ServiceModel.BasicHttpSecurityMode.Transport);

            // Set binding timeout and other configuration settings
            binding.ReaderQuotas.MaxStringContentLength = int.MaxValue;
            binding.ReaderQuotas.MaxArrayLength = int.MaxValue;
            binding.ReaderQuotas.MaxNameTableCharCount = int.MaxValue;

            binding.ReceiveTimeout = TimeSpan.MaxValue;
            binding.SendTimeout = TimeSpan.MaxValue;
            binding.MaxReceivedMessageSize = int.MaxValue;

            var httpsTransportBindingElement = binding.CreateBindingElements().OfType<System.ServiceModel.Channels.HttpsTransportBindingElement>().FirstOrDefault();
            if (httpsTransportBindingElement != null)
            {
                httpsTransportBindingElement.MaxPendingAccepts = 10000; // Largest posible is 100000, otherwise throws
            }

            var httpTransportBindingElement = binding.CreateBindingElements().OfType<System.ServiceModel.Channels.HttpTransportBindingElement>().FirstOrDefault();
            if (httpTransportBindingElement != null)
            {
                httpTransportBindingElement.MaxPendingAccepts = 10000; // Largest posible is 100000, otherwise throws
            }

            return binding;
        }
        #endregion


    }
}