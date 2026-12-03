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
                            GuideMessage = p == null ? null : p.GuideMessage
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

            return query.OrderBy(m => m.Code).ToList();
        }

        public ExpStandRemarkPLPopup GetExpStandRemarkPLPopup(int standRemarkID)
        {
            return _db.ExpStandRemarkPLPopup.Find(standRemarkID);
        }

        /// <summary>
        /// 팝업 설정 저장(upsert). 해당 법인의 표준적요만 저장하며 저장된 건수를 반환한다.
        /// </summary>
        public int SaveExpStandRemarkPLPopups(int corID, List<ExpStandRemarkPLPopupVM> items, int accountID)
        {
            if (items == null || items.Count == 0) return 0;

            var ids = items.Select(m => m.ExpStandRemarkID).Distinct().ToList();
            var validIDs = _db.ExpStandRemark.Where(m => m.ExpCompanyID == corID && ids.Contains(m.ID)).Select(m => m.ID).ToList();
            var existing = _db.ExpStandRemarkPLPopup.Where(m => validIDs.Contains(m.ExpStandRemarkID)).ToDictionary(m => m.ExpStandRemarkID);
            var now = DateTime.Now;
            int count = 0;

            foreach (var item in items.GroupBy(m => m.ExpStandRemarkID).Select(g => g.Last()))
            {
                if (!validIDs.Contains(item.ExpStandRemarkID)) continue;

                var message = string.IsNullOrWhiteSpace(item.GuideMessage) ? null : item.GuideMessage.Trim();
                if (message != null && message.Length > 200) message = message.Substring(0, 200);

                ExpStandRemarkPLPopup row;
                if (!existing.TryGetValue(item.ExpStandRemarkID, out row))
                {
                    row = new ExpStandRemarkPLPopup { ExpStandRemarkID = item.ExpStandRemarkID };
                    _db.ExpStandRemarkPLPopup.Add(row);
                }
                row.UsePopup = item.UsePopup;
                row.GuideMessage = message;
                row.ModifyAccountID = accountID;
                row.ModifyDate = now;
                count++;
            }

            _db.SaveChanges();
            return count;
        }
        #endregion
    }
}
