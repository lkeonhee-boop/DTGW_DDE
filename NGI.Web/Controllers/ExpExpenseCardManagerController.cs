using NGI.Common.Helpers;
using NGI.Common.Resources;
using NGI.Core.WebInterfaces;
using NGI.Web.Filters;
using OfficeOpenXml;
using PagedList;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NGI.Web.Controllers
{
    [LoginCheck]
    public class ExpExpenseCardManagerController : BaseController
    {
        private readonly IServiceAuth _authDB;
        private readonly IExpCard _expCardDB;
        private readonly IAccount _accountDB;
        public ExpExpenseCardManagerController(IServiceAuth authDB, IAccount accountDB, IExpCard expCardDB)
        {
            _authDB = authDB;
            _accountDB = accountDB;

            _expCardDB = expCardDB;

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
        public ActionResult ExpExpenseCardList(int? page,int? status, string startDateStr, string endDateStr, string searchStr, string sorting, string useType) {
            if (page == null || page == 0) { page = 1; }
            ViewBag.page = page;

            if (status == null) { status = 0; }
            ViewBag.Status = status;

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

            var cardLists = _expCardDB.GetExpCardApvList();
            
            //20210730 VOC480 카드사용여부에 따른 필터링 추가
            if (useType != "all" && useType != null)
            {
                var chk = false;
                if (useType == "yes")
                {
                    chk = true;
                }
                cardLists = cardLists.Where(m => m.ExpCard.UseYn == chk);
            }

            cardLists = cardLists.Where(m => m.AppDate < endDay && m.AppDate > startDay);

            if (status != 0) {
                cardLists = cardLists.Where(m => m.ApvStatus == status);
            }

            if (!string.IsNullOrEmpty(searchStr))
            {
                //2022-07-26 : 카드번호 암호화로 인해서 일단 리스트 만들어서 복호화하고, 비교해서 해당 카드이면 카드 넘버를 이용해서 검색
                var cards = cardLists.Select(m => m.ExpCard).Distinct().ToList();

                List<int> cardSearchIDs = new List<int>();
                foreach (var card in cards)
                {
                    var encCardNum = card.CardNoEnc;
                    var cardNum = ClsCrypto.Decrypt(encCardNum, _cardNumKey);
                    if (cardNum.Contains(searchStr))
                    {
                        cardSearchIDs.Add(card.ID);
                    }
                }

                cardLists = cardLists.Where(m => cardSearchIDs.Contains(m.ExpCardID) || m.Mestnm.Contains(searchStr));
            }
            ViewBag.SearchStr = searchStr;

            if (!string.IsNullOrEmpty(sorting))
            {
                switch (sorting)
                {
                    case "cardNo":
                        cardLists = cardLists.OrderBy(m => m.Cardno).ThenByDescending(m => m.AppDate);
                        break;
                    case "cardNo_desc":
                        cardLists = cardLists.OrderByDescending(m => m.Cardno).ThenByDescending(m => m.AppDate);
                        break;
                    case "appNo":
                        cardLists = cardLists.OrderBy(m => m.Apvno).ThenByDescending(m => m.AppDate);
                        break;
                    case "appNo_desc":
                        cardLists = cardLists.OrderByDescending(m => m.Apvno).ThenByDescending(m => m.AppDate);
                        break;
                    case "appDate":
                        cardLists = cardLists.OrderBy(m => m.AppDate);
                        break;
                    case "appDate_desc":
                        cardLists = cardLists.OrderByDescending(m => m.AppDate);
                        break;
                    case "status":
                        cardLists = cardLists.OrderBy(m => m.ApvStatusStr).ThenByDescending(m => m.AppDate);
                        break;
                    case "status_desc":
                        cardLists = cardLists.OrderByDescending(m => m.ApvStatusStr).ThenByDescending(m => m.AppDate);
                        break;
                    default:
                        cardLists = cardLists.OrderByDescending(m => m.AppDate);
                        break;
                }
            }
            ViewBag.Sorting = sorting;

            int totalCount = cardLists.Count();
            ViewBag.totalCount = totalCount;
            int pageSize = 8; // (pageCount ?? 10);
            int pageNumber = (page ?? 1);
            int maxPage = (totalCount / pageSize) + (totalCount % pageSize > 0 ? 1 : 0);
            ViewBag.MaxPage = maxPage;

            //사용자 - 작성자 리스트 얻기
            int start = ((int)page - 1) * pageSize;
            var accountID1s = cardLists.Skip(start).Take(pageSize).Where(m => m.UserID != 0).Select(m => m.UserID).ToList();
            var accountID2s = cardLists.Skip(start).Take(pageSize).Where(m => m.WriterID != 0).Select(m => m.WriterID).ToList();
            var account1s = _accountDB.GetAccountsByCodes(accountID1s);
            ViewBag.Account1s = account1s;
            var account2s = _accountDB.GetAccountsByCodes(accountID2s);
            ViewBag.Account2s = account2s;

            return View(cardLists.ToPagedList(pageNumber, pageSize));
        }

        public FileResult ConvertorExcel(int status, string startDateStr, string endDateStr, string searchStr, string sorting, string useType) {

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

            var cardLists = _expCardDB.GetExpCardApvList();

            //20210730 VOC480 카드사용여부에 따른 필터링 추가
            if (useType != "all" && useType != null)
            {
                var chk = false;
                if (useType == "yes")
                {
                    chk = true;
                }
                cardLists = cardLists.Where(m => m.ExpCard.UseYn == chk);
            }

            cardLists = cardLists.Where(m => m.AppDate < endDay && m.AppDate > startDay);

            if (status != 0)
            {
                cardLists = cardLists.Where(m => m.ApvStatus == status);
            }

            //if (!string.IsNullOrEmpty(searchStr))
            //{
            //    cardLists = cardLists.Where(m => m.Mestnm.Contains(searchStr) || m.ExpCard.CardNo.Contains(searchStr));
            //}
            if (!string.IsNullOrEmpty(searchStr))
            {
                //2022-07-26 : 카드번호 암호화로 인해서 일단 리스트 만들어서 복호화하고, 비교해서 해당 카드이면 카드 넘버를 이용해서 검색
                var cards = cardLists.Select(m => m.ExpCard).Distinct().ToList();

                List<int> cardSearchIDs = new List<int>();
                foreach (var card in cards)
                {
                    var encCardNum = card.CardNoEnc;
                    var cardNum = ClsCrypto.Decrypt(encCardNum, _cardNumKey);
                    if (cardNum.Contains(searchStr))
                    {
                        cardSearchIDs.Add(card.ID);
                    }
                }

                cardLists = cardLists.Where(m => cardSearchIDs.Contains(m.ExpCardID) || m.Mestnm.Contains(searchStr));
            }

            if (!string.IsNullOrEmpty(sorting))
            {
                switch (sorting)
                {
                    case "cardNo":
                        cardLists = cardLists.OrderBy(m => m.Cardno).ThenByDescending(m => m.AppDate);
                        break;
                    case "cardNo_desc":
                        cardLists = cardLists.OrderByDescending(m => m.Cardno).ThenByDescending(m => m.AppDate);
                        break;
                    case "appNo":
                        cardLists = cardLists.OrderBy(m => m.Apvno).ThenByDescending(m => m.AppDate);
                        break;
                    case "appNo_desc":
                        cardLists = cardLists.OrderByDescending(m => m.Apvno).ThenByDescending(m => m.AppDate);
                        break;
                    case "appDate":
                        cardLists = cardLists.OrderBy(m => m.AppDate);
                        break;
                    case "appDate_desc":
                        cardLists = cardLists.OrderByDescending(m => m.AppDate);
                        break;
                    case "status":
                        cardLists = cardLists.OrderBy(m => m.ApvStatusStr).ThenByDescending(m => m.AppDate);
                        break;
                    case "status_desc":
                        cardLists = cardLists.OrderByDescending(m => m.ApvStatusStr).ThenByDescending(m => m.AppDate);
                        break;
                    default:
                        cardLists = cardLists.OrderByDescending(m => m.AppDate);
                        break;
                }
            }

            var excelList = cardLists.ToList();

            var accountID1s = excelList.Where(m => m.UserID != 0).Select(m => m.UserID).ToList();
            var accountID2s = excelList.Where(m => m.WriterID != 0).Select(m => m.WriterID).ToList();
            var account1s = _accountDB.GetAccountsByCodes(accountID1s);
            var account2s = _accountDB.GetAccountsByCodes(accountID2s);

            var fileName = string.Format("{0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
            using (var package = new ExcelPackage()) {
                var worksheet = package.Workbook.Worksheets.FirstOrDefault(x => x.Name == "CardData");
                worksheet = package.Workbook.Worksheets.Add("CardData");

                var totalCount = excelList.Count();

                worksheet.Column(1).Width = 20;
                worksheet.Column(2).Width = 20;
                worksheet.Column(3).Width = 20;
                worksheet.Column(4).Width = 20;
                worksheet.Column(5).Width = 20;
                worksheet.Column(6).Width = 20;
                worksheet.Column(7).Width = 20;
                worksheet.Column(8).Width = 20;
                worksheet.Column(9).Width = 20;
                worksheet.Column(10).Width = 20;
                worksheet.Column(11).Width = 20;
                worksheet.Column(12).Width = 20;
                worksheet.Column(13).Width = 20;
                worksheet.Column(14).Width = 20;
                worksheet.Column(15).Width = 20;
                worksheet.Column(16).Width = 20;
                worksheet.Column(17).Width = 20;
                worksheet.Column(18).Width = 20;
                worksheet.Column(19).Width = 20;
                worksheet.Column(20).Width = 20;

                worksheet.Cells[1, 1].Value = "카드사";
                worksheet.Cells[1, 2].Value = "카드구분";
                worksheet.Cells[1, 3].Value = "발급자 사업자 번호";
                worksheet.Cells[1, 4].Value = "카드번호";
                worksheet.Cells[1, 5].Value = "사용자";
                worksheet.Cells[1, 6].Value = "승인번호";
                worksheet.Cells[1, 7].Value = "사용일시";
                worksheet.Cells[1, 8].Value = "회계일자";
                worksheet.Cells[1, 9].Value = "공급가";
                worksheet.Cells[1, 10].Value = "부가세";
                worksheet.Cells[1, 11].Value = "합계";
                worksheet.Cells[1, 12].Value = "통화";
                worksheet.Cells[1, 13].Value = "외화금액";
                worksheet.Cells[1, 14].Value = "가맹점";
                worksheet.Cells[1, 15].Value = "가맹점주소";
                worksheet.Cells[1, 16].Value = "가맹점 사업자 번호";
                worksheet.Cells[1, 17].Value = "업종";
                worksheet.Cells[1, 18].Value = "작성자";
                worksheet.Cells[1, 19].Value = "상태";
                worksheet.Cells[1, 20].Value = "사유";

                worksheet.Row(1).Height = 30;
                worksheet.Row(1).Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                worksheet.Row(1).Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;

                //worksheet.Column(5).Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                //worksheet.Column(5).Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;

                ExcelRange cells = worksheet.Cells[1, 1, 1, 20];
                cells.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                cells.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                cells.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                cells.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;

                Color colFromHex = ColorTranslator.FromHtml("#e2efda");
                cells.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                cells.Style.Fill.BackgroundColor.SetColor(colFromHex);

                worksheet.View.FreezePanes(2, 6);

                for (int i = 2; i <= (totalCount + 1); i++) {
                    int j = i - 2;

                    worksheet.Row(i).Height = 20;
                    var item = excelList[j];

                    string cardSa = item.ExpCard.CardBrandName;
                    string cardType = "개인형";
                    if (item.ExpCard.CardDiv == "A") {
                        cardType = "기업형";
                    }

                    string userName = "";
                    var user = account1s.Where(m => m.ID == item.UserID).FirstOrDefault();
                    if (user != null)
                    {
                        userName = user.AccountName;
                    }

                    string writeName = "";
                    var write = account2s.Where(m => m.ID == item.WriterID).FirstOrDefault();
                    if (write != null)
                    {
                        writeName = write.AccountName;
                    }

                    decimal splyamt = 0;
                    if (item.Splyamt != null)
                    {
                        splyamt = item.Splyamt.Value;
                    }

                    decimal vat = 0;
                    if (item.Vatamt != null)
                    {
                        vat = item.Vatamt.Value;
                    }

                    decimal purchtot = 0;
                    if (item.Purchtot != null)
                    {
                        purchtot = item.Purchtot.Value;
                    }

                    decimal apvtot = 0;
                    if (item.Apvtot != null)
                    {
                        apvtot = item.Apvtot.Value;
                    }

                    string address = item.Mestaddr1 +" "+ item.Mestaddr2;

                    var cardNumber = item.Cardno;
                    string cardNum = item.Cardno;
                    if (cardNum.Length == 16) {
                        List<string> subStrings = new List<string>();
                        subStrings.Add(cardNumber.Substring(0, 4));
                        subStrings.Add(cardNumber.Substring(4, 4));
                        subStrings.Add(cardNumber.Substring(8, 4));
                        subStrings.Add(cardNumber.Substring(12, 4));
                        cardNum = String.Format("{0}-{1}-{2}-{3}", subStrings.ToArray());
                    }

                    var mestBizNo = item.Mestbizno;
                    string mestBizNum = item.Mestbizno;
                    if (mestBizNum.Length == 10) {
                        List<string> subStrings2 = new List<string>();
                        subStrings2.Add(mestBizNo.Substring(0, 3));
                        subStrings2.Add(mestBizNo.Substring(3, 2));
                        subStrings2.Add(mestBizNo.Substring(5, 5));
                        mestBizNum = String.Format("{0}-{1}-{2}", subStrings2.ToArray());
                    }

                    var mestBizNo2 = item.Bizno;
                    List<string> subStrings3 = new List<string>();
                    subStrings3.Add(mestBizNo2.Substring(0, 3));
                    subStrings3.Add(mestBizNo2.Substring(3, 2));
                    subStrings3.Add(mestBizNo2.Substring(5, 5));
                    string mestBizNum2 = String.Format("{0}-{1}-{2}", subStrings3.ToArray());

                    worksheet.Cells[i, 1].Value = cardSa;
                    worksheet.Cells[i, 2].Value = cardType;
                    worksheet.Cells[i, 3].Value = mestBizNum2;
                    worksheet.Cells[i, 4].Value = cardNum;
                    worksheet.Cells[i, 5].Value = userName;

                    worksheet.Cells[i, 6].Value = item.Apvno;
                    if(item.Orgcollno == "")
                    {
                        worksheet.Cells[i, 7].Value = item.AppDate.ToString("yyyy-MM-dd");
                    }
                    else
                    {
                        try
                        {
                            var purchDt = DateTime.ParseExact(item.Purchdt.ToString() + item.Purchtm.ToString(), "yyyyMMddhhmmss", null);

                            worksheet.Cells[i, 7].Value = purchDt.ToString("yyyy-MM-dd");
                        }catch(Exception ex)
                        {
                            worksheet.Cells[i, 7].Value = "오류:" + ex.Message;
                        }
                    }
                    //worksheet.Cells[i, 7].Value = item.AppDate.ToString("yyyy-MM-dd");
                    //회계일자
                    if (item.ApvStatusStr == "완료")
                    {
                        try
                        {
                            var accdt = item.ExpGeneralCard.Select(m => m.AccountingDate).FirstOrDefault();
                            if (accdt != null)
                            {
                                worksheet.Cells[i, 8].Value = Convert.ToDateTime(accdt).ToString("yyyy-MM-dd");
                            }
                        }catch (Exception ex)
                        {
                            worksheet.Cells[i, 8].Value = "오류:" + ex.Message;
                        }
                    }
                    else
                    {
                        worksheet.Cells[i, 8].Value = item.AppDate.ToString("yyyy-MM-dd");
                    }                
                
                    worksheet.Cells[i, 9].Style.Numberformat.Format = "#,##0";
                    worksheet.Cells[i, 9].Value = splyamt;
                    worksheet.Cells[i, 10].Style.Numberformat.Format = "#,##0";
                    worksheet.Cells[i, 10].Value = vat;
                    worksheet.Cells[i, 11].Style.Numberformat.Format = "#,##0";
                    worksheet.Cells[i, 11].Value = purchtot;
                    worksheet.Cells[i, 12].Value = item.Currcd;
                    worksheet.Cells[i, 13].Style.Numberformat.Format = "#,##0";
                    worksheet.Cells[i, 13].Value = apvtot;
                    worksheet.Cells[i, 14].Value = item.Mestnm;
                    worksheet.Cells[i, 15].Value = address;
                    worksheet.Cells[i, 16].Value = mestBizNum;
                    worksheet.Cells[i, 17].Value = item.Cardtpbznm;
                    worksheet.Cells[i, 18].Value = writeName;
                    worksheet.Cells[i, 19].Value = item.ApvStatusStr;
                    worksheet.Cells[i, 20].Value = item.Remark;

                }

                ExcelRange cells2 = worksheet.Cells[2, 1, totalCount+1, 20];
                cells2.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                cells2.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                cells2.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                cells2.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;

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
        public string ChangeRemark(long ecalID, string remark) {
            string result = "fail";

            _expCardDB.ExpCardApvListChangeRemark(ecalID, remark);
            result = "success";

            return result;
        }

        [AjaxOnly]
        [HttpPost]
        public string ChangeStatus(int status, long[] ecalIDs) {
            string result = "fail";

            _expCardDB.ExpCardApvListChangeStatus(status, ecalIDs);
            result = "success";
            return result;
        }



    }
}