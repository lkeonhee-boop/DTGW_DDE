using NGI.Core.Models;
using NGI.Core.ViewModels;
using NGI.Core.WebInterfaces;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.WebRepositories
{
    public class ScheduleRepo : ISchedule
    {
        protected GroupwareEntities _db;
        public ScheduleRepo(GroupwareEntities db) { _db = db; }
       
        public List<ScheduleHoliday> GetScheduleHolidayByToday(DateTime chkDate)
        {
            var holidays = _db.ScheduleHoliday.Where(m => m.StartDate < chkDate && m.EndDate > chkDate).ToList();
            return holidays;
        }

        public List<ScheduleReservation> GetEventList(int scheduleViewType, int accountID, DateTime StartDate, DateTime EndDate)
        {
            //OpenType : "회사[1]/부서[2]/개인[3]")]0전체
            //전체 : 내개인일정, 회사공개일정 전체 && 내 부서의 공개일정 전체
            //회사[1] : 내 회사공개일정 및 타인 회사공개일정 => 회사공개일정 전체
            //부서[2] : 내일정을 포함하는 내 부서의 공개일정
            //개인[3] : 내일정중 개인일정
            //RepeatType : 반복없음(0)/매년(1)/매월(2)

            List<ScheduleReservation> results = new List<ScheduleReservation>();
            int myDeptID = _db.Account.Where(m => m.ID == accountID).Select(m => m.DepartmentID).FirstOrDefault();
            switch (scheduleViewType)
            {
                case 0:
                    var rrs0 = _db.ScheduleReservation.Where(m => ((m.AccountID == accountID && m.OpenType == 3 && m.RepeatType == 0) || (m.Account.DepartmentID == myDeptID && m.OpenType == 2 && m.RepeatType == 0) || (m.OpenType == 1 && m.RepeatType == 0)) && ((m.StartDate >= StartDate && m.EndDate <= EndDate) || (m.EndDate > StartDate && m.StartDate < StartDate) || (m.StartDate < EndDate && m.EndDate > EndDate))).ToList();
                    results.AddRange(rrs0);
                    break;
                case 1:
                    var rrs1 = _db.ScheduleReservation.Where(m => m.OpenType == 1 && ((m.StartDate >= StartDate && m.EndDate <= EndDate) || (m.EndDate > StartDate && m.StartDate < StartDate) || (m.StartDate < EndDate && m.EndDate > EndDate))).ToList();
                    results.AddRange(rrs1);
                    break;
                case 2:
                    var deptrrs2 = _db.ScheduleReservation.Where(m => m.Account.DepartmentID == myDeptID && m.OpenType == 2 && ((m.StartDate >= StartDate && m.EndDate <= EndDate) || (m.EndDate > StartDate && m.StartDate < StartDate) || (m.StartDate < EndDate && m.EndDate > EndDate))).ToList();
                    results.AddRange(deptrrs2);
                    break;
                case 3:
                    var rrs3 = _db.ScheduleReservation.Where(m => m.AccountID == accountID && m.OpenType == 3 && ((m.StartDate >= StartDate && m.EndDate <= EndDate) || (m.EndDate > StartDate && m.StartDate < StartDate) || (m.StartDate < EndDate && m.EndDate > EndDate))).ToList();
                    results.AddRange(rrs3);
                    break;
            }

            return results;

        }

        public List<ScheduleReservation> GetRepeatEvents(int scheduleViewType, int accountID, DateTime startDate, DateTime endDate)
        {
            List<ScheduleReservation> repeatResults = new List<ScheduleReservation>();
            int myDeptID = _db.Account.Where(m => m.ID == accountID).Select(m => m.DepartmentID).FirstOrDefault();
            switch (scheduleViewType)
            {
                case 0:
                    repeatResults = _db.ScheduleReservation.Where(m => (m.AccountID == accountID && m.RepeatType != 0) || (m.Account.DepartmentID == myDeptID && m.OpenType == 2 && m.RepeatType != 0) || (m.OpenType == 1 && m.RepeatType != 0)).ToList();
                    break;
                case 1:
                    repeatResults = _db.ScheduleReservation.Where(m => m.OpenType == 1 && m.RepeatType != 0).ToList();
                    break;
                case 2:
                    repeatResults = _db.ScheduleReservation.Where(m => m.Account.DepartmentID == myDeptID && m.OpenType == 2 && m.RepeatType != 0).ToList();
                    break;
                case 3:
                    repeatResults = _db.ScheduleReservation.Where(m => m.AccountID == accountID && m.OpenType == 3 && m.RepeatType != 0).ToList();
                    break;
            }

            return repeatResults;
        }

        public ScheduleReservation GetScheduleReservationByCode(int sheduleID)
        {
            var sr = _db.ScheduleReservation.Find(sheduleID);
            return sr;
        }

        public void AddScheduleReservation(ScheduleReservation sr, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.ScheduleReservation.Add(sr);
            _db.SaveChanges();
        }

        public void EditScheduleReservation(ScheduleReservation sr, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.Entry(sr).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public void DeleteScheduleReservation(int reservationID, bool saveAudit, int auditAccountID)
        {
            var sr = _db.ScheduleReservation.Find(reservationID);
            if (sr != null)
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                int projectScheduleID = 0;
                int status = 0;
                int projectID = 0;
                if (sr.ProjectScheduleReservation.Count() > 0)
                {
                    var psr = sr.ProjectScheduleReservation.FirstOrDefault();
                    projectScheduleID = psr.ID;
                    status = psr.EventStatus;
                    projectID = psr.ProjectID;
                }
                _db.ScheduleReservation.Remove(sr);
                _db.SaveChanges();

                if (projectScheduleID > 0)
                {
                    reSortingEvent(projectID, status);
                }
            }
        }

        private void reSortingEvent(int projectID, int eventStatus)
        {
            List<ProjectContent> pcs = new List<ProjectContent>();
            List<ProjectScheduleReservation> psrs = new List<ProjectScheduleReservation>();

            pcs = _db.ProjectContent.Where(m => m.EventStatus == eventStatus && m.ProjectID == projectID).ToList();
            psrs = _db.ProjectScheduleReservation.Where(m => m.EventStatus == eventStatus && m.ProjectID == projectID).ToList();

            List<ProjectEventVM> sortVms = new List<ProjectEventVM>();
            foreach (var item in pcs)
            {
                ProjectEventVM vm = new ProjectEventVM
                {
                    OrderNo = item.OrderNo,
                    ProjectContent = item
                };
                sortVms.Add(vm);
            }

            foreach (var item in psrs)
            {
                ProjectEventVM vm = new ProjectEventVM
                {
                    OrderNo = item.OrderNo,
                    ProjectScheduleReservation = item
                };
                sortVms.Add(vm);
            }
            sortVms = sortVms.OrderBy(m => m.OrderNo).ToList();
            int i = 1;

            foreach (var item in sortVms)
            {
                if (item.ProjectContent == null)
                {
                    var psr = item.ProjectScheduleReservation;
                    psr.OrderNo = i;
                    _db.Entry(psr).State = EntityState.Modified;
                }
                else
                {
                    var pc = item.ProjectContent;
                    pc.OrderNo = i;
                    _db.Entry(pc).State = EntityState.Modified;
                }
                i = i + 1;
            }

            _db.SaveChanges();
        }

        public int GetCountScheduleToDay(int accountID, DateTime StartDate, DateTime EndDate)
        {
            int myDeptID = _db.Account.Where(m => m.ID == accountID).Select(m => m.DepartmentID).FirstOrDefault();
            var count = _db.ScheduleReservation.Where(m => ((m.AccountID == accountID && m.OpenType == 3 && m.RepeatType == 0) || (m.Account.DepartmentID == myDeptID && m.OpenType == 2 && m.RepeatType == 0) || (m.OpenType == 1 && m.RepeatType == 0)) && ((m.StartDate >= StartDate && m.EndDate <= EndDate) || (m.EndDate > StartDate && m.StartDate < StartDate) || (m.StartDate < EndDate && m.EndDate > EndDate))).Count();

            var repeatResults = _db.ScheduleReservation.Where(m => (m.AccountID == accountID && m.RepeatType != 0) || (m.Account.DepartmentID == myDeptID && m.OpenType == 2 && m.RepeatType != 0) || (m.OpenType == 1 && m.RepeatType != 0)).ToList();
            foreach (var item in repeatResults)
            {
                string chkStr1 = "";
                string chkStr2 = "";
                string chkStr3 = "";
                string chkStr4 = "";
                string chkStr5 = "";
                string chkStr6 = "";
                switch (item.RepeatType)
                {
                    case 1:
                        chkStr1 = StartDate.ToString("yyyy") + "-" + item.StartDate.ToString("MM-dd HH:mm:ss");
                        chkStr2 = StartDate.ToString("yyyy") + "-" + item.EndDate.ToString("MM-dd HH:mm:ss");

                        if (StartDate.Year != EndDate.Year)
                        {
                            chkStr3 = EndDate.ToString("yyyy") + "-" + item.StartDate.ToString("MM-dd HH:mm:ss");
                            chkStr4 = EndDate.ToString("yyyy") + "-" + item.EndDate.ToString("MM-dd HH:mm:ss");
                        }

                        bool chk = true;
                        if (DateTime.TryParse(chkStr1, out DateTime startDateNew))
                        {
                            item.StartDate = startDateNew;
                        }
                        else
                        {
                            chk = false;
                        }

                        if (chk)
                        {
                            if (DateTime.TryParse(chkStr2, out DateTime endDateNew))
                            {
                                item.EndDate = endDateNew;
                            }
                            else
                            {
                                chk = false;
                            }
                        }

                        if (chk && ((item.StartDate >= StartDate && item.EndDate <= EndDate) || (item.EndDate > StartDate && item.StartDate < StartDate) || (item.StartDate < EndDate && item.EndDate > EndDate)))
                        {
                            count = count + 1;
                        }

                        chk = true;

                        if (chk && StartDate.Year != EndDate.Year)
                        {
                            if (DateTime.TryParse(chkStr3, out DateTime startDateNew2))
                            {
                                item.StartDate = startDateNew2;
                            }
                            else
                            {
                                chk = false;
                            }

                            if (chk)
                            {
                                if (DateTime.TryParse(chkStr4, out DateTime endDateNew2))
                                {
                                    item.EndDate = endDateNew2;
                                }
                                else
                                {
                                    chk = false;
                                }
                            }

                            if (chk && ((item.StartDate >= StartDate && item.EndDate <= EndDate) || (item.EndDate > StartDate && item.StartDate < StartDate) || (item.StartDate < EndDate && item.EndDate > EndDate)))
                            {
                                count = count + 1;
                            }
                        }

                        break;
                    case 2:
                        chkStr1 = StartDate.ToString("yyyy-MM") + "-" + item.StartDate.ToString("dd HH:mm:ss");
                        chkStr2 = StartDate.ToString("yyyy-MM") + "-" + item.EndDate.ToString("dd HH:mm:ss");

                        if (StartDate.Month != EndDate.Month)
                        {
                            chkStr3 = StartDate.AddMonths(1).ToString("yyyy-MM") + "-" + item.StartDate.ToString("dd HH:mm:ss");
                            chkStr4 = StartDate.AddMonths(1).ToString("yyyy-MM") + "-" + item.EndDate.ToString("dd HH:mm:ss");
                        }

                        if (StartDate.AddMonths(2).Month == EndDate.Month)
                        {
                            chkStr5 = StartDate.AddMonths(2).ToString("yyyy-MM") + "-" + item.StartDate.ToString("dd HH:mm:ss");
                            chkStr6 = StartDate.AddMonths(2).ToString("yyyy-MM") + "-" + item.EndDate.ToString("dd HH:mm:ss");
                        }

                        bool chk2 = true;
                        if (DateTime.TryParse(chkStr1, out DateTime startDateNew5))
                        {
                            item.StartDate = startDateNew5;
                        }
                        else
                        {
                            chk2 = false;
                        }

                        if (chk2)
                        {
                            if (DateTime.TryParse(chkStr2, out DateTime endDateNew6))
                            {
                                item.EndDate = endDateNew6;
                            }
                            else
                            {
                                chk2 = false;
                            }
                        }

                        if (chk2 && ((item.StartDate >= StartDate && item.EndDate <= EndDate) || (item.EndDate > StartDate && item.StartDate < StartDate) || (item.StartDate < EndDate && item.EndDate > EndDate)))
                        {
                            count = count + 1;
                        }

                        chk2 = true;

                        if (chk2 && StartDate.Month != EndDate.Month)
                        {
                            if (DateTime.TryParse(chkStr3, out DateTime startDateNew2))
                            {
                                item.StartDate = startDateNew2;
                            }
                            else
                            {
                                chk2 = false;
                            }

                            if (chk2)
                            {
                                if (DateTime.TryParse(chkStr4, out DateTime endDateNew2))
                                {
                                    item.EndDate = endDateNew2;
                                }
                                else
                                {
                                    chk2 = false;
                                }
                            }

                            if (chk2 && ((item.StartDate >= StartDate && item.EndDate <= EndDate) || (item.EndDate > StartDate && item.StartDate < StartDate) || (item.StartDate < EndDate && item.EndDate > EndDate)))
                            {
                                count = count + 1;
                            }
                        }

                        chk2 = true;

                        if (chk2 && StartDate.AddMonths(2).Month == EndDate.Month)
                        {
                            if (DateTime.TryParse(chkStr5, out DateTime startDateNew2))
                            {
                                item.StartDate = startDateNew2;
                            }
                            else
                            {
                                chk2 = false;
                            }

                            if (chk2)
                            {
                                if (DateTime.TryParse(chkStr6, out DateTime endDateNew2))
                                {
                                    item.EndDate = endDateNew2;
                                }
                                else
                                {
                                    chk2 = false;
                                }
                            }

                            if (chk2 && ((item.StartDate >= StartDate && item.EndDate <= EndDate) || (item.EndDate > StartDate && item.StartDate < StartDate) || (item.StartDate < EndDate && item.EndDate > EndDate)))
                            {
                                count = count + 1;
                            }
                        }

                        break;
                }
            }



            return count;
        }

        public List<ScheduleReservation> GetAlertEventList(int accountID, DateTime StartDate, DateTime EndDate)
        {
            int myDeptID = _db.Account.Where(m => m.ID == accountID).Select(m => m.DepartmentID).FirstOrDefault();
            var events = _db.ScheduleReservation.Where(m => (m.AccountID == accountID && m.RepeatType == 0) && (m.StartDate >= StartDate && m.StartDate <= EndDate) && m.IsNotice).ToList();

            var repeatResults = _db.ScheduleReservation.Where(m => (m.AccountID == accountID && m.RepeatType != 0) && m.IsNotice).ToList();
            foreach (var item in repeatResults)
            {
                string chkStr1 = "";
                string chkStr2 = "";
                string chkStr3 = "";
                string chkStr4 = "";
                string chkStr5 = "";
                string chkStr6 = "";
                switch (item.RepeatType)
                {
                    case 1:
                        chkStr1 = StartDate.ToString("yyyy") + "-" + item.StartDate.ToString("MM-dd HH:mm:ss");
                        chkStr2 = StartDate.ToString("yyyy") + "-" + item.EndDate.ToString("MM-dd HH:mm:ss");

                        if (StartDate.Year != EndDate.Year)
                        {
                            chkStr3 = EndDate.ToString("yyyy") + "-" + item.StartDate.ToString("MM-dd HH:mm:ss");
                            chkStr4 = EndDate.ToString("yyyy") + "-" + item.EndDate.ToString("MM-dd HH:mm:ss");
                        }

                        bool chk = true;
                        if (DateTime.TryParse(chkStr1, out DateTime startDateNew))
                        {
                            item.StartDate = startDateNew;
                        }
                        else
                        {
                            chk = false;
                        }

                        if (chk)
                        {
                            if (DateTime.TryParse(chkStr2, out DateTime endDateNew))
                            {
                                item.EndDate = endDateNew;
                            }
                            else
                            {
                                chk = false;
                            }
                        }

                        if (chk && (item.StartDate >= StartDate && item.StartDate <= EndDate))
                        {
                            events.Add(item);
                        }

                        chk = true;

                        if (chk && StartDate.Year != EndDate.Year)
                        {
                            if (DateTime.TryParse(chkStr3, out DateTime startDateNew2))
                            {
                                item.StartDate = startDateNew2;
                            }
                            else
                            {
                                chk = false;
                            }

                            if (chk)
                            {
                                if (DateTime.TryParse(chkStr4, out DateTime endDateNew2))
                                {
                                    item.EndDate = endDateNew2;
                                }
                                else
                                {
                                    chk = false;
                                }
                            }

                            if (chk && (item.StartDate >= StartDate && item.StartDate <= EndDate))
                            {
                                events.Add(item);
                            }
                        }

                        break;
                    case 2:
                        chkStr1 = StartDate.ToString("yyyy-MM") + "-" + item.StartDate.ToString("dd HH:mm:ss");
                        chkStr2 = StartDate.ToString("yyyy-MM") + "-" + item.EndDate.ToString("dd HH:mm:ss");

                        if (StartDate.Month != EndDate.Month)
                        {
                            chkStr3 = StartDate.AddMonths(1).ToString("yyyy-MM") + "-" + item.StartDate.ToString("dd HH:mm:ss");
                            chkStr4 = StartDate.AddMonths(1).ToString("yyyy-MM") + "-" + item.EndDate.ToString("dd HH:mm:ss");
                        }

                        if (StartDate.AddMonths(2).Month == EndDate.Month)
                        {
                            chkStr5 = StartDate.AddMonths(2).ToString("yyyy-MM") + "-" + item.StartDate.ToString("dd HH:mm:ss");
                            chkStr6 = StartDate.AddMonths(2).ToString("yyyy-MM") + "-" + item.EndDate.ToString("dd HH:mm:ss");
                        }

                        bool chk2 = true;
                        if (DateTime.TryParse(chkStr1, out DateTime startDateNew5))
                        {
                            item.StartDate = startDateNew5;
                        }
                        else
                        {
                            chk2 = false;
                        }

                        if (chk2)
                        {
                            if (DateTime.TryParse(chkStr2, out DateTime endDateNew6))
                            {
                                item.EndDate = endDateNew6;
                            }
                            else
                            {
                                chk2 = false;
                            }
                        }

                        if (chk2 && (item.StartDate >= StartDate && item.StartDate <= EndDate))
                        {
                            events.Add(item);
                        }

                        chk2 = true;

                        if (chk2 && StartDate.Month != EndDate.Month)
                        {
                            if (DateTime.TryParse(chkStr3, out DateTime startDateNew2))
                            {
                                item.StartDate = startDateNew2;
                            }
                            else
                            {
                                chk2 = false;
                            }

                            if (chk2)
                            {
                                if (DateTime.TryParse(chkStr4, out DateTime endDateNew2))
                                {
                                    item.EndDate = endDateNew2;
                                }
                                else
                                {
                                    chk2 = false;
                                }
                            }

                            if (chk2 && (item.StartDate >= StartDate && item.StartDate <= EndDate))
                            {
                                events.Add(item);
                            }
                        }

                        chk2 = true;

                        if (chk2 && StartDate.AddMonths(2).Month == EndDate.Month)
                        {
                            if (DateTime.TryParse(chkStr5, out DateTime startDateNew2))
                            {
                                item.StartDate = startDateNew2;
                            }
                            else
                            {
                                chk2 = false;
                            }

                            if (chk2)
                            {
                                if (DateTime.TryParse(chkStr6, out DateTime endDateNew2))
                                {
                                    item.EndDate = endDateNew2;
                                }
                                else
                                {
                                    chk2 = false;
                                }
                            }

                            if (chk2 && (item.StartDate >= StartDate && item.StartDate <= EndDate))
                            {
                                events.Add(item);
                            }
                        }

                        break;
                }
            }

            return events;
        }



    }
}
