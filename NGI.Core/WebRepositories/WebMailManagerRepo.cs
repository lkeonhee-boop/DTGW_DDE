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
    public class WebMailManagerRepo : IWebMailManager
    {
        protected GroupwareEntities _db;
        public WebMailManagerRepo(GroupwareEntities db)
        {
            _db = db;
        }
       
        public void ChangeAccountMail(int accountID, int capacity, int notiCapacity, bool saveAudit, int auditAccountID)
        {
            var am = _db.AccountMail.Where(m => m.AccountID == accountID).FirstOrDefault();
            if (am != null)
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                am.NotificationCapacity = notiCapacity;
                am.LimitedCapacity = capacity;
                _db.Entry(am).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public CompanyMailType GetCompanyMailTypeByCompanyCode()
        {
            var cmt = _db.CompanyMail.Select(m => m.CompanyMailType).FirstOrDefault();
            return cmt;
        }

        public CompanyMail GetCompanyMailByCode()
        {
            var cm = _db.CompanyMail.FirstOrDefault();
            return cm;
        }

        public void ChangeCompanyCapacity(int Capacity)
        {
            var cm = _db.CompanyMail.FirstOrDefault();
            if (cm != null)
            {
                cm.LimitedCapacity = Capacity;
                _db.Entry(cm).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public void ChangeCompanyNotificationCapacity(int notiCapacity)
        {
            var cm = _db.CompanyMail.FirstOrDefault();
            if (cm != null)
            {
                cm.NotificationCapacity = notiCapacity;
                _db.Entry(cm).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public int GetCapacityLimitPerCaseByCompanyCode()
        {
            int cap = _db.CompanyMail.Select(m => m.CapacityLimitPerCase).FirstOrDefault();
            return cap;
        }


        public AccountMail GetAccountMailByAccountID(int accountID)
        {
            var ac = _db.AccountMail.Where(m => m.AccountID == accountID).FirstOrDefault();
            return ac;

        }

        public void AddAccountMail(AccountMail accountMail, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.AccountMail.Add(accountMail);
            _db.SaveChanges();
        }

        public void EditAccountMail(AccountMail ac, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.Entry(ac).State = EntityState.Modified;
            _db.SaveChanges();
        }




    }
}
