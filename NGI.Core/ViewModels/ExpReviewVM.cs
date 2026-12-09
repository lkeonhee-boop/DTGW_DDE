using System;
using System.Collections.Generic;

namespace NGI.Core.ViewModels
{
    /// <summary>
    /// 지출결의서 검토 - 라인 종류 (라인 키 = 종류 + ":" + ID, 예: "G:123")
    /// </summary>
    public static class ExpReviewLineKind
    {
        public const string General = "G";            // ExpGeneral (지출결의서 일반)
        public const string Card = "C";               // ExpGeneralCardDetail (지출결의서 법인카드)
        public const string TaxBill = "T";            // ExpTaxBill (E-Tax 거래처, 세금계산서)
        public const string CustomerTaxBill = "U";    // ExpCustomerTaxBill (E-Tax 거래처, 직접입력)
        public const string ETaxBill = "E";           // ExpETaxBill (E-Tax 임직원)
        public const string Prepayment = "P";         // ExpPrepayment (선급금신청서) 2026-12-09
        public const string Adjustment = "A";         // ExpAdjustment (선급금정산서) 2026-12-09
    }

    /// <summary>
    /// 지출결의서 검토 - 결의서 상태
    /// </summary>
    public static class ExpReviewStatus
    {
        public const int Reviewing = 1;   // 회계 검토중 (결재선의 검토 단계가 현재 차례)
        public const int Approved = 2;    // 검토 승인 (검토 단계 결재됨, 다음 결재 진행 중)
        public const int Returned = 3;    // 반려
        public const int Completed = 4;   // 결재완료
        public const int Waiting = 5;     // 검토 전 (결재선의 검토 단계 앞 결재 진행 중)
    }

    /// <summary>지출결의서 검토 - 결의서 목록 1건</summary>
    public class ExpReviewDocVM
    {
        public long ID { get; set; }
        public string DocumentNo { get; set; }
        public string DocTypeName { get; set; }
        public int CustomType { get; set; }
        public string WriterName { get; set; }
        public int CorporationID { get; set; }
        public string CorporationName { get; set; }
        public DateTime RegDate { get; set; }
        public decimal TotalAmt { get; set; }
        public int PLLineCount { get; set; }
        public int ReviewedCount { get; set; }
        public int Status { get; set; }
        public string ReviewerName { get; set; }
        /// <summary>검토 의견: 내 검토 단계의 최근 전자결재 검토 이력(ApprovalParalleLineHistory.Comment)</summary>
        public string ReviewComment { get; set; }
        /// <summary>내가 속한 결재선 검토 단계(ApprovalLine, ApprovalType 6) ID</summary>
        public long ReviewLineID { get; set; }
        /// <summary>지금 내가 처리(수정/반려/검토 승인)할 차례인지</summary>
        public bool IsMyTurn { get; set; }
    }

    /// <summary>지출결의서 검토 - 라인 1건</summary>
    public class ExpReviewLineVM
    {
        public string Key { get; set; }
        public int No { get; set; }
        public string Remark { get; set; }
        public decimal TotalAmt { get; set; }
        public DateTime? AccountingDate { get; set; }
        public int ExpStandRemarkID { get; set; }
        public string StandRemarkName { get; set; }
        public string AccountCode { get; set; }
        public string AccountName { get; set; }
        public int ExpCostCenterID { get; set; }
        public string CostCenterName { get; set; }
        /// <summary>손익계정 라인 여부 (비손익 라인 = 검토 대상 아님)</summary>
        public bool IsPL { get; set; }
        public int? PLCategory { get; set; }
        public bool ReviewYn { get; set; }
        public bool HasHistory { get; set; }
    }

    /// <summary>2026-12-07 지출결의서 검토 - 표준적요 변경 시 손익범주 입력 기준 (작성화면과 같은 손익범주 팝업 설정)</summary>
    public class ExpReviewStandRemarkPLVM
    {
        public bool IsPL { get; set; }
        public bool UsePopup { get; set; }
        public string GuideMessage { get; set; }
        public string Name { get; set; }
        public string AccountText { get; set; }
    }

    /// <summary>지출결의서 검토 - 라인 저장 입력</summary>
    public class ExpReviewLineSaveVM
    {
        public string Key { get; set; }
        public int ExpStandRemarkID { get; set; }
        public int ExpCostCenterID { get; set; }
        public int? PLCategory { get; set; }
        public bool ReviewYn { get; set; }
    }

    /// <summary>
    /// 지출결의서 검토 - 감사로그 상세(ServiceAuditDetail SaveType 5)에 JSON 으로 남기는 라인 변경 1건
    /// </summary>
    public class ExpReviewChangeVM
    {
        public string DocumentNo { get; set; }
        public string Key { get; set; }
        public int No { get; set; }
        public string Remark { get; set; }
        public List<ExpReviewFieldChangeVM> Fields { get; set; }
    }

    public class ExpReviewFieldChangeVM
    {
        public string Field { get; set; }
        public string Before { get; set; }
        public string After { get; set; }
    }

    /// <summary>지출결의서 검토 - 라인 변경 이력 1건 (감사로그에서 조회)</summary>
    public class ExpReviewHistoryVM
    {
        public DateTime WhenDate { get; set; }
        public string AccountName { get; set; }
        public List<ExpReviewFieldChangeVM> Fields { get; set; }
    }

    /// <summary>선택 목록 항목</summary>
    public class ExpReviewOptionVM
    {
        public int ID { get; set; }
        public string Text { get; set; }
    }
}
