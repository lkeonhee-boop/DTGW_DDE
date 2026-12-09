using NGI.Core.Models;
using NGI.Core.ViewModels;
using NGI.Core.WebInterfaces;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.WebRepositories
{
    public class CustomApprovalRepo : ICustomApproval
    {
        protected GroupwareEntities _db;
        protected AXDBEntities _db2;
        /// <summary>2026-12-07 상신 시 저장할 손익범주 (손익계정 라인: 선택값/기본 영업, 팝업 적요: 선택값, 그 외: 없음)</summary>
        private static int? SubmitPLCategory(IDictionary<int, bool> plSettings, ICollection<int> plPopupIDs, int standRemarkID, int? selected)
        {
            return ExpPLCategoryRule.Effective(ExpReviewRepo.IsPLStandRemark(plSettings, standRemarkID), plPopupIDs.Contains(standRemarkID), selected);
        }

        public CustomApprovalRepo(GroupwareEntities db, AXDBEntities db2)
        {
            _db = db;
            _db2 = db2;
        }
        //삭제시 연동정보 있는경우만 롤백
        public void RollBackRelationData(long docID) {
            //연동된 데이터를 체크해서 롤백해주는 메서드 <<<< 결재문서 삭제전 체크
            var doc = _db.ApprovalDocument.Find(docID);
            var customType = doc.ApprovalDocumentType.CustomType;
            if (customType != 0) {
                switch (customType) {
                    case 1://1:지출결의서(일반, 법인카드)/Exp.(General, CorpCard)
                    case 2://2::지출결의서(교육,출장)/Exp.(Training,BizTrip)
                        var egcsOri = _db.ExpGeneralCard.Where(m => m.ApprovalDocumentID == docID).ToList();

                        if (egcsOri.Count() > 0)
                        {
                            //카드의 상태값을 변경상태 ApvStatus 10: 미작성 20: 진행중 30: 완료 40: 개인납부 50: 상계처리
                            foreach (var egc in egcsOri)
                            {
                                var cardExp = _db.ExpCardApvList.Find(egc.ExpCardApvListID);
                                cardExp.ApvStatus = 10;
                                _db.Entry(cardExp).State = EntityState.Modified;
                            }
                            _db.SaveChanges();
                        }
                        break;
                    case 5://5:지출결의서E-Tax(거래처)/Exp.E-Tax(Vendor)
                        var etbs = _db.ExpTaxBill.Where(m => m.ApprovalDocumentID == docID).ToList();

                        if (etbs.Count() > 0)
                        {
                            //세금계산서의 상태값을 변경상태 ApvStatus 10: 미작성 20: 진행중 30: 완료 40: 개인납부 50: 상계처리
                            foreach (var item in etbs)
                            {
                                var tax = _db.ExpTaxList.Find(item.ExpTaxListID);
                                tax.TaxStatus = 10;
                                _db.Entry(tax).State = EntityState.Modified;
                            }
                            _db.SaveChanges();
                        }
                        break;
                    case 6://6:지출결의서E-Tax(임직원)/Exp.E-Tax(Employee)
                        var eebs = _db.ExpETaxBill.Where(m => m.ApprovalDocumentID == docID).ToList();

                        if (eebs.Count() > 0)
                        {
                            //세금계산서의 상태값을 변경상태 ApvStatus 10: 미작성 20: 진행중 30: 완료 40: 개인납부 50: 상계처리
                            foreach (var item in eebs)
                            {
                                var tax = _db.ExpTaxList.Find(item.ExpTaxListID);
                                tax.TaxStatus = 10;
                                _db.Entry(tax).State = EntityState.Modified;
                            }
                            _db.SaveChanges();
                        }
                        break;
                }
            }

        }
        //최초 문서들 초기화
        public void ResetAllTempTable(int accountID) {
            //TempType
            //0-1:경비 (일반/법인)/(출장) 기안서
            //2 구매신청 기안서
            //3 구매처 등록


            //0-1:지출결의서(일반, 법인카드)/Exp.(General, CorpCard), 지출결의서(교육,출장)/Exp.(Training,BizTrip)
            var egcts = _db.ExpGeneralCardTemp.Where(m => m.ExpTempAccount.AccountID == accountID).OrderBy(m => m.ID).ToList();
            if (egcts.Count() > 0)
            {
                _db.ExpGeneralCardTemp.RemoveRange(egcts);
                _db.SaveChanges();

            }

            var egts = _db.ExpGeneralTemp.Where(m => m.ExpTempAccount.AccountID == accountID).OrderBy(m => m.ID).ToList();
            if (egts.Count() > 0)
            {
                _db.ExpGeneralTemp.RemoveRange(egts);
                _db.SaveChanges();
            }

            //2 기안서(구매)/Req. for Purch.
            var eprts = _db.ExpPurchaseRequestTemp.Where(m => m.ExpTempAccount.AccountID == accountID && m.ExpTempAccount.TempType == 2).OrderBy(m => m.ID).ToList();
            if (eprts.Count() > 0)
            {
                _db.ExpPurchaseRequestTemp.RemoveRange(eprts);
                _db.SaveChanges();
            }

            //3 구매처등록/Vendor Register
            var evt = _db.ExpVendorTemp.Where(m => m.ExpTempAccount.AccountID == accountID && m.ExpTempAccount.TempType == 3).OrderBy(m => m.ID).ToList();
            if (evt.Count() > 0)
            {
                _db.ExpVendorTemp.RemoveRange(evt);
                _db.SaveChanges();
            }

            //4: 지출결의서E-Tax(거래처)/Exp.E-Tax(Vendor)
            var ectbts = _db.ExpCustomerTaxBillTemp.Where(m => m.ExpTempAccount.AccountID == accountID).OrderBy(m => m.ID).ToList();
            if (ectbts.Count() > 0)
            {
                _db.ExpCustomerTaxBillTemp.RemoveRange(ectbts);
                _db.SaveChanges();

            }

            var etbts = _db.ExpTaxBillTemp.Where(m => m.ExpTempAccount.AccountID == accountID).OrderBy(m => m.ID).ToList();
            if (etbts.Count() > 0)
            {
                _db.ExpTaxBillTemp.RemoveRange(etbts);
                _db.SaveChanges();
            }

            //지출결의서E-Tax(임직원)/Exp.E-Tax(Employee)
            var eebts = _db.ExpETaxBillTemp.Where(m => m.ExpTempAccount.AccountID == accountID).OrderBy(m => m.ID).ToList();
            if (eebts.Count() > 0)
            {
                _db.ExpETaxBillTemp.RemoveRange(eebts);
                _db.SaveChanges();
            }

            //선급금신청서/CashAdv.Request
            var epts = _db.ExpPrepaymentTemp.Where(m => m.ExpTempAccount.AccountID == accountID).OrderBy(m => m.ID).ToList();
            if (epts.Count() > 0)
            {
                _db.ExpPrepaymentTemp.RemoveRange(epts);
                _db.SaveChanges();
            }

            //기타전표/General Journal
            var eshts = _db.ExpSeparateHeadTemp.Where(m => m.ExpTempAccount.AccountID == accountID).OrderBy(m => m.ID).ToList();
            if (eshts.Count() > 0)
            {
                _db.ExpSeparateHeadTemp.RemoveRange(eshts);
                _db.SaveChanges();
            }

            var esfpts = _db.ExpSeparateFinancialPositionTemp.Where(m => m.ExpTempAccount.AccountID == accountID).OrderBy(m => m.ID).ToList();
            if (esfpts.Count() > 0)
            {
                _db.ExpSeparateFinancialPositionTemp.RemoveRange(esfpts);
                _db.SaveChanges();
            }

            //선급금정산서/CashAdv.Settlement
            var eats = _db.ExpAdjustmentTemp.Where(m => m.ExpTempAccount.AccountID == accountID).OrderBy(m => m.ID).ToList();
            if (eats.Count() > 0)
            {
                _db.ExpAdjustmentTemp.RemoveRange(eats);
                _db.SaveChanges();
            }
        }

        //Temp => Fact Table로 데이터 이동
        public void SaveCustomDocument(int accountID, int customType, long adID, ApprovalCustomVM vm) {
            var docChk = _db.ApprovalDocument.Find(adID);
            bool IsTemp = docChk.IsSaveTemporary;
            switch (customType) {
                case 1://1:지출결의서(일반, 법인카드)/Exp.(General, CorpCard)
                case 2://2:지출결의서(교육,출장)/Exp.(Training,BizTrip)

                    //수정에서도 사용할 수 있도록 기존 문서의 레코드 초기화(초기화시 연동데이터 롤백)

                    var egsOri = _db.ExpGeneral.Where(m => m.ApprovalDocumentID == adID).ToList();
                    if (egsOri.Count() > 0)
                    {
                        _db.ExpGeneral.RemoveRange(egsOri);
                        _db.SaveChanges();
                    }

                    var egcsOri = _db.ExpGeneralCard.Where(m => m.ApprovalDocumentID == adID).ToList();
                    
                    if (egcsOri.Count() > 0)
                    {
                        //카드의 상태값을 변경상태 ApvStatus 10: 미작성 20: 진행중 30: 완료 40: 개인납부 50: 상계처리
                        foreach (var egc in egcsOri) {
                            var cardExp = _db.ExpCardApvList.Find(egc.ExpCardApvListID);
                            cardExp.ApvStatus = 10;
                            _db.Entry(cardExp).State = EntityState.Modified;
                        }

                        _db.ExpGeneralCard.RemoveRange(egcsOri);
                        _db.SaveChanges();
                    }

                    int tempType = 0;
                    if (customType == 2) {
                        tempType = 1;
                    }
                    var egcts = _db.ExpGeneralCardTemp.Where(m => m.ExpTempAccount.AccountID == accountID && m.ExpTempAccount.TempType == tempType).OrderBy(m => m.ID).ToList();
                    var egts = _db.ExpGeneralTemp.Where(m => m.ExpTempAccount.AccountID == accountID && m.ExpTempAccount.TempType == tempType).OrderBy(m => m.ID).ToList();
                    // 2026-12-04 손익범주: 지출결의서(일반, 법인카드)만 저장 (손익계정 라인: 선택값/기본 영업, 그 외: 없음)
                    var plPopupIDs = customType == 1
                        ? _db.ExpStandRemarkPLPopup.Where(m => m.UsePopup).Select(m => m.ExpStandRemarkID).ToList()
                        : new List<int>();
                    var plSettings = customType == 1 ? ExpReviewRepo.GetPLAccountSettings(_db) : new Dictionary<int, bool>();

                    foreach (var egct in egcts) {
                        //카드의 상태값을 변경상태 ApvStatus 10: 미작성 20: 진행중 30: 완료 40: 개인납부 50: 상계처리
                        var cardExp = _db.ExpCardApvList.Find(egct.ExpCardApvListID);
                        if (cardExp.ApvStatus == 10 ) {
                            //동시에 선택해서 이미 카드의 상태값이 변한경우에는 아래 로직을 수행하면 안됨
                            if (IsTemp)
                            {
                                cardExp.ApvStatus = 60;
                            }
                            else
                            {
                                cardExp.ApvStatus = 20;
                            }
                            _db.Entry(cardExp).State = EntityState.Modified;

                            ExpGeneralCard egc = new ExpGeneralCard
                            {
                                ApprovalDocumentID = adID,
                                ExpInputType = egct.ExpInputType,
                                ExpCardApvListID = egct.ExpCardApvListID,
                                SupplyAmt = egct.SupplyAmt,
                                Vat = egct.Vat,
                                TotalAmt = egct.TotalAmt,
                                AccountingDate = egct.AccountingDate,
                                DueDate = egct.DueDate
                            };

                            _db.ExpGeneralCard.Add(egc);
                            _db.SaveChanges();

                            var egcdts = egct.ExpGeneralCardDetailTemp.OrderBy(m => m.ID).ToList();
                            foreach (var egcdt in egcdts)
                            {
                                int? cardPLCategory = null;
                                if (customType == 1)
                                {
                                    var cardExpAccount = _db.ExpAccount.Find(egcdt.ExpAccountID);
                                    cardPLCategory = ExpPLCategoryRule.Effective(ExpReviewRepo.IsPLStandRemark(plSettings, egcdt.ExpStandRemarkID),
                                                                                 plPopupIDs.Contains(egcdt.ExpStandRemarkID), egcdt.PLCategory);
                                }

                                ExpGeneralCardDetail egcd = new ExpGeneralCardDetail
                                {
                                    PLCategory = cardPLCategory,
                                    GeneralCardID = egc.ID,
                                    UserID = egcdt.UserID,
                                    ExpStandRemarkID = egcdt.ExpStandRemarkID,
                                    ExpAccountID = egcdt.ExpAccountID,
                                    ExpRemark = egcdt.ExpRemark,
                                    SupplyAmt = egcdt.SupplyAmt,
                                    Vat = egcdt.Vat,
                                    TotalAmt = egcdt.TotalAmt,
                                    ExpCostCenterID = egcdt.ExpCostCenterID
                                };
                                _db.ExpGeneralCardDetail.Add(egcd);
                            }
                            _db.SaveChanges();
                        }
                        
                    }

                    foreach (var egt in egts) {
                        int? plCategory = null;
                        if (customType == 1)
                        {
                            var expAccount = _db.ExpAccount.Find(egt.ExpAccountID);
                            plCategory = ExpPLCategoryRule.Effective(ExpReviewRepo.IsPLStandRemark(plSettings, egt.ExpStandRemarkID),
                                                                     plPopupIDs.Contains(egt.ExpStandRemarkID), egt.PLCategory);
                        }

                        ExpGeneral eg = new ExpGeneral
                        {
                            PLCategory = plCategory,
                            ApprovalDocumentID = adID,
                            UserID = egt.UserID,
                            ExpStandRemarkID = egt.ExpStandRemarkID,
                            ExpAccountID = egt.ExpAccountID,
                            ExpRemark = egt.ExpRemark,
                            ExpCustomerID = egt.ExpCustomerID,
                            ExpDate = egt.ExpDate,
                            ExpCurrencyID = egt.ExpCurrencyID,
                            ExchangeRate = egt.ExchangeRate,
                            ExchangeAmt = egt.ExchangeAmt,
                            SupplyAmt = egt.SupplyAmt,
                            Vat = egt.Vat,
                            TotalAmt = egt.TotalAmt,
                            AppDate = egt.AppDate,
                            ExpCostCenterID = egt.ExpCostCenterID,
                            BankName = egt.BankName,
                            BankAccount = egt.BankAccount,
                            AccountingDate = egt.AccountingDate,
                            DueDate = egt.DueDate
                        };
                        _db.ExpGeneral.Add(eg);
                    }
                    _db.SaveChanges();

                    //값 초기화
                    _db.ExpGeneralCardTemp.RemoveRange(egcts);
                    _db.ExpGeneralTemp.RemoveRange(egts);
                    _db.SaveChanges();

                    if (customType == 2){
                        //경비 출장 기안서 인 경우 => 추가 테이블 구성 ExpTripPurpose
                        var etpOri = _db.ExpTripPurpose.Where(m => m.ApprovalDocumentID == adID).ToList();
                        if (etpOri.Count() > 0) {
                            _db.ExpTripPurpose.RemoveRange(etpOri);
                        }

                        ExpTripPurpose etp = new ExpTripPurpose
                        {
                            ApprovalDocumentID = adID,
                            Purpose = vm.Custom2Purpose,
                            StartDate = vm.Custom2StartDate,
                            EndDate = vm.Custom2EndDate
                        };

                        _db.ExpTripPurpose.Add(etp);
                        _db.SaveChanges();
                    }

                    break;
                case 3://3:기안서(구매)/Req. for Purch.
                    //수정에서도 사용할 수 있도록 기존 문서의 레코드 초기화
                    var eprcOri = _db.ExpPurchaseRequestCondition.Where(m => m.ApprovalDocumentID == adID).ToList();
                    if (eprcOri.Count() > 0) {
                        _db.ExpPurchaseRequestCondition.RemoveRange(eprcOri);
                        _db.SaveChanges();
                    }
                    
                    ExpPurchaseRequestCondition eprc = new ExpPurchaseRequestCondition
                    {
                        ApprovalDocumentID = adID,
                        IncludeVat = vm.IncludeVat,
                        ExpCurrencyID = vm.ExpCurrencyID
                    };

                    _db.ExpPurchaseRequestCondition.Add(eprc);
                    _db.SaveChanges();

                    //수정에서도 사용할 수 있도록 기존 문서의 레코드 초기화
                    var eprs = _db.ExpPurchaseRequest.Where(m => m.ApprovalDocumentID == adID).ToList();
                    if (eprs.Count() > 0) {
                        _db.ExpPurchaseRequest.RemoveRange(eprs);
                    }

                    var eprts = _db.ExpPurchaseRequestTemp.Where(m => m.ExpTempAccount.AccountID == accountID && m.ExpTempAccount.TempType == 2).OrderBy(m => m.ID).ToList();
                    foreach (var item in eprts) {
                        ExpPurchaseRequest epr = new ExpPurchaseRequest
                        {
                            ApprovalDocumentID = adID,
                            Name = item.Name,
                            Quantity = item.Quantity,
                            UnitID = item.UnitID,
                            UnitAmo = item.UnitAmo,
                            TotalAmo = item.TotalAmo
                        };
                        _db.ExpPurchaseRequest.Add(epr);
                        _db.SaveChanges();
                    }
                    //값 초기화
                    _db.ExpPurchaseRequestTemp.RemoveRange(eprts);
                    _db.SaveChanges();
                    break;
                case 4://4:구매처등록/Vendor Register
                    //수정에서도 사용할 수 있도록 기존 문서의 레코드 초기화
                    var evs = _db.ExpVendor.Where(m => m.ApprovalDocumentID == adID).ToList();
                    if (evs.Count() > 0)
                    {
                        _db.ExpVendor.RemoveRange(evs);
                    }

                    var evt = _db.ExpVendorTemp.Where(m => m.ExpTempAccount.AccountID == accountID && m.ExpTempAccount.TempType == 3).FirstOrDefault();
                    ExpVendor ev = new ExpVendor
                    {
                        ApprovalDocumentID = adID,
                        InputText = evt.InputText,
                        InputType = evt.InputType,
                        VendGroupID = evt.VendGroupID,
                        DomesticCheck = evt.DomesticCheck,
                        VendorName = evt.VendorName,
                        RepresentName = evt.RepresentName,
                        BizReqno = evt.BizReqno,
                        PhoneNo = evt.PhoneNo,
                        FaxNo = evt.FaxNo,
                        AddressText = evt.AddressText,
                        MobileNo = evt.MobileNo,
                        Email = evt.Email,
                        CurrencyID = evt.CurrencyID,
                        CustomerID = evt.CustomerID,
                        IsCheckVATNum = evt.IsCheckVATNum,
                        IsHold = evt.IsHold,
                        BankCurrencyID = evt.BankCurrencyID,
                        BankgroupID = evt.BankgroupID,
                        //AccountNum = NGI.Common.Helpers.Encrypts.EncryptByAES256(evt.AccountNum),
                        AccountNum = evt.AccountNum,
                        SwiftNo = evt.SwiftNo,
                        BankIban = evt.BankIban,
                        BankAccountOwner = evt.BankAccountOwner,
                        BankAddress = evt.BankAddress,
                        ZipCode = evt.ZipCode,
                        RetailGroupID = evt.RetailGroupID
                    };
                    _db.ExpVendor.Add(ev);
                    _db.SaveChanges();
                    //값 초기화
                    _db.ExpVendorTemp.Remove(evt);
                    _db.SaveChanges();
                    break;
                case 5://5:지출결의서E-Tax(거래처)/Exp.E-Tax(Vendor)
                    //수정에서도 사용할 수 있도록 기존 문서의 레코드 초기화(초기화시 연동데이터 롤백)
                    var etbOri = _db.ExpTaxBill.Where(m => m.ApprovalDocumentID == adID).ToList();
                    if (etbOri.Count() > 0)
                    {
                        //카드의 상태값을 변경상태 taxStatus 10: 미작성 20: 진행중 30: 완료 40: 개인납부 50: 상계처리
                        foreach (var etb in etbOri)
                        {
                            var tax = _db.ExpTaxList.Find(etb.ExpTaxListID);
                            tax.TaxStatus = 10;
                            _db.Entry(tax).State = EntityState.Modified;
                        }

                        _db.ExpTaxBill.RemoveRange(etbOri);
                        _db.SaveChanges();
                    }

                    var ectbOri = _db.ExpCustomerTaxBill.Where(m => m.ApprovalDocumentID == adID).ToList();
                    if (ectbOri.Count() > 0)
                    {
                        _db.ExpCustomerTaxBill.RemoveRange(ectbOri);
                        _db.SaveChanges();
                    }

                    var ectbts = _db.ExpCustomerTaxBillTemp.Where(m => m.ExpTempAccount.AccountID == accountID ).OrderBy(m => m.ID).ToList();
                    var etbts = _db.ExpTaxBillTemp.Where(m => m.ExpTempAccount.AccountID == accountID ).OrderBy(m => m.ID).ToList();
                    // 2026-12-07 손익범주
                    var plPopupIDs5 = _db.ExpStandRemarkPLPopup.Where(m => m.UsePopup).Select(m => m.ExpStandRemarkID).ToList();
                    var plSettings5 = ExpReviewRepo.GetPLAccountSettings(_db);

                    foreach (var egt in etbts)
                    {
                        var tax = _db.ExpTaxList.Find(egt.ExpTaxListID);
                        if (tax.TaxStatus == 10)
                        {
                            //동시에 선택해서 이미 세금계산서의 상태값이 변한경우에는 아래 로직을 수행하면 안됨
                            if (IsTemp)
                            {
                                tax.TaxStatus = 60;
                            }
                            else
                            {
                                tax.TaxStatus = 20;
                            }
                            
                          //  tax.TaxStatus = 20;


                            _db.Entry(tax).State = EntityState.Modified;

                            ExpTaxBill etb = new ExpTaxBill
                            {
                                ApprovalDocumentID = adID,
                                PLCategory = SubmitPLCategory(plSettings5, plPopupIDs5, egt.ExpStandRemarkID, egt.PLCategory),
                                ExpTaxListID = egt.ExpTaxListID,
                                ExpStandRemarkID = egt.ExpStandRemarkID,
                                ExpAccountID = egt.ExpAccountID,
                                ExpCustomerID = egt.ExpCustomerID,
                                Memo = egt.Memo,
                                SupplyAmt = egt.SupplyAmt,
                                Vat = egt.Vat,
                                TotalAmt = egt.TotalAmt,
                                ExpCostCenterID = egt.ExpCostCenterID,
                                AccountingDate = egt.AccountingDate,
                                DueDate = egt.DueDate
                            };
                            _db.ExpTaxBill.Add(etb);
                        }   
                    }
                    _db.SaveChanges();

                    foreach (var egt in ectbts)
                    {
                        ExpCustomerTaxBill etb = new ExpCustomerTaxBill
                        {
                            ApprovalDocumentID = adID,
                            PLCategory = SubmitPLCategory(plSettings5, plPopupIDs5, egt.ExpStandRemarkID, egt.PLCategory),
                            ExpStandRemarkID = egt.ExpStandRemarkID,
                            ExpAccountID = egt.ExpAccountID,
                            ExpCustomerID = egt.ExpCustomerID,
                            Memo = egt.Memo,
                            SupplyAmt = egt.SupplyAmt,
                            Vat = egt.Vat,
                            TotalAmt = egt.TotalAmt,
                            ExpSector = egt.ExpSector,
                            PublicationDate = egt.PublicationDate,
                            NTSSendKey = egt.NTSSendKey,
                            ExpCostCenterID = egt.ExpCostCenterID,
                            ExpCurrencyID = egt.ExpCurrencyID,
                            ExchangeRate = egt.ExchangeRate,
                            ExchangeAmt = egt.ExchangeAmt,
                            AccountingDate = egt.AccountingDate,
                            DueDate = egt.DueDate
                        };
                        _db.ExpCustomerTaxBill.Add(etb);
                    }
                    _db.SaveChanges();

                    //값 초기화
                    _db.ExpCustomerTaxBillTemp.RemoveRange(ectbts);
                    _db.ExpTaxBillTemp.RemoveRange(etbts);
                    _db.SaveChanges();

                    break;
                case 6://6:지출결의서E-Tax(임직원)/Exp.E-Tax(Employee)
                    //수정에서도 사용할 수 있도록 기존 문서의 레코드 초기화(초기화시 연동데이터 롤백)
                    var eebOri = _db.ExpETaxBill.Where(m => m.ApprovalDocumentID == adID).ToList();
                    if (eebOri.Count() > 0)
                    {
                        //카드의 상태값을 변경상태 taxStatus 10: 미작성 20: 진행중 30: 완료 40: 개인납부 50: 상계처리
                        foreach (var eeb in eebOri)
                        {
                            var tax = _db.ExpTaxList.Find(eeb.ExpTaxListID);
                            tax.TaxStatus = 10;
                            _db.Entry(tax).State = EntityState.Modified;
                        }

                        _db.ExpETaxBill.RemoveRange(eebOri);
                        _db.SaveChanges();
                    }

                    var eebts = _db.ExpETaxBillTemp.Where(m => m.ExpTempAccount.AccountID == accountID).OrderBy(m => m.ID).ToList();
                    // 2026-12-07 손익범주
                    var plPopupIDs6 = _db.ExpStandRemarkPLPopup.Where(m => m.UsePopup).Select(m => m.ExpStandRemarkID).ToList();
                    var plSettings6 = ExpReviewRepo.GetPLAccountSettings(_db);

                    foreach (var eebt in eebts)
                    {
                        var tax = _db.ExpTaxList.Find(eebt.ExpTaxListID);
                        if (tax.TaxStatus == 10)
                        {
                            //동시에 선택해서 이미 세금계산서의 상태값이 변한경우에는 아래 로직을 수행하면 안됨
                            tax.TaxStatus = 20;
                            _db.Entry(tax).State = EntityState.Modified;

                            ExpETaxBill eeb = new ExpETaxBill
                            {
                                ApprovalDocumentID = adID,
                                PLCategory = SubmitPLCategory(plSettings6, plPopupIDs6, eebt.ExpStandRemarkID, eebt.PLCategory),
                                ExpTaxListID = eebt.ExpTaxListID,
                                ExpStandRemarkID = eebt.ExpStandRemarkID,
                                ExpAccountID = eebt.ExpAccountID,
                                ExpCostCenterID = eebt.ExpCostCenterID,
                                Memo = eebt.Memo,
                                UserID = eebt.UserID,
                                SupplyAmt = eebt.SupplyAmt,
                                Vat = eebt.Vat,
                                TotalAmt = eebt.TotalAmt,
                                BankAccount = eebt.BankAccount,
                                BankName = eebt.BankName,
                                AccountingDate = eebt.AccountingDate,
                                DueDate = eebt.DueDate
                            };
                            _db.ExpETaxBill.Add(eeb);
                        }
                    }
                    _db.SaveChanges();

                    //값 초기화
                    _db.ExpETaxBillTemp.RemoveRange(eebts);
                    _db.SaveChanges();

                    break;
                case 7://7:선급금신청서/CashAdv.Request
                    //수정에서도 사용할 수 있도록 기존 문서의 레코드 초기화(초기화시 연동데이터 롤백)
                    var epsOri = _db.ExpPrepayment.Where(m => m.ApprovalDocumentID == adID).ToList();
                    if (epsOri.Count() > 0)
                    {
                        _db.ExpPrepayment.RemoveRange(epsOri);
                        _db.SaveChanges();
                    }

                    var epts = _db.ExpPrepaymentTemp.Where(m => m.ExpTempAccount.AccountID == accountID).OrderBy(m => m.ID).ToList();
                    // 2026-12-09 손익범주 (작성화면과 같은 기준)
                    var plPopupIDs7 = _db.ExpStandRemarkPLPopup.Where(m => m.UsePopup).Select(m => m.ExpStandRemarkID).ToList();
                    var plSettings7 = ExpReviewRepo.GetPLAccountSettings(_db);

                    foreach (var ept in epts)
                    {
                        ExpPrepayment ep = new ExpPrepayment
                        {
                            PLCategory = SubmitPLCategory(plSettings7, plPopupIDs7, ept.ExpStandRemarkID, ept.PLCategory),
                            ApprovalDocumentID = adID,
                            UserID = ept.UserID,
                            ExpStandRemarkID = ept.ExpStandRemarkID,
                            ExpAccountID = ept.ExpAccountID,
                            ExpCurrencyID = ept.ExpCurrencyID,
                            ExpCostCenterID = ept.ExpCostCenterID,
                            RequestReason = ept.RequestReason,
                            Memo = ept.Memo,
                            Amount = ept.Amount,
                            BankAccount = ept.BankAccount,
                            BankName = ept.BankName,
                            IsCash = ept.IsCash,
                            AccountingDate = ept.AccountingDate,
                            DueDate = ept.DueDate
                        };
                        _db.ExpPrepayment.Add(ep);
                    }
                    _db.SaveChanges();

                    //값 초기화
                    _db.ExpPrepaymentTemp.RemoveRange(epts);
                    _db.SaveChanges();

                    break;
                case 8://8:기타전표/General Journal
                    //수정에서도 사용할 수 있도록 기존 문서의 레코드 초기화(초기화시 연동데이터 롤백)
                    var eshsOri = _db.ExpSeparateHead.Where(m => m.ApprovalDocumentID == adID).ToList();
                    if (eshsOri.Count() > 0)
                    {
                        _db.ExpSeparateHead.RemoveRange(eshsOri);
                        _db.SaveChanges();
                    }

                    var eshts = _db.ExpSeparateHeadTemp.Where(m => m.ExpTempAccount.AccountID == accountID).OrderBy(m => m.ID).ToList();

                    foreach (var esht in eshts)
                    {
                        ExpSeparateHead esh = new ExpSeparateHead
                        {
                            ApprovalDocumentID = adID,
                            SeparationName = esht.SeparationName,
                            SeparateDate = esht.SeparateDate,
                            ExpCurrencyID = esht.ExpCurrencyID,
                            ExchangeRate = esht.ExchangeRate,
                            AccountingDate = esht.AccountingDate
                        };
                        _db.ExpSeparateHead.Add(esh);
                    }
                    _db.SaveChanges();

                    //값 초기화
                    _db.ExpSeparateHeadTemp.RemoveRange(eshts);
                    _db.SaveChanges();

                    var esfpsOri = _db.ExpSeparateFinancialPosition.Where(m => m.ApprovalDocumentID == adID).ToList();
                    if (esfpsOri.Count() > 0)
                    {
                        _db.ExpSeparateFinancialPosition.RemoveRange(esfpsOri);
                        _db.SaveChanges();
                    }

                    var esfpts = _db.ExpSeparateFinancialPositionTemp.Where(m => m.ExpTempAccount.AccountID == accountID).OrderBy(m => m.ID).ToList();

                    foreach (var esfpt in esfpts)
                    {
                        ExpSeparateFinancialPosition esfp = new ExpSeparateFinancialPosition
                        {
                            ApprovalDocumentID = adID,
                            StandRemark = esfpt.StandRemark,
                            Memo = esfpt.Memo,
                            ExpAccountID = esfpt.ExpAccountID,
                            Debere = esfpt.Debere,
                            Credere = esfpt.Credere,
                            KRWAmo = esfpt.KRWAmo,
                            CorporationNecessary = esfpt.CorporationNecessary,
                            CostCenterNecessary = esfpt.CostCenterNecessary,
                            ExpCustomerID = esfpt.ExpCustomerID,
                            ExpCostCenterID = esfpt.ExpCostCenterID,
                            IsType = esfpt.IsType
                        };
                        _db.ExpSeparateFinancialPosition.Add(esfp);
                    }
                    _db.SaveChanges();

                    //값 초기화
                    _db.ExpSeparateFinancialPositionTemp.RemoveRange(esfpts);
                    _db.SaveChanges();


                    break;
                case 9://9:지급기안서/Payment Approval
                    //뷰의 데이터를 Fact 테이블로 구성, VM refNo 참조
                    var dep = _db2.DT_EA_PAYMENTREQ.Where(m => m.REQUESTKEY == vm.refNo.Trim().ToString() && m.DATAAREAID == "DTIR").OrderBy(m => m.REQUESTKEY).FirstOrDefault();
                    if (dep != null) {
                        ExpPaymentReq epre = new ExpPaymentReq
                        {
                            DocumentID = adID,
                            Dataareaid = dep.DATAAREAID,
                            Journalnum = dep.JOURNALNUM,
                            Requestkey = dep.REQUESTKEY,
                            ReqDate = Convert.ToDateTime(dep.REQUESTDATE),
                            Description = dep.DESCRIPTION,
                            Createemployee = dep.CREATEEMPLOYEE,
                            Businessarea = dep.BUSINESSAREA,
                            Eadocno = "",
                            Requestdate = dep.REQUESTDATE,
                            Partition = dep.PARTITION,
                            Recid = dep.RECID,
                            Recversion = dep.RECVERSION,
                            Modifieddatetime = dep.MODIFIEDDATETIME,
                            Modifiedby = dep.MODIFIEDBY,
                            Createddatetime = dep.CREATEDDATETIME,
                            Createdby = dep.CREATEDBY
                        };

                        var list1 = _db2.DT_EA_PAYMENTTRANS.Where(m => m.REQUESTKEY == vm.refNo && m.DATAAREAID == "DTIR" && !string.IsNullOrEmpty(m.VENDORNAME)).OrderBy(m => m.TRANSRECID).ToList();

                        foreach (var item in list1)
                        {
                            ExpPaymentTrans ept = new ExpPaymentTrans
                            {
                                TransDateD = Convert.ToDateTime(item.TRANSDATE),
                                Vendorname = item.VENDORNAME,
                                Amountcur = item.AMOUNTCUR,
                                Currencycode = item.CURRENCYCODE,
                                Exchrate = item.EXCHRATE,
                                Amountmst = item.AMOUNTMST,
                                Paymenttype = item.PAYMENTTYPE,
                                Paymentaccount = item.PAYMENTACCOUNT,
                                Requestkey = item.REQUESTKEY,
                                Transrecid = item.TRANSRECID,
                                Vendoraccount = item.VENDORACCOUNT,
                                Offsetaccounttype = item.OFFSETACCOUNTTYPE,
                                Transdate = item.TRANSDATE,
                                Dataareaid = item.DATAAREAID,
                                Partition = item.PARTITION,
                                Recid = item.RECID,
                                Recversion = item.RECVERSION,
                                Modifieddatetime = item.MODIFIEDDATETIME,
                                Modifiedby = item.MODIFIEDBY,
                                Createddatetime = item.CREATEDDATETIME,
                                Createdtransactionid = item.CREATEDTRANSACTIONID

                            };
                            epre.ExpPaymentTrans.Add(ept);
                            var list2 = _db2.DT_EA_PAYMENTDETAIL.Where(m => m.REQUESTKEY == vm.refNo && m.DATAAREAID == "DTIR" && m.TRANSRECID == item.TRANSRECID && !string.IsNullOrEmpty(m.VENDORNAME)).OrderBy(m => m.TRANSRECID).ToList();
                            foreach (var item2 in list2)
                            {
                                long refDocID = 0;
                                if (!string.IsNullOrEmpty(item2.EADOCNO)) {
                                    var existChk = _db.ApprovalDocument.Where(m => m.DocumentNo == item2.EADOCNO.Trim()).Any();
                                    if (existChk) {
                                        refDocID = _db.ApprovalDocument.Where(m => m.DocumentNo == item2.EADOCNO.Trim()).FirstOrDefault().ID;
                                    }
                                }

                                ExpPaymentDetail eptd = new ExpPaymentDetail
                                {
                                    InDate = Convert.ToDateTime(item2.TRANSDATE),
                                    Vendorname = item2.VENDORNAME,
                                    Amountcur = item2.AMOUNTCUR,
                                    Currencycode = item2.CURRENCYCODE,
                                    Exchrate = item2.EXCHRATE,
                                    Amountmst = item2.AMOUNTMST,
                                    Requestkey = item2.REQUESTKEY,
                                    Transrecid = item2.TRANSRECID,
                                    Detailrecid = item2.DETAILRECID,
                                    Vendtransrecid = item2.VENDTRANSRECID,
                                    Vendoraccount = item2.VENDORACCOUNT,
                                    Transdate = item2.TRANSDATE,
                                    Dataareaid = item2.DATAAREAID,
                                    Partition = item2.PARTITION,
                                    Recid = item2.RECID,
                                    Recversion = item2.RECVERSION,
                                    Modifieddatetime = item2.MODIFIEDDATETIME,
                                    Modifiedby = item2.MODIFIEDBY,
                                    Createddatetime = item2.CREATEDDATETIME,
                                    Createdby = item2.CREATEDBY,
                                    Invoice = item2.INVOICE,
                                    Description = item2.DESCRIPTION,
                                    RefDocumentNo = item2.EADOCNO, //2022-05-27 : 지급기안서 지출관련문서 참조키
                                    RefDocID = refDocID //2022-05-27 : 지급기안서 지출관련문서 참조키
                                };
                                ept.ExpPaymentDetail.Add(eptd);
                            }
                        }

                        _db.ExpPaymentReq.Add(epre);
                        _db.SaveChanges();
                    }
                    break;
                case 10://10:선급금정산서/CashAdv.Settlement
                    var easOri = _db.ExpAdjustment.Where(m => m.ApprovalDocumentID == adID).ToList();
                    if (easOri.Count() > 0)
                    {
                        _db.ExpAdjustment.RemoveRange(easOri);
                        _db.SaveChanges();
                    }

                    var eapsOri = _db.ExpAdjustmentPrepayment.Where(m => m.ApprovalDocumentID == adID).ToList();
                    if (eapsOri.Count() > 0)
                    {
                        _db.ExpAdjustmentPrepayment.RemoveRange(eapsOri);
                        _db.SaveChanges();
                    }

                    var eats = _db.ExpAdjustmentTemp.Where(m => m.ExpTempAccount.AccountID == accountID).OrderBy(m => m.ID).ToList();
                    // 2026-12-09 손익범주 (작성화면과 같은 기준)
                    var plPopupIDs10 = _db.ExpStandRemarkPLPopup.Where(m => m.UsePopup).Select(m => m.ExpStandRemarkID).ToList();
                    var plSettings10 = ExpReviewRepo.GetPLAccountSettings(_db);
                    foreach (var eat in eats)
                    {
                        ExpAdjustment ea = new ExpAdjustment
                        {
                            PLCategory = SubmitPLCategory(plSettings10, plPopupIDs10, eat.ExpStandRemarkID, eat.PLCategory),
                            ApprovalDocumentID = adID,
                            ExpStandRemarkID = eat.ExpStandRemarkID,
                            ExpAccountID = eat.ExpAccountID,
                            ExpMemo = eat.ExpMemo,
                            ExpCustomerID = eat.ExpCustomerID,
                            ExpDate = eat.ExpDate,
                            ExpCurrencyID = eat.ExpCurrencyID,
                            SupplyAmt = eat.SupplyAmt,
                            Vat = eat.Vat,
                            TotalAmt = eat.TotalAmt,
                            ExpCostCenterID = eat.ExpCostCenterID,
                            BankAccount = eat.BankAccount,
                            BankName = eat.BankName,
                            AccountingDate = eat.AccountingDate
                        };


                        _db.ExpAdjustment.Add(ea);
                    }

                    //ExpPrepayment ID 저장
                    var listStr = vm.Custom10PrepaymentIDs;
                    var list = listStr.Split(',');
                    var doc = _db.ApprovalDocument.Find(adID);
                    int status = 0;
                    if (doc.IsSaveTemporary)
                    {
                        status = 1;
                    }
                    else {
                        status = 2;
                    }

                    for (var i = 0; i < list.Length; i++) {
                        ExpAdjustmentPrepayment eap = new ExpAdjustmentPrepayment { 
                            ApprovalDocumentID = adID,
                            PrepaymentID = Convert.ToInt64(list[i]),
                            AdjustmentStatus = status
                        };
                        _db.ExpAdjustmentPrepayment.Add(eap);
                    }
                    _db.SaveChanges();

                    //값 초기화
                    _db.ExpAdjustmentTemp.RemoveRange(eats);
                    _db.SaveChanges();

                    break;
                case 20://20:출장비신청
                    
                    var etf = _db.ExpTraffic.Where(m => m.ApprovalDocumentID == adID).ToList();
                    if (etf.Count() > 0)
                    {
                        _db.ExpTraffic.RemoveRange(etf);
                        _db.SaveChanges();
                    }
                    
                    var etfs = _db.ExpTrafficTemp.Where(m => m.ExpTempAccount.AccountID == accountID).OrderBy(m => m.ID).ToList();

                    foreach (var ept in etfs)
                    {
                        ExpTraffic ep = new ExpTraffic
                        {
                            ApprovalDocumentID = adID,
                            UserID = ept.UserID,
                            StartDate = ept.StartDate,
                            EndDate = ept.EndDate,
                            StartPlace = ept.StartPlace,
                            Destination = ept.Destination,
                            Method = ept.Method,
                            FlightNumber = ept.FlightNumber,
                            PCnt = ept.PCnt,
                            TrafficEmp = ept.TrafficEmp,
                            Mile = ept.Mile,
                            Purpose = ept.Purpose
                        };
                        _db.ExpTraffic.Add(ep);

                        var etas = _db.ExpTrafficEmpTemp.Where(m => m.ETrafficTempID == ept.ID).OrderBy(m => m.ID).ToList();
                        foreach (var item in etas)
                        {
                            ExpTrafficEmp epte = new ExpTrafficEmp
                            {
                                AccountID = item.AccountID
                            };
                            
                            ep.ExpTrafficEmp.Add(epte);
                        }
                    }
                    _db.SaveChanges();

                    var etfa = _db.ExpTrafficAmt.Where(m => m.ApprovalDocumentID == adID).ToList();
                    if (etfa.Count() > 0)
                    {
                        _db.ExpTrafficAmt.RemoveRange(etfa);
                        _db.SaveChanges();
                    }

                    var etfas = _db.ExpTrafficAmtTemp.Where(m => m.ExpTempAccount.AccountID == accountID).OrderBy(m => m.ID).ToList();

                    foreach (var epta in etfas)
                    {
                        ExpTrafficAmt epa = new ExpTrafficAmt
                        {
                            ApprovalDocumentID = adID,
                            UserID = epta.UserID,
                            TrafficType = epta.TrafficType,
                            TrafficGbn= epta.TrafficGbn,
                            ExpTraffic= epta.ExpTraffic,
                            ExpHotel= epta.ExpHotel,
                            ExpMeat= epta.ExpMeat,
                            ExpEtc= epta.ExpEtc,
                            ExpPublic = epta.ExpPublic,
                            ExpTot = epta.ExpTot,
                            ExpCurrency= epta.ExpCurrency,
                            CardYn = epta.CardYn,
                            PreAmtYn = epta.PreAmtYn,
                            PreAmt= epta.PreAmt,
                            Remark= epta.Remark

                        };
                        _db.ExpTrafficAmt.Add(epa);
                    }
                    _db.SaveChanges();
                    //값 초기화
                    _db.ExpTrafficTemp.RemoveRange(etfs);
                    _db.ExpTrafficAmtTemp.RemoveRange(etfas);                    
                    _db.SaveChanges();



                    break;
            }
        }

        //수정로직에서 Fact => Temp로 데이터 복사 : 중간에 취소 할 수 있으므로 최초 이동전 Temp 초기화, Fact 데이터는 그대로 두어야 함
        //위 Temp => Fact로 이동시 그때 Fact 초기화 하는 로직을 구현해야함
        public void ResetTempTable(int accountID, int customType, int tempType, long docID) {
            //아래 로직은 모든 문서 공용
            int etaID = 0;
            var eta = _db.ExpTempAccount.Where(m => m.AccountID == accountID && m.TempType == tempType).FirstOrDefault();
            if (eta == null)
            {
                ExpTempAccount etaNew = new ExpTempAccount
                {
                    AccountID = accountID,
                    TempType = tempType
                };
                _db.ExpTempAccount.Add(etaNew);
                _db.SaveChanges();
                etaID = etaNew.ID;
            }
            else
            {
                etaID = eta.ID;
            }


            switch (customType)
            {
                case 1://1:지출결의서(일반, 법인카드)/Exp.(General, CorpCard), tempType : 0
                case 2://2::지출결의서(교육,출장)/Exp.(Training,BizTrip), tempType : 1
                    //수정에서도 사용할 수 있도록 기존 문서의 레코드 초기화
                    var egcts = _db.ExpGeneralCardTemp.Where(m => m.ExpTempAccount.AccountID == accountID && m.ExpTempAccount.TempType == tempType).ToList();
                    if (egcts.Count() > 0)
                    {
                        _db.ExpGeneralCardTemp.RemoveRange(egcts);
                    }
                    var egts = _db.ExpGeneralTemp.Where(m => m.ExpTempAccount.AccountID == accountID && m.ExpTempAccount.TempType == tempType).ToList();
                    if (egts.Count() > 0)
                    {
                        _db.ExpGeneralTemp.RemoveRange(egts);
                    }

                    var egcs = _db.ExpGeneralCard.Where(m => m.ApprovalDocumentID == docID).OrderBy(m => m.ID).ToList();
                    foreach (var egc in egcs) {
                        ExpGeneralCardTemp egct = new ExpGeneralCardTemp
                        {
                            TempAccountID = etaID,
                            ExpInputType = egc.ExpInputType,
                            ExpCardApvListID = egc.ExpCardApvListID,
                            SupplyAmt = egc.SupplyAmt,
                            Vat = egc.Vat,
                            TotalAmt = egc.TotalAmt,
                            AccountingDate = egc.AccountingDate,
                            DueDate = egc.DueDate
                        };

                        _db.ExpGeneralCardTemp.Add(egct);
                        _db.SaveChanges();

                        var egcds = egc.ExpGeneralCardDetail.OrderBy(m => m.ID).ToList();
                        foreach (var egcd in egcds) {
                            ExpGeneralCardDetailTemp egcdt = new ExpGeneralCardDetailTemp {
                                PLCategory = egcd.PLCategory,   // 2026-12-04 수정 시 기존 손익범주 유지
                                GeneralCardTempID = egct.ID,
                                UserID = egcd.UserID,
                                ExpStandRemarkID = egcd.ExpStandRemarkID,
                                ExpAccountID = egcd.ExpAccountID,
                                ExpRemark = egcd.ExpRemark,
                                SupplyAmt = egcd.SupplyAmt,
                                Vat = egcd.Vat,
                                TotalAmt = egcd.TotalAmt,
                                ExpCostCenterID = egcd.ExpCostCenterID
                            };
                            _db.ExpGeneralCardDetailTemp.Add(egcdt);
                        }
                        _db.SaveChanges();
                    }

                    var egs = _db.ExpGeneral.Where(m => m.ApprovalDocumentID == docID).OrderBy(m => m.ID).ToList();
                    foreach (var eg in egs) {
                        ExpGeneralTemp egt = new ExpGeneralTemp
                        {
                            PLCategory = eg.PLCategory,   // 2026-12-04 수정 시 기존 손익범주 유지
                            TempAccountID = etaID,
                            UserID = eg.UserID,
                            ExpStandRemarkID = eg.ExpStandRemarkID,
                            ExpAccountID = eg.ExpAccountID,
                            ExpRemark = eg.ExpRemark,
                            ExpCustomerID = eg.ExpCustomerID,
                            ExpDate = eg.ExpDate,
                            ExpCurrencyID = eg.ExpCurrencyID,
                            ExchangeRate = eg.ExchangeRate,
                            ExchangeAmt = eg.ExchangeAmt,
                            SupplyAmt = eg.SupplyAmt,
                            Vat = eg.Vat,
                            TotalAmt = eg.TotalAmt,
                            AppDate = eg.AppDate,
                            ExpCostCenterID = eg.ExpCostCenterID,
                            BankName = eg.BankName,
                            BankAccount = eg.BankAccount,
                            AccountingDate = eg.AccountingDate,
                            DueDate = eg.DueDate
                        };
                        _db.ExpGeneralTemp.Add(egt);
                    }
                    _db.SaveChanges();

                    //출장 기안서인 경우에도 같음

                    break;
                case 3://3:기안서(구매)/Req. for Purch., tempType : 2
                    //수정에서도 사용할 수 있도록 기존 문서의 레코드 초기화
                    var eprts = _db.ExpPurchaseRequestTemp.Where(m => m.ExpTempAccount.AccountID == accountID && m.ExpTempAccount.TempType == tempType).ToList();
                    if (eprts.Count() > 0)
                    {
                        _db.ExpPurchaseRequestTemp.RemoveRange(eprts);
                    }

                    var eprs = _db.ExpPurchaseRequest.Where(m => m.ApprovalDocumentID == docID).OrderBy(m => m.ID).ToList();
                    foreach (var item in eprs)
                    {
                        ExpPurchaseRequestTemp eprt = new ExpPurchaseRequestTemp
                        {
                            TempAccountID = etaID,
                            Name = item.Name,
                            Quantity = item.Quantity,
                            UnitID = item.UnitID,
                            UnitAmo = item.UnitAmo,
                            TotalAmo = item.TotalAmo
                        };

                        _db.ExpPurchaseRequestTemp.Add(eprt);
                    }
                    _db.SaveChanges();
                    break;

                case 4://4:구매처등록/Vendor Register, tempType : 3
                    //수정에서도 사용할 수 있도록 기존 문서의 레코드 초기화
                    var vents = _db.ExpVendorTemp.Where(m => m.ExpTempAccount.AccountID == accountID && m.ExpTempAccount.TempType == tempType).ToList();
                    if (vents.Count() > 0)
                    {
                        _db.ExpVendorTemp.RemoveRange(vents);
                    }

                    var vens = _db.ExpVendor.Where(m => m.ApprovalDocumentID == docID).OrderBy(m => m.ID).ToList();
                    foreach (var item in vens)
                    {
                        ExpVendorTemp eprt = new ExpVendorTemp
                        {
                            TempAccountID = etaID,
                            InputText             = item.InputText,
                            InputType             = item.InputType            ,
                            VendGroupID           = item.VendGroupID          ,
                            DomesticCheck         = item.DomesticCheck        ,
                            VendorName            = item.VendorName           ,
                            RepresentName         = item.RepresentName        ,
                            BizReqno              = item.BizReqno             ,
                            PhoneNo               = item.PhoneNo              ,
                            FaxNo                 = item.FaxNo                ,
                            AddressText           = item.AddressText          ,
                            MobileNo              = item.MobileNo             ,
                            Email                 = item.Email                ,
                            CurrencyID            = item.CurrencyID           ,
                            CustomerID            = item.CustomerID           ,
                            IsCheckVATNum         = item.IsCheckVATNum        ,
                            IsHold                = item.IsHold               ,
                            BankCurrencyID        = item.BankCurrencyID       ,
                            BankgroupID           = item.BankgroupID          ,
                           // AccountNum            = NGI.Common.Helpers.Encrypts.DecryptByAES256(item.AccountNum) ,
                            AccountNum = item.AccountNum,
                            SwiftNo               = item.SwiftNo              ,
                            BankIban              = item.BankIban             ,
                            BankAccountOwner      = item.BankAccountOwner     ,
                            BankAddress           = item.BankAddress,
                            ZipCode = item.ZipCode,
                            RetailGroupID = item.RetailGroupID
                        };

                        _db.ExpVendorTemp.Add(eprt);
                    }
                    _db.SaveChanges();
                    break;
                case 5://5:지출결의서E-Tax(거래처)/Exp.E-Tax(Vendor), tempType : 4
                    //수정에서도 사용할 수 있도록 기존 문서의 레코드 초기화
                    var etbts = _db.ExpTaxBillTemp.Where(m => m.ExpTempAccount.AccountID == accountID).ToList();
                    if (etbts.Count() > 0)
                    {
                        _db.ExpTaxBillTemp.RemoveRange(etbts);
                    }
                    var ectbts = _db.ExpCustomerTaxBillTemp.Where(m => m.ExpTempAccount.AccountID == accountID).ToList();
                    if (ectbts.Count() > 0)
                    {
                        _db.ExpCustomerTaxBillTemp.RemoveRange(ectbts);
                    }

                    var etbs = _db.ExpTaxBill.Where(m => m.ApprovalDocumentID == docID).OrderBy(m => m.ID).ToList();
                    foreach (var etb in etbs)
                    {
                        ExpTaxBillTemp egct = new ExpTaxBillTemp
                        {
                            PLCategory = etb.PLCategory,   // 2026-12-07 수정 시 기존 손익범주 유지
                            TempAccountID = etaID,
                            ExpTaxListID = etb.ExpTaxListID,
                            ExpStandRemarkID = etb.ExpStandRemarkID,
                            ExpAccountID = etb.ExpAccountID,
                            ExpCustomerID = etb.ExpCustomerID,
                            Memo = etb.Memo,
                            SupplyAmt = etb.SupplyAmt,
                            Vat = etb.Vat,
                            TotalAmt = etb.TotalAmt,
                            ExpCostCenterID = etb.ExpCostCenterID,
                            AccountingDate = etb.AccountingDate,
                            DueDate = etb.DueDate
                        };

                        _db.ExpTaxBillTemp.Add(egct);
                    }
                    _db.SaveChanges();

                    var ectbs = _db.ExpCustomerTaxBill.Where(m => m.ApprovalDocumentID == docID).OrderBy(m => m.ID).ToList();
                    foreach (var ectb in ectbs)
                    {
                        ExpCustomerTaxBillTemp ectbt = new ExpCustomerTaxBillTemp
                        {
                            PLCategory = ectb.PLCategory,   // 2026-12-07 수정 시 기존 손익범주 유지
                            TempAccountID = etaID,
                            ExpStandRemarkID = ectb.ExpStandRemarkID,
                            ExpAccountID = ectb.ExpAccountID,
                            ExpCustomerID = ectb.ExpCustomerID,
                            Memo = ectb.Memo,
                            SupplyAmt = ectb.SupplyAmt,
                            Vat = ectb.Vat,
                            TotalAmt = ectb.TotalAmt,
                            ExpSector = ectb.ExpSector,
                            PublicationDate = ectb.PublicationDate,
                            NTSSendKey = ectb.NTSSendKey,
                            ExpCostCenterID = ectb.ExpCostCenterID,
                            ExpCurrencyID = ectb.ExpCurrencyID,
                            ExchangeRate = ectb.ExchangeRate,
                            ExchangeAmt = ectb.ExchangeAmt,
                            AccountingDate = ectb.AccountingDate,
                            DueDate = ectb.DueDate
                        };
                        _db.ExpCustomerTaxBillTemp.Add(ectbt);
                    }
                    _db.SaveChanges();

                    break;
                case 6://6:지출결의서E-Tax(임직원)/Exp.E-Tax(Employee), tempType : 5
                    //수정에서도 사용할 수 있도록 기존 문서의 레코드 초기화
                    var eebts = _db.ExpETaxBillTemp.Where(m => m.ExpTempAccount.AccountID == accountID).ToList();
                    if (eebts.Count() > 0)
                    {
                        _db.ExpETaxBillTemp.RemoveRange(eebts);
                    }

                    var eebs = _db.ExpETaxBill.Where(m => m.ApprovalDocumentID == docID).OrderBy(m => m.ID).ToList();
                    foreach (var eeb in eebs)
                    {
                        ExpETaxBillTemp eebt = new ExpETaxBillTemp
                        {
                            PLCategory = eeb.PLCategory,   // 2026-12-07 수정 시 기존 손익범주 유지
                            TempAccountID = etaID,
                            ExpTaxListID = eeb.ExpTaxListID,
                            ExpStandRemarkID = eeb.ExpStandRemarkID,
                            ExpAccountID = eeb.ExpAccountID,
                            ExpCostCenterID = eeb.ExpCostCenterID,
                            UserID = eeb.UserID,
                            Memo = eeb.Memo,
                            SupplyAmt = eeb.SupplyAmt,
                            Vat = eeb.Vat,
                            TotalAmt = eeb.TotalAmt,
                            BankAccount = eeb.BankAccount,
                            BankName = eeb.BankName,
                            AccountingDate = eeb.AccountingDate,
                            DueDate = eeb.DueDate
                        };

                        _db.ExpETaxBillTemp.Add(eebt);
                    }
                    _db.SaveChanges();

                    break;
                case 7://7:선급금신청서/CashAdv.Request, tempType : 6
                    //수정에서도 사용할 수 있도록 기존 문서의 레코드 초기화
                    var epts = _db.ExpPrepaymentTemp.Where(m => m.ExpTempAccount.AccountID == accountID).ToList();
                    if (epts.Count() > 0)
                    {
                        _db.ExpPrepaymentTemp.RemoveRange(epts);
                    }

                    var eps = _db.ExpPrepayment.Where(m => m.ApprovalDocumentID == docID).OrderBy(m => m.ID).ToList();
                    foreach (var ep in eps)
                    {
                        ExpPrepaymentTemp ept = new ExpPrepaymentTemp
                        {
                            TempAccountID = etaID,
                            PLCategory = ep.PLCategory,   // 2026-12-09 기존 손익범주 유지
                            UserID = ep.UserID,
                            ExpStandRemarkID = ep.ExpStandRemarkID,
                            ExpAccountID = ep.ExpAccountID,
                            ExpCurrencyID = ep.ExpCurrencyID,
                            ExpCostCenterID = ep.ExpCostCenterID,
                            RequestReason = ep.RequestReason,
                            Memo = ep.Memo,
                            Amount = ep.Amount,
                            BankAccount = ep.BankAccount,
                            BankName = ep.BankName,
                            IsCash = ep.IsCash,
                            AccountingDate = ep.AccountingDate,
                            DueDate = ep.DueDate
                        };

                        _db.ExpPrepaymentTemp.Add(ept);
                    }
                    _db.SaveChanges();

                    break;
                case 8://8:기타전표/General Journal, tempType : 7
                    //수정에서도 사용할 수 있도록 기존 문서의 레코드 초기화
                    var eshts = _db.ExpSeparateHeadTemp.Where(m => m.ExpTempAccount.AccountID == accountID).ToList();
                    if (eshts.Count() > 0)
                    {
                        _db.ExpSeparateHeadTemp.RemoveRange(eshts);
                    }

                    var eshs = _db.ExpSeparateHead.Where(m => m.ApprovalDocumentID == docID).OrderBy(m => m.ID).ToList();
                    foreach (var esh in eshs)
                    {
                        ExpSeparateHeadTemp esht = new ExpSeparateHeadTemp
                        {
                            TempAccountID = etaID,
                            SeparationName = esh.SeparationName,
                            SeparateDate = esh.SeparateDate,
                            ExpCurrencyID = esh.ExpCurrencyID,
                            ExchangeRate = esh.ExchangeRate,
                            AccountingDate = esh.AccountingDate
                        };

                        _db.ExpSeparateHeadTemp.Add(esht);
                    }
                    _db.SaveChanges();


                    var esfpts = _db.ExpSeparateFinancialPositionTemp.Where(m => m.ExpTempAccount.AccountID == accountID).ToList();
                    if (esfpts.Count() > 0)
                    {
                        _db.ExpSeparateFinancialPositionTemp.RemoveRange(esfpts);
                    }

                    var esfps = _db.ExpSeparateFinancialPosition.Where(m => m.ApprovalDocumentID == docID).OrderBy(m => m.ID).ToList();
                    foreach (var esfp in esfps)
                    {
                        ExpSeparateFinancialPositionTemp esfpt = new ExpSeparateFinancialPositionTemp
                        {
                            TempAccountID = etaID,
                            StandRemark = esfp.StandRemark,
                            Memo = esfp.Memo,
                            ExpAccountID = esfp.ExpAccountID,
                            Debere = esfp.Debere,
                            Credere = esfp.Credere,
                            KRWAmo = esfp.KRWAmo,
                            ExpCustomerID = esfp.ExpCustomerID,
                            ExpCostCenterID = esfp.ExpCostCenterID,
                            CorporationNecessary = esfp.CorporationNecessary,
                            CostCenterNecessary = esfp.CostCenterNecessary,
                            IsType = esfp.IsType
                        };

                        _db.ExpSeparateFinancialPositionTemp.Add(esfpt);
                    }
                    _db.SaveChanges();


                    break;
                case 10://10:선급금정산서/CashAdv.Settlement, tempType : 9
                    var eats = _db.ExpAdjustmentTemp.Where(m => m.ExpTempAccount.AccountID == accountID).ToList();
                    if (eats.Count() > 0)
                    {
                        _db.ExpAdjustmentTemp.RemoveRange(eats);
                    }

                    var eas = _db.ExpAdjustment.Where(m => m.ApprovalDocumentID == docID).OrderBy(m => m.ID).ToList();
                    foreach (var ea in eas)
                    {
                        ExpAdjustmentTemp eat = new ExpAdjustmentTemp
                        {
                            TempAccountID = etaID,
                            PLCategory = ea.PLCategory,   // 2026-12-09 기존 손익범주 유지
                            ExpStandRemarkID = ea.ExpStandRemarkID,
                            ExpAccountID = ea.ExpAccountID,
                            ExpMemo = ea.ExpMemo,
                            ExpCustomerID = ea.ExpCustomerID,
                            ExpDate = ea.ExpDate,
                            ExpCurrencyID = ea.ExpCurrencyID,
                            SupplyAmt = ea.SupplyAmt,
                            Vat = ea.Vat,
                            TotalAmt = ea.TotalAmt,
                            ExpCostCenterID = ea.ExpCostCenterID,
                            BankAccount = ea.BankAccount,
                            BankName = ea.BankName,
                            AccountingDate = ea.AccountingDate
                        };

                        _db.ExpAdjustmentTemp.Add(eat);
                    }
                    _db.SaveChanges();

                    break;
                case 20://20:출장비신청

                    var etf = _db.ExpTrafficTemp.Where(m => m.ExpTempAccount.AccountID == accountID).ToList();
                    if (etf.Count() > 0)
                    {
                        _db.ExpTrafficTemp.RemoveRange(etf);
                        _db.SaveChanges();
                    }

                    var etfs = _db.ExpTraffic.Where(m => m.ApprovalDocumentID == docID).OrderBy(m => m.ID).ToList();

                    foreach (var ept in etfs)
                    {
                        ExpTrafficTemp ep = new ExpTrafficTemp
                        {
                            TempAccountID = etaID,
                            UserID = ept.UserID,
                            StartDate = ept.StartDate,
                            EndDate = ept.EndDate,
                            StartPlace = ept.StartPlace,
                            Destination = ept.Destination,
                            Method = ept.Method,
                            FlightNumber = ept.FlightNumber,
                            PCnt = ept.PCnt,
                            TrafficEmp = ept.TrafficEmp,
                            Mile= ept.Mile,
                            Purpose = ept.Purpose
                        };
                        _db.ExpTrafficTemp.Add(ep);

                        var etas = _db.ExpTrafficEmp.Where(m => m.ETrafficID == ept.ID).OrderBy(m => m.ID).ToList();
                        foreach (var item in etas)
                        {
                            ExpTrafficEmpTemp epte = new ExpTrafficEmpTemp
                            {
                                AccountID = item.AccountID
                            };

                            ep.ExpTrafficEmpTemp.Add(epte);
                        }
                    }
                    _db.SaveChanges();

                    var etfa = _db.ExpTrafficAmtTemp.Where(m => m.ExpTempAccount.AccountID == accountID).ToList();
                    if (etfa.Count() > 0)
                    {
                        _db.ExpTrafficAmtTemp.RemoveRange(etfa);
                        _db.SaveChanges();
                    }

                    var etfas = _db.ExpTrafficAmt.Where(m => m.ApprovalDocumentID == docID).OrderBy(m => m.ID).ToList();

                    foreach (var epta in etfas)
                    {
                        ExpTrafficAmtTemp epa = new ExpTrafficAmtTemp
                        {
                            TempAccountID = etaID,
                            UserID = epta.UserID,
                            TrafficType = epta.TrafficType,
                            TrafficGbn = epta.TrafficGbn,
                            ExpTraffic = epta.ExpTraffic,
                            ExpHotel = epta.ExpHotel,
                            ExpMeat = epta.ExpMeat,
                            ExpPublic = epta.ExpPublic,
                            ExpEtc = epta.ExpEtc,
                            ExpTot = epta.ExpTot,
                            ExpCurrency = epta.ExpCurrency,
                            CardYn = epta.CardYn,
                            PreAmtYn = epta.PreAmtYn,
                            PreAmt = epta.PreAmt,
                            Remark = epta.Remark

                        };
                        _db.ExpTrafficAmtTemp.Add(epa);
                    }
                    _db.SaveChanges();
                   
                    break;
            }
        }

        public decimal GetApprovalAmountByCode(long docID, int docType,string etcData)
        {
            decimal totalAmt = 0;

            switch (docType)
            {
                case 1:
                case 2:
                    var chkCardAmt = _db.ExpGeneralCard.Where(m => m.ApprovalDocumentID == docID).Any();
                    if (chkCardAmt)
                    {
                        var cardAmt = _db.ExpGeneralCard.Where(m => m.ApprovalDocumentID == docID).Sum(m => m.TotalAmt);
                        totalAmt = totalAmt + cardAmt;
                    }
                    var chkGeneralAmt = _db.ExpGeneral.Where(m => m.ApprovalDocumentID == docID).Any();
                    if (chkGeneralAmt)
                    {
                        var generalAmt = _db.ExpGeneral.Where(m => m.ApprovalDocumentID == docID).Sum(m => m.TotalAmt);
                        totalAmt = totalAmt + generalAmt;
                    }
                    break;
                case 5:
                    var chkTBAmt = _db.ExpTaxBill.Where(m => m.ApprovalDocumentID == docID).Any();
                    if (chkTBAmt)
                    {
                        var tBAmt = _db.ExpTaxBill.Where(m => m.ApprovalDocumentID == docID).Sum(m => m.TotalAmt);
                        totalAmt = totalAmt + tBAmt;
                    }
                    var chkCtbAmt = _db.ExpCustomerTaxBill.Where(m => m.ApprovalDocumentID == docID).Any();
                    if (chkCtbAmt)
                    {
                        var ctbAmt = _db.ExpCustomerTaxBill.Where(m => m.ApprovalDocumentID == docID).Sum(m => m.TotalAmt);
                        totalAmt = totalAmt + ctbAmt;
                    }
                    break;
                case 6:
                    var chkEtbAmt = _db.ExpETaxBill.Where(m => m.ApprovalDocumentID == docID).Any();
                    if (chkEtbAmt)
                    {
                        var etbAmt = _db.ExpETaxBill.Where(m => m.ApprovalDocumentID == docID).Sum(m => m.TotalAmt);
                        totalAmt = totalAmt + etbAmt;
                    }
                    break;
                case 7:
                    var epms = _db.ExpPrepayment.Where(m => m.ApprovalDocumentID == docID).ToList();
                    foreach (var item in epms)
                    {
                        if (item.ExpCurrencyID != 1)
                        {
                            var curRate = _db.ExpExchangeRate.Where(m => m.ExpCurrencyID == item.ExpCurrencyID && m.FromDate <= item.ApprovalDocument.RegDate).OrderByDescending(m => m.FromDate).Select(m => m.ExchangeRate).FirstOrDefault();
                            var krAmt = item.Amount * curRate;
                            totalAmt = totalAmt + Math.Round(krAmt, MidpointRounding.AwayFromZero);
                        }
                        else
                        {
                            totalAmt = totalAmt + item.Amount;
                        }
                    }
                    break;
                case 10:
                    decimal epmtotalamt = 0;
                    decimal eatotalamt = 0;
                    if (!string.IsNullOrEmpty(etcData))
                    {
                        var etcStr = etcData.Split(',').ToList();
                        var etcList = etcStr.Select(long.Parse).ToList();
                        var epps = _db.ExpPrepayment.Where(m => etcList.Contains(m.ID)).ToList();

                        foreach (var item in epps)
                        {
                            if (item.ExpCurrencyID != 1)
                            {
                                var curRate = _db.ExpExchangeRate.Where(m => m.ExpCurrencyID == item.ExpCurrencyID && m.FromDate <= item.ApprovalDocument.RegDate).OrderByDescending(m => m.FromDate).Select(m => m.ExchangeRate).FirstOrDefault();
                                var krAmt = item.Amount * curRate;
                                epmtotalamt = epmtotalamt + Math.Round(krAmt, MidpointRounding.AwayFromZero);
                            }
                            else
                            {
                                epmtotalamt = epmtotalamt + item.Amount;
                            }
                        }
                    }

                    var eaAmt = _db.ExpAdjustment.Where(m => m.ApprovalDocumentID == docID).ToList();
                    foreach (var item in eaAmt)
                    {
                        if (item.ExpCurrencyID != 1)
                        {
                            var curRate = _db.ExpExchangeRate.Where(m => m.ExpCurrencyID == item.ExpCurrencyID && m.FromDate <= item.ApprovalDocument.RegDate).OrderByDescending(m => m.FromDate).Select(m => m.ExchangeRate).FirstOrDefault();
                            var krAmt = item.TotalAmt * curRate;
                            eatotalamt = eatotalamt + Math.Round(krAmt, MidpointRounding.AwayFromZero);
                        }
                        else
                        {
                            eatotalamt = eatotalamt + item.TotalAmt;
                        }
                    }

                    if (epmtotalamt <= eatotalamt)
                    {
                        totalAmt = eatotalamt;
                    }
                    else
                    {
                        totalAmt = epmtotalamt;
                    }
                    break;
            }
            return totalAmt;
        }

        public decimal GetApprovalTempAmountByCode(long tempID, int docType, string etcData)
        {
            decimal totalAmt = 0;
            switch (docType)
            {
                case 1:
                case 2:
                    var chkCardAmt = _db.ExpGeneralCardTemp.Where(m => m.TempAccountID == tempID).Any();
                    if (chkCardAmt)
                    {
                        var cardAmt = _db.ExpGeneralCardTemp.Where(m => m.TempAccountID == tempID).Sum(m => m.TotalAmt);
                        totalAmt = totalAmt + cardAmt;
                    }
                    var chkGeneralAmt = _db.ExpGeneralTemp.Where(m => m.TempAccountID == tempID).Any();
                    if (chkGeneralAmt)
                    {
                        var generalAmt = _db.ExpGeneralTemp.Where(m => m.TempAccountID == tempID).Sum(m => m.TotalAmt);
                        totalAmt = totalAmt + generalAmt;
                    }
                    break;
                case 5:
                    var chkTaxBillAmt = _db.ExpTaxBillTemp.Where(m => m.TempAccountID == tempID).Any();
                    if (chkTaxBillAmt)
                    {
                        var taxBillAmt = _db.ExpTaxBillTemp.Where(m => m.TempAccountID == tempID).Sum(m => m.TotalAmt);
                        totalAmt = totalAmt + taxBillAmt;
                    }
                    var chkCusTaxBillAmt = _db.ExpCustomerTaxBillTemp.Where(m => m.TempAccountID == tempID).Any();
                    if (chkCusTaxBillAmt)
                    {
                        var cusTaxBillAmt = _db.ExpCustomerTaxBillTemp.Where(m => m.TempAccountID == tempID).Sum(m => m.TotalAmt);
                        totalAmt = totalAmt + cusTaxBillAmt;
                    }
                    break;
                case 6:
                    var chkETaxBillAmt = _db.ExpETaxBillTemp.Where(m => m.TempAccountID == tempID).Any();
                    if (chkETaxBillAmt)
                    {
                        var eTaxBillAmt = _db.ExpETaxBillTemp.Where(m => m.TempAccountID == tempID).Sum(m => m.TotalAmt);
                        totalAmt = totalAmt + eTaxBillAmt;
                    }
                    break;
                case 7:
                    var epms = _db.ExpPrepaymentTemp.Where(m => m.TempAccountID == tempID).ToList();
                    foreach (var item in epms)
                    {
                        if (item.ExpCurrencyID != 1)
                        {
                            //환율 가져올때 증빙일자 기준 혹은 작성일자
                            var curRate = _db.ExpExchangeRate.Where(m => m.ExpCurrencyID == item.ExpCurrencyID).OrderByDescending(m => m.FromDate).Select(m => m.ExchangeRate).FirstOrDefault();
                            var krAmt = item.Amount * curRate;
                            totalAmt = totalAmt + Math.Round(krAmt, MidpointRounding.AwayFromZero);
                        }
                        else
                        {
                            totalAmt = totalAmt + item.Amount;
                        }
                    }
                    break;
                case 10:
                    decimal epmtotalamt = 0;
                    decimal eatotalamt = 0;

                    if (!string.IsNullOrEmpty(etcData))
                    {
                        var etcStr = etcData.Split(',').ToList();
                        var etcList = etcStr.Select(long.Parse).ToList();
                        var epps = _db.ExpPrepayment.Where(m => etcList.Contains(m.ID)).ToList();
                        foreach (var item in epps)
                        {
                            if (item.ExpCurrencyID != 1)
                            {
                                var curRate = _db.ExpExchangeRate.Where(m => m.ExpCurrencyID == item.ExpCurrencyID && m.FromDate <= item.ApprovalDocument.RegDate).OrderByDescending(m => m.FromDate).Select(m => m.ExchangeRate).FirstOrDefault();
                                var krAmt = item.Amount * curRate;
                                epmtotalamt = epmtotalamt + Math.Round(krAmt, MidpointRounding.AwayFromZero);
                            }
                            else
                            {
                                epmtotalamt = epmtotalamt + item.Amount;
                            }
                        }
                    }

                    var eaAmt = _db.ExpAdjustmentTemp.Where(m => m.TempAccountID == tempID).ToList();
                    foreach (var item in eaAmt)
                    {
                        if (item.ExpCurrencyID != 1)
                        {
                            var curRate = _db.ExpExchangeRate.Where(m => m.ExpCurrencyID == item.ExpCurrencyID && m.FromDate <= item.ExpDate).OrderByDescending(m => m.FromDate).Select(m => m.ExchangeRate).FirstOrDefault();
                            var krAmt = item.TotalAmt * curRate;
                            eatotalamt = eatotalamt + Math.Round(krAmt, MidpointRounding.AwayFromZero);
                        }
                        else
                        {
                            eatotalamt = eatotalamt + item.TotalAmt;
                        }
                    }

                    if (epmtotalamt <= eatotalamt)
                    {
                        totalAmt = eatotalamt;
                    }
                    else 
                    { 
                        totalAmt = epmtotalamt;
                    }
                    break;
            }
            return totalAmt;
        }

        public List<DateTime> GetApprovalAccountingDatesByCode(long docID, int docType, string etcData)
        {
            List<DateTime> date = new List<DateTime>();
            switch (docType)
            {
                case 1:
                case 2:
                    var cardDates = _db.ExpGeneralCard.Where(m => m.ApprovalDocumentID == docID).Select(m => m.AccountingDate.Value).ToList();
                    if(cardDates.Count() > 0)
                    {
                        date.AddRange(cardDates);
                    }
                    var generalDates = _db.ExpGeneral.Where(m => m.ApprovalDocumentID == docID).Select(m => m.AccountingDate.Value).ToList();
                    if(generalDates.Count() > 0)
                    {
                        date.AddRange(generalDates);
                    }
                    break;
                case 5:
                    var taxBillDates = _db.ExpTaxBill.Where(m => m.ApprovalDocumentID == docID).Select(m => m.AccountingDate.Value).ToList();
                    if(taxBillDates.Count() > 0)
                    {
                        date.AddRange(taxBillDates);
                    }
                    var cusTaxBillDates = _db.ExpCustomerTaxBill.Where(m => m.ApprovalDocumentID == docID).Select(m => m.AccountingDate.Value).ToList(); 
                    if(cusTaxBillDates.Count() > 0)
                    {
                        date.AddRange(cusTaxBillDates);
                    }
                    break;
                case 6:
                    var eTaxBillDates = _db.ExpETaxBill.Where(m => m.ApprovalDocumentID == docID).Select(m => m.AccountingDate.Value).ToList();
                    if(eTaxBillDates.Count() > 0)
                    {
                        date.AddRange(eTaxBillDates);
                    }
                    break;
                case 7:
                    var eppsDates = _db.ExpPrepayment.Where(m => m.ApprovalDocumentID == docID).Select(m => m.AccountingDate.Value).ToList();
                    if(eppsDates.Count() > 0)
                    {
                        date.AddRange(eppsDates);
                    }
                    break;
                case 8:
                    var eshDates = _db.ExpSeparateHead.Where(m => m.ApprovalDocumentID == docID).Select(m => m.AccountingDate.Value).ToList();
                    if (eshDates.Count() > 0)
                    {
                        date.AddRange(eshDates);
                    }
                    break;
                case 10:
                    var eaAmt = _db.ExpAdjustment.Where(m => m.ApprovalDocumentID == docID).Select(m => m.AccountingDate.Value).ToList();
                    if (eaAmt.Count() > 0)
                    {
                        date.AddRange(eaAmt);
                    }
                    break;
            }
            return date;
        }
        public List<DateTime> GetApprovalTempAccountingDatesByCode(long tempID, int docType, string etcData)
        {
            List<DateTime> date = new List<DateTime>();
            switch (docType)
            {
                case 1:
                case 2:
                    var cardDates = _db.ExpGeneralCardTemp.Where(m => m.TempAccountID == tempID).Select(m => m.AccountingDate.Value).ToList();
                    if(cardDates.Count() > 0)
                    {
                        date.AddRange(cardDates);
                    }
                    var generalDates = _db.ExpGeneralTemp.Where(m => m.TempAccountID == tempID).Select(m => m.AccountingDate.Value).ToList();
                    if(generalDates.Count() > 0)
                    {
                        date.AddRange(generalDates);
                    }
                    break;
                case 5:
                    var taxBillDates = _db.ExpTaxBillTemp.Where(m => m.TempAccountID == tempID).Select(m => m.AccountingDate.Value).ToList();
                    if(taxBillDates.Count() > 0)
                    {
                        date.AddRange(taxBillDates);
                    }
                    var cusTaxBillDates = _db.ExpCustomerTaxBillTemp.Where(m => m.TempAccountID == tempID).Select(m => m.AccountingDate.Value).ToList();
                    if(cusTaxBillDates.Count() > 0)
                    {
                        date.AddRange(cusTaxBillDates);
                    }
                    break;
                case 6:
                    var eTaxBillDates = _db.ExpETaxBillTemp.Where(m => m.TempAccountID == tempID).Select(m => m.AccountingDate.Value).ToList();
                    if(eTaxBillDates.Count() > 0)
                    {
                        date.AddRange(eTaxBillDates);
                    }
                    break;
                case 7:
                    var eppsDates = _db.ExpPrepaymentTemp.Where(m => m.TempAccountID == tempID).Select(m => m.AccountingDate.Value).ToList();
                    if(eppsDates.Count() > 0)
                    {
                        date.AddRange(eppsDates);
                    }
                    break;
                case 8:
                    var eshDates = _db.ExpSeparateHeadTemp.Where(m => m.TempAccountID == tempID).Select(m => m.AccountingDate.Value).ToList();
                    if (eshDates.Count() > 0)
                    {
                        date.AddRange(eshDates);
                    }
                    break;
                case 10:
                    var eaAmt = _db.ExpAdjustmentTemp.Where(m => m.TempAccountID == tempID).Select(m => m.AccountingDate.Value).ToList();
                    if(eaAmt.Count() > 0)
                    {
                        date.AddRange(eaAmt);
                    }
                    break;
            }
            return date;
        }

        public List<ApprovalNecessaryAccount> GetNecessaryAccountByCode(decimal totalAmt, int docType, int corporationID)
        {
            List<ApprovalNecessaryAccount> result = new List<ApprovalNecessaryAccount>();
            var appCorpName = _db.ApprovalCorporation.Where(m => m.ID == corporationID).Select(m => m.Name).FirstOrDefault();
            var alaIDs = _db.ApprovalLimitAmount.Where(m => m.DocTypeID == docType && m.CompanyName == appCorpName && m.Amount <= totalAmt).OrderByDescending(m=>m.Amount).Select(m=>m.ID).ToList();
            if(alaIDs.Count() > 0)
            {
                result = _db.ApprovalNecessaryAccount.Where(m => alaIDs.Contains(m.ApprovalLimitAmtID)).OrderBy(m=>m.AppType).ToList();
            }
            return result;
        }

        public ApprovalDocumentType GetApprovalTypeByDocType(int tempType)
        {
            var docType = _db.ApprovalDocumentType.Where(m => m.CustomType == tempType).FirstOrDefault();
            return docType;
        }


    }
}
