using NGI.Common.Helpers;
using NGI.Common.Resources;
using NGI.Core.Models;
using NGI.Core.WebInterfaces;
using NGI.Web.Filters;
using OfficeOpenXml;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Text;
using PagedList;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;

namespace NGI.Web.Controllers
{
    [LoginCheck]
    public class ExpSharedUIController : BaseController
    {
        private readonly IExpAccount _expAccountDB;
        private readonly IExpCard _cardDB;
        private readonly IAccount _db;
        private readonly IExpGeneral _generalDB;
        private readonly ITaxBill _taxBillDB;
        private readonly IExpTaxBill _expTaxBillDB;
        private readonly IExpPrepayment _prepaymentDB;
        private readonly IExpSeparation _separateDB;
        private readonly IApprovalManager _appManagerDB;
        private readonly IApproval _approvalDB;
        private readonly IAccount _accountDB;

        public ExpSharedUIController(IExpAccount expAccountDB, IAccount db, IExpCard cardDB, IExpGeneral generalDB, ITaxBill taxBillDB, IExpTaxBill expTaxBillDB, IExpPrepayment prepaymentDB, IExpSeparation separateDB, IApprovalManager appManagerDB, IApproval approvalDB, IAccount accountDB)
        {
            _expAccountDB = expAccountDB;
            _db = db;
            _cardDB = cardDB;
            _appManagerDB = appManagerDB;

            _generalDB = generalDB;
            _taxBillDB = taxBillDB;
            _expTaxBillDB = expTaxBillDB;
            _prepaymentDB = prepaymentDB;
            _separateDB = separateDB;

            _approvalDB = approvalDB;

            _accountDB = accountDB;
        }

        #region 계정과목선택
        [AjaxOnly]
        [HttpPost]
        public ActionResult SelectExpAccountView(bool useType, string caller, int corID,string corName, long? id, int? tempType)
        {
            //useType : true 전체, false 사용중인것만
            //받는쪽 콜백함수 명칭 caller + "_receiveWindow(expAccountID, expAccountName)"
            ViewBag.UseType = useType;
            ViewBag.Caller = caller;
            ViewBag.CorID = corID;
            ViewBag.CorName = corName;
            ViewBag.ID = id;
            ViewBag.TempType = tempType;

            return View();
        }

        [AjaxOnly]
        public ActionResult ExpAccountList(int? page, bool useType, int corID, string searchStr, string caller)
        {
            if (page == null || page == 0) { page = 1; }
            ViewBag.page = page;
            ViewBag.Caller = caller;

            var expAccounts = _expAccountDB.GetExpAccountsByCorporationID(corID);
            ViewBag.CorID = corID;

            //useType : true 전체, false 사용중인것만
            if (!useType) {
                bool chk = false;
                if (!useType)
                {
                    chk = true;
                }
                expAccounts = expAccounts.Where(m => m.UseYn == chk);
            }
            ViewBag.UseType = useType;

            if (!string.IsNullOrEmpty(searchStr))
            {
                expAccounts = expAccounts.Where(m => m.NameEng.Contains(searchStr) || m.Name.Contains(searchStr));
            }
            ViewBag.SearchStr = searchStr;

            int totalCount = expAccounts.Count();
            ViewBag.totalCount = totalCount;
            int pageSize = 7; // (pageCount ?? 10);
            int pageNumber = (page ?? 1);
            int maxPage = (totalCount / pageSize) + (totalCount % pageSize > 0 ? 1 : 0);
            ViewBag.MaxPage = maxPage;

            return View(expAccounts.ToPagedList(pageNumber, pageSize));
        }

        [AjaxOnly]
        [HttpPost]
        public void CustomDocSaveExpAccount(string caller, long? id, int? tempType, int expAccountID) {
            string callerName1 = "custom1DocExpAccount_" + tempType + "_" + id;
            string callerName2 = "custom2DocExpAccount_" + tempType + "_" + id;
            string callerName5 = "custom5DocExpAccount_" + tempType + "_" + id;
            string callerName6 = "custom6DocExpAccount_" + id;
            string callerName7 = "custom7DocExpAccount_" + id;
            string callerName8 = "custom8DocExpAccount_" + id;
            string callerName10 = "custom10DocExpAccount_" + id;
            //일반/법인 경비사용시 1번 이용
            //출장 경비사용시 2번 이용
            long tempID = (long)id;
            if (caller == callerName1 || caller == callerName2)
            {
                int temp = (int)tempType;
                //tempType 0: 카드Temp, 1:일반입력Temp
                _generalDB.EditExpGeneralTempExpAccount(tempID, temp, expAccountID);
            }

            if (caller == callerName5) {
                int temp = (int)tempType;
                //tempType 4: 지출결의서
                _taxBillDB.EditExpTaxBillTempExpAccount(tempID, temp, expAccountID);
            }

            if (caller == callerName6)
            {
                //경비기안서(E-Tax)
                _expTaxBillDB.EditExpETaxBillTempExpAccount(tempID, expAccountID);

            }

            if (caller == callerName7)
            {
                //선급금신청서
                _prepaymentDB.EditExpPrepaymentTempExpAccount(tempID, expAccountID);

            }

            if (caller == callerName8)
            {
                //분개장기안서
                _separateDB.EditExpSeparateFinancialPositionTempExpAccount(tempID, expAccountID);

            }

            if (caller == callerName10)
            {
                //선급금정산
                _prepaymentDB.EditExpAdjustmentTempExpAccount(tempID, expAccountID);

            }

        }

        #endregion

        #region 사용자 단일선택
        [AjaxOnly]
        public ActionResult SelectUser(string caller,int corpID,long? id,int? tempType,string expTaxListID)
        {
            //받는쪽 콜백함수 명칭 caller + "_receiveWindow(accountID, accountName)"
            ViewBag.Caller = caller;
            ViewBag.ID = id;
            ViewBag.TempType = tempType;
            ViewBag.ExpTaxListID = expTaxListID;
            ViewBag.CorpID = corpID;
            return View();
        }

        [AjaxOnly]
        public ActionResult AccountList(int? page,string searchStr, string caller, string expTaxListID) {
            if (page == null || page == 0) { page = 1; }
            ViewBag.page = page;
            ViewBag.Caller = caller;

            var accounts = _db.GetAccountQueryableUseAll();
            //2020-12-11 : Custom6Doc 에서 세금계산서를 선택하고, 사용직원을 변경할때 해당 세금계산서 키를 이용해서 해당법인을 체크하고, 
            //해당법인에 소속된 직원만 리스트업 해야함
            if (!string.IsNullOrEmpty(expTaxListID))
            {
                long ExpTaxListID = Convert.ToInt64(expTaxListID);
                var corID = _expTaxBillDB.GetApprovalCoporationIDByExpTaxListID(ExpTaxListID);
                accounts = accounts.Where(m => m.ApprovalCorporationAccount.Where(p => p.ApprovalCorporationID == corID).Any());
            }
            ViewBag.ExpTaxListID = expTaxListID;

            if (!string.IsNullOrEmpty(searchStr))
            {
                accounts = accounts.Where(m => m.AccountName.Contains(searchStr) || m.Department.DepartmentName.Contains(searchStr) || m.EmpCd.Contains(searchStr));
            }
            ViewBag.SearchStr = searchStr;

            int totalCount = accounts.Count();
            ViewBag.totalCount = totalCount;
            int pageSize = 7; // (pageCount ?? 10);
            int pageNumber = (page ?? 1);
            int maxPage = (totalCount / pageSize) + (totalCount % pageSize > 0 ? 1 : 0);
            ViewBag.MaxPage = maxPage;

            return View(accounts.ToPagedList(pageNumber, pageSize));
        }
        [AjaxOnly]
        [HttpPost]
        public string AccountDudCheck(long tempID, int accountID)
        {
            var exte = _prepaymentDB.GetExpTrafficEmpTemp(tempID);
            foreach (var item in exte)
            {
                if (item.AccountID == accountID)
                {
                    string returnJSFuncion = "이미 등록된 인원입니다";

                    return returnJSFuncion;

                }
            }
            return "OK";
        }

