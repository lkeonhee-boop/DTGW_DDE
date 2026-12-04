using NGI.Core.Models;
using NGI.Core.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.WebInterfaces
{
    public interface IExpGeneral
    {
        List<ExpGeneralCardTemp> GetExpGeneralCardTempAll(int accountID, int tempType);
        List<ExpGeneralTemp> GetExpGeneralTempAll(int accountID, int tempType);
        void ExpTempAccount(int accountID,List<int> tempTypes);
        IQueryable<ExpCardApvList> GetExpCardExpensesByAccountCode(int accountID);
        void AddGeneralCardTemp(int accountID, int tempType, long[] idKey,int corpID);
        List<long> GetExpGeneralCardTempsByAccountCode(int accountID, int tempType);
        void Custom1DocDeleteExpenseTemp(long id, int expenseType);
        void CustomAddGeneralExpenseList(int corpID, int accountID, int tempType);
        List<ExpCurrency> GetExpCurrencyAll();
        void EditExpGeneralTempAccount(long tempID, int corpID, int temp,int accountID);
        IQueryable<ExpCostCenter> GetExpCostCentersUseAll();
        void EditExpGeneralTempCostCenter(long tempID, int temp, int costID);
        void EditExpGeneralTempStandRemark(long tempID, int temp, int standID);
        void EditExpGeneralTempStandRemarkAll(int temp,int standID,long[] idKey);//2021-10-20 적요 일괄적용
        void EditExpGeneralTempExpAccount(long tempID, int temp, int expAccountID);
        void EditExpGeneralTempCustomer(long tempID, int custID);
        void Custom1DocChangeAppDateTemp(long tempID,DateTime appDate);
        void Custom1DocChangeAccountingDate(long tempID, DateTime accountingDate);
        void Custom1DocChangeDueDate(long tempID, DateTime dueDate);
        void Custom1DocChangeDueDate2(long tempID, DateTime dueDate);
        void Custom1DocChangeGeneralAccountingDate(long tempID, DateTime accountingDate);
        void Custom1DocChangeAmountTemp(int tempType,string flag, long tempID,decimal amo);
        void Custom1DocChangeMemoTemp(int tempType, long tempID,string memo);
        // 2026-12-04 일반 지출내역 손익범주 (작성 화면)
        void Custom1DocChangePLCategoryTemp(int tempType, long tempID, int? plCategory, int accountID);
        Dictionary<int, string> GetPLPopupStandRemarks();
        Dictionary<int, bool> GetPLAccountSettings();
        IQueryable<ExpStandRemark> GetExpStandRemarksUseAll(int comID);
        void DistributedCardExpense(long tempID, int accountID);
        void DeleteCardExpense(long tempID);
        List<ExpGeneralCardDetailTemp> GetExpGeneralCardDetailTempsByAccountCode(int accountID,int tempType);
        List<ExpGeneralTemp> GetExpGeneralTempsByAccountCode(int accountID, int tempType);
        void Custom1DocChangeCurrency(long tempID, int curID);
        void Custom1DocChangeCurrencyRate(long tempID,decimal rate);
        void Custom1DocChangeExchangeAmt(long tempID, decimal exchangeAmt);
        int CheckValidationExpGeneral(int accountID, int tempType);
        ExpTripPurpose GetExpTripPurposeByDocumentCode(long docID);
        int GetExpTempAccountID(int accountID,int tempType);
        List<ExpPMExpenseGeneral> GetExpGeneralPM(int accountID, long tempAccountID, long docID,string etcData);
        List<InterfaceListVM> GetInterfaceList(string section);
        List<ExpPMApprovalDoc> GetExpGeneralPMA(int accountID, long tempAccountID, long docID);
        IQueryable<ExpCardApvList> GetExpCardApvListsByAccountCode(int accountID);
        int GetExpCardApvListCountByAccountCode(int accountID);
        decimal GetExpCardApvListSumAmo(int accountID,DateTime startDate, DateTime endDate);
        decimal GetExpCardApvListSumUseAmo(int accountID, DateTime startDate, DateTime endDate);
        void ResetCardUser();
        string GetMyCostCenterName(int accountID);
        string GetCorporationNameByTempID(long chkID);
        void CustomDocChangeCorporation(int accountID, int tempType, long? docID);
    }
}
