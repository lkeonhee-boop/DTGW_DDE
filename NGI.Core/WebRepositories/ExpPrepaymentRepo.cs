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
    public class ExpPrepaymentRepo : IExpPrepayment
    {
        protected GroupwareEntities _db;
        public ExpPrepaymentRepo(GroupwareEntities db)
        {
            _db = db;
        }

        public List<ExpPrepaymentTemp> GetExpPrepaymentTempALL(int accountID) {
            var epts = _db.ExpPrepaymentTemp.Where(m => m.ExpTempAccount.AccountID == accountID).OrderBy(m => m.ID).ToList();
            return epts;
        }

        public List<ExpTrafficTemp> GetExpTrafficTempAll(int accountID)
        {
            var etts = _db.ExpTrafficTemp.Where(m => m.ExpTempAccount.AccountID == accountID).OrderBy(m => m.ID).ToList();
            return etts;
        }
        public List<ExpTrafficAmtTemp> GetExpTrafficAmtTempAll(int accountID)
        {
            var eta = _db.ExpTempAccount.Where(m => m.AccountID == accountID && m.TempType == 20).FirstOrDefault();
            if (eta == null)
            {
                //TempType 20: 출장비
                ExpTempAccount etaNew = new ExpTempAccount
                {
                    AccountID = accountID,
                    TempType = 20
                };
                eta = etaNew;
                _db.ExpTempAccount.Add(eta);
                _db.SaveChanges();
            }

            //예산           
            var etat = _db.ExpTrafficAmtTemp.Where(m => m.TempAccountID == eta.ID).FirstOrDefault();
            if (etat == null)
            {
                ExpTrafficAmtTemp etta = new ExpTrafficAmtTemp
                {
                    TempAccountID = eta.ID,
                    UserID = accountID,
                    TrafficType = "출장",
                    TrafficGbn = "해외",
                    ExpTraffic = 0,
                    ExpHotel = 0,
                    ExpMeat = 0,
                    ExpEtc = 0,
                    ExpPublic = 0,
                    ExpTot = 0,
                    ExpCurrency = "KRW",
                    CardYn = "예",
                    PreAmtYn = "아니요",
                    PreAmt = 0,
                    Remark = ""
                };
                _db.ExpTrafficAmtTemp.Add(etta);
                _db.SaveChanges();
            }

            var etts = _db.ExpTrafficAmtTemp.Where(m => m.ExpTempAccount.AccountID == accountID).OrderBy(m => m.ID).ToList();
            return etts;
        }

        public List<ExpTrafficEmpTemp> GetExpTrafficEmpTemp(long tempId)
        {
            var etts = _db.ExpTrafficEmpTemp.Where(m => m.ExpTrafficTemp.ID == tempId).OrderBy(m => m.ID).ToList();
            return etts;
        }
        public List<ExpTrafficEmp> GetExpTrafficEmp(long ETrafficID)
        {
            var etts = _db.ExpTrafficEmp.Where(m => m.ExpTraffic.ID == ETrafficID).OrderBy(m => m.ID).ToList();
            return etts;
        }

        public void AddExpPrepaymentTemp(int corpID, int accountID) {
            var eta = _db.ExpTempAccount.Where(m => m.AccountID == accountID && m.TempType == 6).FirstOrDefault();
            if (eta == null)
            {
                //TempType 6:선급금신청서
                ExpTempAccount etaNew = new ExpTempAccount
                {
                    AccountID = accountID,
                    TempType = 6
                };
                eta = etaNew;
                _db.ExpTempAccount.Add(eta);
                _db.SaveChanges();
            }

            var account = _db.Account.Find(accountID);
            //추가개발건 : 2021-05-18 직원의 디폴트 CostCenterID가 해당 사업UNIT가 아닌경우에는 1 <<<< Select 처리
            var corp = _db.ApprovalCorporation.Find(corpID);
            var chk = _db.ExpCostCenter.Where(m => m.DTBUSINESSUNIT == corp.Name && m.ID == account.CostCenterID).Any();
            var costcenterID = 1;
            if (chk)
            {
                costcenterID = (int)account.CostCenterID;
            }

            var toDay = DateTime.Now;
            ExpPrepaymentTemp ept = new ExpPrepaymentTemp
            {
                TempAccountID = eta.ID,
                UserID = accountID,
                ExpStandRemarkID = 1,
                ExpAccountID = 1,
                ExpCurrencyID = 1,
                ExpCostCenterID = costcenterID,
                RequestReason = "",
                Memo = "",
                Amount = 0,
                BankName = account.BankName,
                BankAccount = account.BankAccount,
                IsCash = false,
                AccountingDate = toDay,
                DueDate = null
            };

            _db.ExpPrepaymentTemp.Add(ept);
            _db.SaveChanges();

        }

        public void DeleteExpTrafficTemp(int accountId )
        {
            var etf = _db.ExpTrafficTemp.Where(m => m.ExpTempAccount.AccountID == accountId).ToList();
            if (etf.Count() > 0)
            {
                _db.ExpTrafficTemp.RemoveRange(etf);
                _db.SaveChanges();
            }

            var etaf = _db.ExpTrafficAmtTemp.Where(m => m.ExpTempAccount.AccountID == accountId).ToList();
            if (etaf.Count() > 0)
            {
                _db.ExpTrafficAmtTemp.RemoveRange(etaf);
                _db.SaveChanges();
            }
        }

        public void DeleteExpPrepaymentTemp(long tempID) {
            var ept = _db.ExpPrepaymentTemp.Find(tempID);
            _db.ExpPrepaymentTemp.Remove(ept);
            _db.SaveChanges();
        }
        
        public void DeleteExpTrafficTemp(long tempID)
        {
            var ept = _db.ExpTrafficTemp.Find(tempID);
            _db.ExpTrafficTemp.Remove(ept);
            _db.SaveChanges();
        }

        public void DeleteExpTrafficEmpTemp(long tempID)
        {
            var ept = _db.ExpTrafficEmpTemp.Find(tempID);
            if (ept != null)
            {
                var eTempID = ept.ETrafficTempID;

                _db.ExpTrafficEmpTemp.Remove(ept);
                _db.SaveChanges();

                var etecnt = _db.ExpTrafficEmpTemp.Where(m => m.ETrafficTempID == eTempID).Count();
                var ept2 = _db.ExpTrafficTemp.Find(eTempID);
                ept2.PCnt = etecnt;
                _db.Entry(ept2).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }
        public void Custom7DocChangeCurrency(long tempID, int curID) {
            var ept = _db.ExpPrepaymentTemp.Find(tempID);
            if (ept != null)
            {
                ept.ExpCurrencyID = curID;
                //2020-05-18 법인의 통화가 원화일때 소수점 제외 처리한다.
                if (_db.ExpCurrency.Find(curID).Code == "KRW")
                {
                    ept.Amount = Math.Round(ept.Amount, MidpointRounding.AwayFromZero);
                }
                _db.Entry(ept).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }
        
        public void Custom20DocChangeCurrency(long tempID, string currency)
        {
            var ept = _db.ExpTrafficAmtTemp.Find(tempID);
            if (ept != null)
            {
                ept.ExpCurrency = currency;
                //2020-05-18 법인의 통화가 원화일때 소수점 제외 처리한다.
              
                _db.Entry(ept).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }        

        public void Custom7DocChangePayType(long tempID, bool payType) {
            var ept = _db.ExpPrepaymentTemp.Find(tempID);
            if (ept != null)
            {
                ept.IsCash = payType;
                _db.Entry(ept).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public void Custom7DocChangeAccountingDate(long tempID, DateTime accountingDate) {
            var ept = _db.ExpPrepaymentTemp.Find(tempID);
            if (ept != null)
            {
                ept.AccountingDate = accountingDate;
                _db.Entry(ept).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public void Custom20DocChangeStartDate(long tempID, string startDate)
        {
            var ept = _db.ExpTrafficTemp.Find(tempID);
            if (ept != null)
            {
                ept.StartDate = startDate;
                _db.Entry(ept).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public void Custom20DocChangeEndDate(long tempID, string endDate)
        {
            var ept = _db.ExpTrafficTemp.Find(tempID);
            if (ept != null)
            {
                ept.EndDate = endDate;
                _db.Entry(ept).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public void Custom7DocChangeDueDate(long tempID, DateTime? dueDate) {
            var ept = _db.ExpPrepaymentTemp.Find(tempID);
            if (ept != null)
            {
                if (ept.DueDate == null)
                {
                    //처음 클릭시에는 익월 20일로 설정
                    var setDate = Convert.ToDateTime(DateTime.Now.AddMonths(1).ToString("yyyy-MM") + "-10");
                    ept.DueDate = setDate;
                }
                else
                {
                    ept.DueDate = dueDate;
                }
                
                _db.Entry(ept).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public void EditExpPrepaymentTempChangeAccount(long tempID, int corpID, int accountID) {
            var ept = _db.ExpPrepaymentTemp.Find(tempID);
            if (ept != null)
            {
                ept.UserID = accountID;
                //직원변경시 계좌정보 변경
                var account = _db.Account.Find(accountID);
                ept.BankName = account.BankName;
                ept.BankAccount = account.BankAccount;

                //추가개발건 : 2021-05-18 직원의 디폴트 CostCenterID가 해당 사업UNIT가 아닌경우에는 1 <<<< Select 처리
                var corp = _db.ApprovalCorporation.Find(corpID);
                var chk = _db.ExpCostCenter.Where(m => m.DTBUSINESSUNIT == corp.Name && m.ID == account.CostCenterID).Any();
                var costcenterID = 1;
                if (chk)
                {
                    costcenterID = (int)account.CostCenterID;
                }

                ept.ExpCostCenterID = costcenterID;
                _db.Entry(ept).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public void EditExpTrafficEmpTempChangeAccount(long tempID, int accountID)
        {
            var ept = _db.ExpTrafficTemp.Find(tempID);
            if (ept != null)           
            {
                ExpTrafficEmpTemp ete = new ExpTrafficEmpTemp
                {
                    ETrafficTempID = ept.ID,
                    AccountID= accountID
                };
                _db.ExpTrafficEmpTemp.Add(ete);
                _db.SaveChanges();

                var etecnt = _db.ExpTrafficEmpTemp.Where(m => m.ETrafficTempID == tempID).Count();
                ept.PCnt = etecnt;
                _db.Entry(ept).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public void ExpPrepaymentTempChangeMemo(long tempID, string memo) {
            var ept = _db.ExpPrepaymentTemp.Find(tempID);
            if (ept != null)
            {
                ept.Memo = memo;
                _db.Entry(ept).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }
        public void ExpTrafficTempChangeStartPlace(long tempID, string startPlace)
        {
            var ept = _db.ExpTrafficTemp.Find(tempID);
            if (ept != null)
            {
                ept.StartPlace = startPlace;
                _db.Entry(ept).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }
        public void ExpTrafficTempChangeDestination(long tempID, string destination)
        {
            var ept = _db.ExpTrafficTemp.Find(tempID);
            if (ept != null)
            {
                ept.Destination = destination;
                _db.Entry(ept).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }
        public void ExpTrafficTempChangeMethod(long tempID, string method)
        {
            var ept = _db.ExpTrafficTemp.Find(tempID);
            if (ept != null)
            {
                ept.Method = method;
                _db.Entry(ept).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }
        public void ExpTrafficTempChangeFlightNumber(long tempID, string flightNumber)
        {
            var ept = _db.ExpTrafficTemp.Find(tempID);
            if (ept != null)
            {
                ept.FlightNumber = flightNumber;
                _db.Entry(ept).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }
        public void ExpTrafficTempChangePersonCnt(long tempID, int personCnt)
        {
            var ept = _db.ExpTrafficTemp.Find(tempID);
            if (ept != null)
            {
                ept.PCnt = personCnt;
                _db.Entry(ept).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public void ExpTrafficTempChangePurpose(long tempID, string purpose)
        {
            var ept = _db.ExpTrafficTemp.Find(tempID);
            if (ept != null)
            {
                ept.Purpose = purpose;
                _db.Entry(ept).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public void ExpTrafficTempChangeMile(long tempID, decimal mile)
        {
            var ept = _db.ExpTrafficTemp.Find(tempID);
            if (ept != null)
            {
                ept.Mile = mile;
                _db.Entry(ept).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }


        public void ExpPrepaymentTempChangeRequestReason(long tempID, string requestReason) {
            var ept = _db.ExpPrepaymentTemp.Find(tempID);
            if (ept != null)
            {
                ept.RequestReason = requestReason;
                _db.Entry(ept).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        /// <summary>2026-12-09 손익범주 변경 (본인 작성 중 라인만, 1 영업 / 2 투자 / 3 재무)</summary>
        public void Custom7DocChangePLCategoryTemp(long tempID, int? plCategory, int accountID) {
            if (plCategory != null && (plCategory < 1 || plCategory > 3)) return;
            var ept = _db.ExpPrepaymentTemp.Find(tempID);
            if (ept == null || ept.ExpTempAccount == null || ept.ExpTempAccount.AccountID != accountID) return;
            ept.PLCategory = plCategory;
            _db.Entry(ept).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public void ExpPrepaymentTempStandRemark(long tempID, int standID) {
            var ept = _db.ExpPrepaymentTemp.Find(tempID);
            if (ept != null)
            {
                ept.ExpStandRemarkID = standID;
                ept.PLCategory = null;   // 2026-12-09 적요가 바뀌면 손익범주는 기본값/선택안내부터 다시
                //선택된 적요의 차변값(ExpAccount)을 적용
                var se = _db.ExpStandRemark.Find(standID);
                var chkExpAccount = se.ExpAccountStandRemark.FirstOrDefault();
                if (chkExpAccount != null)
                {
                    ept.ExpAccountID = chkExpAccount.ExpAccountID;
                }
                _db.Entry(ept).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public void EditExpPrepaymentTempExpAccount(long tempID, int expAccountID) {
            var ept = _db.ExpPrepaymentTemp.Find(tempID);
            if (ept != null)
            {
                ept.ExpAccountID = expAccountID;
                _db.Entry(ept).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public void EditExpPrepaymentTempCostCenter(long tempID, int costID) {
            var ept = _db.ExpPrepaymentTemp.Find(tempID);
            if (ept != null)
            {
                ept.ExpCostCenterID = costID;
                _db.Entry(ept).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public void ExpPrepaymentTempChangeAmount(long tempID, decimal amo) {
            var ept = _db.ExpPrepaymentTemp.Find(tempID);
            if (ept != null)
            {
                ept.Amount = amo;

                //2020-05-18 법인의 통화가 원화일때 소수점 제외 처리한다.
                if (ept.ExpCurrency.Code == "KRW")
                {
                    ept.Amount = Math.Round(ept.Amount, MidpointRounding.AwayFromZero);
                }
                _db.Entry(ept).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }
        public void ExpTrafficAmtTempChangeAmount(long tempID, decimal amo, string Gbn)
        {
            var ept = _db.ExpTrafficAmtTemp.Find(tempID);
            if (ept != null)
            {
                switch (Gbn)
                {
                    case "1":
                        ept.ExpTraffic = amo;
                        break;
                    case "2":
                        ept.ExpHotel = amo;
                        break;
                    case "3":
                        ept.ExpMeat = amo;
                        break;
                    case "4":
                        ept.ExpEtc = amo;
                        break;
                    case "5":
                        ept.ExpPublic = amo;
                        break;
                }

                var totamt = ept.ExpTraffic + ept.ExpHotel + ept.ExpMeat + ept.ExpEtc + ept.ExpPublic;
                ept.ExpTot = totamt;
                _db.Entry(ept).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }
        
        public void ExpTrafficAmtTempChangeCurrency(long tempID, string currency)
        {
            var ept = _db.ExpTrafficAmtTemp.Find(tempID);
            if (ept != null)
            {
                ept.ExpCurrency = currency;

                _db.Entry(ept).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public void ExpTrafficAmtTempChangeCardYn(long tempID, string cardYn)
        {
            var ept = _db.ExpTrafficAmtTemp.Find(tempID);
            if (ept != null)
            {
                ept.CardYn = cardYn;

                _db.Entry(ept).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public void ExpTrafficAmtTempChangePreAmtYn(long tempID, string preAmtYn)
        {
            var ept = _db.ExpTrafficAmtTemp.Find(tempID);
            if (ept != null)
            {
                ept.PreAmtYn = preAmtYn;

                _db.Entry(ept).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }
                
        public void ExpTrafficAmtTempChangePreAmt(long tempID, decimal preAmt)
        {
            var ept = _db.ExpTrafficAmtTemp.Find(tempID);
            if (ept != null)
            {
                ept.PreAmt = preAmt;

                _db.Entry(ept).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public void ExpTrafficAmtTempChangeRemark(long tempID, string remark)
        {
            var ept = _db.ExpTrafficAmtTemp.Find(tempID);
            if (ept != null)
            {
                ept.Remark = remark;

                _db.Entry(ept).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public void ExpTrafficAmtTempChangeTrafficType(long tempID, string trafficType)
        {
            var ept = _db.ExpTrafficAmtTemp.Find(tempID);
            if (ept != null)
            {
                ept.TrafficType = trafficType;

                _db.Entry(ept).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public void ExpTrafficAmtTempChangeTrafficGbn(long tempID, string trafficGbn)
        {
            var ept = _db.ExpTrafficAmtTemp.Find(tempID);
            if (ept != null)
            {
                ept.TrafficGbn = trafficGbn;

                _db.Entry(ept).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public int CheckValidationExpPrepayment(int accountID) {
            int result = 0;
            var epts = _db.ExpPrepaymentTemp.Where(m => m.ExpTempAccount.AccountID == accountID).ToList();

            if (epts.Count() == 0) {
                result = 5;
                return result;
            }

            foreach (var item in epts)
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

                    if (string.IsNullOrEmpty(item.RequestReason))
                    {
                        result = 4;
                        return result;
                    }

                    if (item.Amount == 0)
                    {
                        result = 6;
                        return result;
                    }

                    if (item.DueDate == null)
                    {
                        result = 7;
                        return result;
                    }
                }
            }

            // 2026-12-09 손익범주: 팝업 사용 적요의 손익계정 라인은 선택필수
            var plPopupIDs = _db.ExpStandRemarkPLPopup.Where(m => m.UsePopup).Select(m => m.ExpStandRemarkID).ToList();
            var plSettings = ExpReviewRepo.GetPLAccountSettings(_db);
            if (epts.Any(m => m.PLCategory == null && plPopupIDs.Contains(m.ExpStandRemarkID) && ExpReviewRepo.IsPLStandRemark(plSettings, m.ExpStandRemarkID)))
            {
                result = 8;
                return result;
            }

            return result;
        }

        public IQueryable<ExpPrepayment> GetExpPrePaymentByAccountCode(int accountID) {
            //내가 작성한 선급금신청서의 내역은 모두, 내 이름으로 등록되어 있는 선급금신청서의 내역은 내것만
            //_db.Department.Where(m=>m.Account == accountID)
            var DelegatorID = _db.Account.Where(m => m.DelegatorID == accountID).Select(p => p.ID).FirstOrDefault();
//            var list = _db.ExpPrepayment.Where(m => m.ApprovalDocument.IsApprovalEnd && !m.ExpAdjustmentPrepayment.Where(p => p.AdjustmentStatus == 3).Any() && (m.ApprovalDocument.AccountID == accountID || m.UserID == accountID || m.Account.DepartmentID ==341 )).OrderByDescending(m => m.ApprovalDocument.RegDate).AsQueryable();
            var list = _db.ExpPrepayment.Where(m => m.ApprovalDocument.IsApprovalEnd && !m.ExpAdjustmentPrepayment.Where(p => p.AdjustmentStatus == 3).Any() && (m.ApprovalDocument.AccountID == accountID || m.UserID == accountID || m.ApprovalDocument.AccountID == DelegatorID || m.UserID == DelegatorID)).OrderByDescending(m => m.ApprovalDocument.RegDate).AsQueryable();
            return list;
        }

        

        public List<ExpPrepayment> GetExpPrePaymentsByCodes(List<long> prePaymentIDs) {
            var list = _db.ExpPrepayment.Where(m => prePaymentIDs.Contains(m.ID)).OrderByDescending(m => m.ApprovalDocument.RegDate).ToList();
            return list;
        }

        public List<ExpAdjustmentTemp> GetExpAdjustmentTempALL(int accountID) {
            var list = _db.ExpAdjustmentTemp.Where(m => m.ExpTempAccount.AccountID == accountID).OrderBy(m => m.ID).ToList();
            return list;
        }

        public void Custom10DocChangeCorporation(int accountID) {
            var list = _db.ExpAdjustmentTemp.Where(m => m.ExpTempAccount.AccountID == accountID).OrderBy(m => m.ID).ToList();
            foreach (var item in list) {
                item.ExpCostCenterID = 1;
                item.ExpAccountID = 1;
                item.ExpStandRemarkID = 1;
                item.PLCategory = null;   // 2026-12-09 적요 초기화 → 손익범주도 초기화
                _db.Entry(item).State = EntityState.Modified;
            }
            _db.SaveChanges();
        }

        public void Custom7DocChangeCorporation(int accountID)
        {
            var list = _db.ExpPrepaymentTemp.Where(m => m.ExpTempAccount.AccountID == accountID).OrderBy(m => m.ID).ToList();
            foreach (var item in list) {
                item.ExpCostCenterID = 1;
                item.ExpAccountID = 1;
                item.ExpStandRemarkID = 1;
                item.PLCategory = null;   // 2026-12-09 적요 초기화 → 손익범주도 초기화
                _db.Entry(item).State = EntityState.Modified;
            }
            _db.SaveChanges();

        }

        public void AddAdjustmentTemp(int corpID, int accountID, int tempType) {
            var eta = _db.ExpTempAccount.Where(m => m.AccountID == accountID && m.TempType == tempType).FirstOrDefault();
            if (eta != null) {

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

                ExpAdjustmentTemp eat = new ExpAdjustmentTemp {
                    TempAccountID = eta.ID,
                    ExpStandRemarkID = 1,
                    ExpAccountID = 1,
                    ExpMemo = "",
                    ExpCustomerID = 1,
                    ExpDate = toDay,
                    ExpCurrencyID = 1,
                    SupplyAmt = 0,
                    Vat = 0,
                    TotalAmt = 0,
                    ExpCostCenterID = costcenterID,
                    BankName = account.BankName,
                    BankAccount = account.BankAccount,
                    AccountingDate = toDay
                };
                _db.ExpAdjustmentTemp.Add(eat);
                _db.SaveChanges();

            }
        }

        public void DeleteAdjustmentTemp(long tempID)
        {
            var dat = _db.ExpAdjustmentTemp.Find(tempID);
            _db.ExpAdjustmentTemp.Remove(dat);
            _db.SaveChanges();
        }


        /// <summary>2026-12-09 손익범주 변경 (본인 작성 중 라인만, 1 영업 / 2 투자 / 3 재무)</summary>
        public void Custom10DocChangePLCategoryTemp(long tempID, int? plCategory, int accountID) {
            if (plCategory != null && (plCategory < 1 || plCategory > 3)) return;
            var eat = _db.ExpAdjustmentTemp.Find(tempID);
            if (eat == null || eat.ExpTempAccount == null || eat.ExpTempAccount.AccountID != accountID) return;
            eat.PLCategory = plCategory;
            _db.Entry(eat).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public void ExpAdjustmentTempStandRemark(long tempID, int standID) {
            var ept = _db.ExpAdjustmentTemp.Find(tempID);
            if (ept != null)
            {
                ept.ExpStandRemarkID = standID;
                ept.PLCategory = null;   // 2026-12-09 적요가 바뀌면 손익범주는 기본값/선택안내부터 다시
                //선택된 적요의 차변값(ExpAccount)을 적용
                var se = _db.ExpStandRemark.Find(standID);
                var chkExpAccount = se.ExpAccountStandRemark.FirstOrDefault();
                if (chkExpAccount != null)
                {
                    ept.ExpAccountID = chkExpAccount.ExpAccountID;
                }
                _db.Entry(ept).State = EntityState.Modified;
                _db.SaveChanges();

                ExpAdjustmentCalculator(tempID,true);
            }

        }

        public void EditExpAdjustmentTempExpAccount(long tempID, int expAccountID) {
            var ept = _db.ExpAdjustmentTemp.Find(tempID);
            if (ept != null)
            {
                ept.ExpAccountID = expAccountID;
                _db.Entry(ept).State = EntityState.Modified;
                _db.SaveChanges();
            }

        }


        public void Custom10DocChangeMemoTemp(long tempID, string memo) {
            var ept = _db.ExpAdjustmentTemp.Find(tempID);
            if (ept != null)
            {
                ept.ExpMemo = memo;
                _db.Entry(ept).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public void EditExpAdjustmentTempCostCenter(long tempID, int costID) {
            var ept = _db.ExpAdjustmentTemp.Find(tempID);
            if (ept != null)
            {
                ept.ExpCostCenterID = costID;
                _db.Entry(ept).State = EntityState.Modified;
                _db.SaveChanges();
            }

        }

        public void Custom10DocChangeCurrency(long tempID, int currencyID) {
            var ept = _db.ExpAdjustmentTemp.Find(tempID);
            if (ept != null)
            {
                ept.ExpCurrencyID = currencyID;

                var cur = _db.ExpCurrency.Find(currencyID);
                if (cur.Code == "KRW")
                {
                    ept.SupplyAmt = Math.Truncate(ept.SupplyAmt);
                    ept.Vat = Math.Truncate(ept.Vat);
                    ept.TotalAmt = ept.SupplyAmt + ept.Vat;
                }

                _db.Entry(ept).State = EntityState.Modified;
                _db.SaveChanges();

                ExpAdjustmentCalculator(tempID, true);
            }
        }


        public void EditAdjustmentTempChangeCustomer(long tempID, int custID) {
            var ept = _db.ExpAdjustmentTemp.Find(tempID);
            if (ept != null)
            {
                ept.ExpCustomerID = custID;
                _db.Entry(ept).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public void Custom10DocChangeAppDate(long tempID, DateTime appDate) {
            var ept = _db.ExpAdjustmentTemp.Find(tempID);
            if (ept != null)
            {
                ept.ExpDate = appDate;
                _db.Entry(ept).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public void Custom10DocChangeAccountingDate(long tempID, DateTime accountingDate) {
            var ept = _db.ExpAdjustmentTemp.Find(tempID);
            if (ept != null)
            {
                ept.AccountingDate = accountingDate;
                _db.Entry(ept).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public void Custom10DocChangeAmountTemp(string flag, long tempID, decimal amo)
        {
            var ept = _db.ExpAdjustmentTemp.Find(tempID);
            var cur = _db.ExpCurrency.Find(ept.ExpCurrencyID);
            if (ept != null)
            {
                switch (flag)
                {
                    case "suply":
                        ept.SupplyAmt = amo;
                        if (cur.Code == "KRW")
                        {
                            ept.SupplyAmt = Math.Truncate(amo);
                        }
                        _db.Entry(ept).State = EntityState.Modified;
                        _db.SaveChanges();

                        ExpAdjustmentCalculator(tempID,true);
                        break;
                    case "vat":
                        ept.Vat = amo;
                        if (cur.Code == "KRW")
                        {
                            ept.Vat = Math.Truncate(amo);
                        }
                        _db.Entry(ept).State = EntityState.Modified;
                        _db.SaveChanges();

                        ExpAdjustmentCalculator(tempID,false);
                        break;
                }
            }
        }

        //2020-06-29 : ExpStandRemark.VatRate = 0 이면 부가세 금액이 있어도 0원 처리, 아니면 자동계산
        private void ExpAdjustmentCalculator(long tempID,bool flag) {
            var ept = _db.ExpAdjustmentTemp.Find(tempID);
            var esr = ept.ExpStandRemark;
            var cur = _db.ExpCurrency.Find(ept.ExpCurrencyID);

            if (cur.Code == "KRW")
            {
                ept.SupplyAmt = Math.Truncate(ept.SupplyAmt);
                if (esr.VatRate != 0)
                {
                    if (flag)
                    {
                        ept.Vat = Math.Truncate(ept.SupplyAmt * esr.VatRate / 100);
                    }
                }
                else
                {
                    ept.Vat = 0;
                }
            }
            else
            {
                if (esr.VatRate != 0)
                {
                    if (flag)
                    {
                        ept.Vat = Math.Truncate(ept.SupplyAmt * esr.VatRate) / 100;
                    }
                }
                else
                {
                    ept.Vat = 0;
                }
            }

            ept.TotalAmt = ept.SupplyAmt + ept.Vat;
            _db.Entry(ept).State = EntityState.Modified;
            _db.SaveChanges();
        }



        public int CheckValidationExpAdjustment(int accountID) {
            int result = 0;
            //공급가 1, 적요 2, 비용계정과목 3, 코스트센터 4, 거래처 5, 정산내역이 없는경우 6

            var eats = _db.ExpAdjustmentTemp.Where(m => m.ExpTempAccount.AccountID == accountID).ToList();
            //정산내역이 없어도 처리되도록 수정
            //if (eats.Count() == 0 || eats == null) {
            //    result = 6;
            //    return result;
            //}

            foreach (var item in eats) {
                if (item.TotalAmt == 0)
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

                if (item.ExpCustomerID == 1)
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

            // 2026-12-09 손익범주: 팝업 사용 적요의 손익계정 라인은 선택필수
            var plPopupIDs = _db.ExpStandRemarkPLPopup.Where(m => m.UsePopup).Select(m => m.ExpStandRemarkID).ToList();
            var plSettings = ExpReviewRepo.GetPLAccountSettings(_db);
            if (eats.Any(m => m.PLCategory == null && plPopupIDs.Contains(m.ExpStandRemarkID) && ExpReviewRepo.IsPLStandRemark(plSettings, m.ExpStandRemarkID)))
            {
                result = 16;
                return result;
            }

            return result;
        }

        public int CheckValidationExpTraffic(int accountID)
        {
            int result = 0;
            //공급가 1, 적요 2, 비용계정과목 3, 코스트센터 4, 거래처 5, 정산내역이 없는경우 6

            var eats = _db.ExpTrafficTemp.Where(m => m.UserID == accountID).ToList();
            //정산내역이 없어도 처리되도록 수정
            if (eats.Count() == 0 || eats == null) {
                result = 1;
                return result;
            }

            foreach (var item in eats)
            {
                if (item.StartPlace == "")
                {
                    result = 2;
                    return result;
                }

                if (item.Destination== "")
                {
                    result = 3;
                    return result;
                }

                if (item.PCnt == 0)
                {
                    result = 4;
                    return result;
                }

                if (item.Purpose == "")
                {
                    result = 5;
                    return result;
                }
                if (item.Mile == 0)
                {
                    if (item.Method != "미사용")
                    {
                        result = 9;
                        return result;
                    }
                }
            }

            var eatas = _db.ExpTrafficAmtTemp.Where(m => m.UserID == accountID).ToList();
            //정산내역이 없어도 처리되도록 수정
            if (eatas.Count() == 0 || eatas == null)
            {
                result = 6;
                return result;
            }

            foreach (var item in eatas)
            {
                if (item.ExpTot == 0)
                {
                    result = 7;
                    return result;
                }

                if (item.Remark == "")
                {
                    result = 8;
                    return result;
                }

            }



            return result;
        }

        public long[] GetExpPrepaymentIDsByDocCode(long docID) {
            var list = _db.ExpAdjustmentPrepayment.Where(m => m.ApprovalDocumentID == docID).Select(m => m.PrepaymentID).ToArray();
            return list;
        }

        public void ChangeExpAdjustmentStatus(long docID, int approvalType) {
            var list = _db.ExpAdjustmentPrepayment.Where(m => m.ApprovalDocumentID == docID).ToList();
            foreach (var item in list) {
                if (approvalType == 5)
                {
                    item.AdjustmentStatus = 3; 
                    _db.Entry(item).State = EntityState.Modified;
                }
                else if(approvalType == 4) {
                    item.AdjustmentStatus = 2;
                    _db.Entry(item).State = EntityState.Modified;
                }
            }
            _db.SaveChanges();

        }

        #region [출장/교통비]
        public void AddExpTrifficTemp(int corpID, int accountID)
        {
            var eta = _db.ExpTempAccount.Where(m => m.AccountID == accountID && m.TempType == 20).FirstOrDefault();
            if (eta == null)
            {
                //TempType 20: 출장비
                ExpTempAccount etaNew = new ExpTempAccount
                {
                    AccountID = accountID,
                    TempType = 20
                };
                eta = etaNew;
                _db.ExpTempAccount.Add(eta);
                _db.SaveChanges();
            }

            var account = _db.Account.Find(accountID);
           
            var toDay = DateTime.Now;
            ExpTrafficTemp ett = new ExpTrafficTemp
            {
                TempAccountID = eta.ID,
                UserID = accountID,                
                StartDate = toDay.ToString("yyyy-MM-dd"),
                EndDate = toDay.ToString("yyyy-MM-dd"),
                StartPlace = "",
                Destination = "",
                Method = "항공",
                FlightNumber = "",
                PCnt = 0,
                TrafficEmp = 0,
                Mile = 0,
                Purpose = ""
            };
            _db.ExpTrafficTemp.Add(ett);
            _db.SaveChanges();

            //예산           
            var etat = _db.ExpTrafficAmtTemp.Where(m => m.TempAccountID == eta.ID).FirstOrDefault();
            if (etat == null)
            {
                ExpTrafficAmtTemp etta = new ExpTrafficAmtTemp
                {
                    TempAccountID = eta.ID,
                    UserID = accountID,
                    TrafficType = "출장",
                    TrafficGbn = "해외",
                    ExpTraffic = 0,
                    ExpHotel = 0,
                    ExpMeat = 0,
                    ExpEtc = 0,
                    ExpPublic=0,
                    ExpTot = 0,
                    ExpCurrency = "KRW",
                    CardYn = "예",
                    PreAmtYn = "예",
                    PreAmt = 0,
                    Remark = ""
                };
                _db.ExpTrafficAmtTemp.Add(etta);
                _db.SaveChanges();
            }
        }
        #endregion

    }
}
