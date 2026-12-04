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
    public class ExpAccountRepo : IExpAccount
    {
        protected GroupwareEntities _db;
        public ExpAccountRepo(GroupwareEntities db)
        {
            _db = db;
        }
      
        public List<ExpCompany> GetCompanies() {
            var coms = _db.ExpCompany.OrderBy(m => m.Name).ToList();
            return coms;
        }

        public IQueryable<ExpAccount> GetExpAccountsByCorporationID(int corID) {
            var expAccounts = _db.ExpAccount.Where(m => m.ExpCompanyID == corID).OrderBy(m => m.MainAccountID).AsQueryable();
            return expAccounts;
        }

        public ExpAccount GetExpAccountByCode(int accountID)
        {
            var account = _db.ExpAccount.Find(accountID);
            return account;
        }

        public void EditExpAccount(ExpAccount account) {
            _db.Entry(account).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public IQueryable<ExpStandRemark> GetExpStandRemarks(int corID) {
            var standRemarks = _db.ExpStandRemark.Where(m => m.ExpCompanyID == corID).OrderByDescending(m => m.Code).AsQueryable();
            return standRemarks;
        }

        public string GetExpStandRemarkMaxCodeByCorID(int corID) {
            var code = _db.ExpStandRemark.Where(m => m.ExpCompanyID == corID).OrderByDescending(m => m.Code).Select(m => m.Code).FirstOrDefault();
            return code;
        }

        public void AddExpStandRemark(ExpStandRemark esr) {
            _db.ExpStandRemark.Add(esr);
            _db.SaveChanges();
        }

        public bool DeleteStandRemark(int standRemarkID) {
            bool chk = true;
            var remark = _db.ExpStandRemark.Find(standRemarkID);
            if (remark != null) {

                //추후 반드시 표준적요를 결재문서에서 사용하였다면... 삭제 불가처리 해야함 chk = false;
                bool countChk = false;
                countChk = _db.ExpGeneral.Where(m => m.ExpStandRemarkID == standRemarkID).Any();
                if (!countChk) {
                    countChk = _db.ExpGeneralCardDetail.Where(m => m.ExpStandRemarkID == standRemarkID).Any();
                }
                if (!countChk)
                {
                    countChk = _db.ExpGeneralCardDetailTemp.Where(m => m.ExpStandRemarkID == standRemarkID).Any();
                }

                if (!countChk)
                {
                    countChk = _db.ExpGeneralTemp.Where(m => m.ExpStandRemarkID == standRemarkID).Any();
                }

                if (!countChk)
                {
                    countChk = _db.ExpETaxBill.Where(m => m.ExpStandRemarkID == standRemarkID).Any();
                }

                if (!countChk)
                {
                    countChk = _db.ExpETaxBillTemp.Where(m => m.ExpStandRemarkID == standRemarkID).Any();
                }

                if (!countChk)
                {
                    countChk = _db.ExpPrepayment.Where(m => m.ExpStandRemarkID == standRemarkID).Any();
                }

                if (!countChk)
                {
                    countChk = _db.ExpPrepaymentTemp.Where(m => m.ExpStandRemarkID == standRemarkID).Any();
                }

                if (!countChk)
                {
                    _db.ExpStandRemark.Remove(remark);
                    _db.SaveChanges();
                }
                else {
                    chk = false;
                }  
            }
            return chk;
        }

        public ExpStandRemark GetExpStandRemarkByCode(int standRemarkID) {
            var standRemark = _db.ExpStandRemark.Find(standRemarkID);
            return standRemark;
        }

        public ExpCompany GetExpCompanyByCode(int corID) {
            var cor = _db.ExpCompany.Find(corID);
            return cor;
        }

        public void EditExpStandRemark(ExpStandRemark standRemark) {
            _db.Entry(standRemark).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public ExpAccountStandRemark GetExpAccountStandRemarkByCode(int easrID) {
            var easr = _db.ExpAccountStandRemark.Find(easrID);
            return easr;
        }

        public void EditExpAccountStandRemark(ExpAccountStandRemark easr) {
            _db.Entry(easr).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public string GetCorporationInfo(int accountID) {
            var account = _db.Account.Find(accountID);
            var cor = _db.ExpCompany.Where(m => m.ID == account.ExpCompanyID).FirstOrDefault();

            string result = "";
            if (cor != null) {
                result = cor.ID + "_" + cor.Name;
            }
            return result;
        }

        public void RestoreExpStandRemarkCorporation(int expStandRemarkID, List<int> corporationIDs) {
            var oldLists = _db.ExpStandRemarkCorporation.Where(m => m.ExpStandRemarkID == expStandRemarkID).ToList();
            if (oldLists.Count() > 0) {
                _db.ExpStandRemarkCorporation.RemoveRange(oldLists);
                _db.SaveChanges();
            }

            foreach (var item in corporationIDs) {
                ExpStandRemarkCorporation esrc = new ExpStandRemarkCorporation { 
                    CorporationID = item,
                    ExpStandRemarkID = expStandRemarkID
                };
                _db.ExpStandRemarkCorporation.Add(esrc);
            }
            _db.SaveChanges();

        }

        public List<ApprovalCorporation> GetApprovalCorporations() {
            var lists = _db.ApprovalCorporation.OrderBy(m => m.ID).ToList();
            return lists;
        }

        public List<ExpStandRemarkCategory> GetExpStandRemarkCategoryAll() {
            var list = _db.ExpStandRemarkCategory.OrderBy(m => m.ID).ToList();
            return list;
        }

        public List<ExpAccount> GetExpAccountsByCodes(List<int> expAccountIDs) {
            var list = _db.ExpAccount.Where(m => expAccountIDs.Contains(m.ID)).OrderBy(m => m.NameEng).ToList();
            return list;
        }

        public List<ExpVatCategory> GetExpVatCategoryAll(int corporationID)
        {
            var expvatg = _db.ExpVatCategory.Where(m => m.Invtype == 2 && m.ExpCompanyID == corporationID).OrderBy(m => m.Category).ToList();
            return expvatg;
        }

        #region 2026-12-03 표준적요별 손익범주 선택안내 팝업 설정
        public List<ExpStandRemarkPLPopupVM> GetExpStandRemarkPLPopups(int corID, string searchStr, string popupUse)
        {
            var query = from sr in _db.ExpStandRemark
                        where sr.ExpCompanyID == corID
                        join p in _db.ExpStandRemarkPLPopup on sr.ID equals p.ExpStandRemarkID into pj
                        from p in pj.DefaultIfEmpty()
                        let acc = sr.ExpAccountStandRemark.Where(x => x.PartType == "C").Select(x => x.ExpAccount).FirstOrDefault()
                        select new ExpStandRemarkPLPopupVM
                        {
                            ExpStandRemarkID = sr.ID,
                            Code = sr.Code,
                            Name = sr.Name,
                            NameEng = sr.NameEng,
                            UseYn = sr.UseYn,
                            AccountName = acc == null ? null : acc.Name,
                            AccountNameEng = acc == null ? null : acc.NameEng,
                            MainAccountID = acc == null ? null : acc.MainAccountID,
                            UsePopup = p != null && p.UsePopup,
                            GuideMessage = p == null ? null : p.GuideMessage,
                            IsPLAccountSetting = p == null ? null : p.IsPLAccount
                        };

            if (!string.IsNullOrWhiteSpace(searchStr))
            {
                searchStr = searchStr.Trim();
                query = query.Where(m => m.Name.Contains(searchStr) || m.NameEng.Contains(searchStr) || m.Code.Contains(searchStr));
            }

            if (popupUse == "yes")
            {
                query = query.Where(m => m.UsePopup);
            }
            else if (popupUse == "no")
            {
                query = query.Where(m => !m.UsePopup);
            }

            var list = query.OrderBy(m => m.Code).ToList();
            foreach (var m in list) m.IsPLAccount = m.IsPLAccountSetting ?? m.AccountIsPL;   // 2026-12-04 손익계정여부 적용값
            return list;
        }

        public ExpStandRemarkPLPopup GetExpStandRemarkPLPopup(int standRemarkID)
        {
            return _db.ExpStandRemarkPLPopup.Find(standRemarkID);
        }

        /// <summary>
        /// 팝업 설정 저장(upsert). 해당 법인의 표준적요만 저장하며 저장된 건수를 반환한다.
        /// </summary>
        public int SaveExpStandRemarkPLPopups(int corID, List<ExpStandRemarkPLPopupVM> items, int accountID, long? serviceAuditID = null)
        {
            if (items == null || items.Count == 0) return 0;

            var ids = items.Select(m => m.ExpStandRemarkID).Distinct().ToList();
            // 해당 법인의 표준적요만 저장 (코드/명은 감사로그 상세에 함께 남김)
            var remarks = _db.ExpStandRemark.Where(m => m.ExpCompanyID == corID && ids.Contains(m.ID))
                             .Select(m => new { m.ID, m.Code, m.Name,
                                                MainAccountID = m.ExpAccountStandRemark.Where(x => x.PartType == "C").Select(x => x.ExpAccount.MainAccountID).FirstOrDefault() })
                             .ToList()
                             .ToDictionary(m => m.ID);
            var validIDs = remarks.Keys.ToList();
            var existing = _db.ExpStandRemarkPLPopup.Where(m => validIDs.Contains(m.ExpStandRemarkID)).ToDictionary(m => m.ExpStandRemarkID);
            var now = DateTime.Now;
            int count = 0;
            var changes = new List<ExpStandRemarkPLChangeVM>();

            foreach (var item in items.GroupBy(m => m.ExpStandRemarkID).Select(g => g.Last()))
            {
                if (!remarks.ContainsKey(item.ExpStandRemarkID)) continue;

                var message = string.IsNullOrWhiteSpace(item.GuideMessage) ? null : item.GuideMessage.Trim();
                if (message != null && message.Length > 200) message = message.Substring(0, 200);

                ExpStandRemarkPLPopup row;
                bool isNew = !existing.TryGetValue(item.ExpStandRemarkID, out row);

                // 바뀐 것이 없으면 저장/감사로그 상세 모두 건너뜀 (설정이 없으면 '사용 안함, 문구 없음'과 같음)
                bool beforeUse = isNew ? false : row.UsePopup;
                string beforeMsg = isNew ? null : (string.IsNullOrWhiteSpace(row.GuideMessage) ? null : row.GuideMessage);
                // 손익계정여부: 계정 기준과 같으면 NULL(계정 기준 따름), 다를 때만 지정값 저장
                bool accountIsPL = ExpReviewRepo.IsPLAccount(remarks[item.ExpStandRemarkID].MainAccountID);
                bool? plSetting = item.IsPLAccount == accountIsPL ? (bool?)null : item.IsPLAccount;
                bool? beforeSetting = isNew ? null : row.IsPLAccount;
                bool beforePL = beforeSetting ?? accountIsPL;
                if (beforeUse == item.UsePopup && beforeMsg == message && beforeSetting == plSetting) continue;

                if (isNew)
                {
                    row = new ExpStandRemarkPLPopup { ExpStandRemarkID = item.ExpStandRemarkID };
                    _db.ExpStandRemarkPLPopup.Add(row);
                }
                row.UsePopup = item.UsePopup;
                row.GuideMessage = message;
                row.IsPLAccount = plSetting;
                row.ModifyAccountID = accountID;
                row.ModifyDate = now;

                // 감사로그 상세에 남길 변경 내역
                var remark = remarks[item.ExpStandRemarkID];
                changes.Add(new ExpStandRemarkPLChangeVM
                {
                    Code = remark.Code,
                    Name = remark.Name,
                    IsNew = isNew,
                    BeforeUsePopup = isNew ? (bool?)null : beforeUse,
                    BeforeGuideMessage = beforeMsg,
                    AfterUsePopup = item.UsePopup,
                    AfterGuideMessage = message,
                    BeforeIsPLAccount = beforePL,
                    AfterIsPLAccount = item.IsPLAccount
                });
                count++;
            }

            if (count > 0)
            {
                // 감사로그([AuditTrail]가 이번 요청에 남긴 ServiceAudit)에 변경 전/후를 함께 저장 → 감사로그 > 표준적요관리 > [상세]
                // 1: Input 로그, 2: Validation 로그, 3: 요청처리결과로그, 4: DB저장로그(origin), 5: DB저장로그(new)
                if (serviceAuditID != null)
                {
                    _db.ServiceAuditDetail.Add(new ServiceAuditDetail
                    {
                        ServiceAuditID = serviceAuditID.Value,
                        SaveType = 5,
                        Detail = Newtonsoft.Json.JsonConvert.SerializeObject(changes)
                    });
                }
                _db.SaveChanges();
            }
            return count;
        }

        #endregion
    }
}
