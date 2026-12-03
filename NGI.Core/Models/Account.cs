using NGI.Common.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CustomRequiredAttribute = NGI.Common.Resources.CustomRequiredAttribute;

namespace NGI.Core.Models
{
    public partial class Position
    {
        public Position()
        {
            this.Account = new HashSet<Account>();
        }
        [Key]
        public int ID { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("직급명")]
        public string PositionName { get; set; }
        [CustomDisplayNameAttribute("정렬번호")]
        public int OrderNo { get; set; }
        public DateTime RegDate { get; set; }
        [CustomDisplayNameAttribute("사용여부")]
        public bool StateFlag { get; set; }
        public bool ViewState { get; set; }//표시여부 : 0 Observer 표시안함
        public bool IsFixed { get; set; }//고정여부 => 최초생성시 필요
        public string StateFlagStr
        {
            get
            {
                string s = _Language.Get("사용중지");
                if (StateFlag)
                {
                    s = _Language.Get("사용중");
                }
                return s;
            }
        }
        public virtual ICollection<Account> Account { get; set; }
    }

    public partial class Department
    {
        public Department()
        {
            this.Account = new HashSet<Account>();
            this.ApprovalDepartmentBox = new HashSet<ApprovalDepartmentBox>();
            this.ApprovalDocument = new HashSet<ApprovalDocument>();
            this.ApprovalPartBox = new HashSet<ApprovalPartBox>();
            this.DepartmentAuthority = new HashSet<DepartmentAuthority>();

        }

        [Key]
        public int ID { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("부서명")]
        public string DepartmentName { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("짧은부서명")]
        public string ShortName { get; set; }
        public int ParentID { get; set; }
        public string DirectLine { get; set; }
        public int TreeLevel { get; set; }
        [CustomDisplayNameAttribute("정렬번호")]
        public int OrderNo { get; set; }
        [CustomDisplayNameAttribute("생성일시")]
        public DateTime RegDate { get; set; }
        [CustomDisplayNameAttribute("사용여부")]
        public bool StateFlag { get; set; }
        public bool ViewState { get; set; }//표시여부 : 0 Observer 표시안함
        public bool IsFixed { get; set; }//고정여부 => 최초생성시 필요
        [CustomDisplayNameAttribute("예외처리여부")]
        public bool IsException { get; set; } //부서예외처리 여부
        [CustomDisplayNameAttribute("예외처리시작일")]
        public DateTime StartDate { get; set; }
        [CustomDisplayNameAttribute("예외처리종료일")]
        public DateTime EndDate { get; set; }
        public string StateFlagStr
        {
            get
            {
                string s = _Language.Get("사용중지");

                if (StateFlag)
                {
                    s = _Language.Get("사용중");
                }
                return s;
            }
        }
        public string ExceptionStr
        {
            get
            {
                string s = _Language.Get("사용안함");
                if(IsException)
                {
                    s = _Language.Get("예외처리중");
                }
                return s;
            }
        }
        public virtual ICollection<Account> Account { get; set; }
        public virtual ICollection<ApprovalDepartmentBox> ApprovalDepartmentBox { get; set; }
        public virtual ICollection<ApprovalDocument> ApprovalDocument { get; set; }
        public virtual ICollection<ApprovalPartBox> ApprovalPartBox { get; set; }
        public virtual ICollection<DepartmentAuthority> DepartmentAuthority { get; set; }
    }

    public partial class DepartmentAuthority
    {
        [Key]
        public int ID { get; set; }
        [ForeignKey("Account")]
        public int AccountID { get; set; }
        [ForeignKey("Department")]
        public int DepartmentID { get; set; }

        public virtual Account Account { get; set; }
        public virtual Department Department { get; set; }

    }

