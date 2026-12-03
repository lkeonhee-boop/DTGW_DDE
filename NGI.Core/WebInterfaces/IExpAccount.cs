using NGI.Core.Models;
using NGI.Core.ViewModels;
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

        //2026-12-03 표준적요별 손익범주 선택안내 팝업 설정
        List<ExpStandRemarkPLPopupVM> GetExpStandRemarkPLPopups(int corID, string searchStr, string popupUse);
        ExpStandRemarkPLPopup GetExpStandRemarkPLPopup(int standRemarkID);
        int SaveExpStandRemarkPLPopups(int corID, List<ExpStandRemarkPLPopupVM> items, int accountID, long? serviceAuditID = null);
    }
}
