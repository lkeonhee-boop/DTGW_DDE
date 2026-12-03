using NGI.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.WebInterfaces
{
    public interface IMonthDeadLine
    {
        List<MonthDeadLine> GetMonthDeadLineByYear(int year);
        string ChkValidateMonthDeadLinesbyList(List<DateTime> dates);

        void CreateDeadLine(int year);
        void EditDeadLine(int mdID, int selectStatus, DateTime deadLineDate, int accountID);
        MonthDeadLine GetMonthDeadLineByCode(int mdID);

        List<MonthDueDateManage> GetMonthDueDateManageByYear(int year);
        List<MonthDueDateManage> GetMonthDueDateManageByAll();
        DateTime? GetMonthDueDateManageByMonth(DateTime strDate);
        void CreateDueDateManage(int year);

        MonthDueDateManage GetMonthDueDateManageByCode(int mdID);
        void EditDueDate(int mdID, string pId, DateTime dueDate, int accountID);
        void DeleteDueDateText(int mdID, int accountID);

        void EditUseYnDueDate(int mdID, bool useYn, int accountID);
    }
}