    public partial class Account
    {
        public Account()
        {
            this.ServiceAudit = new HashSet<ServiceAudit>();
            this.RoomAccount = new HashSet<RoomAccount>();
            this.LoginAccount = new HashSet<LoginAccount>();

            this.AccountDetail = new HashSet<AccountDetail>();
            this.AccountVocManager = new HashSet<AccountVocManager>();
            this.BoardPost = new HashSet<BoardPost>();
            this.BoardComment = new HashSet<BoardComment>();
            this.BoardPostAccount = new HashSet<BoardPostAccount>();
            this.BoardViewAccount = new HashSet<BoardViewAccount>();
            this.BoardAccount = new HashSet<BoardAccount>();
            this.BoardManager = new HashSet<BoardManager>();

            this.AddressEGroup = new HashSet<AddressEGroup>();
            this.AddressSBook = new HashSet<AddressSBook>();

            this.Survey = new HashSet<Survey>();
            this.SurveyAccount = new HashSet<SurveyAccount>();
            this.SurveyViewAccount = new HashSet<SurveyViewAccount>();

            this.ResourceReservation = new HashSet<ResourceReservation>();

            this.ScheduleReservation = new HashSet<ScheduleReservation>();

            this.Message = new HashSet<Message>();
            this.MessageAccount = new HashSet<MessageAccount>();

            this.ShareFile = new HashSet<ShareFile>();

            this.AccountMail = new HashSet<AccountMail>();
            this.AccountEtcMail = new HashSet<AccountEtcMail>();
            this.WebMailBox = new HashSet<WebMailBox>();
            this.WebMailTag = new HashSet<WebMailTag>();

            this.ProjectAccount = new HashSet<ProjectAccount>();
            this.ProjectAttachment = new HashSet<ProjectAttachment>();
            this.ProjectContentAccount = new HashSet<ProjectContentAccount>();
            this.ProjectScheduleReservationAccount = new HashSet<ProjectScheduleReservationAccount>();

            this.ApprovalSecurityTypeAccount = new HashSet<ApprovalSecurityTypeAccount>();
            this.ApprovalDocumentType = new HashSet<ApprovalDocumentType>();
            this.ApprovalForceAccount = new HashSet<ApprovalForceAccount>();
            this.ApprovalParallelAccounts = new HashSet<ApprovalParallelAccount>();
            this.ApprovalCorporationAccount = new HashSet<ApprovalCorporationAccount>();
            this.ApprovalAlternative = new HashSet<ApprovalAlternative>();
            this.ApprovalDocument = new HashSet<ApprovalDocument>();
            this.ApprovalAccountBox = new HashSet<ApprovalAccountBox>();
            this.ApprovalLine = new HashSet<ApprovalLine>();
            this.ApprovalParalleLine = new HashSet<ApprovalParalleLine>();
            this.ApprovalLineManagement = new HashSet<ApprovalLineManagement>();
            this.ApprovalLineSet = new HashSet<ApprovalLineSet>();
            this.ApprovalAlert = new HashSet<ApprovalAlert>();
            this.ApprovalRefferenceDocument = new HashSet<ApprovalRefferenceDocument>();

            this.ExpCardUser = new HashSet<ExpCardUser>();
            this.ExpGeneralCardDetail = new HashSet<ExpGeneralCardDetail>();
            this.ExpGeneral = new HashSet<ExpGeneral>();
            this.ExpGeneralCardDetailTemp = new HashSet<ExpGeneralCardDetailTemp>();
            this.ExpGeneralTemp = new HashSet<ExpGeneralTemp>();
            this.ExpTempAccount = new HashSet<ExpTempAccount>();
            this.ExpETaxBill = new HashSet<ExpETaxBill>();
            this.ExpETaxBillTemp = new HashSet<ExpETaxBillTemp>();
            this.ExpPrepayment = new HashSet<ExpPrepayment>();
            this.ExpPrepaymentTemp = new HashSet<ExpPrepaymentTemp>();
            this.ExpTrafficTemp = new HashSet<ExpTrafficTemp>();
            this.ExpTrafficEmpTemp = new HashSet<ExpTrafficEmpTemp>();
            this.ExpTrafficAmtTemp = new HashSet<ExpTrafficAmtTemp>();
            this.DepartmentAuthority = new HashSet<DepartmentAuthority>();

            this.ApprovalNecessaryAccount = new HashSet<ApprovalNecessaryAccount>();

            //2022-01-04 : 집행관리
            this.ApprovalCardPayInfoHistory = new HashSet<ApprovalCardPayInfoHistory>();
            this.ApprovalGeneralPayInfoHistory = new HashSet<ApprovalGeneralPayInfoHistory>();
            this.ApprovalTaxPayInfoHistory = new HashSet<ApprovalTaxPayInfoHistory>();
            this.ApprovalCustomerTaxPayInfoHistory = new HashSet<ApprovalCustomerTaxPayInfoHistory>();
            this.ApprovalETaxPayInfoHistory = new HashSet<ApprovalETaxPayInfoHistory>();
            this.ApprovalPrePayInfoHistory = new HashSet<ApprovalPrePayInfoHistory>();

        }
        [Key]
        public int ID { get; set; }
        [ForeignKey("Department")]
        public int DepartmentID { get; set; }
        [ForeignKey("Position")]
        public int PositionID { get; set; }
        [ForeignKey("AccountGroup")]
        public int AccountGroupID { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("아이디(이메일)")]
        public string Email { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("비밀번호")]
        [DataType(DataType.Password)]
        public string LogPW { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("직원명")]
        public string AccountName { get; set; }
        [CustomDisplayNameAttribute("등록일시")]
        public DateTime RegDate { get; set; }
        [CustomDisplayNameAttribute("사용여부")]
        public bool StateFlag { get; set; }
        [CustomDisplayNameAttribute("옵저버여부")]
        public bool IsSuperAdmin { get; set; }
        [CustomDisplayNameAttribute("IP")]
        public string SecurityIP { get; set; }
        public string SecurityWord { get; set; }
        public string EmpCd { get; set; }
        public int? ExpCompanyID { get; set; }
        public int? CostCenterID { get; set; }
        public string CostCode { get; set; }
        public string BankName { get; set; }
        public string BankAccount { get; set; }
        public int? ExpCustomerID { get; set; }
        public string DisplayName { get; set; }
        public string BusinessArea { get; set; }
        public string Division { get; set; }
        public string CostCenter { get; set; }
        public int AccessLevel { get; set; }
        public string Language { get; set; }
        public string ViewCostCenter { get; set; }
        public bool IsJDT { get; set; }
        public bool IsLTE { get; set; }
        public bool IsHCS { get; set; }
        public int DelegatorID { get; set; }
        public string StateFlagStr
        {
            get
            {
                string s = _Language.Get("사용중지");
                if (StateFlag)
                {
                    s = _Language.Get("사용중");
                }
                return s;
            }
        }

