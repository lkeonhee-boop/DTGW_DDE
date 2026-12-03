using NGI.Common.Resources;
using NGI.Common.Enums;
using NGI.Core.WebInterfaces;
using NGI.Core.Models;
using NGI.Web.Filters;
using PagedList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using OfficeOpenXml;
using System.Drawing;
using System.Text;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using Wind.Framework.Data;

namespace NGI.Web.Controllers
{
    [LoginCheck]
    public class ExpApprovalController : BaseController
    {
        private readonly IServiceAuth _authDB;
        private readonly IApproval _approvalDB;
        private readonly IAccount _accountDB;
        private readonly IApprovalManager _approvalManagerDB;
        private readonly IServiceAudit _auditDB;
        List<int> ApprovalTypeNotID = new List<int>()  //예외 권한 조회 문서Type ID
        {
            4,8,9,10,12,1015,14
        };

        public ExpApprovalController(IServiceAuth authDB, IApproval approvalDB, IAccount accountDB, IApprovalManager approvalManagerDB, IServiceAudit auditDB)
        {
            _authDB = authDB;
            _approvalDB = approvalDB;
            _accountDB = accountDB;
            _approvalManagerDB = approvalManagerDB;
            _auditDB = auditDB;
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
            var chkCorporation = _approvalDB.CheckExistCorporationByAccountCode(_accountID);
            ViewBag.ChkCorporation = chkCorporation;
            return View();
        }

        #region 진행중인 문서 텝
        [AjaxOnly]
        public ActionResult ApprovalTab()
        {
            var account = _accountDB.GetAccountByCode(_accountID);

            var CorporationList = new List<SelectListItem>();

            int intJTD = 4;
            int intLTE = 1;
            int intHCS = 2;
            int idx = 0;

            CorporationList.Insert(idx, new SelectListItem { Value = "0", Text = _Language.Get("전체"), Selected = true });
            idx++;

            if (account.IsJDT == true || account.IsLTE == true || account.IsHCS == true)
            {

                //드림타워권한
                if (account.IsJDT == true)
                {
                    CorporationList.Insert(idx, new SelectListItem { Value = intJTD.ToString(), Text = "Jeju Dream Tower", Selected = false });
                    idx++;
                }

                //LT Entertainment 권한
                if (account.IsLTE == true)
                {
                    CorporationList.Insert(idx, new SelectListItem { Value = intLTE.ToString(), Text = "LT Entertainment", Selected = false });
                    idx++;
                }

                //Han Collection Seoul 권한
                if (account.IsHCS == true)
                {
                    CorporationList.Insert(idx, new SelectListItem { Value = intHCS.ToString(), Text = "Han Collection Seoul", Selected = false });
                }
            }

            ViewBag.CorporationLists = CorporationList.ToList();

            return View();
        }

        [AjaxOnly]
        public ActionResult ApprovalList(int? page, int? pageCount, string searchStr, string sorting, string isSecurity, string CorporationID)
        {
            if (page == null || page == 0) { page = 1; }
            ViewBag.page = page;
            if (pageCount == null)
            {
                pageCount = 10;
            }
            ViewBag.PageCount = pageCount;

            ViewBag.CorporationID = CorporationID;

            var ads = _approvalDB.GetApprovalDocumentsIngAll();

            var account = _accountDB.GetAccountByCode(_accountID);

            //사업부문서조회권한체크
            int intJTD = 0;
            int intLTE = 0;
            int intHCS = 0;

            if (account.IsJDT == true)
            {
                intJTD = 4;
            }
            if (account.IsLTE == true)
            {
                intLTE = 1;
            }
            if (account.IsHCS == true)
            {
                intHCS = 2;
            }
            if (string.IsNullOrEmpty(CorporationID))
            {
                ads = ads.Where(m => m.CorporationID == intJTD || m.CorporationID == intLTE || m.CorporationID == intHCS);
            }
            else
            {
                int CorpID = Convert.ToInt32(CorporationID);

                if (CorpID == 0)
                {
                    ads = ads.Where(m => m.CorporationID == intJTD || m.CorporationID == intLTE || m.CorporationID == intHCS);
                }
                else
                {
                    ads = ads.Where(m => m.CorporationID == CorpID);
                }
            }

            if (!string.IsNullOrEmpty(searchStr))
            {
                ads = ads.Where(m => m.Title.Contains(searchStr) || m.TextContent.Contains(searchStr) || m.DocumentNo.Contains(searchStr) || m.Account.AccountName.Contains(searchStr) || m.ApprovalLine.Where(p => p.Account.AccountName.Contains(searchStr)).Any());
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
                        ads = ads.Where(m => m.IsSecurity == 2 && (m.ApprovalLine.Where(p => p.AccountID == account.ID).Any() || m.ApprovalParalleLine.Where(p => p.AccountID == account.ID).Any()));
                        break;
                }
            }
            else
            {
                ads = ads.Where(m => (m.IsSecurity == 2 && m.ApprovalLine.Where(p => p.AccountID == account.ID).Any() || m.ApprovalParalleLine.Where(p => p.AccountID == account.ID).Any()) || m.IsSecurity == 0 || m.IsSecurity == 1);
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
                    case "regDate":
                        ads = ads.OrderBy(m => m.RegDate);
                        break;
                    case "regDate_desc":
                        ads = ads.OrderByDescending(m => m.RegDate);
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
            return View(doc);
        }
        #endregion

        #region 결재완료된 문서 텝
        [AjaxOnly]
        public ActionResult ApprovedTab()
        {
            //문서리스트

            //문서보기 권한: SS , SC, AS , AC, D => S면 모든 부서 표시, A면 자신의 부서만 표시, D도 자신의 부서만 표시
            var asc = _approvalDB.GetApprovalSecurityTypeAccountByAccountCode(_accountID);

            var account = _accountDB.GetAccountByCode(_accountID);
            ViewBag.Email = account.Email;

            var CorporationList = new List<SelectListItem>();

            int intJTD = 4;
            int intLTE = 1;
            int intHCS = 2;
            int idx = 0;

            CorporationList.Insert(idx, new SelectListItem { Value = "0", Text = _Language.Get("전체"), Selected = true });
            idx++;

            if (account.IsJDT == true || account.IsLTE == true || account.IsHCS == true)
            {
                //드림타워권한
                if (account.IsJDT == true)
                {
                    CorporationList.Insert(idx, new SelectListItem { Value = intJTD.ToString(), Text = "Jeju Dream Tower", Selected = false });
                    idx++;
                }

                //LT Entertainment 권한
                if (account.IsLTE == true)
                {
                    CorporationList.Insert(idx, new SelectListItem { Value = intLTE.ToString(), Text = "LT Entertainment", Selected = false });
                    idx++;
                }

                //Han Collection Seoul 권한
                if (account.IsHCS == true)
                {
                    CorporationList.Insert(idx, new SelectListItem { Value = intHCS.ToString(), Text = "Han Collection Seoul", Selected = false });
                }
            }

            ViewBag.CorporationLists = CorporationList.ToList();

            //  var depts = _accountDB.GetDepartmentUseAll();
            //if (asc.ApprovalSecurityType.Name != "S")
            //{
            //    depts = depts.Where(m => m.ID == account.DepartmentID).ToList();
            //}

            SelectListItem selListItemDept = new SelectListItem() { Value = "0", Text = _Language.Get("전체") };
            List<SelectListItem> newListDept = new List<SelectListItem>
            {
                selListItemDept
            };

            //var deptLists = from dept in depts
            //              select new SelectListItem
            //            {
            //              Value = dept.ID.ToString(),
            //            Text = dept.DepartmentName
            //Selected = dept.ID == vm.DepartmentID ? true : false
            //      };
            //newListDept.AddRange(deptLists);
            ViewBag.DepartmentList = newListDept.ToList();

            var documents = _approvalManagerDB.GetApprovalDocumentTypeUseAll();
            //if(account.AccountGroup.AccountGroupName.Contains("Tax"))  //그룹명 Tax
            if (account.AccountGroup.ID == 1016)
            {
                documents = documents.Where(m => ApprovalTypeNotID.Contains(m.ID)).ToList();
            }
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

            //문서상태설정
            //문서상태 추가(반려) -LKH

            List<SelectListItem> DocuStatusLists = new List<SelectListItem>();

            DocuStatusLists.Insert(0, new SelectListItem { Value = "9", Text = _Language.Get("전체"), Selected = true });
            DocuStatusLists.Insert(1, new SelectListItem { Value = "0", Text = _Language.Get("진행"), Selected = false });
            DocuStatusLists.Insert(2, new SelectListItem { Value = "1", Text = _Language.Get("완료"), Selected = false });
            DocuStatusLists.Insert(3, new SelectListItem { Value = "3", Text = _Language.Get("반려"), Selected = false });
            ViewBag.DocuStatusLists = DocuStatusLists.ToList();


            return View();
        }
        [AjaxOnly]
        public string DepartmentSelector(int corID)
        {
            string strReturn = "";
            string parentID = "";
            var depts = _accountDB.GetDepartmentUseAll();
            /*
                intJTD = 4; //제주
            }
            if (account.IsLTE == true)
            {
                intLTE = 1;
            }
            if (account.IsHCS == true)
            {
                intHCS = 2;
            */
            try
            {
                ///LIVE
                switch (corID)
                {
                    case 4:
                        parentID = depts.Where(m => m.ParentID == 367 && m.DepartmentName.Contains("Shared")).FirstOrDefault().DirectLine;  //제주
                        break;
                    case 1:
                        parentID = depts.Where(m => m.ParentID == 368 && m.DepartmentName == "Casino").FirstOrDefault().DirectLine;   //LTE
                        break;
                    case 2:
                        parentID = depts.Where(m => m.ParentID == 367 && m.DepartmentName.Contains("HAN")).FirstOrDefault().DirectLine;  //HCS
                        break;
                    default:
                        parentID = "9999";
                        break;
                }

                // QA
                //switch (corID)
                //{
                //    case 4:
                //        parentID = depts.Where(m => m.ParentID == 367 && m.DepartmentName.Contains("Shared")).FirstOrDefault().DirectLine;  //제주
                //        break;
                //    case 1:
                //        parentID = depts.Where(m => m.ParentID == 367 && m.DepartmentName == "Casino").FirstOrDefault().DirectLine;   //LTE
                //        break;
                //    case 2:
                //        parentID = depts.Where(m => m.TreeLevel == 1 && m.DepartmentName.Contains("Retail")).FirstOrDefault().DirectLine;  //HCS
                //        break;
                //    default:
                //        parentID = "9999";
                //        break;
                //}

                foreach (var item in depts)
                {
                    if (item.DirectLine.Contains(parentID))
                    {
                        strReturn = strReturn + item.ID + ";" + item.DepartmentName + "[Dv}";
                    }
                }
            }
            catch { }

            return strReturn;
        }
        [AjaxOnly]
        public ActionResult ApprovedList(int? page, int? pageCount, int approvalAllCorporationID, int approvalAllDepartmentID, int approvalAllDocumentID, int approvalAllDocuStatus, string searchStr, string startDateStr, string endDateStr, string sorting, string isSecurity, string accountName, string docNo)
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
            ViewBag.approvalAllDocuStatus = approvalAllDocuStatus;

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

