using NGI.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.WebInterfaces
{
    public interface IServiceAudit
    {
        void AddServiceAudit(ServiceAudit audit);
        string GetAccountNameByCode(int accountID);
        void AddServiceAuditDetail(ServiceAuditDetail auditDetail);
        IQueryable<ServiceAudit> GetAuditsAll();
        int GetDirectObjectByCode(long auditID);
        ServiceAudit GetServiceAuditByCode(long auditID);
        long GetMaxIDByAccountCode(int accountID);

        void AuditDirectionChange(long auditID, int directionID);
        void AuditWhereStringChange(long auditID, string Msg);

    }
}