        [AjaxOnly]
        [HttpPost]
        public void CustomDocSaveAccount(string caller,int corpID,long? id, int? tempType,int accountID) {
            string callerName1 = "custom1Doc_" + tempType + "_" + id;
            string callerName2 = "custom2Doc_" + tempType + "_" + id;
            string callerName6 = "custom6Doc_" + id;
            string callerName7 = "custom7Doc_" + id;
            string callerName20 = "custom20Doc_" + id;
            //일반/법인 경비사용시 1번 이용
            //출장 경비사용시 2번 이용
            long tempID = (long)id;
            if (caller == callerName1 || caller == callerName2) {
                int temp = (int)tempType;
                //tempType 0: 카드Temp, 1:일반입력Temp
                _generalDB.EditExpGeneralTempAccount(tempID, corpID, temp, accountID);
            }

            if (caller == callerName6)
            {
                _expTaxBillDB.EditExpETaxBillTempChangeAccount(tempID, corpID, accountID);
            }

            if (caller == callerName7)
            {
                _prepaymentDB.EditExpPrepaymentTempChangeAccount(tempID, corpID, accountID);
            }
            if (caller == callerName20)
            {
              
                _prepaymentDB.EditExpTrafficEmpTempChangeAccount(tempID,  accountID);
            }
        }
        #endregion

        #region 거래처선택
        [AjaxOnly]
        public ActionResult SelectTradingCompany(string caller, long? id,int? customType)
        {
            //받는쪽 콜백함수 명칭 caller + "_receiveWindow(customerID, customerName)"
            ViewBag.Caller = caller;
            ViewBag.ID = id;
            ViewBag.CustomType = customType;
            return View();
        }

        [AjaxOnly]
        public ActionResult CustomerList(int? page, string searchStr, string caller) {
            if (page == null || page == 0) { page = 1; }
            ViewBag.page = page;
            ViewBag.Caller = caller;

            var custs = _cardDB.GetCustomerAll();

            //2021-01-21 : 카드관리[cardCustomerID]인경우 직원-거래처 모두 표시로 변경함
            //호출한 곳에 따라 직원계좌선택인지 아닌지 구분해야함, cardCustomerID
            if (caller != "cardCustomerID")
            {
                custs = custs.Where(m => m.IsEmp == 0);
            }

            custs = custs.Where(m => m.UseYn == true);

            if (!string.IsNullOrEmpty(searchStr))
            {
                custs = custs.Where(m => m.VendName.Contains(searchStr) || m.VatKrBizRegNo.Contains(searchStr));
            }
            ViewBag.SearchStr = searchStr;

            int totalCount = custs.Count();
            ViewBag.totalCount = totalCount;
            int pageSize = 7; // (pageCount ?? 10);

            int start = ((int)page - 1) * pageSize;
            var bankCodes = custs.Skip(start).Take(pageSize).Select(m => m.ExpBankGroupID).ToList();
            var banks = _cardDB.ExpBankGroupsByCodes(bankCodes);
            ViewBag.Banks = banks;

            int pageNumber = (page ?? 1);
            int maxPage = (totalCount / pageSize) + (totalCount % pageSize > 0 ? 1 : 0);
            ViewBag.MaxPage = maxPage;

            return View(custs.ToPagedList(pageNumber, pageSize));
        }
        [AjaxOnly]
        [HttpPost]
        public void CustomDocSaveCustomer(string caller, long? id, int custID,int? customType)
        {
            string callerName1 = "custom1DocCustomer_" + id;
            string callerName2 = "custom2DocCustomer_" + id;
            string callerName5 = "custom5DocCustomer_"+ customType + "_" + id;
            string callerName8 = "custom8DocCustomer_" + id;
            string callerName10 = "custom10DocCustomer_" + id;

            //일반/법인 경비사용시 1번 이용
            //출장 경비사용시 2번 이용
            long tempID = (long)id;
            if (caller == callerName1 || caller == callerName2)
            {
                _generalDB.EditExpGeneralTempCustomer(tempID, custID);
            }

            if (caller == callerName5)
            {
                int custType = (int)customType;
                _taxBillDB.EditExpTaxBillTemp(tempID, custID, custType);
            }

            if (caller == callerName8)
            {
                _separateDB.EditExpSeparateFinancialPositionTempChangeCustomer(tempID, custID);
            }

            if (caller == callerName10)
            {
                _prepaymentDB.EditAdjustmentTempChangeCustomer(tempID, custID);
            }
        }
        

        #endregion

        #region 카드사용내역리스트 선택
        [AjaxOnly]
        public ActionResult SelectCardExpenseView(string caller,int corpID)
        {
            //Temp Table에 이곳에서 직접 저장처리 한다
            ViewBag.Caller = caller;
            //2021-05-04 : 추가 개발건 = 전자결재문서 사업부[corpID]로 발급된 카드리스트만 리스트업 한다.
            ViewBag.CorpID = corpID;
            var corporation = _appManagerDB.GetApprovalCorporationByCode(corpID);
            ViewBag.CorpName = corporation.Name;

            //카드사용자 재구성 프로시저 호출해서 항상 갱신된 카드정보를 리스트 업 한다
            _generalDB.ResetCardUser();

            return View();
        }

        [AjaxOnly]
        public ActionResult SelectCardExpenseList(int? page, string searchStr, string startDateStr, string endDateStr, string caller,int corpID) {
            if (page == null || page == 0) { page = 1; }
            ViewBag.page = page;
            ViewBag.Caller = caller;

            var cardExpenses = _generalDB.GetExpCardExpensesByAccountCode(_accountID);
            //상태 ApvStatus 10: 미작성 20: 진행중 30: 완료 40: 개인납부 50: 상계처리
            //2020-07-01 : 진행중인 것도 표시
            cardExpenses = cardExpenses.Where(m => m.ApvStatus == 10 || m.ApvStatus == 20 || m.ApvStatus == 60 || m.ApvStatus == 70);
            //2021-05-04 : 선택된 법인으로 발급된 카드사용 리스트만
            var corporation = _appManagerDB.GetApprovalCorporationByCode(corpID);
            var bizNo = corporation.CompanyNo.Replace("-", "");
            cardExpenses = cardExpenses.Where(m => m.Bizno == bizNo);
            ViewBag.CorpID = corpID;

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
                endDay = Convert.ToDateTime(endDateStr).AddDays(1);
            }
            ViewBag.EndDateStr = endDateStr;

            cardExpenses = cardExpenses.Where(m => m.AppDate <= endDay && m.AppDate >= startDay);

            if (!string.IsNullOrEmpty(searchStr))
            {
                //2022-07-26 : 카드번호 암호화로 인해서 일단 리스트 만들어서 복호화하고, 비교해서 해당 카드이면 카드 넘버를 이용해서 검색
                var cards = cardExpenses.Select(m => m.ExpCard).Distinct().ToList();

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

                cardExpenses = cardExpenses.Where(m => cardSearchIDs.Contains(m.ExpCardID) || m.Mestnm.Contains(searchStr));
            }
            ViewBag.SearchStr = searchStr;

            int totalCount = cardExpenses.Count();
            ViewBag.totalCount = totalCount;
            int pageSize = 5; // (pageCount ?? 10);

            int start = ((int)page - 1) * pageSize;
            var accountCodes = cardExpenses.Where(m => m.UserID != 0).Skip(start).Take(pageSize).Select(m => m.UserID).ToList();//사용자 리스트
            var accounts = _db.GetAccountsByCodes(accountCodes);
            ViewBag.Accounts = accounts;

