using NGI.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.WebInterfaces
{
    public interface IExpAccount
    {
        
        ExpAccount GetExpAccountByCode(int accountID);
        void EditExpAccount(ExpAccount account);
        List<ExpCompany> GetCompanies();
        IQueryable<ExpAccount> GetExpAccountsByCorporationID(int corID);
        IQueryable<ExpStandRemark> GetExpStandRemarks(int corID);
        string GetExpStandRemarkMaxCodeByCorID(int corID);
        void AddExpStandRemark(ExpStandRemark esr);
        bool DeleteStandRemark(int standRemarkID);
        ExpStandRemark GetExpStandRemarkByCode(int standRemarkID);
        ExpCompany GetExpCompanyByCode(int corID);
        void EditExpStandRemark(ExpStandRemark standRemark);
        ExpAccountStandRemark GetExpAccountStandRemarkByCode(int easrID);
        void EditExpAccountStandRemark(ExpAccountStandRemark easr);
        string GetCorporationInfo(int accountID);
        void RestoreExpStandRemarkCorporation(int expStandRemarkID,List<int> corporationIDs);
        List<ApprovalCorporation> GetApprovalCorporations();
        List<ExpStandRemarkCategory> GetExpStandRemarkCategoryAll();
        List<ExpAccount> GetExpAccountsByCodes(List<int> expAccountIDs);
        List<ExpVatCategory> GetExpVatCategoryAll(int corporationID);
    }
}
