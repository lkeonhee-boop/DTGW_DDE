using NGI.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.WebInterfaces
{
    public interface IApprovalManager
    {

        int GetFirstCorporationID();
        List<ApprovalCorporation> GetApprovalCorporationList(string flag);
        ApprovalCorporation GetApprovalCorporationByCode(int corporationID);
        void AddApprovalCorporation(ApprovalCorporation ac, bool saveAudit, int auditAccountID);
        void EditApprovalCorporation(ApprovalCorporation ac, bool saveAudit, int auditAccountID);
        void AddAccountToCorporation(int corporationID, int[] idKey, bool saveAudit, int auditAccountID);
        void CorporationAccount(int corporationID, string flag, bool saveAudit, int auditAccountID);
        void DeleteAccountToCorporation(int corporationID, int accountID, bool saveAudit, int auditAccountID);
        int GetFirstDocumentTypeID();
        ApprovalDocumentType GetApprovalDocumentTypeByCode(int documentTypeID);
        List<ApprovalDocumentType> GetApprovalDocumentTypeAll();
        List<ApprovalDocumentType> GetApprovalDocumentTypeUseAll();
        ApprovalCorporation GetPriorityCorporation();
        List<ApprovalDocumentBaseNumber> GetDocumentBaseNumbers();
        void ChangeSortingDocumentType(int currentID, int newOrderNo, bool saveAudit, int auditAccountID);
        void ChangeBaseDocumentNumber(string[] baseNumbers, int baseNumDigit, int baseSeparator, bool saveAudit, int auditAccountID);
        void ChangeDocumentTypeNumber(int documentTypeID, string[] numbers, int numDigit, int separator, bool saveAudit, int auditAccountID);
        //2022-05-26 : 문서별 보안타입 기본값 설정 기능 추가
        void ChangeSecurityType(int documentTypeID, int securityType, bool saveAudit, int auditAccountID);
        //2022-05-26 : 문서별 보안타입 기본값 설정 기능 추가
        void ChangeIsFixed(int documentTypeID, bool isFixed, bool saveAudit, int auditAccountID);
        void AddAccountToAgreement(int documentTypeID, int corporationID, int[] idKey, bool saveAudit, int auditAccountID);
        void DeleteAllAccountToAgreement(int documentTypeID, int corporationID, bool saveAudit, int auditAccountID);
        void DeleteAccountToAgreement(int documentTypeID, int accountID, int corporationID, bool saveAudit, int auditAccountID);
        void AddAccountToRefference(int documentTypeID, int[] idKey, int corporationID, bool saveAudit, int auditAccountID);
        void DeleteAllAccountToRefference(int documentTypeID, int corporationID, bool saveAudit, int auditAccountID);
        void DeleteAccountToRefference(int documentTypeID, int accountID, int corporationID, bool saveAudit, int auditAccountID);
        void AddAccountToApproval(int documentTypeID, int corporationID, int[] idKey, bool saveAudit, int auditAccountID);
        void AddAccountToApproval2(int documentTypeID, int corporationID, int[] idKey, int[] idNumber, bool saveAudit, int auditAccountID);
        void ChangeEndApproval2(int documentTypeID, int corporationID, int[] idKey, int[] idNumber, int[] idType, bool saveAudit, int auditAccountID);
        void ChangeApprovalType(int documentTypeID, int corporationID, int chgAccountID, int chgApprovalType, bool saveAudit, int auditAccountID);
        void DeleteAllAccountToApproval(int documentTypeID, int corporationID, bool saveAudit, int auditAccountID);
        void DeleteAccountToApproval2(int documentTypeID, int accountID, int corporationID, bool saveAudit, int auditAccountID);
        void AddAccountToApprovalDept(int documentTypeID, int corporationID, bool saveAudit, int auditAccountID);
        void DeleteAccountToApproval(int documentTypeID, int accountID, int corporationID, bool saveAudit, int auditAccountID);
        void DeleteAccountToParalle(int documentTypeID, int pGroupID, int accountID, int corporationID, bool saveAudit, int auditAccountID);
        void ChangeEndApproval(int documentTypeID, int endAccountID, bool saveAudit, int auditAccountID);
        void ChangeForceApprovalParalle(int documentTypeID, int pGroupID, int endAccountID, int iForce, bool saveAudit, int auditAccountID);
        void ChangeIsSign(int documentTypeID, bool isSign, bool saveAudit, int auditAccountID);
        void ChangeAppLine(int documentTypeID, int appLine, bool saveAudit, int auditAccountID);
        void AddApprovalDocumentType(ApprovalDocumentType document, bool saveAudit, int auditAccountID);
        void EditApprovalDocumentType(ApprovalDocumentType document, bool saveAudit, int auditAccountID);
        void AddAccountParallel(int documentTypeID, int corporationID, int[] idKey, int grpID, bool saveAudit, int auditAccountID);
        int GetMaxOrderNoByDocumentType();
        ApprovalAlert GetApprovalAlertByAccountID(int accountID);
        void ChangeApprovalAlert(bool isMail, bool isMessage, int appType, int accountID, bool saveAudit, int auditAccountID);
        List<ApprovalForceAccount> GetApprovalForceAccountsByDocumentTypeCode(int docTypeID);
        List<ApprovalParallelAccount> GetApprovalParallelAccount(int docTypeID);
        List<ApprovalCorporation> GetApprovalCorporationsByAccountCode(int accountID);

        List<ExpBankGroup> GetExpBankGroups();
        IQueryable<ExpCustomer> GetExpCustomers();


    }
}
