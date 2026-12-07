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
    public class ExpTaxBillRepo : IExpTaxBill
    {
        protected GroupwareEntities _db;
        public ExpTaxBillRepo(GroupwareEntities db)
        {
            _db = db;
        }

        public void AddExpETaxBillTemp(int accountID, int tempType, long[] idKey, int corpID) {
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

            //선택항목을 콜러(customDoc6)를 이용해서 Temp DB에 저장
            foreach (var id in idKey)
            {
                var taxBill = _db.ExpTaxList.Find(id);
                if (taxBill != null)
                {
                    if (taxBill.TaxStatus == 10)
                    {
                        var account = _db.Account.Find(accountID);

                        //2021-01-21 : 직원의 코스트센터ID를 기본값으로 입력했으나 선택된 세금계산서의 공급받은자[Invoicee]의 법인에 소속된
                        //코스트센터가 아니면 미선택으로 , 맞으면 직원의 코스트 센터ID로 기본값 설정하는것으로 변경됨
                        //상기로직은 아래 로직으로 인해 삭제됨


                        //추가개발건 : 2021-05-18 직원의 디폴트 CostCenterID가 해당 사업UNIT가 아닌경우에는 1 <<<< Select 처리

                        var corp = _db.ApprovalCorporation.Find(corpID);
                        var chk = _db.ExpCostCenter.Where(m => m.DTBUSINESSUNIT == corp.Name && m.ID == account.CostCenterID).Any();
                        var costcenterID = 1;
                        if (chk)
                        {
                            costcenterID = (int)account.CostCenterID;
                        }

                        //2021-12-30 : 지급요청일은 회계일자 기준으로 익월 20일
                        var dueDate = GetMonthDueDateManageByMonth(taxBill.WriteDateTime);
                        if (dueDate == null)
                        {
                            dueDate = Convert.ToDateTime(taxBill.WriteDateTime.AddMonths(1).ToString("yyyy-MM") + "-20");
                        }

                        ExpETaxBillTemp etbt = new ExpETaxBillTemp
                        {
                            TempAccountID = eta.ID,
                            ExpTaxListID = id,
                            ExpStandRemarkID = 1,
                            ExpAccountID = 1,
                            UserID = accountID,
                            Memo = "",
                            SupplyAmt = taxBill.SupplyAmt,
                            Vat = taxBill.Vat,
                            TotalAmt = taxBill.TotalAmt,
                            ExpCostCenterID = costcenterID,
                            BankName = account.BankName,
                            BankAccount = account.BankAccount,
                            AccountingDate = taxBill.WriteDateTime,
                            DueDate = dueDate
                        };

                        _db.ExpETaxBillTemp.Add(etbt);
                        _db.SaveChanges();
                    }
                }

            }
        }

        public List<long> GetExpETaxBillTempIDsByAccountCode(int accountID) {
            var ids = _db.ExpETaxBillTemp.Where(m => m.ExpTempAccount.AccountID == accountID).Select(m => m.ExpTaxListID).ToList();
            return ids;
        }

        public void DeleteExpETaxBillTemp(long tempID) {
            var etbt = _db.ExpETaxBillTemp.Find(tempID);
            _db.ExpETaxBillTemp.Remove(etbt);
            _db.SaveChanges();
        }

        public List<ExpETaxBillTemp> GetExpETaxBillTempsByAccountCode(int accountID) {
            var etbts = _db.ExpETaxBillTemp.Where(m => m.ExpTempAccount.AccountID == accountID).OrderBy(m => m.ID).ToList();
            return etbts;
        }

        public void EditExpETaxBillTempStandRemarkAll(int standID, long[] idKey)
        {
            //2021-10-20 : 적요일괄 적용
            foreach (var tempID in idKey) {
                var eebt = _db.ExpETaxBillTemp.Find(tempID);
                if (eebt != null)
                {
                    eebt.ExpStandRemarkID = standID;
                    eebt.PLCategory = null;   // 2026-12-07 적요가 바뀌면 손익범주는 기본값/선택안내부터 다시
                    //선택된 적요의 차변값(ExpAccount)을 적용
                    var se = _db.ExpStandRemark.Find(standID);
                    var chkExpAccount = se.ExpAccountStandRemark.FirstOrDefault();
                    if (chkExpAccount != null)
                    {
                        eebt.ExpAccountID = chkExpAccount.ExpAccountID;
                    }
                    _db.Entry(eebt).State = EntityState.Modified;
                }
            }
            _db.SaveChanges();
        }

        /// <summary>2026-12-07 손익범주 변경 (본인 작성 중 라인만, 1 영업 / 2 투자 / 3 재무)</summary>
        public void Custom6DocChangePLCategoryTemp(long tempID, int? plCategory, int accountID) {
            if (plCategory != null && (plCategory < 1 || plCategory > 3)) return;
            var eebt = _db.ExpETaxBillTemp.Find(tempID);
            if (eebt == null || eebt.ExpTempAccount == null || eebt.ExpTempAccount.AccountID != accountID) return;
            eebt.PLCategory = plCategory;
            _db.Entry(eebt).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public void EditExpETaxBillTempStandRemark(long tempID, int standID) {
            var eebt = _db.ExpETaxBillTemp.Find(tempID);
            if (eebt != null) {
                eebt.ExpStandRemarkID = standID;
                eebt.PLCategory = null;   // 2026-12-07 적요가 바뀌면 손익범주는 기본값/선택안내부터 다시
                //선택된 적요의 차변값(ExpAccount)을 적용
                var se = _db.ExpStandRemark.Find(standID);
                var chkExpAccount = se.ExpAccountStandRemark.FirstOrDefault();
                if (chkExpAccount != null)
                {
                    eebt.ExpAccountID = chkExpAccount.ExpAccountID;
                }
                _db.Entry(eebt).State = EntityState.Modified;
                _db.SaveChanges();
            }
                
        }

        public void EditExpETaxBillTempExpAccount(long tempID, int expAccountID) {
            var eebt = _db.ExpETaxBillTemp.Find(tempID);
            if (eebt != null)
            {
                eebt.ExpAccountID = expAccountID;
                _db.Entry(eebt).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public void ExpETaxBillTempChangeMemo(long tempID, string memo) {
            var eebt = _db.ExpETaxBillTemp.Find(tempID);
            if (eebt != null)
            {
                eebt.Memo = memo;
                _db.Entry(eebt).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public void ExpETaxBillTempChangeAccountingDate(long tempID, DateTime accountingDate) {
            var eebt = _db.ExpETaxBillTemp.Find(tempID);
            if (eebt != null)
            {
                eebt.AccountingDate = accountingDate;
                //2021-12-30 : 지급요청일은 회계일자 기준으로 익월 20일
                var dueDate = GetMonthDueDateManageByMonth(accountingDate);
                if (dueDate == null)
                {
                    dueDate = Convert.ToDateTime(eebt.AccountingDate.Value.AddMonths(1).ToString("yyyy-MM") + "-20");
                }
                eebt.DueDate = dueDate;
                _db.Entry(eebt).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public void EditExpETaxBillTempCostCenter(long tempID, int costID) {
            var eebt = _db.ExpETaxBillTemp.Find(tempID);
            if (eebt != null)
            {
                eebt.ExpCostCenterID = costID;
                _db.Entry(eebt).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public void EditExpETaxBillTempChangeAccount(long tempID, int corpID, int accountID) {
            var eebt = _db.ExpETaxBillTemp.Find(tempID);
            if (eebt != null)
            {
                eebt.UserID = accountID;
                //직원변경시 계좌정보 변경, 코스트 센터도 변경처리
                var account = _db.Account.Find(accountID);

                //추가개발건 : 2021-05-18 직원의 디폴트 CostCenterID가 해당 사업UNIT가 아닌경우에는 1 <<<< Select 처리
                var corp = _db.ApprovalCorporation.Find(corpID);
                var chk = _db.ExpCostCenter.Where(m => m.DTBUSINESSUNIT == corp.Name && m.ID == account.CostCenterID).Any();
                var costcenterID = 1;
                if (chk)
                {
                    costcenterID = (int)account.CostCenterID;
                }


                eebt.BankName = account.BankName;
                eebt.BankAccount = account.BankAccount;
                eebt.ExpCostCenterID = costcenterID;
                _db.Entry(eebt).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public int CheckValidationExpETaxBill(int accountID) {
            int result = 0;
            var eebts = _db.ExpETaxBillTemp.Where(m => m.ExpTempAccount.AccountID == accountID).ToList();

            if (eebts.Count() == 0) {
                result = 4;
                return result;
            }

            // 2026-12-07 손익범주: 팝업 사용 적요의 손익계정 라인은 선택필수
            var plPopupIDs = _db.ExpStandRemarkPLPopup.Where(m => m.UsePopup).Select(m => m.ExpStandRemarkID).ToList();
            var plSettings = ExpReviewRepo.GetPLAccountSettings(_db);
            if (eebts.Any(m => m.PLCategory == null && plPopupIDs.Contains(m.ExpStandRemarkID) && ExpReviewRepo.IsPLStandRemark(plSettings, m.ExpStandRemarkID)))
            {
                result = 16;
                return result;
            }

            foreach (var item in eebts)
            {
                if (result == 0)
                {
                    if (item.ExpStandRemarkID == 1)
                    {
                        result = 1;
                        return result;
                    }

                    if (item.ExpAccountID == 1)
                    {
                        result = 2;
                        return result;
                    }

                    if (item.ExpCostCenterID == 1)
                    {
                        result = 3;
                        return result;
                    }
                    if (item.SupplyAmt == 0)
                    {
                        result = 5;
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
        public IQueryable<ExpTaxList> GetExpTaxListAll()
        {
            var etls = _db.ExpTaxList.OrderBy(m => m.ID).AsQueryable();
            return etls;
        }

        public int GetApprovalCoporationIDByExpTaxListID(long expTaxListID)
        {
            var etl = _db.ExpTaxList.Find(expTaxListID);
            int result = 0;
            if (etl != null)
            {
                var corNum = etl.InvoiceeCorpNum;//공급받는자(드림타워)
                var cor = _db.ApprovalCorporation.Where(m => m.CompanyNo == corNum).FirstOrDefault();
                result = cor.ID;
            }

            return result;
        }

        public void ExpTaxBillListChangeStatus(int status, long[] etaxIDs, int accountID) {
            foreach (var id in etaxIDs)
            {
                var etb = _db.ExpTaxList.Find(id);
                if (etb != null)
                {
                    etb.TaxStatus = status;
                    _db.Entry(etb).State = EntityState.Modified;
                }
            }            
            _db.SaveChanges();
        }


        public void ChangeCorporation(int accountID, long? docID ) {
            var etbts = _db.ExpETaxBillTemp.Where(m => m.ExpTempAccount.AccountID == accountID).OrderBy(m => m.ID).ToList();
            if (etbts.Count() > 0) {
                _db.ExpETaxBillTemp.RemoveRange(etbts);
                _db.SaveChanges();
            }
            if (docID != null)
            {
                int etaID = 0;
                var eta = _db.ExpTempAccount.Where(m => m.AccountID == accountID).FirstOrDefault();
                if (eta != null)
                {
                    etaID = eta.ID;
                }
                var eebs = _db.ExpETaxBill.Where(m => m.ApprovalDocumentID == docID).OrderBy(m => m.ID).ToList();
                foreach (var eeb in eebs)
                {
                    ExpETaxBillTemp eebt = new ExpETaxBillTemp
                    {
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
                        PLCategory = eeb.PLCategory   // 2026-12-07 기존 손익범주 유지
                    };

                    _db.ExpETaxBillTemp.Add(eebt);
                }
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
        public void ExpETaxBillTempChangeDueDate(long tempID, DateTime dueDate)
        {
            var eebt = _db.ExpETaxBillTemp.Find(tempID);
            if (eebt != null)
            {                
                eebt.DueDate = dueDate;
                _db.Entry(eebt).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

    }
}
