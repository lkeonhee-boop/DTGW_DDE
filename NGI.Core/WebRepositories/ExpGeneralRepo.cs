using NGI.Core.Models;
using NGI.Core.ViewModels;
using NGI.Core.WebInterfaces;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.WebRepositories
{
    public class ExpGeneralRepo : IExpGeneral
    {
        protected GroupwareEntities _db;
        public ExpGeneralRepo(GroupwareEntities db)
        {
            _db = db;
        }

        public List<ExpGeneralCardTemp> GetExpGeneralCardTempAll(int accountID,int tempType) {
            //TempType 0:일반/법인, 1:출장 경비기안구문
            var egcts = _db.ExpGeneralCardTemp.Where(m => m.ExpTempAccount.AccountID == accountID && m.ExpTempAccount.TempType == tempType).OrderByDescending(m => m.ExpCardApvList.AppDate).ToList();
            return egcts;
        }

        public List<ExpGeneralTemp> GetExpGeneralTempAll(int accountID, int tempType) {
            //TempType 0:일반/법인, 1:출장 경비기안구문
            var egts = _db.ExpGeneralTemp.Where(m => m.ExpTempAccount.AccountID == accountID && m.ExpTempAccount.TempType == tempType).OrderBy(m => m.ExpDate).ToList();
            return egts;
        }

        public void ExpTempAccount(int accountID, List<int> tempTypes) {
            foreach (var tempType in tempTypes) {
                var chk = _db.ExpTempAccount.Where(m => m.AccountID == accountID && m.TempType == tempType).Any();
                if (!chk) {
                    ExpTempAccount eta = new ExpTempAccount { 
                        AccountID = accountID,
                        TempType = tempType
                    };
                    _db.ExpTempAccount.Add(eta);
                    _db.SaveChanges();
                }
            }
        }

        public IQueryable<ExpCardApvList> GetExpCardExpensesByAccountCode(int accountID) {

            //프로시저가 사용자와 작성자를 카드 사용일을 기준으로 분석하여 넣기로 약속되어 있음
            var ecals = _db.ExpCardApvList.Where(m => m.UserID == accountID || m.WriterID == accountID).OrderByDescending(m => m.AppDate).AsQueryable();
            return ecals;
        }

        public void AddGeneralCardTemp(int accountID,int tempType, long[] idKey, int corpID) {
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

            //var account = _db.Account.Find(accountID);//직원의 코스트 센터값을 기본값으로 설정함
            

            //선택항목을 콜러(customDoc1)를 이용해서 Temp DB에 저장
            foreach (var id in idKey) {
                var cardAdv = _db.ExpCardApvList.Find(id);
                if (cardAdv != null) {
                    if (cardAdv.ApvStatus == 10) {
                        var cardType = cardAdv.ExpCard.CardDiv;
                        int eit = 0;
                        if (cardType != "A")
                        {
                            eit = 1;
                        }

                        //UserID는 반드시 있게 됨, 추후 변경해야함
                        int userID = accountID;
                        if (cardAdv.UserID != 0) {
                            userID = cardAdv.UserID;
                        }

                        var accountingDate = cardAdv.AppDate;

                        //법인카드는 카드결제예정일이 지급요청일
                        
                        //2021-12-30 : 카드사용내역의 결제예정일을 지급요청일로
                        var dueDate = GetMonthDueDateManageByMonth(accountingDate);
                        if (dueDate == null || eit == 0)
                        {
                            dueDate = DateTime.ParseExact(cardAdv.Settdt, "yyyyMMdd", null);
                        }

                        ExpGeneralCardTemp egct = new ExpGeneralCardTemp
                        {
                            TempAccountID = eta.ID,
                            ExpInputType = eit,
                            ExpCardApvListID = id,
                            SupplyAmt = cardAdv.Splyamt.Value,
                            Vat = cardAdv.Vatamt.Value,
                            TotalAmt = cardAdv.Purchtot.Value,
                            AccountingDate = accountingDate,
                            DueDate = dueDate
                        };

                        //추가 개발건 : 카드 사용자의 코스트 센터값을 기본값으로 설정함.!(LKH)
                        var account = _db.Account.Find(userID);//직원의 코스트 센터값을 기본값으로 설정함

                        //추가개발건 : 2021-05-18 직원의 디폴트 CostCenterID가 해당 사업UNIT가 아닌경우에는 1 <<<< Select 처리
                        var corp = _db.ApprovalCorporation.Find(corpID);
                        var chk = _db.ExpCostCenter.Where(m => m.DTBUSINESSUNIT == corp.Name && m.ID == account.CostCenterID).Any();
                        var costcenterID = 1;
                        if (chk) {
                            costcenterID = (int)account.CostCenterID;
                        }
                        ExpGeneralCardDetailTemp egcdt = new ExpGeneralCardDetailTemp {
                            UserID = userID,
                            ExpStandRemarkID = 1,
                            ExpAccountID = 1,
                            ExpRemark = "",
                            ExpCostCenterID = costcenterID,
                            SupplyAmt = cardAdv.Splyamt.Value,
                            Vat = cardAdv.Vatamt.Value,
                            TotalAmt = cardAdv.Purchtot.Value
                        };
                        egct.ExpGeneralCardDetailTemp.Add(egcdt);

                        _db.ExpGeneralCardTemp.Add(egct);
                        _db.SaveChanges();
                    }
                }
                
            }
        }

        public List<long> GetExpGeneralCardTempsByAccountCode(int accountID, int tempType) {
            var ids = _db.ExpGeneralCardTemp.Where(m => m.ExpTempAccount.AccountID == accountID && m.ExpTempAccount.TempType == tempType).Select(m => m.ExpCardApvListID).ToList();
            return ids;
        }

        public void Custom1DocDeleteExpenseTemp(long id, int expenseType) {
            switch (expenseType) {
                case 0:
                    var temp0 = _db.ExpGeneralCardDetailTemp.Find(id);
                    var egctID = temp0.GeneralCardTempID;
                    if (temp0 != null) {
                        _db.ExpGeneralCardDetailTemp.Remove(temp0);
                        _db.SaveChanges();
                    }
                    //법인카드가 분할되어 있는 경우를 생각해서 자식의 숫자를 체크해서 더이상 자식이 존재하지 않으면 자신도 지워져야 한다.
                    var egct = _db.ExpGeneralCardTemp.Find(egctID);
                    if (egct != null) {
                        if (egct.ExpGeneralCardDetailTemp.Count() == 0) {
                            _db.ExpGeneralCardTemp.Remove(egct);
                            _db.SaveChanges();
                        }
                    }
                    break;
                case 1:
                    var temp1 = _db.ExpGeneralTemp.Find(id);
                    if (temp1 != null)
                    {
                        _db.ExpGeneralTemp.Remove(temp1);
                        _db.SaveChanges();
                    }
                    break;
            }
        }

        public void CustomAddGeneralExpenseList(int corpID, int accountID, int tempType) {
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

            var toDay = DateTime.Now;
            var account = _db.Account.Find(accountID);

            //추가개발건 : 2021-05-18 직원의 디폴트 CostCenterID가 해당 사업UNIT가 아닌경우에는 1 <<<< Select 처리
            var corp = _db.ApprovalCorporation.Find(corpID);
            var chk = _db.ExpCostCenter.Where(m => m.DTBUSINESSUNIT == corp.Name && m.ID == account.CostCenterID).Any();
            var costcenterID = 1;
            if (chk)
            {
                costcenterID = (int)account.CostCenterID;
            }

            //2021-12-30 : 지급요청일 추가, 회계일자 기준으로 익월 10일
            var dueDate = GetMonthDueDateManageByMonth(toDay);
            if (dueDate == null)
            {
               dueDate = Convert.ToDateTime(toDay.AddMonths(1).ToString("yyyy-MM") + "-10");
            }

            ExpGeneralTemp egt = new ExpGeneralTemp
            {
                TempAccountID = eta.ID,
                UserID = accountID,
                ExpStandRemarkID = 1,
                ExpAccountID = 1,
                ExpRemark = "",
                ExpCustomerID = 1,
                ExpDate = toDay,
                ExpCurrencyID = 1,
                ExchangeRate = 1,
                ExchangeAmt = 0,
                SupplyAmt = 0,
                Vat = 0,
                TotalAmt = 0,
                AppDate = toDay,
                ExpCostCenterID = costcenterID,
                BankName = account.BankName,
                BankAccount = account.BankAccount,
                AccountingDate = toDay,
                DueDate = dueDate
            };
            _db.ExpGeneralTemp.Add(egt);
            _db.SaveChanges();

        }

        public List<ExpCurrency> GetExpCurrencyAll() {
            var currencies = _db.ExpCurrency.OrderBy(m => m.ID).ToList();
            return currencies;
        }

        public void EditExpGeneralTempAccount(long tempID, int corpID, int temp, int accountID) {
            //일반인 경우 직원이 변경되면 계좌 정보를 변경해야 함, 코스트센터도 자신것으로 변경
            var account = _db.Account.Find(accountID);

            //추가개발건 : 2021-05-18 직원의 디폴트 CostCenterID가 해당 사업UNIT가 아닌경우에는 1 <<<< Select 처리
            var corp = _db.ApprovalCorporation.Find(corpID);
            var chk = _db.ExpCostCenter.Where(m => m.DTBUSINESSUNIT == corp.Name && m.ID == account.CostCenterID).Any();
            var costcenterID = 1;
            if (chk)
            {
                costcenterID = (int)account.CostCenterID;
            }

            switch (temp) {
                case 0:
                    var egct = _db.ExpGeneralCardDetailTemp.Find(tempID);
                    if (egct != null) {
                        egct.UserID = accountID;
                        egct.ExpCostCenterID = costcenterID;
                        _db.Entry(egct).State = EntityState.Modified;
                        _db.SaveChanges();
                    }
                    break;
                case 1:
                    var egt = _db.ExpGeneralTemp.Find(tempID);
                    if (egt != null)
                    {
                        egt.UserID = accountID;
                        egt.BankName = account.BankName;
                        egt.BankAccount = account.BankAccount;
                        egt.ExpCostCenterID = costcenterID;
                        _db.Entry(egt).State = EntityState.Modified;
                        _db.SaveChanges();
                    }
                    break;
            }
        }

        public IQueryable<ExpCostCenter> GetExpCostCentersUseAll() {
            var costCenters = _db.ExpCostCenter.Where(m => m.UseYn).OrderBy(m => m.Name).AsQueryable();
            return costCenters;
        }

        public void EditExpGeneralTempCostCenter(long tempID, int temp, int costID) {
            switch (temp)
            {
                case 0:
                    var egct = _db.ExpGeneralCardDetailTemp.Find(tempID);
                    if (egct != null)
                    {
                        egct.ExpCostCenterID = costID;
                        _db.Entry(egct).State = EntityState.Modified;
                        _db.SaveChanges();
                    }
                    break;
                case 1:
                    var egt = _db.ExpGeneralTemp.Find(tempID);
                    if (egt != null)
                    {
                        egt.ExpCostCenterID = costID;
                        _db.Entry(egt).State = EntityState.Modified;
                        _db.SaveChanges();
                    }
                    break;
            }
        }

        public void EditExpGeneralTempStandRemarkAll(int temp, int standID, long[] idKey) {
            //2021-10-20 적요 일괄적용
            //부가가치세 재계산 해야함
            //적요의 차변을 추가 적용해야함
            switch (temp) {
                case 0:
                    foreach (var tempID in idKey) {
                        var egct = _db.ExpGeneralCardDetailTemp.Find(tempID);
                        if (egct != null)
                        {
                            egct.ExpStandRemarkID = standID;
                            egct.PLCategory = null;   // 2026-12-04 적요가 바뀌면 손익범주는 기본값/선택안내부터 다시

                            var se = _db.ExpStandRemark.Find(standID);

                            //부가가치세 재계산 해야함 : 2021-04-29 추가개발건
                            if (se.VatRate == 0)
                            {
                                egct.Vat = 0;
                                egct.SupplyAmt = egct.TotalAmt;
                            }
                            else
                            {
                                decimal vatRe = (egct.TotalAmt * se.VatRate) / (100 + se.VatRate);
                                vatRe = Math.Truncate(vatRe);
                                egct.Vat = vatRe;
                                egct.SupplyAmt = egct.TotalAmt - egct.Vat;
                            }

                            egct.TotalAmt = Math.Round(egct.TotalAmt, MidpointRounding.AwayFromZero);
                            egct.Vat = Math.Round(egct.Vat, MidpointRounding.AwayFromZero);
                            egct.SupplyAmt = egct.TotalAmt - egct.Vat;

                            //선택된 적요의 차변값(ExpAccount)을 적용
                            var chkExpAccount = se.ExpAccountStandRemark.FirstOrDefault();
                            if (chkExpAccount != null)
                            {
                                egct.ExpAccountID = chkExpAccount.ExpAccountID;
                            }

                            _db.Entry(egct).State = EntityState.Modified;
                            _db.SaveChanges();
                        }
                    }
                    break;
                case 1:
                    foreach (var tempID in idKey) {
                        var egt = _db.ExpGeneralTemp.Find(tempID);
                        if (egt != null)
                        {
                            egt.ExpStandRemarkID = standID;
                            egt.PLCategory = null;   // 2026-12-04 적요가 바뀌면 손익범주는 기본값/선택안내부터 다시

                            //부가가치세 재계산 해야함
                            var se = _db.ExpStandRemark.Find(standID);

                            if (egt.ExchangeAmt != 0)
                            {
                                var currency = egt.ExpCurrency;
                                if (currency.Code == "KRW")
                                {
                                    egt.ExchangeRate = 1;

                                    //2020-05-18 외화금액을 부가세 포함 금액으로 변경
                                    //egt.SupplyAmt = exchangeAmt;
                                    egt.TotalAmt = egt.ExchangeAmt;
                                }
                                else
                                {
                                    var curRate = egt.ExchangeRate;
                                    if (curRate != 1)
                                    {
                                        var reAmo = egt.ExchangeAmt * curRate;

                                        //2020-05-18 외화금액을 부가세 포함 금액으로 변경
                                        //egt.SupplyAmt = Math.Truncate(reAmo * 100) / 100;
                                        egt.TotalAmt = Math.Truncate(reAmo * 100) / 100;
                                    }
                                    else
                                    {
                                        egt.ExchangeRate = 1;
                                        // 2020 - 05 - 18 외화금액을 부가세 포함 금액으로 변경
                                        //egt.SupplyAmt = egt.ExchangeAmt;
                                        egt.TotalAmt = egt.ExchangeAmt;
                                    }
                                }
                                if (se.VatRate == 0)
                                {
                                    egt.Vat = 0;
                                    //2020-05-18 외화금액을 부가세 포함 금액으로 변경
                                    //egt.TotalAmt = egt.SupplyAmt;
                                    egt.SupplyAmt = egt.TotalAmt;
                                }
                                else
                                {
                                    //2020-05-18 외화금액을 부가세 포함 금액으로 변경
                                    //decimal vatRe = (egt.SupplyAmt * se.VatRate) / 100;
                                    decimal vatRe = (egt.TotalAmt * se.VatRate) / (100 + se.VatRate);
                                    vatRe = Math.Truncate(vatRe * 100) / 100;
                                    egt.Vat = vatRe;
                                    // 2020 - 05 - 18 외화금액을 부가세 포함 금액으로 변경
                                    //egt.TotalAmt = egt.SupplyAmt + egt.Vat;
                                    egt.SupplyAmt = egt.TotalAmt - egt.Vat;
                                }

                            }
                            else
                            {
                                if (se.VatRate == 0)
                                {
                                    egt.Vat = 0;
                                    egt.TotalAmt = egt.SupplyAmt;
                                }
                                else
                                {
                                    decimal vatRe = (egt.SupplyAmt * se.VatRate) / 100;
                                    vatRe = Math.Truncate(vatRe * 100) / 100;
                                    egt.Vat = vatRe;
                                    egt.TotalAmt = egt.SupplyAmt + egt.Vat;
                                }
                            }

                            //2020-05-18 법인의 통화가 원화일때 소수점 제외 처리한다.
                            if (egt.ExpStandRemark.ExpCompany.AccountingCurrency == "KRW")
                            {
                                egt.TotalAmt = Math.Round(egt.TotalAmt, MidpointRounding.AwayFromZero);
                                egt.Vat = Math.Round(egt.Vat, MidpointRounding.AwayFromZero);
                                egt.SupplyAmt = egt.TotalAmt - egt.Vat;
                            }

                            //선택된 적요의 차변값(ExpAccount)을 적용
                            var chkExpAccount = se.ExpAccountStandRemark.FirstOrDefault();
                            if (chkExpAccount != null)
                            {
                                egt.ExpAccountID = chkExpAccount.ExpAccountID;
                            }

                            _db.Entry(egt).State = EntityState.Modified;
                            _db.SaveChanges();
                        }
                    }
                    break;
            }

        }
        public void EditExpGeneralTempStandRemark(long tempID, int temp, int standID) {
            //부가가치세 재계산 해야함
            //적요의 차변을 추가 적용해야함
            switch (temp)
            {
                case 0:
                    var egct = _db.ExpGeneralCardDetailTemp.Find(tempID);
                    if (egct != null)
                    {
                        egct.ExpStandRemarkID = standID;
                        egct.PLCategory = null;   // 2026-12-04 적요가 바뀌면 손익범주는 기본값/선택안내부터 다시

                        var se = _db.ExpStandRemark.Find(standID);

                        //부가가치세 재계산 해야함 : 2021-04-29 추가개발건
                        if (se.VatRate == 0)
                        {
                            egct.Vat = 0;
                            egct.SupplyAmt = egct.TotalAmt;
                        }
                        else {
                            decimal vatRe = (egct.TotalAmt * se.VatRate) / (100 + se.VatRate);
                            vatRe = Math.Truncate(vatRe);
                            egct.Vat = vatRe;
                            egct.SupplyAmt = egct.TotalAmt - egct.Vat;
                        }

                        egct.TotalAmt = Math.Round(egct.TotalAmt, MidpointRounding.AwayFromZero);
                        egct.Vat = Math.Round(egct.Vat, MidpointRounding.AwayFromZero);
                        egct.SupplyAmt = egct.TotalAmt - egct.Vat;

                        //선택된 적요의 차변값(ExpAccount)을 적용
                        var chkExpAccount = se.ExpAccountStandRemark.FirstOrDefault();
                        if (chkExpAccount != null)
                        {
                            egct.ExpAccountID = chkExpAccount.ExpAccountID;
                        }

                        _db.Entry(egct).State = EntityState.Modified;
                        _db.SaveChanges();
                    }
                    break;
                case 1:
                    var egt = _db.ExpGeneralTemp.Find(tempID);
                    if (egt != null)
                    {
                        egt.ExpStandRemarkID = standID;
                        egt.PLCategory = null;   // 2026-12-04 적요가 바뀌면 손익범주는 기본값/선택안내부터 다시

                        //부가가치세 재계산 해야함
                        var se = _db.ExpStandRemark.Find(standID);

                        if (egt.ExchangeAmt != 0)
                        {    
                            var currency = egt.ExpCurrency;
                            if (currency.Code == "KRW")
                            {
                                egt.ExchangeRate = 1;

                                //2020-05-18 외화금액을 부가세 포함 금액으로 변경
                                //egt.SupplyAmt = exchangeAmt;
                                egt.TotalAmt = egt.ExchangeAmt;
                            }
                            else
                            {
                                var curRate = egt.ExchangeRate;
                                if (curRate != 1)
                                {
                                    var reAmo = egt.ExchangeAmt * curRate;

                                    //2020-05-18 외화금액을 부가세 포함 금액으로 변경
                                    //egt.SupplyAmt = Math.Truncate(reAmo * 100) / 100;
                                    egt.TotalAmt = Math.Truncate(reAmo * 100) / 100;
                                }
                                else
                                {
                                    egt.ExchangeRate = 1;
                                    // 2020 - 05 - 18 외화금액을 부가세 포함 금액으로 변경
                                    //egt.SupplyAmt = egt.ExchangeAmt;
                                    egt.TotalAmt = egt.ExchangeAmt;
                                }
                            }
                            if (se.VatRate == 0)
                            {
                                egt.Vat = 0;
                                //2020-05-18 외화금액을 부가세 포함 금액으로 변경
                                //egt.TotalAmt = egt.SupplyAmt;
                                egt.SupplyAmt = egt.TotalAmt;
                            }
                            else
                            {
                                //2020-05-18 외화금액을 부가세 포함 금액으로 변경
                                //decimal vatRe = (egt.SupplyAmt * se.VatRate) / 100;
                                decimal vatRe = (egt.TotalAmt * se.VatRate) / (100 + se.VatRate);
                                vatRe = Math.Truncate(vatRe * 100) / 100;
                                egt.Vat = vatRe;
                                // 2020 - 05 - 18 외화금액을 부가세 포함 금액으로 변경
                                //egt.TotalAmt = egt.SupplyAmt + egt.Vat;
                                egt.SupplyAmt = egt.TotalAmt - egt.Vat;
                            }

                        }
                        else
                        {
                            if (se.VatRate == 0)
                            {
                                egt.Vat = 0;
                                egt.TotalAmt = egt.SupplyAmt;
                            }
                            else
                            {
                                decimal vatRe = (egt.SupplyAmt * se.VatRate) / 100;
                                vatRe = Math.Truncate(vatRe * 100) / 100;
                                egt.Vat = vatRe;
                                egt.TotalAmt = egt.SupplyAmt + egt.Vat;
                            }
                        }

                        //2020-05-18 법인의 통화가 원화일때 소수점 제외 처리한다.
                        if (egt.ExpStandRemark.ExpCompany.AccountingCurrency == "KRW")
                        {
                            egt.TotalAmt = Math.Round(egt.TotalAmt, MidpointRounding.AwayFromZero);
                            egt.Vat = Math.Round(egt.Vat, MidpointRounding.AwayFromZero);
                            egt.SupplyAmt = egt.TotalAmt - egt.Vat;
                        }

                        //선택된 적요의 차변값(ExpAccount)을 적용
                        var chkExpAccount = se.ExpAccountStandRemark.FirstOrDefault();
                        if (chkExpAccount != null) {
                            egt.ExpAccountID = chkExpAccount.ExpAccountID;
                        }

                        _db.Entry(egt).State = EntityState.Modified;
                        _db.SaveChanges();
                    }
                    break;
            }
        }

        public void EditExpGeneralTempExpAccount(long tempID, int temp, int expAccountID) {
            switch (temp)
            {
                case 0:
                    var egct = _db.ExpGeneralCardDetailTemp.Find(tempID);
                    if (egct != null)
                    {
                        egct.ExpAccountID = expAccountID;

                        _db.Entry(egct).State = EntityState.Modified;
                        _db.SaveChanges();
                    }
                    break;
                case 1:
                    var egt = _db.ExpGeneralTemp.Find(tempID);
                    if (egt != null)
                    {
                        egt.ExpAccountID = expAccountID;
                        
                        _db.Entry(egt).State = EntityState.Modified;
                        _db.SaveChanges();
                    }
                    break;
            }
        }

        public void EditExpGeneralTempCustomer(long tempID, int custID) {
            var egt = _db.ExpGeneralTemp.Find(tempID);
            if (egt != null)
            {
                egt.ExpCustomerID = custID;
                _db.Entry(egt).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public void Custom1DocChangeAppDateTemp(long tempID, DateTime appDate) {
            var egt = _db.ExpGeneralTemp.Find(tempID);
            if (egt != null)
            {
                egt.AppDate = appDate;
                _db.Entry(egt).State = EntityState.Modified;
                _db.SaveChanges();
            }

            //일자 변경 시 환율 재 처리
            try
            {
                Custom1DocChangeCurrency(tempID, egt.ExpCurrencyID);
            }
            catch
            {

            }
            
        }

        public void Custom1DocChangeAccountingDate(long tempID, DateTime accountingDate) {
            var egct = _db.ExpGeneralCardTemp.Find(tempID);
            if (egct != null)
            {
                egct.AccountingDate = accountingDate;
                if (egct.ExpInputType == 1)
                { 
                    var dueDate = GetMonthDueDateManageByMonth(accountingDate);
                    if (dueDate != null)
                    {
                        egct.DueDate = dueDate;
                    }
                }
                _db.Entry(egct).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public void Custom1DocChangeDueDate(long tempID, DateTime dueDate) {
            var egct = _db.ExpGeneralCardTemp.Find(tempID);
            if (egct != null)
            {
                //2021-12-30 : 기업형법인카드는 지급요청일 수정불가/ 개인형법인카드는 지급요청일 수정가능

                egct.DueDate = dueDate;

                _db.Entry(egct).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public void Custom1DocChangeDueDate2(long tempID, DateTime dueDate)
        {
            var egt = _db.ExpGeneralTemp.Find(tempID);
            if (egt != null)
            {
                //2021-12-30 : 기업형법인카드는 지급요청일 수정불가/ 개인형법인카드는 지급요청일 수정가능

                egt.DueDate = dueDate;

                _db.Entry(egt).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public void Custom1DocChangeGeneralAccountingDate(long tempID, DateTime accountingDate) {
            var egt = _db.ExpGeneralTemp.Find(tempID);
            if (egt != null)
            {
                egt.AccountingDate = accountingDate;
                //2021-12-30 : 일반인 경우 회계일자 기준 익월 10일 고정
                var dueDate = GetMonthDueDateManageByMonth(accountingDate);
                if (dueDate == null)
                {
                    dueDate = Convert.ToDateTime(egt.AccountingDate.Value.AddMonths(1).ToString("yyyy-MM") + "-10");
                   
                }
                egt.DueDate = dueDate;
                _db.Entry(egt).State = EntityState.Modified;
                _db.SaveChanges();
            }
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
                        if (pDate.DueDate1 > AddWorkDays(strDate, 7))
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
            catch
            { }
            return null;
        }
        public DateTime AddWorkDays(DateTime date, int workingDays)
        {
            int direction = workingDays < 0 ? -1 : 1;
            DateTime newDate = date;
            while (workingDays != 0)
            {
                newDate = newDate.AddDays(direction);
                if (newDate.DayOfWeek != DayOfWeek.Saturday &&
                    newDate.DayOfWeek != DayOfWeek.Sunday)
                {
                    workingDays -= direction;
                }
            }
            return newDate;
        }

        public void Custom1DocChangeAmountTemp(int tempType, string flag, long tempID, decimal amo) {
            switch (tempType) {
                case 0:
                    var egct = _db.ExpGeneralCardDetailTemp.Find(tempID);
                    switch (flag) {
                        case "suply":
                            egct.SupplyAmt = amo;

                            //부가가치세 재계산 해야함 : 2021-04-29 추가개발건
                            var standID = egct.ExpStandRemarkID;
                            var se = _db.ExpStandRemark.Find(standID);
                            if (se.VatRate == 0)
                            {
                                egct.Vat = 0;
                                egct.TotalAmt = egct.SupplyAmt;
                            }
                            else
                            {
                                decimal vatRe = (egct.SupplyAmt * se.VatRate) / 100;
                                vatRe = Math.Truncate(vatRe);
                                egct.Vat = vatRe;
                                egct.TotalAmt = egct.SupplyAmt + egct.Vat;
                            }

                            break;
                        case "vat":
                            egct.Vat = amo;
                            egct.TotalAmt = egct.SupplyAmt + egct.Vat;
                            break;
                    }


                    //2020-05-18 법인의 통화가 원화일때 소수점 제외 처리한다.
                    if (egct.ExpStandRemark.ExpCompany.AccountingCurrency == "KRW")
                    {
                        egct.TotalAmt = Math.Round(egct.TotalAmt, MidpointRounding.AwayFromZero);
                        egct.Vat = Math.Round(egct.Vat, MidpointRounding.AwayFromZero);
                        egct.SupplyAmt = egct.TotalAmt - egct.Vat;
                    }

                    _db.Entry(egct).State = EntityState.Modified;
                    _db.SaveChanges();
                    break;
                case 1:
                    var egt = _db.ExpGeneralTemp.Find(tempID);
                    switch (flag)
                    {
                        case "suply":
                            egt.SupplyAmt = amo;

                            var standID = egt.ExpStandRemarkID;
                            //부가가치세 재계산 해야함
                            var se = _db.ExpStandRemark.Find(standID);
                            if (se.VatRate == 0)
                            {
                                egt.Vat = 0;
                                egt.TotalAmt = egt.SupplyAmt;
                            }
                            else
                            {
                                decimal vatRe = (egt.SupplyAmt * se.VatRate) / 100;
                                vatRe = Math.Truncate(vatRe * 100) / 100;
                                egt.Vat = vatRe;
                                egt.TotalAmt = egt.SupplyAmt + egt.Vat;
                            }

                            break;
                        case "vat":
                            egt.Vat = amo;
                            //공급가가 수정되면, 비용계정과목의 부가세율로 부가세를 재계산 해야함
                            egt.TotalAmt = egt.SupplyAmt + egt.Vat;
                            break;
                    }


                    //2020-05-18 법인의 통화가 원화일때 소수점 제외 처리한다.
                    if (egt.ExpStandRemark.ExpCompany.AccountingCurrency == "KRW")
                    {
                        egt.TotalAmt = Math.Round(egt.TotalAmt, MidpointRounding.AwayFromZero);
                        egt.Vat = Math.Round(egt.Vat, MidpointRounding.AwayFromZero);
                        egt.SupplyAmt = egt.TotalAmt - egt.Vat;
                    }

                    _db.Entry(egt).State = EntityState.Modified;
                    _db.SaveChanges();
                    break;
            }
        }

        public void Custom1DocChangeMemoTemp(int tempType, long tempID, string memo) {
            switch (tempType)
            {
                case 0:
                    var egct = _db.ExpGeneralCardDetailTemp.Find(tempID);
                    egct.ExpRemark = memo;
                    _db.Entry(egct).State = EntityState.Modified;
                    _db.SaveChanges();
                    break;
                case 1:
                    var egt = _db.ExpGeneralTemp.Find(tempID);
                    egt.ExpRemark = memo;
                    _db.Entry(egt).State = EntityState.Modified;
                    _db.SaveChanges();
                    break;
            }
        }

        /// <summary>2026-12-04 지출내역 손익범주 변경 (본인 작성 중 라인만, tempType 0 법인카드 / 1 일반, 1 영업 / 2 투자 / 3 재무)</summary>
        public void Custom1DocChangePLCategoryTemp(int tempType, long tempID, int? plCategory, int accountID) {
            if (plCategory != null && (plCategory < 1 || plCategory > 3)) return;
            if (tempType == 0)
            {
                var egcdt = _db.ExpGeneralCardDetailTemp.Find(tempID);
                if (egcdt == null || egcdt.ExpGeneralCardTemp == null || egcdt.ExpGeneralCardTemp.ExpTempAccount == null
                    || egcdt.ExpGeneralCardTemp.ExpTempAccount.AccountID != accountID) return;
                egcdt.PLCategory = plCategory;
                _db.Entry(egcdt).State = EntityState.Modified;
            }
            else
            {
                var egt = _db.ExpGeneralTemp.Find(tempID);
                if (egt == null || egt.ExpTempAccount == null || egt.ExpTempAccount.AccountID != accountID) return;
                egt.PLCategory = plCategory;
                _db.Entry(egt).State = EntityState.Modified;
            }
            _db.SaveChanges();
        }

        /// <summary>2026-12-04 손익범주 선택안내 팝업을 쓰는 표준적요 (ID → 안내 문구)</summary>
        public Dictionary<int, string> GetPLPopupStandRemarks() {
            return _db.ExpStandRemarkPLPopup.Where(m => m.UsePopup)
                      .Select(m => new { m.ExpStandRemarkID, m.GuideMessage })
                      .ToList()
                      .ToDictionary(m => m.ExpStandRemarkID, m => m.GuideMessage ?? "");
        }

        /// <summary>2026-12-04 표준적요별 손익계정여부 지정값 (없으면 계정 기준)</summary>
        public Dictionary<int, bool> GetPLAccountSettings() {
            return ExpReviewRepo.GetPLAccountSettings(_db);
        }

        public IQueryable<ExpStandRemark> GetExpStandRemarksUseAll(int comID) {
            var esrs = _db.ExpStandRemark.Where(m => m.ExpCompanyID == comID).OrderBy(m => m.Name).AsQueryable();
            return esrs;
        }

        public void DistributedCardExpense(long tempID,int accountID) { 
            var egct = _db.ExpGeneralCardTemp.Find(tempID);
            if (egct != null) {
                var cardAdv = egct.ExpCardApvList;
                //UserID는 반드시 있게 됨, 추후 변경해야함
                int userID = accountID;
                if (cardAdv.UserID != 0)
                {
                    userID = cardAdv.UserID;
                }

                //사용자의 코스트센터로 설정
                var account = _db.Account.Find(userID);
                ExpGeneralCardDetailTemp egcdt = new ExpGeneralCardDetailTemp
                {
                    GeneralCardTempID = egct.ID,
                    UserID = userID,
                    ExpStandRemarkID = 1,
                    ExpAccountID = 1,
                    ExpRemark = "",
                    ExpCostCenterID = (int)account.CostCenterID,
                    SupplyAmt = 0,
                    Vat = 0,
                    TotalAmt = 0
                };
                _db.ExpGeneralCardDetailTemp.Add(egcdt);
                _db.SaveChanges();
            }
        }

        public void DeleteCardExpense(long tempID) {
            var egct = _db.ExpGeneralCardTemp.Find(tempID);
            if (egct != null) {
                _db.ExpGeneralCardTemp.Remove(egct);
                _db.SaveChanges();
            }
        }

        public List<ExpGeneralCardDetailTemp> GetExpGeneralCardDetailTempsByAccountCode(int accountID, int tempType) {
            var egcdts = _db.ExpGeneralCardDetailTemp.Where(m => m.ExpGeneralCardTemp.ExpTempAccount.AccountID == accountID && m.ExpGeneralCardTemp.ExpTempAccount.TempType == tempType).ToList();
            return egcdts;
        }

        public List<ExpGeneralTemp> GetExpGeneralTempsByAccountCode(int accountID, int tempType) {
            var egcdts = _db.ExpGeneralTemp.Where(m => m.ExpTempAccount.AccountID == accountID && m.ExpTempAccount.TempType == tempType).ToList();
            return egcdts;
        }

        public void Custom1DocChangeCurrency(long tempID, int curID) {
            var egt = _db.ExpGeneralTemp.Find(tempID);
            //환율이 KRW인 경우 => Pass, 아닌 경우 Rate 정보 찾아서 환율변환, 이때 없는 경우 0원 처리
            egt.ExpCurrencyID = curID;

            var currency = _db.ExpCurrency.Find(curID);
            if (currency.Code == "KRW")
            {
                egt.ExchangeRate = 1;
                //2020-05-18 외화금액을 부가세 포함 금액으로 변경
                //egt.SupplyAmt = egt.ExchangeAmt;
                egt.TotalAmt = egt.ExchangeAmt;
            }
            else {

                //지출일자 기준의 직전 환율로 처리한다.
                var dDate = DateTime.Today;

                if (egt.AppDate != null)
                {
                    dDate = Convert.ToDateTime(egt.AppDate);
                }

                var curRate = _db.ExpExchangeRate.Where(m => m.ExpCurrencyID == egt.ExpCurrencyID && m.FromDate <= dDate).OrderByDescending(m => m.FromDate).FirstOrDefault();
                if (curRate != null) {
                    egt.ExchangeRate = curRate.ExchangeRate;
                    var reAmo = egt.ExchangeAmt * curRate.ExchangeRate;

                    //2020-05-18 외화금액을 부가세 포함 금액으로 변경
                    //egt.SupplyAmt = Math.Truncate(reAmo * 100) / 100;
                    egt.TotalAmt = Math.Truncate(reAmo * 100) / 100;
                }
                else{
                    egt.ExchangeRate = 1;
                    //2020-05-18 외화금액을 부가세 포함 금액으로 변경
                    //egt.SupplyAmt = egt.ExchangeAmt;
                    egt.TotalAmt = egt.ExchangeAmt;
                }
            }

            //적요의 부가세 계산해서 Vat, Total Amo 재설정
            var se = _db.ExpStandRemark.Find(egt.ExpStandRemarkID);
            if (se.VatRate == 0)
            {
                egt.Vat = 0;
                //2020-05-18 외화금액을 부가세 포함 금액으로 변경
                //egt.TotalAmt = egt.SupplyAmt;
                egt.SupplyAmt = egt.TotalAmt;
            }
            else
            {
                //2020-05-18 외화금액을 부가세 포함 금액으로 변경
                //decimal vatRe = (egt.SupplyAmt * se.VatRate) / 100;
                decimal vatRe = (egt.TotalAmt * se.VatRate) / (100 + se.VatRate);
                
                vatRe = Math.Truncate(vatRe * 100) / 100;
                egt.Vat = vatRe;
                // 2020 - 05 - 18 외화금액을 부가세 포함 금액으로 변경
                //egt.TotalAmt = egt.SupplyAmt + egt.Vat;
                egt.SupplyAmt = egt.TotalAmt - egt.Vat;
            }

            //2020-05-18 법인의 통화가 원화일때 소수점 제외 처리한다.
            if (se.ExpCompany.AccountingCurrency == "KRW")
            {
                egt.TotalAmt = Math.Round(egt.TotalAmt, MidpointRounding.AwayFromZero);
                egt.Vat = Math.Round(egt.Vat, MidpointRounding.AwayFromZero);
                egt.SupplyAmt = egt.TotalAmt - egt.Vat;
            }

            _db.Entry(egt).State = EntityState.Modified;
            _db.SaveChanges();


        }

        public void Custom1DocChangeCurrencyRate(long tempID, decimal rate) {
            var egt = _db.ExpGeneralTemp.Find(tempID);
            if (rate < 0) {
                //절대값 처리
                rate = rate * -1;
            }

            var currency = egt.ExpCurrency;
            if (currency.Code == "KRW")
            {
                egt.ExchangeRate = 1;

                //2020-05-18 외화금액을 부가세 포함 금액으로 변경
                //egt.SupplyAmt = egt.ExchangeAmt;
                egt.TotalAmt = egt.ExchangeAmt;
            }
            else
            {
                egt.ExchangeRate = rate;
                var reAmo = egt.ExchangeAmt * rate;
                //2020-05-18 외화금액을 부가세 포함 금액으로 변경
                //egt.SupplyAmt = Math.Truncate(reAmo * 100) / 100;
                egt.TotalAmt = Math.Truncate(reAmo * 100) / 100;
            }

            //적요의 부가세 계산해서 Vat, Total Amo 재설정
            var se = _db.ExpStandRemark.Find(egt.ExpStandRemarkID);
            if (se.VatRate == 0)
            {
                egt.Vat = 0;
                //2020-05-18 외화금액을 부가세 포함 금액으로 변경
                //egt.TotalAmt = egt.SupplyAmt;
                egt.SupplyAmt = egt.TotalAmt;
            }
            else
            {
                //2020-05-18 외화금액을 부가세 포함 금액으로 변경
                //decimal vatRe = (egt.SupplyAmt * se.VatRate) / 100;
                decimal vatRe = (egt.TotalAmt * se.VatRate) / (100 + se.VatRate);
                vatRe = Math.Truncate(vatRe * 100) / 100;
                egt.Vat = vatRe;
                // 2020 - 05 - 18 외화금액을 부가세 포함 금액으로 변경
                //egt.TotalAmt = egt.SupplyAmt + egt.Vat;
                egt.SupplyAmt = egt.TotalAmt - egt.Vat;
            }

            //2020-05-18 법인의 통화가 원화일때 소수점 제외 처리한다.
            if (se.ExpCompany.AccountingCurrency == "KRW")
            {
                egt.TotalAmt = Math.Round(egt.TotalAmt, MidpointRounding.AwayFromZero);
                egt.Vat = Math.Round(egt.Vat, MidpointRounding.AwayFromZero);
                egt.SupplyAmt = egt.TotalAmt - egt.Vat;
            }

            _db.Entry(egt).State = EntityState.Modified;
            _db.SaveChanges();

        }
        public void Custom1DocChangeExchangeAmt(long tempID, decimal exchangeAmt) {
            var egt = _db.ExpGeneralTemp.Find(tempID);

            if (exchangeAmt < 0)
            {
                //절대값 처리
                exchangeAmt = exchangeAmt * -1;
            }

            egt.ExchangeAmt = exchangeAmt;

            var currency = egt.ExpCurrency;
            if (currency.Code == "KRW")
            {
                egt.ExchangeRate = 1;

                //2020-05-18 외화금액을 부가세 포함 금액으로 변경
                //egt.SupplyAmt = exchangeAmt;
                egt.TotalAmt = exchangeAmt;
            }
            else
            {
                var curRate = egt.ExchangeRate;
                if (curRate != 1)
                {
                    var reAmo = egt.ExchangeAmt * curRate;

                    //2020-05-18 외화금액을 부가세 포함 금액으로 변경
                    //egt.SupplyAmt = Math.Truncate(reAmo * 100) / 100;
                    egt.TotalAmt = Math.Truncate(reAmo * 100) / 100;
                }
                else
                {
                    egt.ExchangeRate = 1;
                    // 2020 - 05 - 18 외화금액을 부가세 포함 금액으로 변경
                    //egt.SupplyAmt = egt.ExchangeAmt;
                    egt.TotalAmt = egt.ExchangeAmt;
                }
            }

            //적요의 부가세 계산해서 Vat, Total Amo 재설정
            var se = _db.ExpStandRemark.Find(egt.ExpStandRemarkID);
            if (se.VatRate == 0)
            {
                egt.Vat = 0;
                // 2020 - 05 - 18 외화금액을 부가세 포함 금액으로 변경
                //egt.TotalAmt = egt.SupplyAmt;
                egt.SupplyAmt = egt.TotalAmt;
            }
            else
            {
                // 2020 - 05 - 18 외화금액을 부가세 포함 금액으로 변경
                //decimal vatRe = (egt.SupplyAmt * se.VatRate) / 100;
                decimal vatRe = (egt.TotalAmt * se.VatRate) / (100 + se.VatRate);
                vatRe = Math.Truncate(vatRe * 100) / 100;
                egt.Vat = vatRe;

                // 2020 - 05 - 18 외화금액을 부가세 포함 금액으로 변경
                //egt.TotalAmt = egt.SupplyAmt + egt.Vat;
                egt.SupplyAmt = egt.TotalAmt - egt.Vat;
            }

            //2020-05-18 법인의 통화가 원화일때 소수점 제외 처리한다.
            if (se.ExpCompany.AccountingCurrency == "KRW")
            {
                egt.TotalAmt = Math.Round(egt.TotalAmt, MidpointRounding.AwayFromZero);
                egt.Vat = Math.Round(egt.Vat, MidpointRounding.AwayFromZero);
                egt.SupplyAmt = egt.TotalAmt - egt.Vat;
            }

            _db.Entry(egt).State = EntityState.Modified;
            _db.SaveChanges();


        }

        public int CheckValidationExpGeneral(int accountID,int tempType) {
            int result = 0;
            //공급가 1, 적요 2, 비용계정과목 3, 코스트센터 4

            var egcts = _db.ExpGeneralCardTemp.Where(m => m.ExpTempAccount.AccountID == accountID && m.ExpTempAccount.TempType == tempType).ToList();
            var egts = _db.ExpGeneralTemp.Where(m => m.ExpTempAccount.AccountID == accountID && m.ExpTempAccount.TempType == tempType).ToList();

            if (egcts.Count() == 0 && egts.Count() == 0) {
                result = 6;
                return result;
            }


            // 2026-12-04 손익범주: 팝업 사용 적요의 손익계정 라인은 선택필수 (지출결의서(일반, 법인카드)만)
            var plPopups = tempType == 0 ? GetPLPopupStandRemarks() : new Dictionary<int, string>();
            var plSettings = tempType == 0 ? GetPLAccountSettings() : new Dictionary<int, bool>();

            foreach (var item in egcts)
            {
                if (result == 0)
                {
                    var toTalAmo = item.TotalAmt;

                    var details = item.ExpGeneralCardDetailTemp.ToList();

                    //승인금액비교
                    if (toTalAmo != details.Sum(m => m.TotalAmt)) {
                        result = 5;
                        return result;
                    }

                    foreach (var detail in details) {
                        if (result == 0) {
                            // 2026-12-04 손익범주: 팝업 사용 적요의 손익계정 라인은 선택필수 (지출결의서(일반, 법인카드)만)
                            if (tempType == 0 && detail.PLCategory == null && plPopups.ContainsKey(detail.ExpStandRemarkID)
                                && ExpReviewRepo.IsPLLine(plSettings, detail.ExpStandRemarkID, detail.ExpAccount == null ? null : detail.ExpAccount.MainAccountID))
                            {
                                result = 16;
                                return result;
                            }

                            if (detail.SupplyAmt == 0)
                            {
                                result = 1;
                                return result;
                            }

                            if (detail.ExpStandRemarkID == 1)
                            {
                                result = 2;
                                return result;
                            }

                            if (detail.ExpAccountID == 1)
                            {
                                result = 3;
                                return result;
                            }

                            if (detail.ExpCostCenterID == 1)
                            {
                                result = 4;
                                return result;
                            }

                            //부가세 면세 이면서 부가세가 있을 경우
                            if (detail.ExpStandRemark.ExpVatCategory.Category == "P06")
                            {
                                if (detail.Vat != 0)
                                {
                                    result = 15;
                                    return result;
                                }
                            }
                        }
                    }
                    
                }
            }

            foreach (var item in egts) {
                if (result == 0) {
                    if (tempType == 0 && item.PLCategory == null && plPopups.ContainsKey(item.ExpStandRemarkID)
                        && ExpReviewRepo.IsPLLine(plSettings, item.ExpStandRemarkID, item.ExpAccount == null ? null : item.ExpAccount.MainAccountID))
                    {
                        result = 16;
                        return result;
                    }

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

                    if (item.ExpCostCenterID == 1)
                    {
                        result = 4;
                        return result;
                    }

                    //일반 비용일 경우 거래처 필수
                    if (item.ExpCustomerID == 1)
                    {
                        result = 7;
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

        public ExpTripPurpose GetExpTripPurposeByDocumentCode(long docID) {
            var etp = _db.ExpTripPurpose.Where(m => m.ApprovalDocumentID == docID).FirstOrDefault();
            return etp;
        }

        public int GetExpTempAccountID(int accountID, int tempType) {
            var id = _db.ExpTempAccount.Where(m => m.AccountID == accountID && m.TempType == tempType).Select(m => m.ID).FirstOrDefault();
            return id;
        }

        public List<ExpPMExpenseGeneral> GetExpGeneralPM(int accountID, long tempAccountID, long docID,string etcData) {
            var list = _db.Database.SqlQuery<ExpPMExpenseGeneral>("GetExpGeneralPM @AccountID, @TempAccountID, @DocID, @keyar ", new SqlParameter("@AccountID", accountID), new SqlParameter("@TempAccountID", tempAccountID), new SqlParameter("@DocID", docID), new SqlParameter("@keyar", etcData)).ToList();
            return list;
        }
        public List<ExpPMApprovalDoc> GetExpGeneralPMA(int accountID, long tempAccountID, long docID)
        {
            var list = _db.Database.SqlQuery<ExpPMApprovalDoc>("GetExpGeneralPMA @AccountID, @TempAccountID, @DocID ", new SqlParameter("@AccountID", accountID), new SqlParameter("@TempAccountID", tempAccountID), new SqlParameter("@DocID", docID)).ToList();
            return list;
        }
        public List<InterfaceListVM> GetInterfaceList(string section)
        {
            var list = _db.Database.SqlQuery<InterfaceListVM>("GetInterfaceList @section ", new SqlParameter("@section", section)).ToList();
            return list;
        }

        public IQueryable<ExpCardApvList> GetExpCardApvListsByAccountCode(int accountID) {
            var ecals = _db.ExpCardApvList.Where(m => m.UserID == accountID || m.WriterID == accountID).OrderBy(m => m.ID).AsQueryable();
            return ecals;
        }

        public int GetExpCardApvListCountByAccountCode(int accountID) {
            var count = _db.ExpCardApvList.Where(m => m.UserID == accountID || m.WriterID == accountID).Count();
            return count;
        }

        public decimal GetExpCardApvListSumAmo(int accountID, DateTime startDate, DateTime endDate) {
            decimal sumAmo = 0;
            var chkList = _db.ExpCardApvList.Where(m => m.UserID == accountID && m.AppDate > startDate && m.AppDate <= endDate).Select(m => m.Purchtot ?? 0).ToList();
            sumAmo = chkList.Sum();
            return sumAmo;
        }

        public decimal GetExpCardApvListSumUseAmo(int accountID, DateTime startDate, DateTime endDate) {
            decimal sumAmo = 0;
            var chkList = _db.ExpCardApvList.Where(m => m.UserID == accountID && m.AppDate > startDate && m.AppDate <= endDate && m.ApvStatus == 30).Select(m => m.Purchtot ?? 0).ToList();
            sumAmo = chkList.Sum();
            return sumAmo;
        }

        public void ResetCardUser() {
            var chk = _db.Database.SqlQuery<int>("ExpCardApvListUserUpt").FirstOrDefault();
        }

        public string GetMyCostCenterName(int accountID) {
            var myCostCenter = "";
            var account = _db.Account.Find(accountID);
            if (account.CostCenterID != null) {
                myCostCenter = _db.ExpCostCenter.Where(m => m.ID == (int)account.CostCenterID).Select(m => m.DTBUSINESSAREA).FirstOrDefault();
            }
            return myCostCenter;
        }

        public string GetCorporationNameByTempID(long chkID) {
            string result = "";
            var chkTemp = _db.ExpETaxBillTemp.Find(chkID);
            if (chkTemp != null) {
                var expTaxListID = chkTemp.ExpTaxListID;
                var expTaxList = _db.ExpTaxList.Find(expTaxListID);
                if (expTaxList != null) {
                    var corpNumb = expTaxList.InvoiceeCorpNum;//InvoiceeCorpNum 공급받는자(드림타워)
                    var corp = _db.ApprovalCorporation.Where(m => m.CompanyNo == corpNumb).FirstOrDefault();
                    if (corp != null) {
                        result = corp.Name;
                    }
                }
            }

            return result;
        }

        public void CustomDocChangeCorporation(int accountID, int tempType, long? docID) {
                //TempType 0:일반/법인, 1:출장 경비기안구문
                var egcts = _db.ExpGeneralCardTemp.Where(m => m.ExpTempAccount.AccountID == accountID && m.ExpTempAccount.TempType == tempType).OrderByDescending(m => m.ExpCardApvList.AppDate).ToList();
                if (egcts.Count() > 0)
                {
                    _db.ExpGeneralCardTemp.RemoveRange(egcts);
                }
                if (docID != null)
                {
                    int etaID = 0;
                    var eta = _db.ExpTempAccount.Where(m => m.AccountID == accountID && m.TempType == tempType).FirstOrDefault();
                    if (eta != null)
                    {
                        etaID = eta.ID;
                    }
                    var egcs = _db.ExpGeneralCard.Where(m => m.ApprovalDocumentID == docID).OrderBy(m => m.ID).ToList();
                    foreach (var egc in egcs)
                    {
                        ExpGeneralCardTemp egct = new ExpGeneralCardTemp
                        {
                            TempAccountID = etaID,
                            ExpInputType = egc.ExpInputType,
                            ExpCardApvListID = egc.ExpCardApvListID,
                            SupplyAmt = egc.SupplyAmt,
                            Vat = egc.Vat,
                            TotalAmt = egc.TotalAmt,
                            AccountingDate = egc.AccountingDate
                        };

                        _db.ExpGeneralCardTemp.Add(egct);
                        _db.SaveChanges();

                        var egcds = egc.ExpGeneralCardDetail.OrderBy(m => m.ID).ToList();
                        foreach (var egcd in egcds)
                        {
                            ExpGeneralCardDetailTemp egcdt = new ExpGeneralCardDetailTemp
                            {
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
                }

                //TempType 0:일반/법인, 1:출장 경비기안구문
                var egts = _db.ExpGeneralTemp.Where(m => m.ExpTempAccount.AccountID == accountID && m.ExpTempAccount.TempType == tempType).OrderBy(m => m.ExpDate).ToList();
                foreach (var item in egts)
                {
                    item.ExpCostCenterID = 1;//법인[사업부]가 변경된 경우 코스트센터를 미선택으로 자동변경처리
                    item.ExpAccountID = 1;
                    item.ExpStandRemarkID = 1;

                    _db.Entry(item).State = EntityState.Modified;
                }

            _db.SaveChanges();

        }

    }
}
