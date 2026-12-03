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
    }
}
