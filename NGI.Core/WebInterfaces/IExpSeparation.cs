using NGI.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.WebInterfaces
{
    public interface IExpSeparation
    {
        long GetFirstExpSeparationID();
        IQueryable<ExpSeparation> GetExpSeparationAll();
        List<ExpSeparateStandRemark> GetExpSeparateStandRemarksBySeparationCode(long separationID);
        ExpSeparation GetExpSeparationByCode(long separationID);
        ExpSeparateStandRemark GetExpSeparateStandRemarkByCode(long separateStandRemarkID);
        void AddExpSeparation(ExpSeparation es);
        void EditExpSeparation(ExpSeparation es);
        void DeleteExpSeparation(long separationID);
        void AddExpSeparateStandRemark(ExpSeparateStandRemark essr);
        void EditExpSeparateStandRemark(ExpSeparateStandRemark essr);
        void DeleteExpSeparateStandRemark(long esID);
        ExpAccount GetExpAccountByCode(int eaID);
        ExpSeparateHeadTemp GetExpSeparateHeadTemp(int accountID);
        void ChangeSeparateDate(long tempID,DateTime appDate);
        void ChangeAccountingDate(long tempID, DateTime accountingDate);
        string Custom8DocChangeCurrency(long tempID,int curID);
        void SelectSeparation(int accountID,long sepID);
        List<ExpSeparateFinancialPositionTemp> GetExpSeparateFinancialPositionTempALL(int accountID);
        void AddSeparateFinancialPositionTemp(int accountID);
        void DeleteSeparateFinancialPositionTemp(long tempID);
        void Custom8DocChangeInput(long tempID,string flag,string textVal,decimal numVal);
        void EditExpSeparateFinancialPositionTempExpAccount(long tempID,int expAccountID);
        void EditExpSeparateFinancialPositionTempChangeCustomer(long tempID,int custID);
        void EditExpSeparateFinancialPositionTempChangeCostCenter(long tempID, int costID);
        int CheckValidationExpSeparation(int accountID);
    }
}
