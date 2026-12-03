using NGI.Core.Models;
using NGI.Core.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.WebInterfaces
{
    public interface IApproval
    {
        
        int GetFirstApprovalLineManagementIDByAccountID(int accountID);
        List<ApprovalLineManagement> GetApprovalLineManagementsByAccountID(int accountID);
        void AddApprovalLineManagement(ApprovalLineManagement alm, bool saveAudit, int auditAccountID);
        void DeletePersonalApprovalLine(int approvalLineManagementID, bool saveAudit, int auditAccountID);
        void EditApprovalLineManagement(ApprovalLineManagement alm, int[] appLineAccounts, int[] approvalTypes, int[] appLineRefAccounts, bool saveAudit, int auditAccountID);
        ApprovalLineManagement GetApprovalLineManagementByCode(int approvalLineManagementID);
        IQueryable<ApprovalAlternative> GetApprovalAlternativesByAccountCode(int accountID);
        string AddApprovalAlternative(ApprovalAlternative aa, bool saveAudit, int auditAccountID);
        void StopApprovalAlternative(int alternativeID, bool saveAudit, int auditAccountID);
        void AddApprovalSecurityTypeAccount(ApprovalSecurityTypeAccount asta, bool saveAudit, int auditAccountID);
        void EditApprovalSecurityTypeAccount(int accountID, int astID, bool securityType, bool saveAudit, int auditAccountID);
        ApprovalSecurityTypeAccount GetApprovalSecurityTypeAccountByAccountCode(int accountID);
        List<ApprovalAccountBox> GetApprovalAccountBoxesByAccountCode(int accountID);
        List<ApprovalDepartmentBox> GetApprovalDepartmentBoxesByAccountCode(int departmentID);
        List<ApprovalCorporation> GetApprovalCorporationsByAccountCode(int accountID);
        int GetApprovalMyBoxCount(int accountID);
        int GetApprovalReturnBoxCount(int accountID);
        int GetApprovalIngCount(int accountID);
        int GetApprovalOtherIngCount(int accountID);
        int GetApprovalTempCount(int accountID);
        int GetApprovalRefCount(int accountID);
        int GetApprovalEndCount(int accountID);
        IQueryable<ApprovalDocument> GetApprovalDocumentsByBoxType(string boxType, int boxID, int accountID);
        ApprovalAccountBox GetApprovalAccountBoxByCode(int boxID);
        ApprovalDepartmentBox GetApprovalDepartmentBoxByCode(int boxID);
        ApprovalPartDocumentBox GetApprovalPartDocumentBoxByCode(int boxID);
        ApprovalDocument GetApprovalDocumentByCode(long docID);
        int GetFirstApprovalAccountBoxIDByAccountCode(int accountID);
        List<ApprovalLine> GetApprovalLinesByDocumentCode(long docID);
        List<ApprovalParalleLine> GetApprovalParalleLineByDocumentCode(long docID);
        List<ApprovalLineHistory> GetApprovalLineHistoriesByDocumentCode(long docID);
        List<ApprovalLineHistory> GetApprovalLineHistoriesByDocumentCode2(long docID);
        List<ApprovalLineHistory> GetApprovalLineHistoriesExByDocumentCode(long docID);
        List<ApprovalParalleLineHistory> GetApprovalParalleLineHistoriesByDocumentCode(long docID);
        List<ApprovalDocument> GetApprovalDocumentsByCodes(List<long> ids);
        void AddApprovalAttachment(ApprovalAttachment aa);
        void AddApprovalDocument(ApprovalDocument ad, bool saveAudit, int auditAccountID);
        List<string> GetDocumentNoByDocumentType(int approvalDocumentTypeID, int corporationID, int accountID);
        List<ApprovalRefferenceDocument> GetRefferenceDocumentsByParentDocumentCode(long docID);
        List<ApprovalAttachment> GetApprovalAttachmentsByDocumentCode(long docID);
        ApprovalAttachment GetApprovalAttachmentByCode(long longID);
        List<string> GetApprovalAttachmentPathsByDocumentCode(long docID);
        void CheckRefferenceAccount(long docID, int accountID);
        void AddApprovalRefference(long docID, List<long> ids, int accountID);
        void DeleteApprovalRefferenceDocument(long refID);
        void DeleteApprovalAttachment(long fileID);
        List<ApprovalComment> GetApprovalCommentsByDocumentCode(long docID);
        void AddApprovalComment(ApprovalComment ac);
        void AddApprovalParalleComment(ApprovalParalleComment ac);
        void AddApprovalParalleLine(ApprovalParalleLine ac);
        ApprovalComment GetApprovalCommentByCode(long acID);
        ApprovalParalleComment GetApprovalParalleCommentByCode(long acID);
        void EditApprovalParalleComment(ApprovalParalleComment ac);
        void DeleteApprovalParalleComment(long acID);
        void EditApprovalComment(ApprovalComment ac);
        void DeleteApprovalComment(long acID);
        void DeleteApprovalDocument(long docID, bool saveAudit, int auditAccountID);
        void DeleteApprovalLine(long appLineID, bool saveAudit, int auditAccountID);
        void DeleteApprovalParalleLine(long appLineID, bool saveAudit, int auditAccountID);
        void ChangeApprovalLineApprovalType(long appLineID, int appType, bool saveAudit, int auditAccountID);
        void AddAccountChangeApprovalLine(long docID, int[] accountIDs, int[] appIsforce, bool saveAudit, int auditAccountID);
        void AddAccountChangeRefApprovalLine(long docID, int[] accountIDs, bool saveAudit, int auditAccountID);
        string SortAccountChangeApprovalLine(long currentID, int newOrderNo, bool saveAudit, int auditAccountID);
        List<string> GetAttachmentFilePathsByApprovalLineCode(long appLineID);
        void DeleteApprovalLineChildTablesByApprovalLineCode(long appLineID);
        void EditApprovalDocument(ApprovalDocument doc, string chkSend, string comment, bool saveAudit, int auditAccountID);
        void ReturnApprovalDocument(long alID, bool saveAudit, int auditAccountID);
        void ActiveApproval(long alID, string flag, string comment, int accountID, bool saveAudit);
        bool CheckExistCorporationByAccountCode(int accountID);
        bool GetIsForceApprovalForceAccount(int docid, int accountID, int corporationid);
        bool GetIsForceApprovalParalleAccount(int docid, int groupid, int accountid, int corporationid);
        int GetAlternativeAccountIDByDelegatorID(int delegatorID);
        void CheckExistApprovalAlert(int accountID);
        ApprovalAlert GetApprovalAlertByAccountCode(int accountID);
        List<ApprovalAlert> GetApprovalAlertsByAccountCodes(int[] accountIDs);
        void EditApprovalLine(ApprovalLine al);
        long GetApprovalDocumentIDByApprovalLineID(long alID);
        IQueryable<ApprovalDocument> GetApprovalDocumentsAll();//종료된 문서 전체
        IQueryable<ApprovalDocument> GetSaupbuApprovalDocumentsAll();//사업부별 문서 전체
        IQueryable<ApprovalDocument> GetApprovalDocumentsIngAll();//진행중인 문서 전체
        IQueryable<ApprovalDocument> GetApprovalDueDocumentsAll();
        ApprovalLine GetApprovalLineByCode(long alID);
        int GetAccountIdOnReturn(List<long> alIDs);
        ExpPaymentReq GetExpPaymentReqByDocCode(long docID);
        ApprovalDocument GetApprovalDocumentByDocCode(string refno);
        List<ApprovalDocumentRefferenceVM> GetApprovalDocumentRefferencesByBoxType(int pageCall, int pageCountCall, string searchStr, string startDateStr, string endDateStr, string accountName, string deptName, string docNo, string sorting, string isSecurity, int approvalDocumentTypeID,int accountID);
        bool CheckChangeCorporation(long docID,int corporationID);

        List<FundExcelPM> GetFundExeDocuments(string startDate, string endDate, string docIDs);
        List<FundExcelPM> GetFundExeTotDocuments(int fundExeManagerDocumentID, int fundExeManagerCorporationID, string searchStr, string isApproval, string payment, string startDateStr, string endDateStr);

        //2022-06-17 : 결재라인에 사용중지된 직원이 있는경우 알림처리, 참조제외
        string CheckAccountUseNot(long docID);

    }
}

