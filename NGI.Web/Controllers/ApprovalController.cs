using ICSharpCode.SharpZipLib.Zip;
using Microsoft.IdentityModel.Clients.ActiveDirectory;
using NGI.Common.Enums;
using NGI.Common.Resources;
using NGI.Core.Models;
using NGI.Core.ViewModels;
using NGI.Core.WebInterfaces;
using NGI.Web.Filters;
using NGI.Web.OutConfig;
using PagedList;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using Wind.Framework.Data;

namespace NGI.Web.Controllers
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
        private readonly IExpCustom9Doc _custom9DocDB;
        private readonly IWebMailManager _webMailManager;
        private string _conDB = ConfigurationManager.ConnectionStrings["GroupwareEntities"].ConnectionString;
        public ApprovalController(IServiceAuth authDB, IApprovalManager approvalManagerDB, IApproval approvalDB, IAccount accountDB, IServiceAudit auditDB, IMessage messageDB, IWebMail mailDB, IWebMailManager webMailManagerDB, IExpPurchase purchaseDB, ICustomApproval customApprovalDB, IExpGeneral generalDB, IExpVendor vendorDB, ITaxBill taxBillDB, IExpTaxBill expTaxBillDB, IExpPrepayment prepaymentDB, IExpSeparation separateDB, IMonthDeadLine deadLineDB, IExpCustom9Doc custom9DocDB, IWebMailManager webMailManager)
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

            _custom9DocDB = custom9DocDB;
            _webMailManager = webMailManager;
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
        public ActionResult Index(int? docType, string refno)
        {

            ViewBag.DocType = docType;
            ViewBag.RefNo = refno;
            ViewBag.MenuAuth = CheckAuth("Index");
            var chkCorporation = _approvalDB.CheckExistCorporationByAccountCode(_accountID);


            ViewBag.ChkCorporation = chkCorporation;
            //WebServiceCreateVendor();
            return View();
        }

        [AjaxOnly]
        public ActionResult ApprovalBoxList()
        {
            //내가 결재할 수 있는 모든문서(반려문서 제외)
            var myBoxCount = _approvalDB.GetApprovalMyBoxCount(_accountID);
            //내가 결재할 수 있는 반려문서
            var returnBoxCount = _approvalDB.GetApprovalReturnBoxCount(_accountID);
            //내결재진행중인 문서(내가 작성하고 다른사람이 갖고 있는 문서)
            var approvalIngCount = _approvalDB.GetApprovalIngCount(_accountID);
            //결재진행중인 문서(내가 작성하지않았고 합의/결재/결재완료에 내가 존재하는 문서이고 결재완료되지 않은 문서)
            var approvalIngCount2 = _approvalDB.GetApprovalOtherIngCount(_accountID);
            //임시저장문서 : 내가 작성하고 임시저장중인 문서
            var approvalTempCount = _approvalDB.GetApprovalTempCount(_accountID);
            //참조문서 : 참조로 내가 등록된 문서
            //var approvalRefCount = _approvalDB.GetApprovalRefCount(_accountID);
            //결재완료문서 : 내가 작성하고, 결재가 완료된 문서
            //var approvalEndCount = _approvalDB.GetApprovalEndCount(_accountID);

            ViewBag.MyBoxCount = myBoxCount;
            ViewBag.ApprovalReturnBoxCount = returnBoxCount;
            ViewBag.ApprovalIngCount = approvalIngCount;
            ViewBag.approvalIngCount2 = approvalIngCount2;
            ViewBag.ApprovalTempCount = approvalTempCount;
            //ViewBag.ApprovalRefCount = approvalRefCount;
            //ViewBag.ApprovalEndCount = approvalEndCount;

            return View();
        }

        [AjaxOnly]
        public ActionResult ApprovalDefaultBoxList()
        {
            //D인 경우 자신이 작성한 문서, 결재에 참여한 문서를 보는 함
            var asta = _approvalDB.GetApprovalSecurityTypeAccountByAccountCode(_accountID);
            ViewBag.Asta = asta.ApprovalSecurityType.Name;
            var aabs = _approvalDB.GetApprovalAccountBoxesByAccountCode(_accountID);

            return View(aabs);
        }

        [AjaxOnly]
        public ActionResult ApprovalDepartmentBoxList()
        {
            //부서문서함 : 일반문서 // 보안문서
            var account = _accountDB.GetAccountByCode(_accountID);
            var adb = _approvalDB.GetApprovalDepartmentBoxesByAccountCode(account.DepartmentID);
            return View(adb);
        }

        [AjaxOnly]
        public ActionResult ApprovalCorporationBoxList()
        {
            //법인문서함<<< 다중일수 있음 : 일반문서 // 보안문서
            var acs = _approvalDB.GetApprovalCorporationsByAccountCode(_accountID);
            return View(acs);
        }

        [AjaxOnly]
        public ActionResult ApprovalDocumentBox(string boxType, int boxID, long? docID)
        {
            ViewBag.BoxType = boxType;
            ViewBag.BoxID = boxID;
            ViewBag.DocID = docID;

            var documents = _approvalManagerDB.GetApprovalDocumentTypeUseAll();
            SelectListItem selListItem = new SelectListItem() { Value = "0", Text = _Language.Get("전체") };
            List<SelectListItem> newList = new List<SelectListItem>
            {
                selListItem
            };
            var documentLists = from document in documents
                                select new SelectListItem
                                {
                                    Value = document.ID.ToString(),
                                    Text = document.Name
                                };
            newList.AddRange(documentLists);
            ViewBag.DocumentLists = newList.ToList();

            var corporations = _approvalManagerDB.GetApprovalCorporationList("use");
            SelectListItem selListItemCor = new SelectListItem() { Value = "0", Text = _Language.Get("전체") };
            List<SelectListItem> newListCor = new List<SelectListItem>
            {
                selListItemCor
            };
            var corporationLists = from corporation in corporations
                                   select new SelectListItem
                                   {
                                       Value = corporation.ID.ToString(),
                                       Text = corporation.Name
                                   };
            newListCor.AddRange(corporationLists);
            ViewBag.CorporationLists = newListCor.ToList();

            var depts = _accountDB.GetDepartmentUseAll();
            SelectListItem selListItemDept = new SelectListItem() { Value = "0", Text = _Language.Get("전체") };
            List<SelectListItem> newListDept = new List<SelectListItem>
            {
                selListItemDept
            };

            var deptLists = from dept in depts
                            select new SelectListItem
                            {
                                Value = dept.ID.ToString(),
                                Text = dept.DepartmentName
                                //Selected = dept.ID == vm.DepartmentID ? true : false
                            };
            newListDept.AddRange(deptLists);
            ViewBag.DepartmentList = newListDept.ToList();


            return View();
        }

        [AjaxOnly]
        public ActionResult ApprovalDocumentList(string boxType, int boxID, int? page, int? pageCount, string searchStr, bool detailSearch, string startDateStr, string endDateStr, string accountName, string deptName, string docNo, string sorting, string isSecurity, int approvalDocumentID, int? approvalCorporationID, int? approvalDepartmentID)
        {
            if (boxType == "refference")
            {
                return RedirectToAction("ApprovalDocumentRefferenceList", "Approval", new { boxType, boxID, page, pageCount, searchStr, detailSearch, startDateStr, endDateStr, accountName, deptName, docNo, sorting, isSecurity, approvalDocumentID, approvalCorporationID, approvalDepartmentID });
            }
            else
            {
                ViewBag.BoxType = boxType;
                ViewBag.BoxID = boxID;
                if (page == null || page == 0) { page = 1; }
                ViewBag.page = page;
                if (pageCount == null)
                {
                    pageCount = 10;
                }
                ViewBag.PageCount = pageCount;

                var toDay = DateTime.Now;
                var endDay = Convert.ToDateTime(toDay.AddDays(1).ToShortDateString());
                var startDay = Convert.ToDateTime(toDay.AddMonths(-1).ToShortDateString());

                if (!string.IsNullOrEmpty(startDateStr))
                {
                    startDay = Convert.ToDateTime(startDateStr + " 00:00:01");
                }
                ViewBag.StartDateStr = startDateStr;
                if (!string.IsNullOrEmpty(endDateStr))
                {
                    endDay = Convert.ToDateTime(endDateStr + " 23:59:59");
                }
                ViewBag.EndDateStr = endDateStr;

                var ads = _approvalDB.GetApprovalDocumentsByBoxType(boxType, boxID, _accountID);
                //IsSecurity 체크해서 boxType = 부서,회사 문서함인 경우 보안문서 필터링 리스트 재구성
                var asta = _approvalDB.GetApprovalSecurityTypeAccountByAccountCode(_accountID);
                if (!asta.IsSecurity && (boxType == "partBox" || boxType == "comBox"))
                {
                    ads = ads.Where(m => m.IsSecurity == 0 || (m.IsSecurity == 1 && m.AccountID == _accountID) || (m.IsSecurity == 1 && m.ApprovalLine.Where(p => p.AccountID == _accountID).Any()));
                }

                if (!string.IsNullOrEmpty(searchStr))
                {
                    ads = ads.Where(m => m.Title.Contains(searchStr) || m.TextContent.Contains(searchStr));
                }
                ViewBag.SearchStr = searchStr;

                if (string.IsNullOrEmpty(isSecurity))
                {
                    isSecurity = "all";
                }

                if (isSecurity != "all")
                {
                    switch (isSecurity)
                    {
                        case "0":
                            ads = ads.Where(m => m.IsSecurity == 0);
                            break;
                        case "1":
                            ads = ads.Where(m => m.IsSecurity == 1);
                            break;
                        case "2":
                            ads = ads.Where(m => m.IsSecurity == 2);
                            break;
                    }

                }

                ViewBag.IsSecurity = isSecurity;

                //필터링
                if (approvalDocumentID != 0)
                {
                    ads = ads.Where(m => m.ApprovalDocumentTypeID == approvalDocumentID);
                }
                ViewBag.ApprovalDocumentID = approvalDocumentID;

                //accountName, string docTypeName, string docNo
                if (detailSearch)
                {

                    ads = ads.Where(m => startDay < m.RegDate && m.RegDate < endDay);

                    if (!string.IsNullOrEmpty(accountName))
                    {
                        ads = ads.Where(m => m.Account.AccountName.Contains(accountName));
                    }

                    if (!string.IsNullOrEmpty(deptName))
                    {
                        ads = ads.Where(m => m.Department.DepartmentName.Contains(deptName));
                    }

                    if (!string.IsNullOrEmpty(docNo))
                    {
                        ads = ads.Where(m => m.DocumentNo.Contains(docNo));
                    }
                }
                ViewBag.DetailSearch = detailSearch;
                ViewBag.AccountName = accountName;
                ViewBag.DeptName = deptName;
                ViewBag.DocNo = docNo;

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
                        case "account":
                            if (boxType == "ing")
                            {
                                ads = ads.OrderBy(m => m.ApprovalLine.Where(p => p.IsCurrent).FirstOrDefault().Account.AccountName);
                            }
                            else
                            {
                                ads = ads.OrderBy(m => m.Account.AccountName);
                            }
                            break;
                        case "account_desc":
                            if (boxType == "ing")
                            {
                                ads = ads.OrderByDescending(m => m.ApprovalLine.Where(p => p.IsCurrent).FirstOrDefault().Account.AccountName);
                            }
                            else
                            {
                                ads = ads.OrderByDescending(m => m.Account.AccountName);
                            }
                            break;
                        case "dept":
                            if (boxType == "ing")
                            {
                                ads = ads.OrderBy(m => m.ApprovalLine.Where(p => p.IsCurrent).FirstOrDefault().Account.Department.DepartmentName);
                            }
                            else
                            {
                                ads = ads.OrderBy(m => m.Account.Department.DepartmentName);
                            }
                            break;
                        case "dept_desc":
                            if (boxType == "ing")
                            {
                                ads = ads.OrderByDescending(m => m.ApprovalLine.Where(p => p.IsCurrent).FirstOrDefault().Account.Department.DepartmentName);
                            }
                            else
                            {
                                ads = ads.OrderByDescending(m => m.Account.Department.DepartmentName);
                            }
                            break;
                        case "requestDate":
                            ads = ads.OrderBy(m => m.ApprovalLine.Where(p => p.OrderNo < m.ApprovalLine.Where(g => g.IsCurrent).Select(g => g.OrderNo).FirstOrDefault()).FirstOrDefault().ApprovalLineHistory.OrderByDescending(pp => pp.RegDate).FirstOrDefault().RegDate);
                            break;
                        case "requestDate_desc":
                            ads = ads.OrderByDescending(m => m.ApprovalLine.Where(p => p.OrderNo < m.ApprovalLine.Where(g => g.IsCurrent).Select(g => g.OrderNo).FirstOrDefault()).FirstOrDefault().ApprovalLineHistory.OrderBy(pp => pp.RegDate).FirstOrDefault().RegDate);
                            break;
                        case "appDate":
                            ads = ads.OrderBy(m => m.ApprovalLine.Where(p => p.ApprovalType == 5).FirstOrDefault().ApprovalLineHistory.Where(cc => cc.ApprovalTypeID == 5).FirstOrDefault().RegDate);
                            break;
                        case "appDate_desc":
                            ads = ads.OrderByDescending(m => m.ApprovalLine.Where(p => p.ApprovalType == 5).FirstOrDefault().ApprovalLineHistory.Where(cc => cc.ApprovalTypeID == 5).FirstOrDefault().RegDate);
                            break;
                        default:
                            if (boxType == "temp")
                            {
                                ads = ads.OrderByDescending(m => m.RegDate);
                            }
                            else
                            {
                                ads = ads.OrderByDescending(m => m.ApprovalLine.OrderBy(p => p.OrderNo).FirstOrDefault().ApprovalLineHistory.OrderBy(w => w.RegDate).Select(w => w.RegDate));
                            }
                            break;
                    }
                }
                ViewBag.Sorting = sorting;

                //실체함에 대한 정보구하기
                string boxName = "";
                switch (boxType)
                {
                    case "accountBox":
                        var aab = _approvalDB.GetApprovalAccountBoxByCode(boxID);
                        boxName = aab.Name;
                        break;
                    case "partBox":
                        var adb = _approvalDB.GetApprovalDepartmentBoxByCode(boxID);
                        boxName = adb.Name;
                        break;
                    case "comBox":
                        var apb = _approvalDB.GetApprovalPartDocumentBoxByCode(boxID);
                        boxName = apb.Name;
                        break;
                }
                ViewBag.BoxName = boxName;

                int totalCount = ads.Count();
                ViewBag.totalCount = totalCount;
                int pageSize = (pageCount ?? 10); // (pageCount ?? 10);
                int pageNumber = (page ?? 1);
                int maxPage = (totalCount / pageSize) + (totalCount % pageSize > 0 ? 1 : 0);
                ViewBag.MaxPage = maxPage;

                return View(ads.ToPagedList(pageNumber, pageSize));
            }
        }

        [AjaxOnly]
        #region [ MVC 방식 - 사용안함 ]
        //public ActionResult ApprovalDocumentRefferenceList(string boxType, int boxID, int? page, int? pageCount, string searchStr, bool detailSearch, string startDateStr, string endDateStr, string accountName, string deptName, string docNo, string sorting, string isSecurity, int approvalDocumentID, int? approvalCorporationID, int? approvalDepartmentID)
        //{

        //    //if (boxType == "refference")
        //    //{
        //    //    return RedirectToAction("ApprovalDocumentRefferenceList", "Approval", new { boxType, boxID, page, pageCount, searchStr, detailSearch, startDateStr, endDateStr, accountName, deptName, docNo, sorting, isSecurity, approvalDocumentID, approvalCorporationID, approvalDepartmentID });
        //    //}
        //    //else
        //    //{
        //        ViewBag.BoxType = boxType;
        //        ViewBag.BoxID = boxID;
        //        if (page == null || page == 0) { page = 1; }
        //        ViewBag.page = page;
        //        if (pageCount == null)
        //        {
        //            pageCount = 10;
        //        }
        //        ViewBag.PageCount = pageCount;

        //        var toDay = DateTime.Now;
        //        var endDay = Convert.ToDateTime(toDay.AddDays(1).ToShortDateString());
        //        var startDay = Convert.ToDateTime(toDay.AddMonths(-1).ToShortDateString());

        //        if (!string.IsNullOrEmpty(startDateStr))
        //        {
        //            startDay = Convert.ToDateTime(startDateStr + " 00:00:01");
        //        }
        //        ViewBag.StartDateStr = startDateStr;
        //        if (!string.IsNullOrEmpty(endDateStr))
        //        {
        //            endDay = Convert.ToDateTime(endDateStr + " 23:59:59");
        //        }
        //        ViewBag.EndDateStr = endDateStr;

        //        var ads = _approvalDB.GetApprovalDocumentsByBoxType(boxType, boxID, _accountID);
        //        //IsSecurity 체크해서 boxType = 부서,회사 문서함인 경우 보안문서 필터링 리스트 재구성
        //        var asta = _approvalDB.GetApprovalSecurityTypeAccountByAccountCode(_accountID);
        //        if (!asta.IsSecurity && (boxType == "partBox" || boxType == "comBox"))
        //        {
        //            ads = ads.Where(m => m.IsSecurity == 0 || (m.IsSecurity == 1 && m.AccountID == _accountID) || (m.IsSecurity == 1 && m.ApprovalLine.Where(p => p.AccountID == _accountID).Any()));
        //        }

        //        if (!string.IsNullOrEmpty(searchStr))
        //        {
        //            ads = ads.Where(m => m.Title.Contains(searchStr) || m.TextContent.Contains(searchStr));
        //        }
        //        ViewBag.SearchStr = searchStr;

        //        if (string.IsNullOrEmpty(isSecurity))
        //        {
        //            isSecurity = "all";
        //        }

        //        if (isSecurity != "all")
        //        {
        //            switch (isSecurity)
        //            {
        //                case "0":
        //                    ads = ads.Where(m => m.IsSecurity == 0);
        //                    break;
        //                case "1":
        //                    ads = ads.Where(m => m.IsSecurity == 1);
        //                    break;
        //                case "2":
        //                    ads = ads.Where(m => m.IsSecurity == 2);
        //                    break;
        //            }

        //        }

        //        ViewBag.IsSecurity = isSecurity;

        //        //필터링
        //        if (approvalDocumentID != 0)
        //        {
        //            ads = ads.Where(m => m.ApprovalDocumentTypeID == approvalDocumentID);
        //        }
        //        ViewBag.ApprovalDocumentID = approvalDocumentID;

        //        //accountName, string docTypeName, string docNo
        //        if (detailSearch)
        //        {

        //            ads = ads.Where(m => startDay < m.RegDate && m.RegDate < endDay);

        //            if (!string.IsNullOrEmpty(accountName))
        //            {
        //                ads = ads.Where(m => m.Account.AccountName.Contains(accountName));
        //            }

        //            if (!string.IsNullOrEmpty(deptName))
        //            {
        //                ads = ads.Where(m => m.Department.DepartmentName.Contains(deptName));
        //            }

        //            if (!string.IsNullOrEmpty(docNo))
        //            {
        //                ads = ads.Where(m => m.DocumentNo.Contains(docNo));
        //            }
        //        }
        //        ViewBag.DetailSearch = detailSearch;
        //        ViewBag.AccountName = accountName;
        //        ViewBag.DeptName = deptName;
        //        ViewBag.DocNo = docNo;

        //        if (!string.IsNullOrEmpty(sorting))
        //        {
        //            switch (sorting)
        //            {
        //                case "docNo":
        //                    ads = ads.OrderBy(m => m.DocumentNo);
        //                    break;
        //                case "docNo_desc":
        //                    ads = ads.OrderByDescending(m => m.DocumentNo);
        //                    break;
        //                case "docType":
        //                    ads = ads.OrderBy(m => m.ApprovalDocumentType.Name);
        //                    break;
        //                case "docType_desc":
        //                    ads = ads.OrderByDescending(m => m.ApprovalDocumentType.Name);
        //                    break;
        //                case "title":
        //                    ads = ads.OrderBy(m => m.Title);
        //                    break;
        //                case "title_desc":
        //                    ads = ads.OrderByDescending(m => m.Title);
        //                    break;
        //                case "account":
        //                    if (boxType == "ing")
        //                    {
        //                        ads = ads.OrderBy(m => m.ApprovalLine.Where(p => p.IsCurrent).FirstOrDefault().Account.AccountName);
        //                    }
        //                    else
        //                    {
        //                        ads = ads.OrderBy(m => m.Account.AccountName);
        //                    }
        //                    break;
        //                case "account_desc":
        //                    if (boxType == "ing")
        //                    {
        //                        ads = ads.OrderByDescending(m => m.ApprovalLine.Where(p => p.IsCurrent).FirstOrDefault().Account.AccountName);
        //                    }
        //                    else
        //                    {
        //                        ads = ads.OrderByDescending(m => m.Account.AccountName);
        //                    }
        //                    break;
        //                case "dept":
        //                    if (boxType == "ing")
        //                    {
        //                        ads = ads.OrderBy(m => m.ApprovalLine.Where(p => p.IsCurrent).FirstOrDefault().Account.Department.DepartmentName);
        //                    }
        //                    else
        //                    {
        //                        ads = ads.OrderBy(m => m.Account.Department.DepartmentName);
        //                    }
        //                    break;
        //                case "dept_desc":
        //                    if (boxType == "ing")
        //                    {
        //                        ads = ads.OrderByDescending(m => m.ApprovalLine.Where(p => p.IsCurrent).FirstOrDefault().Account.Department.DepartmentName);
        //                    }
        //                    else
        //                    {
        //                        ads = ads.OrderByDescending(m => m.Account.Department.DepartmentName);
        //                    }
        //                    break;
        //                case "requestDate":
        //                    ads = ads.OrderBy(m => m.ApprovalLine.Where(p => p.OrderNo < m.ApprovalLine.Where(g => g.IsCurrent).Select(g => g.OrderNo).FirstOrDefault()).FirstOrDefault().ApprovalLineHistory.OrderByDescending(pp => pp.RegDate).FirstOrDefault().RegDate);
        //                    break;
        //                case "requestDate_desc":
        //                    ads = ads.OrderByDescending(m => m.ApprovalLine.Where(p => p.OrderNo < m.ApprovalLine.Where(g => g.IsCurrent).Select(g => g.OrderNo).FirstOrDefault()).FirstOrDefault().ApprovalLineHistory.OrderBy(pp => pp.RegDate).FirstOrDefault().RegDate);
        //                    break;
        //                case "appDate":
        //                    ads = ads.OrderBy(m => m.ApprovalLine.Where(p => p.ApprovalType == 5).FirstOrDefault().ApprovalLineHistory.Where(cc => cc.ApprovalTypeID == 5).FirstOrDefault().RegDate);
        //                    break;
        //                case "appDate_desc":
        //                    ads = ads.OrderByDescending(m => m.ApprovalLine.Where(p => p.ApprovalType == 5).FirstOrDefault().ApprovalLineHistory.Where(cc => cc.ApprovalTypeID == 5).FirstOrDefault().RegDate);
        //                    break;
        //                default:
        //                    if (boxType == "temp")
        //                    {
        //                        ads = ads.OrderByDescending(m => m.RegDate);
        //                    }
        //                    else
        //                    {
        //                        ads = ads.OrderByDescending(m => m.ApprovalLine.OrderBy(p => p.OrderNo).FirstOrDefault().ApprovalLineHistory.OrderBy(w => w.RegDate).Select(w => w.RegDate));
        //                    }
        //                    break;
        //            }
        //        }
        //        ViewBag.Sorting = sorting;

        //        //실체함에 대한 정보구하기
        //        string boxName = "";
        //        switch (boxType)
        //        {
        //            case "accountBox":
        //                var aab = _approvalDB.GetApprovalAccountBoxByCode(boxID);
        //                boxName = aab.Name;
        //                break;
        //            case "partBox":
        //                var adb = _approvalDB.GetApprovalDepartmentBoxByCode(boxID);
        //                boxName = adb.Name;
        //                break;
        //            case "comBox":
        //                var apb = _approvalDB.GetApprovalPartDocumentBoxByCode(boxID);
        //                boxName = apb.Name;
        //                break;
        //        }
        //        ViewBag.BoxName = boxName;


        //        var accountIDs = ads.Select(m => m.AccountID).ToList();

        //        var accounts = _accountDB.GetAccountsByCodes(accountIDs);
        //        ViewBag.Accounts = accounts;

        //        int totalCount = ads.Count();
        //        ViewBag.totalCount = totalCount;
        //        int pageSize = (pageCount ?? 10); // (pageCount ?? 10);
        //        int pageNumber = (page ?? 1);
        //        int maxPage = (totalCount / pageSize) + (totalCount % pageSize > 0 ? 1 : 0);
        //        ViewBag.MaxPage = maxPage;

        //        return View(ads.ToPagedList(pageNumber, pageSize));
        //    //}
        //}
        #endregion
        #region [ 원본 ]
        public ActionResult ApprovalDocumentRefferenceList(string boxType, int boxID, int? page, int? pageCount, string searchStr, bool detailSearch, string startDateStr, string endDateStr, string accountName, string deptName, string docNo, string sorting, string isSecurity, int approvalDocumentID, int? approvalCorporationID, int? approvalDepartmentID)
        {

            int pageCall = 0;
            int pageCountCall = 0;
            ViewBag.BoxType = boxType;
            ViewBag.BoxID = boxID;
            if (page == null || page == 0)
            {
                pageCall = 1;
                page = 1;
            }
            else
            {
                pageCall = (int)page;
            }
            ViewBag.page = page;

            if (pageCount == null)
            {
                pageCountCall = 10;
            }
            else
            {
                pageCountCall = (int)pageCount;
            }
            ViewBag.PageCount = pageCount;

            if (!detailSearch)
            {
                //startDateStr = "";
                //endDateStr = "";
                accountName = "";
                deptName = "";
                docNo = "";
            }

            var ads = _approvalDB.GetApprovalDocumentRefferencesByBoxType(pageCall, pageCountCall, searchStr, startDateStr, endDateStr, accountName, deptName, docNo, sorting, isSecurity, approvalDocumentID, _accountID);

            if (approvalCorporationID != null)
            {
                if (approvalCorporationID != 0)
                {
                    int corpID = (int)approvalCorporationID;
                    var corp = _approvalManagerDB.GetApprovalCorporationByCode(corpID);
                    ads = ads.Where(m => m.CorporationName == corp.Name).ToList();
                }
            }
            ViewBag.ApprovalCorporationID = approvalCorporationID;

            if (approvalDepartmentID != null)
            {
                if (approvalDepartmentID != 0)
                {
                    int deptID = (int)approvalDepartmentID;
                    ads = ads.Where(m => m.DepartmentID == deptID).ToList();
                }
            }
            ViewBag.ApprovalDepartmentID = approvalDepartmentID;

            var accountIDs = ads.Select(m => m.AccountID).ToList();

            var accounts = _accountDB.GetAccountsByCodes(accountIDs);
            ViewBag.Accounts = accounts;

            ViewBag.StartDateStr = startDateStr;
            ViewBag.EndDateStr = endDateStr;
            ViewBag.SearchStr = searchStr;
            ViewBag.IsSecurity = isSecurity;
            ViewBag.ApprovalDocumentID = approvalDocumentID;

            ViewBag.DetailSearch = detailSearch;
            ViewBag.AccountName = accountName;
            ViewBag.DeptName = deptName;
            ViewBag.DocNo = docNo;

            ViewBag.Sorting = sorting;
            int totalCount = 0;

            if (ads.Count() > 0)
            {
                totalCount = ads.FirstOrDefault().TotalCount;
            }

            int pageSize = (pageCount ?? 10); // (pageCount ?? 10);
            int pageNumber = (page ?? 1);
            int maxPage = (totalCount / pageSize) + (totalCount % pageSize > 0 ? 1 : 0);
            ViewBag.MaxPage = maxPage;

            return View(ads.ToPagedList(pageNumber, pageSize));
        }
        #endregion

        [AjaxOnly]
        public ActionResult ApprovalAllDocumentBox()
        {
            //문서리스트

            //문서보기 권한: SS , SC, AS , AC, D => S면 모든 부서 표시, A면 자신의 부서만 표시, D도 자신의 부서만 표시
            var asc = _approvalDB.GetApprovalSecurityTypeAccountByAccountCode(_accountID);

            var corporations = _approvalManagerDB.GetApprovalCorporationsByAccountCode(_accountID);
            SelectListItem selListItemCor = new SelectListItem() { Value = "0", Text = _Language.Get("전체") };
            List<SelectListItem> newListCor = new List<SelectListItem>
            {
                selListItemCor
            };
            var corporationLists = from corporation in corporations
                                   select new SelectListItem
                                   {
                                       Value = corporation.ID.ToString(),
                                       Text = corporation.Name
                                   };
            newListCor.AddRange(corporationLists);
            ViewBag.CorporationLists = newListCor.ToList();
            try
            {
                var depts = _accountDB.GetDepartmentUseAll();
                if (asc.ApprovalSecurityType.Name != "S")
                {
                    var account = _accountDB.GetAccountByCode(_accountID);
                    if (account.AccessLevel != -1)
                    {
                        var meDept = account.Department;
                        var dept1s = depts.Where(m => m.ID == account.DepartmentID).ToList();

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
                    }
                }

                SelectListItem selListItemDept = new SelectListItem() { Value = "0", Text = _Language.Get("전체") };
                List<SelectListItem> newListDept = new List<SelectListItem>
            {
                selListItemDept
            };

                var deptLists = from dept in depts
                                select new SelectListItem
                                {
                                    Value = dept.ID.ToString(),
                                    Text = dept.DepartmentName
                                    //Selected = dept.ID == vm.DepartmentID ? true : false
                                };
                newListDept.AddRange(deptLists);
                ViewBag.DepartmentList = newListDept.ToList();

                var documents = _approvalManagerDB.GetApprovalDocumentTypeUseAll();
                SelectListItem selListItem = new SelectListItem() { Value = "0", Text = _Language.Get("전체") };
                List<SelectListItem> newList = new List<SelectListItem>
            {
                selListItem
            };
                var documentLists = from document in documents
                                    select new SelectListItem
                                    {
                                        Value = document.ID.ToString(),
                                        Text = document.Name
                                    };
                newList.AddRange(documentLists);
                ViewBag.DocumentLists = newList.ToList();
            }catch
            {
                
                try
                {
                    StringBuilder strSQL = new StringBuilder(1024);
                    strSQL.Clear();
                    strSQL.Append("UPDATE ExpSfAgentSyncLog ");
                    
                     strSQL.Append("   SET SF =  CONVERT(NVARCHAR,DateAdd(D,-1,GetDate()),23) + ' ' +'00:50' ");
                    


                    SqlHelper.ExecuteNonQuery(_conDB, CommandType.Text, strSQL.ToString());

                }
                catch
                {

                }
                string returnJSFuncion = "";
                returnJSFuncion = "alert('잠시 후에 다시 이용해 주세요.');";
                return JavaScript(returnJSFuncion);
            }
            return View();
        }

        [AjaxOnly]
        public ActionResult ApprovalAllDocumentList(int? page, int? pageCount, int approvalAllCorporationID, int approvalAllDepartmentID, int approvalAllDocumentID, string searchStr, string startDateStr, string endDateStr, string sorting, string isSecurity)
        {
            if (page == null || page == 0) { page = 1; }
            ViewBag.page = page;
            if (pageCount == null)
            {
                pageCount = 10;
            }
            ViewBag.PageCount = pageCount;

            ViewBag.ApprovalAllCorporationID = approvalAllCorporationID;
            ViewBag.ApprovalAllDepartmentID = approvalAllDepartmentID;
            ViewBag.ApprovalAllDocumentID = approvalAllDocumentID;

            var toDay = DateTime.Now;
            var endDay = Convert.ToDateTime(toDay.AddDays(1).ToShortDateString());
            var startDay = Convert.ToDateTime(toDay.AddMonths(-1).ToShortDateString());

            if (!string.IsNullOrEmpty(startDateStr))
            {
                startDay = Convert.ToDateTime(startDateStr + " 00:00:01");
            }
            ViewBag.StartDateStr = startDateStr;
            if (!string.IsNullOrEmpty(endDateStr))
            {
                endDay = Convert.ToDateTime(endDateStr + " 23:59:59");
            }
            ViewBag.EndDateStr = endDateStr;

            //문서보기 권한: SS , SC, AS , AC, D => S면 모든 부서 표시, A면 자신의 부서만 표시, D도 자신의 부서만 표시
            var asc = _approvalDB.GetApprovalSecurityTypeAccountByAccountCode(_accountID);

            var ads = _approvalDB.GetApprovalDocumentsAll();
            ads = ads.Where(m => startDay < m.RegDate && m.RegDate < endDay);

            if (asc.ApprovalSecurityType.Name != "S")
            {
                var account = _accountDB.GetAccountByCode(_accountID);
                if (account.AccessLevel != -1)
                {

                    var meDept = account.Department;
                    var depts = _accountDB.GetDepartmentUseAll();

                    var dept1s = depts.Where(m => m.ID == -1).ToList();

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
                            ads = ads.Where(m => m.ApprovalLine.Where(p => p.AccountID == _accountID).Any());
                            break;
                    }
                }
            }

            if (approvalAllCorporationID != 0)
            {
                ads = ads.Where(m => m.CorporationID == approvalAllCorporationID);
            }

            if (approvalAllDepartmentID != 0)
            {
                ads = ads.Where(m => m.DepartmentID == approvalAllDepartmentID);
            }

            if (approvalAllDocumentID != 0)
            {
                ads = ads.Where(m => m.ApprovalDocumentTypeID == approvalAllDocumentID);
            }

            if (!string.IsNullOrEmpty(searchStr))
            {
                ads = ads.Where(m => m.Title.Contains(searchStr) || m.TextContent.Contains(searchStr) || m.Account.AccountName.Contains(searchStr) || m.DocumentNo.Contains(searchStr));
            }
            ViewBag.SearchStr = searchStr;


            if (string.IsNullOrEmpty(isSecurity))
            {
                isSecurity = "all";
            }
            switch (isSecurity)
            {
                case "all":
                    ads = ads.Where(m => m.IsSecurity == 0 || m.IsSecurity == 1 || (m.IsSecurity == 2 && m.ApprovalLine.Where(p => p.AccountID == _accountID).Any()));
                    break;
                case "0":
                    ads = ads.Where(m => m.IsSecurity == 0);
                    break;
                case "1":
                    ads = ads.Where(m => m.IsSecurity == 1);
                    break;
                case "2":
                    ads = ads.Where(m => m.IsSecurity == 2 && m.ApprovalLine.Where(p => p.AccountID == _accountID).Any());
                    break;
            }
            ViewBag.IsSecurity = isSecurity;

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
                    case "account":
                        ads = ads.OrderBy(m => m.Account.AccountName);
                        break;
                    case "account_desc":
                        ads = ads.OrderByDescending(m => m.Account.AccountName);
                        break;
                    default:
                        ads = ads.OrderByDescending(m => m.ApprovalLine.OrderBy(p => p.OrderNo).FirstOrDefault().ApprovalLineHistory.OrderBy(w => w.RegDate).Select(w => w.RegDate));
                        break;
                }
            }
            ViewBag.Sorting = sorting;

            int totalCount = ads.Count();
            ViewBag.totalCount = totalCount;
            int pageSize = (pageCount ?? 10); // (pageCount ?? 10);
            int pageNumber = (page ?? 1);
            int maxPage = (totalCount / pageSize) + (totalCount % pageSize > 0 ? 1 : 0);
            ViewBag.MaxPage = maxPage;

            return View(ads.ToPagedList(pageNumber, pageSize));
        }

        #region 전자결재현황
        [AjaxOnly]
        public ActionResult ApprovalDashBoard()
        {
            return View();
        }

        [AjaxOnly]
        public ActionResult ApprovalDashBoardMain()
        {
            //내가 결재할 수 있는 모든문서(반려문서 제외)
            var myBoxCount = _approvalDB.GetApprovalMyBoxCount(_accountID);
            //내가 결재할 수 있는 반려문서
            var returnBoxCount = _approvalDB.GetApprovalReturnBoxCount(_accountID);
            //내결재진행중인 문서(내가 작성하고 다른사람이 갖고 있는 문서)
            var approvalIngCount = _approvalDB.GetApprovalIngCount(_accountID);
            ViewBag.MyBoxCount = myBoxCount;
            ViewBag.ApprovalReturnBoxCount = returnBoxCount;
            ViewBag.ApprovalIngCount = approvalIngCount;

            return View();
        }

        [AjaxOnly]
        public ActionResult DashBoardMyBox(int? page, string sorting)
        {
            if (page == null || page == 0) { page = 1; }
            ViewBag.page = page;

            var ads = _approvalDB.GetApprovalDocumentsByBoxType("myBox", 0, _accountID);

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
                    case "account":
                        ads = ads.OrderBy(m => m.Account.AccountName);
                        break;
                    case "account_desc":
                        ads = ads.OrderByDescending(m => m.Account.AccountName);
                        break;
                    case "dept":
                        ads = ads.OrderBy(m => m.Account.Department.DepartmentName);
                        break;
                    case "dept_desc":
                        ads = ads.OrderByDescending(m => m.Account.Department.DepartmentName);
                        break;
                    default:
                        ads = ads.OrderByDescending(m => m.ApprovalLine.OrderBy(p => p.OrderNo).FirstOrDefault().ApprovalLineHistory.OrderBy(w => w.RegDate).Select(w => w.RegDate));
                        break;
                }
            }
            ViewBag.Sorting = sorting;

            int totalCount = ads.Count();
            ViewBag.totalCount = totalCount;
            int pageSize = 4; // (pageCount ?? 10);
            int pageNumber = (page ?? 1);
            int maxPage = (totalCount / pageSize) + (totalCount % pageSize > 0 ? 1 : 0);
            ViewBag.MaxPage = maxPage;

            return View(ads.ToPagedList(pageNumber, pageSize));
        }
        [AjaxOnly]
        public ActionResult DashBoardIngBox(int? page, string sorting)
        {
            if (page == null || page == 0) { page = 1; }
            ViewBag.page = page;

            var ads = _approvalDB.GetApprovalDocumentsByBoxType("ing", 0, _accountID);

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
                    case "account":
                        ads = ads.OrderBy(m => m.Account.AccountName);
                        break;
                    case "account_desc":
                        ads = ads.OrderByDescending(m => m.Account.AccountName);
                        break;
                    case "dept":
                        ads = ads.OrderBy(m => m.Account.Department.DepartmentName);
                        break;
                    case "dept_desc":
                        ads = ads.OrderByDescending(m => m.Account.Department.DepartmentName);
                        break;
                    default:
                        ads = ads.OrderByDescending(m => m.ApprovalLine.OrderBy(p => p.OrderNo).FirstOrDefault().ApprovalLineHistory.OrderBy(w => w.RegDate).Select(w => w.RegDate));
                        break;
                }
            }
            ViewBag.Sorting = sorting;

            int totalCount = ads.Count();
            ViewBag.totalCount = totalCount;
            int pageSize = 4; // (pageCount ?? 10);
            int pageNumber = (page ?? 1);
            int maxPage = (totalCount / pageSize) + (totalCount % pageSize > 0 ? 1 : 0);
            ViewBag.MaxPage = maxPage;

            return View(ads.ToPagedList(pageNumber, pageSize));
        }
        [AjaxOnly]
        public ActionResult DashBoardReturnBox(int? page, string sorting)
        {
            if (page == null || page == 0) { page = 1; }
            ViewBag.page = page;

            var ads = _approvalDB.GetApprovalDocumentsByBoxType("return", 0, _accountID);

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
                    case "account":
                        ads = ads.OrderBy(m => m.Account.AccountName);
                        break;
                    case "account_desc":
                        ads = ads.OrderByDescending(m => m.Account.AccountName);
                        break;
                    case "dept":
                        ads = ads.OrderBy(m => m.Account.Department.DepartmentName);
                        break;
                    case "dept_desc":
                        ads = ads.OrderByDescending(m => m.Account.Department.DepartmentName);
                        break;
                    default:
                        ads = ads.OrderByDescending(m => m.ApprovalLine.OrderBy(p => p.OrderNo).FirstOrDefault().ApprovalLineHistory.OrderBy(w => w.RegDate).Select(w => w.RegDate));
                        break;
                }
            }
            ViewBag.Sorting = sorting;

            int totalCount = ads.Count();
            ViewBag.totalCount = totalCount;
            int pageSize = 4; // (pageCount ?? 10);
            int pageNumber = (page ?? 1);
            int maxPage = (totalCount / pageSize) + (totalCount % pageSize > 0 ? 1 : 0);
            ViewBag.MaxPage = maxPage;

            return View(ads.ToPagedList(pageNumber, pageSize));
        }
        [AjaxOnly]
        public ActionResult DashBoardEndBox(int? page, string sorting)
        {
            if (page == null || page == 0) { page = 1; }
            ViewBag.page = page;

            var ads = _approvalDB.GetApprovalDocumentsByBoxType("end", 0, _accountID);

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
                    case "account":
                        ads = ads.OrderBy(m => m.Account.AccountName);
                        break;
                    case "account_desc":
                        ads = ads.OrderByDescending(m => m.Account.AccountName);
                        break;
                    case "dept":
                        ads = ads.OrderBy(m => m.Account.Department.DepartmentName);
                        break;
                    case "dept_desc":
                        ads = ads.OrderByDescending(m => m.Account.Department.DepartmentName);
                        break;
                    default:
                        ads = ads.OrderByDescending(m => m.ApprovalLine.OrderBy(p => p.OrderNo).FirstOrDefault().ApprovalLineHistory.OrderBy(w => w.RegDate).Select(w => w.RegDate));
                        break;
                }
            }
            ViewBag.Sorting = sorting;

            int totalCount = ads.Count();
            ViewBag.totalCount = totalCount;
            int pageSize = 4; // (pageCount ?? 10);
            int pageNumber = (page ?? 1);
            int maxPage = (totalCount / pageSize) + (totalCount % pageSize > 0 ? 1 : 0);
            ViewBag.MaxPage = maxPage;

            return View(ads.ToPagedList(pageNumber, pageSize));
        }



        [AjaxOnly]
        public ActionResult ApprovalExpMain()
        {
            var cardCount = _generalDB.GetExpCardApvListCountByAccountCode(_accountID);
            ViewBag.CardCount = cardCount;
            var billCount = _taxBillDB.GetExpTaxListCount();
            ViewBag.BillCount = billCount;
            return View();
        }

        [AjaxOnly]
        public ActionResult ApprovalExpCardStatus(int? page, string sorting)
        {
            if (page == null || page == 0) { page = 1; }
            ViewBag.page = page;

            var cards = _generalDB.GetExpCardApvListsByAccountCode(_accountID);

            if (!string.IsNullOrEmpty(sorting))
            {
                switch (sorting)
                {
                    case "cardNo":
                        cards = cards.OrderBy(m => m.Cardno);
                        break;
                    case "cardNo_desc":
                        cards = cards.OrderByDescending(m => m.Cardno);
                        break;
                    case "appDate":
                        cards = cards.OrderBy(m => m.AppDate);
                        break;
                    case "appDate_desc":
                        cards = cards.OrderByDescending(m => m.AppDate);
                        break;
                    case "comName":
                        cards = cards.OrderBy(m => m.Mestnm);
                        break;
                    case "comName_desc":
                        cards = cards.OrderByDescending(m => m.Mestnm);
                        break;
                    case "suply":
                        cards = cards.OrderBy(m => m.Splyamt);
                        break;
                    case "suply_desc":
                        cards = cards.OrderByDescending(m => m.Splyamt);
                        break;
                    case "amo":
                        cards = cards.OrderBy(m => m.Purchtot);
                        break;
                    case "amo_desc":
                        cards = cards.OrderByDescending(m => m.Purchtot);
                        break;
                    case "status":
                        cards = cards.OrderBy(m => m.ApvStatus);
                        break;
                    case "status_desc":
                        cards = cards.OrderByDescending(m => m.ApvStatus);
                        break;
                    default:
                        cards = cards.OrderBy(m => m.ID);
                        break;
                }
            }
            ViewBag.Sorting = sorting;

            int totalCount = cards.Count();
            ViewBag.totalCount = totalCount;
            int pageSize = 4; // (pageCount ?? 10);
            int pageNumber = (page ?? 1);
            int maxPage = (totalCount / pageSize) + (totalCount % pageSize > 0 ? 1 : 0);
            ViewBag.MaxPage = maxPage;

            return View(cards.ToPagedList(pageNumber, pageSize));
        }

        [AjaxOnly]
        public ActionResult ApprovalExpBillStatus(int? page, string sorting)
        {
            if (page == null || page == 0) { page = 1; }
            ViewBag.page = page;

            var biils = _taxBillDB.GetExpTaxBills();

            if (!string.IsNullOrEmpty(sorting))
            {
                switch (sorting)
                {
                    case "issueDate":
                        biils = biils.OrderBy(m => m.WriteDateTime);
                        break;
                    case "issueDate_desc":
                        biils = biils.OrderByDescending(m => m.WriteDateTime);
                        break;
                    case "corpNum":
                        biils = biils.OrderBy(m => m.InvoicerCorpNum);
                        break;
                    case "corpNum_desc":
                        biils = biils.OrderByDescending(m => m.InvoicerCorpNum);
                        break;
                    case "comName":
                        biils = biils.OrderBy(m => m.InvoicerCorpName);
                        break;
                    case "comName_desc":
                        biils = biils.OrderByDescending(m => m.InvoicerCorpName);
                        break;
                    case "suply":
                        biils = biils.OrderBy(m => m.SupplyAmt);
                        break;
                    case "suply_desc":
                        biils = biils.OrderByDescending(m => m.SupplyAmt);
                        break;
                    case "amo":
                        biils = biils.OrderBy(m => m.TotalAmt);
                        break;
                    case "amo_desc":
                        biils = biils.OrderByDescending(m => m.TotalAmt);
                        break;
                    case "status":
                        biils = biils.OrderBy(m => m.TaxStatus);
                        break;
                    case "status_desc":
                        biils = biils.OrderByDescending(m => m.TaxStatus);
                        break;
                    default:
                        biils = biils.OrderByDescending(m => m.WriteDateTime);
                        break;
                }
            }
            ViewBag.Sorting = sorting;

            int totalCount = biils.Count();
            ViewBag.totalCount = totalCount;
            int pageSize = 4; // (pageCount ?? 10);
            int pageNumber = (page ?? 1);
            int maxPage = (totalCount / pageSize) + (totalCount % pageSize > 0 ? 1 : 0);
            ViewBag.MaxPage = maxPage;

            return View(biils.ToPagedList(pageNumber, pageSize));
        }

        [AjaxOnly]
        public ActionResult ApprovalExpCardChart()
        {
            var toDay = DateTime.Now;
            List<decimal> AmoList = new List<decimal>();
            List<decimal> UseAmoList = new List<decimal>();
            for (var i = 0; i < 6; i++)
            {
                int chkInt = i * -1;
                var chkDate = toDay.AddMonths(chkInt);
                DateTime startDate = chkDate.AddDays(1 - chkDate.Day);
                DateTime endDate = chkDate.AddMonths(1).AddDays(0 - chkDate.Day);
                startDate = Convert.ToDateTime(startDate.ToShortDateString() + " 00:00:00");
                endDate = Convert.ToDateTime(endDate.ToShortDateString() + " 23:59:59");
                var cardAmo = _generalDB.GetExpCardApvListSumAmo(_accountID, startDate, endDate);
                AmoList.Add(cardAmo);
                var useCardAmo = _generalDB.GetExpCardApvListSumUseAmo(_accountID, startDate, endDate);
                UseAmoList.Add(useCardAmo);
            }

            ViewBag.AmoList = AmoList;
            ViewBag.UseAmoList = UseAmoList;

            return View();
        }
        #endregion


        [AjaxOnly]
        public ActionResult ApprovalDocumentView(long docID, string boxType, string callType)
        {
            //참조자인 경우 참조처리
            _approvalDB.CheckRefferenceAccount(docID, _accountID);

            var doc = _approvalDB.GetApprovalDocumentByCode(docID);
            var alhs = _approvalDB.GetApprovalLineHistoriesByDocumentCode(docID);
            var alhs2 = _approvalDB.GetApprovalLineHistoriesByDocumentCode2(docID);

            ViewBag.Alhs = alhs;
            ViewBag.Alhs2 = alhs2;
            ViewBag.BoxType = boxType;
            ViewBag.CallType = callType;

            //2022-06-17 : 결재라인에 사용중지된 직원이 있는경우 알림처리
            var checkAccounts = _approvalDB.CheckAccountUseNot(docID);
            ViewBag.CheckAccounts = checkAccounts;


            return View(doc);
        }

        [AjaxOnly]
        public ActionResult ApprovalLineFormat(long docID)
        {
            var urlBuilder = new UriBuilder(Request.Url.AbsoluteUri)
            {
                Path = Request.ApplicationPath,
                Query = null,
                Fragment = null
            };
            string url = urlBuilder.ToString();
            ViewBag.URL = url;
            ViewBag.USERID = _accountID;
            var doc = _approvalDB.GetApprovalDocumentByCode(docID);
            ViewBag.ApprovalLineType = doc.ApprovalLineType;
            ViewBag.IsSign = doc.IsSign;
            var als = _approvalDB.GetApprovalLinesByDocumentCode(docID);
            var aps = _approvalDB.GetApprovalParalleLineByDocumentCode(docID);
            ViewBag.ApprovalParalleLine = aps;//.ToArray();
            return View(als);
        }

        #region 전자결재작성: 문서선택, 결재선구성
        [AjaxOnly]
        public ActionResult SelectDocumentType(int? docTypeID, string flag, int?[] appLineAccounts, int?[] approvalTypes, int?[] appLineRefAccounts, string refNo, int? corporationID, int?[] isforces)
        {
            int dtID = 0;
            if (docTypeID != null)
            {
                dtID = (int)docTypeID;
            }
            ViewBag.DocTypeID = dtID;
            ViewBag.Flag = flag;

            ViewBag.AppLineAccounts = appLineAccounts;
            ViewBag.ApprovalTypes = approvalTypes;
            ViewBag.AppLineRefAccounts = appLineRefAccounts;
            ViewBag.AppIsForces = isforces;
            if (corporationID == null)
            {
                corporationID = 0;
            }

            ViewBag.CorporationID = corporationID;
            //모든 Temp Data 초기화
            _customApprovalDB.ResetAllTempTable(_accountID);

            var docTypes = _approvalManagerDB.GetApprovalDocumentTypeUseAll();
            //지급기안서 customType = 9 제외시킨다
            if (string.IsNullOrEmpty(refNo))
            {
                docTypes = docTypes.Where(m => m.CustomType != 9).ToList();
            }

            //커스텀문서를 위해서 개별처리됨
            ViewBag.RefNo = refNo;

            return View(docTypes);
        }

        [AjaxOnly]
        public ActionResult MakeApprovalLine(int docTypeID, int almID, string appLineAccounts, string approvalTypes, string appLineRefAccounts, int corporationID, string appParalleAccounts, string appParalleGroups, string appisForces)
        {
            //나의 결재선 리스트
            var alms = _approvalDB.GetApprovalLineManagementsByAccountID(_accountID);
            var account = _accountDB.GetAccountByCode(_accountID);
            ViewBag.Account = account;

            var corporations = account.ApprovalCorporationAccount.Select(m => m.ApprovalCorporation).OrderBy(m => m.Name).ToList();
            ViewBag.CorporationLists = corporations;

            ViewBag.CorporationID = corporationID;

            //선택된 문서서식의 필수 결재자&참조자를 뷰에 전달
            ViewBag.DocTypeID = docTypeID;
            var docType = _approvalManagerDB.GetApprovalDocumentTypeByCode(docTypeID);
            var customTypeID = 0;
            if (docType != null)
            {
                customTypeID = docType.CustomType;
            }
            ViewBag.CustomTypeID = customTypeID;

            ViewBag.AppLineAccounts = null;
            ViewBag.ApprovalTypes = null;
            ViewBag.AppLineRefAccounts = null;
            ViewBag.AppLineIsForce = null;
            List<int> appLineList = new List<int>();
            List<int> approvalTypeList = new List<int>();
            List<int> appLineRefList = new List<int>();

            List<int> appLineParalleList = new List<int>();
            List<int> appLineParalleGrpIDList = new List<int>();

            List<int> isforce = new List<int>();

            if (!string.IsNullOrEmpty(appLineAccounts))
            {
                var appAccounts = appLineAccounts.Split(',');
                foreach (var i in appAccounts)
                {
                    int j = Convert.ToInt32(i);
                    appLineList.Add(j);
                }
            }

            if (!string.IsNullOrEmpty(approvalTypes))
            {
                var appAccountTypes = approvalTypes.Split(',');
                foreach (var i in appAccountTypes)
                {
                    int j = Convert.ToInt32(i);
                    approvalTypeList.Add(j);
                }
            }

            if (!string.IsNullOrEmpty(appLineRefAccounts))
            {
                var appRefAccounts = appLineRefAccounts.Split(',');
                foreach (var i in appRefAccounts)
                {
                    int j = Convert.ToInt32(i);
                    appLineRefList.Add(j);
                }
            }
            //검토 ID추가
            if (!string.IsNullOrEmpty(appParalleAccounts))
            {
                var appPlAccounts = appParalleAccounts.Split(',');
                foreach (var i in appPlAccounts)
                {
                    int j = Convert.ToInt32(i);
                    appLineParalleList.Add(j);
                }
            }
            //검토 GroupID추가
            if (!string.IsNullOrEmpty(appParalleGroups))
            {
                var appPlGroups = appParalleGroups.Split(',');
                foreach (var i in appPlGroups)
                {
                    int j = Convert.ToInt32(i);
                    appLineParalleGrpIDList.Add(j);
                }
            }

            //필수결재여부
            if (!string.IsNullOrEmpty(appisForces))
            {
                var appiFs = appisForces.Split(',');
                foreach (var i in appiFs)
                {
                    int j = Convert.ToInt32(i);
                    isforce.Add(j);
                }
            }

            string notAppLineSetMessage = "";
            List<ApprovalLineSet> chkAls = new List<ApprovalLineSet>();
            if (almID != 0)
            {
                /*필수 결재라인 */
                List<int> ids = new List<int>();

                var afas = _approvalManagerDB.GetApprovalForceAccountsByDocumentTypeCode(docTypeID);
                //voc1117 사업부별 필수 결재라인 구성 corporationID = 사업부ID
                ids = afas.Where(m => m.CorporationID == corporationID).Select(m => m.AccountID).ToList();

                var alm = _approvalDB.GetApprovalLineManagementByCode(almID);
                //배열로 재구성
                //2021-10-18 : 내결재선에서 사용중지된 직원이 존재하는 경우 알림처리하고, 제외처리
                var alss = alm.ApprovalLineSet.Where(m => m.ApprovalType != 1 && m.Account.StateFlag == true && !ids.Contains(m.AccountID)).OrderBy(m => m.OrderNo).ToList();

                var alssRef = alm.ApprovalLineSet.Where(m => m.ApprovalType == 1 && m.Account.StateFlag == true).OrderBy(m => m.Account.Position.OrderNo).ToList();
                appLineList = alss.Select(m => m.AccountID).ToList();
                approvalTypeList = alss.Select(m => m.ApprovalType).ToList();

                foreach (var item in approvalTypeList)
                {
                    isforce.Add(0);
                }

                appLineRefList = alssRef.Select(m => m.AccountID).ToList();
                chkAls = alm.ApprovalLineSet.Where(m => m.Account.StateFlag == false).OrderBy(m => m.Account.Position.OrderNo).ToList();
                if (chkAls.Count() > 0)
                {
                    notAppLineSetMessage = _Language.Get("결재라인에 퇴직/휴직 등의 사유로 사용중지된 결재자/참조자가 있어 자동으로 제거 되었습니다") + " : ";
                    foreach (var item in chkAls)
                    {
                        notAppLineSetMessage = notAppLineSetMessage + " [" + item.Account.AccountName + "]";
                    }
                }
            }

            if (docTypeID != 0)
            {
                var afas = _approvalManagerDB.GetApprovalForceAccountsByDocumentTypeCode(docTypeID);
                //voc1117 사업부별 필수 결재라인 구성 corporationID = 사업부ID
                afas = afas.Where(m => m.CorporationID == corporationID).ToList();
                if (afas.Where(m => m.ApprovalType == 1).Count() > 0)
                {
                    var refs = afas.Where(m => m.ApprovalType == 1 && m.Account.StateFlag == true).Select(m => m.AccountID).ToList();
                    foreach (var item in refs)
                    {
                        var chkD = appLineRefList.Where(m => m == item).Any();
                        if (!chkD && item != _accountID)
                        {
                            appLineRefList.Add(item);
                        }
                    }
                }

                var afas2 = afas.Where(m => (m.ApprovalType != 1) && m.Account.StateFlag == true).OrderBy(m => m.OrderNo).ToList();
                foreach (var item in afas2)
                {
                    var chkD = appLineList.Where(m => m == item.AccountID).Any();
                    if (!chkD && item.AccountID != _accountID)
                    {
                        appLineList.Add(item.AccountID);
                        if (item.ApprovalType == 5)
                        {
                            approvalTypeList.Add(4);
                        }
                        else
                        {
                            approvalTypeList.Add(item.ApprovalType);
                        }
                        isforce.Add(1);
                    }
                }

                var apa = _approvalManagerDB.GetApprovalParallelAccount(docTypeID);
                apa = apa.Where(m => m.CorporationID == corporationID).ToList();
                if (apa.Count() > 0)
                {
                    foreach (var item in apa)
                    {
                        var chkD = appLineList.Where(m => m == item.AccountID).Any();
                        if (!chkD && item.AccountID != _accountID)
                        {
                            appLineParalleList.Add(item.AccountID);
                            appLineParalleGrpIDList.Add(item.GroupID);
                        }
                    }
                }
                var chkAls2 = afas.Where(m => m.Account.StateFlag == false).OrderBy(m => m.Account.Position.OrderNo).ToList();
                if (chkAls2.Count() > 0)
                {
                    if (string.IsNullOrEmpty(notAppLineSetMessage))
                    {
                        notAppLineSetMessage = _Language.Get("결재라인에 퇴직/휴직 등의 사유로 사용중지된 결재자/참조자가 있어 자동으로 제거 되었습니다") + " : ";
                    }
                    var accountIDs = chkAls.Select(m => m.AccountID).ToList();
                    foreach (var item in chkAls2)
                    {
                        if (!accountIDs.Contains(item.AccountID))
                        {
                            notAppLineSetMessage = notAppLineSetMessage + " [" + item.Account.AccountName + "]";
                        }
                    }
                }
            }

            ViewBag.AppLineAccounts = appLineList.ToArray();
            ViewBag.ApprovalTypes = approvalTypeList.ToArray();
            ViewBag.AppLineRefAccounts = appLineRefList.ToArray();
            ViewBag.AppParalleAccounts = appLineParalleList.ToArray();
            ViewBag.AppraralleGroups = appLineParalleGrpIDList.ToArray();
            ViewBag.NotAppLineSetMessage = notAppLineSetMessage;
            ViewBag.AppIsForces = isforce.ToArray();
            return View(alms);
        }

        [AjaxOnly]
        public ActionResult MakeApprovalLineAccount(int docTypeID, int?[] approvalAccountIDs, int?[] approvalTypes, int corporationID, int?[] appParalleAccounts, int?[] appParalleGroupIDs, int?[] isforce)
        {
            //선택된 문서서식이 있는경우 해당 강제 결재/합의/참조를 반영하기위해, 필수자를 구분하기 위해서 리스트 뷰로 전달
            int lastAccountID = 0;
            var afas = _approvalManagerDB.GetApprovalForceAccountsByDocumentTypeCode(docTypeID);
            //voc1117 사업부별 필수 결재라인 구성 corporationID = 사업부ID
            afas = afas.Where(m => m.CorporationID == corporationID).ToList();
            if (docTypeID != 0)
            {

                ViewBag.ApprovalForces = afas.Where(m => m.ApprovalType != 1).OrderBy(m => m.ApprovalType).ThenBy(m => m.ID).ToList();
                lastAccountID = afas.Where(m => m.ApprovalType == 5).Select(m => m.AccountID).FirstOrDefault();
            }
            List<Account> accounts = new List<Account>();

            //List<ApprovalLine> approvalLines = new List<ApprovalLine>();
            
            if (approvalAccountIDs != null && approvalAccountIDs.Length > 0)
            {
                int[] chkIDs = approvalAccountIDs.Cast<int>().ToArray();

                

                List<int> ids = new List<int>(chkIDs);

                var meID = ids.Where(m => m == _accountID).FirstOrDefault();
                // ids.Remove(meID);
                //  -- 필수 결재라인 중간에 결재 추가 방지 시작~~!
                var afas2 = afas.Where(m => m.ApprovalType != 1).OrderBy(o => o.OrderNo).ToList();
                int intar = 0;
                if (lastAccountID == _accountID)
                {
                    lastAccountID = 0;
                }
                if (lastAccountID != 0)
                {
                    if (lastAccountID != ids[ids.Count() - 1])
                    {
                        foreach (var item in afas2)
                        {
                            if (ids.Contains(item.AccountID))
                            {
                                intar = ids.LastIndexOf(item.AccountID);
                                ids.Remove(item.AccountID);
                                for (int i = intar; i < approvalTypes.Length - 1; i++)
                                {
                                    approvalTypes[i] = approvalTypes[i + 1];
                                    isforce[i] = isforce[i + 1];
                                }
                                Array.Resize(ref approvalTypes, approvalTypes.Length - 1);
                                Array.Resize(ref isforce, isforce.Length - 1);

                            }
                            //intar++;

                        }
                        foreach (var item in afas2)
                        {
                            if (item.AccountID != _accountID)
                            {
                                ids.Add(item.AccountID);
                                Array.Resize(ref approvalTypes, approvalTypes.Length + 1);
                                approvalTypes[approvalTypes.Length - 1] = item.ApprovalType;

                                Array.Resize(ref isforce, isforce.Length + 1);
                                isforce[isforce.Length - 1] = 1;
                            }
                        }
                    }
                    ids.Remove(meID);
                }
                else                              //최종결재가 필수가 아닐때..
                {
                    //account를 뒤진다
                    //for (int i = 0; i < ids.Count(); i++)
                    //{
                    //    if (afas2.Where(m => m.AccountID == ids[i]).Any())
                    //    {
                    //        if (afas2.Count() == 1)
                    //        {

                    //            break;
                    //        }
                    //        for (int j = 0; j < afas2.Count(); j++)
                    //        {
                    //            if (!afas2.Where(m => m.AccountID == ids[j + i]).Any())
                    //            {
                    //                int intTempId = ids[j + i];
                    //                int? intTempType = approvalTypes[j + i];
                    //                for (int k = j + i; k < approvalTypes.Length - 1; k++)
                    //                {
                    //                    approvalTypes[k] = approvalTypes[k + 1];
                    //                }
                    //                approvalTypes[approvalTypes.Length - 1] = intTempType;
                    //                ids.Remove(intTempId);
                    //                ids.Add(intTempId);
                    //            }
                    //            if (ids.Count() == i + j + 1)
                    //            { break; }
                    //        }
                    //        break;
                    //    }
                    //}


                    ids.Remove(meID);
                }
                //--필수 결재라인 중간에 결재 추가 방지 종료~~!

                //if(lastAccountID != 0)
                //{
                //    var lastID = ids.Where(m => m == lastAccountID).FirstOrDefault();
                //    ids.Remove(lastID);
                //    ids.Add(lastID);
                //}

                accounts = _accountDB.GetAccountsByCodes2(ids);
               
                
            }

            ViewBag.AppIsForces = isforce;
            ViewBag.ApprovalTypes = approvalTypes;
            ViewBag.AppParalleAccounts = appParalleAccounts;
            ViewBag.AppraralleGroups = appParalleGroupIDs;


            return View(accounts);
        }

        [AjaxOnly]
        public ActionResult MakeApprovalParalleLineAccount(int docTypeID, int?[] approvalParallelAccountIDs, int corporationID, int groupID, int?[] appGroupIDs)
        {
            //선택된 문서서식이 있는경우 해당 강제 결재/합의/참조를 반영하기위해, 필수자를 구분하기 위해서 리스트 뷰로 전달
            //if (docTypeID != 0)
            //{
            //    var afas = _approvalManagerDB.GetApprovalParallelAccount(docTypeID);
            //    //voc1117 사업부별 필수 결재라인 구성 corporationID = 사업부ID
            //    afas = afas.Where(m => m.CorporationID == corporationID).ToList();
            //    ViewBag.ApprovalParallelAccount = afas.Where(m => m.GroupID == groupID).OrderBy(m => m.GroupID).ThenBy(m => m.IsForce).ToList();
            //}

            //List<Account> accounts = new List<Account>();
            //if (approvalParallelAccountIDs != null && approvalParallelAccountIDs.Length > 0)
            //{
            //    int[] chkIDs = approvalParallelAccountIDs.Cast<int>().ToArray();
            //    List<int> ids = new List<int>(chkIDs);

            //    var meID = ids.Where(m => m == _accountID).FirstOrDefault();
            //    ids.Remove(meID);

            //    accounts = _accountDB.GetAccountsByCodes2(ids);
            //}
            List<Account> accounts = new List<Account>();
            if (docTypeID != 0)
            {
                var afas = _approvalManagerDB.GetApprovalParallelAccount(docTypeID);
                ViewBag.ApprovalParallelAccount = afas.Where(m => m.GroupID == groupID && m.ApprovalDocumentTypeID == docTypeID && m.CorporationID == corporationID).OrderBy(m => m.GroupID).ThenBy(m => m.IsForce).ToList();
                if (groupID > 0)
                {
                    ViewBag.selgroupID = groupID;
                }
                if (appGroupIDs != null && appGroupIDs.Length > 0)
                {
                    ViewBag.GroupID = appGroupIDs;
                }
                else
                {
                    ViewBag.GroupID = afas.Where(m => m.GroupID == groupID && m.ApprovalDocumentTypeID == docTypeID && m.CorporationID == corporationID && m.AccountID != _accountID).Select(m => m.GroupID).Cast<int?>().ToArray();
                }
                //voc1117 사업부별 필수 결재라인 구성 corporationID = 사업부ID
                afas = afas.Where(m => m.CorporationID == corporationID && m.GroupID == groupID).ToList();
                if (approvalParallelAccountIDs != null && approvalParallelAccountIDs.Length > 0)
                {
                    int[] chkIDs = approvalParallelAccountIDs.Cast<int>().ToArray();
                    List<int> ids = new List<int>(chkIDs);

                    var meID = ids.Where(m => m == _accountID).FirstOrDefault();
                    ids.Remove(meID);

                    accounts = _accountDB.GetAccountsByCodes2(ids);
                }
                else
                {

                    var meID = afas.Where(m => m.AccountID == _accountID).FirstOrDefault();
                    afas.Remove(meID);

                    accounts = _accountDB.GetAccountsByCodes2(afas.Select(m => m.AccountID).ToList());
                }


            }
            return View(accounts);
        }

        [AjaxOnly]
        public ActionResult ChangeApprovalParalleLineAccountGet(int docTypeID, int applineID, int groupID, int corpID)
        {

            var afas = _approvalDB.GetApprovalParalleLineByDocumentCode(docTypeID).Where(m => m.GroupID == groupID).OrderBy(m => m.GroupID).ToList();

            //     if(afas.Count() > 0)
            //     {
            ViewBag.GroupID = groupID;
            ViewBag.DocID = docTypeID;
            //     }
            //else
            //{
            //    var ad = _approvalDB.GetApprovalDocumentByCode(docTypeID);
            //    var apa = _approvalManagerDB.GetApprovalParallelAccount(ad.ApprovalDocumentTypeID);

            //    var apla = apa.Where(m => m.GroupID == groupID &&  m.CorporationID == corpID).OrderBy(m => m.GroupID).ThenBy(m => m.IsForce).ToList();

            //    foreach(var item in apla)
            //    {
            //        ApprovalParalleLine ap = new ApprovalParalleLine
            //        {
            //            AccountID = item.AccountID,
            //            GroupID = item.GroupID,
            //            IsCurrent = false,
            //            IsAlternative = false,
            //            IsApproval = false,
            //            IsForce = item.IsForce
            //        };
            //        afas.Add(ap);
            //    }

            //    //_db.SaveAudit = saveAudit;
            //    //_db.AccountID = auditAccountID;
            //    //_db.ApprovalLineManagement.Add(alm);
            //    //_db.SaveChanges();


            //    ViewBag.GroupID = groupID;
            //    ViewBag.DocID = docTypeID;

            //}
            return View(afas);
        }

        [AjaxOnly]
        public ActionResult MakeApprovalRefLineAccount(int docTypeID, int?[] appLineRefAccounts, int corporationID)
        {
            //선택된 문서서식이 있는경우 해당 강제 결재/합의/참조를 반영하기위해, 필수자를 구분하기 위해서 리스트 뷰로 전달
            if (docTypeID != 0)
            {
                var afas = _approvalManagerDB.GetApprovalForceAccountsByDocumentTypeCode(docTypeID);
                //voc1117 사업부별 필수 결재라인 구성 corporationID = 사업부ID
                afas = afas.Where(m => m.CorporationID == corporationID).ToList();
                ViewBag.ApprovalForces = afas.Where(m => m.ApprovalType == 1).ToList();
            }
            List<Account> accounts = new List<Account>();
            if (appLineRefAccounts != null && appLineRefAccounts.Length > 0)
            {
                int[] chkIDs = appLineRefAccounts.Cast<int>().ToArray();
                List<int> ids = new List<int>(chkIDs);
                accounts = _accountDB.GetAccountsByCodes2(ids);
            }
            return View(accounts);
        }
        #endregion
        #region 전자결재작성
        [AjaxOnly]
        public ActionResult CreateDocument(int? docTypeID, string flag, string appLineName, int[] appLineAccounts, int[] approvalTypes, int[] appLineRefAccounts, string refNo, int corporationID, string approvalParalleLine, string approvalParalleGroup, int[] isforce)
        {
            if (flag == "save")
            {                
                var accountName = _accountDB.GetAccountByCode(_accountID).AccountName;
                ServiceAudit audit = new ServiceAudit
                {
                    AccountID = _accountID,
                    Name = accountName,
                    WhenDate = DateTime.Now,
                    WhereString = "/Approval/CreateDocument",
                    DirectObject = 33,
                    Act = 3,
                    LogLevel = 2,
                    IPAddress = GetUserIP()
                };
                _auditDB.AddServiceAudit(audit);

                ApprovalLineManagement alm = new ApprovalLineManagement
                {
                    Name = appLineName,
                    AccountID = _accountID
                };

                AddApprovalLineManagement(alm, appLineAccounts, approvalTypes, appLineRefAccounts);
                string join1 = string.Join(",", appLineAccounts);
                string join2 = string.Join(",", approvalTypes);
                string join3 = "";
                if (appLineRefAccounts != null)
                {
                    join3 = string.Join(",", appLineRefAccounts);
                }

                return RedirectToAction("SelectDocumentType", "Approval", new { docTypeID, flag, appLineAccounts = join1, approvalTypes = join2, appLineRefAccounts = join3, corporationID });
            }


            ViewBag.AppLineAccounts = appLineAccounts;
            ViewBag.ApprovalTypes = approvalTypes;
            ViewBag.AppIsForces = isforce;


            ViewBag.RefNo = refNo;//전자결재 커스텀 문서를 전달하기 위해
            //ERP 관련
            //이 인터페이스틑 ERP연동용 입니다 _erpDB
            //검토자 변수저장
            List<int> approvalParalleLineList = new List<int>();
            if (!string.IsNullOrEmpty(approvalParalleLine))
            {
                var approvalParalleLines = approvalParalleLine.Split(',');
                foreach (var i in approvalParalleLines)
                {
                    int j = Convert.ToInt32(i);
                    approvalParalleLineList.Add(j);
                }
            }
            ViewBag.ApprovalParalleLines = approvalParalleLineList.ToArray();

            //appLineRefAccounts // 검토자가 있는지 확인필요..!!
            List<int> appLineRefAccountList = new List<int>();
            if (appLineRefAccounts != null)
            {
                foreach (var i in appLineRefAccounts)
                {
                    int j = Convert.ToInt32(i);
                    if (!appLineAccounts.Contains(j))
                    {
                        if (!approvalParalleLineList.Contains(j))
                        {
                            appLineRefAccountList.Add(j);

                        }
                    }
                }
            }
            ViewBag.AppLineRefAccounts = appLineRefAccountList.ToArray();

            //검토자 그룹저장
            List<int> approvalParalleGroupList = new List<int>();
            if (!string.IsNullOrEmpty(approvalParalleGroup))
            {
                var approvalParalleGroups = approvalParalleGroup.Split(',');
                foreach (var i in approvalParalleGroups)
                {
                    int j = Convert.ToInt32(i);
                    approvalParalleGroupList.Add(j);
                }
            }
            ViewBag.ApprovalParalleGroups = approvalParalleGroupList.ToArray();

            var account = _accountDB.GetAccountByCode(_accountID);
            ViewBag.Account = account;

            int documentTypeID = (int)docTypeID;
            //결재선 타입등
            var docType = _approvalManagerDB.GetApprovalDocumentTypeByCode(documentTypeID);

            //2022-05-26 : 문서별 보안타입 기본값 설정 기능 추가, 수정불가[IsFixed] 체크시 강제
            ViewBag.IsFixed = docType.IsFixed;

            //voc1117 결재라인선택창에서 사업부를 선택하고 진입
            //int firstCorporationID = account.ApprovalCorporationAccount.Where(m => m.AccountID == _accountID).OrderBy(m => m.ApprovalCorporation.Name).Select(m => m.ApprovalCorporationID).FirstOrDefault();
            int firstCorporationID = corporationID;
            ApprovalDocument ad = new ApprovalDocument
            {
                AccountID = _accountID,
                ApprovalDocumentTypeID = documentTypeID,
                DocumentNo = _Language.Get("자동문서 채번"),
                IsSaveTemporary = false,
                IsApprovalEnd = false,
                IsSecurity = docType.SecurityType,//2022-05-26 : 문서별 보안타입 기본값 설정 기능 추가, 수정불가[IsFixed] 체크시 강제
                ApprovalLineType = docType.AppLineType,
                KeepYear = docType.KeepYear,
                IsSign = docType.IsSign,
                DepartmentID = account.DepartmentID,
                CorporationID = firstCorporationID
            };
            ViewBag.DocTypeName = docType.Name;
            ViewBag.DocTypeID = docType.ID;
            ViewBag.CustomType = docType.CustomType;
            //내가 소속한 회사들

            return View(ad);
        }

        private void AddApprovalLineManagement(ApprovalLineManagement alm, int[] appLineAccounts, int[] approvalTypes, int[] appLineRefAccounts)
        {
            int orderNo = 0;
            List<ApprovalLineSet> alss = new List<ApprovalLineSet>();
            for (var i = 0; i < appLineAccounts.Length; i++)
            {

                if (approvalTypes[i] != 6)
                {
                    orderNo++;
                    if (approvalTypes[i] == 1)
                    {//참조는 정렬번호 없음
                        orderNo = 0;
                    }

                    int approvalType = approvalTypes[i];
                    if (approvalType == 4 || approvalType == 5)
                    {
                        if (appLineAccounts.Length == (i + 1))
                        {
                            approvalType = 5;
                        }
                        else
                        {
                            approvalType = 4;
                        }
                    }
                    //if (approvalType != 6)
                    //{
                    ApprovalLineSet als = new ApprovalLineSet
                    {
                        AccountID = appLineAccounts[i],
                        ApprovalType = approvalType,
                        OrderNo = orderNo
                    };

                    alss.Add(als);
                    //}
                }
            }

            if (appLineRefAccounts != null)
            {
                for (var i = 0; i < appLineRefAccounts.Length; i++)
                {
                    ApprovalLineSet als = new ApprovalLineSet
                    {
                        AccountID = appLineRefAccounts[i],
                        ApprovalType = 1,
                        OrderNo = 0
                    };
                    alss.Add(als);
                }
            }

            alm.ApprovalLineSet = alss;
            _approvalDB.AddApprovalLineManagement(alm, true, _accountID);

        }

        [ValidateInput(false)]
        [AjaxOnly]
        [ValidateAntiForgeryToken]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.생성, DirectObject = (int)ServiceDirectObject.전자결재)]
        public ActionResult CreateDocument(ApprovalDocument ad, int[] appLineAccounts, int[] approvalTypes, int[] appLineRefAccounts, long[] approvedDocumentIDs, string Comment, ApprovalCustomVM vm, int[] approvalParalleLines, int[] approvalParalleGroups,int[] isforces)
        {
            //문서채번
            if (ad.IsSaveTemporary)
            {
                ad.DocumentNo = _Language.Get("자동문서채번");
                ad.DocumentNumber = "0000";
            }
            else
            {
                var docNumbers = _approvalDB.GetDocumentNoByDocumentType(ad.ApprovalDocumentTypeID, ad.CorporationID, _accountID);
                ad.DocumentNumber = docNumbers.First();
                ad.DocumentNo = docNumbers.Last();
            }

            if (ModelState.IsValid)
            {
                var toDay = DateTime.Now;
                ad.RegDate = toDay;
                ad.TextContent = Regex.Replace(ad.DocumentContent, @"<[^>]*>", string.Empty);
                ad.TextContent = ad.TextContent.Replace("\n", "");
                ad.TextContent = ad.TextContent.Replace("\r", "");
                ad.TextContent = ad.TextContent.Replace("\t", " ");

                List<ApprovalLine> als = new List<ApprovalLine>();
                for (int i = 0; i < appLineAccounts.Length; i++)
                {
                    ApprovalLine al = new ApprovalLine
                    {
                        AccountID = appLineAccounts[i],
                        OrderNo = (i + 1),
                        ApprovalType = approvalTypes[i],
                        IsCurrent = false,
                        IsAlternative = false,
                        IsApproval = false,
                        IsForce = (isforces[i] == 1?true:false)//_approvalDB.GetIsForceApprovalForceAccount(ad.ApprovalDocumentTypeID, appLineAccounts[i], ad.CorporationID)
                    };

                    //임시저장이 아닌경우 결재처리
                    if (i == 0)
                    {
                        if (string.IsNullOrEmpty(Comment))
                        {
                            Comment = "";
                        }

                        if (!ad.IsSaveTemporary)
                        {
                            al.IsApproval = true;

                            ApprovalLineHistory alh = new ApprovalLineHistory
                            {
                                ApprovalTypeID = 4,
                                RegDate = toDay,
                                Comment = Comment
                            };
                            al.ApprovalLineHistory.Add(alh);
                        }
                        else
                        {
                            al.IsCurrent = true;//임시저장인 경우 본인 소유
                        }
                    }

                    if (i == 1 && !ad.IsSaveTemporary)
                    {
                        al.IsCurrent = true;//두번째 결재자가 문서소유 : 대결자 체크
                        var alternativeAccountID = _approvalDB.GetAlternativeAccountIDByDelegatorID(al.AccountID);
                        if (alternativeAccountID != 0)
                        {
                            al.DelegatorID = alternativeAccountID;
                        }
                    }

                    als.Add(al);
                }

                if (appLineRefAccounts != null && appLineRefAccounts.Length > 0)
                {
                    for (int i = 0; i < appLineRefAccounts.Length; i++)
                    {
                        if (appLineRefAccounts[i] != 0)
                        {
                            ApprovalLine al = new ApprovalLine
                            {
                                AccountID = appLineRefAccounts[i],
                                OrderNo = 0,
                                ApprovalType = 1,
                                IsForce = _approvalDB.GetIsForceApprovalForceAccount(ad.ApprovalDocumentTypeID, appLineRefAccounts[i], ad.CorporationID)
                            };
                            als.Add(al);
                        }
                    }
                }
                ad.ApprovalLine = als;


                //검토저장
                List<ApprovalParalleLine> aps = new List<ApprovalParalleLine>();
                var apls = _approvalManagerDB.GetApprovalParallelAccount(ad.ApprovalDocumentTypeID);
                apls = apls.Where(m => m.CorporationID == ad.CorporationID).ToList();
                if (apls != null)
                {
                    foreach (var item in apls)
                    {
                        ApprovalParalleLine ap = new ApprovalParalleLine
                        {
                            AccountID = item.AccountID,
                            GroupID = item.GroupID,
                            IsCurrent = false,
                            IsAlternative = false,
                            IsApproval = false,

                            IsForce = _approvalDB.GetIsForceApprovalParalleAccount(ad.ApprovalDocumentTypeID, item.GroupID, item.AccountID, ad.CorporationID)
                        };
                        if (als.Where(m => m.IsCurrent && m.AccountID == item.GroupID).Count() > 0)
                        {
                            ap.IsCurrent = true;//다음단계가 검토인 경우 검토 대상자들 
                            var alternativeAccountID = _approvalDB.GetAlternativeAccountIDByDelegatorID(item.AccountID);
                            if (alternativeAccountID != 0)
                            {
                                ap.DelegatorID = alternativeAccountID;
                            }
                        }

                        aps.Add(ap);
                    }
                }

                //if (approvalParalleLines != null && approvalParalleLines.Length > 0)
                //{
                //    for (int i = 0; i < approvalParalleLines.Length; i++)
                //    {

                //        if (approvalParalleLines[i] != 0 && !appLineAccounts.Contains(approvalParalleLines[i]))
                //        {

                //            ApprovalParalleLine ap = new ApprovalParalleLine
                //            {
                //                AccountID = approvalParalleLines[i],
                //                GroupID = approvalParalleGroups[i],
                //                IsCurrent = false,
                //                IsAlternative = false,
                //                IsApproval = false,

                //                IsForce = _approvalDB.GetIsForceApprovalParalleAccount(ad.ApprovalDocumentTypeID, approvalParalleGroups[i], approvalParalleLines[i],ad.CorporationID)
                //            };
                //            if (als.Where(m => m.IsCurrent && m.AccountID == approvalParalleGroups[i]).Count() > 0)
                //            {
                //                ap.IsCurrent = true;//다음단계가 검토인 경우 검토 대상자들 
                //                var alternativeAccountID = _approvalDB.GetAlternativeAccountIDByDelegatorID(approvalParalleLines[i]);
                //                if (alternativeAccountID != 0)
                //                {
                //                    ap.DelegatorID = alternativeAccountID;
                //                }
                //            }                            

                //            aps.Add(ap);
                //        }
                //    }
                //}
                ad.ApprovalParalleLine = aps;

                if (approvedDocumentIDs != null && approvedDocumentIDs.Length > 0)
                {
                    List<ApprovalRefferenceDocument> ards = new List<ApprovalRefferenceDocument>();
                    for (int i = 0; i < approvedDocumentIDs.Length; i++)
                    {
                        ApprovalRefferenceDocument ard = new ApprovalRefferenceDocument
                        {
                            RefferenceID = approvedDocumentIDs[i],
                            RegDate = toDay,
                            AccountID = _accountID
                        };
                        ards.Add(ard);
                    }
                    ad.ApprovalRefferenceDocument = ards;
                }
        
                _approvalDB.AddApprovalDocument(ad, true, _accountID);

                var documentType = _approvalManagerDB.GetApprovalDocumentTypeByCode(ad.ApprovalDocumentTypeID);
                if (documentType.CustomType > 0)
                {

                    SaveCustomDocument(ad.ApprovalDocumentTypeID, ad.ID, vm);

                    if (ad.ApprovalDocumentTypeID == 7)
                    {
                        var auditID = _auditDB.GetMaxIDByAccountCode(_accountID);
                        _auditDB.AuditDirectionChange(auditID, (int)ServiceDirectObject.개인정보);

                        string vendorName = "";
                        string representName = "";
                        StringBuilder strSQL5 = new StringBuilder(1024);
                        string _conDB5 = ConfigurationManager.ConnectionStrings["GroupwareEntities"].ConnectionString;
                        strSQL5.Append("  SELECT  VendorName, RepresentName FROM ExpVendor WHERE ApprovalDocumentID = " + ad.ID);

                        SqlDataReader reader = SqlHelper.ExecuteReader(_conDB5, CommandType.Text, strSQL5.ToString());

                        if (reader.HasRows)
                        {
                            reader.Read();
                            vendorName = reader["VendorName"].ToString();
                            representName = reader["RepresentName"].ToString();

                            string msg = "구매처등록문서 생성 =>" + "회사명 : " + vendorName + " / 대표자 : " + representName;
                            _auditDB.AuditWhereStringChange(auditID, msg);
                        }
                        reader.Close();
                    }

                    string chkCustom9 = "success";
                    if (!ad.IsSaveTemporary && documentType.CustomType == 9)
                    {
                        chkCustom9 = WebServiceCreateVendor(ad.ID, documentType.CustomType, 0, 4, 0);
                        if (chkCustom9 != "success")
                        {
                            _approvalDB.DeleteApprovalDocument(ad.ID, false, _accountID);

                            string returnJSFuncion = "";
                            returnJSFuncion = "errorCustom9Doc('" + chkCustom9 + "');";
                            return JavaScript(returnJSFuncion);
                        }
                    }
                }
                #region [ 검토자체크 ]
                //결재선중 검토라인 결재자에 일반 결재자가 있으면 삭제
                //if (_approvalDB.GetApprovalParalleLineByDocumentCode(ad.ID).Count() > 0)
                //{
                //    var al2 = _approvalDB.GetApprovalLinesByDocumentCode(ad.ID);

                //    var alps = _approvalDB.GetApprovalParalleLineByDocumentCode(ad.ID);

                //    alps = alps.Where(m => al2.Select(p => p.AccountID).Contains(m.AccountID)).ToList();
                //    if (alps.Any())
                //    {
                //        var al3 = alps.FirstOrDefault();
                //        DeleteApprovalParalleLine(al3.ID, ad.ID, ad.CorporationID, al3.GroupID);
                //    }

                //}

                #region [ 검토관련 ]

                StringBuilder strSQL2 = new StringBuilder(1024);

                string _conDB2 = ConfigurationManager.ConnectionStrings["GroupwareEntities"].ConnectionString;

                var isCurrent = ad.ApprovalLine.Where(m => m.IsCurrent && m.ApprovalType == 6).Any() ? 1 : 0;

                if (ad.ApprovalParalleLine.Any())
                {
                    var apl = ad.ApprovalParalleLine.GroupBy(m => m.GroupID).ToList();

                    foreach (var ap in apl)
                    {
                        try
                        {
                            //검토 삭제 후 다시 설정
                            strSQL2.Clear();

                            strSQL2.Append("  DELETE FROM ApprovalParalleLine WHERE ApprovalDocumentID = " + ad.ID);
                            strSQL2.Append("   AND IsApproval = 0 ");
                            strSQL2.Append("   AND GroupID = " + ap.Key);
                            // strSQL2.Append("   AND AccountID != " + _accountID);
                            // strSQL2.Append("   AND AccountID NOT IN (SELECT AccountID FROM ApprovalParallelAccount WHERE ApprovalDocumentTypeID = " + doc.ApprovalDocumentTypeID + " AND GroupID = " + ap.GroupID + " AND CorporationID = " + doc.CorporationID + ")");

                            SqlHelper.ExecuteNonQuery(_conDB2, CommandType.Text, strSQL2.ToString());

                            strSQL2.Clear();

                            strSQL2.Append("  INSERT INTO ApprovalParalleLine(ApprovalDocumentID,GroupID,AccountID,IsCurrent,IsAlternative,IsApproval,DelegatorID,IsNotice,IsForce)");
                            strSQL2.Append("  SELECT " + ad.ID + ", ");
                            strSQL2.Append("         GroupID, ");
                            strSQL2.Append("         AccountID, ");
                            strSQL2.Append("         " + isCurrent + ", ");
                            strSQL2.Append("         0, ");
                            strSQL2.Append("         0, ");
                            strSQL2.Append("         0, ");
                            strSQL2.Append("         0, ");
                            strSQL2.Append("         IsForce ");
                            strSQL2.Append(" FROM ApprovalParallelAccount ");
                            strSQL2.Append(" WHERE ApprovalDocumentTypeID = " + ad.ApprovalDocumentTypeID);
                            strSQL2.Append(" AND CorporationID = " + ad.CorporationID);
                            strSQL2.Append(" AND GroupID = " + ap.Key);
                            strSQL2.Append(" AND AccountID NOT IN (SELECT AccountID FROM ApprovalLine WHERE ApprovalDocumentID = " + ad.ID + ")");
                            strSQL2.Append(" AND AccountID NOT IN (SELECT AccountID FROM ApprovalParalleLine WHERE ApprovalDocumentID = " + ad.ID + " AND GroupID=" + ap.Key + ")");

                            SqlHelper.ExecuteNonQuery(_conDB2, CommandType.Text, strSQL2.ToString());
                        }
                        catch (Exception ex)
                        {
                            Response.Write(ex.Message);
                        }


                    }
                }

                #endregion

                //결재선중 검토라인 결재자가 없으면 삭제
                if (_approvalDB.GetApprovalParalleLineByDocumentCode(ad.ID).Count() == 0)
                {
                    var al2 = _approvalDB.GetApprovalLinesByDocumentCode(ad.ID);
                    if (al2.Where(m => m.ApprovalType == 6).Any())
                    {
                        var al3 = al2.Where(m => m.ApprovalType == 6).FirstOrDefault();
                        DeleteApprovalLine(al3.ID);
                    }
                }
                #endregion

                if (!ad.IsSaveTemporary)
                {
                    SendNoticeApprovalDocument(ad.ID, "");
                }

                string s = "checkFileUploader(" + ad.ID + ");";

                return JavaScript(s);
            }

            ViewBag.AppLineAccounts = appLineAccounts;
            ViewBag.ApprovalTypes = approvalTypes;
            ViewBag.AppLineRefAccounts = appLineRefAccounts;
            ViewBag.ApprovedDocumentIDs = approvedDocumentIDs;
            ViewBag.Comment = Comment;

            var account = _accountDB.GetAccountByCode(_accountID);
            ViewBag.Account = account;
            var docType = _approvalManagerDB.GetApprovalDocumentTypeByCode(ad.ApprovalDocumentTypeID);
            ViewBag.DocTypeName = docType.Name;
            ViewBag.CustomType = docType.CustomType;
            return View(ad);
        }

        private void SaveCustomDocument(int docTypeID, long adID, ApprovalCustomVM vm)
        {
            var docType = _approvalManagerDB.GetApprovalDocumentTypeByCode(docTypeID);
            if (docType.CustomType != 0)
            {
                _customApprovalDB.SaveCustomDocument(_accountID, docType.CustomType, adID, vm);
            }
        }
        //[AjaxOnly]
        //[HttpPost]
        //public string ValidateCustomDoc(int customType, bool? tempType, string etcData)
        //{
        //    string result = "fail";

        //    //임시저장 여부에 대해 처리함.
        //    var chkTemp = false;
        //    if (tempType != null)
        //    {
        //        if ((bool)tempType)
        //        {
        //            chkTemp = true;
        //        }
        //    }

        //    switch (customType)
        //    {
        //        case 1://기성경비(법인,일반)
        //        case 2://기성경비(출장)
        //            var chk1 = 0;
        //            if (customType == 1)
        //            {
        //                chk1 = _generalDB.CheckValidationExpGeneral(_accountID, 0);
        //            }
        //            else
        //            {
        //                chk1 = _generalDB.CheckValidationExpGeneral(_accountID, 1);
        //            }

        //            //공급가, 적요, 비용계정과목, 코스트센터, 금액계산, 레코드1 건이상
        //            switch (chk1)
        //            {
        //                case 0:
        //                    result = "success";
        //                    break;
        //                case 1:
        //                    result = _Language.Get("금액") + _Language.Get("을(를) 입력해주세요");
        //                    break;
        //                case 2:
        //                    result = _Language.Get("적요") + _Language.Get("을(를) 입력해주세요");
        //                    break;
        //                case 3:
        //                    result = _Language.Get("비용계정과목") + _Language.Get("을(를) 입력해주세요");
        //                    break;
        //                case 4:
        //                    result = _Language.Get("코스트센터") + _Language.Get("을(를) 입력해주세요");
        //                    break;
        //                case 5:
        //                    result = _Language.Get("신청액이 카드승인금액과 다릅니다");
        //                    break;
        //                case 6:
        //                    result = _Language.Get("지출내역") + _Language.Get("을(를) 입력해주세요");
        //                    break;
        //                case 7:
        //                    result = _Language.Get("거래처") + _Language.Get("을(를) 입력해주세요");
        //                    break;
        //                case 15:
        //                    result = _Language.Get("면세 적요입니다. 부가세를 확인해주세요");
        //                    break;
        //            }

        //            break;
        //        case 3://구매신청기안서
        //            //품명이 없는 경우 1, 수량이 없는 경우 2, 단가가 없는 경우 3
        //            var chk3 = _purchaseDB.CheckValidationPurchaseRequest(_accountID);
        //            switch (chk3)
        //            {
        //                case 0:
        //                    result = "success";
        //                    break;
        //                case 1:
        //                    result = _Language.Get("품명") + _Language.Get("을(를) 입력해주세요");
        //                    break;
        //                case 2:
        //                    result = _Language.Get("수량") + _Language.Get("을(를) 입력해주세요");
        //                    break;
        //            }
        //            break;
        //        case 4://구매처등록
        //            //사유 1, 회사명 2, 대표자 3, 국내일때 사업자등록번호 국외는 제외 4, 변경-중지인 경우 CustomerID = 0 일수 없다 5
        //            var chk4 = _vendorDB.CheckValidationExpVendor(_accountID);

        //            switch (chk4)
        //            {
        //                case 0:
        //                    result = "success";
        //                    break;
        //                case 1:
        //                    result = _Language.Get("사유") + _Language.Get("를 입력해주세요");
        //                    break;
        //                case 2:
        //                    result = _Language.Get("회사명") + _Language.Get("을 입력해주세요");
        //                    break;
        //                case 3:
        //                    result = _Language.Get("대표자") + _Language.Get("를 입력해주세요");
        //                    break;
        //                case 4:
        //                    result = _Language.Get("사업자등록번호") + _Language.Get("를 입력해주세요");
        //                    break;
        //                case 5:
        //                    result = _Language.Get("공급업체") + _Language.Get("를 입력해주세요");
        //                    break;
        //                case 6:
        //                    result = _Language.Get("은행통화") + _Language.Get("를 입력해주세요");
        //                    break;
        //                case 7:
        //                    result = _Language.Get("은행그룹") + _Language.Get("을 입력해주세요");
        //                    break;
        //                case 8:
        //                    result = _Language.Get("예금주") + _Language.Get("를 입력해주세요");
        //                    break;
        //                case 9:
        //                    result = "Retail Group" + _Language.Get("을 입력해주세요");
        //                    break;
        //                    //스위프트코드는 필수 항목에서 제외함
        //                    //case 9:
        //                    //    result = _Language.Get("Swift Code를 입력하세요");
        //                    //    break;
        //                    //case 10:
        //                    //    result = _Language.Get("유효하지 않은 사업자등록번호 입니다");
        //                    //    break;
        //                    //case 11:
        //                    //    result = _Language.Get("유효하지 않은 IBAN번호 입니다");
        //                    //    break;
        //            }
        //            break;
        //        case 5:
        //            //공급가, 적요, 비용계정과목, 구매처, 발행번호
        //            var chk5 = _taxBillDB.CheckValidationExpTaxBill(_accountID);
        //            switch (chk5)
        //            {
        //                case 0:
        //                    result = "success";
        //                    break;
        //                case 1:
        //                    result = _Language.Get("금액") + _Language.Get("을 입력해주세요");
        //                    break;
        //                case 2:
        //                    result = _Language.Get("적요") + _Language.Get("를 입력해주세요");
        //                    break;
        //                case 3:
        //                    result = _Language.Get("비용계정과목") + _Language.Get("을 입력해주세요");
        //                    break;
        //                case 4:
        //                    result = _Language.Get("구매처") + _Language.Get("를 입력해주세요");
        //                    break;
        //                case 5:
        //                    result = _Language.Get("발행번호") + _Language.Get("를 입력해주세요");
        //                    break;
        //                case 6:
        //                    result = _Language.Get("지출내역") + _Language.Get("을 입력해주세요");
        //                    break;
        //                case 7:
        //                    result = _Language.Get("코스트센터") + _Language.Get("를 입력해주세요");
        //                    break;
        //                case 8:
        //                    result = _Language.Get("회계일자") + _Language.Get("를 입력해주세요");
        //                    break;
        //                case 15:
        //                    result = _Language.Get("면세 적요입니다. 부가세를 확인해주세요");
        //                    break;
        //                case 16:
        //                    result = _Language.Get("지급요청일") + _Language.Get("을 입력해주세요");
        //                    break;
        //            }
        //            break;
        //        case 6:
        //            //적요, 비용계정과목, 코스트센터
        //            var chk6 = _expTaxBillDB.CheckValidationExpETaxBill(_accountID);
        //            switch (chk6)
        //            {
        //                case 0:
        //                    result = "success";
        //                    break;
        //                case 1:
        //                    result = _Language.Get("적요") + _Language.Get("를 입력해주세요");
        //                    break;
        //                case 2:
        //                    result = _Language.Get("비용계정과목") + _Language.Get("을 입력해주세요");
        //                    break;
        //                case 3:
        //                    result = _Language.Get("코스트센터") + _Language.Get("를 입력해주세요");
        //                    break;
        //                case 4:
        //                    result = _Language.Get("지출내역") + _Language.Get("을 입력해주세요");
        //                    break;
        //                case 5:
        //                    result = _Language.Get("금액") + _Language.Get("을 입력해주세요");
        //                    break;
        //                case 15:
        //                    result = _Language.Get("면세 적요입니다. 부가세를 확인해주세요");
        //                    break;
        //            }
        //            break;
        //        case 7:
        //            //적요, 비용계정과목, 코스트센터, 신청사유
        //            var chk7 = _prepaymentDB.CheckValidationExpPrepayment(_accountID);
        //            switch (chk7)
        //            {
        //                case 0:
        //                    result = "success";
        //                    break;
        //                case 1:
        //                    result = _Language.Get("적요") + _Language.Get("를 입력해주세요");
        //                    break;
        //                case 2:
        //                    result = _Language.Get("비용계정과목") + _Language.Get("을 입력해주세요");
        //                    break;
        //                case 3:
        //                    result = _Language.Get("코스트센터") + _Language.Get("를 입력해주세요");
        //                    break;
        //                case 4:
        //                    result = _Language.Get("신청사유") + _Language.Get("를 입력해주세요");
        //                    break;
        //                case 5:
        //                    result = _Language.Get("선급내역") + _Language.Get("을 입력해주세요");
        //                    break;
        //                case 6:
        //                    result = _Language.Get("금액") + _Language.Get("을 입력해주세요");
        //                    break;
        //                case 7:
        //                    result = _Language.Get("지급요청일") + _Language.Get("을 입력해주세요");
        //                    break;
        //            }
        //            break;
        //        case 8:
        //            //분개유형, 적요, 비용계정과목, 업체(동적), 코스트센터(동적), 원화환산금액(차+대변 = 0)
        //            var chk8 = _separateDB.CheckValidationExpSeparation(_accountID);
        //            switch (chk8)
        //            {
        //                case 0:
        //                    result = "success";
        //                    break;
        //                case 1:
        //                    result = _Language.Get("분개유형") + _Language.Get("을 입력해주세요");
        //                    break;
        //                case 2:
        //                    result = _Language.Get("적요") + _Language.Get("를 입력해주세요");
        //                    break;
        //                case 3:
        //                    result = _Language.Get("비용계정과목") + _Language.Get("을 입력해주세요");
        //                    break;
        //                case 4:
        //                    result = _Language.Get("업체") + _Language.Get("를 입력해주세요");
        //                    break;
        //                case 5:
        //                    result = _Language.Get("코스트센터") + _Language.Get("를 입력해주세요");
        //                    break;
        //                case 6:
        //                    result = _Language.Get("차변과 대변의 합은 항상 0이어야 합니다");
        //                    break;
        //                case 7:
        //                    result = _Language.Get("지출내역") + _Language.Get("을 입력해주세요");
        //                    break;
        //                case 8:
        //                    result = _Language.Get("금액") + _Language.Get("을 입력해주세요");
        //                    break;
        //            }
        //            break;
        //        case 9:
        //            var chk9 = _custom9DocDB.CheckValidationExpPaymentReq(etcData, _accountID);
        //            switch (chk9)
        //            {
        //                case 0:
        //                    result = "success";
        //                    break;
        //                case 1:
        //                    result = _Language.Get("에러가 발생하였습니다 문서를 ERP에서 다시 진행하세요");
        //                    break;
        //            }

        //            etcData = "";//D365 연동시 사용하는 파라미터이므로 다시 초기화 시켜야 한다
        //            break;
        //        case 10://선급금정산
        //            var chk10 = _prepaymentDB.CheckValidationExpAdjustment(_accountID);
        //            switch (chk10)
        //            {
        //                case 0:
        //                    result = "success";
        //                    break;
        //                case 1:
        //                    result = _Language.Get("금액") + _Language.Get("을(를) 입력해주세요");
        //                    break;
        //                case 2:
        //                    result = _Language.Get("적요") + _Language.Get("을(를) 입력해주세요");
        //                    break;
        //                case 3:
        //                    result = _Language.Get("비용계정과목") + _Language.Get("을(를) 입력해주세요");
        //                    break;
        //                case 4:
        //                    result = _Language.Get("코스트센터") + _Language.Get("을(를) 입력해주세요");
        //                    break;
        //                case 5:
        //                    result = _Language.Get("거래처") + _Language.Get("을(를) 입력해주세요");
        //                    break;
        //                case 6:
        //                    result = _Language.Get("정산내역") + _Language.Get("을(를) 입력해주세요");
        //                    break;
        //                case 15:
        //                    result = _Language.Get("면세 적요입니다. 부가세를 확인해주세요");
        //                    break;
        //            }

        //            break;
        //        case 20://출장비
        //            var chk20 = _prepaymentDB.CheckValidationExpTraffic(_accountID);
        //            switch (chk20)
        //            {
        //                case 0:
        //                    result = "success";
        //                    break;
        //                case 1:
        //                    result = _Language.Get("신청정보") + _Language.Get("을(를) 입력해주세요");
        //                    break;
        //                case 2:
        //                    result = _Language.Get("출발지") + _Language.Get("을(를) 입력해주세요");
        //                    break;
        //                case 3:
        //                    result = _Language.Get("도착지") + _Language.Get("을(를) 입력해주세요");
        //                    break;
        //                case 4:
        //                    result = _Language.Get("인원을") + _Language.Get("을(를) 선택해주세요");
        //                    break;
        //                case 5:
        //                    result = _Language.Get("목적") + _Language.Get("을(를) 입력해주세요");
        //                    break;
        //                case 6:
        //                    result = _Language.Get("예산내역") + _Language.Get("을(를) 입력해주세요");
        //                    break;
        //                case 7:
        //                    result = _Language.Get("예상비용") + _Language.Get("을(를) 입력해주세요");
        //                    break;
        //                case 8:
        //                    result = _Language.Get("적요") + _Language.Get("을(를) 입력해주세요");
        //                    break;
        //                case 9:
        //                    result = _Language.Get("예상이동거리") + _Language.Get("을(를) 입력해주세요");
        //                    break;
        //            }

        //            break;
        //    }


        //    //경비관련 WebService 정합성 체크, 임시저장인 경우 앞단에서 임시저장에 대한 플래그값 처리후, 이 아래 로직 건너뛰기 해야함
        //    int tempChkType = customType - 1;

        //    if (result == "success" && !chkTemp)
        //    {
        //        if (_serverType != "LOCAL")
        //        {
        //            result = WebServiceCreateVendor(0, customType, tempChkType, 0, 0, etcData);
        //        }
        //    }

        //    return result;
        //}

        [AjaxOnly]
        [HttpPost]
        public string ValidateCustomDoc(int customType, bool? tempType, string etcData, int corpID)
        {
            string result = "fail";

            //임시저장 여부에 대해 처리함.
            var chkTemp = false;
            if (tempType != null)
            {
                if ((bool)tempType)
                {
                    chkTemp = true;
                }
            }

            switch (customType)
            {
                case 1://기성경비(법인,일반)
                case 2://기성경비(출장)
                    var chk1 = 0;
                    if (customType == 1)
                    {
                        chk1 = _generalDB.CheckValidationExpGeneral(_accountID, 0);
                    }
                    else
                    {
                        chk1 = _generalDB.CheckValidationExpGeneral(_accountID, 1);
                    }

                    //공급가, 적요, 비용계정과목, 코스트센터, 금액계산, 레코드1 건이상
                    switch (chk1)
                    {
                        case 0:
                            result = "success";
                            break;
                        case 1:
                            result = _Language.Get("금액") + _Language.Get("을(를) 입력해주세요");
                            break;
                        case 2:
                            result = _Language.Get("적요") + _Language.Get("을(를) 입력해주세요");
                            break;
                        case 3:
                            result = _Language.Get("비용계정과목") + _Language.Get("을(를) 입력해주세요");
                            break;
                        case 4:
                            result = _Language.Get("코스트센터") + _Language.Get("을(를) 입력해주세요");
                            break;
                        case 5:
                            result = _Language.Get("신청액이 카드승인금액과 다릅니다");
                            break;
                        case 6:
                            result = _Language.Get("지출내역") + _Language.Get("을(를) 입력해주세요");
                            break;
                        case 7:
                            result = _Language.Get("거래처") + _Language.Get("을(를) 입력해주세요");
                            break;
                        case 15:
                            result = _Language.Get("면세 적요입니다. 부가세를 확인해주세요");
                            break;
                        case 16:
                            // 2026-12-04 손익범주 선택안내 팝업 적요인데 손익범주를 고르지 않음
                            result = _Language.Get("손익범주") + _Language.Get("을(를) 선택해주세요");
                            break;
                    }

                    break;
                case 3://구매신청기안서
                    //품명이 없는 경우 1, 수량이 없는 경우 2, 단가가 없는 경우 3
                    var chk3 = _purchaseDB.CheckValidationPurchaseRequest(_accountID);
                    switch (chk3)
                    {
                        case 0:
                            result = "success";
                            break;
                        case 1:
                            result = _Language.Get("품명") + _Language.Get("을(를) 입력해주세요");
                            break;
                        case 2:
                            result = _Language.Get("수량") + _Language.Get("을(를) 입력해주세요");
                            break;
                    }
                    break;
                case 4://구매처등록
                    //사유 1, 회사명 2, 대표자 3, 국내일때 사업자등록번호 국외는 제외 4, 변경-중지인 경우 CustomerID = 0 일수 없다 5
                    var chk4 = _vendorDB.CheckValidationExpVendor(_accountID);

                    switch (chk4)
                    {
                        case 0:
                            result = "success";
                            break;
                        case 1:
                            result = _Language.Get("사유") + _Language.Get("를 입력해주세요");
                            break;
                        case 2:
                            result = _Language.Get("회사명") + _Language.Get("을 입력해주세요");
                            break;
                        case 3:
                            result = _Language.Get("대표자") + _Language.Get("를 입력해주세요");
                            break;
                        case 4:
                            result = _Language.Get("사업자등록번호") + _Language.Get("를 입력해주세요");
                            break;
                        case 5:
                            result = _Language.Get("공급업체") + _Language.Get("를 입력해주세요");
                            break;
                        case 6:
                            result = _Language.Get("은행통화") + _Language.Get("를 입력해주세요");
                            break;
                        case 7:
                            result = _Language.Get("은행그룹") + _Language.Get("을 입력해주세요");
                            break;
                        case 8:
                            result = _Language.Get("예금주") + _Language.Get("를 입력해주세요");
                            break;
                        case 9:
                            result = "Retail Group" + _Language.Get("을 입력해주세요");
                            break;
                            //스위프트코드는 필수 항목에서 제외함
                            //case 9:
                            //    result = _Language.Get("Swift Code를 입력하세요");
                            //    break;
                            //case 10:
                            //    result = _Language.Get("유효하지 않은 사업자등록번호 입니다");
                            //    break;
                            //case 11:
                            //    result = _Language.Get("유효하지 않은 IBAN번호 입니다");
                            //    break;
                    }
                    break;
                case 5:
                    //공급가, 적요, 비용계정과목, 구매처, 발행번호
                    var chk5 = _taxBillDB.CheckValidationExpTaxBill(_accountID, corpID);
                    switch (chk5)
                    {
                        case 0:
                            result = "success";
                            break;
                        case 1:
                            result = _Language.Get("금액") + _Language.Get("을 입력해주세요");
                            break;
                        case 2:
                            result = _Language.Get("적요") + _Language.Get("를 입력해주세요");
                            break;
                        case 3:
                            result = _Language.Get("비용계정과목") + _Language.Get("을 입력해주세요");
                            break;
                        case 4:
                            result = _Language.Get("구매처") + _Language.Get("를 입력해주세요");
                            break;
                        case 5:
                            result = _Language.Get("발행번호") + _Language.Get("를 입력해주세요");
                            break;
                        case 6:
                            result = _Language.Get("지출내역") + _Language.Get("을 입력해주세요");
                            break;
                        case 7:
                            result = _Language.Get("코스트센터") + _Language.Get("를 입력해주세요");
                            break;
                        case 8:
                            result = _Language.Get("회계일자") + _Language.Get("를 입력해주세요");
                            break;
                        case 15:
                            result = _Language.Get("면세 적요입니다. 부가세를 확인해주세요");
                            break;
                        case 16:
                            result = _Language.Get("지급요청일") + _Language.Get("을 입력해주세요");
                            break;
                        case 18:
                            result = _Language.Get("코스트센터") + _Language.Get("를 다시 선택해주세요");
                            break;
                        case 19:
                            // 2026-12-07 손익범주 선택안내 팝업 적요인데 손익범주를 고르지 않음
                            result = _Language.Get("손익범주") + _Language.Get("을(를) 선택해주세요");
                            break;
                    }
                    break;
                case 6:
                    //적요, 비용계정과목, 코스트센터
                    var chk6 = _expTaxBillDB.CheckValidationExpETaxBill(_accountID);
                    switch (chk6)
                    {
                        case 0:
                            result = "success";
                            break;
                        case 1:
                            result = _Language.Get("적요") + _Language.Get("를 입력해주세요");
                            break;
                        case 2:
                            result = _Language.Get("비용계정과목") + _Language.Get("을 입력해주세요");
                            break;
                        case 3:
                            result = _Language.Get("코스트센터") + _Language.Get("를 입력해주세요");
                            break;
                        case 4:
                            result = _Language.Get("지출내역") + _Language.Get("을 입력해주세요");
                            break;
                        case 5:
                            result = _Language.Get("금액") + _Language.Get("을 입력해주세요");
                            break;
                        case 15:
                            result = _Language.Get("면세 적요입니다. 부가세를 확인해주세요");
                            break;
                        case 16:
                            // 2026-12-07 손익범주 선택안내 팝업 적요인데 손익범주를 고르지 않음
                            result = _Language.Get("손익범주") + _Language.Get("을(를) 선택해주세요");
                            break;
                    }
                    break;
                case 7:
                    //적요, 비용계정과목, 코스트센터, 신청사유
                    var chk7 = _prepaymentDB.CheckValidationExpPrepayment(_accountID);
                    switch (chk7)
                    {
                        case 0:
                            result = "success";
                            break;
                        case 1:
                            result = _Language.Get("적요") + _Language.Get("를 입력해주세요");
                            break;
                        case 2:
                            result = _Language.Get("비용계정과목") + _Language.Get("을 입력해주세요");
                            break;
                        case 3:
                            result = _Language.Get("코스트센터") + _Language.Get("를 입력해주세요");
                            break;
                        case 4:
                            result = _Language.Get("신청사유") + _Language.Get("를 입력해주세요");
                            break;
                        case 5:
                            result = _Language.Get("선급내역") + _Language.Get("을 입력해주세요");
                            break;
                        case 6:
                            result = _Language.Get("금액") + _Language.Get("을 입력해주세요");
                            break;
                        case 7:
                            result = _Language.Get("지급요청일") + _Language.Get("을 입력해주세요");
                            break;
                        case 8:
                            // 2026-12-09 손익범주 선택안내 팝업 적요인데 손익범주를 고르지 않음
                            result = _Language.Get("손익범주") + _Language.Get("을(를) 선택해주세요");
                            break;
                    }
                    break;
                case 8:
                    //분개유형, 적요, 비용계정과목, 업체(동적), 코스트센터(동적), 원화환산금액(차+대변 = 0)
                    var chk8 = _separateDB.CheckValidationExpSeparation(_accountID);
                    switch (chk8)
                    {
                        case 0:
                            result = "success";
                            break;
                        case 1:
                            result = _Language.Get("분개유형") + _Language.Get("을 입력해주세요");
                            break;
                        case 2:
                            result = _Language.Get("적요") + _Language.Get("를 입력해주세요");
                            break;
                        case 3:
                            result = _Language.Get("비용계정과목") + _Language.Get("을 입력해주세요");
                            break;
                        case 4:
                            result = _Language.Get("업체") + _Language.Get("를 입력해주세요");
                            break;
                        case 5:
                            result = _Language.Get("코스트센터") + _Language.Get("를 입력해주세요");
                            break;
                        case 6:
                            result = _Language.Get("차변과 대변의 합은 항상 0이어야 합니다");
                            break;
                        case 7:
                            result = _Language.Get("지출내역") + _Language.Get("을 입력해주세요");
                            break;
                        case 8:
                            result = _Language.Get("금액") + _Language.Get("을 입력해주세요");
                            break;
                    }
                    break;
                case 9:
                    var chk9 = _custom9DocDB.CheckValidationExpPaymentReq(etcData, _accountID);
                    switch (chk9)
                    {
                        case 0:
                            result = "success";
                            break;
                        case 1:
                            result = _Language.Get("에러가 발생하였습니다 문서를 ERP에서 다시 진행하세요");
                            break;
                    }

                    etcData = "";//D365 연동시 사용하는 파라미터이므로 다시 초기화 시켜야 한다
                    break;
                case 10://선급금정산
                    var chk10 = _prepaymentDB.CheckValidationExpAdjustment(_accountID);
                    switch (chk10)
                    {
                        case 0:
                            result = "success";
                            break;
                        case 1:
                            result = _Language.Get("금액") + _Language.Get("을(를) 입력해주세요");
                            break;
                        case 2:
                            result = _Language.Get("적요") + _Language.Get("을(를) 입력해주세요");
                            break;
                        case 3:
                            result = _Language.Get("비용계정과목") + _Language.Get("을(를) 입력해주세요");
                            break;
                        case 4:
                            result = _Language.Get("코스트센터") + _Language.Get("을(를) 입력해주세요");
                            break;
                        case 5:
                            result = _Language.Get("거래처") + _Language.Get("을(를) 입력해주세요");
                            break;
                        case 6:
                            result = _Language.Get("정산내역") + _Language.Get("을(를) 입력해주세요");
                            break;
                        case 15:
                            result = _Language.Get("면세 적요입니다. 부가세를 확인해주세요");
                            break;
                        case 16:
                            // 2026-12-09 손익범주 선택안내 팝업 적요인데 손익범주를 고르지 않음
                            result = _Language.Get("손익범주") + _Language.Get("을(를) 선택해주세요");
                            break;
                    }

                    break;
                case 20://출장비
                    var chk20 = _prepaymentDB.CheckValidationExpTraffic(_accountID);
                    switch (chk20)
                    {
                        case 0:
                            result = "success";
                            break;
                        case 1:
                            result = _Language.Get("신청정보") + _Language.Get("을(를) 입력해주세요");
                            break;
                        case 2:
                            result = _Language.Get("출발지") + _Language.Get("을(를) 입력해주세요");
                            break;
                        case 3:
                            result = _Language.Get("도착지") + _Language.Get("을(를) 입력해주세요");
                            break;
                        case 4:
                            result = _Language.Get("인원을") + _Language.Get("을(를) 선택해주세요");
                            break;
                        case 5:
                            result = _Language.Get("목적") + _Language.Get("을(를) 입력해주세요");
                            break;
                        case 6:
                            result = _Language.Get("예산내역") + _Language.Get("을(를) 입력해주세요");
                            break;
                        case 7:
                            result = _Language.Get("예상비용") + _Language.Get("을(를) 입력해주세요");
                            break;
                        case 8:
                            result = _Language.Get("적요") + _Language.Get("을(를) 입력해주세요");
                            break;
                        case 9:
                            result = _Language.Get("예상이동거리") + _Language.Get("을(를) 입력해주세요");
                            break;
                    }

                    break;
            }


            //경비관련 WebService 정합성 체크, 임시저장인 경우 앞단에서 임시저장에 대한 플래그값 처리후, 이 아래 로직 건너뛰기 해야함
            int tempChkType = customType - 1;

            if (result == "success" && !chkTemp)
            {
                if (_serverType != "LOCAL")
                {
                    result = WebServiceCreateVendor(0, customType, tempChkType, 0, 0, etcData);
                }
            }

            return result;
        }

        [AjaxOnly]
        public ActionResult AttachmentApprovedDocumentView(long docID, string callType)
        {
            //참조자인 경우 참조처리
            _approvalDB.CheckRefferenceAccount(docID, _accountID);

            var doc = _approvalDB.GetApprovalDocumentByCode(docID);
            var alhs = _approvalDB.GetApprovalLineHistoriesByDocumentCode(docID);
            var alhs2 = _approvalDB.GetApprovalLineHistoriesByDocumentCode2(docID);
            ViewBag.Alhs = alhs;
            ViewBag.Alhs2 = alhs2;
            ViewBag.CallType = callType;
            return View(doc);
        }


        [AjaxOnly]
        public ActionResult AttachmentApprovedDocumentList(long?[] approvedDocumentIDs)
        {
            List<ApprovalDocument> docs = new List<ApprovalDocument>();
            if (approvedDocumentIDs != null && approvedDocumentIDs.Length > 0)
            {
                List<long> ids = new List<long>();
                foreach (var id in approvedDocumentIDs)
                {
                    var idLong = (long)id;
                    ids.Add(idLong);
                }
                docs = _approvalDB.GetApprovalDocumentsByCodes(ids);
            }
            return View(docs);
        }

        [AjaxOnly]
        public ActionResult CreateApprovalLineFlow(int approvalLineType, int[] appLineAccounts, int[] approvalTypes, int[] appLineRefAccounts, int[] appLineParalleAccounts, int[] appLineParalleGroupIDs)
        {
            List<ApprovalLineSet> alss = new List<ApprovalLineSet>();
            List<ApprovalParalleLine> apls = new List<ApprovalParalleLine>();
            List<int> ids1 = new List<int>();
            for (int i = 0; i < appLineAccounts.Length; i++)
            {
                ApprovalLineSet als = new ApprovalLineSet
                {
                    ApprovalLineManagementID = 0,
                    AccountID = appLineAccounts[i],
                    OrderNo = (i + 1),
                    ApprovalType = approvalTypes[i]
                };
                alss.Add(als);
                ids1.Add(appLineAccounts[i]);
            }

            if (appLineRefAccounts != null && appLineRefAccounts.Length > 0)
            {
                for (int i = 0; i < appLineRefAccounts.Length; i++)
                {
                    if (appLineRefAccounts[i] != 0)
                    {
                        ApprovalLineSet als = new ApprovalLineSet
                        {
                            ApprovalLineManagementID = 0,
                            AccountID = appLineRefAccounts[i],
                            OrderNo = 0,
                            ApprovalType = 1
                        };
                        alss.Add(als);
                        ids1.Add(appLineRefAccounts[i]);
                    }

                }
            }


            if (appLineParalleAccounts != null && appLineParalleAccounts.Length > 0)
            {
                for (int i = 0; i < appLineParalleAccounts.Length; i++)
                {
                    if (appLineParalleAccounts[i] != 0)
                    {
                        ApprovalParalleLine apl = new ApprovalParalleLine
                        {
                            AccountID = appLineParalleAccounts[i],
                            GroupID = appLineParalleGroupIDs[i]
                        };
                        apls.Add(apl);
                        ids1.Add(appLineParalleAccounts[i]);
                    }
                }
            }


            var accounts = _accountDB.GetAccountsByCodes(ids1);
            ViewBag.Accounts = accounts;
            ViewBag.ApprovalParalleAccount = apls;

            return View(alss);
        }

        [AjaxOnly]
        public ActionResult CreateApprovalLine(int approvalLineType, int[] appLineAccounts, int[] approvalTypes, int[] appLineRefAccounts, int[] appLineParalleAccounts, int[] appLineParalleGroupIDs)



        {
            List<ApprovalLine> als = new List<ApprovalLine>();
            List<ApprovalParalleLine> apls = new List<ApprovalParalleLine>();
            List<int> ids1 = new List<int>();
            for (int i = 0; i < appLineAccounts.Length; i++)
            {
                ApprovalLine al = new ApprovalLine
                {
                    AccountID = appLineAccounts[i],
                    OrderNo = (i + 1),
                    ApprovalType = approvalTypes[i]
                };
                als.Add(al);
                ids1.Add(appLineAccounts[i]);
            }

            if (appLineRefAccounts != null && appLineRefAccounts.Length > 0)
            {
                for (int i = 0; i < appLineRefAccounts.Length; i++)
                {
                    if (appLineRefAccounts[i] != 0)
                    {
                        ApprovalLine al = new ApprovalLine
                        {
                            AccountID = appLineRefAccounts[i],
                            OrderNo = 0,
                            ApprovalType = 1
                        };
                        als.Add(al);
                        ids1.Add(appLineRefAccounts[i]);
                    }

                }
            }


            if (appLineParalleAccounts != null && appLineParalleAccounts.Length > 0)
            {
                for (int i = 0; i < appLineParalleAccounts.Length; i++)
                {
                    if (appLineParalleAccounts[i] != 0)
                    {
                        ApprovalParalleLine apl = new ApprovalParalleLine
                        {
                            AccountID = appLineParalleAccounts[i],
                            GroupID = appLineParalleGroupIDs[i]
                        };
                        apls.Add(apl);
                        ids1.Add(appLineParalleAccounts[i]);
                    }
                }
            }

            var accounts = _accountDB.GetAccountsByCodes(ids1);
            ViewBag.Accounts = accounts;
            ViewBag.ApprovalParalleAccount = apls;
            ViewBag.ApprovalLineType = approvalLineType;

            return View(als);
        }
        #endregion
        #region 전자결재문서 수정
        [AjaxOnly]
        public ActionResult EditApprovalDocument(long docID)
        {
            var doc = _approvalDB.GetApprovalDocumentByCode(docID);

            //2022-05-26 : 문서별 보안타입 기본값 설정 기능 추가, 수정불가[IsFixed] 체크시 강제
            var docType = _approvalManagerDB.GetApprovalDocumentTypeByCode(doc.ApprovalDocumentTypeID);

           // doc.IsSecurity = docType.SecurityType;
            ViewBag.IsFixed = docType.IsFixed;

            var alhs = _approvalDB.GetApprovalLineHistoriesByDocumentCode(docID);
            ViewBag.Alhs = alhs;

            var apls = _approvalDB.GetApprovalParalleLineByDocumentCode(docID);
            ViewBag.AppParalleLine = apls;

            //2022-06-17 : 결재라인에 사용중지된 직원이 있는경우 알림처리
            var checkAccounts = _approvalDB.CheckAccountUseNot(docID);
            ViewBag.CheckAccounts = checkAccounts;



            //결재중복확인
            var checkID = _approvalDB.GetApprovalParalleLineByDocumentCode(docID).ToList();
            var checkAID = _approvalDB.GetApprovalLinesByDocumentCode(docID).ToList();
            var checkLine = "";
            if (checkID != null)
            {
                foreach (var item in checkID)
                {
                    if (checkAID.Where(m => m.AccountID == item.AccountID).Any())
                    {
                        var account = _accountDB.GetAccountByCode(item.AccountID);
                        checkLine = account.AccountName;
                    }
                }
            }
            ViewBag.checkLine = checkLine;


            return View(doc);
        }

        [ValidateInput(false)]
        [AjaxOnly]
        [ValidateAntiForgeryToken]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.전자결재)]
        public ActionResult EditApprovalDocument(ApprovalDocument doc, string Comment, string chkSend, ApprovalCustomVM vm)
        {
            
            //chkSend : requestSend, send
            if (ModelState.IsValid)
            {
                var toDay = DateTime.Now;
                doc.RegDate = toDay;

                if (chkSend == "requestSend" && doc.IsSaveTemporary)
                {
                    doc.IsSaveTemporary = false;
                    var docNumbers = _approvalDB.GetDocumentNoByDocumentType(doc.ApprovalDocumentTypeID, doc.CorporationID, _accountID);
                    doc.DocumentNumber = docNumbers.First();
                    doc.DocumentNo = docNumbers.Last();
                }
                else
                {
                    //2021-10-19 : 기존문서의 doc.CorporationID 가 변경된 경우, 문서번호 재부여
                    var chk = _approvalDB.CheckChangeCorporation(doc.ID, doc.CorporationID);
                    if (chk)
                    {
                        var docNumbers = _approvalDB.GetDocumentNoByDocumentType(doc.ApprovalDocumentTypeID, doc.CorporationID, _accountID);
                        doc.DocumentNumber = docNumbers.First();
                        doc.DocumentNo = docNumbers.Last();
                    }
                }

                doc.TextContent = Regex.Replace(doc.DocumentContent, @"<[^>]*>", string.Empty);
                doc.TextContent = doc.TextContent.Replace("\n", "");
                doc.TextContent = doc.TextContent.Replace("\r", "");
                doc.TextContent = doc.TextContent.Replace("\t", " ");

                _approvalDB.EditApprovalDocument(doc, chkSend, Comment, true, _accountID);
               
                //Custom 전자결재인 경우 => 추가 저장 로직처리
                SaveCustomDocument(doc.ApprovalDocumentTypeID, doc.ID, vm);

                if (doc.ApprovalDocumentTypeID == 7)
                {
                    var auditID = _auditDB.GetMaxIDByAccountCode(_accountID);
                    _auditDB.AuditDirectionChange(auditID, (int)ServiceDirectObject.개인정보);

                    string vendorName = "";
                    string representName = "";
                    StringBuilder strSQL5 = new StringBuilder(1024);
                    string _conDB5 = ConfigurationManager.ConnectionStrings["GroupwareEntities"].ConnectionString;
                    strSQL5.Append("  SELECT  VendorName, RepresentName FROM ExpVendor WHERE ApprovalDocumentID = " + doc.ID);

                    SqlDataReader reader = SqlHelper.ExecuteReader(_conDB5, CommandType.Text, strSQL5.ToString());

                    if(reader.HasRows)
                    {
                        reader.Read();
                        vendorName = reader["VendorName"].ToString();
                        representName = reader["RepresentName"].ToString();

                        string msg = "구매처등록문서 수정 =>" + "회사명 : " + vendorName + " / 대표자 : " + representName;
                        _auditDB.AuditWhereStringChange(auditID, msg);
                    }
                    reader.Close();
                    
                }
                #region [ 검토관련 ]

                StringBuilder strSQL2 = new StringBuilder(1024);

                string _conDB2 = ConfigurationManager.ConnectionStrings["GroupwareEntities"].ConnectionString;

                var isCurrent = doc.ApprovalLine.Where(m => m.IsCurrent && m.ApprovalType == 6).Any() ? 1 : 0;

                if (doc.ApprovalParalleLine.Any())
                {
                    var apl = doc.ApprovalParalleLine.GroupBy(m => m.GroupID).ToList();

                    foreach (var ap in apl)
                    {
                        try
                        {
                            //검토 삭제 후 다시 설정
                            strSQL2.Append("  DELETE FROM ApprovalParalleLine WHERE ApprovalDocumentID = " + doc.ID);
                            strSQL2.Append("   AND IsApproval = 0 ");
                            strSQL2.Append("   AND GroupID = " + ap.Key);
                            // strSQL2.Append("   AND AccountID != " + _accountID);
                            // strSQL2.Append("   AND AccountID NOT IN (SELECT AccountID FROM ApprovalParallelAccount WHERE ApprovalDocumentTypeID = " + doc.ApprovalDocumentTypeID + " AND GroupID = " + ap.GroupID + " AND CorporationID = " + doc.CorporationID + ")");

                            SqlHelper.ExecuteNonQuery(_conDB2, CommandType.Text, strSQL2.ToString());

                            strSQL2.Clear();

                            strSQL2.Append("  INSERT INTO ApprovalParalleLine(ApprovalDocumentID,GroupID,AccountID,IsCurrent,IsAlternative,IsApproval,DelegatorID,IsNotice,IsForce)");
                            strSQL2.Append("  SELECT " + doc.ID + ", ");
                            strSQL2.Append("         GroupID, ");
                            strSQL2.Append("         AccountID, ");
                            strSQL2.Append("         " + isCurrent + ", ");
                            strSQL2.Append("         0, ");
                            strSQL2.Append("         0, ");
                            strSQL2.Append("         0, ");
                            strSQL2.Append("         0, ");
                            strSQL2.Append("         IsForce ");
                            strSQL2.Append(" FROM ApprovalParallelAccount ");
                            strSQL2.Append(" WHERE ApprovalDocumentTypeID = " + doc.ApprovalDocumentTypeID);
                            strSQL2.Append(" AND CorporationID = " + doc.CorporationID);
                            strSQL2.Append(" AND GroupID = " + ap.Key);
                            strSQL2.Append(" AND AccountID NOT IN (SELECT AccountID FROM ApprovalLine WHERE ApprovalDocumentID = " + doc.ID + ")");
                            strSQL2.Append(" AND AccountID NOT IN (SELECT AccountID FROM ApprovalParalleLine WHERE ApprovalDocumentID = " + doc.ID + " AND GroupID=" + ap.Key + ")");

                            SqlHelper.ExecuteNonQuery(_conDB2, CommandType.Text, strSQL2.ToString());
                        }
                        catch (Exception ex)
                        {
                            Response.Write(ex.Message);
                        }


                    }
                }

                #endregion

                if (chkSend == "requestSend")
                {
                    //결재처리를 동반하는 수정인 경우 알림처리
                    SendNoticeApprovalDocument(doc.ID, "");
                }

                string s = "approvalSelectApprovalDocument(" + doc.ID + ");";
                if (chkSend == "requestSend")
                {
                    s = "approvalPushAfterEditApprovalDocument(" + doc.ID + ");";
                }

                return JavaScript(s);
            }

            ViewBag.Comment = Comment;
            var alhs = _approvalDB.GetApprovalLineHistoriesByDocumentCode(doc.ID);
            ViewBag.Alhs = alhs;

            return View(doc);
        }

        #endregion
        #region 결재처리에 대한 알림 내부함수들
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
                _messageDB.AddMessage(message, false, _accountID);
            }

            if (mailIDs.Count() > 0)
            {
                var message = new MailMessage();
                var SendYn = false;
                foreach (var id in mailIDs)
                {
                    var receiveAccount = _accountDB.GetAccountByCode(id);
                    if (receiveAccount.StateFlag == true)
                    {
                        message.To.Add(new MailAddress(receiveAccount.Email, receiveAccount.AccountName));
                        SendYn = true;
                    }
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
                //message.From = new MailAddress("e-accounting@jejudreamtower.com", "e-accounting master");
                message.Subject = "[e-Approval notification]";
                message.Body = html2;
                message.IsBodyHtml = true;
                message.Priority = MailPriority.Normal;
                message.SubjectEncoding = System.Text.Encoding.UTF8;
                message.BodyEncoding = System.Text.Encoding.UTF8;
                var mailID = toDay.ToString("yyyyMMdd HHmmss") + "_" + _accountID;
                message.Headers.Add("Message-Id", mailID);

                var cmt = _webMailManagerDB.GetCompanyMailTypeByCompanyCode();
                if (cmt != null)
                {
                    try
                    {
                        if (SendYn)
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
                                    UserName = chkEmail //"e-accounting@jejudreamtower.com",  // replace with valid value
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

        private string MakeNoticeHtml(ApprovalDocument doc, string appType, string docTypeName, string accountName, string noticeType)
        {
            var toDay = DateTime.Now;

            var urlBuilder = new UriBuilder(Request.Url.AbsoluteUri)
            {
                Path = Request.ApplicationPath,
                Query = null,
                Fragment = null
            };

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
            sb.Append("<img src='data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAIAAAAAiCAYAAACX6tEuAAAACXBIWXMAAAsTAAALEwEAmpwYAAAKT2lDQ1BQaG90b3Nob3AgSUNDIHByb2ZpbGUAAHjanVNnVFPpFj333vRCS4iAlEtvUhUIIFJCi4AUkSYqIQkQSoghodkVUcERRUUEG8igiAOOjoCMFVEsDIoK2AfkIaKOg6OIisr74Xuja9a89+bN/rXXPues852zzwfACAyWSDNRNYAMqUIeEeCDx8TG4eQuQIEKJHAAEAizZCFz/SMBAPh+PDwrIsAHvgABeNMLCADATZvAMByH/w/qQplcAYCEAcB0kThLCIAUAEB6jkKmAEBGAYCdmCZTAKAEAGDLY2LjAFAtAGAnf+bTAICd+Jl7AQBblCEVAaCRACATZYhEAGg7AKzPVopFAFgwABRmS8Q5ANgtADBJV2ZIALC3AMDOEAuyAAgMADBRiIUpAAR7AGDIIyN4AISZABRG8lc88SuuEOcqAAB4mbI8uSQ5RYFbCC1xB1dXLh4ozkkXKxQ2YQJhmkAuwnmZGTKBNA/g88wAAKCRFRHgg/P9eM4Ors7ONo62Dl8t6r8G/yJiYuP+5c+rcEAAAOF0ftH+LC+zGoA7BoBt/qIl7gRoXgugdfeLZrIPQLUAoOnaV/Nw+H48PEWhkLnZ2eXk5NhKxEJbYcpXff5nwl/AV/1s+X48/Pf14L7iJIEyXYFHBPjgwsz0TKUcz5IJhGLc5o9H/LcL//wd0yLESWK5WCoU41EScY5EmozzMqUiiUKSKcUl0v9k4t8s+wM+3zUAsGo+AXuRLahdYwP2SycQWHTA4vcAAPK7b8HUKAgDgGiD4c93/+8//UegJQCAZkmScQAAXkQkLlTKsz/HCAAARKCBKrBBG/TBGCzABhzBBdzBC/xgNoRCJMTCQhBCCmSAHHJgKayCQiiGzbAdKmAv1EAdNMBRaIaTcA4uwlW4Dj1wD/phCJ7BKLyBCQRByAgTYSHaiAFiilgjjggXmYX4IcFIBBKLJCDJiBRRIkuRNUgxUopUIFVIHfI9cgI5h1xGupE7yAAygvyGvEcxlIGyUT3UDLVDuag3GoRGogvQZHQxmo8WoJvQcrQaPYw2oefQq2gP2o8+Q8cwwOgYBzPEbDAuxsNCsTgsCZNjy7EirAyrxhqwVqwDu4n1Y8+xdwQSgUXACTYEd0IgYR5BSFhMWE7YSKggHCQ0EdoJNwkDhFHCJyKTqEu0JroR+cQYYjIxh1hILCPWEo8TLxB7iEPENyQSiUMyJ7mQAkmxpFTSEtJG0m5SI+ksqZs0SBojk8naZGuyBzmULCAryIXkneTD5DPkG+Qh8lsKnWJAcaT4U+IoUspqShnlEOU05QZlmDJBVaOaUt2ooVQRNY9aQq2htlKvUYeoEzR1mjnNgxZJS6WtopXTGmgXaPdpr+h0uhHdlR5Ol9BX0svpR+iX6AP0dwwNhhWDx4hnKBmbGAcYZxl3GK+YTKYZ04sZx1QwNzHrmOeZD5lvVVgqtip8FZHKCpVKlSaVGyovVKmqpqreqgtV81XLVI+pXlN9rkZVM1PjqQnUlqtVqp1Q61MbU2epO6iHqmeob1Q/pH5Z/YkGWcNMw09DpFGgsV/jvMYgC2MZs3gsIWsNq4Z1gTXEJrHN2Xx2KruY/R27iz2qqaE5QzNKM1ezUvOUZj8H45hx+Jx0TgnnKKeX836K3hTvKeIpG6Y0TLkxZVxrqpaXllirSKtRq0frvTau7aedpr1Fu1n7gQ5Bx0onXCdHZ4/OBZ3nU9lT3acKpxZNPTr1ri6qa6UbobtEd79up+6Ynr5egJ5Mb6feeb3n+hx9L/1U/W36p/VHDFgGswwkBtsMzhg8xTVxbzwdL8fb8VFDXcNAQ6VhlWGX4YSRudE8o9VGjUYPjGnGXOMk423GbcajJgYmISZLTepN7ppSTbmmKaY7TDtMx83MzaLN1pk1mz0x1zLnm+eb15vft2BaeFostqi2uGVJsuRaplnutrxuhVo5WaVYVVpds0atna0l1rutu6cRp7lOk06rntZnw7Dxtsm2qbcZsOXYBtuutm22fWFnYhdnt8Wuw+6TvZN9un2N/T0HDYfZDqsdWh1+c7RyFDpWOt6azpzuP33F9JbpL2dYzxDP2DPjthPLKcRpnVOb00dnF2e5c4PziIuJS4LLLpc+Lpsbxt3IveRKdPVxXeF60vWdm7Obwu2o26/uNu5p7ofcn8w0nymeWTNz0MPIQ+BR5dE/C5+VMGvfrH5PQ0+BZ7XnIy9jL5FXrdewt6V3qvdh7xc+9j5yn+M+4zw33jLeWV/MN8C3yLfLT8Nvnl+F30N/I/9k/3r/0QCngCUBZwOJgUGBWwL7+Hp8Ib+OPzrbZfay2e1BjKC5QRVBj4KtguXBrSFoyOyQrSH355jOkc5pDoVQfujW0Adh5mGLw34MJ4WHhVeGP45wiFga0TGXNXfR3ENz30T6RJZE3ptnMU85ry1KNSo+qi5qPNo3ujS6P8YuZlnM1VidWElsSxw5LiquNm5svt/87fOH4p3iC+N7F5gvyF1weaHOwvSFpxapLhIsOpZATIhOOJTwQRAqqBaMJfITdyWOCnnCHcJnIi/RNtGI2ENcKh5O8kgqTXqS7JG8NXkkxTOlLOW5hCepkLxMDUzdmzqeFpp2IG0yPTq9MYOSkZBxQqohTZO2Z+pn5mZ2y6xlhbL+xW6Lty8elQfJa7OQrAVZLQq2QqboVFoo1yoHsmdlV2a/zYnKOZarnivN7cyzytuQN5zvn//tEsIS4ZK2pYZLVy0dWOa9rGo5sjxxedsK4xUFK4ZWBqw8uIq2Km3VT6vtV5eufr0mek1rgV7ByoLBtQFr6wtVCuWFfevc1+1dT1gvWd+1YfqGnRs+FYmKrhTbF5cVf9go3HjlG4dvyr+Z3JS0qavEuWTPZtJm6ebeLZ5bDpaql+aXDm4N2dq0Dd9WtO319kXbL5fNKNu7g7ZDuaO/PLi8ZafJzs07P1SkVPRU+lQ27tLdtWHX+G7R7ht7vPY07NXbW7z3/T7JvttVAVVN1WbVZftJ+7P3P66Jqun4lvttXa1ObXHtxwPSA/0HIw6217nU1R3SPVRSj9Yr60cOxx++/p3vdy0NNg1VjZzG4iNwRHnk6fcJ3/ceDTradox7rOEH0x92HWcdL2pCmvKaRptTmvtbYlu6T8w+0dbq3nr8R9sfD5w0PFl5SvNUyWna6YLTk2fyz4ydlZ19fi753GDborZ752PO32oPb++6EHTh0kX/i+c7vDvOXPK4dPKy2+UTV7hXmq86X23qdOo8/pPTT8e7nLuarrlca7nuer21e2b36RueN87d9L158Rb/1tWeOT3dvfN6b/fF9/XfFt1+cif9zsu72Xcn7q28T7xf9EDtQdlD3YfVP1v+3Njv3H9qwHeg89HcR/cGhYPP/pH1jw9DBY+Zj8uGDYbrnjg+OTniP3L96fynQ89kzyaeF/6i/suuFxYvfvjV69fO0ZjRoZfyl5O/bXyl/erA6xmv28bCxh6+yXgzMV70VvvtwXfcdx3vo98PT+R8IH8o/2j5sfVT0Kf7kxmTk/8EA5jz/GMzLdsAAAAgY0hSTQAAeiUAAICDAAD5/wAAgOkAAHUwAADqYAAAOpgAABdvkl/FRgAAD+9JREFUeNrsm3mcHVWVx7+3qt7rjV6S0J0GA8QEksiSMBj2JUjYYhAcRhRHQRjECQwiMGSQGYERQWVGPoKDA0EYENkkOoKIqAGHLYgZiCzKEoUQoMkC6U7S+3tVdf2jftV9u3hLNxCG+cTz+dSrerdu1b337PecU+b+qQezBcPXgB8DT26pCPDYsmE8ULMlI2BLZ4BeIPwLA/wFtjQw6UXgNB4EfB6YAvhqewX4VIkX7A6cDswEImA1cCPws1EMPlMTeKpCn8OBPwIrM+3nAkXgykx7O3ARMB2oBdYCd2lObxe+CLTIT3DhX4GNwLcz7dcKX5dk2gPgVuCbwPIyY50I3AOsL3P/e8Cuuv4TEAPT9P8x4Gyn7yRgsfP/SWBboE3/7wCuBua6GuAy4EFgD6ATeB1YA7xZZkLzgVOB14B1GvRu4F9GgdjrgZur9DkaWFqi/RwRJgtTgAWy52uBbYAbgAfeAQP8Q5n1XAicWaJ9pZhlj0z7z4HjSjBzCs3A94FPV5hLp9a1GvisGGa12jZk+kZqX6PzAmBfp38/MKD/JgBOAf4JmAf8YpTIyQPdwCcyknEJcLkGKAV1wGxdtwJvlOn3WxHgf4E9nfaXtIByKu0woE/X24iRfw589G0wwMvSNllYofdm4RvAUZLIvNoO0Jz2BLrKjHORzmcBV5Xpc55zfa+03LFl+q4GPu78t9KcN2X6LQeWe8B1wJ1jID5AQcR04fkSZqWUKlsmJFVSz+0iwB7Akow6LQWxztMyiPiEGHvbt8EAtWUYeVD3SsEhQE5aAuBhmaLHy/Rvkfo+G5gqaa0GDUD9GNeyTbkbKUJvL3FvBrCL9sml4HVgJ/kOAXCNFttTpn8N8BktelCS3FJChaUM8CbwYdnFW4G/le3NjWHh9+l8IPDDMSJtBXC8hMNzpGlqBZwMykT9h8wSGWnMwk3SgldII35XeHzPdwHNJe6dBPyowrNFbaGu06Q/V2Wx5zkcPF7PX1zh3TvJ9u0s+/glMV00hvWlzLLxHXjLnnMYhxHKwVXAb4SPIyr0awI+BpwPjJMT6YnR31MG6JAPkIU3qjy7nRybWfr/YpX+qXrr0JED/q4KgwE8J0ReIWfq2Qo+QH+JXQNycMcK02TWjpZtP0rXL2ZMTSn4vs6/qtAn9dz/U4z+kuNLvacMcKTU2g91zkpPtfjB08AXgEdkA0vBF2SH9gUO1rG3tEEpT9vP2PtfyZ43SFqqSfzWwEJpnXPLOI7VIAS2KmODqwWP6qrcrxehv6Jt9nHAJ6URdqqyIwiq+FljivcEwO+B/bV3fEFedAGYUMGb38rxdFPnbm/gfhH5sYztX6Q+j5XYO1+ifX1P5v0tmb4/lhaYUsb2ol3DgEOk07XnfTvQLFOVhQnOTqOSek8RH5e4f6faLy1x7175PP/trMuFcYw9fN1QzQl8FPgAsI+cv5ycs1VlnrumxK7h89pyhSXU89/IQczC3+sZk2m/HLitjNos5dE+p+3Wtpp7B/DLKra6GpxaBtHzyhDGhRulEcuNf3UFj/8o4JgKUvsZxhbBnVvJPJstPBv4bzJ9T/x/XYCV9DTbmAFj6MMMhXHL9U9siK1sG8p5We+G0+GNcox0cTVYzDsU582B+BhosxEfjAs02JhiGSyZzBZiLOCXeS4dv9VGTI6LdHgBgbU02bjkNim1Q5PikLY4xAd8awmmxEXWG59NxhuBYE+6vNHGtNpIhtZQMIYu41PE0EhMaxxigHXGp8d4ZYkbYhhvI5r0LothrecziEceS3scEmBZ4wX0a8njbEyjjdhgfFptSKfnswmf8Tai3sbksBSM4Q0TEDqMFYvLx9uIRhuxzgRsMD65t7JQezWHrYhhog0ZZ0O6TMCbxh8izOS4yH1BPcuCrfhkoYupcYEOL0dRc2m2MfU2Jo8lwuBh2WR81hufGBhnI9psOETgbuOxzgRDuG2LQ4rG4Fv0rEenxm+1Ea025Bmvlttrmlmcb+HQwkYWDayBGHqMxxsmoNt4+Fi2i4vUYnnIr+eWfAsv+TmwMeaMGR/jo2EPO0ZF8lg8LCGGQWNotDGrTI6b8i2sNx5zoz4mxCGzokGabcQqL8f1+RZiYzhlsItJNqSIIRaHrvUCekWWqXGBF7w8360Zj8UwJ+zlmGI342xEt/G4Pd/MH708Zw520m4TN+JFL8eN+RZ+EzSwb9jLWYOdTLQhT/i1dJgc3cajycYcFPbRSDy0bwyAHjyW+bU8FdQxr7iJ9jhKpGSkJjkOWBbDqjyW1jgiT0zBeHSYgAjD9LjAI34tD+SaOLy4if2ifnrwaLchi/ItfLluG/DzfKiwgWv719IWhzQQ04/heb+G9SZgqV/Dq34tbXGRzxY2MC0uEGN4yctxR76ZQQwGy/5hP4eFPTTZmFVejlvzzfw2aGBa2M/seJCJcZHZ0QCehWf8Gu7IN3Fbrol+Lw82kfF5xY3sFQ0SAUcWe9gxLjBgDEv9em7NN3NPrhGMP9TfsPspNEaD7B4NMMkWabYxMfAnL09bHLIsqOOlQE6kjfBtxJywj+3iIg8E9azSve3CXvaLBmizIW1xRGwM84o91BMzPo5Y6eX4dMMkXgkaksFtzOywh1nRAM97NSzVxHYrbmLneBCL4f6gnvV+3RDJdin2snM8yJKggQ1eIDmzHFLsZkZcoNcYsFCHZYWX59dBA/i1zCpu5Obe15loQ7qNRwSs8wL6MMQY2mxI3lr+J9fAWi/PxGiQeWEvjcQs92r5VMMkNvn15KN+FhQ6ObbYzU+CRq6sawVrwYZgctTbkN3DfuZGfTzu1/CI30C3F4CRATDQEg5y8cA6ZkcDnFC/LS/mGhN8GCAOObLYw9ywh58EjTyab3GUPdTHReYXk83SPbmt6PNqwRaHiJmo7mG8bB/2cUjYR4cXsCTXmKR+4uIIETDMPCGZoPFLWy8bJUf63xj1zdwzvtptchifIwY7ubJ/Lb/zazmnrp3Vfi3EheF3ef7QZInD5Dy0ADJjkyzAeGqPh70EL5CltI7VFWGsBS/HlLCPg6J+BvDYIxpgbtjDRBuRt5bXvICz6ybyYK5paF2X9a9hz2iAYxom0e3lk3mbIFl/HCZj2ljzkxLP4tFGyfiuzjGJDvJsRGz8kesbWgvOu93bnp5Ha4urOG4OTVJcvIXCM0/YTG6SAeMxIS6w3sslRLXFd9GdHOt0fIc4lp3DXj5X2MhEG3J5zQSeyTVCVBDzpgyoaxuOnLfxqiO/Km7MO3zHu0WlzcYADuKJS3Lf/ykMSZp+stL2PiLS5oRgs49go/fnyuNwpLkotdF6vzHtZmKAnRXGXakEzA7AQ4q9r1BYeC/gW7o+mqTAwiqJ0aHtVBtJpu52kjw4FSJd7Ro3u+VfTJJJO4SkmMI6iaYuhUn/Ws9eQVLU+UFFMT+gyJ0hKc16QpHDh4FfZ+ZwOrBbMp5N751AkuC6okyo90OKAt7AyOKOkzTutRlOOlxzPc1pW6BQ7uXCZavwmdqY9cLpMq3reAWqXtDzC4U7GC6OmS469pKUqaVzm0WSTp9SYqu7VkEwAiFuoRYI8AfF5b9NUk/2NEkJ0g0kRRYoYWE1mV1EoJV6345VGOBunR/KhB0GSerV0qTOXjpbhtPGBjhZSZO7lMe4hCSF+rqQYESMZ5Vw+YXDAI0ktXcHKi+xgKRW73ySMq/ZitOXyjjuI8LtA/zAab9B5/+SAC1QHuMkEacGeJUk93+ShO0beqZW4fAWCc9ktU1SyPurar/UiVvsLZyco7alTvLqBw4DnEpSVfUMSXmY63wtczXAEknU70XMXcUUSJJWO1IK8FMdkFS+fFXvOG2UWqcoYs+p0OeXOnwh8HWGaxZe1jlygmU4c05hN53dusYviviHKnF1M/BlZeUeFgOUs1mbdN4bmDi8fWFAa0oR3OUkoJ4Vwz4vxlqu578ubfawGN3NjaQFIRsz4wL8o3P9uCT8gDLz7XU00ZrR+ACxJj+N4aLNNRWIdBlJHcFT4vpYHFcNCqOI6qaSuZqk9nAtwyVnYYYhUwT9SMT2xaCpZBwjTXagwzx+5pyNspaCVI0+DPy7tGSbkj61TiByifB4DfDP0qAW+B3DqeyPSwgeJ0kDNwLbM1znFwhP5eYzQ8SHpBD1ghJ9UjP2mObqOQ7P3ahAx2WAXdXhDU3kVZK8epcjuejBM5V5u0Aq+AySlO5xJAUOX6sgSQ2ULxtLYbIk/jypzjSf3+xIdpBB0NYkKWqrxXer/QnNLSRJsx4tBl8q5viS5rpDlTndrmcnylRtJ4l+SDhKU+d7itBP63+no+08B9ex7PONavsZSVb2bvkCk8vM4yCSApdntbavaM0XlmHYhRKA1M+K3exgisSLHRV2rQg5wMjiw7TY4l5xlVtlc5WOA4X4Sq7/y1rc8hI5k8uE6AdE/LMkIUZHBHwko+JS1Z9Na+7hqOE7dT1dBD9Z1yfK8TSUrgBOYaqY61wx2qXSlLc5vswMaaklJLWI18tXmcNwlU9K1CaSdHuK80W8NT2cTXvvANxCUrvxoLPe1ySIJwpnae1jSrsDxJC+w4QNJPWHvYGIf4G84Oeklm6ROu12JtAl+7VAyD9dL13D8EcH62SzF1O+HGqOvPzd3pIvSvwQ5LjNEHFbNOFIDmqrxlvp2ML58pS7HC6vyaj5APiOiNCpftO1U1hI8iFKOThYjPOKY+8fJKmmOlTCMVmacwVJbcL5cpb3l2QjpH+H4ULYDY7t39HRaJbhSubY0SSLZXYfJSknb5fv9S0J7Qpnzldr7TPl2xiHAV5MhTQgKfo4xnHsZotrjs3YyIDhj0Xy2v7tQ1Ls8ZQ87bQCppKNf4XRfbHzgiSn3smoNsrmd0uFr1Kf+8QwefXr0bHYUYWhbO/WJDV7H5HGmqBjvwpzuV6aZI7Wl35c0SQJ3CSV724PjySpUHpUTBxImyFTZKXqPyxHcPvMNq1NTnlqNroZ+UXUydIKp4k5FmXm/NxofLJAi3PhCR1XMLIipkUIX+i07S8n6CJKV/y4sJUWUF8+PkokE/SgEHC8kDHfkezvSb1/03n2ER0ubJ2xu4hwr+pInzuDpJppepX5bxLD5B0Gt8JBndrdnclBOg5znK+ZjjlNnbzllP5k7Ag5kdaJU8x3NMQOzq4s3f6+IFqconGjMsLoSdt+vVokcGsqf4QwxQmSVGOAoiQkV8a7TZFUl7m/jpEVOx1igGrFLK0ZRnAh9Rt2lO9ynZyvQxlZ6+jCH0SALKTb5/G8tZK6W3Y5XdtPndhGNWh3BC/dFg4677pQzu4uDNeN1Dtb30IFPMcyqyaoII1d2vL0aR9eqrY+lPp5chQLGmS4THs0sEGq/a+kztLFjJet66gWhNYalpYhZoO0C1Ln67TO1WOMpr4ps+b6SxFJUed+stmpB96pwMxoPkkv6N3LS8RfqsFdoxBIAP48ACZ5MyXkfGQjAAAAAElFTkSuQmCC' style='height:34px;' />");
            sb.Append("</td></tr></table>");
            sb.Append("<table style='width:100%;border-collapse: collapse;border-spacing: 0;'><tr><td style='padding: 20px 5px 20px 5px;font-size:14px;font-weight: bold;'>");
            if (!doc.IsApprovalEnd)
            {
                sb.Append("The document for approval has arrived.</td></tr></table>");
            }
            else
            {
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
            sb.Append("<table style='width:100%;border-collapse: collapse;border-spacing: 0;'><tr><td style='background: #d9d9d9; text-align: left; padding: 2px 20px 5px 0'>Direct link for your Approval: ");

            switch (noticeType)
            {
                case "mail":
                    sb.Append("<a href='" + url + "' style='text-decoration: none; border-bottom: 1px solid #1e4e9b;color:#1e4e9b; cursor:pointer;font-weight: bold;' target='_blank' id='approvalLinkBtn'>[PC]</a>");
                    sb.Append("<a href='" + url2 + "' style='text-decoration: none; border-bottom: 1px solid #1e4e9b;color:#1e4e9b; cursor:pointer;font-weight: bold;margin-left:15px;' target='_blank' id='approvalLinkBtn'>[Mobile]</a>");
                    break;
                case "message":
                    sb.Append("<a href='javascript:CallSharedUIViewer(&#39;approval&#39;, &#39;0&#39;, &#39;" + doc.ID + "&#39;);' style='text-decoration: none; border-bottom: 1px solid #1e4e9b;color:#1e4e9b; cursor:pointer;font-weight: bold;' target='_blank' id='approvalLinkBtn'>Click here to veiw the document</a>");
                    break;
            }

            sb.Append("</td></tr></table></td></tr></table></td></tr></table></td></tr></table>");

            string result = sb.ToString();
            return result;
        }

        private void CreateApprovalAlertOfAllAccount()
        {
            var accounts = _accountDB.GetAccountUseAll();
            foreach (var account in accounts)
            {
                _approvalDB.CheckExistApprovalAlert(account.ID);
            }
        }

        [AjaxOnly]
        [HttpPost]
        public string CheckIsSaveTemporaryOfDocument(long docID)
        {
            string result = "";
            var doc = _approvalDB.GetApprovalDocumentByCode(docID);
            if (doc.IsSaveTemporary)
            {
                result = "isSaveTemporary";
            }
            return result;
        }

        #endregion
        #region  기결재완료된 문서함
        [AjaxOnly]
        public ActionResult ApprovedDocumentsBox(string callType)
        {
            ViewBag.CallType = callType;
            //문서보기 권한: SS , SC, AS , AC, D => S면 모든 부서 표시, A면 자신의 부서만 표시, D도 자신의 부서만 표시
            var asc = _approvalDB.GetApprovalSecurityTypeAccountByAccountCode(_accountID);

            var corporations = _approvalManagerDB.GetApprovalCorporationsByAccountCode(_accountID);
            SelectListItem selListItemCor = new SelectListItem() { Value = "0", Text = _Language.Get("전체") };
            List<SelectListItem> newListCor = new List<SelectListItem>
            {
                selListItemCor
            };
            var corporationLists = from corporation in corporations
                                   select new SelectListItem
                                   {
                                       Value = corporation.ID.ToString(),
                                       Text = corporation.Name
                                   };
            newListCor.AddRange(corporationLists);
            ViewBag.CorporationLists = newListCor.ToList();

            var depts = _accountDB.GetDepartmentUseAll();
            if (asc.ApprovalSecurityType.Name != "S")
            {
                var account = _accountDB.GetAccountByCode(_accountID);
                depts = depts.Where(m => m.ID == account.DepartmentID).ToList();
            }

            SelectListItem selListItemDept = new SelectListItem() { Value = "0", Text = _Language.Get("전체") };
            List<SelectListItem> newListDept = new List<SelectListItem>
            {
                selListItemDept
            };

            var deptLists = from dept in depts
                            select new SelectListItem
                            {
                                Value = dept.ID.ToString(),
                                Text = dept.DepartmentName
                                //Selected = dept.ID == vm.DepartmentID ? true : false
                            };
            newListDept.AddRange(deptLists);
            ViewBag.DepartmentList = newListDept.ToList();

            var documents = _approvalManagerDB.GetApprovalDocumentTypeUseAll();
            SelectListItem selListItem = new SelectListItem() { Value = "0", Text = _Language.Get("전체") };
            List<SelectListItem> newList = new List<SelectListItem>
            {
                selListItem
            };
            var documentLists = from document in documents
                                select new SelectListItem
                                {
                                    Value = document.ID.ToString(),
                                    Text = document.Name
                                };
            newList.AddRange(documentLists);
            ViewBag.DocumentLists = newList.ToList();
            return View();
        }

        [AjaxOnly]
        public ActionResult ApprovedDocumentsList(int? page, int? pageCount, int approvalAllCorporationID, int approvalAllDepartmentID, int approvalAllDocumentID, string searchStr, string startDateStr, string endDateStr, string sorting)
        {
            if (page == null || page == 0) { page = 1; }
            ViewBag.page = page;
            if (pageCount == null)
            {
                pageCount = 7;
            }
            ViewBag.PageCount = pageCount;

            ViewBag.ApprovalAllCorporationID = approvalAllCorporationID;
            ViewBag.ApprovalAllDepartmentID = approvalAllDepartmentID;
            ViewBag.ApprovalAllDocumentID = approvalAllDocumentID;

            var toDay = DateTime.Now;
            var endDay = Convert.ToDateTime(toDay.AddDays(1).ToShortDateString());
            var startDay = Convert.ToDateTime(toDay.AddMonths(-1).ToShortDateString());

            if (!string.IsNullOrEmpty(startDateStr))
            {
                startDay = Convert.ToDateTime(startDateStr + " 00:00:01");
            }
            ViewBag.StartDateStr = startDateStr;
            if (!string.IsNullOrEmpty(endDateStr))
            {
                endDay = Convert.ToDateTime(endDateStr + " 23:59:59");
            }
            ViewBag.EndDateStr = endDateStr;

            //문서보기 권한: SS , SC, AS , AC, D => S면 모든 부서 표시, A면 자신의 부서만 표시, D도 자신의 부서만 표시
            var asc = _approvalDB.GetApprovalSecurityTypeAccountByAccountCode(_accountID);

            var ads = _approvalDB.GetApprovalDocumentsAll();
            ads = ads.Where(m => startDay < m.RegDate && m.RegDate < endDay);

            if (!asc.IsSecurity)
            {
                ads = ads.Where(m => m.IsSecurity == 0);
            }

            switch (asc.ApprovalSecurityType.Name)
            {
                case "A":
                    var account = _accountDB.GetAccountByCode(_accountID);
                    ads = ads.Where(m => m.DepartmentID == account.DepartmentID);
                    break;
                case "D":
                    ads = ads.Where(m => m.AccountID == _accountID);
                    break;
            }

            if (approvalAllCorporationID != 0)
            {
                ads = ads.Where(m => m.CorporationID == approvalAllCorporationID);
            }

            if (approvalAllDepartmentID != 0)
            {
                ads = ads.Where(m => m.DepartmentID == approvalAllDepartmentID);
            }

            if (approvalAllDocumentID != 0)
            {
                ads = ads.Where(m => m.ApprovalDocumentTypeID == approvalAllDocumentID);
            }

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
                    case "account":
                        ads = ads.OrderBy(m => m.Account.AccountName);
                        break;
                    case "account_desc":
                        ads = ads.OrderByDescending(m => m.Account.AccountName);
                        break;
                    default:
                        ads = ads.OrderByDescending(m => m.ApprovalLine.OrderBy(p => p.OrderNo).FirstOrDefault().ApprovalLineHistory.OrderBy(w => w.RegDate).Select(w => w.RegDate));
                        break;
                }
            }
            ViewBag.Sorting = sorting;

            int totalCount = ads.Count();
            ViewBag.totalCount = totalCount;
            int pageSize = (pageCount ?? 7); // (pageCount ?? 10);
            int pageNumber = (page ?? 1);
            int maxPage = (totalCount / pageSize) + (totalCount % pageSize > 0 ? 1 : 0);
            ViewBag.MaxPage = maxPage;

            return View(ads.ToPagedList(pageNumber, pageSize));
        }

        [AjaxOnly]
        public ActionResult ApprovedDocumentView(long docID, string callType)
        {
            //참조자인 경우 참조처리
            _approvalDB.CheckRefferenceAccount(docID, _accountID);
            var doc = _approvalDB.GetApprovalDocumentByCode(docID);
            var alhs = _approvalDB.GetApprovalLineHistoriesByDocumentCode(docID);
            var alhs2 = _approvalDB.GetApprovalLineHistoriesByDocumentCode2(docID);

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
            ViewBag.Alhs2 = alhs2;
            ViewBag.CallType = callType;
            return View(doc);
        }

        [AjaxOnly]
        public ActionResult ApprovedDocumentAttachmentList(long docID, string callType, long?[] approvedDocumentIDs)
        {
            //내가작성한 문서인 경우 삭제 버튼 표시
            var doc = _approvalDB.GetApprovalDocumentByCode(docID);
            var meChk = false;
            if (doc.AccountID == _accountID)
            {
                meChk = true;
            }
            ViewBag.MeChk = meChk;

            if (approvedDocumentIDs != null)
            {
                List<long> ids = new List<long>();
                for (int i = 0; i < approvedDocumentIDs.Length; i++)
                {
                    long j = (long)approvedDocumentIDs[i];
                    ids.Add(j);
                }
                _approvalDB.AddApprovalRefference(docID, ids, _accountID);
            }
            var refDocs = _approvalDB.GetRefferenceDocumentsByParentDocumentCode(docID);
            var docs = _approvalDB.GetApprovalDocumentsByCodes(refDocs.Select(m => m.RefferenceID).ToList());
            ViewBag.Docs = docs;
            ViewBag.CallType = callType;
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
        [HttpPost]
        public string DeleteApprovalRefferenceDocument(long refID)
        {
            string result = "fail";
            _approvalDB.DeleteApprovalRefferenceDocument(refID);
            result = "success";
            return result;
        }

        [AjaxOnly]
        public ActionResult ApprovedDocumentAttachmentFiles(long docID, string callType)
        {
            var doc = _approvalDB.GetApprovalDocumentByCode(docID);
            var meChk = false;
            if (doc.AccountID == _accountID)
            {
                meChk = true;
            }
            ViewBag.MeChk = meChk;
            ViewBag.currAccountID = _accountID;

            var cmb = _webMailManager.GetCompanyMailByCode();
            //capacityLimit = 0 은 무제한용량
            ViewBag.CapacityLimit = cmb.LimitedCapacity;

            var files = _approvalDB.GetApprovalAttachmentsByDocumentCode(docID);
            ViewBag.CallType = callType;
            return View(files);
        }

        [AjaxOnly]
        [HttpPost]
        public string DeleteApprovalAttachment(long fileID)
        {
            string result = "fail";
            try
            {
                var file = _approvalDB.GetApprovalAttachmentByCode(fileID);

                string filePath = Server.MapPath(file.FilePath);
                bool existFileSurvey = System.IO.File.Exists(filePath);
                if (existFileSurvey)
                {
                    System.IO.File.Delete(filePath);
                }

                _approvalDB.DeleteApprovalAttachment(fileID);
                result = "success";
            }
            catch
            {
                result = "fail";
            }
            return result;
        }
        #endregion
        #region 파일업로드
        [AjaxOnly]
        public ActionResult FileUploader(IEnumerable<HttpPostedFileBase> fileData, int docID)
        {
            try
            {
                string fileName = "";
                foreach (var file in fileData)
                {
                    if (file != null && file.ContentLength > 0)
                    {
                        string newFileName = Path.GetFileNameWithoutExtension(file.FileName);
                        newFileName = newFileName.Replace(".", "_");
                        newFileName = Server.UrlDecode(newFileName);
                        string filExt = Path.GetExtension(file.FileName);
                        fileName = newFileName + filExt;
                        string filePath = Server.MapPath("~/UploadResource/Approval/Document_" + docID + "/" + fileName);
                        string folderPath = Server.MapPath("~/UploadResource/Approval/Document_" + docID);

                        bool exists_SubFolder = Directory.Exists(folderPath);
                        if (!exists_SubFolder)
                        {
                            Directory.CreateDirectory(folderPath);
                        }

                        bool chkExist = true;
                        int i = 0;
                        //동일명 파일이름 재구성
                        while (chkExist)
                        {
                            bool existFile = System.IO.File.Exists(filePath);//변경된 파일경로로 다시 존재하는지 체크
                            if (!existFile)
                            {
                                file.SaveAs(filePath);
                                chkExist = false;

                                var als = _approvalDB.GetApprovalLinesByDocumentCode(docID);

                                long alID = 0;
                                alID = als.Where(m => m.AccountID == _accountID).Select(m => m.ID).FirstOrDefault();
                                if (alID == 0)
                                {
                                    var alps = _approvalDB.GetApprovalParalleLineByDocumentCode(docID);
                                    var alpsID = alps.Where(m => m.AccountID == _accountID).Select(m => m.GroupID).FirstOrDefault();
                                    alID = als.Where(m => m.AccountID == alpsID).Select(m => m.ID).FirstOrDefault();

                                }
                                ApprovalAttachment aa = new ApprovalAttachment
                                {
                                    ApprovalDocumentID = docID,
                                    ApprovalLineID = alID,
                                    FileName = fileName,
                                    FilePath = "/UploadResource/Approval/Document_" + docID + "/" + fileName,
                                    FileSize = file.ContentLength,
                                    RegDate = DateTime.Now
                                };
                                _approvalDB.AddApprovalAttachment(aa);

                            }
                            i = i + 1;
                            //파일명에 _i를 더함
                            fileName = newFileName + "_" + i + filExt;
                            filePath = Server.MapPath("~/UploadResource/Approval/Document_" + docID + "/" + fileName);
                        }

                    }
                }

                Content("Success");
            }
            catch (Exception e)
            {
                var chk = e.Message;
                Content("Fail");
            }


            return Content("Success");
        }

        #endregion
        #region 파일 다운로드들
        [HttpPost]
        public FileResult DownloadZipFile(long docID)
        {
            string fpath = Server.MapPath("~/UploadResource/ApprovalTemp/Document_" + docID);

            bool exists_SubFolder = Directory.Exists(fpath);
            if (!exists_SubFolder)
            {
                Directory.CreateDirectory(fpath);
            }
            var fileName = string.Format("{0}_Files.zip", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
            var tempOutPutPath = Server.MapPath(Url.Content("/UploadResource/ApprovalTemp/Document_" + docID + "/")) + fileName;
            using (ZipOutputStream s = new ZipOutputStream(System.IO.File.Create(tempOutPutPath)))
            {
                s.SetLevel(9); // 0-9, 9 being the highest compression  

                byte[] buffer = new byte[4096];

                List<string> filePaths = new List<string>();
                filePaths = _approvalDB.GetApprovalAttachmentPathsByDocumentCode(docID);

                List<string> files = new List<string>();
                foreach (var item in filePaths)
                {
                    files.Add(Server.MapPath(item));
                }

                for (int i = 0; i < files.Count; i++)
                {
                    ZipEntry entry = new ZipEntry(Path.GetFileName(files[i]))
                    {
                        DateTime = DateTime.Now,
                        IsUnicodeText = true
                    };
                    s.PutNextEntry(entry);

                    using (FileStream fs = System.IO.File.OpenRead(files[i]))
                    {
                        int sourceBytes;
                        do
                        {
                            sourceBytes = fs.Read(buffer, 0, buffer.Length);
                            s.Write(buffer, 0, sourceBytes);
                        } while (sourceBytes > 0);
                    }
                }
                s.Finish();
                s.Flush();
                s.Close();
            }

            byte[] finalResult = System.IO.File.ReadAllBytes(tempOutPutPath);
            if (System.IO.File.Exists(tempOutPutPath))
                System.IO.File.Delete(tempOutPutPath);

            bool delFolder = Directory.Exists(fpath);
            if (delFolder)
            {
                Directory.Delete(fpath, true);
            }

            if (finalResult == null || !finalResult.Any())
                throw new Exception(String.Format("No Files found with Image"));

            return File(finalResult, "application/zip", fileName);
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
        #endregion
        #region 임시저장문서 삭제, 반려(회수)된 내가 작성한 문서 삭제
        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.삭제, DirectObject = (int)ServiceDirectObject.전자결재)]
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
            catch (Exception ex)
            {
                result = ex.ToString();
            }
            return result;
        }
        #endregion
        #region 전자결재문서 결재라인 재구성
        [AjaxOnly]
        public ActionResult ChangeApprovalLine(long docID, int corporationID)
        {
            var doc = _approvalDB.GetApprovalDocumentByCode(docID);
            var customTypeID = doc.ApprovalDocumentType.CustomType;
            ViewBag.CustomTypeID = customTypeID;

            var als = _approvalDB.GetApprovalLinesByDocumentCode(docID);
            ViewBag.DocID = docID;
            var afas = _approvalManagerDB.GetApprovalForceAccountsByDocumentTypeCode(doc.ApprovalDocumentTypeID);
            //voc1117 사업부별 필수 결재라인 구성 corporationID = 사업부ID
            afas = afas.Where(m => m.CorporationID == corporationID).ToList();
            ViewBag.ApprovalForces = afas;
            return View(als);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.삭제, DirectObject = (int)ServiceDirectObject.결재선관리)]
        public string DeleteApprovalLine(long appLineID)
        {
            string result = "fail";
            //삭제전에 물리적인 파일 및 참조시킨 문서삭제
            var filePaths = _approvalDB.GetAttachmentFilePathsByApprovalLineCode(appLineID);
            _approvalDB.DeleteApprovalLineChildTablesByApprovalLineCode(appLineID);
            //참조자인 경우 그냥 삭제, 일반결재인경우 정렬번호 재구성
            _approvalDB.DeleteApprovalLine(appLineID, true, _accountID);

            string filePath = "";
            foreach (var file in filePaths)
            {
                filePath = Server.MapPath("~" + file);
                bool existFile = System.IO.File.Exists(filePath);
                if (existFile)
                {
                    System.IO.File.Delete(filePath);
                }
            }

            result = "success";

            return result;
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.삭제, DirectObject = (int)ServiceDirectObject.결재선관리)]
        public string DeleteApprovalParalleLine(long appLineID, long docID, long corpID, long groupID)
        {
            string result = "fail";
            //삭제전에 물리적인 파일 및 참조시킨 문서삭제
            //            var filePaths = _approvalDB.GetAttachmentFilePathsByApprovalLineCode(appLineID);
            //          _approvalDB.DeleteApprovalLineChildTablesByApprovalLineCode(appLineID);
            //참조자인 경우 그냥 삭제, 일반결재인경우 정렬번호 재구성
            //  var afas = _approvalDB.GetApprovalParalleLineByDocumentCode(docTypeID).Where(m => m.GroupID == groupID).OrderBy(m => m.GroupID).ToList();

            _approvalDB.DeleteApprovalParalleLine(appLineID, true, _accountID);
            result = "success";

            if (_approvalDB.GetApprovalParalleLineByDocumentCode(docID).Count() < 1)
            {
                var ad = _approvalDB.GetApprovalDocumentByCode(docID);

                var apa = _approvalManagerDB.GetApprovalParallelAccount(ad.ApprovalDocumentTypeID);

                var apla = apa.Where(m => m.GroupID == groupID && m.CorporationID == corpID).OrderBy(m => m.GroupID).ThenBy(m => m.IsForce).ToList();

                foreach (var item in apla)
                {
                    ApprovalParalleLine ap = new ApprovalParalleLine
                    {
                        ApprovalDocumentID = docID,
                        AccountID = item.AccountID,
                        GroupID = item.GroupID,
                        IsCurrent = false,
                        IsAlternative = false,
                        IsApproval = false,
                        IsForce = item.IsForce
                    };
                    // afas.Add(ap);
                    _approvalDB.AddApprovalParalleLine(ap);
                }
                // result = "검토는 모두 삭제할 수 없습니다.";
            }
            //string filePath = "";
            //foreach (var file in filePaths)
            //{
            //    filePath = Server.MapPath("~" + file);
            //    bool existFile = System.IO.File.Exists(filePath);
            //    if (existFile)
            //    {
            //        System.IO.File.Delete(filePath);
            //    }
            //}



            return result;
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.결재선관리)]
        public string ChangeApprovalLineApprovalType(long appLineID, int appType)
        {
            string result = "fail";
            _approvalDB.ChangeApprovalLineApprovalType(appLineID, appType, true, _accountID);
            result = "success";
            return result;
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.결재선관리)]
        public string AddAccountChangeApprovalLine(long docID, int[] accountIDs, int[] appIsforce)
        {
            string result = "fail";
            _approvalDB.AddAccountChangeApprovalLine(docID, accountIDs, appIsforce,true, _accountID);
            result = "success";
            return result;
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.결재선관리)]
        public string AddAccountChangeRefApprovalLine(long docID, int[] accountIDs)
        {
            string result = "fail";
            _approvalDB.AddAccountChangeRefApprovalLine(docID, accountIDs, true, _accountID);
            result = "success";
            return result;
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.결재선관리)]
        public string SortAccountChangeApprovalLine(long currentID, int newOrderNo)
        {
            string result = "fail";
            result = _approvalDB.SortAccountChangeApprovalLine(currentID, newOrderNo, true, _accountID);
            return result;
        }
        #endregion
        #region 결재문서회수 : 내가 작성하고, 나 다음사람이 결재 안한경우, 타인이 작성하고 내가결재 한다음에 그 다음사람이 결재를 안한경우
        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.시행, DirectObject = (int)ServiceDirectObject.결재문서회수)]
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
        #region 내결재함에서 합의, 반려, 결재, 결재완료 처리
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

            if (doc.ApprovalDocumentTypeID == 7)
            {
                var auditID = _auditDB.GetMaxIDByAccountCode(_accountID);
                _auditDB.AuditDirectionChange(auditID, (int)ServiceDirectObject.개인정보);

                var vender = doc.ExpVendor.FirstOrDefault();
                string msg = "구매처등록문서 상신 =>" + "회사명 : " + vender.VendorName + " / 대표자 : " + vender.RepresentName;

                _auditDB.AuditWhereStringChange(auditID, msg);

            }

            ////검토저장
            if (!doc.IsApprovalEnd)
            {
                StringBuilder strSQL2 = new StringBuilder(1024);
                var isCurrent = _approvalDB.GetApprovalLineByCode(alID).IsCurrent ? 1 : 0;

                string _conDB2 = ConfigurationManager.ConnectionStrings["GroupwareEntities"].ConnectionString;
                if (doc.ApprovalParalleLine.Any())
                {
                    var apl = doc.ApprovalParalleLine.GroupBy(m => m.GroupID).ToList();
                    foreach (var ap in apl)
                    {
                        try
                        {
                            //검토 삭제 후 다시 설정
                            strSQL2.Append("  DELETE FROM ApprovalParalleLine WHERE ApprovalDocumentID = " + doc.ID);
                            strSQL2.Append("   AND IsApproval = 0 ");
                            strSQL2.Append("   AND IsCurrent = 0 ");
                            strSQL2.Append("   AND GroupID = " + ap.Key);
                            //strSQL2.Append("   AND AccountID != " + _accountID);
                            //strSQL2.Append("   AND AccountID NOT IN (SELECT AccountID FROM ApprovalParallelAccount WHERE ApprovalDocumentTypeID = " + doc.ApprovalDocumentTypeID + " AND GroupID = " + ap.GroupID + " AND CorporationID = " + doc.CorporationID + ")");

                            SqlHelper.ExecuteNonQuery(_conDB2, CommandType.Text, strSQL2.ToString());

                            strSQL2.Clear();

                            strSQL2.Append("  INSERT INTO ApprovalParalleLine(ApprovalDocumentID,GroupID,AccountID,IsCurrent,IsAlternative,IsApproval,DelegatorID,IsNotice,IsForce)");
                            strSQL2.Append("  SELECT " + doc.ID + ", ");
                            strSQL2.Append("         GroupID, ");
                            strSQL2.Append("         AccountID, ");
                            strSQL2.Append("         0, ");
                            strSQL2.Append("         0, ");
                            strSQL2.Append("         0, ");
                            strSQL2.Append("         0, ");
                            strSQL2.Append("         0, ");
                            strSQL2.Append("         IsForce ");
                            strSQL2.Append(" FROM ApprovalParallelAccount ");
                            strSQL2.Append(" WHERE ApprovalDocumentTypeID = " + doc.ApprovalDocumentTypeID);
                            strSQL2.Append(" AND CorporationID = " + doc.CorporationID);
                            strSQL2.Append(" AND GroupID = " + ap.Key);
                            strSQL2.Append(" AND AccountID NOT IN (SELECT AccountID FROM ApprovalLine WHERE ApprovalDocumentID = " + doc.ID + ")");
                            strSQL2.Append(" AND AccountID NOT IN (SELECT AccountID FROM ApprovalParalleLine WHERE ApprovalDocumentID = " + doc.ID + " AND GroupID=" + ap.Key + ")");

                            SqlHelper.ExecuteNonQuery(_conDB2, CommandType.Text, strSQL2.ToString());
                        }
                        catch (Exception ex)
                        {
                            Response.Write(ex.Message);
                        }

                        //var apls = _approvalManagerDB.GetApprovalParallelAccount(doc.ApprovalDocumentTypeID);
                        //apls = apls.Where(m => m.CorporationID == doc.CorporationID && m.GroupID == ap.GroupID).ToList();
                        //foreach (var item in apls)
                        //{
                        //    if(doc.ApprovalParalleLine.Where(m=> m.AccountID != item.AccountID && m.GroupID == item.GroupID).Any())
                        //    {
                        //        var IsForce = _approvalDB.GetIsForceApprovalParalleAccount(doc.ApprovalDocumentTypeID, item.GroupID, item.AccountID, doc.CorporationID) ? 1:0;

                        //        strSQL2.Append("  INSERT INTO ApprovalParalleLine(ApprovalDocumentID,GroupID,AccountID,IsCurrent,IsAlternative,IsApproval,DelegatorID,IsNotice,IsForce)");
                        //        strSQL2.Append("   VALUES(" + doc.ID + "," + item.GroupID + "," + item.AccountID + "," + isCurrent + ",0,0,0,0," + IsForce + ")");

                        //        SqlHelper.ExecuteNonQuery(_conDB2, CommandType.Text, strSQL2.ToString());

                        //    }
                        //}
                    }
                }
            }
            //List<ApprovalParalleLine> aps = new List<ApprovalParalleLine>();
            //var apls = _approvalManagerDB.GetApprovalParallelAccount(ad.ApprovalDocumentTypeID);
            //apls = apls.Where(m => m.CorporationID == ad.CorporationID).ToList();
            //if (apls != null)
            //{
            //    foreach (var item in apls)
            //    {
            //        ApprovalParalleLine ap = new ApprovalParalleLine
            //        {
            //            AccountID = item.AccountID,
            //            GroupID = item.GroupID,
            //            IsCurrent = false,
            //            IsAlternative = false,
            //            IsApproval = false,

            //            IsForce = _approvalDB.GetIsForceApprovalParalleAccount(ad.ApprovalDocumentTypeID, item.GroupID, item.AccountID, ad.CorporationID)
            //        };
            //        if (als.Where(m => m.IsCurrent && m.AccountID == item.GroupID).Count() > 0)
            //        {
            //            ap.IsCurrent = true;//다음단계가 검토인 경우 검토 대상자들 
            //            var alternativeAccountID = _approvalDB.GetAlternativeAccountIDByDelegatorID(item.AccountID);
            //            if (alternativeAccountID != 0)
            //            {
            //                ap.DelegatorID = alternativeAccountID;
            //            }
            //        }

            //        aps.Add(ap);
            //    }
            //}
            //결재선중 검토라인 결재자에 일반 결재자가 있으면 삭제
            if (_approvalDB.GetApprovalParalleLineByDocumentCode(docID).Count() > 0)
            {
                var al2 = _approvalDB.GetApprovalLinesByDocumentCode(docID);

                var alps = _approvalDB.GetApprovalParalleLineByDocumentCode(docID);

                alps = alps.Where(m => al2.Select(p => p.AccountID).Contains(m.AccountID)).ToList();
                if (alps.Any())
                {
                    var al3 = alps.FirstOrDefault();
                    DeleteApprovalParalleLine(al3.ID, doc.ID, doc.CorporationID, al3.GroupID);
                }

            }

            //결재선중 검토라인 결재자가 없으면 삭제
            if (_approvalDB.GetApprovalParalleLineByDocumentCode(docID).Count() == 0)
            {
                var al2 = _approvalDB.GetApprovalLinesByDocumentCode(docID);
                if (al2.Where(m => m.ApprovalType == 6).Any())
                {
                    var al3 = al2.Where(m => m.ApprovalType == 6).FirstOrDefault();
                    DeleteApprovalLine(al3.ID);
                }
            }

            //개인결재함이 없는경우 자동생성
            var aabs = _approvalDB.GetApprovalAccountBoxesByAccountCode(_accountID);

            //문서회수가 일어나면 커런트 값이 변경되므로 최우선적으로 문서결재 커런트를 확인해야함
            var al = _approvalDB.GetApprovalLineByCode(alID);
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
                                    if (_serverType != "LOCAL")
                                    {
                                        chk = WebServiceCreateVendor(docID, customType, 0, al.ApprovalType, 0);
                                        if (chk != "success")
                                        {
                                            result = chk;
                                        }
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

        #region 아래 소스는 박상선부장이 라이브에 커스텀전자결재문서 처리시 테스트 하는 문서임
        public string SendDocumentTest(long docID)
        {
            string result = "fail";
            var doc = _approvalDB.GetApprovalDocumentByCode(docID);
            result = WebServiceCreateVendor(docID, 5, 4, 5, 0, "");
            result = "success";
            return result;
        }
        #endregion

        #endregion
        #region 전자결재 설정
        [AjaxOnly]
        public ActionResult Configuration()
        {
            return View();
        }

        [AjaxOnly]
        public ActionResult ApprovalLineTab()
        {
            int firstID = _approvalDB.GetFirstApprovalLineManagementIDByAccountID(_accountID);
            ViewBag.FirstID = firstID;
            return View();
        }

        [AjaxOnly]
        public ActionResult ApprovalPersonalLineList()
        {
            var alms = _approvalDB.GetApprovalLineManagementsByAccountID(_accountID);
            return View(alms);
        }

        [AjaxOnly]
        public ActionResult ApprovalPersonalLineView(int approvalLineManagementID)
        {
            var alm = _approvalDB.GetApprovalLineManagementByCode(approvalLineManagementID);

            var account = _accountDB.GetAccountByCode(_accountID);
            ViewBag.Account = account;

            return View(alm);
        }

        [AjaxOnly]
        public ActionResult CreatePersonalApprovalLine()
        {
            ApprovalLineManagement alm = new ApprovalLineManagement
            {
                AccountID = _accountID
            };
            var account = _accountDB.GetAccountByCode(_accountID);
            ViewBag.Account = account;
            return View(alm);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.생성, DirectObject = (int)ServiceDirectObject.결재선관리)]
        public ActionResult CreatePersonalApprovalLine(ApprovalLineManagement alm, int[] appLineAccounts, int[] approvalTypes, int[] appLineRefAccounts)
        {
            if (ModelState.IsValid)
            {
                AddApprovalLineManagement(alm, appLineAccounts, approvalTypes, appLineRefAccounts);//내부 재사용 메서드

                string s = "approvalCallApprovalPersonalLineListWithApprovalPersonalLineView(" + alm.ID + ");";
                return JavaScript(s);
            }

            var account = _accountDB.GetAccountByCode(_accountID);
            ViewBag.Account = account;

            ViewBag.AppLineAccounts = appLineAccounts;
            ViewBag.ApprovalTypes = approvalTypes;
            ViewBag.AppLineRefAccounts = appLineRefAccounts;
            return View(alm);
        }

        [AjaxOnly]
        public ActionResult ApprovalLineAccount(int?[] approvalAccountIDs, int?[] approvalTypes)
        {
            List<Account> accounts = new List<Account>();
            if (approvalAccountIDs != null && approvalAccountIDs.Length > 0)
            {
                int[] chkIDs = approvalAccountIDs.Cast<int>().ToArray();
                List<int> ids = new List<int>(chkIDs);

                var meID = ids.Where(m => m == _accountID).FirstOrDefault();
                ids.Remove(meID);

                accounts = _accountDB.GetAccountsByCodes2(ids);
            }

            ViewBag.ApprovalTypes = approvalTypes;

            return View(accounts);
        }

        [AjaxOnly]
        public ActionResult ApprovalRefLineAccount(int?[] appLineRefAccounts)
        {
            List<Account> accounts = new List<Account>();
            if (appLineRefAccounts != null && appLineRefAccounts.Length > 0)
            {
                int[] chkIDs = appLineRefAccounts.Cast<int>().ToArray();
                List<int> ids = new List<int>(chkIDs);
                accounts = _accountDB.GetAccountsByCodes2(ids);
            }
            return View(accounts);
        }

        [AjaxOnly]
        public ActionResult EditPersonalApprovalLine(int approvalLineManagementID)
        {
            var alm = _approvalDB.GetApprovalLineManagementByCode(approvalLineManagementID);

            var account = _accountDB.GetAccountByCode(_accountID);
            ViewBag.Account = account;

            //배열로 재구성
            var alss = alm.ApprovalLineSet.Where(m => m.ApprovalType != 1).OrderBy(m => m.OrderNo).ToList();
            var alssRef = alm.ApprovalLineSet.Where(m => m.ApprovalType == 1).OrderBy(m => m.Account.Position.OrderNo).ToList();

            ViewBag.AppLineAccounts = alss.Select(m => m.AccountID).ToArray();
            ViewBag.ApprovalTypes = alss.Select(m => m.ApprovalType).ToArray();
            ViewBag.AppLineRefAccounts = alssRef.Select(m => m.AccountID).ToArray();

            return View(alm);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.결재선관리)]
        public ActionResult EditPersonalApprovalLine(ApprovalLineManagement alm, int[] appLineAccounts, int[] approvalTypes, int[] appLineRefAccounts)
        {
            if (ModelState.IsValid)
            {
                for (var i = 0; i < approvalTypes.Length; i++)
                {
                    if (approvalTypes[i] == 4 || approvalTypes[i] == 5)
                    {
                        if (approvalTypes.Length == (i + 1))
                        {
                            approvalTypes[i] = 5;
                        }
                        else
                        {
                            approvalTypes[i] = 4;
                        }
                    }
                }


                //배열값을 레코드형태로 변환하여 수정처리
                _approvalDB.EditApprovalLineManagement(alm, appLineAccounts, approvalTypes, appLineRefAccounts, true, _accountID);
                string s = "approvalCallApprovalPersonalLineListWithApprovalPersonalLineView(" + alm.ID + ");";
                return JavaScript(s);
            }

            var account = _accountDB.GetAccountByCode(_accountID);
            ViewBag.Account = account;

            ViewBag.AppLineAccounts = appLineAccounts;
            ViewBag.ApprovalTypes = approvalTypes;
            ViewBag.AppLineRefAccounts = appLineRefAccounts;
            return View(alm);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.삭제, DirectObject = (int)ServiceDirectObject.결재선관리)]
        public int DeletePersonalApprovalLine(int approvalLineManagementID)
        {
            int firstID = 0;
            _approvalDB.DeletePersonalApprovalLine(approvalLineManagementID, true, _accountID);
            firstID = _approvalDB.GetFirstApprovalLineManagementIDByAccountID(_accountID);
            return firstID;
        }

        [AjaxOnly]
        public ActionResult ApprovalAlertTab()
        {
            var aa = _approvalManagerDB.GetApprovalAlertByAccountID(_accountID);
            return View(aa);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.알림설정)]
        public void ChangeApprovalAlert(bool isMail, bool isMessage, int appType)
        {
            _approvalManagerDB.ChangeApprovalAlert(isMail, isMessage, appType, _accountID, true, _accountID);
        }

        [AjaxOnly]
        public ActionResult AlternativeTab()
        {
            return View();
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.생성, DirectObject = (int)ServiceDirectObject.대리결재)]
        public string CreateApprovalAlternative(DateTime startDate, DateTime endDate, int accountID)
        {
            string result = "fail";

            string startDayStr = startDate.ToString("yyyy-MM-dd 00:00:01");
            string endDayStr = endDate.ToString("yyyy-MM-dd 23:59:59");
            ApprovalAlternative aa = new ApprovalAlternative
            {
                AccountID = accountID,
                StartDate = Convert.ToDateTime(startDayStr),
                EndDate = Convert.ToDateTime(endDayStr),
                Delegator = _accountID
            };

            var toDay = DateTime.Now;
            if (aa.StartDate.Year == toDay.Year && aa.StartDate.Month == toDay.Month && aa.StartDate.Day == toDay.Day)
            {
                aa.StartDate = toDay;
            }

            //대결직원이 이미 대결자로 지정되어 있는지 확인
            result = _approvalDB.AddApprovalAlternative(aa, true, _accountID);

            return result;
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.대리결재)]
        public string StopApprovalAlternative(int alternativeID)
        {
            string result = "fail";
            _approvalDB.StopApprovalAlternative(alternativeID, true, _accountID);
            result = "success";
            return result;
        }

        [AjaxOnly]
        public ActionResult ApprovalAlternativeList(int? page)
        {
            var aas = _approvalDB.GetApprovalAlternativesByAccountCode(_accountID);

            int totalCount = aas.Count();
            ViewBag.totalCount = totalCount;
            int pageSize = 10; // (pageCount ?? 10);
            int pageNumber = (page ?? 1);
            int maxPage = (totalCount / pageSize) + (totalCount % pageSize > 0 ? 1 : 0);
            ViewBag.MaxPage = maxPage;

            return View(aas.ToPagedList(pageNumber, pageSize));
        }

        [AjaxOnly]
        public ActionResult ApprovalAlternativeAccountView(int? accountID)
        {
            int aID = 0;
            if (accountID != null)
            {
                aID = (int)accountID;
            }
            var account = _accountDB.GetAccountByCode(aID);
            return View(account);
        }

        #endregion

        public ActionResult ApprovalLineView(long docID)
        {
            var applines = _approvalDB.GetApprovalLinesByDocumentCode(docID);
            return View(applines);
        }

        #region 첫번째 결재시 문서별 / 금액제한 필수결재자 Validate
        [AjaxOnly]
        public string CheckLimitAmount(long docID, long alID, int?[] appLineAccounts, int?[] appTypes, int? docType, string etcData, int corporationID, int docTypeID)
        {
            string result = "success";
            decimal totalAmt = 0;
            //1. 해당 문서의 총금액[부가세 포함금액]을 얻는다
            //2. 총금액보다 같거나 작은 가장큰 금액의 제한과 결재자 리스트를 얻는다
            //3. 2항의 결재자가 본 문서의 결재라인에 없다면 필수 처리한다.
            //docID = 0 : ActiveApproval Call, CreateDocument
            //alID = 0 : EditApprovalDocument,CreateDocument
            //docID != 0 : EditApprovalDocument

            //월마감관리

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
                    if (tempAccount != null)
                    {
                        totalAmt = _customApprovalDB.GetApprovalTempAmountByCode(tempAccount.ID, docType.Value, etcData);
                        if (totalAmt > 0)
                        {
                            //appType = 1:참조/2:합의/4:결재/5:결재완료 를 의미
                            //var appDocType = _customApprovalDB.GetApprovalTypeByDocType(docType.Value);                            

                            if (docTypeID != 2022)
                            {
                                var anas = _customApprovalDB.GetNecessaryAccountByCode(totalAmt, docTypeID, corporationID);

                                if (anas != null)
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
                                        result = _Language.Get("결재요청시 4") + " " + limitAmtStr + _Language.Get("원 이상일 경우") + " [ " + alertStr + " ] " + _Language.Get("가 포함되어야 합니다") + "\n" + _Language.Get("임시 저장 후 결재선 재구성 하여 상신 바랍니다");
                                    }
                                }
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
                        int tempType = appDoc.ApprovalDocumentType.CustomType - 1;
                        var tempAccount = _vendorDB.GetExpTempAccountByAccountCode(appDoc.AccountID, tempType);
                        if (tempAccount != null)
                        {
                            totalAmt = _customApprovalDB.GetApprovalTempAmountByCode(tempAccount.ID, docType.Value, etcData);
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

        #region 웹서비스 전송
        // reCall : 회수여부 확인
        //지급기안서는 회수될때 D365에 삭제로직 추가해 준다.
        private string WebServiceCreateVendor(long docID, int customType, int tempType, int approvalType, int reCall, string etcData = "")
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
                    return chk;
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
                                    chk = WebServiceMakeBill(callContext, client, docID, etcData);
                                }
                                else
                                {
                                    chk = WebServiceCheckBill(callContext, client, docID, -1, etcData);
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
                                chk = WebServiceCheckBill(callContext, client, 0, tempType, etcData);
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
                if (ev.RetailGroupID == 1)
                {
                    request._RetailGroup = "";
                }
                else
                {
                    request._RetailGroup = ev.ExpRetailGroup.Lineofbusinessid;
                }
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
                            try
                            {
                                request2._AccountNum = NGI.Common.Helpers.Encrypts.DecryptByAES256(ev.AccountNum);
                            }catch
                            {
                                request2._AccountNum = ev.AccountNum;
                            }
                            
                            //request2._AccountNum = ev.AccountNum;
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
        private string WebServiceCheckBill(DTIRWebService.CallContext callContext, DTIRWebService.DT_EAClient client, long docID, int tempType, string etcDat = "")
        {
            String RESULT = "";

            var channel = client.InnerChannel;

            string chk = "success";//validation Return 값    
            chk = WebServiceCheckBillDelete(callContext, client, docID, tempType);

            chk = "success";

            //프로시저 호출 docID, tempAccountID
            int tempAccountID = _generalDB.GetExpTempAccountID(_accountID, tempType);
            var adPA = _generalDB.GetExpGeneralPMA(_accountID, tempAccountID, docID);
            var adPM = _generalDB.GetExpGeneralPM(_accountID, tempAccountID, docID, etcDat);


            foreach (var iCheck in adPM)
            {
                if (iCheck.LimitCheck == 1)
                {

                    chk = _Language.Get("외화환산금액과 입력한 원화금액이 다릅니다. 입력된 원화 금액을 수정해 주시기 바랍니다");

                    //"_Language.Get("결산이 마감 되었습니다");
                    //break;
                    return chk;
                }
                if (iCheck.LimitCheck == 2)
                {

                    chk = _Language.Get("입력된 Cost Center 의Business Area 가 동일하지 않습니다");

                    //"_Language.Get("결산이 마감 되었습니다");
                    //break;
                    return chk;
                }
            }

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
        private string WebServiceMakeBill(DTIRWebService.CallContext callContext, DTIRWebService.DT_EAClient client, long docID, string etcData = "")
        {
            String RESULT = "";

            var channel = client.InnerChannel;

            string chk = "success";//validation Return 값
            chk = WebServiceCheckBillDelete(callContext, client, docID, -1);
            chk = "success";

            var docExp = _approvalDB.GetApprovalDocumentByCode(docID);
            var adPA = _generalDB.GetExpGeneralPMA(_accountID, 0, docID);
            var adPM = _generalDB.GetExpGeneralPM(_accountID, 0, docID, etcData);

            //foreach (var iCheck in adPM)
            //{
            //    if (iCheck.LimitCheck == 1)
            //    {
            //        chk = "회계마감";
            //        //break;
            //        return chk;
            //    }
            //}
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
                    default:
                        chk = _Language.Get("알수없는 오류");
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

        #region 대쉬보드UI
        [AjaxOnly]
        public ActionResult DashBoard()
        {
            return View();
        }

        [AjaxOnly]
        public ActionResult DashBoardApprovalDocList(string boxType, int boxID)
        {
            ViewBag.BoxType = boxType;
            ViewBag.BoxID = boxID;
            var ads = _approvalDB.GetApprovalDocumentsByBoxType(boxType, boxID, _accountID);
            var list = ads.Skip(0).Take(18).ToList();
            return View(list);
        }
        #endregion

    }
}