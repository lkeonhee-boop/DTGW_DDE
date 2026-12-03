using NGI.Core.Models;
using NGI.Common.Enums;
using NGI.Core.WebInterfaces;
using NGI.Web.Filters;
using PagedList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using OfficeOpenXml;
using NGI.Common.Resources;
using System.Drawing;

namespace NGI.Web.Controllers
{
    [LoginCheck]
    public class ExpTaxManagerController : BaseController
    {
        private readonly IServiceAuth _authDB;
        private readonly IExpTaxBill _expTaxBillDB;
        private readonly IExpGeneral _generalDB;
        private readonly IServiceAudit _auditDB;
        private readonly IAccount _accountDB;
        private readonly IApprovalManager _approvalManagerDB;
        public ExpTaxManagerController(IServiceAuth authDB, IExpTaxBill expTaxBillDB, IExpGeneral generalDB, IServiceAudit auditDB, IAccount accountDB, IApprovalManager approvalManagerDB)
        {
            _authDB = authDB;
            _expTaxBillDB = expTaxBillDB;
            _generalDB = generalDB;
            _accountDB = accountDB;            
            _auditDB = auditDB;
            _approvalManagerDB = approvalManagerDB;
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

            var corporations = _approvalManagerDB.GetApprovalCorporationList("use");
            ViewBag.CorporationLists = corporations;
            return View();
        }

        [AjaxOnly]
        public ActionResult TaxBillList(int? page, int? status, string startDateStr, string endDateStr, string searchStr, int? corp) {
            if (page == null || page == 0) { page = 1; }
            ViewBag.page = page;

            if (status == null) { status = 0; }
            ViewBag.Status = status;

            if (corp == null ) 
            { 
                corp = 0; 
            }
            string bizno = "";
            if (corp.Value > 0)
            {
                var corporation = _approvalManagerDB.GetApprovalCorporationByCode(corp.Value);
                bizno = corporation.CompanyNo;
            }
            var toDay = DateTime.Now;
            var endDay = Convert.ToDateTime(toDay.ToShortDateString());
            var startDay = Convert.ToDateTime(toDay.AddMonths(-1).ToShortDateString());

            if (!string.IsNullOrEmpty(startDateStr))
            {
                startDay = Convert.ToDateTime(startDateStr);
            }
            ViewBag.StartDateStr = startDateStr;
            if (!string.IsNullOrEmpty(endDateStr))
            {
                endDay = Convert.ToDateTime(endDateStr);
            }
            ViewBag.EndDateStr = endDateStr;
            
            var tbs = _expTaxBillDB.GetExpTaxListAll();
            tbs = tbs.Where(m => m.WriteDateTime <= endDay && m.WriteDateTime >= startDay);
            if(bizno != "")
            {
                tbs = tbs.Where(m => m.InvoiceeCorpNum.Replace("-","") == bizno.Replace("-", ""));
            }
            if (status != 0)
            {
                tbs = tbs.Where(m => m.TaxStatus == status);
            }

            if (!string.IsNullOrEmpty(searchStr))
            {
                tbs = tbs.Where(m => m.InvoicerCorpName.Contains(searchStr) || m.InvoicerCorpNum.Contains(searchStr));
            }
            ViewBag.SearchStr = searchStr;

            int totalCount = tbs.Count();
            ViewBag.totalCount = totalCount;
            int pageSize = 8; // (pageCount ?? 10);
            int pageNumber = (page ?? 1);
            int maxPage = (totalCount / pageSize) + (totalCount % pageSize > 0 ? 1 : 0);
            ViewBag.MaxPage = maxPage;

            var currencies = _generalDB.GetExpCurrencyAll();
            ViewBag.Currencies = currencies;

            return View(tbs.ToPagedList(pageNumber, pageSize));
        }