        public virtual Department Department { get; set; }
        public virtual Position Position { get; set; }
        public virtual AccountGroup AccountGroup { get; set; }
        public virtual ICollection<ServiceAudit> ServiceAudit { get; set; }
        public virtual ICollection<RoomAccount> RoomAccount { get; set; }
        public virtual ICollection<AccountVocManager> AccountVocManager { get; set; }

        public virtual ICollection<LoginAccount> LoginAccount { get; set; }
        public virtual ICollection<AccountDetail> AccountDetail { get; set; }
        public virtual ICollection<BoardPost> BoardPost { get; set; }
        public virtual ICollection<BoardComment> BoardComment { get; set; }
        public virtual ICollection<BoardPostAccount> BoardPostAccount { get; set; }
        public virtual ICollection<BoardViewAccount> BoardViewAccount { get; set; }
        public virtual ICollection<BoardAccount> BoardAccount { get; set; }
        public virtual ICollection<BoardManager> BoardManager { get; set; }

        public virtual ICollection<AddressEGroup> AddressEGroup { get; set; }
        public virtual ICollection<AddressSBook> AddressSBook { get; set; }

        public virtual ICollection<Survey> Survey { get; set; }
        public virtual ICollection<SurveyAccount> SurveyAccount { get; set; }
        public virtual ICollection<SurveyViewAccount> SurveyViewAccount { get; set; }

        public virtual ICollection<ResourceReservation> ResourceReservation { get; set; }

        public virtual ICollection<ScheduleReservation> ScheduleReservation { get; set; }

        public virtual ICollection<Message> Message { get; set; }
        public virtual ICollection<MessageAccount> MessageAccount { get; set; }

        public virtual ICollection<ShareFile> ShareFile { get; set; }

