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
        /// <summary>표준적요 사용여부</summary>
        public bool UseYn { get; set; }
        public bool UsePopup { get; set; }
        public string GuideMessage { get; set; }
    }
}