        public FileResult ConvertorExcel(int status, string startDateStr, string endDateStr, string searchStr, int? corp) {
            if (corp == null)
            {
                corp = 0;
            }
            string bizno = "";
            if (corp.Value > 0)
            {
                var corporation = _approvalManagerDB.GetApprovalCorporationByCode(corp.Value);
                bizno = corporation.CompanyNo;
            }
            var toDay = DateTime.Now;
            var startDay = Convert.ToDateTime(toDay.AddMonths(-1).ToShortDateString());
            var endDay = Convert.ToDateTime(toDay.AddDays(1).ToShortDateString());

            if (!string.IsNullOrEmpty(startDateStr))
            {
                startDay = Convert.ToDateTime(startDateStr);
            }

            if (!string.IsNullOrEmpty(endDateStr))
            {
                endDay = Convert.ToDateTime(endDateStr).AddDays(1);
            }

            var fileName = string.Format("{0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
            using (var package = new ExcelPackage()) {
                var worksheet = package.Workbook.Worksheets.FirstOrDefault(x => x.Name == _Language.Get("세금계산서 현황"));
                worksheet = package.Workbook.Worksheets.Add(_Language.Get("세금계산서 현황"));

                var tbs = _expTaxBillDB.GetExpTaxListAll();
                tbs = tbs.Where(m => m.WriteDateTime <= endDay && m.WriteDateTime >= startDay);
                if (bizno != "")
                {
                    tbs = tbs.Where(m => m.InvoiceeCorpNum.Replace("-", "") == bizno.Replace("-", ""));
                }
                if (status != 0)
                {
                    tbs = tbs.Where(m => m.TaxStatus == status);
                }

                if (!string.IsNullOrEmpty(searchStr))
                {
                    tbs = tbs.Where(m => m.InvoicerCorpName.Contains(searchStr) || m.InvoicerCorpNum.Contains(searchStr));
                }

                int totalCount = tbs.Count();

                var excelList = tbs.ToList();
                worksheet.Column(1).Width = 15;
                worksheet.Column(2).Width = 20;
                worksheet.Column(3).Width = 30;
                worksheet.Column(4).Width = 10;
                worksheet.Column(5).Width = 80;
                worksheet.Column(6).Width = 20;
                worksheet.Column(7).Width = 20;
                worksheet.Column(8).Width = 40;
                worksheet.Column(9).Width = 80;
                worksheet.Column(10).Width = 20;
                worksheet.Column(11).Width = 30;
                worksheet.Column(12).Width = 30;
                worksheet.Column(13).Width = 30;
                worksheet.Column(14).Width = 40;
                worksheet.Column(15).Width = 40;
                worksheet.Column(16).Width = 40;
                worksheet.Column(17).Width = 100;
                worksheet.Column(18).Width = 15;

                worksheet.Cells[1, 1].Value = _Language.Get("문서번호");
                worksheet.Cells[1, 2].Value = _Language.Get("사업자등록번호");
                worksheet.Cells[1, 3].Value = _Language.Get("발행번호");
                worksheet.Cells[1, 4].Value = _Language.Get("통화");
                worksheet.Cells[1, 5].Value = _Language.Get("품목");
                worksheet.Cells[1, 6].Value = _Language.Get("대표자");
                worksheet.Cells[1, 7].Value = _Language.Get("작성일");
                worksheet.Cells[1, 8].Value = _Language.Get("구매처");
                worksheet.Cells[1, 9].Value = _Language.Get("공급자 주소");
                worksheet.Cells[1, 10].Value = _Language.Get("상태");
                worksheet.Cells[1, 11].Value = _Language.Get("공급가액");
                worksheet.Cells[1, 12].Value = _Language.Get("부가세");
                worksheet.Cells[1, 13].Value = _Language.Get("총금액");
                worksheet.Cells[1, 14].Value = "E-Mail";
                worksheet.Cells[1, 15].Value = _Language.Get("공급받는자 사업자번호");
                worksheet.Cells[1, 16].Value = _Language.Get("공급받는자") + " E-Mail";
                worksheet.Cells[1, 17].Value = _Language.Get("비고");
                worksheet.Cells[1, 18].Value = _Language.Get("CostCenter");

                worksheet.Row(1).Height = 30;

                worksheet.Row(1).Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                worksheet.Row(1).Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;

                ExcelRange cells = worksheet.Cells[1, 1, 1, 18];
                cells.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                cells.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                cells.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                cells.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;

                Color colFromHex = ColorTranslator.FromHtml("#e2efda");
                cells.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                cells.Style.Fill.BackgroundColor.SetColor(colFromHex);

                var currencies = _generalDB.GetExpCurrencyAll();

                for (int i = 2; i <= (totalCount + 1); i++) {
                    int j = i - 2;
                    worksheet.Row(i).Height = 20;
                    var item = excelList[j];

                    string curCode = "KRW";
                    if (item.ExpCurrencyID != 0 && item.ExpCurrencyID != null)
                    {
                        var cur = currencies.Where(m => m.ID == (int)item.ExpCurrencyID).FirstOrDefault();
                        curCode = cur.Code;
                    }
                    var docNo = "";
                    var CostCenter = "";
                    if (item.ExpTaxBill.Where(m => m.ExpTaxListID == item.ID).Any())
                    {
                        docNo = item.ExpTaxBill.Where(m => m.ExpTaxListID == item.ID).Select(m => m.ApprovalDocument.DocumentNo).FirstOrDefault();
                        CostCenter = item.ExpTaxBill.Where(m => m.ExpTaxListID == item.ID).FirstOrDefault().ExpCostCenter.Name;
                    }
                    if (item.ExpETaxBill.Where(m => m.ExpTaxListID == item.ID).Any())
                    {
                        docNo = item.ExpETaxBill.Where(m => m.ExpTaxListID == item.ID).Select(m => m.ApprovalDocument.DocumentNo).FirstOrDefault();
                        CostCenter = item.ExpETaxBill.Where(m => m.ExpTaxListID == item.ID).FirstOrDefault().ExpCostCenter.Name;
                    }

                    worksheet.Cells[i, 1].Value = docNo;
                    worksheet.Cells[i, 2].Value = item.InvoicerCorpNum;
                    worksheet.Cells[i, 3].Value = item.NTSSendKey;
                    worksheet.Cells[i, 4].Value = curCode;
                    worksheet.Cells[i, 5].Value = item.ItemName;
                    worksheet.Cells[i, 6].Value = item.InvoicerCEOName;
                    worksheet.Cells[i, 7].Value = item.WriteDateTime.ToString("yyyy-MM-dd");
                    worksheet.Cells[i, 8].Value = item.InvoicerCorpName;
                    worksheet.Cells[i, 9].Value = item.InvoicerAddr;
                    worksheet.Cells[i, 10].Value = item.TaxStatusStr;
                    worksheet.Cells[i, 11].Style.Numberformat.Format = "#,##0";
                    worksheet.Cells[i, 11].Value = item.SupplyAmt;
                    worksheet.Cells[i, 12].Style.Numberformat.Format = "#,##0";
                    worksheet.Cells[i, 12].Value = item.Vat;
                    worksheet.Cells[i, 13].Style.Numberformat.Format = "#,##0";
                    worksheet.Cells[i, 13].Value = item.TotalAmt;
                    worksheet.Cells[i, 14].Value = item.InvoicerEmail;
                    worksheet.Cells[i, 15].Value = item.InvoiceeCorpNum;
                    worksheet.Cells[i, 16].Value = item.InvoiceeEmail;
                    worksheet.Cells[i, 17].Value = item.Remark1;
                    worksheet.Cells[i, 18].Value = CostCenter;

                }
                ExcelRange cells2 = worksheet.Cells[2, 1, totalCount + 1, 18];
                cells2.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                cells2.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                cells2.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                cells2.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                cells2.Style.Font.SetFromFont(new System.Drawing.Font("맑은 고딕", 11));

                var FileBytesArray = package.GetAsByteArray();
                FileResult fileResult = new FileContentResult(FileBytesArray, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
                {
                    FileDownloadName = fileName
                };
                return fileResult;

            }

        }


        [AjaxOnly]
        [HttpPost]
        public string ChangeStatus(int status, long[] etaxIDs)
        {
            string result = "fail";

            var extb =_expTaxBillDB.GetExpTaxListAll();
            foreach (var id in etaxIDs)
            {
                var ext = extb.Where(m => m.ID == id).FirstOrDefault();
                var toDay = DateTime.Now;
                var account = _accountDB.GetAccountByCode(_accountID);
                string stat = status == 10 ? "미작성" : "완료";
                string auditstring = ext.NTSSendKey + "=>" + stat;
                ServiceAudit audit = new ServiceAudit
                {
                    AccountID = _accountID,
                    Name = account.AccountName,
                    WhenDate = toDay,
                    WhereString = auditstring,
                    DirectObject = (int)ServiceDirectObject.세금계산서,
                    Act = (int)ServiceAct.수정,
                    LogLevel = 2,
                    IPAddress = GetUserIP()
                };
                _auditDB.AddServiceAudit(audit);
            }


            _expTaxBillDB.ExpTaxBillListChangeStatus(status ,etaxIDs,_accountID);
            result = "success";
            return result;
        }


    }
}