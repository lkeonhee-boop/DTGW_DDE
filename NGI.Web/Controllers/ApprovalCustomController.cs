using NGI.Common.Resources;
using NGI.Core.Models;
using NGI.Core.ViewModels;
using NGI.Core.WebInterfaces;
using NGI.Web.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NGI.Web.Controllers
{
    [LoginCheck]
    public class ApprovalCustomController : BaseController
    {
        private readonly IExpGeneral _generalDB;
        private readonly IExpPurchase _purchaseDB;
        private readonly ICustomApproval _customApprovalDB;
        private readonly IExpAccount _expAccountDB;
        private readonly IApproval _approvalDB;
        private readonly IAccount _accountDB;
        private readonly IExpVendor _vendorDB;
        private readonly ITaxBill _taxBillDB;
        private readonly IExpTaxBill _expTaxBillDB;
        private readonly IExpPrepayment _prepaymentDB;
        private readonly IExpSeparation _separateDB;
        private readonly IExpPayment _paymentDB;
        private readonly IExpCustom9Doc _custom9DocDB;
        private readonly IMonthDeadLine _deadLineDB;

        public ApprovalCustomController(IExpGeneral generalDB, IExpPurchase purchaseDB, ICustomApproval customApprovalDB, IExpAccount expAccountDB, IApproval approvalDB, IAccount accountDB, IExpVendor vendorDB,ITaxBill taxBillDB, IExpTaxBill expTaxBillDB, IExpPrepayment prepaymentDB, IExpSeparation separateDB, IExpPayment paymentDB, IExpCustom9Doc custom9DocDB, IMonthDeadLine deadLineDB)
        {
            _generalDB = generalDB;
            _purchaseDB = purchaseDB;
            _customApprovalDB = customApprovalDB;
            _expAccountDB = expAccountDB;
            _vendorDB = vendorDB;
            _taxBillDB = taxBillDB;
            _expTaxBillDB = expTaxBillDB;
            _prepaymentDB = prepaymentDB;
            _separateDB = separateDB;
            _paymentDB = paymentDB;
            _custom9DocDB = custom9DocDB;

            _approvalDB = approvalDB;
            _accountDB = accountDB;
            _deadLineDB = deadLineDB;
        }

        #region 1:지출결의서(일반, 법인카드)/Exp.(General, CorpCard)
        [AjaxOnly]
        public ActionResult Custom1DocumentManager(long docID)
        {
            //1:경비기안서(일반,법인카드) : 해당직원코드를 이용하여 Temp 테이블에 저장하고, 작성 들어올때 리플레쉬 시키고, 
            //ExpTempAccount의 레코드가 존재하지 않으면 문서별(테이블별)로 신규 레코드를 자동 추가한다.
            List<int> tempTypes = new List<int>
            {
                0,
                1
            };
            _generalDB.ExpTempAccount(_accountID, tempTypes);

            ViewBag.DocID = docID;
            //최초 작성시 docID = 0, 0이 아니면 수정이므로 부속정보등 Fact => Temp로 복사
            if (docID != 0)
            {
                //accountID, customType, tempType, docID
                _customApprovalDB.ResetTempTable(_accountID, 1, 0, docID);
            }

            return View();
        }

        [AjaxOnly]
        public ActionResult Custom1List() {
            //1:경비기안서(일반,법인카드) : 해당직원코드를 이용하여 Temp 테이블에 저장하고, 작성 들어올때 리플레쉬 시키고, 
            //TempType 0:일반/법인, 1:출장 경비기안구문
            ExpGeneralTempVM vm = new ExpGeneralTempVM
            {
                ExpGeneralCardTemps = _generalDB.GetExpGeneralCardTempAll(_accountID,0),
                ExpGeneralTemps = _generalDB.GetExpGeneralTempAll(_accountID,0),
                ExpCurrency = _generalDB.GetExpCurrencyAll()
            };

            ViewBag.PaymentDateNow = _deadLineDB.GetMonthDueDateManageByAll();
            ViewBag.PLSettings = _generalDB.GetPLAccountSettings();   // 2026-12-04 표준적요별 손익계정여부 지정값
            ViewBag.PLPopups = _generalDB.GetPLPopupStandRemarks();   // 2026-12-04 손익범주 선택안내 팝업 적요
            return View(vm);
        }

        /// <summary>2026-12-04 지출내역 손익범주 변경 (tempType 0 법인카드 / 1 일반, 1 영업 / 2 투자 / 3 재무, 빈값 = 미선택)</summary>
        [AjaxOnly]
        [HttpPost]
        public void Custom1DocChangePLCategory(long tempID, int? plCategory, int tempType = 1)
        {
            _generalDB.Custom1DocChangePLCategoryTemp(tempType, tempID, plCategory, _accountID);
        }

        [AjaxOnly]
        public ActionResult Custom1SubList()
        {
            //사용자가 같더라도 지급계좌가 다를수 있으므로 지급계좌와 사용자를 동시에 GroupBy 해서 리스트 업 해야함.
            var egcdts = _generalDB.GetExpGeneralCardDetailTempsByAccountCode(_accountID, 0);
            ViewBag.Egcdts = egcdts;
            var egts = _generalDB.GetExpGeneralTempsByAccountCode(_accountID, 0);
            ViewBag.Egts = egts;
            return View();
        }

        [AjaxOnly]
        [HttpPost]
        public void CustomDocChangeCorporation(int tempType, long? docID)
        {
            //2021-05-04 : 추가개발건 = 전자결재문서의 법인[사업부]가 변경된 경우 => 카드정보는 모두 삭제처리하고, 일반은 코스트센터를 선택[1]으로 모두 변경 처리한다.
            _generalDB.CustomDocChangeCorporation(_accountID, tempType, docID);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom1DocDeleteExpenseTemp(long tempID,int expenseType) {
            //일반-법인/출장 공용 매서드
            _generalDB.Custom1DocDeleteExpenseTemp(tempID, expenseType);
        }

        [AjaxOnly]
        public void Custom1AddGeneralExpenseList(int corpID) {
            //TempType 0:일반/법인, 1:출장 경비기안구문
            _generalDB.CustomAddGeneralExpenseList(corpID, _accountID, 0);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom1DocChangeAppDate(long tempID,DateTime appDate) {
            //일반-법인/출장 공용 매서드
            _generalDB.Custom1DocChangeAppDateTemp(tempID, appDate);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom1DocChangeAccountingDate(long tempID, DateTime accountingDate)
        {
            //일반-법인/출장 공용 매서드
            _generalDB.Custom1DocChangeAccountingDate(tempID, accountingDate);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom1DocChangeDueDate(long tempID, DateTime dueDate)
        {
            //일반-법인/출장 공용 매서드
            _generalDB.Custom1DocChangeDueDate(tempID, dueDate);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom1DocChangeDueDate2(long tempID, DateTime dueDate)
        {
            //일반-법인/출장 공용 매서드
            _generalDB.Custom1DocChangeDueDate2(tempID, dueDate);
        }
        

        [AjaxOnly]
        [HttpPost]
        public void Custom1DocChangeGeneralAccountingDate(long tempID, DateTime accountingDate)
        {
            //일반-법인/출장 공용 매서드
            _generalDB.Custom1DocChangeGeneralAccountingDate(tempID, accountingDate);
        }


        [AjaxOnly]
        [HttpPost]
        public void Custom1DocChangeAmount(int tempType,string flag, long tempID, decimal amo) {
            //일반-법인/출장 공용 매서드
            _generalDB.Custom1DocChangeAmountTemp(tempType, flag, tempID, amo);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom1DocChangeMemo(int tempType, long tempID, string memo) {
            //일반-법인/출장 공용 매서드
            _generalDB.Custom1DocChangeMemoTemp(tempType, tempID, memo);
        }

        [AjaxOnly]
        [HttpPost]
        public void DistributedCardExpense(long tempID) {
            //일반-법인/출장 공용 매서드
            _generalDB.DistributedCardExpense(tempID,_accountID);
        }

        [AjaxOnly]
        [HttpPost]
        public void DeleteCardExpense(long tempID)
        {
            //일반-법인/출장 공용 매서드
            _generalDB.DeleteCardExpense(tempID);
        }

        [AjaxOnly]
        public string GetCorporationInfo() {
            string result = "id_comName";
            result = _expAccountDB.GetCorporationInfo(_accountID);
            return result;
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom1DocChangeCurrency(long tempID,int curID) {
            //일반-법인/출장 공용 매서드
            _generalDB.Custom1DocChangeCurrency(tempID,curID);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom1DocChangeCurrencyRate(long tempID, decimal rate) {
            //일반-법인/출장 공용 매서드
            _generalDB.Custom1DocChangeCurrencyRate(tempID, rate);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom1DocChangeExchangeAmt(long tempID, decimal exchangeAmt)
        {
            //일반-법인/출장 공용 매서드
            _generalDB.Custom1DocChangeExchangeAmt(tempID, exchangeAmt);
        }

        [AjaxOnly]
        public ActionResult Custom1DocumentView(long docID)
        {
            var doc = _approvalDB.GetApprovalDocumentByCode(docID);
            return View(doc);
        }

        #endregion

        #region 2:지출결의서(교육,출장)/Exp.(Training,BizTrip)
        [AjaxOnly]
        public ActionResult Custom2DocumentManager(long docID)
        {
            //1:경비기안서(일반,법인카드) : 해당직원코드를 이용하여 Temp 테이블에 저장하고, 작성 들어올때 리플레쉬 시키고, 
            //ExpTempAccount의 레코드가 존재하지 않으면 문서별(테이블별)로 신규 레코드를 자동 추가한다.
            List<int> tempTypes = new List<int>
            {
                0,
                1
            };
            _generalDB.ExpTempAccount(_accountID, tempTypes);

            ViewBag.DocID = docID;
            //최초 작성시 docID = 0, 0이 아니면 수정이므로 부속정보등 Fact => Temp로 복사
            string purpose = "";
            var toDay = DateTime.Now;
            string startDayStr = toDay.AddDays(-7).ToString("yyyy-MM-dd");
            string endDayStr = toDay.ToString("yyyy-MM-dd");

            if (docID != 0)
            {
                //accountID, customType, tempType, docID
                _customApprovalDB.ResetTempTable(_accountID, 2, 1, docID);
                var etp = _generalDB.GetExpTripPurposeByDocumentCode(docID);
                purpose = etp.Purpose;
                startDayStr = etp.StartDate.ToString("yyyy-MM-dd");
                endDayStr = etp.EndDate.ToString("yyyy-MM-dd");
            }
            ViewBag.Purpose = purpose;
            ViewBag.StartDayStr = startDayStr;
            ViewBag.EndDayStr = endDayStr;

            return View();
        }

        [AjaxOnly]
        public ActionResult Custom2List()
        {
            //2:경비기안서(출장) : 해당직원코드를 이용하여 Temp 테이블에 저장하고, 작성 들어올때 리플레쉬 시키고, 
            //TempType 0:일반/법인, 1:출장 경비기안구문
            ExpGeneralTempVM vm = new ExpGeneralTempVM
            {
                ExpGeneralCardTemps = _generalDB.GetExpGeneralCardTempAll(_accountID, 1),
                ExpGeneralTemps = _generalDB.GetExpGeneralTempAll(_accountID, 1),
                ExpCurrency = _generalDB.GetExpCurrencyAll()
            };
            ViewBag.PaymentDateNow = _deadLineDB.GetMonthDueDateManageByAll();
            return View(vm);
        }

        [AjaxOnly]
        public ActionResult Custom2SubList()
        {
            //사용자가 같더라도 지급계좌가 다를수 있으므로 지급계좌와 사용자를 동시에 GroupBy 해서 리스트 업 해야함.
            var egcdts = _generalDB.GetExpGeneralCardDetailTempsByAccountCode(_accountID, 1);
            ViewBag.Egcdts = egcdts;
            var egts = _generalDB.GetExpGeneralTempsByAccountCode(_accountID, 1);
            ViewBag.Egts = egts;
            return View();
        }

        [AjaxOnly]
        public void Custom2AddGeneralExpenseList(int corpID)
        {
            //TempType 0:일반/법인, 1:출장 경비기안구문
            _generalDB.CustomAddGeneralExpenseList(corpID, _accountID, 1);
        }

        [AjaxOnly]
        public ActionResult Custom2DocumentView(long docID)
        {
            var doc = _approvalDB.GetApprovalDocumentByCode(docID);
            return View(doc);
        }
        #endregion

        #region 3:기안서(구매)/Req. for Purch.
        [AjaxOnly]
        public ActionResult Custom3DocumentManager(long docID)
        {
            //3:구매신청 기안서
            //ExpTempAccount의 레코드가 존재하지 않으면 문서별(테이블별)로 신규 레코드를 자동 추가한다.
            List<int> tempTypes = new List<int>
            {
                2
            };
            _generalDB.ExpTempAccount(_accountID, tempTypes);
            var curs = _generalDB.GetExpCurrencyAll();
            ViewBag.Currencies = curs;

            ViewBag.DocID = docID;
            bool includeVat = true;
            int currencyID = 0;
            //최초 작성시 docID = 0, 0이 아니면 수정이므로 부속정보등 Fact => Temp로 복사
            if (docID != 0) {
                //accountID, customType, tempType, docID
                _customApprovalDB.ResetTempTable(_accountID, 3, 2, docID);
                var eprc = _purchaseDB.GetExpPurchaseRequestConditionByDocCode(docID);
                includeVat = eprc.IncludeVat;
                currencyID = eprc.ExpCurrencyID;
            }
            ViewBag.IncludeVat = includeVat;
            ViewBag.ExpCurrencyID = currencyID;

            return View();
        }

        [AjaxOnly]
        public ActionResult Custom3List()
        {
            var eprts = _purchaseDB.GetExpPurchaseRequestTemps(_accountID, 2);
            var units = _purchaseDB.GetExpUnits();
            ViewBag.Units = units;
            return View(eprts);
        }

        [AjaxOnly]
        public void Custom3AddExpPurchaseRequestList()
        {
            _purchaseDB.CustomAddExpPurchaseRequestTemp(_accountID);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom3DeleteExpPurchaseRequest(long eprtID)
        {
            _purchaseDB.CustomDeleteExpPurchaseRequestTemp(eprtID);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom3ChangeUnitAmo(long eprtID, decimal unitAmo)
        {
            _purchaseDB.Custom3ChangeUnitAmoTemp(eprtID, unitAmo);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom3ChangeQuantity(long eprtID, decimal quantity)
        {
            _purchaseDB.Custom3ChangeQuantity(eprtID, quantity);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom3ChangeUnit(long eprtID, int unitID)
        {
            _purchaseDB.Custom3ChangeUnit(eprtID, unitID);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom3ChangeName(long eprtID, string name)
        {
            _purchaseDB.Custom3ChangeName(eprtID, name);
        }


        [AjaxOnly]
        public ActionResult Custom3DocumentView(long docID) {
            var eprs = _purchaseDB.GetExpPurchaseRequestsByDocCode(docID);
            var ids = eprs.Select(m => m.UnitID).ToList();
            ViewBag.Eprs = eprs;
            var units = _purchaseDB.GetExpComCodesByCodes(ids);
            ViewBag.Units = units;
            var eprc = _purchaseDB.GetExpPurchaseRequestConditionByDocCode(docID);
            ViewBag.Eprc = eprc;
            var currency = _purchaseDB.GetExpCurrencyByCode(eprc.ExpCurrencyID);
            ViewBag.Currency = currency.Name;
            return View();
        }

        #endregion

        #region 4:구매처등록/Vendor Register
        [AjaxOnly]
        public ActionResult Custom4DocumentManager(long docID)
        {
            //4:구매처등록 : 해당직원코드를 이용하여 Temp 테이블에 저장하고, 작성 들어올때 리플레쉬 시키고, 
            //ExpTempAccount의 레코드가 존재하지 않으면 문서별(테이블별)로 신규 레코드를 자동 추가한다.
            List<int> tempTypes = new List<int>
            {
                3
            };
            _generalDB.ExpTempAccount(_accountID, tempTypes);
            ViewBag.DocID = docID;
            if (docID != 0)
            {
                //accountID, customType, tempType, docID
                _customApprovalDB.ResetTempTable(_accountID, 4, 3, docID);
            }
            return View();
        }

        [AjaxOnly]
        public ActionResult Custom4DocumentManagerView(long docID) {
            var curs = _generalDB.GetExpCurrencyAll();
            ViewBag.Currencies = curs;

            var account = _accountDB.GetAccountByCode(_accountID);
            var corID = 0;
            if (account.ExpCompanyID != null && account.ExpCompanyID != 0)
            {
                corID = (int)account.ExpCompanyID;
            }
            var vendGroup = _vendorDB.GetExpVendGroupAllByCompanyID(corID);
            ViewBag.VendGroup = vendGroup;

            var retailGroup = _vendorDB.GetExpRetailGroupAll();
            ViewBag.RetailGroup = retailGroup;

            var bankGroup = _vendorDB.GetExpBankGroupByCompanyID(corID);
            ViewBag.BankGroup = bankGroup;

            //최초 작성시 docID = 0, 0이 아니면 수정이므로 부속정보등 Fact => Temp로 복사
            if (docID != 0)
            {
                //accountID, customType, tempType, docID
                _customApprovalDB.ResetTempTable(_accountID, 4, 3, docID);
            }
            ViewBag.DocID = docID;

            var evt = _vendorDB.GetExpVendorTemp(_accountID);
            if (evt == null)
            {
                evt = _vendorDB.AddExpVendorTemp(_accountID);
            }

            string custName = _Language.Get("선택");
            if (evt.CustomerID != 0 && evt.CustomerID != null)
            {
                int custCode = (int)evt.CustomerID;
                var cust = _vendorDB.GetExpCustomerByCode(custCode);
                custName = cust.VendName;
            }
            ViewBag.CustName = custName;

            return View(evt);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom4DocChangeInputType(long tempID, int inputType) {
            _vendorDB.ChangeInputType(tempID, inputType);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom4DocChangeCustomer(int custID) {
            _vendorDB.ChangeCustomer(_accountID, custID);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom4DocChangeInputText(long tempID, string inputText) {
            _vendorDB.ChangeInputText(tempID, inputText);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom4DocChangeVendGroupID(long tempID, int vendGroupID) {
            _vendorDB.ChangeVendGroupID(tempID, vendGroupID);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom4DocChangeRetailGroupID(long tempID, int retailGroupID)
        {
            _vendorDB.ChangeRetailGroupID(tempID, retailGroupID);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom4DocChangeDomesticCheck(long tempID,int domesticCheck) {
            _vendorDB.ChangeDomesticCheck(tempID, domesticCheck);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom4DocChangeText(long tempID,string textVal,string flag) {
            _vendorDB.ChangeText(tempID, textVal, flag);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom4DocChangeCurrencyID(long tempID, int currencyID)
        {
            _vendorDB.ChangeCurrencyID(tempID, currencyID);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom4DocChangeBankgroupID(long tempID, int bankGroupID)
        {
            _vendorDB.ChangeBankgroupID(tempID, bankGroupID);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom4DocChangeBankCurrencyID(long tempID, int bankCurrencyID)
        {
            _vendorDB.ChangeBankCurrencyID(tempID, bankCurrencyID);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom4DocChangeZipCode(long tempID,string zipCode, string address) {
            _vendorDB.ChangeZipCode(tempID, zipCode, address);
        }

        [AjaxOnly]
        public ActionResult Custom4DocumentView(long docID)
        {
            var curs = _generalDB.GetExpCurrencyAll();
            ViewBag.Currencies = curs;

            var account = _accountDB.GetAccountByCode(_accountID);
            var corID = 0;
            if (account.ExpCompanyID != null && account.ExpCompanyID != 0)
            {
                corID = (int)account.ExpCompanyID;
            }

            var bankGroup = _vendorDB.GetExpBankGroupByCompanyID(corID);
            ViewBag.BankGroup = bankGroup;

            var doc = _approvalDB.GetApprovalDocumentByCode(docID);
            return View(doc);
        }
        #endregion

        #region 5:지출결의서E-Tax(거래처)/Exp.E-Tax(Vendor)
        [AjaxOnly]
        public ActionResult Custom5DocumentManager(long docID) {
            //5:구매처등록 : 해당직원코드를 이용하여 Temp 테이블에 저장하고, 작성 들어올때 리플레쉬 시키고, 
            //ExpTempAccount의 레코드가 존재하지 않으면 문서별(테이블별)로 신규 레코드를 자동 추가한다.
            List<int> tempTypes = new List<int>
            {
                4
            };
            _generalDB.ExpTempAccount(_accountID, tempTypes);
            ViewBag.DocID = docID;
            if (docID != 0)
            {
                //기존문서를 수정할때
                _customApprovalDB.ResetTempTable(_accountID, 5, 4, docID);
            }

            return View();
        }

        [AjaxOnly]
        public ActionResult Custom5List()
        {
            ExpTaxBillVM etbVM = new ExpTaxBillVM {
                ExpTaxBillTemps = _taxBillDB.GetExpTaxBillTempAll(_accountID, 4),
                ExpCustomerTaxBillTemps = _taxBillDB.GetExpCustomerTaxBillTempAll(_accountID, 4),
                ExpCurrency = _generalDB.GetExpCurrencyAll()
            };
            ViewBag.PaymentDateNow = _deadLineDB.GetMonthDueDateManageByAll();
            ViewBag.PLSettings = _generalDB.GetPLAccountSettings();   // 2026-12-07 표준적요별 손익계정여부 지정값
            ViewBag.PLPopups = _generalDB.GetPLPopupStandRemarks();   // 2026-12-07 손익범주 선택안내 팝업 적요
            return View(etbVM);
        }

        [AjaxOnly]
        public ActionResult Custom5SubList()
        {
            var etbts = _taxBillDB.GetExpTaxBillTempsByAccountCode(_accountID);
            ViewBag.Etbts = etbts;
            var ectbts = _taxBillDB.GetExpCustomerTaxBillTempsByAccountCode(_accountID);
            ViewBag.Ectbts = ectbts;
            return View();
        }

        [AjaxOnly]
        [HttpPost]
        public string Custom5ResetList() {
            string result = "fail";
            _taxBillDB.ResetExpTaxBillTemps(_accountID, 4);
            result = "success";
            return result;
        }

        [AjaxOnly]
        [HttpPost]
        public void CustomDoc5ChangeCorporation(long? docID)
        {
            _taxBillDB.ChangeCorporation(_accountID, docID);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom5DocChangeCustomTaxBillTemp(string flag,long tempID,string textVal, decimal amo) {
            _taxBillDB.ExpTaxBillTempChangeCustomTaxBillTemp(flag, tempID, textVal, amo);
        }

        /// <summary>2026-12-07 손익범주 변경 (tempType 0 전자세금계산서 / 1 일반, 1 영업 / 2 투자 / 3 재무, 빈값 = 미선택)</summary>
        [AjaxOnly]
        [HttpPost]
        public void Custom5DocChangePLCategory(long tempID, int? plCategory, int tempType = 0)
        {
            _taxBillDB.Custom5DocChangePLCategoryTemp(tempType, tempID, plCategory, _accountID);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom5DocChangeMemo(int customType, long tempID, string memo) {

            _taxBillDB.ExpTaxBillTempChangeMemo(customType, tempID, memo);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom5DocDeleteExpTaxBillTemp(long tempID,int customType) {
            _taxBillDB.DeleteExpTaxBillTemp(tempID, customType);
        }

        [AjaxOnly]
        public void Custom5AddCustomTaxBill(int corpID)
        {
            _taxBillDB.AddCustomTaxBill(corpID,_accountID, 4);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom5DocChangePublicationDate(long tempID, DateTime publicationDate)
        {
            _taxBillDB.ChangePublicationDate(tempID, publicationDate);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom5DocChangeAccountingDate(long tempID, DateTime accountingDate)
        {
            _taxBillDB.ChangeAccountingDate(tempID, accountingDate);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom5DocChangeCustomAccountingDate(long tempID, DateTime accountingDate)
        {
            _taxBillDB.ChangeCustomAccountingDate(tempID, accountingDate);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom5DocChangeCustomDueDate(long tempID, DateTime? dueDate)
        {
            _taxBillDB.ChangeCustomDueDate(tempID, dueDate);
        }
        
        [AjaxOnly]
        [HttpPost]
        public void Custom5DocChangeDueDate(long tempID, DateTime dueDate)
        {
            _taxBillDB.TaxBillTempChangeDueDate(tempID, dueDate);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom5DocChangeCurrency(long tempID, int curID)
        {
            _taxBillDB.Custom5DocChangeCurrency(tempID, curID);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom5DocChangeCurrencyRate(long tempID, decimal rate)
        {
            _taxBillDB.Custom5DocChangeCurrencyRate(tempID, rate);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom5DocChangeExchangeAmt(long tempID, decimal exchangeAmt)
        {
            _taxBillDB.Custom5DocChangeExchangeAmt(tempID, exchangeAmt);
        }

        [AjaxOnly]
        public ActionResult Custom5DocumentView(long docID)
        {
            var doc = _approvalDB.GetApprovalDocumentByCode(docID);
            return View(doc);
        }
        #endregion

        #region 6:지출결의서E-Tax(임직원)/Exp.E-Tax(Employee)
        [AjaxOnly]
        public ActionResult Custom6DocumentManager(long docID)
        {
            //6:경비기안서(E-Tax) : 해당직원코드를 이용하여 Temp 테이블에 저장하고, 작성 들어올때 리플레쉬 시키고, 
            //ExpTempAccount의 레코드가 존재하지 않으면 문서별(테이블별)로 신규 레코드를 자동 추가한다.
            List<int> tempTypes = new List<int>
            {
                5
            };
            _generalDB.ExpTempAccount(_accountID, tempTypes);
            ViewBag.DocID = docID;
            if (docID != 0)
            {
                //accountID, customType, tempType, docID
                _customApprovalDB.ResetTempTable(_accountID, 6, 5, docID);
            }
            return View();
        }

        [AjaxOnly]
        public ActionResult Custom6List()
        {
            var eebts = _expTaxBillDB.GetExpETaxBillTempsByAccountCode(_accountID);
            ViewBag.PaymentDateNow = _deadLineDB.GetMonthDueDateManageByAll();
            ViewBag.PLSettings = _generalDB.GetPLAccountSettings();   // 2026-12-07 표준적요별 손익계정여부 지정값
            ViewBag.PLPopups = _generalDB.GetPLPopupStandRemarks();   // 2026-12-07 손익범주 선택안내 팝업 적요
            return View(eebts);
        }

        [AjaxOnly]
        public ActionResult Custom6SubList()
        {
            var ectbts = _expTaxBillDB.GetExpETaxBillTempsByAccountCode(_accountID);
            return View(ectbts);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom6DocChangeCorporation(long? docID)
        {
            _expTaxBillDB.ChangeCorporation(_accountID, docID);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom6DocDeleteExpTaxBillTemp(long tempID) {
            _expTaxBillDB.DeleteExpETaxBillTemp(tempID);
        }

        /// <summary>2026-12-07 손익범주 변경 (1 영업 / 2 투자 / 3 재무, 빈값 = 미선택)</summary>
        [AjaxOnly]
        [HttpPost]
        public void Custom6DocChangePLCategory(long tempID, int? plCategory)
        {
            _expTaxBillDB.Custom6DocChangePLCategoryTemp(tempID, plCategory, _accountID);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom6DocChangeMemo(long tempID, string memo)
        {
            _expTaxBillDB.ExpETaxBillTempChangeMemo(tempID, memo);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom6DocChangeAccountingDate(long tempID, DateTime accountingDate)
        {
            _expTaxBillDB.ExpETaxBillTempChangeAccountingDate(tempID, accountingDate);
        }

        [AjaxOnly]
        public ActionResult Custom6DocumentView(long docID)
        {
            var doc = _approvalDB.GetApprovalDocumentByCode(docID);
            return View(doc);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom6DocChangeDueDate(long tempID, DateTime dueDate)
        {
            //일반-법인/출장 공용 매서드
            _expTaxBillDB.ExpETaxBillTempChangeDueDate(tempID, dueDate);
        }

        #endregion

        #region 7:선급금신청서/CashAdv.Request
        [AjaxOnly]
        public ActionResult Custom7DocumentManager(long docID)
        {
            //7:선급금신청서 : 해당직원코드를 이용하여 Temp 테이블에 저장하고, 작성 들어올때 리플레쉬 시키고, 
            //ExpTempAccount의 레코드가 존재하지 않으면 문서별(테이블별)로 신규 레코드를 자동 추가한다.
            List<int> tempTypes = new List<int>
            {
                6
            };
            _generalDB.ExpTempAccount(_accountID, tempTypes);
            ViewBag.DocID = docID;
            if (docID != 0)
            {
                //accountID, customType, tempType, docID
                _customApprovalDB.ResetTempTable(_accountID, 7, 6, docID);
            }
            return View();
        }

        [AjaxOnly]
        public ActionResult Custom7List()
        {
            var curs = _generalDB.GetExpCurrencyAll();
            ViewBag.Currencies = curs;

            var eebts = _prepaymentDB.GetExpPrepaymentTempALL(_accountID);
            ViewBag.PLSettings = _generalDB.GetPLAccountSettings();   // 2026-12-09 표준적요별 손익계정여부 지정값
            ViewBag.PLPopups = _generalDB.GetPLPopupStandRemarks();   // 2026-12-09 손익범주 선택안내 팝업 적요
            return View(eebts);
        }

        /// <summary>2026-12-09 손익범주 변경 (1 영업 / 2 투자 / 3 재무, 빈값 = 미선택)</summary>
        [AjaxOnly]
        [HttpPost]
        public void Custom7DocChangePLCategory(long tempID, int? plCategory)
        {
            _prepaymentDB.Custom7DocChangePLCategoryTemp(tempID, plCategory, _accountID);
        }

        [AjaxOnly]
        public ActionResult Custom7SubList()
        {
            var curs = _generalDB.GetExpCurrencyAll();
            ViewBag.Currencies = curs;

            var eebts = _prepaymentDB.GetExpPrepaymentTempALL(_accountID);
            return View(eebts);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom7DocChangeCorporation()
        {
            _prepaymentDB.Custom7DocChangeCorporation(_accountID);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom7DocChangeAmount(long tempID, decimal amo) {
            _prepaymentDB.ExpPrepaymentTempChangeAmount(tempID, amo);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom7DocChangeRequestReason(long tempID, string requestReason)
        {
            _prepaymentDB.ExpPrepaymentTempChangeRequestReason(tempID, requestReason);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom7DocChangeMemo(long tempID, string memo)
        {
            _prepaymentDB.ExpPrepaymentTempChangeMemo(tempID, memo);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom7DocChangeCurrency(long tempID, int curID)
        {
            _prepaymentDB.Custom7DocChangeCurrency(tempID, curID);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom7DocChangePayType(long tempID, bool payType)
        {
            _prepaymentDB.Custom7DocChangePayType(tempID, payType);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom7DocChangeAccountingDate(long tempID, DateTime accountingDate)
        {
            _prepaymentDB.Custom7DocChangeAccountingDate(tempID, accountingDate);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom7DocChangeDueDate(long tempID, DateTime? dueDate)
        {
            _prepaymentDB.Custom7DocChangeDueDate(tempID, dueDate);
        }
        
        [AjaxOnly]
        [HttpPost]
        public void Custom7DocDeleteExpPrepaymentTemp(long tempID) {
            _prepaymentDB.DeleteExpPrepaymentTemp(tempID);
        }

        [AjaxOnly]
        public void Custom7AddExpPrepaymentTemp(int corpID) {
            _prepaymentDB.AddExpPrepaymentTemp(corpID, _accountID);
        }

        [AjaxOnly]
        public ActionResult Custom7DocumentView(long docID)
        {
            var doc = _approvalDB.GetApprovalDocumentByCode(docID);
            return View(doc);
        }
        #endregion

        #region 8:기타전표/General Journal
        [AjaxOnly]
        public ActionResult Custom8DocumentManager(long docID)
        {
            //8:분개장기안서 : 해당직원코드를 이용하여 Temp 테이블에 저장하고, 작성 들어올때 리플레쉬 시키고, 
            //ExpTempAccount의 레코드가 존재하지 않으면 문서별(테이블별)로 신규 레코드를 자동 추가한다.
            List<int> tempTypes = new List<int>
            {
                7
            };
            _generalDB.ExpTempAccount(_accountID, tempTypes);
            ViewBag.DocID = docID;
            if (docID != 0)
            {
                //accountID, customType, tempType, docID
                _customApprovalDB.ResetTempTable(_accountID, 8, 7, docID);
            }

            var esht = _separateDB.GetExpSeparateHeadTemp(_accountID);
            var curs = _generalDB.GetExpCurrencyAll();
            ViewBag.Currencies = curs;

            return View(esht);
        }

        [AjaxOnly]
        public ActionResult Custom8List()
        {
            var eebts = _separateDB.GetExpSeparateFinancialPositionTempALL(_accountID);
            return View(eebts);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom8DocChangeSeparateDate(long tempID, DateTime appDate)
        {
            _separateDB.ChangeSeparateDate(tempID, appDate);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom8DocChangeAccountingDate(long tempID, DateTime accountingDate)
        {
            _separateDB.ChangeAccountingDate(tempID, accountingDate);
        }

        

        [AjaxOnly]
        [HttpPost]
        public string Custom8DocChangeCurrency(long tempID,int curID)
        {
            string result = "";
            result = _separateDB.Custom8DocChangeCurrency(tempID, curID);
            return result;
        }

        [AjaxOnly]
        public void Custom8AddSeparateFinancialPositionTemp() {
            _separateDB.AddSeparateFinancialPositionTemp(_accountID);
        }

        [AjaxOnly]
        [HttpPost]
        public void DeleteSeparateFinancialPositionTemp(long tempID) {
            _separateDB.DeleteSeparateFinancialPositionTemp(tempID);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom8DocChangeInput(long tempID,string flag, string textVal, decimal numVal) {
            _separateDB.Custom8DocChangeInput(tempID, flag, textVal, numVal);
        }

        [AjaxOnly]
        public ActionResult Custom8DocumentView(long docID)
        {
            var doc = _approvalDB.GetApprovalDocumentByCode(docID);
            return View(doc);
        }
        #endregion

        #region 9:지급기안서/Payment Approval
        [AjaxOnly]
        public ActionResult Custom9DocumentView(long docID)
        {
            var doc = _approvalDB.GetApprovalDocumentByCode(docID);
            return View(doc);
        }

        [AjaxOnly]
        public ActionResult Custom9DetailList(long id)
        {
            var eprs = _paymentDB.GetExpPaymentDetailsByTransCode(id);
            return View(eprs);
        }

        [AjaxOnly]
        public ActionResult ApprovalDocumentView(long docID, string boxType, string callType)
        {
            //참조자인 경우 참조처리
            _approvalDB.CheckRefferenceAccount(docID, _accountID);

            var doc = _approvalDB.GetApprovalDocumentByCode(docID);
            var alhs = _approvalDB.GetApprovalLineHistoriesByDocumentCode(docID);
            ViewBag.Alhs = alhs;
            ViewBag.BoxType = boxType;
            ViewBag.CallType = callType;
            return View(doc);
        }

        [AjaxOnly]
        public ActionResult Custom9DocumentCreateView(string refNo)
        {
            ViewBag.RefNo = refNo;
            //ExpPaymentTrans collection 모델을 빌려서 사용할것, 
            var adPA = _custom9DocDB.GetDT_EA_PAYMENTTRANS(refNo, "DTIR");

            List<ExpPaymentTrans> epts = new List<ExpPaymentTrans>();
            foreach (var item in adPA) {
                ExpPaymentTrans ept = new ExpPaymentTrans {
                    ID = item.TRANSRECID,
                    ReqID = item.TRANSRECID,
                    TransDateD = Convert.ToDateTime(item.TRANSDATE),
                    Vendorname = item.VENDORNAME,
                    Amountcur = item.AMOUNTCUR,
                    Currencycode = item.CURRENCYCODE,
                    Exchrate = item.EXCHRATE,
                    Amountmst = item.AMOUNTMST,
                    Paymenttype = item.PAYMENTTYPE,
                    Paymentaccount = item.PAYMENTACCOUNT,
                    Requestkey = item.REQUESTKEY,
                    Transrecid = item.TRANSRECID
                };
                epts.Add(ept);
            }


            return View(epts);
        }

        [AjaxOnly]
        public ActionResult Custom9CreateDetailList(string refNo, long id)
        {
            //ExpPaymentDetail collection 모델을 빌려서 사용할것
            ViewBag.RefNo = refNo;
            //ExpPaymentTrans collection 모델을 빌려서 사용할것, 
            var adPA = _custom9DocDB.GetDT_EA_PAYMENTDETAIL(refNo, id);

            List<ExpPaymentDetail> epts = new List<ExpPaymentDetail>();
            foreach (var item in adPA)
            {
                ExpPaymentDetail ept = new ExpPaymentDetail
                {
                    ID = item.TRANSRECID,
                    DetailID = item.TRANSRECID,
                    InDate = Convert.ToDateTime(item.TRANSDATE),
                    Vendorname = item.VENDORNAME,
                    Amountcur = item.AMOUNTCUR,
                    Currencycode = item.CURRENCYCODE,
                    Exchrate = item.EXCHRATE,
                    Amountmst = item.AMOUNTMST,
                    Requestkey = item.REQUESTKEY,
                    Transrecid = item.TRANSRECID,
                    Detailrecid = item.DETAILRECID,
                    Invoice = item.INVOICE,
                    Description = item.DESCRIPTION,
                    RefDocumentNo = item.EADOCNO //2022-05-27 : 지급기안서 지출관련문서 참조키
                };
                epts.Add(ept);
            }


            return View(epts);
        }

        #endregion

        #region 10:선급금정산서/CashAdv.Settlement
        [AjaxOnly]
        public ActionResult Custom10DocumentManager(long docID)
        {
            //10:선급금정산 : 해당직원코드를 이용하여 Temp 테이블에 저장하고, 작성 들어올때 리플레쉬 시키고, 
            //ExpTempAccount의 레코드가 존재하지 않으면 문서별(테이블별)로 신규 레코드를 자동 추가한다.
            List<int> tempTypes = new List<int>
            {
                9
            };
            _generalDB.ExpTempAccount(_accountID, tempTypes);
            ViewBag.DocID = docID;
            if (docID != 0)
            {
                //accountID, customType, tempType, docID
                _customApprovalDB.ResetTempTable(_accountID, 10, 9, docID);
                var prepaymentIDs = _prepaymentDB.GetExpPrepaymentIDsByDocCode(docID);
                ViewBag.PrepaymentIDs = prepaymentIDs;
            }

            return View();
        }

        [AjaxOnly]
        public ActionResult Custom10List(long?[] selectList, long?[] selectedList)
        {
            List<long> prePaymentIDs = new List<long>();
            if (selectList != null && selectList.Length > 0) {
                for (var i = 0; i < selectList.Length; i++) {
                    if (selectList[i] != null) {
                        var id = (long)selectList[i];
                        var chk = prePaymentIDs.Where(m => m == id).Any();
                        if (!chk)
                        {
                            prePaymentIDs.Add(id);
                        }
                    }
                    
                }
            }

            if (selectedList != null && selectedList.Length > 0)
            {
                for (var i = 0; i < selectedList.Length; i++)
                {
                    if (selectedList[i] != null) {
                        var id = (long)selectedList[i];
                        var chk = prePaymentIDs.Where(m => m == id).Any();
                        if (!chk)
                        {
                            prePaymentIDs.Add(id);
                        }
                    }
                }
            }

            var list = _prepaymentDB.GetExpPrePaymentsByCodes(prePaymentIDs);

            var bankInfo = "";
            if (list.Count() > 0) {
                var firstRec = list.FirstOrDefault();
                bankInfo = firstRec.BankName + " "+ firstRec.BankAccount;
            }
            ViewBag.BankInfo = bankInfo;

            return View(list);
        }

        [AjaxOnly]
        public ActionResult Custom10SubList()
        {
            var list = _prepaymentDB.GetExpAdjustmentTempALL(_accountID);
            var curList = _generalDB.GetExpCurrencyAll();
            ViewBag.CurList = curList;
            ViewBag.PLSettings = _generalDB.GetPLAccountSettings();   // 2026-12-09 표준적요별 손익계정여부 지정값
            ViewBag.PLPopups = _generalDB.GetPLPopupStandRemarks();   // 2026-12-09 손익범주 선택안내 팝업 적요

            return View(list);
        }

        /// <summary>2026-12-09 손익범주 변경 (1 영업 / 2 투자 / 3 재무, 빈값 = 미선택)</summary>
        [AjaxOnly]
        [HttpPost]
        public void Custom10DocChangePLCategory(long tempID, int? plCategory)
        {
            _prepaymentDB.Custom10DocChangePLCategoryTemp(tempID, plCategory, _accountID);
        }

        [AjaxOnly]
        public void Custom10AddAdjustmentTemp(int corpID)
        {
            //TempType 9:선급금정산
            _prepaymentDB.AddAdjustmentTemp(corpID, _accountID, 9);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom10DocChangeCorporation()
        {
            _prepaymentDB.Custom10DocChangeCorporation(_accountID);
        }
        

        [AjaxOnly]
        [HttpPost]
        public void Custom10DocDeleteAdjustmentTemp(long tempID) {
            _prepaymentDB.DeleteAdjustmentTemp(tempID);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom10DocChangeMemo(long tempID, string memo)
        {
            _prepaymentDB.Custom10DocChangeMemoTemp(tempID, memo);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom10DocChangeCurrency(long tempID, int currencyID) {
            _prepaymentDB.Custom10DocChangeCurrency(tempID, currencyID);
        }

        

        [AjaxOnly]
        [HttpPost]
        public void Custom10DocChangeAppDate(long tempID, DateTime appDate)
        {
            _prepaymentDB.Custom10DocChangeAppDate(tempID, appDate);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom10DocChangeAccountingDate(long tempID, DateTime accountingDate)
        {
            _prepaymentDB.Custom10DocChangeAccountingDate(tempID, accountingDate);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom10DocChangeAmount(string flag, long tempID, decimal amo)
        {
            //일반-법인/출장 공용 매서드
            _prepaymentDB.Custom10DocChangeAmountTemp(flag, tempID, amo);
        }


        [AjaxOnly]
        public ActionResult Custom10DocumentView(long docID)
        {
            var doc = _approvalDB.GetApprovalDocumentByCode(docID);
            return View(doc);
        }


        #endregion

        #region 20:교육,출장신청서/CashAdv.Request
        [AjaxOnly]
        public ActionResult Custom20DocumentManager(long docID)
        {
            _prepaymentDB.DeleteExpTrafficTemp(_accountID);
            //7:선급금신청서 : 해당직원코드를 이용하여 Temp 테이블에 저장하고, 작성 들어올때 리플레쉬 시키고, 
            //ExpTempAccount의 레코드가 존재하지 않으면 문서별(테이블별)로 신규 레코드를 자동 추가한다.
            List<int> tempTypes = new List<int>
            {
                20
            };
            _generalDB.ExpTempAccount(_accountID, tempTypes);
            ViewBag.DocID = docID;
            if (docID != 0)
            {
                //accountID, customType, tempType, docID
                _customApprovalDB.ResetTempTable(_accountID, 20, 20, docID);
            }
            var eebts = _prepaymentDB.GetExpTrafficAmtTempAll(_accountID);
            return View(eebts);
        }

        [AjaxOnly]
        public ActionResult Custom20List()
        {
            var eebts = _prepaymentDB.GetExpTrafficTempAll(_accountID);
            return View(eebts);
        }

        [AjaxOnly]
        public ActionResult Custom20SubList()
        {
            var eebts = _prepaymentDB.GetExpTrafficAmtTempAll(_accountID);
            return View(eebts);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom20DocChangeCorporation()
        {
            _prepaymentDB.Custom7DocChangeCorporation(_accountID);
        }
        
        [AjaxOnly]
        [HttpPost]
        public void Custom20DocChangeTrafficType(long tempID, string trafficType)
        {
            
            _prepaymentDB.ExpTrafficAmtTempChangeTrafficType(tempID, trafficType);
        }
        [AjaxOnly]
        [HttpPost]
        public void Custom20DocChangeTrafficGbn(long tempID, string trafficGbn)
        {

            _prepaymentDB.ExpTrafficAmtTempChangeTrafficGbn(tempID, trafficGbn);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom20DocChangeAmount(long tempID, decimal amo, string Gbn)
        {
            _prepaymentDB.ExpTrafficAmtTempChangeAmount(tempID, amo, Gbn);
        }        

        [AjaxOnly]
        [HttpPost]
        public void Custom20DocChangeCurrency(long tempID, string currency)
        {
            _prepaymentDB.ExpTrafficAmtTempChangeCurrency(tempID, currency);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom20DocChangeCardYn(long tempID, string cardYn)
        {
            _prepaymentDB.ExpTrafficAmtTempChangeCardYn(tempID, cardYn);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom20DocChangePreAmtYn(long tempID, string PreAmtYn)
        {
            _prepaymentDB.ExpTrafficAmtTempChangePreAmtYn(tempID, PreAmtYn);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom20DocChangePreAmt(long tempID, decimal PreAmt)
        {
            _prepaymentDB.ExpTrafficAmtTempChangePreAmt(tempID, PreAmt);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom20DocChangeRemark(long tempID, string Remark)
        {
            _prepaymentDB.ExpTrafficAmtTempChangeRemark(tempID, Remark);
        }

        [AjaxOnly]
        public ActionResult TrafficAccount(long tempID)
        {
            var eebts = _prepaymentDB.GetExpTrafficEmpTemp(tempID);
            return View(eebts);
        }

        [AjaxOnly]
        public ActionResult TrafficAccountView(long ETrafficID)
        {
            var eebts = _prepaymentDB.GetExpTrafficEmp(ETrafficID);
            return View(eebts);
        }

        [AjaxOnly]
        [HttpPost]
        public void  Custom20DeleteEmp(long tempID)
        {
             _prepaymentDB.DeleteExpTrafficEmpTemp(tempID);
            
        }
        


       [AjaxOnly]
        [HttpPost]
        public void Custom20DocChangeRequestReason(long tempID, string requestReason)
        {
            _prepaymentDB.ExpPrepaymentTempChangeRequestReason(tempID, requestReason);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom20DocChangeMemo(long tempID, string memo)
        {
            _prepaymentDB.ExpPrepaymentTempChangeMemo(tempID, memo);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom20DocChangePayType(long tempID, bool payType)
        {
            _prepaymentDB.Custom7DocChangePayType(tempID, payType);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom20DocChangeStartDate(long tempID, string startDate)
        {
            _prepaymentDB.Custom20DocChangeStartDate(tempID, startDate);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom20DocChangeEndDate(long tempID, string endDate)
        {
            _prepaymentDB.Custom20DocChangeEndDate(tempID, endDate);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom20DocChangeStartPlace(long tempID, string startPlace)
        {
            _prepaymentDB.ExpTrafficTempChangeStartPlace(tempID, startPlace);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom20DocChangeDestination(long tempID, string destination)
        {
            _prepaymentDB.ExpTrafficTempChangeDestination(tempID, destination);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom20DocChangeMethod(long tempID, string method)
        {
            _prepaymentDB.ExpTrafficTempChangeMethod(tempID, method);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom20DocChangeFlightNumber(long tempID, string flightNumber)
        {
            _prepaymentDB.ExpTrafficTempChangeFlightNumber(tempID, flightNumber);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom20DocChangePersonCnt(long tempID, int personCnt)
        {
            _prepaymentDB.ExpTrafficTempChangePersonCnt(tempID, personCnt);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom20DocChangePurpose(long tempID, string purpose)
        {
            _prepaymentDB.ExpTrafficTempChangePurpose(tempID, purpose);
        }
        [AjaxOnly]
        [HttpPost]
        public void Custom20DocChangeMile(long tempID, decimal mile)
        {
            _prepaymentDB.ExpTrafficTempChangeMile(tempID, mile);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom20DocChangeDueDate(long tempID, DateTime? dueDate)
        {
            _prepaymentDB.Custom7DocChangeDueDate(tempID, dueDate);
        }

        [AjaxOnly]
        [HttpPost]
        public void Custom20DocDeleteExpPrepaymentTemp(long tempID)
        {
            _prepaymentDB.DeleteExpTrafficTemp(tempID);
        }

        [AjaxOnly]
        public void Custom20AddExpPrepaymentTemp(int corpID)
        {
            _prepaymentDB.AddExpTrifficTemp(corpID, _accountID);
        }

        [AjaxOnly]
        public ActionResult Custom20DocumentView(long docID)
        {
            var doc = _approvalDB.GetApprovalDocumentByCode(docID);
            return View(doc);
        }
        #endregion

    }
}