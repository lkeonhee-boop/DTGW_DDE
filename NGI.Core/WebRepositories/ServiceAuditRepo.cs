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
    public class ServiceAuditRepo : IServiceAudit
    {
        protected GroupwareEntities _db;
        public ServiceAuditRepo(GroupwareEntities db)
        {
            _db = db;
        }

        public void AddServiceAudit(ServiceAudit audit)
        {
            _db.ServiceAudit.Add(audit);
            _db.SaveChanges();
        }

        public string GetAccountNameByCode(int accountID)
        {
            var name = _db.Account.Where(m => m.ID == accountID).Select(m => m.AccountName).FirstOrDefault();
            return name;
        }

        public void AddServiceAuditDetail(ServiceAuditDetail auditDetail)
        {
            _db.ServiceAuditDetail.Add(auditDetail);
            _db.SaveChanges();
        }

        public IQueryable<ServiceAudit> GetAuditsAll()
        {
            var audits = _db.ServiceAudit.Where(m => m.Account.AccountGroup.IsAdmin == false).Include(m => m.ServiceAuditDetail).OrderByDescending(m => m.ID).AsQueryable();
            return audits;
        }

        public int GetDirectObjectByCode(long auditID) {
            var directObject = _db.ServiceAudit.Where(m => m.ID == auditID).Select(m => m.DirectObject).FirstOrDefault();
            return directObject;
        }

        public ServiceAudit GetServiceAuditByCode(long auditID) {
            var audit = _db.ServiceAudit.Where(m => m.ID == auditID).Include(m => m.ServiceAuditDetail).FirstOrDefault();
            return audit;
        }

        public long GetMaxIDByAccountCode(int accountID)
        {
            long maxID = _db.ServiceAudit.Where(m => m.AccountID == accountID).DefaultIfEmpty().Max(p => p == null ? 0 : p.ID);
            return maxID;
        }

        public void AuditDirectionChange(long auditID,int DirectObjectId)
        {
            var audit = _db.ServiceAudit.Find(auditID);

            audit.DirectObject = DirectObjectId;
            _db.Entry(audit).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public void AuditWhereStringChange(long auditID, string Msg)
        {
            var audit = _db.ServiceAudit.Find(auditID);

            audit.WhereString = Msg;
            _db.Entry(audit).State = EntityState.Modified;
            _db.SaveChanges();
        }

    }
}