        public virtual ICollection<AccountMail> AccountMail { get; set; }
        public virtual ICollection<AccountEtcMail> AccountEtcMail { get; set; }
        public virtual ICollection<WebMailBox> WebMailBox { get; set; }
        public virtual ICollection<WebMailTag> WebMailTag { get; set; }

        public virtual ICollection<ProjectAccount> ProjectAccount { get; set; }
        public virtual ICollection<ProjectAttachment> ProjectAttachment { get; set; }
        public virtual ICollection<ProjectContentAccount> ProjectContentAccount { get; set; }
        public virtual ICollection<ProjectScheduleReservationAccount> ProjectScheduleReservationAccount { get; set; }

        public virtual ICollection<ApprovalSecurityTypeAccount> ApprovalSecurityTypeAccount { get; set; }
        public virtual ICollection<ApprovalDocumentType> ApprovalDocumentType { get; set; }
        public virtual ICollection<ApprovalForceAccount> ApprovalForceAccount { get; set; }
        public virtual ICollection<ApprovalParallelAccount> ApprovalParallelAccounts { get; set; }
        public virtual ICollection<ApprovalCorporationAccount> ApprovalCorporationAccount { get; set; }
        public virtual ICollection<ApprovalAlternative> ApprovalAlternative { get; set; }
        public virtual ICollection<ApprovalDocument> ApprovalDocument { get; set; }
        public virtual ICollection<ApprovalAccountBox> ApprovalAccountBox { get; set; }
        public virtual ICollection<ApprovalLine> ApprovalLine { get; set; }
        public virtual ICollection<ApprovalParalleLine> ApprovalParalleLine { get; set; }
        public virtual ICollection<ApprovalLineManagement> ApprovalLineManagement { get; set; }
        public virtual ICollection<ApprovalLineSet> ApprovalLineSet { get; set; }
        public virtual ICollection<ApprovalAlert> ApprovalAlert { get; set; }
        public virtual ICollection<ApprovalRefferenceDocument> ApprovalRefferenceDocument { get; set; }

        public virtual ICollection<ExpCardUser> ExpCardUser { get; set; }
        public virtual ICollection<ExpGeneralCardDetail> ExpGeneralCardDetail { get; set; }
        public virtual ICollection<ExpGeneral> ExpGeneral { get; set; }
        public virtual ICollection<ExpGeneralCardDetailTemp> ExpGeneralCardDetailTemp { get; set; }
        public virtual ICollection<ExpGeneralTemp> ExpGeneralTemp { get; set; }
        public virtual ICollection<ExpTempAccount> ExpTempAccount { get; set; }
        public virtual ICollection<ExpETaxBill> ExpETaxBill { get; set; }
        public virtual ICollection<ExpETaxBillTemp> ExpETaxBillTemp { get; set; }
        public virtual ICollection<ExpPrepayment> ExpPrepayment { get; set; }
        public virtual ICollection<ExpPrepaymentTemp> ExpPrepaymentTemp { get; set; }
        public virtual ICollection<ExpTrafficTemp> ExpTrafficTemp { get; set; }
        public virtual ICollection<ExpTrafficEmpTemp> ExpTrafficEmpTemp { get; set; }
        public virtual ICollection<ExpTrafficAmtTemp> ExpTrafficAmtTemp { get; set; }
        public virtual ICollection<DepartmentAuthority> DepartmentAuthority { get; set; }

        public virtual ICollection<ApprovalNecessaryAccount> ApprovalNecessaryAccount { get; set; }

        public virtual ICollection<ApprovalCardPayInfoHistory> ApprovalCardPayInfoHistory { get; set; }
        public virtual ICollection<ApprovalGeneralPayInfoHistory> ApprovalGeneralPayInfoHistory { get; set; }
        public virtual ICollection<ApprovalTaxPayInfoHistory> ApprovalTaxPayInfoHistory { get; set; }
        public virtual ICollection<ApprovalCustomerTaxPayInfoHistory> ApprovalCustomerTaxPayInfoHistory { get; set; }
        public virtual ICollection<ApprovalETaxPayInfoHistory> ApprovalETaxPayInfoHistory { get; set; }
        public virtual ICollection<ApprovalPrePayInfoHistory> ApprovalPrePayInfoHistory { get; set; }

    }