            int pageNumber = (page ?? 1);
            int maxPage = (totalCount / pageSize) + (totalCount % pageSize > 0 ? 1 : 0);
            ViewBag.MaxPage = maxPage;

            //이미 선택되어진 항목을 체크하기 위해서 리스트 가져감
            int tempType = 0;
            //TempType = 0:일반/법인, 1:출장 경비기안구문
            switch (caller)
            {
                case "customDoc1":
                    tempType = 0;
                    break;
                case "customDoc2":
                    tempType = 1;
                    break;
            }
            var egctIDs = _generalDB.GetExpGeneralCardTempsByAccountCode(_accountID, tempType);
            ViewBag.EgctIDs = egctIDs;

            return View(cardExpenses.ToPagedList(pageNumber, pageSize));
        }

        [AjaxOnly]
        [HttpPost]
        public string SelectExpenseCardByCustomDoc(string caller, long[] idKey,int corpID) {
            string result = "fail";
            //TempType = 0:일반/법인, 1:출장 경비기안구문
            switch (caller) {
                case "customDoc1":
                    _generalDB.AddGeneralCardTemp(_accountID, 0, idKey, corpID);
                    break;
                case "customDoc2":
                    _generalDB.AddGeneralCardTemp(_accountID, 1, idKey, corpID);
                    break;
            }
            result = "success";
            return result;
        }
        #endregion

        #region 코스트센터 선택
        [AjaxOnly]
        public ActionResult SelectCostCenter(string caller, long? id, int? tempType,int corpID) {
            //받는쪽 콜백함수 명칭 caller + "_receiveWindow(costID, costName)"
            ViewBag.Caller = caller;
            ViewBag.ID = id;
            ViewBag.TempType = tempType;

            ///*  추가 선택한 세금계산서 CostCenter로 설정*/
            //var taxbill = _taxBillDB.GetExpTaxBillTempsByAccountCode(_accountID);
            //var corpNum = taxbill.Where(m => m.ID == id).Select(p => p.ExpTaxList.InvoiceeCorpNum).FirstOrDefault();

            //var corpall = _appManagerDB.GetApprovalCorporationList("use");
            //var corp = corpall.Where(m => m.CompanyNo == corpNum).FirstOrDefault();

            //ViewBag.CorpName = corp.Name;
            //ViewBag.CorpID = corp.ID;
            ///*  추가 끝 */

            /* 원본 */
            //2021-05-06 : 추가개발건 = 선택된 문서의 법인[사업부]의 DTBUSINESSAREA 만 필터링 한다
            var corp = _appManagerDB.GetApprovalCorporationByCode(corpID);
            ViewBag.CorpName = corp.Name;
            ViewBag.CorpID = corpID;
            /* 원본 끝*/

            //나의 DTBUSINESSAREA 가져오기, ExpCostCenter groupBy
            var myCostCenter = _generalDB.GetMyCostCenterName(_accountID);
            ViewBag.MyCostCenter = myCostCenter;
            var costCenters = _generalDB.GetExpCostCentersUseAll();
            var lists = costCenters.Where(m => !string.IsNullOrEmpty(m.DTBUSINESSAREA) && m.DTBUSINESSUNIT == corp.Name).GroupBy(m => m.DTBUSINESSAREA).Select(m => m.FirstOrDefault().DTBUSINESSAREA).OrderBy(m => m).ToList();
            return View(lists);
        }

        [AjaxOnly]
        public ActionResult SelectCostCenterList(int? page, string searchStr, string caller,string bArea,int corpID)
        {
            if (page == null || page == 0) { page = 1; }
            ViewBag.page = page;
            ViewBag.Caller = caller;

            //2021-01-18 : 선택한 세금계산서의 사업자등록번호의 코스트 센터만 리스트 업 해야 함
            //2021-05-06 : 추가개발건으로 상기 필터링 필요없음
            //2021-05-06 : 추가개발건 = 선택된 문서의 법인[사업부]의 DTBUSINESSAREA 만 필터링 한다
            var corp = _appManagerDB.GetApprovalCorporationByCode(corpID);
            ViewBag.CorpName = corp.Name;
            ViewBag.CorpID = corpID;

            var costCenters = _generalDB.GetExpCostCentersUseAll();
            costCenters = costCenters.Where(m => m.DTBUSINESSAREA == bArea && m.DTBUSINESSUNIT == corp.Name);
            
            ViewBag.bArea = bArea;

            if (!string.IsNullOrEmpty(searchStr))
            {
                costCenters = costCenters.Where(m => m.Name.Contains(searchStr));
            }
            ViewBag.SearchStr = searchStr;

            int totalCount = costCenters.Count();
            ViewBag.totalCount = totalCount;
            int pageSize = 7; // (pageCount ?? 10);
            int pageNumber = (page ?? 1);
            int maxPage = (totalCount / pageSize) + (totalCount % pageSize > 0 ? 1 : 0);
            ViewBag.MaxPage = maxPage;

            return View(costCenters.ToPagedList(pageNumber, pageSize));
        }

        [AjaxOnly]
        [HttpPost]
        public void CustomDocSaveCostCenter(string caller, long? id, int? tempType, int costID)
        {
            string callerName1 = "custom1DocCostCenter_" + tempType + "_" + id;
            string callerName2 = "custom2DocCostCenter_" + tempType + "_" + id;
            string callerName5 = "custom5DocCostCenter_" + tempType + "_" + id;
            string callerName6 = "custom6DocCostCenter_" + id;
            string callerName7 = "custom7DocCostCenter_" + id;
            string callerName8 = "custom8DocCostCenter_" + id;
            string callerName10 = "custom10DocCostCenter_" + id;
            //일반/법인 경비사용시 1번 이용
            //출장 경비사용시 2번 이용
            long tempID = (long)id;

            if (caller == callerName1 || caller == callerName2)
            {
                int temp = (int)tempType;
                //tempType 0: 카드Temp, 1:일반입력Temp
                _generalDB.EditExpGeneralTempCostCenter(tempID, temp, costID);
            }

            if (caller == callerName5)
            {
                int temp = (int)tempType;
                _taxBillDB.EditExpTaxBillTempCostCenter(tempID, temp, costID);
            }

            if (caller == callerName6)
            {
                _expTaxBillDB.EditExpETaxBillTempCostCenter(tempID, costID);
            }

            if (caller == callerName7)
            {
                _prepaymentDB.EditExpPrepaymentTempCostCenter(tempID, costID);
            }

            if (caller == callerName8)
            {
                _separateDB.EditExpSeparateFinancialPositionTempChangeCostCenter(tempID, costID);
            }

            if (caller == callerName10)
            {
                _prepaymentDB.EditExpAdjustmentTempCostCenter(tempID, costID);
            }
        }
        #endregion

        #region 표준적요선택
        [AjaxOnly]
        public ActionResult SelectExpStandRemark(string caller, long? id, int? tempType, int? corpID)
        {
            //받는쪽 콜백함수 명칭 caller + "_receiveWindow(accountID, accountName)"
            ViewBag.Caller = caller;
            ViewBag.ID = id;
            ViewBag.TempType = tempType;
            var corLists = _appManagerDB.GetApprovalCorporationList("use");
            if(corpID > 0 || corpID != null)
            {
                corLists = corLists.Where(m => m.ID == corpID).ToList();
            }
            ViewBag.CorLists = corLists;
            var myCostCenter = _generalDB.GetMyCostCenterName(_accountID);
            ViewBag.MyCostCenter = myCostCenter;

            //2020-06-17 적요카테고리 추가
            var standCategories = _expAccountDB.GetExpStandRemarkCategoryAll();
            ViewBag.StandCategoryList = standCategories;

            return View();
        }

