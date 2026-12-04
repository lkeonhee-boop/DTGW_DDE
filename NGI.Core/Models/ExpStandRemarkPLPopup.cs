using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NGI.Core.Models
{
    /// <summary>
    /// 표준적요별 손익범주 선택안내 팝업 설정 (재경팀 관리)
    /// - 레코드가 없으면 '사용 안함'으로 간주한다. (신규 표준적요의 기본값)
    /// - 팝업 사용 = true 인 표준적요를 작성자가 선택하면, 손익범주(영업/투자/재무)가 '선택필수'로 전환되고 안내 팝업이 노출된다.
    /// DB: Sql/2026-12-03_ExpStandRemarkPLPopup.sql
    /// </summary>
    [Table("ExpStandRemarkPLPopup")]
    public partial class ExpStandRemarkPLPopup
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ExpStandRemarkID { get; set; }   // = ExpStandRemark.ID (FK, DB에서 ON DELETE CASCADE)

        /// <summary>팝업 사용 여부</summary>
        public bool UsePopup { get; set; }

        /// <summary>팝업 안내 문구 (팝업 본문 하단에 추가로 표시)</summary>
        [StringLength(200)]
        public string GuideMessage { get; set; }

        /// <summary>2026-12-04 손익계정여부 지정값. 1: Y, 0: N (저장 시 화면에서 선택한 값). NULL/레코드 없음: 연결 계정 기준(MainAccountID 첫자리 4~9)</summary>
        public bool? IsPLAccount { get; set; }

        public int? ModifyAccountID { get; set; }
        public DateTime? ModifyDate { get; set; }

        // ExpStandRemark 에 탐색 속성을 추가하지 않는다: 기존 표준적요 조회/삭제 경로에 영향을 주지 않기 위해 Repository 에서 조인한다.
    }
}
