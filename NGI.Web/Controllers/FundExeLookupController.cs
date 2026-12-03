using ICSharpCode.SharpZipLib.Zip;
using NGI.Common.Enums;
using NGI.Common.Resources;
using NGI.Core.Models;
using NGI.Core.ViewModels;
using NGI.Core.WebInterfaces;
using NGI.Web.Filters;
using NReco.PdfGenerator;
using OfficeOpenXml;
using PagedList;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace NGI.Web.Controllers
{
    public class FundExeLookupController : BaseController
    {
        private readonly IServiceAuth _authDB;
        private readonly IAccount _accountDB;
        private readonly IApproval _approvalDB;
        private readonly IApprovalManager _approvalManagerDB;
        private readonly IFundExeManager _fundExeManagerDB;

        public FundExeLookupController(IServiceAuth authDB, IAccount accountDB, IApproval approvalDB, IApprovalManager approvalManagerDB, IFundExeManager fundExeManagerDB)
        {
            _authDB = authDB;
            _accountDB = accountDB;
            _approvalDB = approvalDB;
            _approvalManagerDB = approvalManagerDB;
            _fundExeManagerDB = fundExeManagerDB;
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

            var documents = _approvalManagerDB.GetApprovalDocumentTypeUseAll();
            documents = documents.Where(m => m.CustomType == 1 || m.CustomType == 2 || m.CustomType == 5 || m.CustomType == 6 || m.CustomType == 7).ToList();
            SelectListItem selListItem = new SelectListItem() { Value = "0", Text = _Language.Get("전체") };
            List<SelectListItem> newList = new List<SelectListItem>
            {
                selListItem
            };
            var documentLists = from document in documents
                                select new SelectListItem
                                {
                                    Value = document.CustomType.ToString(),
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
            return View();
        }

        [AjaxOnly]
        public ActionResult ApprovalList(int? page, int fundExeManagerDocumentID, int fundExeManagerCorporationID, string searchStr, string isApproval, string payment, string startDateStr, string endDateStr, string sorting)
        {
            if (page == null || page == 0) { page = 1; }
            ViewBag.page = page;



            var toDay = DateTime.Now;
            var endDay = Convert.ToDateTime(toDay.AddDays(1).ToShortDateString());
            var startDay = Convert.ToDateTime(toDay.AddMonths(-2).ToShortDateString());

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

            var ads = _approvalDB.GetApprovalDueDocumentsAll();
            //문서필터링
            // 1) 지출결의서(일반,법인카드)  2) 지출결의서(교육, 출장), 3) 지출결의서E - Tax(임직원), 4) 지출결의서E - Tax(거래처), 5) 선급금신청서

            if (fundExeManagerCorporationID != 0)
            {
                //var corp = _approvalManagerDB.GetApprovalCorporationByCode(fundExeManagerCorporationID);
                ads = ads.Where(m => m.CorporationID == fundExeManagerCorporationID);
            }
            ViewBag.FundExeManagerCorporationID = fundExeManagerCorporationID;

            switch (fundExeManagerDocumentID)
            {
                case 0:
                    ads = ads.Where(m => m.ApprovalDocumentType.CustomType == 1 || m.ApprovalDocumentType.CustomType == 2 || m.ApprovalDocumentType.CustomType == 5 || m.ApprovalDocumentType.CustomType == 6 || m.ApprovalDocumentType.CustomType == 7);
                    ads = ads.Where(m => m.ExpGeneralCard.Where(p => p.DueDate != null && p.DueDate < endDay && p.DueDate > startDay).Any() || m.ExpGeneral.Where(p => p.DueDate != null && p.DueDate < endDay && p.DueDate > startDay).Any() || m.ExpTaxBill.Where(p => p.DueDate != null && p.DueDate < endDay && p.DueDate > startDay).Any() || m.ExpCustomerTaxBill.Where(p => p.DueDate != null && p.DueDate < endDay && p.DueDate > startDay).Any() || m.ExpETaxBill.Where(p => p.DueDate != null && p.DueDate < endDay && p.DueDate > startDay).Any() || m.ExpPrepayment.Where(p => p.DueDate != null && p.DueDate < endDay && p.DueDate > startDay).Any());

                    switch (payment)
                    {
                        case "no":
                            ads = ads.Where(m => m.ExpGeneralCard.Where(p => p.PayStatus == 0).Any() || m.ExpGeneral.Where(p => p.PayStatus == 0).Any() || m.ExpTaxBill.Where(p => p.PayStatus == 0).Any() || m.ExpCustomerTaxBill.Where(p => p.PayStatus == 0).Any() || m.ExpETaxBill.Where(p => p.PayStatus == 0).Any() || m.ExpPrepayment.Where(p => p.PayStatus == 0).Any());
                            break;
                        case "yes":
                            ads = ads.Where(m => m.ExpGeneralCard.Where(p => p.PayStatus == 1).Any() || m.ExpGeneral.Where(p => p.PayStatus == 1).Any() || m.ExpTaxBill.Where(p => p.PayStatus == 1).Any() || m.ExpCustomerTaxBill.Where(p => p.PayStatus == 1).Any() || m.ExpETaxBill.Where(p => p.PayStatus == 1).Any() || m.ExpPrepayment.Where(p => p.PayStatus == 1).Any());
                            break;
                        case "cancel":
                            ads = ads.Where(m => m.ExpGeneralCard.Where(p => p.PayStatus == 2).Any() || m.ExpGeneral.Where(p => p.PayStatus == 2).Any() || m.ExpTaxBill.Where(p => p.PayStatus == 2).Any() || m.ExpCustomerTaxBill.Where(p => p.PayStatus == 2).Any() || m.ExpETaxBill.Where(p => p.PayStatus == 2).Any() || m.ExpPrepayment.Where(p => p.PayStatus == 2).Any());
                            break;
                    }

                    break;
                case 1:
                    ads = ads.Where(m => m.ApprovalDocumentType.CustomType == 1);
                    ads = ads.Where(m => m.ExpGeneralCard.Where(p => p.DueDate != null && p.DueDate < endDay && p.DueDate > startDay).Any() || m.ExpGeneral.Where(p => p.DueDate != null && p.DueDate < endDay && p.DueDate > startDay).Any());
                    switch (payment)
                    {
                        case "no":
                            ads = ads.Where(m => m.ExpGeneralCard.Where(p => p.PayStatus == 0).Any() || m.ExpGeneral.Where(p => p.PayStatus == 0).Any());
                            break;
                        case "yes":
                            ads = ads.Where(m => m.ExpGeneralCard.Where(p => p.PayStatus == 1).Any() || m.ExpGeneral.Where(p => p.PayStatus == 1).Any());
                            break;
                        case "cancel":
                            ads = ads.Where(m => m.ExpGeneralCard.Where(p => p.PayStatus == 2).Any() || m.ExpGeneral.Where(p => p.PayStatus == 2).Any());
                            break;
                    }
                    break;
                case 2:
                    ads = ads.Where(m => m.ApprovalDocumentType.CustomType == 2);
                    ads = ads.Where(m => m.ExpGeneralCard.Where(p => p.DueDate != null && p.DueDate < endDay && p.DueDate > startDay).Any() || m.ExpGeneral.Where(p => p.DueDate != null && p.DueDate < endDay && p.DueDate > startDay).Any());
                    switch (payment)
                    {
                        case "no":
                            ads = ads.Where(m => m.ExpGeneralCard.Where(p => p.PayStatus == 0).Any() || m.ExpGeneral.Where(p => p.PayStatus == 0).Any());
                            break;
                        case "yes":
                            ads = ads.Where(m => m.ExpGeneralCard.Where(p => p.PayStatus == 1).Any() || m.ExpGeneral.Where(p => p.PayStatus == 1).Any());
                            break;
                        case "cancel":
                            ads = ads.Where(m => m.ExpGeneralCard.Where(p => p.PayStatus == 2).Any() || m.ExpGeneral.Where(p => p.PayStatus == 2).Any());
                            break;
                    }
                    break;
                case 5:
                    ads = ads.Where(m => m.ApprovalDocumentType.CustomType == 5);
                    ads = ads.Where(m => m.ExpTaxBill.Where(p => p.DueDate != null && p.DueDate < endDay && p.DueDate > startDay).Any() || m.ExpCustomerTaxBill.Where(p => p.DueDate != null && p.DueDate < endDay && p.DueDate > startDay).Any());
                    switch (payment)
                    {
                        case "no":
                            ads = ads.Where(m => m.ExpTaxBill.Where(p => p.PayStatus == 0).Any() || m.ExpCustomerTaxBill.Where(p => p.PayStatus == 0).Any());
                            break;
                        case "yes":
                            ads = ads.Where(m => m.ExpTaxBill.Where(p => p.PayStatus == 1).Any() || m.ExpCustomerTaxBill.Where(p => p.PayStatus == 1).Any());
                            break;
                        case "cancel":
                            ads = ads.Where(m => m.ExpTaxBill.Where(p => p.PayStatus == 2).Any() || m.ExpCustomerTaxBill.Where(p => p.PayStatus == 2).Any());
                            break;
                    }
                    break;
                case 6:
                    ads = ads.Where(m => m.ApprovalDocumentType.CustomType == 6);
                    ads = ads.Where(m => m.ExpETaxBill.Where(p => p.DueDate != null && p.DueDate < endDay && p.DueDate > startDay).Any());
                    switch (payment)
                    {
                        case "no":
                            ads = ads.Where(m => m.ExpETaxBill.Where(p => p.PayStatus == 0).Any());
                            break;
                        case "yes":
                            ads = ads.Where(m => m.ExpETaxBill.Where(p => p.PayStatus == 1).Any());
                            break;
                        case "cancel":
                            ads = ads.Where(m => m.ExpETaxBill.Where(p => p.PayStatus == 2).Any());
                            break;
                    }
                    break;
                case 7:
                    ads = ads.Where(m => m.ApprovalDocumentType.CustomType == 7);
                    ads = ads.Where(m => m.ExpPrepayment.Where(p => p.DueDate != null && p.DueDate < endDay && p.DueDate > startDay).Any());
                    switch (payment)
                    {
                        case "no":
                            ads = ads.Where(m => m.ExpPrepayment.Where(p => p.PayStatus == 0).Any());
                            break;
                        case "yes":
                            ads = ads.Where(m => m.ExpPrepayment.Where(p => p.PayStatus == 1).Any());
                            break;
                        case "cancel":
                            ads = ads.Where(m => m.ExpPrepayment.Where(p => p.PayStatus == 2).Any());
                            break;
                    }

                    break;
            }
            ViewBag.FundExeManagerDocumentID = fundExeManagerDocumentID;
            ViewBag.Payment = payment;

            var customers = _approvalManagerDB.GetExpCustomers();
            ViewBag.ExpCustomers = customers.ToList();

            if (!string.IsNullOrEmpty(searchStr))
            {
                List<string> myIYourIDs = new List<string>();
                myIYourIDs = customers.Where(m => m.VendName.Contains(searchStr)).Select(p => p.YOURACCOUNTNUM).ToList();

                //문서제목, 작성자, 거래처명
                ads = ads.Where(m => m.Title.Contains(searchStr) || m.DocumentNo.Contains(searchStr) || m.Account.AccountName.Contains(searchStr) || m.ExpGeneralCard.Where(p => p.ExpCardApvList.ExpCard.ExpCardCustomer.Where(k => k.ExpCustomer.VendName.Contains(searchStr)).Any()).Any() || m.ExpTaxBill.Where(p => p.ExpCustomer.VendName.Contains(searchStr)).Any() || m.ExpCustomerTaxBill.Where(p => p.ExpCustomer.VendName.Contains(searchStr)).Any() || m.ExpPrepayment.Where(p => myIYourIDs.Contains(p.Account.EmpCd)).Any() || m.ExpGeneral.Where(p => myIYourIDs.Contains(p.Account.EmpCd)).Any() || m.ExpETaxBill.Where(p => myIYourIDs.Contains(p.Account.EmpCd)).Any());
            }
            ViewBag.SearchStr = searchStr;

            if (isApproval == "end")
            {
                ads = ads.Where(m => m.IsApprovalEnd == true);
            }
            else if (isApproval == "ing")
            {
                ads = ads.Where(m => m.IsApprovalEnd == false);
            }
            ViewBag.IsApproval = isApproval;

            if (!string.IsNullOrEmpty(sorting))
            {
                switch (sorting)
                {
                    case "docType":
                        ads = ads.OrderBy(m => m.ApprovalDocumentType.Name).ThenByDescending(m => m.RegDate);
                        break;
                    case "docType_desc":
                        ads = ads.OrderByDescending(m => m.ApprovalDocumentType.Name).ThenByDescending(m => m.RegDate);
                        break;
                    case "docNo":
                        ads = ads.OrderBy(m => m.DocumentNo).ThenByDescending(m => m.RegDate);
                        break;
                    case "docNo_desc":
                        ads = ads.OrderByDescending(m => m.DocumentNo).ThenByDescending(m => m.RegDate);
                        break;
                    case "title":
                        ads = ads.OrderBy(m => m.Title).ThenByDescending(m => m.RegDate);
                        break;
                    case "title_desc":
                        ads = ads.OrderByDescending(m => m.Title).ThenByDescending(m => m.RegDate);
                        break;
                    default:
                        ads = ads.OrderByDescending(m => m.RegDate);
                        break;
                }
            }
            ViewBag.Sorting = sorting;

            int totalCount = ads.Count();
            
            ViewBag.totalCount = totalCount;
            int pageSize = 10; // (pageCount ?? 10);

            int pageNumber = (page ?? 1);
            int maxPage = (totalCount / pageSize) + (totalCount % pageSize > 0 ? 1 : 0);
            ViewBag.MaxPage = maxPage;

            //은행그룹 가져가기
            var banks = _approvalManagerDB.GetExpBankGroups();
            ViewBag.Banks = banks;

           

            return View(ads.ToPagedList(pageNumber, pageSize));
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.자금집행관리)]
        public string ChangePayStatus(string idKey, int payStatus)
        {
            string result = "fail";
            var account = _accountDB.GetAccountByCode(_accountID);
            //str = 조중현_2021-01-16 16:22
            _fundExeManagerDB.ChangePayStatus(idKey, payStatus, _accountID, true);
            result = account.AccountName + "_" + DateTime.Now.ToString("yyyy-MM-dd HH:mm");

            return result;
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.자금집행관리)]
        public string SelectedChangePayStatus(string[] idKeys, int payStatus)
        {
            string result = "fail";
            _fundExeManagerDB.ChangeSelectedPayStatus(idKeys, payStatus, _accountID, true);
            result = "success";

            return result;
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.자금집행관리)]
        public string ChangePayRemark(string idKey, string payRemark)
        {
            string result = "fail";
            var account = _accountDB.GetAccountByCode(_accountID);
            if (string.IsNullOrEmpty(payRemark))
            {
                payRemark = "";
            }
            //str = 조중현_2021-01-16 16:22
            _fundExeManagerDB.ChangePayRemark(idKey, payRemark, _accountID, true);
            result = account.AccountName + "_" + DateTime.Now.ToString("yyyy-MM-dd HH:mm");

            return result;
        }



        [AjaxOnly]
        public ActionResult StatusHistoryView(string idKey)
        {
            var chks = idKey.Split('_');
            long id = Convert.ToInt64(chks[1]);

            List<StatusHistoryVM> vms = new List<StatusHistoryVM>();
            switch (chks[0])
            {
                case "egc":
                    var egchs = _fundExeManagerDB.GetApprovalCardPayInfoHistoryByParentCode(id);
                    foreach (var item in egchs)
                    {
                        StatusHistoryVM vm = new StatusHistoryVM
                        {
                            AccountName = item.Account.AccountName,
                            RegDate = item.RegDate,
                            ChangeData = item.ChangeData,//1: 상태값변경, 2: 비고변경
                            PreData = item.PreData,
                            NextData = item.NextData,
                        };
                        vms.Add(vm);
                    }
                    break;
                case "eg":
                    var eghs = _fundExeManagerDB.GetApprovalGeneralPayInfoHistoryByParentCode(id);
                    foreach (var item in eghs)
                    {
                        StatusHistoryVM vm = new StatusHistoryVM
                        {
                            AccountName = item.Account.AccountName,
                            RegDate = item.RegDate,
                            ChangeData = item.ChangeData,//1: 상태값변경, 2: 비고변경
                            PreData = item.PreData,
                            NextData = item.NextData,
                        };
                        vms.Add(vm);
                    }
                    break;
                case "etb":
                    var etbhs = _fundExeManagerDB.GetApprovalTaxPayInfoHistoryByParentCode(id);
                    foreach (var item in etbhs)
                    {
                        StatusHistoryVM vm = new StatusHistoryVM
                        {
                            AccountName = item.Account.AccountName,
                            RegDate = item.RegDate,
                            ChangeData = item.ChangeData,//1: 상태값변경, 2: 비고변경
                            PreData = item.PreData,
                            NextData = item.NextData,
                        };
                        vms.Add(vm);
                    }
                    break;
                case "ectb":
                    var ectbhs = _fundExeManagerDB.GetApprovalCustomerTaxPayInfoHistoryByParentCode(id);
                    foreach (var item in ectbhs)
                    {
                        StatusHistoryVM vm = new StatusHistoryVM
                        {
                            AccountName = item.Account.AccountName,
                            RegDate = item.RegDate,
                            ChangeData = item.ChangeData,//1: 상태값변경, 2: 비고변경
                            PreData = item.PreData,
                            NextData = item.NextData,
                        };
                        vms.Add(vm);
                    }
                    break;
                case "eetb":
                    var eetbhs = _fundExeManagerDB.GetApprovalETaxPayInfoHistoryByParentCode(id);
                    foreach (var item in eetbhs)
                    {
                        StatusHistoryVM vm = new StatusHistoryVM
                        {
                            AccountName = item.Account.AccountName,
                            RegDate = item.RegDate,
                            ChangeData = item.ChangeData,//1: 상태값변경, 2: 비고변경
                            PreData = item.PreData,
                            NextData = item.NextData,
                        };
                        vms.Add(vm);
                    }
                    break;
                case "ep":
                    var ephs = _fundExeManagerDB.GetApprovalPrePayInfoHistoryByParentCode(id);
                    foreach (var item in ephs)
                    {
                        StatusHistoryVM vm = new StatusHistoryVM
                        {
                            AccountName = item.Account.AccountName,
                            RegDate = item.RegDate,
                            ChangeData = item.ChangeData,//1: 상태값변경, 2: 비고변경
                            PreData = item.PreData,
                            NextData = item.NextData,
                        };
                        vms.Add(vm);
                    }
                    break;
            }
            return View(vms);
        }

        [HttpPost]
        public FileResult DownloadZip2File(string idKeys)
        {
            string sourceDirectoryPath = Server.MapPath("~/UploadResource/ApprovalTemp/Account_" + _accountID);
            bool exists_Folder = Directory.Exists(sourceDirectoryPath);
            if (!exists_Folder)
            {
                Directory.CreateDirectory(sourceDirectoryPath);
            }

            var chks = idKeys;
            var chkIDs = chks.Split(',');
            foreach (var idStr in chkIDs)
            {
                var docID = Convert.ToInt64(idStr);
                var doc = _approvalDB.GetApprovalDocumentByCode(docID);

                string sourceFolderPath = Server.MapPath("~/UploadResource/Approval/Document_" + docID);
                if (Directory.Exists(sourceFolderPath))
                {
                    string targetFolderPath = Server.MapPath("~/UploadResource/ApprovalTemp/Account_" + _accountID + "/Document_" + doc.DocumentNo);
                    CopyFolder(sourceFolderPath, targetFolderPath);
                }

            }

            var fileName = string.Format("{0}_Docs.zip", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
            var targetFilePath = Server.MapPath("~/UploadResource/ApprovalTemp/" + fileName);

            DirectoryInfo sourceDirectoryInfo = new DirectoryInfo(sourceDirectoryPath);
            FileStream targetFileStream = new FileStream(targetFilePath, FileMode.Create);

            ZipOutputStream zipOutputStream = new ZipOutputStream(targetFileStream);
            zipOutputStream.SetComment(sourceDirectoryPath);
            zipOutputStream.SetLevel(9);
            byte[] bufferByteArray = new byte[4096];
            foreach (FileInfo sourceFileInfo in sourceDirectoryInfo.GetFiles("*.*", SearchOption.AllDirectories))
            {
                string sourceFileName = sourceFileInfo.FullName.Substring(sourceDirectoryInfo.FullName.Length + 1);
                zipOutputStream.PutNextEntry(new ZipEntry(sourceFileName));
                using (FileStream sourceFileStream = sourceFileInfo.OpenRead())
                {
                    while (true)
                    {
                        int readCount = sourceFileStream.Read(bufferByteArray, 0, bufferByteArray.Length);
                        if (readCount == 0)
                        {
                            break;
                        }
                        zipOutputStream.Write(bufferByteArray, 0, readCount);
                    }
                }
                zipOutputStream.CloseEntry();
            }
            zipOutputStream.Finish();
            zipOutputStream.Close();


            byte[] finalResult = System.IO.File.ReadAllBytes(targetFilePath);
            if (System.IO.File.Exists(targetFilePath))
                System.IO.File.Delete(targetFilePath);

            bool delFolder = Directory.Exists(sourceDirectoryPath);
            if (delFolder)
            {
                Directory.Delete(sourceDirectoryPath, true);
            }

            if (finalResult == null || !finalResult.Any())
                throw new Exception(String.Format("No Files found with Image"));

            return File(finalResult, "application/zip", fileName);
        }

        #region PDF 다운로드
        private void ConvertorPDF(long docID, string filePath)
        {
            //var app = _approvalDB.GetApprovalDocumentByCode(docID);

            //string htmlString = app.DocumentContent;
            //string appLineHtml = collection["appLine"];
            //string customDocumnetContentHtml = collection["customDocumnetContent"];
            //string checkPage = collection["checkPage"];
            //string pdfType = collection["pdfType"];
            //string docType = "";
            //string title = "";
            //string docNumber = "";
            //string keepYear = "";
            //string isSecurity = "";
            //string corName = "";
            //string regDate = "";
            //string name = "";
            //string deptName = "";
            //string sendName = "";
            //string sendDate = "";
            //string receiveDate = "";
            //string docIdStr = "";

            //StringBuilder sb = new StringBuilder();

            //sb.Append("<!DOCTYPE html>");
            //sb.Append("<html>");
            //sb.Append("<head><meta http-equiv='Content-Type' content='text/html;charset=utf-8'/></head><body>");

            //switch (pdfType)
            //{
            //    case "approval":
            //        docType = collection["docType"];
            //        title = collection["title"];
            //        docNumber = collection["docNumber"];
            //        keepYear = collection["keepYear"];
            //        isSecurity = collection["isSecurity"];
            //        corName = collection["corName"];
            //        regDate = collection["regDate"];
            //        name = collection["name"];
            //        deptName = collection["deptName"];
            //        docIdStr = collection["docID"];

            //        sb.Append("<div style='text-align:center;font-size:24px;font-weight:bold;padding: 10px 0;'>");
            //        sb.Append(docType);
            //        sb.Append("</div>");
            //        sb.Append("<div style='padding:10px 5px;'>");
            //        sb.Append(appLineHtml);
            //        sb.Append("</div");
            //        sb.Append("<div style='padding:10px 5px;'>");
            //        sb.Append("<div style='border: 1px solid #eee;padding: 10px 4px;background: #fefefe;'>");
            //        sb.Append("<table style='width:100%;border-spacing: 0;border-collapse: collapse;'>");
            //        sb.Append("<colgroup>");
            //        sb.Append("<col width='15%' />");
            //        sb.Append("<col width='35%' />");
            //        sb.Append("<col width='15%' />");
            //        sb.Append("<col width='35%' />");
            //        sb.Append("</colgroup>");
            //        sb.Append("<tr>");
            //        sb.Append("<td style='height: 46px;vertical-align: middle;padding-left: 16px;'>" + _Language.Get("문서번호") + "</td>");
            //        sb.Append("<td style='height: 46px;vertical-align: middle;padding-left: 16px;'>" + docNumber + "</td>");
            //        sb.Append("<td style='height: 46px;vertical-align: middle;padding-left: 16px;'>");
            //        sb.Append("<span style='border-left:1px solid #d1d1d1;padding-left:10px;'>" + _Language.Get("보안문서 여부") + "</span>");
            //        sb.Append("</td>");
            //        sb.Append("<td style='height: 46px;vertical-align: middle;padding-left: 16px;'>" + isSecurity + "</td>");
            //        sb.Append("</tr>");
            //        sb.Append("<tr>");
            //        sb.Append("<td style='height: 46px;vertical-align: middle;padding-left: 16px;'>" + _Language.Get("사업부") + "</td>");
            //        sb.Append("<td style='height: 46px;vertical-align: middle;padding-left: 16px;'>" + corName + "</td>");
            //        sb.Append("<td style='height: 46px;vertical-align: middle;padding-left: 16px;'>");
            //        sb.Append("<span style='border-left:1px solid #d1d1d1;padding-left:10px;'>" + _Language.Get("작성일자") + "</span>");
            //        sb.Append("</td>");
            //        sb.Append("<td style='height: 46px;vertical-align: middle;padding-left: 16px;'>");
            //        sb.Append(regDate);
            //        sb.Append("</td>");
            //        sb.Append("</tr>");
            //        sb.Append("<tr>");
            //        sb.Append("<td style='height: 46px;vertical-align: middle;padding-left: 16px;'>" + _Language.Get("작성자") + "</td>");
            //        sb.Append("<td style='height: 46px;vertical-align: middle;padding-left: 16px;'>" + name + "</td>");
            //        sb.Append("<td style='height: 46px;vertical-align: middle;padding-left: 16px;'>");
            //        sb.Append("<span style='border-left:1px solid #d1d1d1;padding-left:10px;'>" + _Language.Get("작성부서") + "</span>");
            //        sb.Append("</td>");
            //        sb.Append("<td style='height: 46px;vertical-align: middle;padding-left: 16px;'>" + deptName + "</td>");
            //        sb.Append("</tr>");
            //        sb.Append("</table>");
            //        sb.Append("</div>");
            //        sb.Append("</div>");
            //        sb.Append("<div style='padding:16px 5px 16px 10px;'>");
            //        sb.Append("<span style='font-size:16px;'>" + _Language.Get("제목") + "</span> : <span style='font-size:16px;margin-left:10px;'>" + title + "</span>");
            //        sb.Append("</div>");
            //        //다국어 제목 추가사항 표시
            //        switch (LCookie.ToLower())
            //        {
            //            case "ko-kr":
            //            case "":
            //                sb.Append("<div style='padding:0 5px;margin-bottom:16px;'>");
            //                sb.Append("<div style='border: 1px solid #eee;padding: 10px;'>");
            //                sb.Append("<div style='text-align: center;padding-bottom: 10px;'>");
            //                sb.Append("본 인(본 팀)은 아래와 같이");
            //                sb.Append("<span style='font-weight: bold;font-size:13px;'> < " + title + " > </span>");
            //                sb.Append("을 기획하오니 재가하여 주시기 바랍니다");
            //                sb.Append("</div>");
            //                sb.Append("<div style='text-align: center;'>");
            //                sb.Append("<span style='margin-right:8px;'>-</span><span>" + _Language.Get("아래") + "</span><span style='margin-left:8px;'>-</span>");
            //                sb.Append("</div>");
            //                sb.Append("</div>");
            //                sb.Append("</div>");
            //                break;
            //            case "en-us":
            //            case "zh-cn":
            //                sb.Append("<div style='padding:0 5px;margin-bottom:16px;'>");
            //                sb.Append("<div style='border: 1px solid #eee;padding: 10px;'>");
            //                sb.Append("<div style='text-align: center;padding-bottom: 10px;'>");
            //                sb.Append("This person (this team) plans");
            //                sb.Append("<span style='font-weight: bold;font-size:13px;'> < " + title + " > </span>");
            //                sb.Append("as follows, so please confirm and approve");
            //                sb.Append("</div>");
            //                sb.Append("<div style='text-align: center;'>");
            //                sb.Append("-<span>" + _Language.Get("아래") + "</span>-");
            //                sb.Append("</div>");
            //                sb.Append("</div>");
            //                sb.Append("</div>");
            //                break;
            //        }

            //        htmlString = sb + customDocumnetContentHtml + htmlString;
            //        long docID = Convert.ToInt64(docIdStr);

            //        //결재시 전달사항
            //        var appHistories = _approvalDB.GetApprovalLineHistoriesByDocumentCode(docID);

            //        var appParalleHis = _approvalDB.GetApprovalParalleLineHistoriesByDocumentCode(docID);

            //        appHistories = appHistories.Where(m => !string.IsNullOrEmpty(m.Comment)).OrderBy(p => p.RegDate).ToList();
            //        if (appHistories.Count() > 0)
            //        {
            //            StringBuilder sbH = new StringBuilder();
            //            sbH.Append("<div style='margin:10px 0; font-size: 12px;'>");
            //            sbH.Append("<div style='line-height:30px;padding:0 0 0 2px;font-size: 12px;'>&nabla; " + _Language.Get("전달사항") + "</div>");
            //            sbH.Append("<table style='width:100%;border-collapse:collapse;border-spacing:0px;font-size: 12px;'>");
            //            foreach (var appH in appHistories)
            //            {
            //                Account appAccount = null;
            //                if (appParalleHis.Where(m => m.ApprovalLineID == appH.ApprovalLineID).Count() > 0)
            //                {
            //                    var appParalles = appParalleHis.Where(m => m.ApprovalLineID == appH.ApprovalLineID).FirstOrDefault();

            //                    appAccount = appParalles.ApprovalParalleLine.Account;
            //                }
            //                else
            //                {
            //                    appAccount = appH.ApprovalLine.Account;
            //                }

            //                //if (Model.ApprovalParalleLine.Where(m => m.ID == item.ApprovalLineID).Count() > 0)
            //                //{
            //                //    var appParalles = Model.ApprovalParalleLine.Where(m => m.ID == item.ApprovalLineID).FirstOrDefault();

            //                //    var account = appParalles.Account;


            //                //    var appAccount = appH.ApprovalLine.Account;
            //                var aName = appAccount.AccountName + " " + appAccount.Position.PositionName;

            //                sbH.Append("<tr>");
            //                sbH.Append("<td style='border:solid #ddd;border-width: 1px 1px 0px 1px; padding:0 5px 0 5px;'>");
            //                sbH.Append("<div style='float:left;line-height:24px;font-size: 12px;'>" + aName + "</div>");
            //                sbH.Append("<div style='float:left;width:1px;height:12px;margin:6px 5px 0 4px;border-left:1px solid #eee;'></div>");
            //                sbH.Append("<div style='float:left;line-height:24px;font-size: 12px;'>" + appH.RegDate.ToString("yyyy-MM-dd") + "</div>");
            //                sbH.Append("</td>");
            //                sbH.Append("</tr>");
            //                sbH.Append("<tr>");
            //                sbH.Append("<td style='border: solid #ddd;border-width: 0px 1px 1px 1px; padding:0 5px 0 5px;'>");
            //                sbH.Append("<div style='line-height:24px;font-size: 12px;border-top:1px solid #eee;'>" + appH.Comment + "</div>");
            //                sbH.Append("</td>");
            //                sbH.Append("</tr>");
            //            }

            //            sbH.Append("</table>");
            //            sbH.Append("</div>");

            //            htmlString = htmlString + sbH;

            //        }

            //        //댓글
            //        var appcomment = _approvalDB.GetApprovalCommentsByDocumentCode(docID);

            //        appcomment = appcomment.Where(m => !string.IsNullOrEmpty(m.Comment)).OrderBy(p => p.RegDate).ToList();

            //        var appParalleLine = _approvalDB.GetApprovalParalleLineByDocumentCode(docID);

            //        if (appcomment.Count() > 0)
            //        {
            //            StringBuilder sbH = new StringBuilder();
            //            sbH.Append("<div style='margin:10px 0; font-size: 12px;'>");
            //            sbH.Append("<div style='line-height:30px;padding:0 0 0 2px;font-size: 12px;'>&nabla; " + _Language.Get("댓글") + "</div>");
            //            sbH.Append("<table style='width:100%;border-collapse:collapse;border-spacing:0px;font-size: 12px;'>");
            //            foreach (var appC in appcomment)
            //            {
            //                Account appAccount = null;
            //                if (appParalleLine.Where(m => m.ID == appC.ApprovalLineID).Any())
            //                {
            //                    appAccount = appParalleLine.Where(m => m.ID == appC.ApprovalLineID).FirstOrDefault().Account;
            //                }
            //                else
            //                {
            //                    appAccount = appC.ApprovalLine.Account;
            //                }
            //                //if (appcomment.Where(m => m.ApprovalLineID == appC.ApprovalLineID).Count() > 0)
            //                //{
            //                //    var appParalles = appParalleHis.Where(m => m.ApprovalLineID == appH.ApprovalLineID).FirstOrDefault();

            //                //    appAccount = appParalles.ApprovalParalleLine.Account;
            //                //}
            //                //else
            //                //{
            //                // appAccount = appC.ApprovalLine.Account;
            //                //}

            //                //if (Model.ApprovalParalleLine.Where(m => m.ID == item.ApprovalLineID).Count() > 0)
            //                //{
            //                //    var appParalles = Model.ApprovalParalleLine.Where(m => m.ID == item.ApprovalLineID).FirstOrDefault();

            //                //    var account = appParalles.Account;


            //                //    var appAccount = appH.ApprovalLine.Account;
            //                var aName = appAccount.AccountName + " " + appAccount.Position.PositionName;

            //                sbH.Append("<tr>");
            //                sbH.Append("<td style='border:solid #ddd;border-width: 1px 1px 0px 1px; padding:0 5px 0 5px;'>");
            //                sbH.Append("<div style='float:left;line-height:24px;font-size: 12px;'>" + aName + "</div>");
            //                sbH.Append("<div style='float:left;width:1px;height:12px;margin:6px 5px 0 4px;border-left:1px solid #eee;'></div>");
            //                sbH.Append("<div style='float:left;line-height:24px;font-size: 12px;'>" + appC.RegDate.ToString("yyyy-MM-dd") + "</div>");
            //                sbH.Append("</td>");
            //                sbH.Append("</tr>");
            //                sbH.Append("<tr>");
            //                sbH.Append("<td style='border: solid #ddd;border-width: 0px 1px 1px 1px; padding:0 5px 0 5px;'>");
            //                sbH.Append("<div style='line-height:24px;font-size: 12px;border-top:1px solid #eee;'>" + appC.Comment + "</div>");
            //                sbH.Append("</td>");
            //                sbH.Append("</tr>");
            //            }

            //            sbH.Append("</table>");
            //            sbH.Append("</div>");

            //            htmlString = htmlString + sbH;

            //        }
            //        //댓글 종료

            //        //첨부파일
            //        var docFiles = _approvalDB.GetApprovalAttachmentsByDocumentCode(docID);
            //        if (docFiles.Count() > 0)
            //        {
            //            StringBuilder sb2 = new StringBuilder();
            //            sb2.Append("<div style='margin:10px 0; font-size: 12px;'>");
            //            sb2.Append("<div style='line-height:30px;padding:0 0 0 2px;font-size: 12px;'>&nabla; " + _Language.Get("첨부파일") + "</div>");
            //            sb2.Append("<table style='width:100%;border-collapse:collapse;border-spacing:0px;font-size: 12px;'>");

            //            foreach (var file in docFiles)
            //            {
            //                var account = file.ApprovalLine.Account;
            //                string uploadName = account.AccountName;

            //                sb2.Append("<tr>");
            //                sb2.Append("<td style='border:1px solid #ddd;padding:0 5px 0 5px;'>");
            //                sb2.Append("<div style='float:left;line-height:24px;font-size: 12px;'>" + uploadName + "</div>");
            //                sb2.Append("<div style='float:left;width:1px;height:12px;margin:6px 5px 0 4px;border-left:1px solid #eee;'></div>");
            //                sb2.Append("<div style='float:left;line-height:24px;font-size: 12px;'>" + file.RegDate.ToString("yyyy-MM-dd") + "</div>");
            //                sb2.Append("<div style='float:left;width:1px;height:12px;margin:6px 5px 0 4px;border-left:1px solid #eee;'></div>");
            //                sb2.Append("<div style='float:left;line-height:24px;font-size: 12px;'>" + file.FileName + " </div>");
            //                sb2.Append("</td></tr>");
            //            }

            //            sb2.Append("</table>");
            //            sb2.Append("</div>");

            //            htmlString = htmlString + sb2;
            //        }

            //        htmlString = htmlString + "</body></html>";
            //        break;

            //}

            //var htmlToPdf = new HtmlToPdfConverter();

            //htmlToPdf.Margins.Left = 10;
            //htmlToPdf.Margins.Right = 10;
            //htmlToPdf.Margins.Top = 20;
            //htmlToPdf.Margins.Bottom = 10;

            //var pageOrientation = PageOrientation.Portrait;

            //if (checkPage == "Landscape")
            //{
            //    pageOrientation = PageOrientation.Landscape;
            //    htmlToPdf.Margins.Left = 20;
            //    htmlToPdf.Margins.Right = 10;
            //    htmlToPdf.Margins.Top = 10;
            //    htmlToPdf.Margins.Bottom = 10;
            //}

            //htmlToPdf.Size = PageSize.A4;
            //htmlToPdf.Orientation = pageOrientation;


            ////FileResult fileResult = new FileContentResult(htmlToPdf.GeneratePdf(htmlString, null), "application/pdf");
            //var btdata = htmlToPdf.GeneratePdf(htmlString, null);

            //var fileName = string.Format("{0}.pdf", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));

            //switch (pdfType)
            //{
            //    case "approval":
            //        docNumber = collection["docNumber"];
            //        fileName = string.Format("{0}.pdf", docNumber);
            //        break;
            //}
            //string SaveDirFile = filePath + fileName;
            //FileStream file = new FileStream(SaveDirFile, FileMode.Create);
            //file.Write(btdata, 0, btdata.Length);
            //file.Close();

        }
        #endregion

        private void CopyFolder(string sourceFolder, string destFolder)
        {
            if (!Directory.Exists(destFolder))
                Directory.CreateDirectory(destFolder);

            string[] files = Directory.GetFiles(sourceFolder);
            string[] folders = Directory.GetDirectories(sourceFolder);

            foreach (string file in files)
            {
                string name = Path.GetFileName(file);
                string dest = Path.Combine(destFolder, name);
                System.IO.File.Copy(file, dest, true);
            }

            foreach (string folder in folders)
            {
                string name = Path.GetFileName(folder);
                string dest = Path.Combine(destFolder, name);
                CopyFolder(folder, dest);
            }
        }


        [HttpPost]
        public FileResult DownloadZipFile(string idKeys)
        {
            string fpath = Server.MapPath("~/UploadResource/ApprovalTemp/Account_" + _accountID);
            bool exists_SubFolder = Directory.Exists(fpath);
            if (!exists_SubFolder)
            {
                Directory.CreateDirectory(fpath);
            }

            var chks = idKeys;
            var chkIDs = chks.Split(',');
            List<long> docIDs = new List<long>();
            foreach (var idStr in chkIDs)
            {
                var docID = Convert.ToInt64(idStr);
                docIDs.Add(docID);

                //문서번호로 폴더 생성

            }

            var attachments = _fundExeManagerDB.GetApprovalAttachmentsByApprovalDocumentIDs(docIDs);

            List<string> files = new List<string>();
            foreach (var item in attachments)
            {
                var documentNo = item.ApprovalDocument.DocumentNo;
                var oriFileName = item.FileName;
                var newFileName = documentNo + "_" + oriFileName;
                string sourceFilePath = item.FilePath;
                string destFilePath = Server.MapPath("~/UploadResource/ApprovalTemp/Account_" + _accountID + "/" + newFileName);

                System.IO.File.Copy(Server.MapPath(sourceFilePath), destFilePath, true);
                files.Add(destFilePath);
            }

            var fileName = string.Format("{0}_Files.zip", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
            var tempOutPutPath = Server.MapPath(Url.Content("/UploadResource/ApprovalTemp/Account_" + _accountID + "/")) + fileName;
            using (ZipOutputStream s = new ZipOutputStream(System.IO.File.Create(tempOutPutPath)))
            {
                s.SetLevel(9); // 0-9, 9 being the highest compression  

                byte[] buffer = new byte[4096];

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


        //선택 다운로드
        public FileResult DownloadExcel(string startDate, string endDate, string idKeys)
        {

            string docIDs = "";

            if (string.IsNullOrEmpty(idKeys))
            {
                docIDs = "";
            }
            else
            {
                docIDs = idKeys;
            }

            if (string.IsNullOrEmpty(startDate))
            {
                startDate = "";
            }

            if (string.IsNullOrEmpty(endDate))
            {
                endDate = "";
            }


            var excelDatas = _approvalDB.GetFundExeDocuments(startDate, endDate, docIDs);

            var fileName = string.Format("{0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.FirstOrDefault(x => x.Name == _Language.Get("전자결재"));
                worksheet = package.Workbook.Worksheets.Add(_Language.Get("전자결재"));
                //총17개 컬럼
                //문서서식 문서번호    문서제목 No
                //지급금액	거래처코드	거래처명	은행명	계좌번호	지급요청일	작성자	사업부	코스트센터	지급상태	   지급상태변경	  지급상태변경일시	비고

                worksheet.Column(1).Width = 20;//지급요청일
                worksheet.Column(2).Width = 60;//문서서식
                worksheet.Column(3).Width = 40; //문서번호
                worksheet.Column(4).Width = 60;//문서제목
                worksheet.Column(5).Width = 20;//NO
                worksheet.Column(6).Width = 20;//Currency
                worksheet.Column(7).Width = 20;//지급금액
                worksheet.Column(8).Width = 20;//거래처코드
                worksheet.Column(9).Width = 40;//거래처명
                worksheet.Column(10).Width = 20; //수령인
                worksheet.Column(11).Width = 30;//은행명
                worksheet.Column(12).Width = 20;//계좌번호
                worksheet.Column(13).Width = 20;//SwiftCode
                worksheet.Column(14).Width = 20;//작성자
                worksheet.Column(15).Width = 30;//사업부
                worksheet.Column(16).Width = 20;//코스트센터
                worksheet.Column(17).Width = 20;//지급상태
                worksheet.Column(18).Width = 20;//지급상태변경
                worksheet.Column(19).Width = 20;//지급상태변경일시
                worksheet.Column(20).Width = 100;//비고

                worksheet.Cells[1, 1].Value = _Language.Get("지급요청일");
                worksheet.Cells[1, 2].Value = _Language.Get("문서서식");
                worksheet.Cells[1, 3].Value = _Language.Get("문서번호");
                worksheet.Cells[1, 4].Value = _Language.Get("문서제목");
                worksheet.Cells[1, 5].Value = "No";
                worksheet.Cells[1, 6].Value = _Language.Get("Currency");
                worksheet.Cells[1, 7].Value = _Language.Get("지급금액");
                worksheet.Cells[1, 8].Value = _Language.Get("거래처코드");
                worksheet.Cells[1, 9].Value = _Language.Get("거래처명");
                worksheet.Cells[1, 10].Value = _Language.Get("수령인");
                worksheet.Cells[1, 11].Value = _Language.Get("은행명");
                worksheet.Cells[1, 12].Value = _Language.Get("계좌번호");
                worksheet.Cells[1, 13].Value = _Language.Get("Swift Code");
                worksheet.Cells[1, 14].Value = _Language.Get("작성자");
                worksheet.Cells[1, 15].Value = _Language.Get("사업부");
                worksheet.Cells[1, 16].Value = _Language.Get("코스트센터");
                worksheet.Cells[1, 17].Value = _Language.Get("지급상태");
                worksheet.Cells[1, 18].Value = _Language.Get("지급상태변경");
                worksheet.Cells[1, 19].Value = _Language.Get("지급상태변경일시");
                worksheet.Cells[1, 20].Value = _Language.Get("비고");

                worksheet.Row(1).Height = 30;

                worksheet.Row(1).Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                worksheet.Row(1).Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;


                ExcelRange cells = worksheet.Cells[1, 1, 1, 20];
                cells.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                cells.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                cells.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                cells.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;

                Color colFromHex = ColorTranslator.FromHtml("#e2efda");
                cells.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                cells.Style.Fill.BackgroundColor.SetColor(colFromHex);

                int totalCount = excelDatas.Count();


                int i = 2;
                foreach (var item in excelDatas)
                {
                    worksheet.Row(i).Height = 20;
                    worksheet.Row(i).Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;
                    //총17개 컬럼
                    //문서서식 문서번호    문서제목 No
                    //지급금액	거래처코드	거래처명	은행명	계좌번호	지급요청일	작성자	사업부	코스트센터	지급상태	   지급상태변경	  지급상태변경일시	비고

                    var dueDate = "";
                    if (item.DueDate != null)
                    {
                        dueDate = item.DueDate.Value.ToString("yyyy-MM-dd");
                    }

                    worksheet.Cells[i, 1].Value = dueDate;
                    worksheet.Cells[i, 2].Value = item.Name;
                    worksheet.Cells[i, 1, i, 19].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                    worksheet.Cells[i, 3].Value = item.DocumentNo;
                    worksheet.Cells[i, 4].Value = item.Title;
                    worksheet.Cells[i, 4].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Left;

                    worksheet.Cells[i, 5].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                    worksheet.Cells[i, 5].Value = item.RowNo;
                    worksheet.Cells[i, 6].Value = item.Curreny;
                    worksheet.Cells[i, 7].Value = item.TotalAmt;
                    worksheet.Cells[i, 7].Style.Numberformat.Format = "#,##0";
                    worksheet.Cells[i, 7].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Right;
                    worksheet.Cells[i, 8].Value = item.AccountNum;
                    worksheet.Cells[i, 9].Value = item.VendName;
                    worksheet.Cells[i, 10].Value = item.BankAccountOwner;
                    worksheet.Cells[i, 11].Value = item.BankName;
                    worksheet.Cells[i, 12].Value = item.BankAccountNum;
                    worksheet.Cells[i, 13].Value = item.SwiftCode;

                    worksheet.Cells[i, 14].Value = item.WriteUser;
                    worksheet.Cells[i, 15].Value = item.CorporationName;
                    worksheet.Cells[i, 16].Value = item.CostCenterName;
                    worksheet.Cells[i, 17].Value = item.PayHistoryPreData;
                    worksheet.Cells[i, 18].Value = item.PayHistoryAccountName;

                    var histDate = "";
                    if (item.PayHistoryDate != null)
                    {
                        histDate = item.PayHistoryDate.Value.ToString("yyyy-MM-dd");
                    }

                    worksheet.Cells[i, 19].Value = histDate;
                    worksheet.Cells[i, 20].Value = item.PayRemark;

                    i = i + 1;
                }
                if (totalCount > 0)
                {
                    ExcelRange cells2 = worksheet.Cells[2, 1, totalCount + 1, 20];
                    cells2.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    cells2.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    cells2.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    cells2.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    cells2.Style.Font.SetFromFont(new System.Drawing.Font("맑은 고딕", 11));
                }
                var FileBytesArray = package.GetAsByteArray();
                FileResult fileResult = new FileContentResult(FileBytesArray, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
                {
                    FileDownloadName = fileName
                };
                return fileResult;



            }

        }


        //전체 다운로드
        public FileResult DownloadExcelTot(int fundExeManagerDocumentID, int fundExeManagerCorporationID, string searchStr, string isApproval, string payment, string startDate, string endDate)
        {
            var excelDatas = _approvalDB.GetFundExeTotDocuments(fundExeManagerDocumentID, fundExeManagerCorporationID, searchStr, isApproval, payment, startDate, endDate);

            //var excelDatas = _approvalDB.GetFundExeDocuments(startDate, endDate, docIDs);

            var fileName = string.Format("{0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.FirstOrDefault(x => x.Name == _Language.Get("전자결재"));
                worksheet = package.Workbook.Worksheets.Add(_Language.Get("전자결재"));
                //총17개 컬럼
                //문서서식 문서번호    문서제목 No
                //지급금액	거래처코드	거래처명	은행명	계좌번호	지급요청일	작성자	사업부	코스트센터	지급상태	   지급상태변경	  지급상태변경일시	비고

                worksheet.Column(1).Width = 20;//지급요청일
                worksheet.Column(2).Width = 60;//문서서식
                worksheet.Column(3).Width = 40; //문서번호
                worksheet.Column(4).Width = 60;//문서제목
                worksheet.Column(5).Width = 20;//NO
                worksheet.Column(6).Width = 20;//Currency
                worksheet.Column(7).Width = 20;//지급금액
                worksheet.Column(8).Width = 20;//거래처코드
                worksheet.Column(9).Width = 40;//거래처명
                worksheet.Column(10).Width = 20; //수령인
                worksheet.Column(11).Width = 30;//은행명
                worksheet.Column(12).Width = 20;//계좌번호
                worksheet.Column(13).Width = 20;//SwiftCode
                worksheet.Column(14).Width = 20;//작성자
                worksheet.Column(15).Width = 30;//사업부
                worksheet.Column(16).Width = 20;//코스트센터
                worksheet.Column(17).Width = 20;//지급상태
                worksheet.Column(18).Width = 20;//지급상태변경
                worksheet.Column(19).Width = 20;//지급상태변경일시
                worksheet.Column(20).Width = 100;//비고

                worksheet.Cells[1, 1].Value = _Language.Get("지급요청일");
                worksheet.Cells[1, 2].Value = _Language.Get("문서서식");
                worksheet.Cells[1, 3].Value = _Language.Get("문서번호");
                worksheet.Cells[1, 4].Value = _Language.Get("문서제목");
                worksheet.Cells[1, 5].Value = "No";
                worksheet.Cells[1, 6].Value = _Language.Get("Currency");
                worksheet.Cells[1, 7].Value = _Language.Get("지급금액");
                worksheet.Cells[1, 8].Value = _Language.Get("거래처코드");
                worksheet.Cells[1, 9].Value = _Language.Get("거래처명");
                worksheet.Cells[1, 10].Value = _Language.Get("수령인");
                worksheet.Cells[1, 11].Value = _Language.Get("은행명");
                worksheet.Cells[1, 12].Value = _Language.Get("계좌번호");
                worksheet.Cells[1, 13].Value = _Language.Get("Swift Code");
                worksheet.Cells[1, 14].Value = _Language.Get("작성자");
                worksheet.Cells[1, 15].Value = _Language.Get("사업부");
                worksheet.Cells[1, 16].Value = _Language.Get("코스트센터");
                worksheet.Cells[1, 17].Value = _Language.Get("지급상태");
                worksheet.Cells[1, 18].Value = _Language.Get("지급상태변경");
                worksheet.Cells[1, 19].Value = _Language.Get("지급상태변경일시");
                worksheet.Cells[1, 20].Value = _Language.Get("비고");

                worksheet.Row(1).Height = 30;

                worksheet.Row(1).Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                worksheet.Row(1).Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;


                ExcelRange cells = worksheet.Cells[1, 1, 1, 20];
                cells.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                cells.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                cells.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                cells.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;

                Color colFromHex = ColorTranslator.FromHtml("#e2efda");
                cells.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                cells.Style.Fill.BackgroundColor.SetColor(colFromHex);

                int totalCount = excelDatas.Count();


                int i = 2;
                foreach (var item in excelDatas)
                {
                    worksheet.Row(i).Height = 20;
                    worksheet.Row(i).Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;
                    //총17개 컬럼
                    //문서서식 문서번호    문서제목 No
                    //지급금액	거래처코드	거래처명	은행명	계좌번호	지급요청일	작성자	사업부	코스트센터	지급상태	   지급상태변경	  지급상태변경일시	비고

                    var dueDate = "";
                    if (item.DueDate != null)
                    {
                        dueDate = item.DueDate.Value.ToString("yyyy-MM-dd");
                    }

                    worksheet.Cells[i, 1].Value = dueDate;
                    worksheet.Cells[i, 2].Value = item.Name;
                    worksheet.Cells[i, 1, i, 19].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                    worksheet.Cells[i, 3].Value = item.DocumentNo;
                    worksheet.Cells[i, 4].Value = item.Title;
                    worksheet.Cells[i, 4].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Left;

                    worksheet.Cells[i, 5].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                    worksheet.Cells[i, 5].Value = item.RowNo;
                    worksheet.Cells[i, 6].Value = item.Curreny;
                    worksheet.Cells[i, 7].Value = item.TotalAmt;
                    worksheet.Cells[i, 7].Style.Numberformat.Format = "#,##0";
                    worksheet.Cells[i, 7].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Right;
                    worksheet.Cells[i, 8].Value = item.AccountNum;
                    worksheet.Cells[i, 9].Value = item.VendName;
                    worksheet.Cells[i, 10].Value = item.BankAccountOwner;
                    worksheet.Cells[i, 11].Value = item.BankName;
                    worksheet.Cells[i, 12].Value = item.BankAccountNum;
                    worksheet.Cells[i, 13].Value = item.SwiftCode;

                    worksheet.Cells[i, 14].Value = item.WriteUser;
                    worksheet.Cells[i, 15].Value = item.CorporationName;
                    worksheet.Cells[i, 16].Value = item.CostCenterName;
                    worksheet.Cells[i, 17].Value = item.PayHistoryPreData;
                    worksheet.Cells[i, 18].Value = item.PayHistoryAccountName;

                    var histDate = "";
                    if (item.PayHistoryDate != null)
                    {
                        histDate = item.PayHistoryDate.Value.ToString("yyyy-MM-dd");
                    }

                    worksheet.Cells[i, 19].Value = histDate;
                    worksheet.Cells[i, 20].Value = item.PayRemark;

                    i = i + 1;
                }

                if (totalCount > 0)
                {
                    ExcelRange cells2 = worksheet.Cells[2, 1, totalCount + 1, 20];
                    cells2.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    cells2.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    cells2.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    cells2.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    cells2.Style.Font.SetFromFont(new System.Drawing.Font("맑은 고딕", 11));
                }
                var FileBytesArray = package.GetAsByteArray();
                FileResult fileResult = new FileContentResult(FileBytesArray, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
                {
                    FileDownloadName = fileName
                };
                return fileResult;



            }

        }

    }
}