            var ads = _approvalDB.GetSaupbuApprovalDocumentsAll();
            ads = ads.Where(m => startDay < m.RegDate && m.RegDate < endDay);
            var account = _accountDB.GetAccountByCode(_accountID);

            //  if (account.AccountGroup.AccountGroupName.Contains("Tax"))  //그룹명 Tax
            if (account.AccountGroup.ID == 1016)
            {
                ads = ads.Where(m => ApprovalTypeNotID.Contains(m.ApprovalDocumentTypeID));
            }


            int totalCount2 = ads.Count();

            //문서상태별
            if (approvalAllDocuStatus == 0)
            {
                List<long> returunIDs = new List<long>();
                //foreach (var id in ads)
                //{

                //    var lastApp = _approvalDB.GetApprovalLineHistoriesExByDocumentCode(id.ID).OrderByDescending(m => m.ID).FirstOrDefault();
                //    //lastApp = lastApp.OrderByDescending(m => m.ID).FirstOrDefault();
                //    if (lastApp != null)
                //    {
                //        if (lastApp.ApprovalTypeID == 3)
                //        {
                //            returunIDs.Add(id.ID);
                //        }
                //    }
                //}
                string _conDB2 = ConfigurationManager.ConnectionStrings["GroupwareEntities"].ConnectionString;

                StringBuilder strSQL2 = new StringBuilder(1024);


                strSQL2.Append("  SELECT A.ID  ");
                strSQL2.Append("FROM Approvaldocument A ");
                strSQL2.Append("               JOIN(");
                strSQL2.Append("           SELECT B.ApprovalDocumentID, Max(C.ID) as ID");
                strSQL2.Append("            FROM ApprovalLine B");
                strSQL2.Append("            JOIN ApprovalLineHistory C ON B.ID = C.ApprovalLineID");
                strSQL2.Append("            WHERE  C.ID = (SELECT Max(ID) FROM ApprovalLineHistory A WHERE ApprovalLineID = B.ID)");
                strSQL2.Append("            Group By  B.ApprovalDocumentID) B ON A.ID = B.ApprovalDocumentID");
                strSQL2.Append("    JOIN ApprovalLineHistory C ON C.ID = B.ID");
                strSQL2.Append(" WHERE A.IsSaveTemporary = 0");
                strSQL2.Append("     AND A.IsApprovalEnd = 0");
                strSQL2.Append("     AND C.ApprovalTypeID = 3");
                strSQL2.Append("     AND A.RegDate > '" + startDateStr + "'");
                strSQL2.Append("     AND A.RegDate < '" + endDateStr + "'");

                SqlDataReader reader = SqlHelper.ExecuteReader(_conDB2, CommandType.Text, strSQL2.ToString());

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        returunIDs.Add(Convert.ToInt64(reader["ID"]));
                    }
                }
                reader.Close();