        [AjaxOnly]
        public ActionResult ExpStandRemarkList(int? page, string searchStr, string caller, int corID,int standCategoryID, int? tempType)
        {
            if (page == null || page == 0) { page = 1; }
            ViewBag.page = page;
            ViewBag.Caller = caller;
            ViewBag.TempType = tempType;

            var account = _db.GetAccountByCode(_accountID);
            int comID = 0;
            if (account.ExpCompanyID != null && account.ExpCompanyID != 0) {
                comID = (int)account.ExpCompanyID;
            }
            //작성직원의 Account 상 법인코드를 보고 해당 표준적요를 구성한다.
            var standRemarks = _generalDB.GetExpStandRemarksUseAll(comID);
            standRemarks = standRemarks.Where(m => m.UseYn == true);
            if (corID != 0) {
                standRemarks = standRemarks.Where(m => m.ExpStandRemarkCorporation.Where(p => p.CorporationID == corID).Any());
            }
            ViewBag.CorID = corID;

            if (standCategoryID != 0)
            {
                standRemarks = standRemarks.Where(m => m.ExpStandRemarkCategoryID == standCategoryID);
            }
            ViewBag.StandCategoryID = standCategoryID;

            //ExpStandRemark 의 설정값을 문서와 비교해서 필터링 해야함
            //string callerName1 = "custom1DocStandRemark_" + tempType + "_" + id;
            //string callerName2 = "custom2DocStandRemark_" + tempType + "_" + id;
            //string callerName5 = "custom5DocStandRemark_" + tempType + "_" + id;
            //string callerName6 = "custom6DocStandRemark_" + id;
            //string callerName7 = "custom7DocStandRemark_" + id;

            if (caller.Contains("custom1DocStandRemark_") || caller.Contains("custom2DocStandRemark_")) {
                if (tempType != null) {
                    int tType = (int)tempType;//tempType 0: 카드Temp, 1:일반입력Temp
                    if (tType == 0)
                    {
                        standRemarks = standRemarks.Where(m => m.UseCard);
                    }
                    else {
                        standRemarks = standRemarks.Where(m => m.UseExp);
                    }
                }

                if (caller.Contains("custom2DocStandRemark_")) {
                    standRemarks = standRemarks.Where(m => m.UseTrip);
                }
            }

            // 2026-12-07 지출결의서 검토화면: 작성화면(일반, 법인카드 / 교육, 출장)과 같은 기준
            // 2026-12-09 선급금신청서: 작성화면(custom7)과 같이 선급금용 적요만 / 선급금정산서: 작성화면(custom10)과 같이 필터 없음
            if (caller == "expReviewStandRemarkPre")
            {
                standRemarks = standRemarks.Where(m => m.UsePre);
            }
            else if (caller == "expReviewStandRemarkAdj")
            {
            }
            else if (caller.StartsWith("expReviewStandRemark") && tempType != null)
            {
                standRemarks = tempType == 0 ? standRemarks.Where(m => m.UseCard) : standRemarks.Where(m => m.UseExp);
                if (caller == "expReviewStandRemarkTrip") standRemarks = standRemarks.Where(m => m.UseTrip);
            }

            if (caller.Contains("custom5DocStandRemark_") || caller.Contains("custom6DocStandRemark_"))
            {
                standRemarks = standRemarks.Where(m => m.UseTax);
            }

            if (caller.Contains("custom7DocStandRemark_"))
            {
                standRemarks = standRemarks.Where(m => m.UsePre);
            }


            if (!string.IsNullOrEmpty(searchStr))
            {
                standRemarks = standRemarks.Where(m => m.Name.Contains(searchStr)||m.NameEng.Contains(searchStr));
            }
            ViewBag.SearchStr = searchStr;

            int totalCount = standRemarks.Count();
            ViewBag.totalCount = totalCount;
            int pageSize = 7; // (pageCount ?? 10);
            int pageNumber = (page ?? 1);
            int maxPage = (totalCount / pageSize) + (totalCount % pageSize > 0 ? 1 : 0);
            ViewBag.MaxPage = maxPage;

            return View(standRemarks.ToPagedList(pageNumber, pageSize));
        }

        [AjaxOnly]
        [HttpPost]
        public void CustomDocSaveStandRemark(string caller, long? id, int? tempType, int standID) {
            //적요의 부가세율로 금액을 계산해주어야 함
            string callerName1 = "custom1DocStandRemark_" + tempType + "_" + id;
            string callerName2 = "custom2DocStandRemark_" + tempType + "_" + id;
            string callerName5 = "custom5DocStandRemark_" + tempType + "_" + id;
            string callerName6 = "custom6DocStandRemark_" + id;
            string callerName7 = "custom7DocStandRemark_" + id;
            string callerName10 = "custom10DocStandRemark_" + id;
            //일반/법인 경비사용시 1번 이용
            //출장 경비사용시 2번 이용
            long tempID = (long)id;
            if (caller == callerName1 || caller == callerName2)
            {
                //1:지출결의서(일반, 법인카드) / Exp.(General, CorpCard)
                //2:지출결의서(교육,출장)/Exp.(Training,BizTrip)
                int temp = (int)tempType;
                //tempType 0: 카드Temp, 1:일반입력Temp
                _generalDB.EditExpGeneralTempStandRemark(tempID, temp, standID);
            }

            if (caller == callerName5) {
                int temp = (int)tempType;
                //5:지출결의서E-Tax(거래처)/Exp.E-Tax(Vendor)
                //tempType 0: 세금계산서Temp, 1:일반입력Temp
                _taxBillDB.EditExpTaxBillTempStandRemark(tempID, temp, standID);
            }

            if (caller == callerName6)
            {
                //6:지출결의서E-Tax(임직원)/Exp.E-Tax(Employee)
                _expTaxBillDB.EditExpETaxBillTempStandRemark(tempID, standID);
            }

            if (caller == callerName7)
            {
                //7:선급금신청서/CashAdv.Request
                _prepaymentDB.ExpPrepaymentTempStandRemark(tempID, standID);
            }

            if (caller == callerName10)
            {
                //10:선급금정산서/CashAdv.Settlement
                _prepaymentDB.ExpAdjustmentTempStandRemark(tempID, standID);
            }

        }
        #endregion

        #region 표준적요 일괄선택
        [AjaxOnly]
        [HttpPost]
        public ActionResult SelectExpStandRemarkAll(string caller, int corpID, int? tempType) {
            ViewBag.Caller = caller;
            ViewBag.TempType = tempType;

            var corLists = _appManagerDB.GetApprovalCorporationList("use");
            corLists = corLists.Where(m => m.ID == corpID).ToList();
            ViewBag.CorLists = corLists;
            var myCostCenter = _generalDB.GetMyCostCenterName(_accountID);
            ViewBag.MyCostCenter = myCostCenter;

            //2020-06-17 적요카테고리 추가
            var standCategories = _expAccountDB.GetExpStandRemarkCategoryAll();
            ViewBag.StandCategoryList = standCategories;

            return View();
        }

