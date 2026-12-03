using NGI.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.WebInterfaces
{
    public interface IExpTaxBill
    {
        void AddExpETaxBillTemp(int accountID, int tempType, long[] idKey,int corpID);
        List<long> GetExpETaxBillTempIDsByAccountCode(int accountID);
        void DeleteExpETaxBillTemp(long tempID);
        List<ExpETaxBillTemp> GetExpETaxBillTempsByAccountCode(int accountID);
        void EditExpETaxBillTempStandRemark(long tempID,int standID);
        void EditExpETaxBillTempStandRemarkAll(int standID, long[] idKey);//2021-10-20 : 적요일괄 적용
        void EditExpETaxBillTempExpAccount(long tempID, int expAccountID);
        void ExpETaxBillTempChangeMemo(long tempID,string memo);
        void EditExpETaxBillTempCostCenter(long tempID,int costID);
        void EditExpETaxBillTempChangeAccount(long tempID,int corpID, int accountID);
        int CheckValidationExpETaxBill(int accountID);
        IQueryable<ExpTaxList> GetExpTaxListAll();

        int GetApprovalCoporationIDByExpTaxListID(long expTaxListID);
        void ExpTaxBillListChangeStatus(int status, long[] etaxIDs, int accountID);
        void ExpETaxBillTempChangeAccountingDate(long tempID,DateTime accountingDate);
        void ChangeCorporation(int accountID, long? docID);

        void ExpETaxBillTempChangeDueDate(long tempID, DateTime DueDate);
    }
}
