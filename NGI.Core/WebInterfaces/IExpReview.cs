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

        /// <summary>결재선 검토 단계에 내가 있는 결의서 목록</summary>
        List<ExpReviewDocVM> GetDocs(int accountID, DateTime fromDate, DateTime toDate, int? docTypeID, int? corpID, int? status, int? plCategory, string searchStr);
        ExpReviewDocVM GetDoc(long docID, int accountID);

        List<ExpReviewLineVM> GetLines(long docID);
        List<ExpReviewOptionVM> GetStandRemarkOptions(long docID);
        List<ExpReviewOptionVM> GetCostCenterOptions(long docID);
        ExpReviewStandRemarkPLVM GetStandRemarkPL(int standRemarkID, bool eng);
        HashSet<int> GetPLPopupStandRemarkIDs();

        /// <summary>내가 처리할 차례인지 확인. 가능하면 null, 아니면 사유</summary>
        string CheckMyTurn(long docID, int accountID);

        /// <summary>라인 저장. 반환: 저장된 라인 수 (0 = 변경 없음), 오류 시 message</summary>
        int SaveLines(long docID, List<ExpReviewLineSaveVM> items, int accountID, long? auditID, out string message);

        /// <summary>검토 승인 준비: 오류 시 message, 성공 시 null + 결재할 검토 단계 라인 ID</summary>
        string PrepareApprove(long docID, int accountID, out long alID);

        /// <summary>검토 단계 결재 후 검토 승인 기록. 결재가 반영되지 않았으면 false</summary>
        bool CompleteApprove(long docID, int accountID, long? auditID);

        /// <summary>반려할 내 검토 단계 라인 ID (내 차례가 아니면 0)</summary>
        long GetMyReviewLineID(long docID, int accountID);

        /// <summary>반려 완료 후: 검토 승인 기록 삭제</summary>
        void ClearReviewApproval(long docID);

        List<ExpReviewHistoryVM> GetLineHistory(long docID, string key);
    }
}
