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
    public class ResourceTargetRepo : IResourceTarget
    {
        protected GroupwareEntities _db;
        public ResourceTargetRepo(GroupwareEntities db) { _db = db; }
      
        public int GetFirstResourceID(int resourceTypeID)
        {
            int firstID = 0;
            firstID = _db.ResourceTarget.Where(m => m.ResourceTypeID == resourceTypeID && m.StateFlag).OrderBy(m => m.OrderNo).Select(m => m.ID).FirstOrDefault();
            return firstID;
        }

        public List<ResourceTarget> GetResourceTargetsByResourceTypeCode(int resourceTypeID)
        {
            var rts = _db.ResourceTarget.Where(m => m.ResourceTypeID == resourceTypeID && m.StateFlag).OrderBy(m => m.OrderNo).ToList();
            return rts;
        }

        public List<ResourceType> GetResourceTypeUseAll()
        {
            var rts = _db.ResourceType.Where(m => m.StateFlag).OrderBy(m => m.Name).ToList();
            return rts;
        }

        public List<ResourceReservation> GetResourceReservatonsByResourceCode(int resourceID, DateTime StartDate, DateTime EndDate)
        {
            var rrs = _db.ResourceReservation.Where(m => m.ResourceTargetID == resourceID && ((m.StartDate >= StartDate && m.EndDate <= EndDate) || (m.EndDate > StartDate && m.StartDate < StartDate) || (m.StartDate < EndDate && m.EndDate > EndDate))).ToList();
            return rrs;
        }

        public List<ResourceReservation> GetResourceReservatons(DateTime StartDate, DateTime EndDate)  {
            var rrs = _db.ResourceReservation.Where(m => ((m.StartDate >= StartDate && m.EndDate <= EndDate) || (m.EndDate > StartDate && m.StartDate < StartDate) || (m.StartDate < EndDate && m.EndDate > EndDate))).ToList();
            return rrs;
        }

        public ResourceReservation GetResourceReservatonByCode(int reservationID)
        {
            var rr = _db.ResourceReservation.Find(reservationID);
            return rr;
        }

        public void AddResourceReservation(ResourceReservation rr, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.ResourceReservation.Add(rr);
            _db.SaveChanges();
        }

        public bool CheckDuplicateSchadule(int resourceTargetID, DateTime startDate, DateTime endDate)
        {
            bool chk = false;
            chk = _db.ResourceReservation.Where(m => m.ResourceTargetID == resourceTargetID && m.EndDate > startDate && m.StartDate < endDate).Any();
            return chk;
        }

        public bool CheckDuplicateSchaduleForEdit(int reservationID, int resourceTargetID, DateTime startDate, DateTime endDate)
        {
            bool chk = false;
            chk = _db.ResourceReservation.Where(m => m.ResourceTargetID == resourceTargetID && m.ID != reservationID && m.EndDate > startDate && m.StartDate < endDate).Any();
            return chk;
        }

        public void EditResourceReservation(ResourceReservation rr, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.Entry(rr).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public void DeleteResourceReservation(int reservationID, bool saveAudit, int auditAccountID)
        {
            var rr = _db.ResourceReservation.Find(reservationID);
            if (rr != null)
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                _db.ResourceReservation.Remove(rr);
                _db.SaveChanges();
            }
        }


    }
}
