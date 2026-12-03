using NGI.Core.ViewModels;
using System;
using System.Collections.Generic;

namespace NGI.Core.WebInterfaces
{
    /// <summary>
    /// 2026-12-03 지출결의서 검토 (재경팀)
    /// </summary>
    public interface IExpReview
    {
        List<ExpReviewOptionVM> GetDocTypeOptions();
        List<ExpReviewOptionVM> GetCorporationOptions();

        List<ExpReviewDocVM> GetDocs(DateTime fromDate, DateTime toDate, int? docTypeID, int? corpID, int? status, int? plCategory, string searchStr);
        ExpReviewDocVM GetDoc(long docID);

        List<ExpReviewLineVM> GetLines(long docID);
        List<ExpReviewOptionVM> GetStandRemarkOptions(long docID);
        List<ExpReviewOptionVM> GetCostCenterOptions(long docID);

        /// <summary>라인 저장. 반환: 저장된 라인 수 (0 = 변경 없음), 오류 시 message</summary>
        int SaveLines(long docID, List<ExpReviewLineSaveVM> items, int accountID, long? auditID, out string message);

        /// <summary>검토 승인. 오류 시 message 반환, 성공 시 null</summary>
        string ApproveDoc(long docID, int accountID, long? auditID);

        /// <summary>반려할 현재 결재 라인 ID (없으면 0)</summary>
        long GetCurrentApprovalLineID(long docID);

        /// <summary>반려 완료 후: 검토 승인 기록 삭제</summary>
        void ClearReviewApproval(long docID);

        List<ExpReviewHistoryVM> GetLineHistory(long docID, string key);
    }
}
