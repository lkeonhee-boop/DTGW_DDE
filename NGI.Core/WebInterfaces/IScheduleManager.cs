using NGI.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.WebInterfaces
{
    public interface IScheduleManager
    {
        
        List<ScheduleBaseHoliday> GetScheduleBaseHoliday();
        void AddScheduleBaseHoliday(ScheduleBaseHoliday sb, bool saveAudit, int auditAccountID);
        ScheduleBaseHoliday GetScheduleBaseHolidayByCode(int scheduleBaseHolidayID);
        void EditScheduleBaseHoliday(ScheduleBaseHoliday sb, bool saveAudit, int auditAccountID);
        void DeleteScheduleBaseHoliday(int[] scheduleBaseHolidayIDs, bool saveAudit, int auditAccountID);
        List<ScheduleHoliday> GetScheduleHoliday(string selectYear);
        void AddScheduleHoliday(ScheduleHoliday sh, bool saveAudit, int auditAccountID);
        ScheduleHoliday GetScheduleHolidayByCode(int scheduleHolidayID);
        void EditScheduleHoliday(ScheduleHoliday sh, bool saveAudit, int auditAccountID);
        void DeleteScheduleHoliday(int[] scheduleHolidayIDs, bool saveAudit, int auditAccountID);
        void CopyScheduleBaseHoliday(string selectYear, bool saveAudit, int auditAccountID);
        List<ScheduleHoliday> GetScheduleHolidayAll();
    }
}
