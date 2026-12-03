using NGI.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.WebInterfaces
{
    public interface ISchedule
    {
        
        List<ScheduleHoliday> GetScheduleHolidayByToday(DateTime chkDate);
        List<ScheduleReservation> GetEventList(int scheduleViewType, int accountID, DateTime startDate, DateTime endDate);
        List<ScheduleReservation> GetRepeatEvents(int scheduleViewType, int accountID, DateTime startDate, DateTime endDate);
        ScheduleReservation GetScheduleReservationByCode(int sheduleID);
        void AddScheduleReservation(ScheduleReservation sr, bool saveAudit, int auditAccountID);
        void EditScheduleReservation(ScheduleReservation sr, bool saveAudit, int auditAccountID);
        void DeleteScheduleReservation(int reservationID, bool saveAudit, int auditAccountID);
        int GetCountScheduleToDay(int accountID, DateTime StartDate, DateTime EndDate);
        List<ScheduleReservation> GetAlertEventList(int accountID, DateTime StartDate, DateTime EndDate);
    }
}
