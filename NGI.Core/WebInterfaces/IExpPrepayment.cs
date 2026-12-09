using NGI.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.WebInterfaces
{
    public interface IExpPrepayment
    {
        List<ExpPrepaymentTemp> GetExpPrepaymentTempALL(int accountID);
        List<ExpTrafficTemp> GetExpTrafficTempAll(int accountID);
        List<ExpTrafficAmtTemp> GetExpTrafficAmtTempAll(int accountID);
        List<ExpTrafficEmpTemp> GetExpTrafficEmpTemp(long tempID);
        List<ExpTrafficEmp> GetExpTrafficEmp(long ETrafficID);
        void AddExpPrepaymentTemp(int corpID, int accountID);
        void DeleteExpTrafficTemp(int accountID);
        void AddExpTrifficTemp(int corpID, int accountID);
        void DeleteExpPrepaymentTemp(long tempID);
        void DeleteExpTrafficTemp(long tempID);
        void DeleteExpTrafficEmpTemp(long tempID);
        void Custom7DocChangeCurrency(long tempID,int curID);
        void Custom7DocChangePayType(long tempID,bool payType);
        void Custom20DocChangeCurrency(long tempID, string currency);
        void Custom7DocChangeAccountingDate(long tempID,DateTime accountingDate);
        void Custom20DocChangeStartDate(long tempID, string startDate);
        void Custom20DocChangeEndDate(long tempID, string endDate);
        void ExpTrafficTempChangeStartPlace(long tempID, string startPlace);
        void ExpTrafficTempChangeDestination(long tempId, string destination);
        void ExpTrafficTempChangeMethod(long tempId, string method);
        void ExpTrafficTempChangeFlightNumber(long tempId, string flightNumber);
        void ExpTrafficTempChangePersonCnt(long tempId, int personCnt);
        void ExpTrafficTempChangePurpose(long tempId, string purpose);
        void ExpTrafficTempChangeMile(long tempId, decimal mile);
        void Custom7DocChangeDueDate(long tempID,DateTime? dueDate);
        void EditExpPrepaymentTempChangeAccount(long tempID,int corpID, int accountID);
        void EditExpTrafficEmpTempChangeAccount(long tempID, int accountID);
        void ExpPrepaymentTempChangeMemo(long tempID,string memo);
        void ExpPrepaymentTempChangeRequestReason(long tempID, string requestReason);
        void ExpPrepaymentTempStandRemark(long tempID,int standID);
        void Custom7DocChangePLCategoryTemp(long tempID, int? plCategory, int accountID);   // 2026-12-09 손익범주
        void EditExpPrepaymentTempExpAccount(long tempID, int expAccountID);
        void EditExpPrepaymentTempCostCenter(long tempID, int costID);
        void ExpPrepaymentTempChangeAmount(long tempID,decimal amo);
        void ExpTrafficAmtTempChangeAmount(long tempID, decimal amo, string Gbn);
        void ExpTrafficAmtTempChangeCurrency(long tempID, string currency);
        void ExpTrafficAmtTempChangeCardYn(long tempID, string cardYn);
        void ExpTrafficAmtTempChangePreAmtYn(long tempID, string preAmtYn);
        void ExpTrafficAmtTempChangePreAmt(long tempID, decimal preAmt);
        void ExpTrafficAmtTempChangeRemark(long tempID, string Remark);
        void ExpTrafficAmtTempChangeTrafficType(long tempID, string trafficType);
        void ExpTrafficAmtTempChangeTrafficGbn(long tempID, string trafficGbn);
        int CheckValidationExpPrepayment(int accountID);
        IQueryable<ExpPrepayment> GetExpPrePaymentByAccountCode(int accountID);
        List<ExpPrepayment> GetExpPrePaymentsByCodes(List<long> prePaymentIDs);
        List<ExpAdjustmentTemp> GetExpAdjustmentTempALL(int accountID);
        void Custom10DocChangeCorporation(int accountID);
        void AddAdjustmentTemp(int corpID, int accountID, int tempType);
        void DeleteAdjustmentTemp(long tempID);
        void ExpAdjustmentTempStandRemark(long tempID,int standID);
        void Custom10DocChangePLCategoryTemp(long tempID, int? plCategory, int accountID);   // 2026-12-09 손익범주
        void EditExpAdjustmentTempExpAccount(long tempID, int expAccountID);
        void Custom10DocChangeMemoTemp(long tempID,string memo);
        void EditExpAdjustmentTempCostCenter(long tempID,int costID);
        void Custom10DocChangeCurrency(long tempID,int currencyID);
        void EditAdjustmentTempChangeCustomer(long tempID, int custID);
        void Custom10DocChangeAppDate(long tempID,DateTime appDate);
        void Custom10DocChangeAccountingDate(long tempID, DateTime accountingDate);
        void Custom10DocChangeAmountTemp(string flag, long tempID, decimal amo);
        int CheckValidationExpAdjustment(int accountID);
        int CheckValidationExpTraffic(int accountID);
        long[] GetExpPrepaymentIDsByDocCode(long docID);
        void ChangeExpAdjustmentStatus(long docID, int approvalType);
        void Custom7DocChangeCorporation(int accountID);
    }
}