        [AjaxOnly]
        public ActionResult ExpStandRemarkAllList(int? page, string searchStr, string caller, int corID, int standCategoryID, int? tempType)
        {
            if (page == null || page == 0) { page = 1; }
            ViewBag.page = page;
            ViewBag.Caller = caller;
            ViewBag.TempType = tempType;

            var account = _db.GetAccountByCode(_accountID);
            int comID = 0;
            if (account.ExpCompanyID != null && account.ExpCompanyID != 0)
            {
                comID = (int)account.ExpCompanyID;
            }
            //작성직원의 Account 상 법인코드를 보고 해당 표준적요를 구성한다.
            var standRemarks = _generalDB.GetExpStandRemarksUseAll(comID);
            standRemarks = standRemarks.Where(m => m.UseYn == true);
            if (corID != 0)
            {
                standRemarks = standRemarks.Where(m => m.ExpStandRemarkCorporation.Where(p => p.CorporationID == corID).Any());
            }
            ViewBag.CorID = corID;

            if (standCategoryID != 0)
            {
                standRemarks = standRemarks.Where(m => m.ExpStandRemarkCategoryID == standCategoryID);
            }
            ViewBag.StandCategoryID = standCategoryID;

            //ExpStandRemark 의 설정값을 문서와 비교해서 필터링 해야함
            //string callerName1 = "custom1DocStandRemark";
            //string callerName2 = "custom2DocStandRemark";
            //string callerName5 = "custom5DocStandRemark";
            //string callerName6 = "custom6DocStandRemark";

            if (caller.Contains("custom1DocStandRemark") || caller.Contains("custom2DocStandRemark"))
            {
                if (tempType != null)
                {
                    int tType = (int)tempType;//tempType 0: 카드Temp, 1:일반입력Temp
                    if (tType == 0)
                    {
                        standRemarks = standRemarks.Where(m => m.UseCard);
                    }
                    else
                    {
                        standRemarks = standRemarks.Where(m => m.UseExp);
                    }
                }

                if (caller.Contains("custom2DocStandRemark"))
                {
                    standRemarks = standRemarks.Where(m => m.UseTrip);
                }
            }

            if (caller.Contains("custom5DocStandRemark") || caller.Contains("custom6DocStandRemark"))
            {
                standRemarks = standRemarks.Where(m => m.UseTax);
            }

            if (!string.IsNullOrEmpty(searchStr))
            {
                standRemarks = standRemarks.Where(m => m.Name.Contains(searchStr) || m.NameEng.Contains(searchStr));
            }
            ViewBag.SearchStr = searchStr;

            int totalCount = standRemarks.Count();
            ViewBag.totalCount = totalCount;
            int pageSize = 7; // (pageCount ?? 10);
            int pageNumber = (page ?? 1);
            int maxPage = (totalCount / pageSize) + (totalCount % pageSize > 0 ? 1 : 0);
            ViewBag.MaxPage = maxPage;

            return View(standRemarks.ToPagedList(pageNumber, pageSize));
        }

        [AjaxOnly]
        [HttpPost]
        public void CustomDocSaveStandRemarkAll(string caller, int? tempType, int standID, long[] idKey, long?[] idKey2) {
            //적요의 부가세율로 금액을 계산해주어야 함
            string callerName1 = "custom1DocStandRemark";
            string callerName2 = "custom2DocStandRemark";
            string callerName5 = "custom5DocStandRemark";
            string callerName6 = "custom6DocStandRemark";

            if (caller == callerName1 || caller == callerName2)
            {
                //1:지출결의서(일반, 법인카드) / Exp.(General, CorpCard)
                //2:지출결의서(교육,출장)/Exp.(Training,BizTrip)
                int temp = (int)tempType;
                //tempType 0: 카드Temp, 1:일반입력Temp
                _generalDB.EditExpGeneralTempStandRemarkAll(temp, standID, idKey);
            }

            if (caller == callerName5)
            {
                //5:지출결의서E-Tax(거래처)/Exp.E-Tax(Vendor)
                //idKey: 세금계산서, idKey2 :일반입력Temp
                _taxBillDB.EditExpTaxBillTempStandRemarkAll(standID, idKey, idKey2);
            }

            if (caller == callerName6)
            {
                //6:지출결의서E-Tax(임직원)/Exp.E-Tax(Employee)
                _expTaxBillDB.EditExpETaxBillTempStandRemarkAll(standID, idKey);
            }


        }
        #endregion

        #region 세금계산서 선택
        [AjaxOnly]
        public ActionResult SelectTaxBill(string caller,int corpID) {
            //Temp Table에 이곳에서 직접 저장처리 한다
            ViewBag.Caller = caller;
            ViewBag.CorpID = corpID;
            var corp = _appManagerDB.GetApprovalCorporationByCode(corpID);
            ViewBag.CorpName = corp.Name;
            return View();
        }

        [AjaxOnly]
        public ActionResult TaxBillList(int? page, string searchStr, string startDateStr, string endDateStr, string caller, int corpID)
        {
            if (page == null || page == 0) { page = 1; }
            ViewBag.page = page;
            ViewBag.Caller = caller;
            ViewBag.CorpID = corpID;

            var taxBills = _taxBillDB.GetExpTaxBills();
            //2020-12-11 : 작성자의 법인에 해당하는 세금계산서만 표시
            var copNums = _db.GetCompanyNosByAccountCode(_accountID);
            var cops =_appManagerDB.GetApprovalCorporationsByAccountCode(_accountID).Select(m=>m.CompanyNo2);


            taxBills = taxBills.Where(m => (copNums.Contains(m.InvoiceeCorpNum) || cops.Contains(m.InvoiceeCorpNum)));//InvoiceeCorpNum : 공급받는자(드림타워)

            //var chkCount = taxBills.Count();
            //상태 TaxStatus 10:미작성, 20:진행중, 30:완료
            //2020-07-01 : 진행중인 것도 표시
            taxBills = taxBills.Where(m => m.TaxStatus == 10 || m.TaxStatus == 20 || m.TaxStatus==70 || m.TaxStatus == 60);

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

            taxBills = taxBills.Where(m => m.WriteDateTime <= endDay && m.WriteDateTime >= startDay);

            //세금계산서, 개인세금계산서에서 사업자 등록번호 정확히 일치하는 내용만 표기, - 제거하고 사업자번호 컬럼과 비교함
            taxBills = taxBills.Where(m => m.InvoicerCorpNumSe == searchStr.Replace("-", ""));
            //2021-05-04 : 추가개발건 => 전자결재문서의 법인[사업부]로 발부된 세금계산서만 리스트업
            var corp = _appManagerDB.GetApprovalCorporationByCode(corpID);
            if (corp != null) {
                taxBills = taxBills.Where(m => (m.InvoiceeCorpNum == corp.CompanyNo || m.InvoiceeCorpNum == corp.CompanyNo2));//InvoiceeCorpNum : 공급받는자(드림타워)
            }

            ViewBag.SearchStr = searchStr;

            int totalCount = taxBills.Count();
            ViewBag.totalCount = totalCount;
            int pageSize = 5; // (pageCount ?? 10);

            int pageNumber = (page ?? 1);
            int maxPage = (totalCount / pageSize) + (totalCount % pageSize > 0 ? 1 : 0);
            ViewBag.MaxPage = maxPage;

            //이미 선택되어진 항목을 체크하기 위해서 리스트 가져감
            switch (caller)
            {
                case "customDoc5":
                    var etbtIDs = _taxBillDB.GetExpTaxBillTempIDsByAccountCode(_accountID);
                    ViewBag.EtbtIDs = etbtIDs;
                    break;
                case "customDoc6":
                    var etbtIDs2 = _expTaxBillDB.GetExpETaxBillTempIDsByAccountCode(_accountID);
                    ViewBag.EtbtIDs = etbtIDs2;
                    break;
            }

            var currencies = _generalDB.GetExpCurrencyAll();
            ViewBag.Currencies = currencies;

            return View(taxBills.ToPagedList(pageNumber, pageSize));
        }

        [AjaxOnly]
        [HttpPost]
        public string SelectSelectTaxBill(string caller,int corpID, long[] idKey)
        {
            string result = "fail";
            //TempType = 4:지출결의서, 5:경비기안서(E-Tax)
            switch (caller)
            {
                case "customDoc5":
                    _taxBillDB.AddExpTaxBillTemp(_accountID, 4, idKey, corpID);
                    break;
                case "customDoc6":
                    _expTaxBillDB.AddExpETaxBillTemp(_accountID, 5, idKey, corpID);
                    break;
            }
            result = "success";
            return result;
        }

        #endregion

        #region 분개유형선택
        [AjaxOnly]
        public ActionResult SelectSeparation(string caller)
        {
            //Temp Table에 이곳에서 직접 저장처리 한다
            ViewBag.Caller = caller;
            var separations = _separateDB.GetExpSeparationAll();
            return View(separations.ToList());
        }

