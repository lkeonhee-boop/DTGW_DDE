using NGI.Core.WebInterfaces;
using NGI.Mobile.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NGI.Mobile.Controllers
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

        public ApprovalCustomController(IExpGeneral generalDB, IExpPurchase purchaseDB, ICustomApproval customApprovalDB, IExpAccount expAccountDB, IApproval approvalDB, IAccount accountDB, IExpVendor vendorDB, ITaxBill taxBillDB, IExpTaxBill expTaxBillDB, IExpPrepayment prepaymentDB, IExpSeparation separateDB, IExpPayment paymentDB)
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

            _approvalDB = approvalDB;
            _accountDB = accountDB;
        }

        #region 1:지출결의서(일반, 법인카드)/Exp.(General, CorpCard)
        [AjaxOnly]
        public ActionResult Custom1DocumentView(long docID)
        {
            var doc = _approvalDB.GetApprovalDocumentByCode(docID);
            return View(doc);
        }

        #endregion

        #region 2:지출결의서(교육,출장)/Exp.(Training,BizTrip)
        [AjaxOnly]
        public ActionResult Custom2DocumentView(long docID)
        {
            var doc = _approvalDB.GetApprovalDocumentByCode(docID);
            return View(doc);
        }

        #endregion

        #region 3:기안서(구매)/Req. for Purch.
        [AjaxOnly]
        public ActionResult Custom3DocumentView(long docID)
        {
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
        public ActionResult Custom5DocumentView(long docID)
        {
            var doc = _approvalDB.GetApprovalDocumentByCode(docID);
            return View(doc);
        }
        #endregion

        #region 6:지출결의서E-Tax(임직원)/Exp.E-Tax(Employee)
        [AjaxOnly]
        public ActionResult Custom6DocumentView(long docID)
        {
            var doc = _approvalDB.GetApprovalDocumentByCode(docID);
            return View(doc);
        }
        #endregion

        #region 7:선급금신청서/CashAdv.Request
        [AjaxOnly]
        public ActionResult Custom7DocumentView(long docID)
        {
            var doc = _approvalDB.GetApprovalDocumentByCode(docID);
            return View(doc);
        }
        #endregion

        #region 8:기타전표/General Journal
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
        #endregion

        #region 10:선급금정산서/CashAdv.Settlement
        [AjaxOnly]
        public ActionResult Custom10DocumentView(long docID)
        {
            var doc = _approvalDB.GetApprovalDocumentByCode(docID);
            return View(doc);
        }
        #endregion

        [AjaxOnly]
        public ActionResult Custom20DocumentView(long docID)
        {
            var doc = _approvalDB.GetApprovalDocumentByCode(docID);
            return View(doc);
        }
        [AjaxOnly]
        public ActionResult TrafficAccountView(long ETrafficID)
        {
            var eebts = _prepaymentDB.GetExpTrafficEmp(ETrafficID);
            return View(eebts);
        }

    }
}