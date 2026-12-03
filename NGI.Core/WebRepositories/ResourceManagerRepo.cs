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
    public class ResourceManagerRepo : IResourceManager
    {
        protected GroupwareEntities _db;
        public ResourceManagerRepo(GroupwareEntities db) { _db = db; }
        
        public int GetFirstResourceID(string flag)
        {
            int firstID = 0;
            if (flag == "All")
            {
                firstID = _db.ResourceType.OrderBy(m => m.Name).Select(m => m.ID).FirstOrDefault();
            }
            else
            {
                firstID = _db.ResourceType.Where(m => m.StateFlag).OrderBy(m => m.Name).Select(m => m.ID).FirstOrDefault();
            }

            return firstID;
        }

        public List<ResourceType> GetResourceTypeAll()
        {
            var types = _db.ResourceType.OrderBy(m => m.Name).ToList();
            return types;
        }

        public List<ResourceTarget> GetResourceTargetsAll(int resourceTypeID)
        {
            var resources = _db.ResourceTarget.Where(m => m.ResourceTypeID == resourceTypeID).OrderBy(m => m.OrderNo).ToList();
            return resources;
        }

        public ResourceTarget GetResourceTargetByCode(int rescourceID)
        {
            var resource = _db.ResourceTarget.Find(rescourceID);
            return resource;
        }

        public ResourceType GetResourceTypeByCode(int resourceTypeID)
        {
            var resourceType = _db.ResourceType.Find(resourceTypeID);
            return resourceType;
        }

        public void AddResourceType(ResourceType rt, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.ResourceType.Add(rt);
            _db.SaveChanges();
        }

        public void EditResourceType(ResourceType rt, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.Entry(rt).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public int DeleteResourceType(int resourceTypeID, bool saveAudit, int auditAccountID)
        {
            int firstID = 0;
            var rt = _db.ResourceType.Find(resourceTypeID);
            if (rt != null)
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                _db.ResourceType.Remove(rt);
                _db.SaveChanges();
            }
            firstID = GetFirstResourceID("ALL");
            return firstID;
        }

        public void ChangeSortingResource(int currentID, int newOrderNo, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            int resourceTypeID = _db.ResourceTarget.Where(m => m.ID == currentID).Select(m => m.ResourceTypeID).FirstOrDefault();
            var rts = _db.ResourceTarget.Where(m => m.ResourceTypeID == resourceTypeID).OrderBy(m => m.OrderNo).ToList();
            int i = 1;
            foreach (var item in rts)
            {
                if (i == newOrderNo)
                {
                    if (item.ID == currentID)
                    {
                        item.OrderNo = newOrderNo;
                        _db.Entry(item).State = EntityState.Modified;
                        i = i + 1;
                    }
                    else
                    {
                        i = i + 1;
                        item.OrderNo = i;
                        _db.Entry(item).State = EntityState.Modified;
                        i = i + 1;
                    }

                }
                else
                {
                    if (item.ID == currentID)
                    {
                        item.OrderNo = newOrderNo;
                        _db.Entry(item).State = EntityState.Modified;
                    }
                    else
                    {
                        item.OrderNo = i;
                        _db.Entry(item).State = EntityState.Modified;
                        i = i + 1;
                    }
                }
            }
            _db.SaveChanges();
        }

        public void AddResourceTarget(ResourceTarget rt, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.ResourceTarget.Add(rt);
            _db.SaveChanges();
        }

        public void EditResourceDetail(ResourceDetail rd, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.Entry(rd).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public int GetResourceTargetMaxOrderNo(int resourceTypeID)
        {
            int maxOrderNo = 1;
            maxOrderNo = maxOrderNo + _db.ResourceTarget.Where(m => m.ResourceTypeID == resourceTypeID).DefaultIfEmpty().Max(p => p == null ? 0 : p.OrderNo);
            return maxOrderNo;
        }

        public void EditResourceTarget(ResourceTarget rt, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.Entry(rt).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public ResourceDetail GetResourceDetailByCode(int resourceDetailID)
        {
            var rd = _db.ResourceDetail.Find(resourceDetailID);
            return rd;
        }

        public ResourceDetail GetResourceDetailByResourceTargetCode(int resourceID)
        {
            var rd = _db.ResourceDetail.Where(m => m.ResourceTargetID == resourceID).FirstOrDefault();
            return rd;
        }

        public void DeleteResourceTarget(int resourceID, bool saveAudit, int auditAccountID)
        {
            var rt = _db.ResourceTarget.Find(resourceID);
            if (rt != null)
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                _db.ResourceTarget.Remove(rt);
                _db.SaveChanges();
            }
        }

        public List<ResourceDetail> GetResourceDetailByResourceTypeCode(int resourceTypeID)
        {
            var rds = _db.ResourceDetail.Where(m => m.ResourceTarget.ResourceTypeID == resourceTypeID).ToList();
            return rds;
        }

    }
}