        [AjaxOnly]
        [HttpPost]
        public void SelectSeparation(string caller, long sepID) {
            //현재는 분개장기안서에서만 사용하므로 caller는 현재 쓰임이 없음 추가확장시 필요
            _separateDB.SelectSeparation(_accountID, sepID);
        }

        #endregion

        #region 선급금지금 선택
        [AjaxOnly]
        public ActionResult SelectPrepayment(long docID,int corpID)
        {
            var list = _prepaymentDB.GetExpPrePaymentByAccountCode(_accountID);
            //2021-05-04 : 추가개발건 = 기존문서까지 포함해서[아직 미정산인 문서가 존재할 수 있음]
            //선급금신청서 ExpPrepayment DTBUSINESSUNIT <<<< ApprovalCorporation 의 Name 으로 필터링
            var corp = _appManagerDB.GetApprovalCorporationByCode(corpID);
            ViewBag.CorpName = corp.Name;
            //선급금 부서관련 선택이면 주석처리
            list = list.Where(m => m.ExpCostCenter.DTBUSINESSUNIT == corp.Name);
            ViewBag.CorpID = corpID;

            var accountIDs = list.GroupBy(m => m.UserID).Select(m => m.Key).ToList();
            var accounts = _db.GetAccountsByCodes(accountIDs);
            ViewBag.Accounts = accounts;
            int firstAccountID = 0;
            int firstExpAccountID = 0;
            if (accounts.Count() > 0) {
                firstAccountID = accounts.First().ID;

                var expAccountIDs = list.Where(m => m.UserID == firstAccountID).GroupBy(m => m.ExpAccountID).Select(m => m.Key).ToList();
                var expAccounts = _expAccountDB.GetExpAccountsByCodes(expAccountIDs);
                firstExpAccountID = expAccounts.First().ID;
            }
            ViewBag.FirstAccountID = firstAccountID;
            ViewBag.FirstExpAccountID = firstExpAccountID;
            ViewBag.DocID = docID;

            return View();
        }

        [AjaxOnly]
        public ActionResult ExpAccountSelector(int accountID, int corpID) {
            var list = _prepaymentDB.GetExpPrePaymentByAccountCode(_accountID);
            //2021-05-04 : 추가개발건 = 기존문서까지 포함해서[아직 미정산인 문서가 존재할 수 있음]
            //선급금신청서 ExpPrepayment DTBUSINESSUNIT <<<< ApprovalCorporation 의 Name 으로 필터링
            var corp = _appManagerDB.GetApprovalCorporationByCode(corpID);
            ViewBag.CorpName = corp.Name;
            //list = list.Where(m => m.ExpCostCenter.DTBUSINESSUNIT == corp.Name);

            list = list.Where(m => m.UserID == accountID);
            var expAccountIDs = list.GroupBy(m => m.ExpAccountID).Select(m => m.Key).ToList();
            var expAccounts = _expAccountDB.GetExpAccountsByCodes(expAccountIDs);
            return View(expAccounts);
        }

        [AjaxOnly]
        public ActionResult PrepaymentList(int? page, int accountID, int expAccountID,long docID, int corpID)
        {
            if (page == null || page == 0) { page = 1; }
            ViewBag.page = page;
            ViewBag.DocID = docID;

            var list = _prepaymentDB.GetExpPrePaymentByAccountCode(_accountID);
            //2021-05-04 : 추가개발건 = 기존문서까지 포함해서[아직 미정산인 문서가 존재할 수 있음]
            //선급금신청서 ExpPrepayment DTBUSINESSUNIT <<<< ApprovalCorporation 의 Name 으로 필터링
            var corp = _appManagerDB.GetApprovalCorporationByCode(corpID);
            ViewBag.CorpName = corp.Name;
           // list = list.Where(m => m.ExpCostCenter.DTBUSINESSUNIT == corp.Name);
            ViewBag.CorpID = corpID;

            list = list.Where(m => m.UserID == accountID && m.ExpAccountID == expAccountID);
            ViewBag.AccountID = accountID;
            ViewBag.ExpAccountID = expAccountID;

            int totalCount = list.Count();
            ViewBag.totalCount = totalCount;
            int pageSize = 5; // (pageCount ?? 10);

            int pageNumber = (page ?? 1);
            int maxPage = (totalCount / pageSize) + (totalCount % pageSize > 0 ? 1 : 0);
            ViewBag.MaxPage = maxPage;

            return View(list.ToPagedList(pageNumber, pageSize));
        }
        #endregion

