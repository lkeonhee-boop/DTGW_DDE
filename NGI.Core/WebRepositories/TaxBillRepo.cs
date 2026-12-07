using NGI.Core.Models;
using NGI.Core.WebInterfaces;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.WebRepositories
{
    public class TaxBillRepo : ITaxBill
    {
        protected GroupwareEntities _db;
        public TaxBillRepo(GroupwareEntities db)
        {
            _db = db;
        }

        public void AddCustomTaxBill(int corpID, int accountID, int tempType) {
            var eta = _db.ExpTempAccount.Where(m => m.AccountID == accountID && m.TempType == tempType).FirstOrDefault();
            if (eta == null)
            {
                //TempType 4:지출결의서
                ExpTempAccount etaNew = new ExpTempAccount
                {
                    AccountID = accountID,
                    TempType = tempType
                };
                eta = etaNew;
                _db.ExpTempAccount.Add(eta);
                _db.SaveChanges();
            }

            var toDay = DateTime.Now;

            //추가개발건 : 2021-05-20 직원의 디폴트 CostCenterID가 해당 사업UNIT가 아닌경우에는 1 <<<< Select 처리
            var account = _db.Account.Find(accountID);//직원의 코스트 센터값을 기본값으로 설정함
            var corp = _db.ApprovalCorporation.Find(corpID);
            var chk = _db.ExpCostCenter.Where(m => m.DTBUSINESSUNIT == corp.Name && m.ID == account.CostCenterID).Any();
            var costcenterID = 1;
            if (chk)
            {
                costcenterID = (int)account.CostCenterID;
            }

            //2021-12-30 : 지급요청일은 회계일자 기준으로 익월 20일
            //var dueDate = Convert.ToDateTime(toDay.AddMonths(1).ToString("yyyy-MM") + "-20");
            //일반인 경우 DueDate = null => 사용자가 지급요청일을 반드시 선택하게끔 처리
            var dueDate = GetMonthDueDateManageByMonth(toDay);
           
            ExpCustomerTaxBillTemp ectt = new ExpCustomerTaxBillTemp
            {
                TempAccountID = eta.ID,
                ExpStandRemarkID = 1,
                ExpAccountID = 1,
                Memo = "",
                ExpCustomerID = 1,
                SupplyAmt = 0,
                Vat = 0,
                TotalAmt = 0,
                ExpSector = "",
                PublicationDate = toDay,
                ExpCostCenterID = costcenterID,
                ExpCurrencyID = 1,
                ExchangeRate = 1,
                ExchangeAmt = 0,
                AccountingDate = toDay,
                DueDate = dueDate
            };
            _db.ExpCustomerTaxBillTemp.Add(ectt);
            _db.SaveChanges();


        }

        public List<ExpTaxBillTemp> GetExpTaxBillTempAll(int accountID, int tempType) {
            //TempType 4:지출결의서
            var etbts = _db.ExpTaxBillTemp.Where(m => m.ExpTempAccount.AccountID == accountID && m.ExpTempAccount.TempType == tempType).OrderBy(m => m.ID).ToList();
            return etbts;
        }

        public void ResetExpTaxBillTemps(int accountID, int tempType) {
            var etbts = _db.ExpTaxBillTemp.Where(m => m.ExpTempAccount.AccountID == accountID && m.ExpTempAccount.TempType == tempType).OrderBy(m => m.ID).ToList();
            if (etbts.Count() > 0) {
                _db.ExpTaxBillTemp.RemoveRange(etbts);
                _db.SaveChanges();
            }
        }

        public List<ExpCustomerTaxBillTemp> GetExpCustomerTaxBillTempAll(int accountID, int tempType) {
            //TempType 4:지출결의서
            var ectbts = _db.ExpCustomerTaxBillTemp.Where(m => m.ExpTempAccount.AccountID == accountID && m.ExpTempAccount.TempType == tempType).OrderBy(m => m.ID).ToList();
            return ectbts;
        }

        public void ChangePublicationDate(long tempID, DateTime publicationDate) {
            var ectbt = _db.ExpCustomerTaxBillTemp.Find(tempID);
            if (ectbt != null)
            {
                ectbt.PublicationDate = publicationDate;
                _db.Entry(ectbt).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public void ChangeCustomAccountingDate(long tempID, DateTime accountingDate) {
            var ectbt = _db.ExpCustomerTaxBillTemp.Find(tempID);
            if (ectbt != null)
            {
                ectbt.AccountingDate = accountingDate;
                var dueDate = GetMonthDueDateManageByMonth(accountingDate);
                if (dueDate == null)
                {
                    //2021-12-30 : 지급요청일은 회계일자 기준으로 익월 20일
                    dueDate = Convert.ToDateTime(ectbt.AccountingDate.Value.AddMonths(1).ToString("yyyy-MM") + "-20");
                }
                ectbt.DueDate = dueDate;
                _db.Entry(ectbt).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public void ChangeCustomDueDate(long tempID, DateTime? dueDate) {
            var ectbt = _db.ExpCustomerTaxBillTemp.Find(tempID);
            if (ectbt != null)
            {
                if (ectbt.DueDate == null)
                {
                    //처음 클릭시에는 익월 20일로 설정
                    var setDate = Convert.ToDateTime(DateTime.Now.AddMonths(1).ToString("yyyy-MM") + "-20");
                    ectbt.DueDate = setDate;
                }
                else {
                    ectbt.DueDate = dueDate;
                }
                _db.Entry(ectbt).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public void ChangeAccountingDate(long tempID, DateTime accountingDate) {
            var ectbt = _db.ExpTaxBillTemp.Find(tempID);
            if (ectbt != null)
            {
                ectbt.AccountingDate = accountingDate;

                var dueDate = GetMonthDueDateManageByMonth(accountingDate);
                if (dueDate == null)
                {
                    //2021-12-30 : 지급요청일은 회계일자 기준으로 익월 20일
                    dueDate = Convert.ToDateTime(ectbt.AccountingDate.Value.AddMonths(1).ToString("yyyy-MM") + "-20");
                }
                ectbt.DueDate = dueDate;

                _db.Entry(ectbt).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public IQueryable<ExpTaxList> GetExpTaxBills() {
            var etls = _db.ExpTaxList.OrderByDescending(m => m.WriteDateTime).AsQueryable();
            return etls;
        }

        public List<long> GetExpTaxBillTempIDsByAccountCode(int accountID) {
            var ids = _db.ExpTaxBillTemp.Where(m => m.ExpTempAccount.AccountID == accountID && m.ExpTempAccount.TempType == 4).Select(m => m.ExpTaxListID).ToList();
            return ids;
        }

        public void AddExpTaxBillTemp(int accountID, int tempType, long[] idKey,int corpID) {
            var eta = _db.ExpTempAccount.Where(m => m.AccountID == accountID && m.TempType == tempType).FirstOrDefault();
            if (eta == null)
            {
                //TempType 0:일반/법인, 1:출장 경비기안구문
                ExpTempAccount etaNew = new ExpTempAccount
                {
                    AccountID = accountID,
                    TempType = tempType
                };
                eta = etaNew;
                _db.ExpTempAccount.Add(eta);
                _db.SaveChanges();
            }

            //선택항목을 콜러(customDoc5)를 이용해서 Temp DB에 저장
            foreach (var id in idKey)
            {
                var taxBill = _db.ExpTaxList.Find(id);
                if (taxBill != null)
                {
                    if (taxBill.TaxStatus == 10)
                    {

                        var account = _db.Account.Find(accountID);//직원의 코스트 센터값을 기본값으로 설정함
                        //추가개발건 : 2021-05-18 직원의 디폴트 CostCenterID가 해당 사업UNIT가 아닌경우에는 1 <<<< Select 처리

                        var corp = _db.ApprovalCorporation.Find(corpID);
                        var chk = _db.ExpCostCenter.Where(m => m.DTBUSINESSUNIT == corp.Name && m.ID == account.CostCenterID).Any();
                        var costcenterID = 1;
                        if (chk)
                        {
                            costcenterID = (int)account.CostCenterID;
                        }
                        var dueDate = GetMonthDueDateManageByMonth(taxBill.WriteDateTime);
                        if (dueDate == null)
                        {
                            //2021-12-30 : 지급요청일은 회계일자 기준으로 익월 20일
                            dueDate = Convert.ToDateTime(taxBill.WriteDateTime.AddMonths(1).ToString("yyyy-MM") + "-20");
                        }
                        ExpTaxBillTemp etbt = new ExpTaxBillTemp
                        {
                            TempAccountID = eta.ID,
                            ExpTaxListID = id,
                            ExpStandRemarkID = 1,
                            ExpAccountID = 1,
                            ExpCustomerID = 1,
                            Memo = "",
                            SupplyAmt = taxBill.SupplyAmt,
                            Vat = taxBill.Vat,
                            TotalAmt = taxBill.TotalAmt,
                            ExpCostCenterID = costcenterID,
                            AccountingDate = taxBill.WriteDateTime,
                            DueDate = dueDate
                        };

                        if (taxBill.ExpCustomerID != 0 && taxBill.ExpCustomerID != null) {
                            etbt.ExpCustomerID = (int)taxBill.ExpCustomerID;
                        }

                        _db.ExpTaxBillTemp.Add(etbt);
                        _db.SaveChanges();
                    }
                }

            }
        }

        public void EditExpTaxBillTempStandRemarkAll(int standID, long[] idKey, long?[] idKey2) {
            //2021-10-20 : 적요 일괄적용 기능 추가
            if (idKey != null) {
                foreach (var tempID in idKey)
                {
                    var etbt = _db.ExpTaxBillTemp.Find(tempID);
                    if (etbt != null)
                    {
                        etbt.ExpStandRemarkID = standID;
                        etbt.PLCategory = null;   // 2026-12-07 적요가 바뀌면 손익범주는 기본값/선택안내부터 다시

                        var se = _db.ExpStandRemark.Find(standID);

                        //2021-04-29 추가개발건 : 세금계산서는 적요의 면세/과세에 종속되지 않는다. 세금계산서 부가세 그대로 적용해야함

                        //전자세금계산서는 무조건 한화임
                        etbt.TotalAmt = Math.Round(etbt.TotalAmt, MidpointRounding.AwayFromZero);
                        etbt.Vat = Math.Round(etbt.Vat, MidpointRounding.AwayFromZero);
                        etbt.SupplyAmt = etbt.TotalAmt - etbt.Vat;

                        //선택된 적요의 차변값(ExpAccount)을 적용
                        var chkExpAccount = se.ExpAccountStandRemark.FirstOrDefault();
                        if (chkExpAccount != null)
                        {
                            etbt.ExpAccountID = chkExpAccount.ExpAccountID;
                        }

                        _db.Entry(etbt).State = EntityState.Modified;
                        _db.SaveChanges();
                    }
                }
            }

            if (idKey2 != null) {
                foreach (var tempID in idKey2) {
                    if (tempID != null) {
                        var ectbt = _db.ExpCustomerTaxBillTemp.Find(tempID);
                        if (ectbt != null)
                        {
                            ectbt.ExpStandRemarkID = standID;
                        ectbt.PLCategory = null;   // 2026-12-07 적요가 바뀌면 손익범주는 기본값/선택안내부터 다시
                            var se = _db.ExpStandRemark.Find(standID);

                            //부가가치세 재계산 해야함 : 2021-04-29 추가개발건
                            if (ectbt.ExchangeAmt != 0)
                            {
                                var currency = ectbt.ExpCurrency;
                                if (currency.Code == "KRW")
                                {
                                    ectbt.ExchangeRate = 1;
                                    ectbt.TotalAmt = ectbt.ExchangeAmt;
                                }
                                else
                                {
                                    var curRate = ectbt.ExchangeRate;
                                    if (curRate != 1)
                                    {
                                        var reAmo = ectbt.ExchangeAmt * curRate;
                                        ectbt.TotalAmt = Math.Truncate(reAmo * 100) / 100;
                                    }
                                    else
                                    {
                                        ectbt.ExchangeRate = 1;
                                        ectbt.TotalAmt = ectbt.ExchangeAmt;
                                    }
                                }
                                if (se.VatRate == 0)
                                {
                                    ectbt.Vat = 0;
                                    ectbt.SupplyAmt = ectbt.TotalAmt;
                                }
                                else
                                {
                                    //외화금액을 부가세 포함 금액으로 변경
                                    decimal vatRe = (ectbt.TotalAmt * se.VatRate) / (100 + se.VatRate);
                                    vatRe = Math.Truncate(vatRe * 100) / 100;
                                    ectbt.Vat = vatRe;
                                    ectbt.SupplyAmt = ectbt.TotalAmt - ectbt.Vat;
                                }

                            }
                            else
                            {
                                if (se.VatRate == 0)
                                {
                                    ectbt.Vat = 0;
                                    ectbt.TotalAmt = ectbt.SupplyAmt;
                                }
                                else
                                {
                                    decimal vatRe = (ectbt.SupplyAmt * se.VatRate) / 100;
                                    vatRe = Math.Truncate(vatRe * 100) / 100;
                                    ectbt.Vat = vatRe;
                                    ectbt.TotalAmt = ectbt.SupplyAmt + ectbt.Vat;
                                }
                            }

                            //2020-05-18 법인의 통화가 원화일때 소수점 제외 처리한다.
                            if (ectbt.ExpStandRemark.ExpCompany.AccountingCurrency == "KRW")
                            {
                                ectbt.TotalAmt = Math.Round(ectbt.TotalAmt, MidpointRounding.AwayFromZero);
                                ectbt.Vat = Math.Round(ectbt.Vat, MidpointRounding.AwayFromZero);
                                ectbt.SupplyAmt = ectbt.TotalAmt - ectbt.Vat;
                            }

                            //선택된 적요의 차변값(ExpAccount)을 적용
                            var chkExpAccount = se.ExpAccountStandRemark.FirstOrDefault();
                            if (chkExpAccount != null)
                            {
                                ectbt.ExpAccountID = chkExpAccount.ExpAccountID;
                            }

                            _db.Entry(ectbt).State = EntityState.Modified;
                            _db.SaveChanges();
                        }
                    }
                }
            }


        }

        /// <summary>2026-12-07 손익범주 변경 (본인 작성 중 라인만, tempType 0 전자세금계산서 / 1 일반, 1 영업 / 2 투자 / 3 재무)</summary>
        public void Custom5DocChangePLCategoryTemp(int tempType, long tempID, int? plCategory, int accountID) {
            if (plCategory != null && (plCategory < 1 || plCategory > 3)) return;
            if (tempType == 0)
            {
                var etbt = _db.ExpTaxBillTemp.Find(tempID);
                if (etbt == null || etbt.ExpTempAccount == null || etbt.ExpTempAccount.AccountID != accountID) return;
                etbt.PLCategory = plCategory;
                _db.Entry(etbt).State = EntityState.Modified;
            }
            else
            {
                var ectbt = _db.ExpCustomerTaxBillTemp.Find(tempID);
                if (ectbt == null || ectbt.ExpTempAccount == null || ectbt.ExpTempAccount.AccountID != accountID) return;
                ectbt.PLCategory = plCategory;
                _db.Entry(ectbt).State = EntityState.Modified;
            }
            _db.SaveChanges();
        }

        public void EditExpTaxBillTempStandRemark(long tempID,int customType, int standID) {
            switch (customType) {
                case 0:
                    var etbt = _db.ExpTaxBillTemp.Find(tempID);
                    if (etbt != null)
                    {
                        etbt.ExpStandRemarkID = standID;
                        etbt.PLCategory = null;   // 2026-12-07 적요가 바뀌면 손익범주는 기본값/선택안내부터 다시
                        
                        var se = _db.ExpStandRemark.Find(standID);
                        
                        //2021-04-29 추가개발건 : 세금계산서는 적요의 면세/과세에 종속되지 않는다. 세금계산서 부가세 그대로 적용해야함

                        //전자세금계산서는 무조건 한화임
                        etbt.TotalAmt = Math.Round(etbt.TotalAmt, MidpointRounding.AwayFromZero);
                        etbt.Vat = Math.Round(etbt.Vat, MidpointRounding.AwayFromZero);
                        etbt.SupplyAmt = etbt.TotalAmt - etbt.Vat;

                        //선택된 적요의 차변값(ExpAccount)을 적용
                        var chkExpAccount = se.ExpAccountStandRemark.FirstOrDefault();
                        if (chkExpAccount != null)
                        {
                            etbt.ExpAccountID = chkExpAccount.ExpAccountID;
                        }

                        _db.Entry(etbt).State = EntityState.Modified;
                        _db.SaveChanges();
                    }
                    break;
                case 1:
                    var ectbt = _db.ExpCustomerTaxBillTemp.Find(tempID);
                    if (ectbt != null)
                    {
                        ectbt.ExpStandRemarkID = standID;
                        ectbt.PLCategory = null;   // 2026-12-07 적요가 바뀌면 손익범주는 기본값/선택안내부터 다시
                        var se = _db.ExpStandRemark.Find(standID);

                        //부가가치세 재계산 해야함 : 2021-04-29 추가개발건
                        if (ectbt.ExchangeAmt != 0)
                        {
                            var currency = ectbt.ExpCurrency;
                            if (currency.Code == "KRW")
                            {
                                ectbt.ExchangeRate = 1;
                                ectbt.TotalAmt = ectbt.ExchangeAmt;
                            }
                            else
                            {
                                var curRate = ectbt.ExchangeRate;
                                if (curRate != 1)
                                {
                                    var reAmo = ectbt.ExchangeAmt * curRate;
                                    ectbt.TotalAmt = Math.Truncate(reAmo * 100) / 100;
                                }
                                else
                                {
                                    ectbt.ExchangeRate = 1;
                                    ectbt.TotalAmt = ectbt.ExchangeAmt;
                                }
                            }
                            if (se.VatRate == 0)
                            {
                                ectbt.Vat = 0;
                                ectbt.SupplyAmt = ectbt.TotalAmt;
                            }
                            else
                            {
                                //외화금액을 부가세 포함 금액으로 변경
                                decimal vatRe = (ectbt.TotalAmt * se.VatRate) / (100 + se.VatRate);
                                vatRe = Math.Truncate(vatRe * 100) / 100;
                                ectbt.Vat = vatRe;
                                ectbt.SupplyAmt = ectbt.TotalAmt - ectbt.Vat;
                            }

                        }
                        else
                        {
                            if (se.VatRate == 0)
                            {
                                ectbt.Vat = 0;
                                ectbt.TotalAmt = ectbt.SupplyAmt;
                            }
                            else
                            {
                                decimal vatRe = (ectbt.SupplyAmt * se.VatRate) / 100;
                                vatRe = Math.Truncate(vatRe * 100) / 100;
                                ectbt.Vat = vatRe;
                                ectbt.TotalAmt = ectbt.SupplyAmt + ectbt.Vat;
                            }
                        }

                        //2020-05-18 법인의 통화가 원화일때 소수점 제외 처리한다.
                        if (ectbt.ExpStandRemark.ExpCompany.AccountingCurrency == "KRW")
                        {
                            ectbt.TotalAmt = Math.Round(ectbt.TotalAmt, MidpointRounding.AwayFromZero);
                            ectbt.Vat = Math.Round(ectbt.Vat, MidpointRounding.AwayFromZero);
                            ectbt.SupplyAmt = ectbt.TotalAmt - ectbt.Vat;
                        }

                        //선택된 적요의 차변값(ExpAccount)을 적용
                        var chkExpAccount = se.ExpAccountStandRemark.FirstOrDefault();
                        if (chkExpAccount != null)
                        {
                            ectbt.ExpAccountID = chkExpAccount.ExpAccountID;
                        }

                        _db.Entry(ectbt).State = EntityState.Modified;
                        _db.SaveChanges();
                    }
                    break;
            }
            
        }

        public void EditExpTaxBillTempExpAccount(long tempID, int customType, int expAccountID) {
            switch (customType) {
                case 0:
                    var etbt = _db.ExpTaxBillTemp.Find(tempID);
                    if (etbt != null)
                    {
                        etbt.ExpAccountID = expAccountID;
                        //선택된 적요의 차변값(ExpAccount)을 적용
                        _db.Entry(etbt).State = EntityState.Modified;
                        _db.SaveChanges();
                    }
                    break;
                case 1:
                    var ectbt = _db.ExpCustomerTaxBillTemp.Find(tempID);
                    if (ectbt != null)
                    {
                        ectbt.ExpAccountID = expAccountID;
                        //선택된 적요의 차변값(ExpAccount)을 적용
                        _db.Entry(ectbt).State = EntityState.Modified;
                        _db.SaveChanges();
                    }
                    break;
            }
            
        }

        public void DeleteExpTaxBillTemp(long tempID, int customType) {
            switch (customType) {
                case 0:
                    var etbt = _db.ExpTaxBillTemp.Find(tempID);
                    _db.ExpTaxBillTemp.Remove(etbt);
                    _db.SaveChanges();
                    break;
                case 1:
                    var ectbt = _db.ExpCustomerTaxBillTemp.Find(tempID);
                    _db.ExpCustomerTaxBillTemp.Remove(ectbt);
                    _db.SaveChanges();
                    break;
            }
        }

        public void EditExpTaxBillTemp(long tempID, int custID, int customType) {
            switch (customType)
            {
                case 0:
                    var etbt = _db.ExpTaxBillTemp.Find(tempID);
                    if (etbt != null)
                    {
                        etbt.ExpCustomerID = custID;
                        _db.Entry(etbt).State = EntityState.Modified;
                        _db.SaveChanges();
                    }
                    break;
                case 1:
                    var ectbt = _db.ExpCustomerTaxBillTemp.Find(tempID);
                    if (ectbt != null)
                    {
                        ectbt.ExpCustomerID = custID;
                        _db.Entry(ectbt).State = EntityState.Modified;
                        _db.SaveChanges();
                    }
                    break;
            }
        }

        public void EditExpTaxBillTempCostCenter(long tempID, int temp, int costID)
        {
            //temp에 따라서 처리
            if(temp == 0)
            {
                var etbt = _db.ExpTaxBillTemp.Find(tempID);
                if (etbt != null)
                {
                    etbt.ExpCostCenterID = costID;
                    _db.Entry(etbt).State = EntityState.Modified;
                    _db.SaveChanges();
                }
            }
            else
            {
                var etbt = _db.ExpCustomerTaxBillTemp.Find(tempID);
                if (etbt != null)
                {
                    etbt.ExpCostCenterID = costID;
                    _db.Entry(etbt).State = EntityState.Modified;
                    _db.SaveChanges();
                }
            }

           
        }

        public void ExpTaxBillTempChangeMemo(int customType, long tempID, string memo) {
            switch (customType)
            {
                case 0:
                    var etbt = _db.ExpTaxBillTemp.Find(tempID);
                    if (etbt != null)
                    {
                        etbt.Memo = memo;
                        _db.Entry(etbt).State = EntityState.Modified;
                        _db.SaveChanges();
                    }
                    break;
                case 1:
                    var ectbt = _db.ExpCustomerTaxBillTemp.Find(tempID);
                    if (ectbt != null)
                    {
                        ectbt.Memo = memo;
                        _db.Entry(ectbt).State = EntityState.Modified;
                        _db.SaveChanges();
                    }
                    break;
            }
        }

        public void ExpTaxBillTempChangeCustomTaxBillTemp(string flag, long tempID, string textVal, decimal amo) {
            var ectbt = _db.ExpCustomerTaxBillTemp.Find(tempID);
            if (ectbt != null)
            {
                switch (flag)
                {
                    case "suplyAmo":
                        ectbt.SupplyAmt = amo;
                        var se = _db.ExpStandRemark.Find(ectbt.ExpStandRemarkID);
                        //부가세를 재계산 해야함 : 2021-04-30 추가개발건
                        if (se.VatRate == 0)
                        {
                            ectbt.Vat = 0;
                            ectbt.TotalAmt = ectbt.SupplyAmt;
                        }
                        else
                        {
                            decimal vatRe = (ectbt.SupplyAmt * se.VatRate) / 100;
                            vatRe = Math.Truncate(vatRe * 100) / 100;
                            ectbt.Vat = vatRe;
                            ectbt.TotalAmt = ectbt.SupplyAmt + ectbt.Vat;
                        }

                        //2020-05-18 법인의 통화가 원화일때 소수점 제외 처리한다.
                        if (ectbt.ExpStandRemark.ExpCompany.AccountingCurrency == "KRW")
                        {
                            ectbt.SupplyAmt = Math.Round(ectbt.SupplyAmt, MidpointRounding.AwayFromZero);
                            ectbt.Vat = Math.Round(ectbt.Vat, MidpointRounding.AwayFromZero);
                            ectbt.TotalAmt = ectbt.SupplyAmt + ectbt.Vat;
                        }

                        _db.Entry(ectbt).State = EntityState.Modified;
                        _db.SaveChanges();
                        break;
                    case "vat":
                        ectbt.Vat = amo;
                        ectbt.TotalAmt = ectbt.SupplyAmt + ectbt.Vat;

                        //2020-05-18 법인의 통화가 원화일때 소수점 제외 처리한다.
                        if (ectbt.ExpStandRemark.ExpCompany.AccountingCurrency == "KRW")
                        {
                            ectbt.SupplyAmt = Math.Round(ectbt.SupplyAmt, MidpointRounding.AwayFromZero);
                            ectbt.Vat = Math.Round(ectbt.Vat, MidpointRounding.AwayFromZero);
                            ectbt.TotalAmt = ectbt.SupplyAmt + ectbt.Vat;
                        }

                        _db.Entry(ectbt).State = EntityState.Modified;
                        _db.SaveChanges();
                        break;
                    case "pubNum":
                        ectbt.NTSSendKey = textVal;
                        _db.Entry(ectbt).State = EntityState.Modified;
                        _db.SaveChanges();
                        break;
                    case "sector":
                        ectbt.ExpSector = textVal;
                        _db.Entry(ectbt).State = EntityState.Modified;
                        _db.SaveChanges();
                        break;
                }
            }
            
        }

        public void Custom5DocChangeCurrency(long tempID, int curID)
        {
            var ectbt = _db.ExpCustomerTaxBillTemp.Find(tempID);

            ectbt.ExpCurrencyID = curID;
            var currency = _db.ExpCurrency.Find(curID);
            if (currency.Code == "KRW")
            {
                ectbt.ExchangeRate = 1;
                ectbt.TotalAmt = ectbt.ExchangeAmt;
            }
            else
            {
                //증빙일자 기준의 직전 환율로 처리한다.
                var dDate = ectbt.PublicationDate;
                var curRate = _db.ExpExchangeRate.Where(m => m.ExpCurrencyID == ectbt.ExpCurrencyID && m.FromDate <= dDate).OrderByDescending(m => m.FromDate).FirstOrDefault();
                if (curRate != null)
                {
                    ectbt.ExchangeRate = curRate.ExchangeRate;
                    var reAmo = ectbt.ExchangeAmt * curRate.ExchangeRate;

                    ectbt.TotalAmt = Math.Truncate(reAmo * 100) / 100;
                }
                else
                {
                    ectbt.ExchangeRate = 1;
                    ectbt.TotalAmt = ectbt.ExchangeAmt;
                }
            }

            //적요의 부가세 계산해서 Vat, Total Amo 재설정
            var se = _db.ExpStandRemark.Find(ectbt.ExpStandRemarkID);
            if (se.VatRate == 0)
            {
                ectbt.Vat = 0;
                ectbt.SupplyAmt = ectbt.TotalAmt;
            }
            else
            {
                decimal vatRe = (ectbt.TotalAmt * se.VatRate) / (100 + se.VatRate);

                vatRe = Math.Truncate(vatRe * 100) / 100;
                ectbt.Vat = vatRe;
                ectbt.SupplyAmt = ectbt.TotalAmt - ectbt.Vat;
            }

            //법인의 통화가 원화일때 소수점 제외 처리한다.
            if (se.ExpCompany.AccountingCurrency == "KRW")
            {
                ectbt.TotalAmt = Math.Round(ectbt.TotalAmt, MidpointRounding.AwayFromZero);
                ectbt.Vat = Math.Round(ectbt.Vat, MidpointRounding.AwayFromZero);
                ectbt.SupplyAmt = ectbt.TotalAmt - ectbt.Vat;
            }

            _db.Entry(ectbt).State = EntityState.Modified;
            _db.SaveChanges();

        }

        public void Custom5DocChangeCurrencyRate(long tempID, decimal rate) {
            var ectbt = _db.ExpCustomerTaxBillTemp.Find(tempID);
            if (rate < 0)
            {
                //절대값 처리
                rate = rate * -1;
            }

            var currency = ectbt.ExpCurrency;
            if (currency.Code == "KRW")
            {
                ectbt.ExchangeRate = 1;
                ectbt.TotalAmt = ectbt.ExchangeAmt;
            }
            else
            {
                ectbt.ExchangeRate = rate;
                var reAmo = ectbt.ExchangeAmt * rate;
                ectbt.TotalAmt = Math.Truncate(reAmo * 100) / 100;
            }

            //적요의 부가세 계산해서 Vat, Total Amo 재설정
            var se = _db.ExpStandRemark.Find(ectbt.ExpStandRemarkID);
            if (se.VatRate == 0)
            {
                ectbt.Vat = 0;
                ectbt.SupplyAmt = ectbt.TotalAmt;
            }
            else
            {
                decimal vatRe = (ectbt.TotalAmt * se.VatRate) / (100 + se.VatRate);
                vatRe = Math.Truncate(vatRe * 100) / 100;
                ectbt.Vat = vatRe;
                ectbt.SupplyAmt = ectbt.TotalAmt - ectbt.Vat;
            }

            //법인의 통화가 원화일때 소수점 제외 처리한다.
            if (se.ExpCompany.AccountingCurrency == "KRW")
            {
                ectbt.TotalAmt = Math.Round(ectbt.TotalAmt, MidpointRounding.AwayFromZero);
                ectbt.Vat = Math.Round(ectbt.Vat, MidpointRounding.AwayFromZero);
                ectbt.SupplyAmt = ectbt.TotalAmt - ectbt.Vat;
            }

            _db.Entry(ectbt).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public void Custom5DocChangeExchangeAmt(long tempID, decimal exchangeAmt) {
            var ectbt = _db.ExpCustomerTaxBillTemp.Find(tempID);

            if (exchangeAmt < 0)
            {
                //절대값 처리
                exchangeAmt = exchangeAmt * -1;
            }

            ectbt.ExchangeAmt = exchangeAmt;

            var currency = ectbt.ExpCurrency;
            if (currency.Code == "KRW")
            {
                ectbt.ExchangeRate = 1;
                ectbt.TotalAmt = exchangeAmt;
            }
            else
            {
                var curRate = ectbt.ExchangeRate;
                if (curRate != 1)
                {
                    var reAmo = ectbt.ExchangeAmt * curRate;
                    ectbt.TotalAmt = Math.Truncate(reAmo * 100) / 100;
                }
                else
                {
                    ectbt.ExchangeRate = 1;
                    ectbt.TotalAmt = ectbt.ExchangeAmt;
                }
            }

            //적요의 부가세 계산해서 Vat, Total Amo 재설정
            var se = _db.ExpStandRemark.Find(ectbt.ExpStandRemarkID);
            if (se.VatRate == 0)
            {
                ectbt.Vat = 0;
                ectbt.SupplyAmt = ectbt.TotalAmt;
            }
            else
            {
                decimal vatRe = (ectbt.TotalAmt * se.VatRate) / (100 + se.VatRate);
                vatRe = Math.Truncate(vatRe * 100) / 100;
                ectbt.Vat = vatRe;
                ectbt.SupplyAmt = ectbt.TotalAmt - ectbt.Vat;
            }

            //법인의 통화가 원화일때 소수점 제외 처리한다.
            if (se.ExpCompany.AccountingCurrency == "KRW")
            {
                ectbt.TotalAmt = Math.Round(ectbt.TotalAmt, MidpointRounding.AwayFromZero);
                ectbt.Vat = Math.Round(ectbt.Vat, MidpointRounding.AwayFromZero);
                ectbt.SupplyAmt = ectbt.TotalAmt - ectbt.Vat;
            }

            _db.Entry(ectbt).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public List<ExpTaxBillTemp> GetExpTaxBillTempsByAccountCode(int accountID) {
            var etbts = _db.ExpTaxBillTemp.Where(m => m.ExpTempAccount.AccountID == accountID).OrderBy(m => m.ID).ToList();
            return etbts;
        }
        public List<ExpCustomerTaxBillTemp> GetExpCustomerTaxBillTempsByAccountCode(int accountID) {
            var ectbts = _db.ExpCustomerTaxBillTemp.Where(m => m.ExpTempAccount.AccountID == accountID).OrderBy(m => m.ID).ToList();
            return ectbts;
        }

        public int CheckValidationExpTaxBill(int accountID, int corpID)
        {
            int result = 0;
            //공급가, 적요, 비용계정과목, 구매처, 발행번호
            var etbts = _db.ExpTaxBillTemp.Where(m => m.ExpTempAccount.AccountID == accountID).ToList();
            var ectbts = _db.ExpCustomerTaxBillTemp.Where(m => m.ExpTempAccount.AccountID == accountID).ToList();

            if (etbts.Count() == 0 && ectbts.Count() == 0)
            {
                result = 6;
                return result;
            }
            var ac = _db.ApprovalCorporation.Find(corpID);

            // 2026-12-07 손익범주: 팝업 사용 적요의 손익계정 라인은 선택필수
            var plPopupIDs = _db.ExpStandRemarkPLPopup.Where(m => m.UsePopup).Select(m => m.ExpStandRemarkID).ToList();
            var plSettings = ExpReviewRepo.GetPLAccountSettings(_db);
            if (etbts.Any(m => m.PLCategory == null && plPopupIDs.Contains(m.ExpStandRemarkID) && ExpReviewRepo.IsPLStandRemark(plSettings, m.ExpStandRemarkID))
                || ectbts.Any(m => m.PLCategory == null && plPopupIDs.Contains(m.ExpStandRemarkID) && ExpReviewRepo.IsPLStandRemark(plSettings, m.ExpStandRemarkID)))
            {
                result = 19;
                return result;
            }

            foreach (var item in etbts)
            {
                if (result == 0)
                {
                    if (item.ExpStandRemarkID == 1)
                    {
                        result = 2;
                        return result;
                    }

                    if (item.ExpAccountID == 1)
                    {
                        result = 3;
                        return result;
                    }

                    if (item.ExpCustomerID == 1)
                    {
                        result = 4;
                        return result;
                    }


                    if (item.ExpCostCenterID == 1)
                    {
                        result = 7;
                        return result;
                    }

                    if (item.ExpCostCenter.DTBUSINESSUNIT != ac.Name)
                    {
                        result = 18;
                        return result;
                    }


                    if (item.AccountingDate == null)
                    {
                        result = 8;
                        return result;
                    }

                    //부가세 면세 이면서 부가세가 있을 경우
                    if (item.ExpStandRemark.ExpVatCategory.Category == "P06")
                    {
                        if (item.ExpTaxList.Vat != 0)
                        {
                            result = 15;
                            return result;
                        }
                    }
                }
            }

            foreach (var item in ectbts)
            {
                if (result == 0)
                {
                    if (item.SupplyAmt == 0)
                    {
                        result = 1;
                        return result;
                    }

                    if (item.ExpStandRemarkID == 1)
                    {
                        result = 2;
                        return result;
                    }

                    if (item.ExpAccountID == 1)
                    {
                        result = 3;
                        return result;
                    }

                    if (item.ExpCustomerID == 1)
                    {
                        result = 4;
                        return result;
                    }

                    if (string.IsNullOrEmpty(item.NTSSendKey))
                    {
                        result = 5;
                        return result;
                    }

                    if (item.ExpCostCenterID == 1)
                    {
                        result = 7;
                        return result;
                    }

                    if (item.ExpCostCenter.DTBUSINESSUNIT != ac.Name)
                    {
                        result = 18;
                        return result;
                    }

                    if (item.AccountingDate == null)
                    {
                        result = 8;
                        return result;
                    }

                    if (item.DueDate == null)
                    {
                        result = 16;
                        return result;
                    }

                    //부가세 면세 이면서 부가세가 있을 경우
                    if (item.ExpStandRemark.ExpVatCategory.Category == "P06")
                    {
                        if (item.Vat != 0)
                        {
                            result = 15;
                            return result;
                        }
                    }
                }
            }

            return result;
        }

        //public int CheckValidationExpTaxBill(int accountID)
        //{
        //    int result = 0;
        //    //공급가, 적요, 비용계정과목, 구매처, 발행번호
        //    var etbts = _db.ExpTaxBillTemp.Where(m => m.ExpTempAccount.AccountID == accountID).ToList();
        //    var ectbts = _db.ExpCustomerTaxBillTemp.Where(m => m.ExpTempAccount.AccountID == accountID).ToList();

        //    if (etbts.Count() == 0 && ectbts.Count() == 0)
        //    {
        //        result = 6;
        //        return result;
        //    }

        //    foreach (var item in etbts)
        //    {
        //        if (result == 0)
        //        {
        //            if (item.ExpStandRemarkID == 1)
        //            {
        //                result = 2;
        //                return result;
        //            }

        //            if (item.ExpAccountID == 1)
        //            {
        //                result = 3;
        //                return result;
        //            }

        //            if (item.ExpCustomerID == 1)
        //            {
        //                result = 4;
        //                return result;
        //            }

        //            if (item.ExpCostCenterID == 1)
        //            {
        //                result = 7;
        //                return result;
        //            }

        //            if (item.AccountingDate == null)
        //            {
        //                result = 8;
        //                return result;
        //            }

        //            //부가세 면세 이면서 부가세가 있을 경우
        //            if (item.ExpStandRemark.ExpVatCategory.Category == "P06")
        //            {
        //                if (item.ExpTaxList.Vat != 0)
        //                {
        //                    result = 15;
        //                    return result;
        //                }
        //            }
        //        }
        //    }

        //    foreach (var item in ectbts)
        //    {
        //        if (result == 0)
        //        {
        //            if (item.SupplyAmt == 0)
        //            {
        //                result = 1;
        //                return result;
        //            }

        //            if (item.ExpStandRemarkID == 1)
        //            {
        //                result = 2;
        //                return result;
        //            }

        //            if (item.ExpAccountID == 1)
        //            {
        //                result = 3;
        //                return result;
        //            }

        //            if (item.ExpCustomerID == 1)
        //            {
        //                result = 4;
        //                return result;
        //            }

        //            if (string.IsNullOrEmpty(item.NTSSendKey))
        //            {
        //                result = 5;
        //                return result;
        //            }

        //            if (item.ExpCostCenterID == 1)
        //            {
        //                result = 7;
        //                return result;
        //            }

        //            if (item.AccountingDate == null)
        //            {
        //                result = 8;
        //                return result;
        //            }

        //            if (item.DueDate == null)
        //            {
        //                result = 16;
        //                return result;
        //            }

        //            //부가세 면세 이면서 부가세가 있을 경우
        //            if (item.ExpStandRemark.ExpVatCategory.Category == "P06")
        //            {
        //                if (item.Vat != 0)
        //                {
        //                    result = 15;
        //                    return result;
        //                }
        //            }
        //        }
        //    }

        //    return result;
        //}

        public ExpApprovalCostCenter GetExpApprovalCostCenterByDocumentCode(long docID) {
            var eacc = _db.ExpApprovalCostCenter.Where(m => m.ApprovalDocumentID == docID).FirstOrDefault();
            return eacc;
        }

        public ExpCostCenter GetExpCostCenterByCode(int expCostCenterID) {
            var ecc = _db.ExpCostCenter.Find(expCostCenterID);
            return ecc;
        }

        public int GetExpTaxListCount() {
            var count = _db.ExpTaxList.Count();
            return count;
        }

        public void ChangeCorporation(int accountID, long? docID) {
            var etbts = _db.ExpTaxBillTemp.Where(m => m.ExpTempAccount.AccountID == accountID).OrderBy(m => m.ID).ToList();
            if (etbts.Count() > 0)
            {
                _db.ExpTaxBillTemp.RemoveRange(etbts);
            }

            if (docID != null)
            {
                int etaID = 0;
                var eta = _db.ExpTempAccount.Where(m => m.AccountID == accountID).FirstOrDefault();
                if (eta != null)
                {
                    etaID = eta.ID;
                }
                var etbs = _db.ExpTaxBill.Where(m => m.ApprovalDocumentID == docID).OrderBy(m => m.ID).ToList();
                foreach (var etb in etbs)
                {
                    ExpTaxBillTemp egct = new ExpTaxBillTemp
                    {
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
                        PLCategory = etb.PLCategory   // 2026-12-07 기존 손익범주 유지
                    };

                    _db.ExpTaxBillTemp.Add(egct);
                }
                _db.SaveChanges();
            }

            var ectbts= _db.ExpCustomerTaxBillTemp.Where(m => m.ExpTempAccount.AccountID == accountID).OrderBy(m => m.ID).ToList();
            foreach (var item in ectbts) {
                item.ExpCostCenterID = 1;
                item.ExpAccountID = 1;
                item.ExpStandRemarkID = 1;
                _db.Entry(item).State = EntityState.Modified;
            }
            _db.SaveChanges();

        }


        public DateTime? GetMonthDueDateManageByMonth(DateTime strDate)
        {
            try
            {
                strDate = strDate.Date;
                var mdls = _db.MonthDueDateManage.Where(m => m.PerMonth >= strDate && m.UseYn).OrderBy(m => m.PerMonth).ToList();

                foreach (var pDate in mdls)
                {
                    if (pDate.DueDate1 != null)
                    {
                        if (pDate.DueDate1 > AddWorkDays(strDate,7))
                        {
                            return pDate.DueDate1;
                        }
                    }
                    if (pDate.DueDate2 != null)
                    {
                        if (pDate.DueDate2 > AddWorkDays(strDate, 7))
                        {
                            return pDate.DueDate2;
                        }
                    }
                    if (pDate.DueDate3 != null)
                    {
                        if (pDate.DueDate3 > AddWorkDays(strDate, 7))
                        {
                            return pDate.DueDate3;
                        }
                    }
                    if (pDate.DueDate4 != null)
                    {
                        if (pDate.DueDate4 > AddWorkDays(strDate, 7))
                        {
                            return pDate.DueDate4;
                        }
                    }
                    if (pDate.DueDate5 != null)
                    {
                        if (pDate.DueDate5 > AddWorkDays(strDate, 7))
                        {
                            return pDate.DueDate5;
                        }
                    }
                    if (pDate.DueDate6 != null)
                    {
                        if (pDate.DueDate6 > AddWorkDays(strDate, 7))
                        {
                            return pDate.DueDate6;
                        }
                    }
                    if (pDate.DueDate7 != null)
                    {
                        if (pDate.DueDate7 > AddWorkDays(strDate, 7))
                        {
                            return pDate.DueDate7;
                        }
                    }
                    if (pDate.DueDate8 != null)
                    {
                        if (pDate.DueDate8 > AddWorkDays(strDate, 7))
                        {
                            return pDate.DueDate8;
                        }
                    }
                    if (pDate.DueDate9 != null)
                    {
                        if (pDate.DueDate9 > AddWorkDays(strDate, 7))
                        {
                            return pDate.DueDate9;
                        }
                    }
                    if (pDate.DueDate10 != null)
                    {
                        if (pDate.DueDate10 > AddWorkDays(strDate, 7))
                        {
                            return pDate.DueDate10;
                        }
                    }
                }
            }
            catch { }
            return null;
        }


        public void TaxBillTempChangeDueDate(long tempID, DateTime dueDate)
        {
            var etbt = _db.ExpTaxBillTemp.Find(tempID);
            if (etbt != null)
            {
                etbt.DueDate = dueDate;
                _db.Entry(etbt).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }


        public DateTime AddWorkDays( DateTime date, int workingDays)
        {
            int direction = workingDays < 0 ? -1 : 1;
            DateTime newDate = date;
            while (workingDays != 0)
            {
                newDate = newDate.AddDays(direction);
                if (newDate.DayOfWeek != DayOfWeek.Saturday &&
                    newDate.DayOfWeek != DayOfWeek.Sunday )
                {
                    workingDays -= direction;
                }
            }
            return newDate;
        }
    }
}
