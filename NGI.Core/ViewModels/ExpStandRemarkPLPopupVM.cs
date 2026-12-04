namespace NGI.Core.ViewModels
{
    /// <summary>
    /// 표준적요관리 - 손익범주 선택안내 팝업 설정 목록/저장용
    /// </summary>
    public class ExpStandRemarkPLPopupVM
    {
        public int ExpStandRemarkID { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string NameEng { get; set; }
        /// <summary>연결 계정 (차변계정과목 = 손익계정)</summary>
        public string AccountName { get; set; }
        public string AccountNameEng { get; set; }
        public string MainAccountID { get; set; }
        /// <summary>연결 계정 기준 손익계정 여부 (MainAccountID 첫자리 4~9)</summary>
        public bool AccountIsPL { get { return NGI.Core.WebRepositories.ExpReviewRepo.IsPLAccount(MainAccountID); } }
        /// <summary>저장된 손익계정여부 (NULL: 설정 없음 = 0)</summary>
        public bool? IsPLAccountSetting { get; set; }
        /// <summary>손익계정여부 (목록: 저장값, 설정이 없으면 false / 저장: 화면에서 선택한 값)</summary>
        public bool IsPLAccount { get; set; }
        /// <summary>표준적요 사용여부</summary>
        public bool UseYn { get; set; }
        public bool UsePopup { get; set; }
        public string GuideMessage { get; set; }
    }

    /// <summary>
    /// 표준적요관리(손익범주) 저장 시 감사로그 상세(ServiceAuditDetail, SaveType 5)에 JSON 으로 남기는 변경 내역 1건
    /// </summary>
    public class ExpStandRemarkPLChangeVM
    {
        public string Code { get; set; }
        public string Name { get; set; }
        /// <summary>true: 최초 설정 (변경 전 설정 없음 = 사용 안함)</summary>
        public bool IsNew { get; set; }
        public bool? BeforeUsePopup { get; set; }
        public string BeforeGuideMessage { get; set; }
        public bool AfterUsePopup { get; set; }
        public string AfterGuideMessage { get; set; }
        /// <summary>손익계정여부 (적용값)</summary>
        public bool? BeforeIsPLAccount { get; set; }
        public bool? AfterIsPLAccount { get; set; }
    }
}