    public partial class AccountDetail
    {
        [Key]
        public int ID { get; set; }
        [ForeignKey("Account")]
        public int AccountID { get; set; }
        [CustomDisplayNameAttribute("직원 이미지경로")]
        public string ImagePath { get; set; }
        [CustomDisplayNameAttribute("사인 이미지경로")]
        public string SignPath { get; set; }
        [CustomDisplayNameAttribute("성별")]
        public bool Gender { get; set; }
        [CustomDisplayNameAttribute("음/양력 타입")]
        public bool BirthdayType { get; set; }
        [CustomDisplayNameAttribute("생년월일")]
        public DateTime Birthday { get; set; }
        [CustomDisplayNameAttribute("내선번호")]
        public string ExtentionNumber { get; set; }
        [CustomDisplayNameAttribute("휴대폰번호")]
        public string MobileNumber { get; set; }
        [CustomDisplayNameAttribute("우편번호")]
        public string ZipCode { get; set; }
        [CustomDisplayNameAttribute("주소")]
        public string Address1 { get; set; }
        [CustomDisplayNameAttribute("상세주소")]
        public string Address2 { get; set; }

        public string GenderStr
        {
            get
            {
                string s = _Language.Get("여");
                if (Gender)
                {
                    s = _Language.Get("남");
                }
                return s;
            }
        }

        public string BirthdayTypeStr
        {
            get
            {
                string s = _Language.Get("음력");
                if (BirthdayType)
                {
                    s = _Language.Get("양력");
                }
                return s;
            }
        }

        public virtual Account Account { get; set; }
    }

    public partial class LoginAccount
    {
        [Key]
        public int ID { get; set; }
        [ForeignKey("Account")]
        public int AccountID { get; set; }
        public string ConnectionId { get; set; }
        public bool IsMobile { get; set; }
        public DateTime? CheckDate { get; set; }
        public virtual Account Account { get; set; }
    }

    public partial class AccountMail
    {
        public AccountMail()
        {
            this.AccountMailSign = new HashSet<AccountMailSign>();
        }
        [Key]
        public int ID { get; set; }
        [ForeignKey("Account")]
        public int AccountID { get; set; }
        [CustomDisplayNameAttribute("비밀번호")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("전체메일용량(GB)")]
        [Range(1, 100, ErrorMessage = "1GB ~ 100GB까지 가능합니다")]
        public int LimitedCapacity { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("알림용량비율(%)")]
        [Range(50, 99, ErrorMessage = "50% ~ 99%값만 가능합니다")]
        public int NotificationCapacity { get; set; }

        [CustomDisplayNameAttribute("서명사용여부")]
        public bool IsSign { get; set; }

        public virtual Account Account { get; set; }
        public virtual ICollection<AccountMailSign> AccountMailSign { get; set; }

    }

    public partial class AccountMailSign
    {
        [Key]
        public int ID { get; set; }
        [ForeignKey("AccountMail")]
        public int AccountMailID { get; set; }
        [CustomDisplayNameAttribute("서명")]
        public string SignContent { get; set; }
        [CustomDisplayNameAttribute("사용서명")]
        public bool UseSign { get; set; }

        public virtual AccountMail AccountMail { get; set; }
    }

    public partial class AccountEtcMail
    {
        [Key]
        public int ID { get; set; }
        [ForeignKey("Account")]
        public int AccountID { get; set; }
        [ForeignKey("CompanyMailType")]
        public int MailTypeID { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("이메일")]
        [EmailAddress]
        public string Email { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("비밀번호")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("알림용량비율(%)")]
        [Range(50, 100, ErrorMessage = "50% ~ 100%값만 가능합니다")]
        public int NotificationCapacity { get; set; }

        public virtual Account Account { get; set; }
        public virtual CompanyMailType CompanyMailType { get; set; }
    }

    public partial class AccountVocManager
    {
        [Key]
        public int ID { get; set; }
        public int CompanyCode { get; set; }
        [ForeignKey("Account")]
        public int AccountID { get; set; }
        public string AccountName { get; set; }
        public string Email { get; set; }
        public string ManagerType { get; set; }
        public string MobileNumber { get; set; }

        public virtual Account Account { get; set; }
    }

}

