using NGI.Core.Models;
using NGI.Core.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.WebInterfaces
{
    public interface ICustomApproval
    {
        //이 인터페이스에는 사용자문서의 저장, 수정, 초기화등 사용자문서의 공용 메서드만 선언할 것
        void RollBackRelationData(long docID);
        void ResetAllTempTable(int accountID);
        void SaveCustomDocument(int accountID, int customType,long adID, ApprovalCustomVM vm);
        void ResetTempTable(int accountID,int customType,int tempType,long docID);
        decimal GetApprovalAmountByCode(long docID, int docType, string etcData);
        decimal GetApprovalTempAmountByCode(long tempID, int docType, string etcData);
        List<DateTime> GetApprovalAccountingDatesByCode(long docID, int docType, string etcData);
        List<DateTime> GetApprovalTempAccountingDatesByCode(long tempID, int docType, string etcData);
        List<ApprovalNecessaryAccount> GetNecessaryAccountByCode(decimal totalAmt, int docType, int corporationID);
        ApprovalDocumentType GetApprovalTypeByDocType(int tempType);
    }
}
