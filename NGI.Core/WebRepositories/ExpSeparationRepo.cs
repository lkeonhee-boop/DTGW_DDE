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
    public class ExpSeparationRepo : IExpSeparation
    {
        protected GroupwareEntities _db;
        public ExpSeparationRepo(GroupwareEntities db)
        {
            _db = db;
        }

        public long GetFirstExpSeparationID() {
            var id = _db.ExpSeparation.OrderBy(m => m.Name).Select(m => m.ID).FirstOrDefault();
            return id;
        }

        public IQueryable<ExpSeparation> GetExpSeparationAll() {
            var ess = _db.ExpSeparation.OrderBy(m => m.Name).AsQueryable();
            return ess;
        }

        public List<ExpSeparateStandRemark> GetExpSeparateStandRemarksBySeparationCode(long separationID) {
            var essrs = _db.ExpSeparateStandRemark.Where(m => m.SeparationID == separationID).OrderBy(m => m.ID).ToList();
            return essrs;
        }

        public ExpSeparation GetExpSeparationByCode(long separationID) {
            var es = _db.ExpSeparation.Find(separationID);
            return es;
        }

        public ExpSeparateStandRemark GetExpSeparateStandRemarkByCode(long separateStandRemarkID) {
            var essr = _db.ExpSeparateStandRemark.Find(separateStandRemarkID);
            return essr;
        }

        public void AddExpSeparation(ExpSeparation es) {
            _db.ExpSeparation.Add(es);
            _db.SaveChanges();
        }

        public void EditExpSeparation(ExpSeparation es) {
            _db.Entry(es).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public void DeleteExpSeparation(long separationID) {
            var es = _db.ExpSeparation.Find(separationID);
            if (es != null) {
                _db.ExpSeparation.Remove(es);
                _db.SaveChanges();
            }
        }

        public void AddExpSeparateStandRemark(ExpSeparateStandRemark essr) {
            _db.ExpSeparateStandRemark.Add(essr);
            _db.SaveChanges();
        }

        public void EditExpSeparateStandRemark(ExpSeparateStandRemark essr) {
            _db.Entry(essr).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public void DeleteExpSeparateStandRemark(long esID) {
            var es = _db.ExpSeparateStandRemark.Find(esID);
            if (es != null)
            {
                _db.ExpSeparateStandRemark.Remove(es);
                _db.SaveChanges();
            }
        }

        public ExpAccount GetExpAccountByCode(int eaID){
            var ea = _db.ExpAccount.Find(eaID);
            return ea;
        }

        public ExpSeparateHeadTemp GetExpSeparateHeadTemp(int accountID) {
            var chk = _db.ExpSeparateHeadTemp.Where(m => m.ExpTempAccount.AccountID == accountID).Any();
            if (!chk) {
                var eta = _db.ExpTempAccount.Where(m => m.AccountID == accountID && m.TempType == 7).FirstOrDefault();
                var toDay = DateTime.Now;
                ExpSeparateHeadTemp eshtNew = new ExpSeparateHeadTemp
                {
                    TempAccountID = eta.ID,
                    SeparationName = "",
                    SeparateDate = toDay,
                    ExpCurrencyID = 1,
                    ExchangeRate = 1,
                    AccountingDate = toDay
                };
                _db.ExpSeparateHeadTemp.Add(eshtNew);
                _db.SaveChanges();
            }
            var esht = _db.ExpSeparateHeadTemp.Where(m => m.ExpTempAccount.AccountID == accountID).FirstOrDefault();
            return esht;
        }

        public void ChangeSeparateDate(long tempID, DateTime appDate) {
            var esht = _db.ExpSeparateHeadTemp.Find(tempID);
            esht.SeparateDate = appDate;
            _db.Entry(esht).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public void ChangeAccountingDate(long tempID, DateTime accountingDate) {
            var esht = _db.ExpSeparateHeadTemp.Find(tempID);
            esht.AccountingDate = accountingDate;
            _db.Entry(esht).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public string Custom8DocChangeCurrency(long tempID, int curID) {
            var esht = _db.ExpSeparateHeadTemp.Find(tempID);
            esht.ExpCurrencyID = curID;

            //지출일자 기준의 직전 환율로 처리한다.
            var dDate = DateTime.Today;

            if (esht.SeparateDate != null)
            {
                dDate = Convert.ToDateTime(esht.SeparateDate);
            }

            var curRate = _db.ExpExchangeRate.Where(m => m.ExpCurrencyID == esht.ExpCurrencyID && m.FromDate <= dDate).OrderByDescending(m => m.FromDate).FirstOrDefault();
            if (curRate != null)
            {
                esht.ExchangeRate = curRate.ExchangeRate;
            }
            else {
                esht.ExchangeRate = 1;
            }

            _db.Entry(esht).State = EntityState.Modified;
            _db.SaveChanges();

            //이미 등록된 ExpSeparateFinancialPositionTemp 의 원화환산금액 재계산
            var accountID = esht.ExpTempAccount.AccountID;
            var esfpts = _db.ExpSeparateFinancialPositionTemp.Where(m => m.ExpTempAccount.AccountID == accountID).ToList();
            foreach (var item in esfpts) {

                //2020-05-18 법인의 통화가 원화일때 소수점 제외 처리한다.
                if (_db.ExpCurrency.Find(curID).Code == "KRW")
                {
                    item.Debere = Math.Round(item.Debere, MidpointRounding.AwayFromZero);
                    item.Credere = Math.Round(item.Credere, MidpointRounding.AwayFromZero);
                }

                if (item.Debere > 0) {
                    item.KRWAmo = Math.Truncate((item.Debere * esht.ExchangeRate) * 100) / 100;
                }

                if (item.Credere > 0)
                {
                    item.KRWAmo = Math.Truncate((item.Credere * esht.ExchangeRate * -1) * 100) / 100;
                }

                _db.Entry(item).State = EntityState.Modified;
            }
            _db.SaveChanges();
            return esht.ExchangeRate.ToString("#,##0.00000");
        }

        public void SelectSeparation(int accountID, long sepID) {
            var sep = _db.ExpSeparation.Find(sepID);
            var esht = _db.ExpSeparateHeadTemp.Where(m => m.ExpTempAccount.AccountID == accountID).FirstOrDefault();
            //Head
            if (esht != null) {
                esht.SeparationName = sep.Name;
                _db.Entry(esht).State = EntityState.Modified;
                _db.SaveChanges();
            }

            var seps = sep.ExpSeparateStandRemark.OrderBy(m => m.ID).ToList();

            //기존 Temp 삭제하고 Reset
            var esfpts = _db.ExpSeparateFinancialPositionTemp.Where(m => m.ExpTempAccount.AccountID == accountID).ToList();
            if (esfpts.Count() > 0) {
                _db.ExpSeparateFinancialPositionTemp.RemoveRange(esfpts);
                _db.SaveChanges();
            }

            var account = _db.Account.Find(accountID);

            var eta = _db.ExpTempAccount.Where(m => m.AccountID == accountID && m.TempType == 7).FirstOrDefault();
            foreach (var item in seps) {
                ExpSeparateFinancialPositionTemp esfpt = new ExpSeparateFinancialPositionTemp
                {
                    TempAccountID = eta.ID,
                    StandRemark = item.StandRemark,
                    Memo = "",
                    ExpAccountID = item.ExpAccountID,
                    Debere = 0,
                    Credere = 0,
                    KRWAmo = 0,
                    ExpCustomerID = 1,
                    ExpCostCenterID = (int)account.CostCenterID,
                    CorporationNecessary = item.CorporationNecessary,
                    CostCenterNecessary = item.CostCenterNecessary,
                    IsType = item.IsType
                };
                _db.ExpSeparateFinancialPositionTemp.Add(esfpt);
            }
            _db.SaveChanges();
        }

        public List<ExpSeparateFinancialPositionTemp> GetExpSeparateFinancialPositionTempALL(int accountID) {
            var esfpts = _db.ExpSeparateFinancialPositionTemp.Where(m => m.ExpTempAccount.AccountID == accountID).OrderBy(m => m.ID).ToList();
            return esfpts;
        }

        public void AddSeparateFinancialPositionTemp(int accountID) {
            var eta = _db.ExpTempAccount.Where(m => m.AccountID == accountID && m.TempType == 7).FirstOrDefault();
            ExpSeparateFinancialPositionTemp esfpt = new ExpSeparateFinancialPositionTemp
            {
                TempAccountID = eta.ID,
                StandRemark = "",
                Memo = "",
                ExpAccountID = 1,
                Debere = 0,
                Credere = 0,
                KRWAmo = 0,
                ExpCustomerID = 1,
                ExpCostCenterID = 1,
                CorporationNecessary = false,
                CostCenterNecessary = false,
                IsType = false
            };

            _db.ExpSeparateFinancialPositionTemp.Add(esfpt);
            _db.SaveChanges();
        }

        public void DeleteSeparateFinancialPositionTemp(long tempID) {
            var esfpt = _db.ExpSeparateFinancialPositionTemp.Find(tempID);
            if (esfpt != null) {
                _db.ExpSeparateFinancialPositionTemp.Remove(esfpt);
                _db.SaveChanges();
            }
        }

        public void Custom8DocChangeInput(long tempID, string flag, string textVal, decimal numVal) {
            var esfpt = _db.ExpSeparateFinancialPositionTemp.Find(tempID);
            var accountID = esfpt.ExpTempAccount.AccountID;
            var esht = _db.ExpSeparateHeadTemp.Where(m => m.ExpTempAccount.AccountID == accountID).FirstOrDefault();
            switch (flag)
            {
                case "customDoc8StandRemark":
                    esfpt.StandRemark = textVal;
                    break;
                case "customDoc8Memo":
                    esfpt.Memo = textVal;
                    break;
                case "customDoc8Debere":
                    esfpt.Debere = numVal;

                    //2020-05-18 법인의 통화가 원화일때 소수점 제외 처리한다.
                    if (_db.ExpCurrency.Find(esht.ExpCurrencyID).Code == "KRW")
                    {
                        esfpt.Debere = Math.Round(esfpt.Debere, MidpointRounding.AwayFromZero);
                        esfpt.Credere = Math.Round(esfpt.Credere, MidpointRounding.AwayFromZero);
                    }

                    if (esht.ExchangeRate != 1)
                    {
                        esfpt.KRWAmo = Math.Truncate((esfpt.Debere * esht.ExchangeRate) * 100) / 100;
                    }
                    else {
                        esfpt.KRWAmo = esfpt.Debere;
                    }
                    esfpt.Credere = 0;
                    break;
                case "customDoc8Credere":
                    esfpt.Credere = numVal;

                    //2020-05-18 법인의 통화가 원화일때 소수점 제외 처리한다.
                    if (_db.ExpCurrency.Find(esht.ExpCurrencyID).Code == "KRW")
                    {
                        esfpt.Debere = Math.Round(esfpt.Debere, MidpointRounding.AwayFromZero);
                        esfpt.Credere = Math.Round(esfpt.Credere, MidpointRounding.AwayFromZero);
                    }

                    if (esht.ExchangeRate != 1)
                    {
                        esfpt.KRWAmo = Math.Truncate((esfpt.Credere * esht.ExchangeRate * -1) * 100) / 100;
                    }
                    else
                    {
                        esfpt.KRWAmo = esfpt.Credere * -1;
                    }
                    esfpt.Debere = 0;
                    break;
                case "customDoc8KRWAmo":
                    esfpt.KRWAmo = numVal;
                    break;
            }

            _db.Entry(esfpt).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public void EditExpSeparateFinancialPositionTempExpAccount(long tempID, int expAccountID) {
            var esfpt = _db.ExpSeparateFinancialPositionTemp.Find(tempID);
            if (esfpt != null) {
                esfpt.ExpAccountID = expAccountID;
                _db.Entry(esfpt).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public void EditExpSeparateFinancialPositionTempChangeCustomer(long tempID, int custID) {
            var esfpt = _db.ExpSeparateFinancialPositionTemp.Find(tempID);
            if (esfpt != null)
            {
                esfpt.ExpCustomerID = custID;
                _db.Entry(esfpt).State = EntityState.Modified;
                _db.SaveChanges();

                //거래처 1개만 들어가도록 하는 로직 수정 반영.
                //var anothers = _db.ExpSeparateFinancialPositionTemp.Where(m => m.TempAccountID == esfpt.TempAccountID && m.ID != esfpt.ID).ToList();
                //foreach (var item in anothers) {
                //    item.ExpCustomerID = 1;
                //    _db.Entry(item).State = EntityState.Modified;
                //}
                //_db.SaveChanges();
            }
        }

        public void EditExpSeparateFinancialPositionTempChangeCostCenter(long tempID, int costID) {
            var esfpt = _db.ExpSeparateFinancialPositionTemp.Find(tempID);
            if (esfpt != null)
            {
                esfpt.ExpCostCenterID = costID;
                _db.Entry(esfpt).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public int CheckValidationExpSeparation(int accountID) {
            //분개유형, 적요, 비용계정과목, 업체(동적), 코스트센터(동적), 원화환산금액(차+대변 = 0)
            int result = 0;
            var esht = _db.ExpSeparateHeadTemp.Where(m => m.ExpTempAccount.AccountID == accountID).FirstOrDefault();

            if (string.IsNullOrEmpty(esht.SeparationName)) {
                result = 1;
                return result;
            }

            var esfpts = _db.ExpSeparateFinancialPositionTemp.Where(m => m.ExpTempAccount.AccountID == accountID).ToList();

            if (esfpts.Count() == 0) {
                result = 7;
                return result;
            }

            foreach (var item in esfpts)
            {
                if (result == 0)
                {
                    if (string.IsNullOrEmpty(item.StandRemark))
                    {
                        result = 2;
                        return result;
                    }

                    if (item.ExpAccountID == 1)
                    {
                        result = 3;
                        return result;
                    }

                    //동적 Validation
                    if (item.CorporationNecessary) {
                        if (item.ExpCustomerID == 1)
                        {
                            result = 4;
                            return result;
                        }
                    }

                    //동적 Validation
                    if (item.CostCenterNecessary)
                    {
                        if (item.ExpCostCenterID == 1)
                        {
                            result = 5;
                            return result;
                        }
                    }

                    //차, 대 둘다 0일경우 오류 메세지 반환
                    if (item.Credere == 0 && item.Debere == 0)
                    { 
                      result = 8;
                      return result;

                    }
                }
            }

            //원화환산금액(차+대변 = 0)
            var sumKRWAmo = esfpts.Sum(m => m.KRWAmo);
            if (sumKRWAmo != 0) {
                result = 6;
                return result;
            }

            return result;
        }

    }
}