                ads = ads.Where(m => m.IsApprovalEnd == false && !returunIDs.Contains(m.ID));
            }

            if (approvalAllDocuStatus == 1)
            {
                ads = ads.Where(m => m.IsApprovalEnd == (approvalAllDocuStatus != 0));
            }

            //반려일경우 
            if (approvalAllDocuStatus == 3)
            {
                List<long> returunIDs = new List<long>();
                //foreach (var id in ads)
                //{

                //    var lastApp = _approvalDB.GetApprovalLineHistoriesExByDocumentCode(id.ID).OrderByDescending(m => m.ID).FirstOrDefault();
                //    //lastApp = lastApp.OrderByDescending(m => m.ID).FirstOrDefault();
                //    if (lastApp != null)
                //    {
                //        if (lastApp.ApprovalTypeID == 3)
                //        {
                //            returunIDs.Add(id.ID);
                //        }                      
                //    }
                //}
                string _conDB2 = ConfigurationManager.ConnectionStrings["GroupwareEntities"].ConnectionString;

                StringBuilder strSQL2 = new StringBuilder(1024);


                strSQL2.Append("  SELECT A.ID  ");
                strSQL2.Append("FROM Approvaldocument A ");
                strSQL2.Append("               JOIN(");
                strSQL2.Append("           SELECT B.ApprovalDocumentID, Max(C.ID) as ID");
                strSQL2.Append("            FROM ApprovalLine B");
                strSQL2.Append("            JOIN ApprovalLineHistory C ON B.ID = C.ApprovalLineID");
                strSQL2.Append("            WHERE  C.ID = (SELECT Max(ID) FROM ApprovalLineHistory A WHERE ApprovalLineID = B.ID)");
                strSQL2.Append("            Group By  B.ApprovalDocumentID) B ON A.ID = B.ApprovalDocumentID");
                strSQL2.Append("    JOIN ApprovalLineHistory C ON C.ID = B.ID");
                strSQL2.Append(" WHERE A.IsSaveTemporary = 0");
                strSQL2.Append("     AND A.IsApprovalEnd = 0");
                strSQL2.Append("     AND C.ApprovalTypeID = 3");
                strSQL2.Append("     AND A.RegDate > '" + startDateStr + "'");
                strSQL2.Append("     AND A.RegDate < '" + endDateStr + "'");

                SqlDataReader reader = SqlHelper.ExecuteReader(_conDB2, CommandType.Text, strSQL2.ToString());

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        returunIDs.Add(Convert.ToInt64(reader["ID"]));
                    }
                }
                reader.Close();

                ads = ads.Where(m => returunIDs.Contains(m.ID));
            }

            //사업부문서조회권한체크
            int intJTD = 0;
            int intLTE = 0;
            int intHCS = 0;

            if (account.IsJDT == true)
            {
                intJTD = 4;
            }
            if (account.IsLTE == true)
            {
                intLTE = 1;
            }
            if (account.IsHCS == true)
            {
                intHCS = 2;
            }
            if (approvalAllCorporationID == 0)
            {
                ads = ads.Where(m => m.CorporationID == intJTD || m.CorporationID == intLTE || m.CorporationID == intHCS);
            }
            else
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
                ads = ads.Where(m => m.Title.Contains(searchStr) || m.TextContent.Contains(searchStr));

            }
            if (!string.IsNullOrEmpty(accountName))
            {
                ads = ads.Where(m => m.Account.AccountName.Contains(accountName));
            }

            if (!string.IsNullOrEmpty(docNo))
            {
                ads = ads.Where(m => m.DocumentNo.Contains(docNo));
            }
            ViewBag.SearchStr = searchStr;
            ViewBag.accountName = accountName;
            ViewBag.docNo = docNo;


            if (isSecurity == null) isSecurity = "all";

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
                        ads = ads.Where(m => m.IsSecurity == 2 && (m.ApprovalLine.Where(p => p.AccountID == account.ID).Any() || m.ApprovalParalleLine.Where(p => p.AccountID == account.ID).Any()));
                        break;
                }
            }
            else
            {
                ads = ads.Where(m => (m.IsSecurity == 2 && m.ApprovalLine.Where(p => p.AccountID == account.ID).Any() || m.ApprovalParalleLine.Where(p => p.AccountID == account.ID).Any()) || m.IsSecurity == 0 || m.IsSecurity == 1);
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

        public FileResult ConvertorExcel(int approvalAllCorporationID, int approvalAllDepartmentID, int approvalAllDocumentID, int approvalAllDocuStatus, string searchStr, string startDateStr, string endDateStr, string sorting, string isSecurity, string accountName, string docNo)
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

            var ads = _approvalDB.GetSaupbuApprovalDocumentsAll();
            ads = ads.Where(m => startDay < m.RegDate && m.RegDate < endDay);

            int totalCount2 = ads.Count();

            var account = _accountDB.GetAccountByCode(_accountID);

            //문서상태별
            if (approvalAllDocuStatus == 0)
            {
                List<long> returunIDs = new List<long>();
                //foreach (var id in ads)
                //{

                //    var lastApp = _approvalDB.GetApprovalLineHistoriesByDocumentCode(id.ID).OrderByDescending(m => m.ID).FirstOrDefault();
                //    //lastApp = lastApp.OrderByDescending(m => m.ID).FirstOrDefault();
                //    if (lastApp != null)
                //    {
                //        if (lastApp.ApprovalTypeID == 3)
                //        {
                //            returunIDs.Add(id.ID);
                //        }
                //    }
                //}
                string _conDB2 = ConfigurationManager.ConnectionStrings["GroupwareEntities"].ConnectionString;

                StringBuilder strSQL2 = new StringBuilder(1024);


                strSQL2.Append("  SELECT A.ID  ");
                strSQL2.Append("FROM Approvaldocument A ");
                strSQL2.Append("               JOIN(");
                strSQL2.Append("           SELECT B.ApprovalDocumentID, Max(C.ID) as ID");
                strSQL2.Append("            FROM ApprovalLine B");
                strSQL2.Append("            JOIN ApprovalLineHistory C ON B.ID = C.ApprovalLineID");
                strSQL2.Append("            WHERE  C.ID = (SELECT Max(ID) FROM ApprovalLineHistory A WHERE ApprovalLineID = B.ID)");
                strSQL2.Append("            Group By  B.ApprovalDocumentID) B ON A.ID = B.ApprovalDocumentID");
                strSQL2.Append("    JOIN ApprovalLineHistory C ON C.ID = B.ID");
                strSQL2.Append(" WHERE A.IsSaveTemporary = 0");
                strSQL2.Append("     AND A.IsApprovalEnd = 0");
                strSQL2.Append("     AND C.ApprovalTypeID = 3");
                strSQL2.Append("     AND A.RegDate > '" + startDateStr + "'");
                strSQL2.Append("     AND A.RegDate < '" + endDateStr + "'");

                SqlDataReader reader = SqlHelper.ExecuteReader(_conDB2, CommandType.Text, strSQL2.ToString());

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        returunIDs.Add(Convert.ToInt64(reader["ID"]));
                    }
                }
                reader.Close();

                ads = ads.Where(m => m.IsApprovalEnd == false && !returunIDs.Contains(m.ID));

            }

            if (approvalAllDocuStatus == 1)
            {
                ads = ads.Where(m => m.IsApprovalEnd == (approvalAllDocuStatus != 0));
            }

            //반려일경우 
            if (approvalAllDocuStatus == 3)
            {
                List<long> returunIDs = new List<long>();
                //foreach (var id in ads)
                //{

                //    var lastApp = _approvalDB.GetApprovalLineHistoriesByDocumentCode(id.ID).OrderByDescending(m => m.ID).FirstOrDefault();
                //    //lastApp = lastApp.OrderByDescending(m => m.ID).FirstOrDefault();
                //    if (lastApp != null)
                //    {
                //        if (lastApp.ApprovalTypeID == 3)
                //        {
                //            returunIDs.Add(id.ID);
                //        }
                //    }
                //}
                string _conDB2 = ConfigurationManager.ConnectionStrings["GroupwareEntities"].ConnectionString;

                StringBuilder strSQL2 = new StringBuilder(1024);


                strSQL2.Append("  SELECT A.ID  ");
                strSQL2.Append("FROM Approvaldocument A ");
                strSQL2.Append("               JOIN(");
                strSQL2.Append("           SELECT B.ApprovalDocumentID, Max(C.ID) as ID");
                strSQL2.Append("            FROM ApprovalLine B");
                strSQL2.Append("            JOIN ApprovalLineHistory C ON B.ID = C.ApprovalLineID");
                strSQL2.Append("            WHERE  C.ID = (SELECT Max(ID) FROM ApprovalLineHistory A WHERE ApprovalLineID = B.ID)");
                strSQL2.Append("            Group By  B.ApprovalDocumentID) B ON A.ID = B.ApprovalDocumentID");
                strSQL2.Append("    JOIN ApprovalLineHistory C ON C.ID = B.ID");
                strSQL2.Append(" WHERE A.IsSaveTemporary = 0");
                strSQL2.Append("     AND A.IsApprovalEnd = 0");
                strSQL2.Append("     AND C.ApprovalTypeID = 3");
                strSQL2.Append("     AND A.RegDate > '" + startDateStr + "'");
                strSQL2.Append("     AND A.RegDate < '" + endDateStr + "'");

                SqlDataReader reader = SqlHelper.ExecuteReader(_conDB2, CommandType.Text, strSQL2.ToString());

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        returunIDs.Add(Convert.ToInt64(reader["ID"]));
                    }
                }
                reader.Close();
                ads = ads.Where(m => returunIDs.Contains(m.ID));
            }

            //사업부문서조회권한체크
            int intJTD = 0;
            int intLTE = 0;
            int intHCS = 0;

            if (account.IsJDT == true)
            {
                intJTD = 4;
            }
            if (account.IsLTE == true)
            {
                intLTE = 1;
            }
            if (account.IsHCS == true)
            {
                intHCS = 2;
            }
            if (approvalAllCorporationID == 0)
            {
                ads = ads.Where(m => m.CorporationID == intJTD || m.CorporationID == intLTE || m.CorporationID == intHCS);
            }
            else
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
                ads = ads.Where(m => m.Title.Contains(searchStr) || m.TextContent.Contains(searchStr));

            }
            if (!string.IsNullOrEmpty(accountName))
            {
                ads = ads.Where(m => m.Account.AccountName.Contains(accountName));

            }
            if (!string.IsNullOrEmpty(docNo))
            {
                ads = ads.Where(m => m.DocumentNo.Contains(docNo));

            }

            //if (isSecurity == null) isSecurity = "all";

            //if (isSecurity != "all")
            //{
            //    switch (isSecurity)
            //    {
            //        case "0":
            //            ads = ads.Where(m => m.IsSecurity == 0);
            //            break;
            //        case "1":
            //            ads = ads.Where(m => m.IsSecurity == 1);
            //            break;
            //        case "2":
            //            ads = ads.Where(m => m.IsSecurity == 2);
            //            ads = ads.Where(m => m.IsSecurity == 2 && (m.ApprovalLine.Where(p => p.AccountID == account.ID).Any() || m.ApprovalParalleLine.Where(p => p.AccountID == account.ID).Any()));
            //            break;
            //    }
            //}
            //else
            //{
            //    ads = ads.Where(m => (m.IsSecurity == 2 && m.ApprovalLine.Where(p => p.AccountID == account.ID).Any() || m.ApprovalParalleLine.Where(p => p.AccountID == account.ID).Any()) || m.IsSecurity == 0 || m.IsSecurity == 1);                
            //}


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

            var excelList = ads.ToList();


            var fileName = string.Format("{0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.FirstOrDefault(x => x.Name == "CardData");
                worksheet = package.Workbook.Worksheets.Add("CardData");

                var totalCount = excelList.Count();

                worksheet.Column(1).Width = 10;
                worksheet.Column(2).Width = 30;
                worksheet.Column(3).Width = 40;
                worksheet.Column(4).Width = 80;
                worksheet.Column(5).Width = 20;
                worksheet.Column(6).Width = 25;
                worksheet.Column(7).Width = 25;
                worksheet.Column(8).Width = 25;
                worksheet.Column(9).Width = 15;
                worksheet.Column(10).Width = 18;
                worksheet.Column(11).Width = 18;
                worksheet.Column(12).Width = 18;
                worksheet.Column(13).Width = 8;
                worksheet.Column(14).Width = 80;

                worksheet.Cells[1, 1].Value = "No.";
                worksheet.Cells[1, 2].Value = "문서번호";
                worksheet.Cells[1, 3].Value = "문서서식";
                worksheet.Cells[1, 4].Value = "제목";
                worksheet.Cells[1, 5].Value = "금액";
                worksheet.Cells[1, 6].Value = "작성자";
                worksheet.Cells[1, 7].Value = "작성부서";
                worksheet.Cells[1, 8].Value = "현재결재자";
                worksheet.Cells[1, 9].Value = "결재상태";
                worksheet.Cells[1, 10].Value = "문서작성일";
                worksheet.Cells[1, 11].Value = "결재요청일";
                worksheet.Cells[1, 12].Value = "결재완료일";
                worksheet.Cells[1, 13].Value = "파일No.";
                worksheet.Cells[1, 14].Value = "첨부화일";
                //worksheet.Cells[1, 12].Value = "회계일자";
                //worksheet.Cells[1, 13].Value = "증빙일자";

                worksheet.Row(1).Height = 30;
                worksheet.Row(1).Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                worksheet.Row(1).Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;
                worksheet.Row(1).Style.Font.Name = "맑은 고딕";
                //worksheet.Column(5).Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                //worksheet.Column(5).Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;

                ExcelRange cells = worksheet.Cells[1, 1, 1, 14];
                cells.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                cells.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                cells.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                cells.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                
                Color colFromHex = ColorTranslator.FromHtml("#e2efda");
                cells.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                cells.Style.Fill.BackgroundColor.SetColor(colFromHex);
                cells.Style.Font.Bold = true;
                //worksheet.View.FreezePanes(2, 6);
                var FileCnt = 0;
                int ExcelCnt = 2;

                for (int i = 2; i <= (totalCount + 1); i++)
                {
                    int j = i - 2;

                    worksheet.Row(i).Height = 20;
                    var item = excelList[j];

                    string cardSa = item.DocumentNo;
                    string curAlName = "";

                    var hList = item.ApprovalLine.Where(m => m.ApprovalLineHistory.Count() > 0).Select(m => m.ApprovalLineHistory.OrderByDescending(p => p.ID).FirstOrDefault()).ToList();
                    if (hList != null)
                    {
                        var chkLast = hList.OrderByDescending(m => m.ID).FirstOrDefault();
                        curAlName = chkLast.ApprovalType.Name;
                        if (curAlName == "결재" || curAlName == "합의")
                        {
                            curAlName = "진행";
                        }
                        else
                        {
                            if (curAlName == "최종결재")
                            {
                                curAlName = "완료";
                            }
                        }
                    }
                    var curaccountNmae = "";
                    var curac = item.ApprovalLine.Where(m => m.IsCurrent).FirstOrDefault();
                    if (curac != null)
                    {
                        curaccountNmae = curac.Account.AccountName;
                    }

                    var reqdate = "";
                    try
                    {
                        var requestAppHistory = item.ApprovalLine.Where(m => m.OrderNo == 1).Select(p => p.ApprovalLineHistory.OrderByDescending(w => w.RegDate).FirstOrDefault()).FirstOrDefault();
                        reqdate = requestAppHistory.RegDate.ToString("yyyy-MM-dd");

                    }
                    catch
                    {
                        continue;
                    }
                    int orderNo = item.ApprovalLine.Where(m => m.ApprovalType == 5).Select(m => m.OrderNo).LastOrDefault();
                    var endAppHistory = item.ApprovalLine.Where(m => m.ApprovalType == 5).Select(p => p.ApprovalLineHistory.Where(w => w.ApprovalType.IsApprovalEnd).FirstOrDefault()).FirstOrDefault();
                    string endAppDateStr = "";
                    if (endAppHistory != null)
                    {
                        endAppDateStr = endAppHistory.RegDate.ToString("yyyy-MM-dd");
                    }
                    //추가개발건 : 2023-01-02 문서별 금액표시 LKH
                    //1:지출결의서(일반, 법인카드)/Exp.(General, CorpCard), 2:지출결의서(교육,출장)/Exp.(Training,BizTrip), 5:지출결의서E-Tax(거래처)/Exp.E-Tax(Vendor), 6:지출결의서E-Tax(임직원)/Exp.E-Tax(Employee)

                    string amountStr = "-";
                    var customType = item.ApprovalDocumentType.CustomType;
                    //var acountDate = "";
                    //var appDate = "";
                    switch (customType)
                    {
                        case 1:
                            //1:지출결의서(일반, 법인카드)/Exp.(General, CorpCard)
                            var egcdAmount1 = item.ExpGeneralCard.Sum(m => m.TotalAmt);
                            var egAmount1 = item.ExpGeneral.Sum(m => m.TotalAmt);
                            //if(item.ExpGeneral.Any())
                            //{
                            //    appDate = Convert.ToDateTime(item.ExpGeneral.FirstOrDefault().AppDate).ToString("yyyy-MM-dd");
                            //    acountDate = Convert.ToDateTime(item.ExpGeneral.FirstOrDefault().AccountingDate).ToString("yyyy-MM-dd");
                            //}
                            var totalAmount1 = egcdAmount1 + egAmount1;
                            amountStr = totalAmount1.ToString("#,##0");

                            break;
                        case 2:
                            //2::지출결의서(교육,출장)/Exp.(Training,BizTrip)
                            var egcdAmount2 = item.ExpGeneralCard.Sum(m => m.TotalAmt);
                            var egAmount2 = item.ExpGeneral.Sum(m => m.TotalAmt);
                            //if (item.ExpGeneral.Any())
                            //{
                            //    appDate = Convert.ToDateTime(item.ExpGeneral.FirstOrDefault().AppDate).ToString("yyyy-MM-dd");
                            //    acountDate = Convert.ToDateTime(item.ExpGeneral.FirstOrDefault().AccountingDate).ToString("yyyy-MM-dd");
                            //}
                            var totalAmount2 = egcdAmount2 + egAmount2;
                            amountStr = totalAmount2.ToString("#,##0");
                            break;
                        case 5:
                            //5:지출결의서E-Tax(거래처)/Exp.E-Tax(Vendor)
                            var etbAmount5 = item.ExpTaxBill.Sum(m => m.TotalAmt);
                            //if (item.ExpTaxBill.Any())
                            //{
                            //    appDate = Convert.ToDateTime(item.ExpTaxBill.Select(m => m.ExpTaxList.IssueDT).FirstOrDefault()).ToString("yyyy-MM-dd");
                            //    acountDate = Convert.ToDateTime(item.ExpTaxBill.FirstOrDefault().AccountingDate).ToString("yyyy-MM-dd");
                            //}
                            var ectbAmount5 = item.ExpCustomerTaxBill.Sum(m => m.TotalAmt);
                            var totalAmount5 = etbAmount5 + ectbAmount5;
                            amountStr = totalAmount5.ToString("#,##0");
                            break;
                        case 6:
                            //6:지출결의서E-Tax(임직원)/Exp.E-Tax(Employee)
                            var eetbAmount6 = item.ExpETaxBill.Sum(m => m.TotalAmt);
                            amountStr = eetbAmount6.ToString("#,##0");
                            break;
                        case 7:
                            //7:선급금신청서 ExpPrepayment
                            var eptAmount7 = item.ExpPrepayment.Sum(m => m.Amount);
                            amountStr = eptAmount7.ToString("#,##0");
                            break;
                        case 9:
                            //9:지급기안서/Payment Approval
                            var eptAmount9 = item.ExpPaymentReq.FirstOrDefault().ExpPaymentTrans.Sum(m => m.Amountmst);
                            amountStr = eptAmount9.ToString("#,##0");
                            break;
                        case 10:
                            //10:선급금정산서/CashAdv.Settlement
                            var eaAmount10 = item.ExpAdjustment.Sum(m => m.TotalAmt);
                            amountStr = eaAmount10.ToString("#,##0");
                            break;
                    }


                    FileCnt = item.ApprovalAttachment.Count();

                    var files = item.ApprovalAttachment.ToList();

                    if (FileCnt > 0)
                    {
                        int cnt = 1;
                        foreach (var file in files)
                        {
                            worksheet.Cells[ExcelCnt, 1].Value = (i - 1).ToString();
                            worksheet.Cells[ExcelCnt, 2].Value = item.DocumentNo;
                            worksheet.Cells[ExcelCnt, 3].Value = item.ApprovalDocumentType.Name;
                            worksheet.Cells[ExcelCnt, 4].Value = item.Title;
                            worksheet.Cells[ExcelCnt, 5].Value = amountStr;
                            worksheet.Cells[ExcelCnt, 5].Style.Numberformat.Format = "#,##0";
                            worksheet.Cells[ExcelCnt, 5].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Right;
                            worksheet.Cells[ExcelCnt, 6].Value = item.Account.AccountName;
                            worksheet.Cells[ExcelCnt, 7].Value = item.Account.Department.DepartmentName;
                            worksheet.Cells[ExcelCnt, 8].Value = curaccountNmae;
                            worksheet.Cells[ExcelCnt, 9].Value = curAlName;
                            worksheet.Cells[ExcelCnt, 10].Value = item.RegDate.ToString("yyyy-MM-dd");
                            worksheet.Cells[ExcelCnt, 11].Value = reqdate;
                            worksheet.Cells[ExcelCnt, 12].Value = endAppDateStr;
                            worksheet.Cells[ExcelCnt, 13].Value = cnt.ToString();
                            worksheet.Cells[ExcelCnt, 14].Value = file.FileName;

                            cells = worksheet.Cells[ExcelCnt, 1, ExcelCnt, 14];
                            cells.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                            cells.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                            cells.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                            cells.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                            cells.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                            colFromHex = ColorTranslator.FromHtml("#ffffff");
                            cells.Style.Fill.BackgroundColor.SetColor(colFromHex);
                            cells.Style.Font.Name = "맑은 고딕";
                            ExcelCnt++;
                            cnt++;
                        }
                    }
                    else
                    {
                        worksheet.Cells[ExcelCnt, 1].Value = (i - 1).ToString();
                        worksheet.Cells[ExcelCnt, 2].Value = item.DocumentNo;
                        worksheet.Cells[ExcelCnt, 3].Value = item.ApprovalDocumentType.Name;
                        worksheet.Cells[ExcelCnt, 4].Value = item.Title;
                        worksheet.Cells[ExcelCnt, 5].Value = amountStr;
                        worksheet.Cells[ExcelCnt, 5].Style.Numberformat.Format = "#,##0";
                        worksheet.Cells[ExcelCnt, 5].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Right;
                        worksheet.Cells[ExcelCnt, 6].Value = item.Account.AccountName;
                        worksheet.Cells[ExcelCnt, 7].Value = item.Account.Department.DepartmentName;
                        worksheet.Cells[ExcelCnt, 8].Value = curaccountNmae;
                        worksheet.Cells[ExcelCnt, 9].Value = curAlName;
                        worksheet.Cells[ExcelCnt, 10].Value = item.RegDate.ToString("yyyy-MM-dd");
                        worksheet.Cells[ExcelCnt, 11].Value = reqdate;
                        worksheet.Cells[ExcelCnt, 12].Value = endAppDateStr;
                        worksheet.Cells[ExcelCnt, 13].Value = "";
                        worksheet.Cells[ExcelCnt, 14].Value = "";
                        cells = worksheet.Cells[ExcelCnt, 1, ExcelCnt, 14];
                        cells.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        cells.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        cells.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        cells.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                        cells.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        colFromHex = ColorTranslator.FromHtml("#ffffff");
                        cells.Style.Fill.BackgroundColor.SetColor(colFromHex);
                        cells.Style.Font.Name = "맑은 고딕";
                        ExcelCnt++;

                    }
                }

                var FileBytesArray = package.GetAsByteArray();
                FileResult fileResult = new FileContentResult(FileBytesArray, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
                {
                    FileDownloadName = fileName
                };
                return fileResult;
            }
        }

        #region [지출결의서용]
        public FileResult ConvertorExcel2(int approvalAllCorporationID, int approvalAllDepartmentID, int approvalAllDocumentID, int approvalAllDocuStatus, string searchStr, string startDateStr, string endDateStr, string sorting, string isSecurity, string accountName, string docNo)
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

            var ads = _approvalDB.GetSaupbuApprovalDocumentsAll();
            ads = ads.Where(m => startDay < m.RegDate && m.RegDate < endDay);

            int totalCount2 = ads.Count();

            var account = _accountDB.GetAccountByCode(_accountID);

            //문서상태별
            if (approvalAllDocuStatus == 0)
            {
                List<long> returunIDs = new List<long>();
                //foreach (var id in ads)
                //{

                //    var lastApp = _approvalDB.GetApprovalLineHistoriesByDocumentCode(id.ID).OrderByDescending(m => m.ID).FirstOrDefault();
                //    //lastApp = lastApp.OrderByDescending(m => m.ID).FirstOrDefault();
                //    if (lastApp != null)
                //    {
                //        if (lastApp.ApprovalTypeID == 3)
                //        {
                //            returunIDs.Add(id.ID);
                //        }
                //    }
                //}
                string _conDB2 = ConfigurationManager.ConnectionStrings["GroupwareEntities"].ConnectionString;

                StringBuilder strSQL2 = new StringBuilder(1024);


                strSQL2.Append("  SELECT A.ID  ");
                strSQL2.Append("FROM Approvaldocument A ");
                strSQL2.Append("               JOIN(");
                strSQL2.Append("           SELECT B.ApprovalDocumentID, Max(C.ID) as ID");
                strSQL2.Append("            FROM ApprovalLine B");
                strSQL2.Append("            JOIN ApprovalLineHistory C ON B.ID = C.ApprovalLineID");
                strSQL2.Append("            WHERE  C.ID = (SELECT Max(ID) FROM ApprovalLineHistory A WHERE ApprovalLineID = B.ID)");
                strSQL2.Append("            Group By  B.ApprovalDocumentID) B ON A.ID = B.ApprovalDocumentID");
                strSQL2.Append("    JOIN ApprovalLineHistory C ON C.ID = B.ID");
                strSQL2.Append(" WHERE A.IsSaveTemporary = 0");
                strSQL2.Append("     AND A.IsApprovalEnd = 0");
                strSQL2.Append("     AND C.ApprovalTypeID = 3");
                strSQL2.Append("     AND A.RegDate > '" + startDateStr + "'");
                strSQL2.Append("     AND A.RegDate < '" + endDateStr + "'");

                SqlDataReader reader = SqlHelper.ExecuteReader(_conDB2, CommandType.Text, strSQL2.ToString());

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        returunIDs.Add(Convert.ToInt64(reader["ID"]));
                    }
                }
                reader.Close();

                ads = ads.Where(m => m.IsApprovalEnd == false && !returunIDs.Contains(m.ID));

            }

            if (approvalAllDocuStatus == 1)
            {
                ads = ads.Where(m => m.IsApprovalEnd == (approvalAllDocuStatus != 0));
            }

            //반려일경우 
            if (approvalAllDocuStatus == 3)
            {
                List<long> returunIDs = new List<long>();
                //foreach (var id in ads)
                //{

                //    var lastApp = _approvalDB.GetApprovalLineHistoriesByDocumentCode(id.ID).OrderByDescending(m => m.ID).FirstOrDefault();
                //    //lastApp = lastApp.OrderByDescending(m => m.ID).FirstOrDefault();
                //    if (lastApp != null)
                //    {
                //        if (lastApp.ApprovalTypeID == 3)
                //        {
                //            returunIDs.Add(id.ID);
                //        }
                //    }
                //}
                string _conDB2 = ConfigurationManager.ConnectionStrings["GroupwareEntities"].ConnectionString;

                StringBuilder strSQL2 = new StringBuilder(1024);


                strSQL2.Append("  SELECT A.ID  ");
                strSQL2.Append("FROM Approvaldocument A ");
                strSQL2.Append("               JOIN(");
                strSQL2.Append("           SELECT B.ApprovalDocumentID, Max(C.ID) as ID");
                strSQL2.Append("            FROM ApprovalLine B");
                strSQL2.Append("            JOIN ApprovalLineHistory C ON B.ID = C.ApprovalLineID");
                strSQL2.Append("            WHERE  C.ID = (SELECT Max(ID) FROM ApprovalLineHistory A WHERE ApprovalLineID = B.ID)");
                strSQL2.Append("            Group By  B.ApprovalDocumentID) B ON A.ID = B.ApprovalDocumentID");
                strSQL2.Append("    JOIN ApprovalLineHistory C ON C.ID = B.ID");
                strSQL2.Append(" WHERE A.IsSaveTemporary = 0");
                strSQL2.Append("     AND A.IsApprovalEnd = 0");
                strSQL2.Append("     AND C.ApprovalTypeID = 3");
                strSQL2.Append("     AND A.RegDate > '" + startDateStr + "'");
                strSQL2.Append("     AND A.RegDate < '" + endDateStr + "'");

                SqlDataReader reader = SqlHelper.ExecuteReader(_conDB2, CommandType.Text, strSQL2.ToString());

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        returunIDs.Add(Convert.ToInt64(reader["ID"]));
                    }
                }
                reader.Close();
                ads = ads.Where(m => returunIDs.Contains(m.ID));
            }

            //사업부문서조회권한체크
            int intJTD = 0;
            int intLTE = 0;
            int intHCS = 0;

            if (account.IsJDT == true)
            {
                intJTD = 4;
            }
            if (account.IsLTE == true)
            {
                intLTE = 1;
            }
            if (account.IsHCS == true)
            {
                intHCS = 2;
            }
            if (approvalAllCorporationID == 0)
            {
                ads = ads.Where(m => m.CorporationID == intJTD || m.CorporationID == intLTE || m.CorporationID == intHCS);
            }
            else
            {
                ads = ads.Where(m => m.CorporationID == approvalAllCorporationID);
            }

            if (approvalAllDepartmentID != 0)
            {
                ads = ads.Where(m => m.DepartmentID == approvalAllDepartmentID);
            }

            //if (approvalAllDocumentID != 0)
            //{
            //    ads = ads.Where(m => m.ApprovalDocumentTypeID == approvalAllDocumentID);
            //}

            ads = ads.Where(m => m.ApprovalDocumentTypeID == 4 || m.ApprovalDocumentTypeID == 8 || m.ApprovalDocumentTypeID == 9 || m.ApprovalDocumentTypeID == 10);


            if (!string.IsNullOrEmpty(searchStr))
            {
                ads = ads.Where(m => m.Title.Contains(searchStr) || m.TextContent.Contains(searchStr));

            }
            if (!string.IsNullOrEmpty(accountName))
            {
                ads = ads.Where(m => m.Account.AccountName.Contains(accountName));

            }
            if (!string.IsNullOrEmpty(docNo))
            {
                ads = ads.Where(m => m.DocumentNo.Contains(docNo));

            }

            //if (isSecurity == null) isSecurity = "all";

            //if (isSecurity != "all")
            //{
            //    switch (isSecurity)
            //    {
            //        case "0":
            //            ads = ads.Where(m => m.IsSecurity == 0);
            //            break;
            //        case "1":
            //            ads = ads.Where(m => m.IsSecurity == 1);
            //            break;
            //        case "2":
            //            ads = ads.Where(m => m.IsSecurity == 2);
            //            ads = ads.Where(m => m.IsSecurity == 2 && (m.ApprovalLine.Where(p => p.AccountID == account.ID).Any() || m.ApprovalParalleLine.Where(p => p.AccountID == account.ID).Any()));
            //            break;
            //    }
            //}
            //else
            //{
            //    ads = ads.Where(m => (m.IsSecurity == 2 && m.ApprovalLine.Where(p => p.AccountID == account.ID).Any() || m.ApprovalParalleLine.Where(p => p.AccountID == account.ID).Any()) || m.IsSecurity == 0 || m.IsSecurity == 1);                
            //}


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

            var excelList = ads.ToList();


            var fileName = string.Format("{0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.FirstOrDefault(x => x.Name == "CardData");
                worksheet = package.Workbook.Worksheets.Add("CardData");

                var totalCount = excelList.Count();

                worksheet.Column(1).Width = 10;
                worksheet.Column(2).Width = 30;
                worksheet.Column(3).Width = 40;
                worksheet.Column(4).Width = 80;
                worksheet.Column(5).Width = 0;
                worksheet.Column(6).Width = 25;
                worksheet.Column(7).Width = 25;
                worksheet.Column(8).Width = 25;
                worksheet.Column(9).Width = 15;
                worksheet.Column(10).Width = 18;
                worksheet.Column(11).Width = 18;
                worksheet.Column(12).Width = 18;
                //법인카드
                worksheet.Column(13).Width = 25; //회계일자
                worksheet.Column(14).Width = 25; //결제일자
                worksheet.Column(15).Width = 25; //지급요청일
                worksheet.Column(16).Width = 25; //구매처
                worksheet.Column(17).Width = 25; //업종
                worksheet.Column(18).Width = 25; //통화
                worksheet.Column(19).Width = 25; //환율
                worksheet.Column(20).Width = 25; //외화금액
                worksheet.Column(21).Width = 25; //No
                worksheet.Column(22).Width = 25; //적요
                worksheet.Column(23).Width = 25; //사용자
                worksheet.Column(24).Width = 25; //카드번호
                worksheet.Column(25).Width = 25; //비용계정과목
                worksheet.Column(26).Width = 25; //공급가
                worksheet.Column(27).Width = 25; //코스트센터
                worksheet.Column(28).Width = 25; //부가세
                worksheet.Column(29).Width = 25; //비고
                worksheet.Column(30).Width = 25; //합계

                //일반
                worksheet.Column(31).Width = 25; //회계일자
                worksheet.Column(32).Width = 25; //증빙일자
                worksheet.Column(33).Width = 25; //사용자
                worksheet.Column(34).Width = 25; //통화
                worksheet.Column(35).Width = 25; //적요
                worksheet.Column(36).Width = 25; //환율
                worksheet.Column(37).Width = 25; //외화금액
                worksheet.Column(38).Width = 25; //비용계정과목
                worksheet.Column(39).Width = 25; //구매처
                worksheet.Column(40).Width = 25; //공급가액
                worksheet.Column(41).Width = 25; //비고
                worksheet.Column(42).Width = 25; //부가세
                worksheet.Column(43).Width = 25; //지급요청일
                worksheet.Column(44).Width = 25; //합계
                worksheet.Column(45).Width = 25; //코스트센터

                //계산서
                worksheet.Column(46).Width = 25; //회계일자
                worksheet.Column(47).Width = 25; //증빙일자
                worksheet.Column(48).Width = 25; //사용자
                worksheet.Column(49).Width = 25; //코스트센터
                worksheet.Column(50).Width = 25; //적요
                worksheet.Column(51).Width = 25; //구매처
                worksheet.Column(52).Width = 25; //비용계정과목
                worksheet.Column(53).Width = 25; //세금계산서발행번호
                worksheet.Column(54).Width = 25; //공급가액
                worksheet.Column(55).Width = 25; //업종
                worksheet.Column(56).Width = 25; //부가세
                worksheet.Column(57).Width = 25; //비고
                worksheet.Column(58).Width = 25; //출금액
                worksheet.Column(59).Width = 25; //지급요청일

                worksheet.Cells[1, 1].Value = "No.";
                worksheet.Cells[1, 2].Value = "문서번호";
                worksheet.Cells[1, 3].Value = "문서서식";
                worksheet.Cells[1, 4].Value = "제목";
                worksheet.Cells[1, 5].Value = "금액";
                worksheet.Cells[1, 6].Value = "작성자";
                worksheet.Cells[1, 7].Value = "작성부서";
                worksheet.Cells[1, 8].Value = "현재결재자";
                worksheet.Cells[1, 9].Value = "결재상태";
                worksheet.Cells[1, 10].Value = "문서작성일";
                worksheet.Cells[1, 11].Value = "결재요청일";
                worksheet.Cells[1, 12].Value = "결재완료일";

                worksheet.Cells[1, 13].Value = "지출결의서(카드)";
                worksheet.Cells[1, 30].Value = "지출결의서(카드)";

                worksheet.Cells[1, 31].Value = "지출결의서(일반)";
                worksheet.Cells[1, 45].Value = "지출결의서(일반)";

                worksheet.Cells[1, 46].Value = "지출결의서(계산서)";
                worksheet.Cells[1, 50].Value = "지출결의서(계산서)";


                //worksheet.Cells[1, 12].Value = "회계일자";
                //worksheet.Cells[1, 13].Value = "증빙일자";

                worksheet.Row(1).Height = 30;
                worksheet.Row(1).Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                worksheet.Row(1).Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;
                worksheet.Row(1).Style.Font.Name = "맑은 고딕";
                //worksheet.Column(5).Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                //worksheet.Column(5).Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;

                worksheet.Cells[2, 1].Value = "No.";
                worksheet.Cells[2, 2].Value = "문서번호";
                worksheet.Cells[2, 3].Value = "문서서식";
                worksheet.Cells[2, 4].Value = "제목";
                worksheet.Cells[2, 5].Value = "금액";
                worksheet.Cells[2, 6].Value = "작성자";
                worksheet.Cells[2, 7].Value = "작성부서";
                worksheet.Cells[2, 8].Value = "현재결재자";
                worksheet.Cells[2, 9].Value = "결재상태";
                worksheet.Cells[2, 10].Value = "문서작성일";
                worksheet.Cells[2, 11].Value = "결재요청일";
                worksheet.Cells[2, 12].Value = "결재완료일";

                worksheet.Cells[2, 13].Value = "회계일자";
                worksheet.Cells[2, 14].Value = "결제일자";
                worksheet.Cells[2, 15].Value = "지급요청일";
                worksheet.Cells[2, 16].Value = "구매처";
                worksheet.Cells[2, 17].Value = "업종";
                worksheet.Cells[2, 18].Value = "통화";
                worksheet.Cells[2, 19].Value = "환율";
                worksheet.Cells[2, 20].Value = "외화금액";
                worksheet.Cells[2, 21].Value = "No";
                worksheet.Cells[2, 22].Value = "적요";
                worksheet.Cells[2, 23].Value = "사용자";
                worksheet.Cells[2, 24].Value = "카드번호";
                worksheet.Cells[2, 25].Value = "비용계정과목";
                worksheet.Cells[2, 26].Value = "공급가";
                worksheet.Cells[2, 27].Value = "코스트센터";
                worksheet.Cells[2, 28].Value = "부가세";
                worksheet.Cells[2, 29].Value = "비고";
                worksheet.Cells[2, 30].Value = "합계";


                worksheet.Cells[2, 31].Value = "회계일자";
                worksheet.Cells[2, 32].Value = "증빙일자";
                worksheet.Cells[2, 33].Value = "사용자";
                worksheet.Cells[2, 34].Value = "통화";
                worksheet.Cells[2, 35].Value = "적요";
                worksheet.Cells[2, 36].Value = "환율";
                worksheet.Cells[2, 37].Value = "외화금액";
                worksheet.Cells[2, 38].Value = "비용계정과목";
                worksheet.Cells[2, 39].Value = "구매처";
                worksheet.Cells[2, 40].Value = "공급가액";
                worksheet.Cells[2, 41].Value = "비고";
                worksheet.Cells[2, 42].Value = "부가세";
                worksheet.Cells[2, 43].Value = "지급요청일";
                worksheet.Cells[2, 44].Value = "합계";
                worksheet.Cells[2, 45].Value = "코스트센터";

                worksheet.Cells[2, 46].Value = "회계일자";
                worksheet.Cells[2, 47].Value = "증빙일자";
                worksheet.Cells[2, 48].Value = "사용자";
                worksheet.Cells[2, 49].Value = "코스트센터";
                worksheet.Cells[2, 50].Value = "적요";
                worksheet.Cells[2, 51].Value = "구매처";
                worksheet.Cells[2, 52].Value = "비용계정과목";
                worksheet.Cells[2, 53].Value = "세금계산서발행번호";
                worksheet.Cells[2, 54].Value = "공급가액";
                worksheet.Cells[2, 55].Value = "업종";
                worksheet.Cells[2, 56].Value = "부가세";
                worksheet.Cells[2, 57].Value = "비고";
                worksheet.Cells[2, 58].Value = "출금액";
                worksheet.Cells[2, 59].Value = "지급요청일";
                               
                //worksheet.Cells[1, 12].Value = "회계일자";
                //worksheet.Cells[1, 13].Value = "증빙일자";

                worksheet.Row(2).Height = 30;
                worksheet.Row(2).Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                worksheet.Row(2).Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;
                worksheet.Row(2).Style.Font.Name = "맑은 고딕";

                ExcelRange cells = worksheet.Cells[1, 1, 2, 59];
                cells.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                cells.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                cells.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                cells.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;

                Color colFromHex = ColorTranslator.FromHtml("#e2efda");
                cells.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                cells.Style.Fill.BackgroundColor.SetColor(colFromHex);
                cells.Style.Font.Bold = true;

                ExcelRange mcel = worksheet.Cells[1, 13, 1, 30];
                mcel.Merge = true;

                ExcelRange mcel2 = worksheet.Cells[1, 31, 1, 45];
                mcel2.Merge = true;

                ExcelRange mcel3 = worksheet.Cells[1, 46, 1, 59];
                mcel3.Merge = true;

                ExcelRange mcel4 = worksheet.Cells[1, 1, 2, 1];
                mcel4.Merge = true;

                ExcelRange mcel5 = worksheet.Cells[1, 2, 2, 2];
                mcel5.Merge = true;

                ExcelRange mcel6 = worksheet.Cells[1, 3, 2, 3];
                mcel6.Merge = true;

                ExcelRange mcel7 = worksheet.Cells[1, 4, 2, 4];
                mcel7.Merge = true;

                ExcelRange mcel8 = worksheet.Cells[1, 5, 2, 5];
                mcel8.Merge = true;

                

                ExcelRange mcel9 = worksheet.Cells[1, 6, 2, 6];
                mcel9.Merge = true;

                ExcelRange mcel10 = worksheet.Cells[1, 7, 2, 7];
                mcel10.Merge = true;

                ExcelRange mcel11 = worksheet.Cells[1, 8, 2, 8];
                mcel11.Merge = true;

                ExcelRange mcel12 = worksheet.Cells[1, 9, 2, 9];
                mcel12.Merge = true;

                ExcelRange mcel13 = worksheet.Cells[1, 10, 2, 10];
                mcel13.Merge = true;

                ExcelRange mcel14 = worksheet.Cells[1, 11, 2, 11];
                mcel14.Merge = true;

                ExcelRange mcel15 = worksheet.Cells[1, 12, 2, 12];
                mcel15.Merge = true;

                //worksheet.View.FreezePanes(2, 6);
                var FileCnt = 0;
                int ExcelCnt = 3;

                for (int i = 3; i <= (totalCount + 2); i++)
                {
                    int j = i - 3;

                    worksheet.Row(i).Height = 20;
                    var item = excelList[j];

                    string cardSa = item.DocumentNo;
                    string curAlName = "";

                    var hList = item.ApprovalLine.Where(m => m.ApprovalLineHistory.Count() > 0).Select(m => m.ApprovalLineHistory.OrderByDescending(p => p.ID).FirstOrDefault()).ToList();
                    if (hList != null)
                    {
                        var chkLast = hList.OrderByDescending(m => m.ID).FirstOrDefault();
                        curAlName = chkLast.ApprovalType.Name;
                        if (curAlName == "결재" || curAlName == "합의")
                        {
                            curAlName = "진행";
                        }
                        else
                        {
                            if (curAlName == "최종결재")
                            {
                                curAlName = "완료";
                            }
                        }
                    }
                    var curaccountNmae = "";
                    var curac = item.ApprovalLine.Where(m => m.IsCurrent).FirstOrDefault();
                    if (curac != null)
                    {
                        curaccountNmae = curac.Account.AccountName;
                    }

                    var reqdate = "";
                    try
                    {
                        var requestAppHistory = item.ApprovalLine.Where(m => m.OrderNo == 1).Select(p => p.ApprovalLineHistory.OrderByDescending(w => w.RegDate).FirstOrDefault()).FirstOrDefault();
                        reqdate = requestAppHistory.RegDate.ToString("yyyy-MM-dd");

                    }
                    catch
                    {
                        continue;
                    }
                    int orderNo = item.ApprovalLine.Where(m => m.ApprovalType == 5).Select(m => m.OrderNo).LastOrDefault();
                    var endAppHistory = item.ApprovalLine.Where(m => m.ApprovalType == 5).Select(p => p.ApprovalLineHistory.Where(w => w.ApprovalType.IsApprovalEnd).FirstOrDefault()).FirstOrDefault();
                    string endAppDateStr = "";
                    if (endAppHistory != null)
                    {
                        endAppDateStr = endAppHistory.RegDate.ToString("yyyy-MM-dd");
                    }
                    //추가개발건 : 2023-01-02 문서별 금액표시 LKH
                    //1:지출결의서(일반, 법인카드)/Exp.(General, CorpCard), 2:지출결의서(교육,출장)/Exp.(Training,BizTrip), 5:지출결의서E-Tax(거래처)/Exp.E-Tax(Vendor), 6:지출결의서E-Tax(임직원)/Exp.E-Tax(Employee)

                    string amountStr = "-";
                    var customType = item.ApprovalDocumentType.CustomType;
                    //var acountDate = "";
                    //var appDate = "";
                    switch (customType)
                    {
                        case 1:
                        case 2:

                            FileCnt = item.ExpGeneralCard.Count();

                            var files = item.ExpGeneralCard.ToList();

                            int cnt = 1;
                            foreach (var file in files)
                            {
                                var filed = file.ExpGeneralCardDetail.ToList();
                                foreach (var dt in filed)
                                {
                                    worksheet.Cells[ExcelCnt, 1].Value = (i - 2).ToString();
                                    worksheet.Cells[ExcelCnt, 2].Value = item.DocumentNo;
                                    worksheet.Cells[ExcelCnt, 3].Value = item.ApprovalDocumentType.Name;
                                    worksheet.Cells[ExcelCnt, 4].Value = item.Title;
                                    worksheet.Cells[ExcelCnt, 5].Value = amountStr;
                                    worksheet.Cells[ExcelCnt, 5].Style.Numberformat.Format = "#,##0";
                                    worksheet.Cells[ExcelCnt, 5].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Right;
                                    worksheet.Cells[ExcelCnt, 6].Value = item.Account.AccountName;
                                    worksheet.Cells[ExcelCnt, 7].Value = item.Account.Department.DepartmentName;
                                    worksheet.Cells[ExcelCnt, 8].Value = curaccountNmae;
                                    worksheet.Cells[ExcelCnt, 9].Value = curAlName;
                                    worksheet.Cells[ExcelCnt, 10].Value = item.RegDate.ToString("yyyy-MM-dd");
                                    worksheet.Cells[ExcelCnt, 11].Value = reqdate;
                                    worksheet.Cells[ExcelCnt, 12].Value = endAppDateStr;

                                    worksheet.Cells[ExcelCnt, 13].Value = Convert.ToDateTime(file.AccountingDate).ToString("yyyy-MM-dd");
                                    worksheet.Cells[ExcelCnt, 14].Value = file.ExpCardApvList.AppDate.ToString("yyyy-MM-dd");
                                    worksheet.Cells[ExcelCnt, 15].Value = Convert.ToDateTime(file.DueDate).ToString("yyyy-MM-dd");
                                    worksheet.Cells[ExcelCnt, 16].Value = file.ExpCardApvList.Mestnm;
                                    worksheet.Cells[ExcelCnt, 17].Value = file.ExpCardApvList.Cardtpbznm;
                                    worksheet.Cells[ExcelCnt, 18].Value = file.ExpCardApvList.Currcd;
                                    worksheet.Cells[ExcelCnt, 19].Value = file.ExpCardApvList.Acquexch;
                                    worksheet.Cells[ExcelCnt, 19].Style.Numberformat.Format = "#,##0";
                                    worksheet.Cells[ExcelCnt, 20].Value = file.ExpCardApvList.Apvtot;
                                    worksheet.Cells[ExcelCnt, 20].Style.Numberformat.Format = "#,##0";
                                    worksheet.Cells[ExcelCnt, 21].Value = cnt.ToString();
                                    worksheet.Cells[ExcelCnt, 22].Value = dt.ExpStandRemark.Name;
                                    worksheet.Cells[ExcelCnt, 23].Value = dt.Account.AccountName;
                                    worksheet.Cells[ExcelCnt, 24].Value = file.ExpCardApvList.Cancno;
                                    worksheet.Cells[ExcelCnt, 25].Value = dt.ExpAccount.Name;
                                    worksheet.Cells[ExcelCnt, 26].Value = dt.SupplyAmt.ToString();
                                    worksheet.Cells[ExcelCnt, 26].Style.Numberformat.Format = "#,##0";
                                    worksheet.Cells[ExcelCnt, 27].Value = dt.ExpCostCenter.Name;
                                    worksheet.Cells[ExcelCnt, 28].Value= dt.Vat.ToString();
                                    worksheet.Cells[ExcelCnt, 28].Style.Numberformat.Format = "#,##0";
                                    worksheet.Cells[ExcelCnt, 29].Value = dt.ExpRemark;
                                    worksheet.Cells[ExcelCnt, 30].Value = dt.TotalAmt.ToString();
                                    worksheet.Cells[ExcelCnt, 30].Style.Numberformat.Format = "#,##0";

                                    cells = worksheet.Cells[ExcelCnt, 1, ExcelCnt, 59];
                                    cells.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                                    cells.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                                    cells.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                                    cells.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                                    cells.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                                    colFromHex = ColorTranslator.FromHtml("#ffffff");
                                    cells.Style.Fill.BackgroundColor.SetColor(colFromHex);
                                    cells.Style.Font.Name = "맑은 고딕";
                                    ExcelCnt++;
                                    cnt++;
                                }
                            }
                            //일반
                            FileCnt = 0;
                            
                            FileCnt = item.ExpGeneral.Count();

                            var expg = item.ExpGeneral.ToList();

                            cnt = 1;
                            foreach (var file in expg)
                            {
                               
                                worksheet.Cells[ExcelCnt, 1].Value = (i - 2).ToString();
                                worksheet.Cells[ExcelCnt, 2].Value = item.DocumentNo;
                                worksheet.Cells[ExcelCnt, 3].Value = item.ApprovalDocumentType.Name;
                                worksheet.Cells[ExcelCnt, 4].Value = item.Title;
                                worksheet.Cells[ExcelCnt, 5].Value = amountStr;
                                worksheet.Cells[ExcelCnt, 5].Style.Numberformat.Format = "#,##0";
                                worksheet.Cells[ExcelCnt, 5].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Right;
                                worksheet.Cells[ExcelCnt, 6].Value = item.Account.AccountName;
                                worksheet.Cells[ExcelCnt, 7].Value = item.Account.Department.DepartmentName;
                                worksheet.Cells[ExcelCnt, 8].Value = curaccountNmae;
                                worksheet.Cells[ExcelCnt, 9].Value = curAlName;
                                worksheet.Cells[ExcelCnt, 10].Value = item.RegDate.ToString("yyyy-MM-dd");
                                worksheet.Cells[ExcelCnt, 11].Value = reqdate;
                                worksheet.Cells[ExcelCnt, 12].Value = endAppDateStr;

                                worksheet.Cells[ExcelCnt, 31].Value = Convert.ToDateTime(file.AccountingDate).ToString("yyyy-MM-dd");
                                worksheet.Cells[ExcelCnt, 32].Value = file.AppDate.Value.ToString("yyyy-MM-dd");                                    
                                worksheet.Cells[ExcelCnt, 33].Value = file.Account.AccountName;
                                worksheet.Cells[ExcelCnt, 34].Value = file.ExpCurrency.Code;
                                worksheet.Cells[ExcelCnt, 35].Value = file.ExpStandRemark.Name;
                                worksheet.Cells[ExcelCnt, 36].Value = file.ExchangeRate.ToString();
                                worksheet.Cells[ExcelCnt, 36].Style.Numberformat.Format = "#,##0";

                                worksheet.Cells[ExcelCnt, 37].Value = file.ExchangeAmt.ToString();
                                worksheet.Cells[ExcelCnt, 37].Style.Numberformat.Format = "#,##0";

                                worksheet.Cells[ExcelCnt, 38].Value = file.ExpAccount.Name;
                                worksheet.Cells[ExcelCnt, 39].Value = file.ExpCustomer.VendName;
                                worksheet.Cells[ExcelCnt, 40].Value = file.SupplyAmt.ToString();
                                worksheet.Cells[ExcelCnt, 40].Style.Numberformat.Format = "#,##0";

                                worksheet.Cells[ExcelCnt, 41].Value = file.ExpRemark;
                                worksheet.Cells[ExcelCnt, 42].Value = file.Vat.ToString();
                                worksheet.Cells[ExcelCnt, 42].Style.Numberformat.Format = "#,##0";

                                worksheet.Cells[ExcelCnt, 43].Value = file.DueDate.Value.ToString("yyyy-MM-dd");
                                worksheet.Cells[ExcelCnt, 44].Value = file.TotalAmt.ToString();
                                worksheet.Cells[ExcelCnt, 44].Style.Numberformat.Format = "#,##0";

                                worksheet.Cells[ExcelCnt, 45].Value = file.ExpCostCenter.Name;


                                cells = worksheet.Cells[ExcelCnt, 1, ExcelCnt, 59];
                                cells.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                                cells.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                                cells.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                                cells.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                                cells.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                                colFromHex = ColorTranslator.FromHtml("#ffffff");
                                cells.Style.Fill.BackgroundColor.SetColor(colFromHex);
                                cells.Style.Font.Name = "맑은 고딕";
                                ExcelCnt++;
                                cnt++;
                                
                            }

                            break;

                        case 5:
                            //5:지출결의서E-Tax(거래처)/Exp.E-Tax(Vendor)
                            FileCnt = 0;

                            FileCnt = item.ExpTaxBill.Count();

                            var etab = item.ExpTaxBill.ToList();

                            cnt = 1;
                            foreach (var file in etab)
                            {

                                worksheet.Cells[ExcelCnt, 1].Value = (i - 2).ToString();
                                worksheet.Cells[ExcelCnt, 2].Value = item.DocumentNo;
                                worksheet.Cells[ExcelCnt, 3].Value = item.ApprovalDocumentType.Name;
                                worksheet.Cells[ExcelCnt, 4].Value = item.Title;
                                worksheet.Cells[ExcelCnt, 5].Value = amountStr;
                                worksheet.Cells[ExcelCnt, 5].Style.Numberformat.Format = "#,##0";
                                worksheet.Cells[ExcelCnt, 5].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Right;
                                worksheet.Cells[ExcelCnt, 6].Value = item.Account.AccountName;
                                worksheet.Cells[ExcelCnt, 7].Value = item.Account.Department.DepartmentName;
                                worksheet.Cells[ExcelCnt, 8].Value = curaccountNmae;
                                worksheet.Cells[ExcelCnt, 9].Value = curAlName;
                                worksheet.Cells[ExcelCnt, 10].Value = item.RegDate.ToString("yyyy-MM-dd");
                                worksheet.Cells[ExcelCnt, 11].Value = reqdate;
                                worksheet.Cells[ExcelCnt, 12].Value = endAppDateStr;

                                worksheet.Cells[ExcelCnt, 46].Value = Convert.ToDateTime(file.AccountingDate).ToString("yyyy-MM-dd");
                                worksheet.Cells[ExcelCnt, 47].Value = file.ExpTaxList.WriteDate.ToString();
                                worksheet.Cells[ExcelCnt, 48].Value = "";
                                worksheet.Cells[ExcelCnt, 49].Value = file.ExpCostCenter.Name;
                                worksheet.Cells[ExcelCnt, 50].Value = file.ExpStandRemark.Name;
                                worksheet.Cells[ExcelCnt, 51].Value = file.ExpCustomer.VendName;
                                worksheet.Cells[ExcelCnt, 52].Value = file.ExpAccount.Name;

                                worksheet.Cells[ExcelCnt, 53].Value = file.ExpTaxList.NTSSendKey;

                                worksheet.Cells[ExcelCnt, 54].Value = file.ExpTaxList.SupplyAmt;
                                worksheet.Cells[ExcelCnt, 54].Style.Numberformat.Format = "#,##0";

                                worksheet.Cells[ExcelCnt, 55].Value = file.ExpTaxList.InvoicerBizType;
                                worksheet.Cells[ExcelCnt, 56].Value = file.ExpTaxList.Vat;
                                worksheet.Cells[ExcelCnt, 56].Style.Numberformat.Format = "#,##0";

                                worksheet.Cells[ExcelCnt, 57].Value = file.Memo;
                                worksheet.Cells[ExcelCnt, 58].Value = file.ExpTaxList.TotalAmt;
                                worksheet.Cells[ExcelCnt, 58].Style.Numberformat.Format = "#,##0";

                                worksheet.Cells[ExcelCnt, 59].Value = file.DueDate.Value.ToString("yyyy-MM-dd");

                                cells = worksheet.Cells[ExcelCnt, 1, ExcelCnt, 59];
                                cells.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                                cells.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                                cells.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                                cells.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                                cells.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                                colFromHex = ColorTranslator.FromHtml("#ffffff");
                                cells.Style.Fill.BackgroundColor.SetColor(colFromHex);
                                cells.Style.Font.Name = "맑은 고딕";
                                ExcelCnt++;
                                cnt++;

                            }

                            FileCnt = 0;

                            FileCnt = item.ExpCustomerTaxBill.Count();

                            var etcb = item.ExpCustomerTaxBill.ToList();

                            cnt = 1;
                            foreach (var file in etcb)
                            {

                                worksheet.Cells[ExcelCnt, 1].Value = (i - 2).ToString();
                                worksheet.Cells[ExcelCnt, 2].Value = item.DocumentNo;
                                worksheet.Cells[ExcelCnt, 3].Value = item.ApprovalDocumentType.Name;
                                worksheet.Cells[ExcelCnt, 4].Value = item.Title;
                                worksheet.Cells[ExcelCnt, 5].Value = amountStr;
                                worksheet.Cells[ExcelCnt, 5].Style.Numberformat.Format = "#,##0";
                                worksheet.Cells[ExcelCnt, 5].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Right;
                                worksheet.Cells[ExcelCnt, 6].Value = item.Account.AccountName;
                                worksheet.Cells[ExcelCnt, 7].Value = item.Account.Department.DepartmentName;
                                worksheet.Cells[ExcelCnt, 8].Value = curaccountNmae;
                                worksheet.Cells[ExcelCnt, 9].Value = curAlName;
                                worksheet.Cells[ExcelCnt, 10].Value = item.RegDate.ToString("yyyy-MM-dd");
                                worksheet.Cells[ExcelCnt, 11].Value = reqdate;
                                worksheet.Cells[ExcelCnt, 12].Value = endAppDateStr;

                                worksheet.Cells[ExcelCnt, 46].Value = Convert.ToDateTime(file.AccountingDate).ToString("yyyy-MM-dd");
                                worksheet.Cells[ExcelCnt, 47].Value = file.PublicationDate.ToString("yyyy-MM-dd");
                                worksheet.Cells[ExcelCnt, 48].Value = "";
                                worksheet.Cells[ExcelCnt, 49].Value = file.ExpCostCenter.Name;
                                worksheet.Cells[ExcelCnt, 50].Value = file.ExpStandRemark.Name;
                                worksheet.Cells[ExcelCnt, 51].Value = file.ExpCustomer.VendName;
                                worksheet.Cells[ExcelCnt, 52].Value = file.ExpAccount.Name;

                                worksheet.Cells[ExcelCnt, 53].Value = file.NTSSendKey;

                                worksheet.Cells[ExcelCnt, 54].Value = file.SupplyAmt;
                                worksheet.Cells[ExcelCnt, 54].Style.Numberformat.Format = "#,##0";

                                worksheet.Cells[ExcelCnt, 55].Value = file.ExpSector;
                                worksheet.Cells[ExcelCnt, 56].Value = file.Vat;
                                worksheet.Cells[ExcelCnt, 56].Style.Numberformat.Format = "#,##0";

                                worksheet.Cells[ExcelCnt, 57].Value = file.Memo;
                                worksheet.Cells[ExcelCnt, 58].Value = file.TotalAmt;
                                worksheet.Cells[ExcelCnt, 58].Style.Numberformat.Format = "#,##0";

                                worksheet.Cells[ExcelCnt, 59].Value = file.DueDate.Value.ToString("yyyy-MM-dd");

                                cells = worksheet.Cells[ExcelCnt, 1, ExcelCnt, 59];
                                cells.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                                cells.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                                cells.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                                cells.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                                cells.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                                colFromHex = ColorTranslator.FromHtml("#ffffff");
                                cells.Style.Fill.BackgroundColor.SetColor(colFromHex);
                                cells.Style.Font.Name = "맑은 고딕";
                                ExcelCnt++;
                                cnt++;

                            }

                            break;
                        case 6:
                            //6:지출결의서E-Tax(임직원)/Exp.E-Tax(Employee)                            
                            FileCnt = 0;

                            FileCnt = item.ExpETaxBill.Count();

                            var etecb = item.ExpETaxBill.ToList();

                            cnt = 1;
                            foreach (var file in etecb)
                            {

                                worksheet.Cells[ExcelCnt, 1].Value = (i - 2).ToString();
                                worksheet.Cells[ExcelCnt, 2].Value = item.DocumentNo;
                                worksheet.Cells[ExcelCnt, 3].Value = item.ApprovalDocumentType.Name;
                                worksheet.Cells[ExcelCnt, 4].Value = item.Title;
                                worksheet.Cells[ExcelCnt, 5].Value = amountStr;
                                worksheet.Cells[ExcelCnt, 5].Style.Numberformat.Format = "#,##0";
                                worksheet.Cells[ExcelCnt, 5].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Right;
                                worksheet.Cells[ExcelCnt, 6].Value = item.Account.AccountName;
                                worksheet.Cells[ExcelCnt, 7].Value = item.Account.Department.DepartmentName;
                                worksheet.Cells[ExcelCnt, 8].Value = curaccountNmae;
                                worksheet.Cells[ExcelCnt, 9].Value = curAlName;
                                worksheet.Cells[ExcelCnt, 10].Value = item.RegDate.ToString("yyyy-MM-dd");
                                worksheet.Cells[ExcelCnt, 11].Value = reqdate;
                                worksheet.Cells[ExcelCnt, 12].Value = endAppDateStr;

                                worksheet.Cells[ExcelCnt, 46].Value = Convert.ToDateTime(file.AccountingDate).ToString("yyyy-MM-dd");
                                worksheet.Cells[ExcelCnt, 47].Value = file.ExpTaxList.WriteDateTime.ToString();
                                worksheet.Cells[ExcelCnt, 48].Value = file.Account.AccountName;
                                worksheet.Cells[ExcelCnt, 49].Value = file.ExpCostCenter.Name;
                                worksheet.Cells[ExcelCnt, 50].Value = file.ExpStandRemark.Name;
                                worksheet.Cells[ExcelCnt, 51].Value = file.ExpTaxList.InvoicerCorpName;
                                worksheet.Cells[ExcelCnt, 52].Value = file.ExpAccount.Name;

                                worksheet.Cells[ExcelCnt, 53].Value = file.ExpTaxList.NTSSendKey;

                                worksheet.Cells[ExcelCnt, 54].Value = file.SupplyAmt;
                                worksheet.Cells[ExcelCnt, 54].Style.Numberformat.Format = "#,##0";

                                worksheet.Cells[ExcelCnt, 55].Value = file.ExpTaxList.InvoicerBizType;
                                worksheet.Cells[ExcelCnt, 56].Value = file.Vat;
                                worksheet.Cells[ExcelCnt, 56].Style.Numberformat.Format = "#,##0";

                                worksheet.Cells[ExcelCnt, 57].Value = file.Memo;
                                worksheet.Cells[ExcelCnt, 58].Value = file.TotalAmt;
                                worksheet.Cells[ExcelCnt, 58].Style.Numberformat.Format = "#,##0";

                                worksheet.Cells[ExcelCnt, 59].Value = file.DueDate.Value.ToString("yyyy-MM-dd");

                                cells = worksheet.Cells[ExcelCnt, 1, ExcelCnt, 59];
                                cells.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                                cells.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                                cells.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                                cells.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                                cells.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                                colFromHex = ColorTranslator.FromHtml("#ffffff");
                                cells.Style.Fill.BackgroundColor.SetColor(colFromHex);
                                cells.Style.Font.Name = "맑은 고딕";
                                ExcelCnt++;
                                cnt++;

                            }
                            break;
                    }

                }

                var FileBytesArray = package.GetAsByteArray();
                FileResult fileResult = new FileContentResult(FileBytesArray, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
                {
                    FileDownloadName = fileName
                };
                return fileResult;
            }
        }

        #endregion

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

                var vender  = doc.ExpVendor.FirstOrDefault();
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
        #endregion
    }
}