        #region 전자결재 전체문서 엑셀다운로드
        public FileResult ConvertorExcelDocAll(int approvalAllCorporationID, int approvalAllDepartmentID, int approvalAllDocumentID, string searchStr, string startDateStr, string endDateStr, string sorting, string isSecurity) {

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
                            ads = ads.Where(m => (m.AccountID == _accountID || m.ApprovalLine.Where(p => p.AccountID == _accountID).Any()) || deptID2s.Contains(m.DepartmentID));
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
            int totalCount = ads.Count();

            var fileName = string.Format("{0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
            using (var package = new ExcelPackage()) {
                var worksheet = package.Workbook.Worksheets.FirstOrDefault(x => x.Name == _Language.Get("전체문서"));
                worksheet = package.Workbook.Worksheets.Add(_Language.Get("전체문서"));

                //문서번호, 문서서식, 제목, 금액, 작성자, 문서작성일, 결재완료일
                worksheet.Column(1).Width = 25;
                worksheet.Column(2).Width = 60;
                worksheet.Column(3).Width = 80;
                worksheet.Column(4).Width = 20;
                worksheet.Column(5).Width = 40;
                worksheet.Column(6).Width = 15;
                worksheet.Column(7).Width = 15;

                worksheet.Cells[1, 1].Value = _Language.Get("문서번호");
                worksheet.Cells[1, 2].Value = _Language.Get("문서서식");
                worksheet.Cells[1, 3].Value = _Language.Get("제목");
                worksheet.Cells[1, 4].Value = _Language.Get("금액");
                worksheet.Cells[1, 5].Value = _Language.Get("작성자");
                worksheet.Cells[1, 6].Value = _Language.Get("문서작성일");
                worksheet.Cells[1, 7].Value = _Language.Get("결재완료일");

                worksheet.Row(1).Height = 30;

                worksheet.Row(1).Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                worksheet.Row(1).Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;

                ExcelRange cells = worksheet.Cells[1, 1, 1, 7];
                cells.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                cells.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                cells.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                cells.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;

                Color colFromHex = ColorTranslator.FromHtml("#e2efda");
                cells.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                cells.Style.Fill.BackgroundColor.SetColor(colFromHex);

                for (int i = 2; i <= (totalCount + 1); i++) {
                    int j = i - 2;
                    worksheet.Row(i).Height = 20;
                    var item = excelList[j];

                    string docTypeName = item.ApprovalDocumentType.Name;

                    var account = item.Account;
                    string accountName = account.AccountName + " " + account.Position.PositionName;

                    var endAppHistory = item.ApprovalLine.Where(m => m.ApprovalType == 5).Select(p => p.ApprovalLineHistory.Where(w => w.ApprovalType.IsApprovalEnd).FirstOrDefault()).FirstOrDefault();
                    string requestAppDateStr = endAppHistory.RegDate.ToString("yyyy-MM-dd");

                    decimal amount = 0;

                    var customType = item.ApprovalDocumentType.CustomType;
                    switch (customType)
                    {
                        case 1:
                            //1:지출결의서(일반, 법인카드)/Exp.(General, CorpCard)
                            var egcdAmount1 = item.ExpGeneralCard.Sum(m => m.TotalAmt);
                            var egAmount1 = item.ExpGeneral.Sum(m => m.TotalAmt);
                            var totalAmount1 = egcdAmount1 + egAmount1;
                            amount = totalAmount1;
                            break;
                        case 2:
                            //2::지출결의서(교육,출장)/Exp.(Training,BizTrip)
                            var egcdAmount2 = item.ExpGeneralCard.Sum(m => m.TotalAmt);
                            var egAmount2 = item.ExpGeneral.Sum(m => m.TotalAmt);
                            var totalAmount2 = egcdAmount2 + egAmount2;
                            amount = totalAmount2;
                            break;
                        case 5:
                            //5:지출결의서E-Tax(거래처)/Exp.E-Tax(Vendor)
                            var etbAmount5 = item.ExpTaxBill.Sum(m => m.TotalAmt);
                            var ectbAmount5 = item.ExpCustomerTaxBill.Sum(m => m.TotalAmt);
                            var totalAmount5 = etbAmount5 + ectbAmount5;
                            amount = totalAmount5;
                            break;
                        case 6:
                            //6:지출결의서E-Tax(임직원)/Exp.E-Tax(Employee)
                            var eetbAmount6 = item.ExpETaxBill.Sum(m => m.TotalAmt);
                            amount = eetbAmount6;
                            break;
                        case 7:
                            //7:선급금신청서 ExpPrepayment
                            var eptAmount7 = item.ExpPrepayment.Sum(m => m.Amount);
                            amount = eptAmount7;
                            break;
                        case 9:
                            //9:지급기안서/Payment Approval
                            var eptAmount9 = item.ExpPaymentReq.FirstOrDefault().ExpPaymentTrans.Sum(m => m.Amountmst);
                            amount = eptAmount9;
                            break;
                        case 10:
                            //10:선급금정산서/CashAdv.Settlement
                            var eaAmount10 = item.ExpAdjustment.Sum(m => m.TotalAmt);
                            amount = eaAmount10;
                            break;
                    }

                    worksheet.Cells[i, 1].Value = item.DocumentNo;
                    worksheet.Cells[i, 2].Value = docTypeName;
                    worksheet.Cells[i, 3].Value = item.Title;
                    worksheet.Cells[i, 4].Value = amount;
                    worksheet.Cells[i, 4].Style.Numberformat.Format = "#,##0";
                    worksheet.Cells[i, 5].Value = accountName;
                    worksheet.Cells[i, 6].Value = item.RegDate.ToString("yyyy-MM-dd");
                    worksheet.Cells[i, 7].Value = requestAppDateStr;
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

        #region 전자결재 수신문서 엑셀다운로드
        public FileResult ConvertorExcelDocument(string boxType, int boxID, string searchStr, bool detailSearch, string startDateStr, string endDateStr, string accountName, string deptName, string docNo, string sorting, string isSecurity, int approvalDocumentID) {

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
                ads = ads.Where(m => m.IsSecurity ==0 || (m.IsSecurity==1 && m.AccountID == _accountID) || (m.IsSecurity==1 && m.ApprovalLine.Where(p => p.AccountID == _accountID).Any()));
            }

            if (!string.IsNullOrEmpty(searchStr))
            {
                ads = ads.Where(m => m.Title.Contains(searchStr) || m.TextContent.Contains(searchStr));
            }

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

            //필터링
            if (approvalDocumentID != 0)
            {
                ads = ads.Where(m => m.ApprovalDocumentTypeID == approvalDocumentID);
            }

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


            int totalCount = ads.Count();
            var excelList = ads.ToList();

            var fileName = string.Format("{0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.FirstOrDefault(x => x.Name == _Language.Get("전체문서"));
                worksheet = package.Workbook.Worksheets.Add(_Language.Get("전체문서"));

                switch (boxType) {
                    case "myBox":
                        //문서번호/문서서식/제목/금액/작성자/작성부서/문서작성일/결재요청일
                        worksheet.Column(1).Width = 25;
                        worksheet.Column(2).Width = 60;
                        worksheet.Column(3).Width = 80;
                        worksheet.Column(4).Width = 20;
                        worksheet.Column(5).Width = 25;
                        worksheet.Column(6).Width = 25;
                        worksheet.Column(7).Width = 15;
                        worksheet.Column(8).Width = 15;

                        //승인/반려하기 : 문서번호/문서서식/제목/금액/작성자/작성부서/문서작성일/결재요청일
                        worksheet.Cells[1, 1].Value = _Language.Get("문서번호");
                        worksheet.Cells[1, 2].Value = _Language.Get("문서서식");
                        worksheet.Cells[1, 3].Value = _Language.Get("제목");
                        worksheet.Cells[1, 4].Value = _Language.Get("금액");
                        worksheet.Cells[1, 5].Value = _Language.Get("작성자");
                        worksheet.Cells[1, 6].Value = _Language.Get("작성부서");
                        worksheet.Cells[1, 7].Value = _Language.Get("문서작성일");
                        worksheet.Cells[1, 8].Value = _Language.Get("결재요청일");
                        break;
                    case "ing2":
                        //문서번호/문서서식/제목/금액/결재자/결재부서/문서작성일/결재요청일
                        worksheet.Column(1).Width = 25;
                        worksheet.Column(2).Width = 60;
                        worksheet.Column(3).Width = 80;
                        worksheet.Column(4).Width = 20;
                        worksheet.Column(5).Width = 25;
                        worksheet.Column(6).Width = 25;
                        worksheet.Column(7).Width = 15;
                        worksheet.Column(8).Width = 15;
                        //진행중인문서 : 문서번호/문서서식/제목/금액/결재자/결재부서/문서작성일/결재요청일
                        worksheet.Cells[1, 1].Value = _Language.Get("문서번호");
                        worksheet.Cells[1, 2].Value = _Language.Get("문서서식");
                        worksheet.Cells[1, 3].Value = _Language.Get("제목");
                        worksheet.Cells[1, 4].Value = _Language.Get("금액");
                        worksheet.Cells[1, 5].Value = _Language.Get("결재자");
                        worksheet.Cells[1, 6].Value = _Language.Get("결재부서");
                        worksheet.Cells[1, 7].Value = _Language.Get("문서작성일");
                        worksheet.Cells[1, 8].Value = _Language.Get("결재요청일");
                        break;
                    case "refference":
                        //문서번호/문서서식/제목/금액/결재자/결재부서/문서작성일/결재요청일
                        worksheet.Column(1).Width = 25;
                        worksheet.Column(2).Width = 60;
                        worksheet.Column(3).Width = 80;
                        worksheet.Column(4).Width = 20;
                        worksheet.Column(5).Width = 25;
                        worksheet.Column(6).Width = 25;
                        worksheet.Column(7).Width = 15;
                        worksheet.Column(8).Width = 15;
                        //참조문서 : 문서번호/문서서식/제목/금액/작성자/작성부서/결재요청일/결재완료일
                        worksheet.Cells[1, 1].Value = _Language.Get("문서번호");
                        worksheet.Cells[1, 2].Value = _Language.Get("문서서식");
                        worksheet.Cells[1, 3].Value = _Language.Get("제목");
                        worksheet.Cells[1, 4].Value = _Language.Get("금액");
                        worksheet.Cells[1, 5].Value = _Language.Get("작성자");
                        worksheet.Cells[1, 6].Value = _Language.Get("작성부서");
                        worksheet.Cells[1, 7].Value = _Language.Get("결재요청일");
                        worksheet.Cells[1, 8].Value = _Language.Get("결재완료일");
                        break;
                    case "end2":
                        //문서번호/문서서식/제목/금액/결재자/결재부서/문서작성일/결재요청일
                        worksheet.Column(1).Width = 25;
                        worksheet.Column(2).Width = 60;
                        worksheet.Column(3).Width = 80;
                        worksheet.Column(4).Width = 20;
                        worksheet.Column(5).Width = 15;
                        worksheet.Column(6).Width = 15;
                        //결재완료문서 : 문서번호/문서서식/제목/금액/문서작성일/결재완료일
                        worksheet.Cells[1, 1].Value = _Language.Get("문서번호");
                        worksheet.Cells[1, 2].Value = _Language.Get("문서서식");
                        worksheet.Cells[1, 3].Value = _Language.Get("제목");
                        worksheet.Cells[1, 4].Value = _Language.Get("금액");
                        worksheet.Cells[1, 5].Value = _Language.Get("문서작성일");
                        worksheet.Cells[1, 6].Value = _Language.Get("결재완료일");
                        break;
                }

                worksheet.Row(1).Height = 30;

                worksheet.Row(1).Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                worksheet.Row(1).Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;

                ExcelRange cells = worksheet.Cells[1, 1, 1, 8];
                cells.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                cells.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                cells.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                cells.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;

                Color colFromHex = ColorTranslator.FromHtml("#e2efda");
                cells.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                cells.Style.Fill.BackgroundColor.SetColor(colFromHex);

                for (int i = 2; i <= (totalCount + 1); i++)
                {
                    int j = i - 2;
                    worksheet.Row(i).Height = 20;
                    var item = excelList[j];

                    string docTypeName2 = item.ApprovalDocumentType.Name;

                    var account = item.Account;//작성자

                    string endAppDateStr = "";
                    if (item.IsApprovalEnd) {
                        var endAppHistory = item.ApprovalLine.Where(m => m.ApprovalType == 5).Select(p => p.ApprovalLineHistory.Where(w => w.ApprovalType.IsApprovalEnd).FirstOrDefault()).FirstOrDefault();
                        endAppDateStr = endAppHistory.RegDate.ToString("yyyy-MM-dd");
                    }

                    decimal amount = 0;

                    var customType = item.ApprovalDocumentType.CustomType;
                    switch (customType)
                    {
                        case 1:
                            //1:지출결의서(일반, 법인카드)/Exp.(General, CorpCard)
                            var egcdAmount1 = item.ExpGeneralCard.Sum(m => m.TotalAmt);
                            var egAmount1 = item.ExpGeneral.Sum(m => m.TotalAmt);
                            var totalAmount1 = egcdAmount1 + egAmount1;
                            amount = totalAmount1;
                            break;
                        case 2:
                            //2::지출결의서(교육,출장)/Exp.(Training,BizTrip)
                            var egcdAmount2 = item.ExpGeneralCard.Sum(m => m.TotalAmt);
                            var egAmount2 = item.ExpGeneral.Sum(m => m.TotalAmt);
                            var totalAmount2 = egcdAmount2 + egAmount2;
                            amount = totalAmount2;
                            break;
                        case 5:
                            //5:지출결의서E-Tax(거래처)/Exp.E-Tax(Vendor)
                            var etbAmount5 = item.ExpTaxBill.Sum(m => m.TotalAmt);
                            var ectbAmount5 = item.ExpCustomerTaxBill.Sum(m => m.TotalAmt);
                            var totalAmount5 = etbAmount5 + ectbAmount5;
                            amount = totalAmount5;
                            break;
                        case 6:
                            //6:지출결의서E-Tax(임직원)/Exp.E-Tax(Employee)
                            var eetbAmount6 = item.ExpETaxBill.Sum(m => m.TotalAmt);
                            amount = eetbAmount6;
                            break;
                        case 9:
                            //9:지급기안서/Payment Approval
                            var eptAmount9 = item.ExpPaymentReq.FirstOrDefault().ExpPaymentTrans.Sum(m => m.Amountmst);
                            amount = eptAmount9;
                            break;
                        case 10:
                            //10:선급금정산서/CashAdv.Settlement
                            var eaAmount10 = item.ExpAdjustment.Sum(m => m.TotalAmt);
                            amount = eaAmount10;
                            break;
                    }

                    //결재요청일 구하기
                    string requestAppDateStr = "";
                    if (!item.IsApprovalEnd) {
                        int orderNo = item.ApprovalLine.Where(m => m.IsCurrent).Select(m => m.OrderNo).FirstOrDefault();
                        orderNo = orderNo - 1;
                        if (orderNo <= 0)
                        {
                            orderNo = 1;
                        }

                        var requestAppHistory = item.ApprovalLine.Where(m => m.OrderNo == orderNo).Select(p => p.ApprovalLineHistory.OrderByDescending(w => w.RegDate).FirstOrDefault()).FirstOrDefault();
                        if (requestAppHistory != null)
                        {
                            requestAppDateStr = requestAppHistory.RegDate.ToString("yyyy-MM-dd");
                        }
                    }
                    


                    switch (boxType)
                    {
                        case "myBox":
                            //승인/반려하기 : 문서번호/문서서식/제목/금액/작성자/작성부서/문서작성일/결재요청일
                            worksheet.Cells[i, 1].Value = item.DocumentNo;
                            worksheet.Cells[i, 2].Value = docTypeName2;
                            worksheet.Cells[i, 3].Value = item.Title;
                            worksheet.Cells[i, 4].Value = amount;
                            worksheet.Cells[i, 4].Style.Numberformat.Format = "#,##0";
                            worksheet.Cells[i, 5].Value = account.AccountName;
                            worksheet.Cells[i, 6].Value = account.Department.DepartmentName;
                            worksheet.Cells[i, 7].Value = item.RegDate.ToString("yyyy-MM-dd");
                            worksheet.Cells[i, 8].Value = requestAppDateStr;
                            break;
                        case "ing2":
                            //결재자 정보
                            var requestAccount = item.ApprovalLine.Where(m => m.IsCurrent).Select(m => m.Account).FirstOrDefault();

                            //진행중인문서 : 문서번호/문서서식/제목/금액/결재자/결재부서/문서작성일/결재요청일
                            worksheet.Cells[i, 1].Value = item.DocumentNo;
                            worksheet.Cells[i, 2].Value = docTypeName2;
                            worksheet.Cells[i, 3].Value = item.Title;
                            worksheet.Cells[i, 4].Value = amount;
                            worksheet.Cells[i, 4].Style.Numberformat.Format = "#,##0";
                            worksheet.Cells[i, 5].Value = requestAccount.AccountName;
                            worksheet.Cells[i, 6].Value = requestAccount.Department.DepartmentName;
                            worksheet.Cells[i, 7].Value = item.RegDate.ToString("yyyy-MM-dd");
                            worksheet.Cells[i, 8].Value = requestAppDateStr;
                            break;
                        case "refference":
                            //참조문서 : 문서번호/문서서식/제목/금액/작성자/작성부서/결재요청일/결재완료일
                            worksheet.Cells[i, 1].Value = item.DocumentNo;
                            worksheet.Cells[i, 2].Value = docTypeName2;
                            worksheet.Cells[i, 3].Value = item.Title;
                            worksheet.Cells[i, 4].Value = amount;
                            worksheet.Cells[i, 4].Style.Numberformat.Format = "#,##0";
                            worksheet.Cells[i, 5].Value = account.AccountName;
                            worksheet.Cells[i, 6].Value = account.Department.DepartmentName;
                            worksheet.Cells[i, 7].Value = requestAppDateStr;
                            worksheet.Cells[i, 8].Value = endAppDateStr;
                            break;
                        case "end2":
                            //결재완료문서 : 문서번호/문서서식/제목/금액/문서작성일/결재완료일
                            worksheet.Cells[i, 1].Value = item.DocumentNo;
                            worksheet.Cells[i, 2].Value = docTypeName2;
                            worksheet.Cells[i, 3].Value = item.Title;
                            worksheet.Cells[i, 4].Value = amount;
                            worksheet.Cells[i, 4].Style.Numberformat.Format = "#,##0";
                            worksheet.Cells[i, 5].Value = item.RegDate.ToString("yyyy-MM-dd");
                            worksheet.Cells[i, 6].Value = endAppDateStr;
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


    }
}