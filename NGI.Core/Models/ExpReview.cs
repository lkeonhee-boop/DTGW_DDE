using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NGI.Core.Models
{
    /*
     * 2026-12-03 지출결의서 검토 (재경팀)
     * 라인 테이블 5종에 검토 컬럼 추가 (DB: Sql/2026-12-03_ExpReview.sql)
     *   PLCategory      : 손익범주 1 영업 / 2 투자 / 3 재무 (null = 미지정)
     *   ReviewYn        : 검토 여부 (false 미검토 / true 검토완료)
     *   ReviewAccountID : 마지막으로 검토 정보를 저장한 사람
     *   ReviewDate      : 마지막 저장 일시
     * 기존 모델 파일은 건드리지 않고 partial 로 확장한다.
     */
    public partial class ExpGeneral
    {
        public int? PLCategory { get; set; }
        public bool ReviewYn { get; set; }
        public int? ReviewAccountID { get; set; }
        public DateTime? ReviewDate { get; set; }
    }

    /// <summary>
    /// 2026-12-04 작성 중 일반 지출내역의 손익범주 (DB: Sql/2026-12-04_ExpGeneralTemp_PLCategory.sql)
    /// 지출결의서(일반, 법인카드) 상신 시 ExpGeneral.PLCategory 로 복사. null = 미선택(기본값 적용)
    /// </summary>
    public partial class ExpGeneralTemp
    {
        public int? PLCategory { get; set; }
    }

    /// <summary>2026-12-04 작성 중 법인카드 지출내역의 손익범주 → 상신 시 ExpGeneralCardDetail.PLCategory</summary>
    public partial class ExpGeneralCardDetailTemp
    {
        public int? PLCategory { get; set; }
    }

    /// <summary>2026-12-07 작성 중 지출결의서E-Tax(거래처) 전자세금계산서 라인의 손익범주 → 상신 시 ExpTaxBill.PLCategory</summary>
    public partial class ExpTaxBillTemp
    {
        public int? PLCategory { get; set; }
    }

    /// <summary>2026-12-07 작성 중 지출결의서E-Tax(거래처) 일반 라인의 손익범주 → 상신 시 ExpCustomerTaxBill.PLCategory</summary>
    public partial class ExpCustomerTaxBillTemp
    {
        public int? PLCategory { get; set; }
    }

    /// <summary>2026-12-07 작성 중 지출결의서E-Tax(임직원) 라인의 손익범주 → 상신 시 ExpETaxBill.PLCategory</summary>
    public partial class ExpETaxBillTemp
    {
        public int? PLCategory { get; set; }
    }

    /// <summary>2026-12-09 작성 중 선급금신청서 라인의 손익범주 → 상신 시 ExpPrepayment.PLCategory (DB: Sql/2026-12-09_ExpPrepaymentTemp_PLCategory.sql)</summary>
    public partial class ExpPrepaymentTemp
    {
        public int? PLCategory { get; set; }
    }

    /// <summary>2026-12-09 작성 중 선급금정산서 라인의 손익범주 → 상신 시 ExpAdjustment.PLCategory</summary>
    public partial class ExpAdjustmentTemp
    {
        public int? PLCategory { get; set; }
    }

    /// <summary>
    /// 2026-12-04 작성 화면 손익범주 규칙 (지출결의서(일반, 법인카드) 일반 지출내역)
    /// - 손익계정 라인: 선택값, 없으면 기본값 영업
    /// - 팝업 사용 표준적요: 선택값만 (기본값 없음 = 선택필수)
    /// - 손익계정이 아닌 라인: 없음
    /// </summary>
    public static class ExpPLCategoryRule
    {
        public const int Default = 1;   // 영업

        public static int? Effective(bool isPLAccount, bool usePopup, int? selected)
        {
            if (!isPLAccount) return null;
            if (selected != null && selected >= 1 && selected <= 3) return selected;
            return usePopup ? (int?)null : Default;
        }
    }

    public partial class ExpGeneralCardDetail
    {
        public int? PLCategory { get; set; }
        public bool ReviewYn { get; set; }
        public int? ReviewAccountID { get; set; }
        public DateTime? ReviewDate { get; set; }
    }

    public partial class ExpTaxBill
    {
        public int? PLCategory { get; set; }
        public bool ReviewYn { get; set; }
        public int? ReviewAccountID { get; set; }
        public DateTime? ReviewDate { get; set; }
    }

    public partial class ExpCustomerTaxBill
    {
        public int? PLCategory { get; set; }
        public bool ReviewYn { get; set; }
        public int? ReviewAccountID { get; set; }
        public DateTime? ReviewDate { get; set; }
    }

    public partial class ExpETaxBill
    {
        public int? PLCategory { get; set; }
        public bool ReviewYn { get; set; }
        public int? ReviewAccountID { get; set; }
        public DateTime? ReviewDate { get; set; }
    }

    /// <summary>2026-12-09 선급금신청서 라인 검토 (DB: Sql/2026-12-09_ExpReview_Prepayment.sql)</summary>
    public partial class ExpPrepayment
    {
        public int? PLCategory { get; set; }
        public bool ReviewYn { get; set; }
        public int? ReviewAccountID { get; set; }
        public DateTime? ReviewDate { get; set; }
    }

    /// <summary>2026-12-09 선급금정산서 라인 검토 (DB: Sql/2026-12-09_ExpReview_Prepayment.sql)</summary>
    public partial class ExpAdjustment
    {
        public int? PLCategory { get; set; }
        public bool ReviewYn { get; set; }
        public int? ReviewAccountID { get; set; }
        public DateTime? ReviewDate { get; set; }
    }

    /// <summary>
    /// 결의서 단위 검토 승인 (손익 라인이 모두 검토완료일 때 [검토 승인])
    /// 승인 이후 결재 과정은 기존 전자결재 방식 그대로
    /// </summary>
    [Table("ExpReviewDocument")]
    public partial class ExpReviewDocument
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long ApprovalDocumentID { get; set; }

        /// <summary>검토 승인자 (Account.ID)</summary>
        public int ReviewAccountID { get; set; }

        public DateTime ReviewDate { get; set; }

        /// <summary>검토 승인(전자결재 검토 단계 결재) 일시. 반려되면 null</summary>
        public DateTime? ApproveDate { get; set; }
    }
}
