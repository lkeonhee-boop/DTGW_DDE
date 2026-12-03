using NGI.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.WebInterfaces
{
    public interface IResourceManager
    {
        
        int GetFirstResourceID(string flag);
        List<ResourceType> GetResourceTypeAll();
        List<ResourceTarget> GetResourceTargetsAll(int resourceTypeID);
        ResourceTarget GetResourceTargetByCode(int rescourceID);
        ResourceType GetResourceTypeByCode(int resourceTypeID);
        void AddResourceType(ResourceType rt, bool saveAudit, int auditAccountID);
        void EditResourceType(ResourceType rt, bool saveAudit, int auditAccountID);
        int DeleteResourceType(int resourceTypeID, bool saveAudit, int auditAccountID);
        void ChangeSortingResource(int currentID, int newOrderNo, bool saveAudit, int auditAccountID);
        void AddResourceTarget(ResourceTarget rt, bool saveAudit, int auditAccountID);
        void EditResourceDetail(ResourceDetail rd, bool saveAudit, int auditAccountID);
        int GetResourceTargetMaxOrderNo(int resourceTypeID);
        void EditResourceTarget(ResourceTarget rt, bool saveAudit, int auditAccountID);
        ResourceDetail GetResourceDetailByCode(int resourceDetailID);
        ResourceDetail GetResourceDetailByResourceTargetCode(int resourceID);
        void DeleteResourceTarget(int resourceID, bool saveAudit, int auditAccountID);
        List<ResourceDetail> GetResourceDetailByResourceTypeCode(int resourceTypeID);
    }
}
