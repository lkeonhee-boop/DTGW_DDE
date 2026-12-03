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
    public class ScheduleManagerRepo : IScheduleManager
    {
        protected GroupwareEntities _db;
        public ScheduleManagerRepo(GroupwareEntities db) { _db = db; }
      
        public List<ScheduleBaseHoliday> GetScheduleBaseHoliday()
        {
            var holidays = _db.ScheduleBaseHoliday.OrderBy(m => m.StartDate.Month).ThenBy(m => m.StartDate.Day).ToList();
            return holidays;
        }

        public void AddScheduleBaseHoliday(ScheduleBaseHoliday sb, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.ScheduleBaseHoliday.Add(sb);
            _db.SaveChanges();
        }

        public ScheduleBaseHoliday GetScheduleBaseHolidayByCode(int scheduleBaseHolidayID)
        {
            var sbh = _db.ScheduleBaseHoliday.Find(scheduleBaseHolidayID);
            return sbh;
        }

        public void EditScheduleBaseHoliday(ScheduleBaseHoliday sb, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.Entry(sb).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public void DeleteScheduleBaseHoliday(int[] scheduleBaseHolidayIDs, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            for (int i = 0; i < scheduleBaseHolidayIDs.Length; i++)
            {
                int sbhID = scheduleBaseHolidayIDs[i];
                var sbh = _db.ScheduleBaseHoliday.Find(sbhID);
                if (sbh != null)
                {
                    _db.ScheduleBaseHoliday.Remove(sbh);
                }
            }
            _db.SaveChanges();
        }

        public List<ScheduleHoliday> GetScheduleHoliday(string selectYear)
        {
            int year = Convert.ToInt32(selectYear);
            var shs = _db.ScheduleHoliday.Where(m => m.StartDate.Year == year).OrderBy(m => m.StartDate).ToList();
            return shs;
        }

        public void AddScheduleHoliday(ScheduleHoliday sh, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.ScheduleHoliday.Add(sh);
            _db.SaveChanges();
        }

        public ScheduleHoliday GetScheduleHolidayByCode(int scheduleHolidayID)
        {
            var sh = _db.ScheduleHoliday.Find(scheduleHolidayID);
            return sh;
        }

        public void EditScheduleHoliday(ScheduleHoliday sh, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.Entry(sh).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public void DeleteScheduleHoliday(int[] scheduleHolidayIDs, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            for (int i = 0; i < scheduleHolidayIDs.Length; i++)
            {
                int shID = scheduleHolidayIDs[i];
                var sh = _db.ScheduleHoliday.Find(shID);
                if (sh != null)
                {
                    _db.ScheduleHoliday.Remove(sh);
                }
            }
            _db.SaveChanges();
        }

        public void CopyScheduleBaseHoliday(string selectYear, bool saveAudit, int auditAccountID)
        {
            var sbhs = _db.ScheduleBaseHoliday.OrderBy(m => m.StartDate.Month).ThenBy(m => m.StartDate.Day).ToList();
            var toDay = DateTime.Now;
            int chkInt = 0;
            foreach (var item in sbhs)
            {
                ScheduleHoliday sh = new ScheduleHoliday
                {
                    HolidayName = item.HolidayName,
                    StartDate = Convert.ToDateTime(selectYear + "-" + item.StartDate.ToString("MM-dd") + " 00:00:01"),
                    EndDate = Convert.ToDateTime(selectYear + "-" + item.StartDate.ToString("MM-dd") + " 23:59:59"),
                    HolidayType = item.HolidayType
                };

                var chk = _db.ScheduleHoliday.Where(m => m.StartDate == sh.StartDate && m.HolidayName == sh.HolidayName).Any();
                if (!chk)
                {
                    _db.ScheduleHoliday.Add(sh);
                    chkInt = chkInt + 1;
                }
            }

            if (chkInt > 0)
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                _db.SaveChanges();
            }
        }

        public List<ScheduleHoliday> GetScheduleHolidayAll()
        {
            var list = _db.ScheduleHoliday.OrderBy(m => m.StartDate).ToList();
            return list;
        }

    }
}
