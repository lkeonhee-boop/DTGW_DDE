using NGI.Common.Resources;
using NGI.Core.Models;
using NGI.Core.WebInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.WebRepositories
{
   public class MonthDeadLineRepo : IMonthDeadLine
    {
        protected GroupwareEntities _db;
        public MonthDeadLineRepo(GroupwareEntities db)
        {
            _db = db;
        }

        public List<MonthDeadLine> GetMonthDeadLineByYear(int year)
        {
            var mdls = _db.MonthDeadLine.Where(m => m.PerMonth.Year == year).ToList();
            return mdls;
        }

        public string ChkValidateMonthDeadLinesbyList(List<DateTime> dates)
        {
            var chkStr = "success";
            var mdls = _db.MonthDeadLine.Where(m => dates.Select(p => p.Year).Contains(m.PerMonth.Year) && m.Status == 1).ToList(); //A.[Close] 상태 일 때, 마감일자 제한 로직이 적용된다// 20210610 마감일자는 안따짐
            if (mdls != null)
            {
                //var today = DateTime.Now;
                foreach (var item in dates)
                {
                    var deadLine = mdls.Where(m => m.PerMonth.Year == item.Year && m.PerMonth.Month == item.Month).FirstOrDefault();//입력 된 회계일자로 대상월을 구하고 
                    if (deadLine != null)
                    {
                        var nMonth = _db.MonthDeadLine.Where(m => m.PerMonth > item && m.Status == 2).OrderBy(m => m.PerMonth).FirstOrDefault();//해당월의 상태를 확인
                        if(nMonth != null)
                        {
                            var nextMonth = nMonth.PerMonth.ToString("yyyy-MM-01");//i.	가장 빠른 일자 : 익월 1 일 로 한다. 2021-06-01수정: 회계일자기준 대상연월이후 마감일자가 열려있는 첫번째 대상연월의 1일
                            chkStr = _Language.Get("입력하신 회계일자") + item.ToString(" yyyy-MM-dd ") + _Language.Get("일은 마감되었습니다") + "\n" + nextMonth + _Language.Get("일이 가장 빠른 회계일자 입니다");
                        }
                        else
                        {
                            chkStr = _Language.Get("현재 입력 가능한 일자가 없습니다");
                        }
                        break;
                    }

                }
            }

            return chkStr;
        }

        public void CreateDeadLine(int year)
        {
            var chkMonths = GetMonthDeadLineByYear(year).Select(m => m.PerMonth.Month).ToList();
           
            for (var i = 1; i < 13; i++)
            {
                if (!chkMonths.Contains(i))
                {
                    var lastDay = DateTime.DaysInMonth(year, i);
                    var perMonth = year.ToString() + "-" + i.ToString("00") + "-" + lastDay.ToString() + " 23:59:59";
                    var perDateTime = Convert.ToDateTime(perMonth);

                    MonthDeadLine mdl = new MonthDeadLine
                    {
                        PerMonth = perDateTime,
                        DeadLineDate = null,
                        Status = 2,//1)confirm 2)open
                        CreateDate = null,
                        CreaterName = "",
                        EditDate = null,
                        EditorName = ""
                    };
                    _db.MonthDeadLine.Add(mdl);
                }
            }
            _db.SaveChanges();
        }

        public void EditDeadLine(int mdID, int selectStatus, DateTime deadLineDate, int accountID)
        {
            var mdl = _db.MonthDeadLine.Find(mdID);
            if(mdl != null)
            {
                var accountName = _db.Account.Where(m => m.ID == accountID).Select(m => m.AccountName).FirstOrDefault();
                var today = DateTime.Now;

                mdl.DeadLineDate = Convert.ToDateTime(deadLineDate.ToString("yyyy-MM-dd 00:00:01"));
                mdl.Status = selectStatus;
                if (mdl.CreateDate == null)
                {
                    mdl.CreateDate = Convert.ToDateTime(today);
                    mdl.CreaterName = accountName;
                }

                mdl.EditDate = Convert.ToDateTime(today);
                mdl.EditorName = accountName;
                _db.SaveChanges();
            }
        }

        public MonthDeadLine GetMonthDeadLineByCode(int mdID) { 
            var md = _db.MonthDeadLine.Find(mdID);
            return md;
        }

        #region [ 지급요청일관리 ]

        public List<MonthDueDateManage> GetMonthDueDateManageByYear(int year)
        {
            var mdls = _db.MonthDueDateManage.Where(m => m.PerMonth.Year == year).ToList();
            return mdls;
        }

        public List<MonthDueDateManage> GetMonthDueDateManageByAll()
        {
            var mdls = _db.MonthDueDateManage.Where(m => !String.IsNullOrEmpty(m.CreateDate.ToString())).ToList();
            return mdls;
        }

        public DateTime? GetMonthDueDateManageByMonth(DateTime strDate)
        {
            try
            {
                strDate = strDate.Date;
                var mdls = _db.MonthDueDateManage.Where(m => m.PerMonth >= strDate && m.UseYn).OrderBy(m => m.PerMonth).ToList();

                foreach (var pDate in mdls)
                {
                    if (pDate.DueDate1 != null)
                    {
                        if (pDate.DueDate1 > AddWorkDays(strDate, 7))
                        {
                            return pDate.DueDate1;
                        }
                    }
                    if (pDate.DueDate2 != null)
                    {
                        if (pDate.DueDate2 > AddWorkDays(strDate, 7))
                        {
                            return pDate.DueDate2;
                        }
                    }
                    if (pDate.DueDate3 != null)
                    {
                        if (pDate.DueDate3 > AddWorkDays(strDate, 7))
                        {
                            return pDate.DueDate3;
                        }
                    }
                    if (pDate.DueDate4 != null)
                    {
                        if (pDate.DueDate4 > AddWorkDays(strDate, 7))
                        {
                            return pDate.DueDate4;
                        }
                    }
                    if (pDate.DueDate5 != null)
                    {
                        if (pDate.DueDate5 > AddWorkDays(strDate, 7))
                        {
                            return pDate.DueDate5;
                        }
                    }
                    if (pDate.DueDate6 != null)
                    {
                        if (pDate.DueDate6 > AddWorkDays(strDate, 7))
                        {
                            return pDate.DueDate6;
                        }
                    }
                    if (pDate.DueDate7 != null)
                    {
                        if (pDate.DueDate7 > AddWorkDays(strDate, 7))
                        {
                            return pDate.DueDate7;
                        }
                    }
                    if (pDate.DueDate8 != null)
                    {
                        if (pDate.DueDate8 > AddWorkDays(strDate, 7))
                        {
                            return pDate.DueDate8;
                        }
                    }
                    if (pDate.DueDate9 != null)
                    {
                        if (pDate.DueDate9 > AddWorkDays(strDate, 7))
                        {
                            return pDate.DueDate9;
                        }
                    }
                    if (pDate.DueDate10 != null)
                    {
                        if (pDate.DueDate10 > AddWorkDays(strDate, 7))
                        {
                            return pDate.DueDate10;
                        }
                    }
                }
            }
            catch { }
            return null;
        }

        public DateTime AddWorkDays(DateTime date, int workingDays)
        {
            int direction = workingDays < 0 ? -1 : 1;
            DateTime newDate = date;
            while (workingDays != 0)
            {
                newDate = newDate.AddDays(direction);
                if (newDate.DayOfWeek != DayOfWeek.Saturday &&
                    newDate.DayOfWeek != DayOfWeek.Sunday)
                {
                    workingDays -= direction;
                }
            }
            return newDate;
        }
        public void CreateDueDateManage(int year)
        {
            var chkMonths = GetMonthDueDateManageByYear(year).Select(m => m.PerMonth.Month).ToList();

            for (var i = 1; i < 13; i++)
            {
                if (!chkMonths.Contains(i))
                {
                    var lastDay = DateTime.DaysInMonth(year, i);
                    var perMonth = year.ToString() + "-" + i.ToString("00") + "-" + lastDay.ToString() + " 23:59:59";
                    var perDateTime = Convert.ToDateTime(perMonth);

                    MonthDueDateManage mdm = new MonthDueDateManage
                    {
                        PerMonth = perDateTime,
                        UseYn = true,
                        DueDate1 = null,
                        DueDate2 = null,
                        DueDate3 = null,
                        DueDate4 = null,
                        DueDate5 = null,
                        DueDate6 = null,
                        DueDate7 = null,
                        DueDate8 = null,
                        DueDate9 = null,
                        DueDate10 = null,
                        CreateDate = null,
                        CreaterName = "",
                        EditDate = null,
                        EditorName = ""

                    };
                    _db.MonthDueDateManage.Add(mdm);
                }
            }
            _db.SaveChanges();
        }

        public MonthDueDateManage GetMonthDueDateManageByCode(int mdID)
        {
            var md = _db.MonthDueDateManage.Find(mdID);
            return md;
        }

        public void EditDueDate(int mdID, string pId, DateTime dueDate, int accountID)
        {
            var mdl = _db.MonthDueDateManage.Find(mdID);
            if (mdl != null)
            {
                var accountName = _db.Account.Where(m => m.ID == accountID).Select(m => m.AccountName).FirstOrDefault();
                var today = DateTime.Now;

                switch (pId)
                {
                    case "1":
                        mdl.DueDate1 = Convert.ToDateTime(dueDate.ToString("yyyy-MM-dd 00:00:01"));
                        break;
                    case "2":
                        mdl.DueDate2 = Convert.ToDateTime(dueDate.ToString("yyyy-MM-dd 00:00:01"));
                        break;
                    case "3":
                        mdl.DueDate3 = Convert.ToDateTime(dueDate.ToString("yyyy-MM-dd 00:00:01"));
                        break;
                    case "4":
                        mdl.DueDate4 = Convert.ToDateTime(dueDate.ToString("yyyy-MM-dd 00:00:01"));
                        break;
                    case "5":
                        mdl.DueDate5 = Convert.ToDateTime(dueDate.ToString("yyyy-MM-dd 00:00:01"));
                        break;
                    case "6":
                        mdl.DueDate6 = Convert.ToDateTime(dueDate.ToString("yyyy-MM-dd 00:00:01"));
                        break;
                    case "7":
                        mdl.DueDate7 = Convert.ToDateTime(dueDate.ToString("yyyy-MM-dd 00:00:01"));
                        break;
                    case "8":
                        mdl.DueDate8 = Convert.ToDateTime(dueDate.ToString("yyyy-MM-dd 00:00:01"));
                        break;
                    case "9":
                        mdl.DueDate9 = Convert.ToDateTime(dueDate.ToString("yyyy-MM-dd 00:00:01"));
                        break;
                    case "10":
                        mdl.DueDate10 = Convert.ToDateTime(dueDate.ToString("yyyy-MM-dd 00:00:01"));
                        break;
                }

                if (mdl.CreateDate == null)
                {
                    mdl.CreateDate = Convert.ToDateTime(today);
                    mdl.CreaterName = accountName;
                }

                mdl.EditDate = Convert.ToDateTime(today);
                mdl.EditorName = accountName;
                _db.SaveChanges();
            }
        }

        public void DeleteDueDateText(int mdID, int accountID)
        {
            var mdl = _db.MonthDueDateManage.Find(mdID);
            if (mdl != null)
            {
                var accountName = _db.Account.Where(m => m.ID == accountID).Select(m => m.AccountName).FirstOrDefault();
                var today = DateTime.Now;
                mdl.DueDate1 = null;
                mdl.DueDate2 = null;
                mdl.DueDate3 = null;
                mdl.DueDate4 = null;
                mdl.DueDate5 = null;
                mdl.DueDate6 = null;
                mdl.DueDate7 = null;
                mdl.DueDate8 = null;
                mdl.DueDate9 = null;
                mdl.DueDate10 = null;
                mdl.UseYn = false;

                if (mdl.CreateDate == null)
                {
                    mdl.CreateDate = Convert.ToDateTime(today);
                    mdl.CreaterName = accountName;
                }

                mdl.EditDate = Convert.ToDateTime(today);
                mdl.EditorName = accountName;
                _db.SaveChanges();
            }
        }

        public void EditUseYnDueDate(int mdID, bool useYn, int accountID)
        {
            var mdl = _db.MonthDueDateManage.Find(mdID);
            if (mdl != null)
            {
                var accountName = _db.Account.Where(m => m.ID == accountID).Select(m => m.AccountName).FirstOrDefault();
                var today = DateTime.Now;
                mdl.UseYn = useYn;
                
                if (mdl.CreateDate == null)
                {
                    mdl.CreateDate = Convert.ToDateTime(today);
                    mdl.CreaterName = accountName;
                }

                mdl.EditDate = Convert.ToDateTime(today);
                mdl.EditorName = accountName;
                _db.SaveChanges();
            }
        }
        #endregion

        
    }
}
