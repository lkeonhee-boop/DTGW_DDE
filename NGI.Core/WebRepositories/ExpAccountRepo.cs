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
    }
}
