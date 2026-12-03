using NGI.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.WebInterfaces
{
    public interface IResourceTarget
    {
        
        int GetFirstResourceID(int resourceTypeID);
        List<ResourceTarget> GetResourceTargetsByResourceTypeCode(int resourceTypeID);
        List<ResourceType> GetResourceTypeUseAll();
        List<ResourceReservation> GetResourceReservatonsByResourceCode(int resourceID, DateTime StartDate, DateTime EndDate);
        List<ResourceReservation> GetResourceReservatons(DateTime StartDate, DateTime EndDate);
        ResourceReservation GetResourceReservatonByCode(int reservationID);
        void AddResourceReservation(ResourceReservation rr, bool saveAudit, int auditAccountID);
        bool CheckDuplicateSchadule(int resourceTargetID, DateTime startDate, DateTime endDate);
        bool CheckDuplicateSchaduleForEdit(int reservationID, int resourceTargetID, DateTime startDate, DateTime endDate);
        void EditResourceReservation(ResourceReservation rr, bool saveAudit, int auditAccountID);
        void DeleteResourceReservation(int reservationID, bool saveAudit, int auditAccountID);
    }
}

