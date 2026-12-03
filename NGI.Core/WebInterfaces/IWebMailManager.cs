using NGI.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.WebInterfaces
{
    public interface IWebMailManager
    {
        
        void ChangeAccountMail(int accountID, int capacity, int notiCapacity, bool saveAudit, int auditAccountID);
        CompanyMailType GetCompanyMailTypeByCompanyCode();
        CompanyMail GetCompanyMailByCode();
        void ChangeCompanyNotificationCapacity(int notiCapacity);

        void ChangeCompanyCapacity(int capacity);

        int GetCapacityLimitPerCaseByCompanyCode();

        AccountMail GetAccountMailByAccountID(int accountID);
        void AddAccountMail(AccountMail accountMail, bool saveAudit, int auditAccountID);
        void EditAccountMail(AccountMail ac, bool saveAudit, int auditAccountID);
    }
}
