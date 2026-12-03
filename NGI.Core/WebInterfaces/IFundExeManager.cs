using NGI.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.WebInterfaces
{
    public interface IFundExeManager
    {
        void ChangePayStatus(string idKey, int payStatus,int auditAccountID, bool saveAudit);
        void ChangeSelectedPayStatus(string[] idKeys, int payStatus, int auditAccountID, bool saveAudit);
        void ChangePayRemark(string idKey, string payRemark, int auditAccountID, bool saveAudit);
        List<ApprovalCardPayInfoHistory> GetApprovalCardPayInfoHistoryByParentCode(long id);
        List<ApprovalGeneralPayInfoHistory> GetApprovalGeneralPayInfoHistoryByParentCode(long id);
        List<ApprovalTaxPayInfoHistory> GetApprovalTaxPayInfoHistoryByParentCode(long id);
        List<ApprovalCustomerTaxPayInfoHistory> GetApprovalCustomerTaxPayInfoHistoryByParentCode(long id);
        List<ApprovalETaxPayInfoHistory> GetApprovalETaxPayInfoHistoryByParentCode(long id);
        List<ApprovalPrePayInfoHistory> GetApprovalPrePayInfoHistoryByParentCode(long id);
        List<ApprovalAttachment> GetApprovalAttachmentsByApprovalDocumentIDs(List<long> docIDs);
    }
}
