using NGI.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.WebInterfaces
{
    public interface ITaxBill
    {
        void AddCustomTaxBill(int corpID, int accountID, int tempType);
        List<ExpTaxBillTemp> GetExpTaxBillTempAll(int accountID, int tempType);
        void ResetExpTaxBillTemps(int accountID, int tempType);
        List<ExpCustomerTaxBillTemp> GetExpCustomerTaxBillTempAll(int accountID, int tempType);
        void ChangePublicationDate(long tempID,DateTime publicationDate);
        void ChangeCustomAccountingDate(long tempID, DateTime accountingDate);
        void ChangeCustomDueDate(long tempID, DateTime? dueDate);
        void ChangeAccountingDate(long tempID, DateTime accountingDate);
        IQueryable<ExpTaxList> GetExpTaxBills();
        List<long> GetExpTaxBillTempIDsByAccountCode(int accountID);
        void AddExpTaxBillTemp(int accountID, int tempType, long[] idKey,int corpID);
        void EditExpTaxBillTempStandRemark(long tempID,int customType, int standID);
        void EditExpTaxBillTempStandRemarkAll(int standID, long[] idKey, long?[] idKey2);//2021-10-20 : 적요 일괄적용 기능 추가
        void EditExpTaxBillTempExpAccount(long tempID, int customType, int expAccountID);
        void DeleteExpTaxBillTemp(long tempID, int customType);
        void EditExpTaxBillTemp(long tempID,int custID,int customType);
        void EditExpTaxBillTempCostCenter(long tempID, int temp, int costID);
        void ExpTaxBillTempChangeMemo(int customType,long tempID,string memo);
        // 2026-12-07 지출결의서E-Tax(거래처) 손익범주 (작성 화면, tempType 0 전자세금계산서 / 1 일반)
        void Custom5DocChangePLCategoryTemp(int tempType, long tempID, int? plCategory, int accountID);
        void ExpTaxBillTempChangeCustomTaxBillTemp(string flag, long tempID, string textVal, decimal amo);
        void Custom5DocChangeCurrency(long tempID, int curID);
        void Custom5DocChangeCurrencyRate(long tempID, decimal rate);
        void Custom5DocChangeExchangeAmt(long tempID, decimal exchangeAmt);
        List<ExpTaxBillTemp> GetExpTaxBillTempsByAccountCode(int accountID);
        List<ExpCustomerTaxBillTemp> GetExpCustomerTaxBillTempsByAccountCode(int accountID);
        int CheckValidationExpTaxBill(int accountID, int corpID);
        //int CheckValidationExpTaxBill(int accountID);
        ExpApprovalCostCenter GetExpApprovalCostCenterByDocumentCode(long docID);
        ExpCostCenter GetExpCostCenterByCode(int expCostCenterID);
        int GetExpTaxListCount();
        void ChangeCorporation(int accountID, long? docID);

        void TaxBillTempChangeDueDate(long tempID, DateTime dueDate);

    }
}
