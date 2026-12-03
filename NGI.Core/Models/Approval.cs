using NGI.Common.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.Models
{
    public partial class ApprovalAlternative
    {
        [Key]
        public int ID { get; set; }
        [ForeignKey("Account")]
        public int AccountID { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("결제대안시작일")]
        public DateTime StartDate { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("결제대안종료일")]
        public DateTime EndDate { get; set; }
        [CustomDisplayNameAttribute("위임자ID")]
        public int Delegator { get; set; }

        public virtual Account Account { get; set; }
    }


    public partial class ApprovalDocument
    {
        public ApprovalDocument()
        {
            this.ApprovalRefferenceDocument = new HashSet<ApprovalRefferenceDocument>();
            this.ApprovalPartDocument = new HashSet<ApprovalPartDocument>();
            this.ApprovalAccountDocument = new HashSet<ApprovalAccountDocument>();
            this.ApprovalDepartmentDocument = new HashSet<ApprovalDepartmentDocument>();
            this.ApprovalLine = new HashSet<ApprovalLine>();
            this.ApprovalParalleLine = new HashSet<ApprovalParalleLine>();
            this.ApprovalComment = new HashSet<ApprovalComment>();
            this.ApprovalParalleComment = new HashSet<ApprovalParalleComment>();
            this.ApprovalAttachment = new HashSet<ApprovalAttachment>();

            this.ExpGeneralCard = new HashSet<ExpGeneralCard>();
            this.ExpGeneral = new HashSet<ExpGeneral>();
            this.ExpTripPurpose = new HashSet<ExpTripPurpose>();
            this.ExpPurchaseRequest = new HashSet<ExpPurchaseRequest>();
            this.ExpPurchaseRequestCondition = new HashSet<ExpPurchaseRequestCondition>();
            this.ExpVendor = new HashSet<ExpVendor>();
            this.ExpTaxBill = new HashSet<ExpTaxBill>();
            this.ExpCustomerTaxBill = new HashSet<ExpCustomerTaxBill>();
            this.ExpTripPurpose = new HashSet<ExpTripPurpose>();
            this.ExpApprovalCostCenter = new HashSet<ExpApprovalCostCenter>();
            this.ExpETaxBill = new HashSet<ExpETaxBill>();
            this.ExpPrepayment = new HashSet<ExpPrepayment>();
            this.ExpTraffic = new HashSet<ExpTraffic>();
            this.ExpTrafficAmt = new HashSet<ExpTrafficAmt>();
            this.ExpSeparateHead = new HashSet<ExpSeparateHead>();
            this.ExpSeparateFinancialPosition = new HashSet<ExpSeparateFinancialPosition>();
            this.ExpPaymentReq = new HashSet<ExpPaymentReq>();

            this.ExpAdjustment = new HashSet<ExpAdjustment>();
            this.ExpAdjustmentPrepayment = new HashSet<ExpAdjustmentPrepayment>();

            //지급기안서가 반려또는 회수될때 상태값을 저장하는 별도의 테이블
            this.ExpPaymentStatus = new HashSet<ExpPaymentStatus>();

           
        }
        [Key]
        public long ID { get; set; }
        [ForeignKey("Account")]
        public int AccountID { get; set; }
        [ForeignKey("ApprovalDocumentType")]
        public int ApprovalDocumentTypeID { get; set; }
        [ForeignKey("Department")]
        public int DepartmentID { get; set; }
        [ForeignKey("ApprovalCorporation")]
        public int CorporationID { get; set; }
        [CustomDisplayNameAttribute("문서등록일")]
        public DateTime RegDate { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("문서번호")]
        public string DocumentNo { get; set; }
        [CustomDisplayNameAttribute("임시저장")]
        public bool IsSaveTemporary { get; set; }
        [CustomDisplayNameAttribute("결재완료여부")]
        public bool IsApprovalEnd { get; set; }
        [CustomDisplayNameAttribute("일반문서/보안문서")]
        public int IsSecurity { get; set; } //20220421 비밀문서 추가 voc[1208]
        [CustomDisplayNameAttribute("결재폼양식")]
        public int ApprovalLineType { get; set; }
        [CustomDisplayNameAttribute("보관년한")]
        public int KeepYear { get; set; }
        [CustomDisplayNameAttribute("문서 내용")]
        public string DocumentContent { get; set; }
        [CustomDisplayNameAttribute("문서텍스트 내용")]
        public string TextContent { get; set; }
        [CustomDisplayNameAttribute("문서제목")]
        public string Title { get; set; }
        [CustomDisplayNameAttribute("서명양식")]
        public bool IsSign { get; set; }
        public string DocumentNumber { get; set; }
        public string IsSecurityStr
        {
            get
            {
                string s = "";
                switch (IsSecurity)
                {
                    case 0:
                        s = _Language.Get("일반문서");
                        break;
                    case 1:
                        s = _Language.Get("보안문서");
                        break;
                    case 2:
                        s = _Language.Get("비밀문서");
                        break;
                }
                return s;
            }
        }

        public virtual Account Account { get; set; }
        public virtual ApprovalCorporation ApprovalCorporation { get; set; }
        public virtual Department Department { get; set; }
        public virtual ApprovalDocumentType ApprovalDocumentType { get; set; }
        public virtual ICollection<ApprovalRefferenceDocument> ApprovalRefferenceDocument { get; set; }
        public virtual ICollection<ApprovalPartDocument> ApprovalPartDocument { get; set; }
        public virtual ICollection<ApprovalAccountDocument> ApprovalAccountDocument { get; set; }
        public virtual ICollection<ApprovalDepartmentDocument> ApprovalDepartmentDocument { get; set; }
        public virtual ICollection<ApprovalLine> ApprovalLine { get; set; }
        public virtual ICollection<ApprovalParalleLine> ApprovalParalleLine { get; set; }
        public virtual ICollection<ApprovalComment> ApprovalComment { get; set; }
        public virtual ICollection<ApprovalParalleComment> ApprovalParalleComment { get; set; }
        public virtual ICollection<ApprovalAttachment> ApprovalAttachment { get; set; }

        public virtual ICollection<ExpGeneralCard> ExpGeneralCard { get; set; }
        public virtual ICollection<ExpGeneral> ExpGeneral { get; set; }
        public virtual ICollection<ExpTripPurpose> ExpTripPurpose { get; set; }
        public virtual ICollection<ExpPurchaseRequest> ExpPurchaseRequest { get; set; }
        public virtual ICollection<ExpPurchaseRequestCondition> ExpPurchaseRequestCondition { get; set; }
        public virtual ICollection<ExpVendor> ExpVendor { get; set; }
        public virtual ICollection<ExpTaxBill> ExpTaxBill { get; set; }
        public virtual ICollection<ExpCustomerTaxBill> ExpCustomerTaxBill { get; set; }
        public virtual ICollection<ExpApprovalCostCenter> ExpApprovalCostCenter { get; set; }
        public virtual ICollection<ExpETaxBill> ExpETaxBill { get; set; }
        public virtual ICollection<ExpPrepayment> ExpPrepayment { get; set; }
        public virtual ICollection<ExpTraffic> ExpTraffic { get; set; }
        public virtual ICollection<ExpTrafficAmt> ExpTrafficAmt { get; set; }
        public virtual ICollection<ExpSeparateHead> ExpSeparateHead { get; set; }
        public virtual ICollection<ExpSeparateFinancialPosition> ExpSeparateFinancialPosition { get; set; }
        public virtual ICollection<ExpPaymentReq> ExpPaymentReq { get; set; }

        public virtual ICollection<ExpAdjustment> ExpAdjustment { get; set; }
        public virtual ICollection<ExpAdjustmentPrepayment> ExpAdjustmentPrepayment { get; set; }
        public virtual ICollection<ExpPaymentStatus> ExpPaymentStatus { get; set; }
       
    }

    
    public partial class ApprovalRefferenceDocument
    {
        [Key]
        public int ID { get; set; }
        [ForeignKey("ApprovalDocument")]
        public long ApprovalDocumentID { get; set; }
        [ForeignKey("Account")]
        public int AccountID { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("참조")]
        public long RefferenceID { get; set; }
        [CustomDisplayNameAttribute("등록일")]
        public DateTime RegDate { get; set; }

        public virtual ApprovalDocument ApprovalDocument { get; set; }
        public virtual Account Account { get; set; }
    }

    public partial class ApprovalPartDocument
    {
        [Key]
        public long ID { get; set; }
        [ForeignKey("ApprovalDocument")]
        public long ApprovalDocumentID { get; set; }
        [ForeignKey("ApprovalPartDocumentBox")]
        public int ApprovalPartDocumentBoxID { get; set; }

        public virtual ApprovalPartDocumentBox ApprovalPartDocumentBox { get; set; }
        public virtual ApprovalDocument ApprovalDocument { get; set; }

    }

    public partial class ApprovalAccountBox
    {
        public ApprovalAccountBox()
        {
            this.ApprovalAccountDocument = new HashSet<ApprovalAccountDocument>();
        }
        [Key]
        public int ID { get; set; }
        [ForeignKey("Account")]
        public int AccountID { get; set; }
        [ForeignKey("ApprovalDocumentType")]
        public int DocumentTypeID { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("개인메일함명")]
        public string Name { get; set; }

        public virtual Account Account { get; set; }
        public virtual ApprovalDocumentType ApprovalDocumentType { get; set; }
        public virtual ICollection<ApprovalAccountDocument> ApprovalAccountDocument { get; set; }


    }

    public partial class ApprovalAccountDocument
    {
        [Key]
        public long ID { get; set; }
        [ForeignKey("ApprovalAccountBox")]
        public int ApprovalAccountBoxID { get; set; }
        [ForeignKey("ApprovalDocument")]
        public long ApprovalDocumentID { get; set; }

        public virtual ApprovalDocument ApprovalDocument { get; set; }
        public virtual ApprovalAccountBox ApprovalAccountBox { get; set; }

    }

    public partial class ApprovalDepartmentBox
    {
        public ApprovalDepartmentBox()
        {
            this.ApprovalDepartmentDocument = new HashSet<ApprovalDepartmentDocument>();

        }
        [Key]
        public int ID { get; set; }
        [ForeignKey("Department")]
        public int DepartmentID { get; set; }
        [ForeignKey("ApprovalDocumentType")]
        public int DocumentTypeID { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("부서메일함명")]
        public string Name { get; set; }

        public virtual Department Department { get; set; }
        public virtual ApprovalDocumentType ApprovalDocumentType { get; set; }
        public virtual ICollection<ApprovalDepartmentDocument> ApprovalDepartmentDocument { get; set; }

    }

    public partial class ApprovalDepartmentDocument
    {
        [Key]
        public long ID { get; set; }
        [ForeignKey("ApprovalDepartmentBox")]
        public int ApprovalDepartmentBoxID { get; set; }
        [ForeignKey("ApprovalDocument")]
        public long ApprovalDocumentID { get; set; }

        public virtual ApprovalDepartmentBox ApprovalDepartmentBox { get; set; }
        public virtual ApprovalDocument ApprovalDocument { get; set; }

    }

    public partial class ApprovalLine
    {
        public ApprovalLine()
        {
            this.ApprovalLineHistory = new HashSet<ApprovalLineHistory>();
            this.ApprovalComment = new HashSet<ApprovalComment>();
            this.ApprovalAttachment = new HashSet<ApprovalAttachment>();            

        }
        [Key]
        public long ID { get; set; }
        [ForeignKey("Account")]
        [CustomDisplayNameAttribute("대결자ID")]
        public int AccountID { get; set; }
        [ForeignKey("ApprovalDocument")]
        public long ApprovalDocumentID { get; set; }
        [CustomDisplayNameAttribute("정렬번호")]
        public int OrderNo { get; set; }
        [CustomDisplayNameAttribute("결재타입")]
        public int ApprovalType { get; set; }
        [CustomDisplayNameAttribute("문서보유자")]
        public bool IsCurrent { get; set; }
        [CustomDisplayNameAttribute("결재여부")]
        public bool IsApproval { get; set; }
        [CustomDisplayNameAttribute("대결여부")]
        public bool IsAlternative { get; set; }
        [CustomDisplayNameAttribute("위임자ID")]
        public int DelegatorID { get; set; }
        [CustomDisplayNameAttribute("알림여부")]
        public bool IsNotice { get; set; }
        [CustomDisplayNameAttribute("필수여부")]
        public bool IsForce { get; set; }
        public string ApprovalTypeStr
        {
            get
            {
                string s = _Language.Get("결재");
                switch (ApprovalType)
                {
                    case 1:
                        s = _Language.Get("참조");
                        break;
                    case 2:
                        s = _Language.Get("합의");
                        break;
                    case 3:
                        s = _Language.Get("반려");
                        break;
                    case 4:
                        s = _Language.Get("결재");
                        break;
                    case 6:
                        s = _Language.Get("검토");
                        break;
                    case 5:
                        s = _Language.Get("결재완료");
                        break;
                }
                return s;
            }
        }
        public virtual Account Account { get; set; }
        public virtual ApprovalDocument ApprovalDocument { get; set; }
        public virtual ICollection<ApprovalLineHistory> ApprovalLineHistory { get; set; }
        public virtual ICollection<ApprovalComment> ApprovalComment { get; set; }
        public virtual ICollection<ApprovalAttachment> ApprovalAttachment { get; set; }        
    }


    public partial class ApprovalParalleLine
    {
        public ApprovalParalleLine()
        {
            this.ApprovalParalleLineHistory = new HashSet<ApprovalParalleLineHistory>();
            this.ApprovalParalleComment = new HashSet<ApprovalParalleComment>();
        }
        [Key]
        public long ID { get; set; }
        [ForeignKey("Account")]
        [CustomDisplayNameAttribute("대결자ID")]
        public int AccountID { get; set; }
        [ForeignKey("ApprovalDocument")]
        public long ApprovalDocumentID { get; set; }
        [CustomDisplayNameAttribute("검토그룹AccountID")]
        public long GroupID { get; set; }        
        [CustomDisplayNameAttribute("문서보유자")]
        public bool IsCurrent { get; set; }
        [CustomDisplayNameAttribute("결재여부")]
        public bool IsApproval { get; set; }
        [CustomDisplayNameAttribute("대결여부")]
        public bool IsAlternative { get; set; }
        [CustomDisplayNameAttribute("위임자ID")]
        public int DelegatorID { get; set; }
        [CustomDisplayNameAttribute("알림여부")]
        public bool IsNotice { get; set; }
        [CustomDisplayNameAttribute("필수여부")]
        public bool IsForce { get; set; }
        public virtual Account Account { get; set; }
        public virtual ApprovalDocument ApprovalDocument { get; set; }

        public virtual ICollection<ApprovalParalleLineHistory> ApprovalParalleLineHistory { get; set; }

        public virtual ICollection<ApprovalParalleComment> ApprovalParalleComment { get; set; }

    }

    public partial class ApprovalType
    {
        public ApprovalType()
        {
            this.ApprovalLineHistory = new HashSet<ApprovalLineHistory>();
            this.ApprovalParalleLineHistory = new HashSet<ApprovalParalleLineHistory>();
        }
        [Key]
        public int ID { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("결재종류")]
        public string Name { get; set; }
        [CustomDisplayNameAttribute("결재여부")]
        public bool IsApprovalEnd { get; set; }
        [CustomDisplayNameAttribute("참조여부")]
        public bool IsRefference { get; set; }

        public virtual ICollection<ApprovalLineHistory> ApprovalLineHistory { get; set; }
        public virtual ICollection<ApprovalParalleLineHistory> ApprovalParalleLineHistory { get; set; }
    }

    public partial class ApprovalLineHistory
    {
        [Key]
        public long ID { get; set; }
        [ForeignKey("ApprovalType")]
        public int ApprovalTypeID { get; set; }
        [ForeignKey("ApprovalLine")]
        public long ApprovalLineID { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("결재라인등록일")]
        public DateTime RegDate { get; set; }
        [CustomDisplayNameAttribute("댓글")]
        public string Comment { get; set; }

        public virtual ApprovalType ApprovalType { get; set; }
        public virtual ApprovalLine ApprovalLine { get; set; }


    }

    public partial class ApprovalParalleLineHistory
    {
        [Key]
        public long ID { get; set; }
        [ForeignKey("ApprovalType")]
        public int ApprovalTypeID { get; set; }
        [ForeignKey("ApprovalParalleLine")]
        public long ApprovalLineID { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("결재라인등록일")]
        public DateTime RegDate { get; set; }
        [CustomDisplayNameAttribute("댓글")]
        public string Comment { get; set; }

        public virtual ApprovalType ApprovalType { get; set; }
        public virtual ApprovalParalleLine ApprovalParalleLine { get; set; }


    }

    public partial class ApprovalComment
    {
        [Key]
        public long ID { get; set; }
        [ForeignKey("ApprovalLine")] 
        public long ApprovalLineID { get; set; }
        [ForeignKey("ApprovalDocument")]
        public long ApprovalDocumentID { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("등록일")]
        public DateTime RegDate { get; set; }
        [CustomDisplayNameAttribute("댓글")]
        public string Comment { get; set; }        

        public virtual ApprovalLine ApprovalLine { get; set; }        
        public virtual ApprovalDocument ApprovalDocument { get; set; }

    }


    public partial class ApprovalParalleComment
    {
        [Key]
        public long ID { get; set; }
        [ForeignKey("ApprovalParalleLine")]
        public long ApprovalParalleLineID { get; set; }
        [ForeignKey("ApprovalDocument")]
        public long ApprovalDocumentID { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("등록일")]
        public DateTime RegDate { get; set; }
        [CustomDisplayNameAttribute("댓글")]
        public string Comment { get; set; }

        public virtual ApprovalParalleLine ApprovalParalleLine { get; set; }
        public virtual ApprovalDocument ApprovalDocument { get; set; }

    }

    public partial class ApprovalAttachment
    {
        [Key]
        public long ID { get; set; }
        [ForeignKey("ApprovalLine")]
        public long ApprovalLineID { get; set; }
        [ForeignKey("ApprovalDocument")]
        public long ApprovalDocumentID { get; set; }
        [CustomDisplayNameAttribute("첨부파일명")]
        public string FileName { get; set; }
        [CustomDisplayNameAttribute("파일경로")]
        public string FilePath { get; set; }
        [CustomDisplayNameAttribute("파일사이즈")]
        public long FileSize { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("파일등록일")]
        public DateTime RegDate { get; set; }

        public virtual ApprovalLine ApprovalLine { get; set; }
        public virtual ApprovalDocument ApprovalDocument { get; set; }
    }

    public partial class ApprovalDocumentBaseNumber
    {
        [Key]
        public int ID { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("문서번호타입")]
        public string Name { get; set; }
        [CustomDisplayNameAttribute("확인")]
        public bool IsCheck { get; set; }
        [CustomDisplayNameAttribute("문서번호길이")]
        public int StringLength { get; set; }
        [CustomDisplayNameAttribute("구분자")]
        public int Separator { get; set; }

    }

    public partial class ApprovalLineManagement
    {
        public ApprovalLineManagement()
        {
            this.ApprovalLineSet = new HashSet<ApprovalLineSet>();
        }
        [Key]
        public int ID { get; set; }
        [ForeignKey("Account")]
        public int AccountID { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("결재라인명")]
        public string Name { get; set; }

        public virtual Account Account { get; set; }
        public virtual ICollection<ApprovalLineSet> ApprovalLineSet { get; set; }
    }

    public partial class ApprovalLineSet
    {

        [Key]
        public int ID { get; set; }
        [ForeignKey("Account")]
        public int AccountID { get; set; }
        [ForeignKey("ApprovalLineManagement")]
        public int ApprovalLineManagementID { get; set; }
        [CustomDisplayNameAttribute("정렬번호")]
        public int OrderNo { get; set; }
        [CustomDisplayNameAttribute("결재타입")]
        public int ApprovalType { get; set; }//5:결재완료 1:참조 2:합의 4:결재
        public string ApprovalTypeName
        {
            get
            {
                string s = _Language.Get("결재");
                switch (ApprovalType)
                {
                    case 1:
                        s = _Language.Get("참조");
                        break;
                    case 2:
                        s = _Language.Get("합의");
                        break;
                    case 3:
                        s = _Language.Get("반려");
                        break;
                    case 4:
                        s = _Language.Get("결재");
                        break;
                    case 6:
                        s = _Language.Get("검토");
                        break;
                    case 5:
                        s = _Language.Get("결재완료");
                        break;
                }
                return s;
            }
        }

        public virtual Account Account { get; set; }
        public virtual ApprovalLineManagement ApprovalLineManagement { get; set; }
    }

    public partial class ApprovalAlert
    {
        [Key]
        public int ID { get; set; }
        [ForeignKey("Account")]
        public int AccountID { get; set; }
        [CustomDisplayNameAttribute("참조쪽지알림")]
        public bool IsMessage { get; set; }
        [CustomDisplayNameAttribute("참조메일알림")]
        public bool IsMail { get; set; }
        [CustomDisplayNameAttribute("합의쪽지알림")]
        public bool IsMessage2 { get; set; }
        [CustomDisplayNameAttribute("합의메일알림")]
        public bool IsMail2 { get; set; }
        [CustomDisplayNameAttribute("반려쪽지알림")]
        public bool IsMessage3 { get; set; }
        [CustomDisplayNameAttribute("반려메일알림")]
        public bool IsMail3 { get; set; }
        [CustomDisplayNameAttribute("결재쪽지알림")]
        public bool IsMessage4 { get; set; }
        [CustomDisplayNameAttribute("결재메일알림")]
        public bool IsMail4 { get; set; }
        [CustomDisplayNameAttribute("결재완료쪽지알림")]
        public bool IsMessage5 { get; set; }
        [CustomDisplayNameAttribute("결재완료메일알림")]
        public bool IsMail5 { get; set; }

        public virtual Account Account { get; set; }
    }

    public partial class ApprovalLimitAmount
    {
        public ApprovalLimitAmount()
        {
            this.ApprovalNecessaryAccount = new HashSet<ApprovalNecessaryAccount>();
        }
        [Key]
        public int ID { get; set; }
        [ForeignKey("ApprovalDocumentType")]
        public int DocTypeID { get; set; }
        [CustomDisplayNameAttribute("제한금액")]
        public decimal Amount { get; set; }//A 1,000,000  A 2,000,000 A 3,000,000   <<<<< 250만원 A문서인 경우 200만원 레코드를 기준으로 필수 결재자 찾기
        public string CompanyName { get; set; }
        public virtual ApprovalDocumentType ApprovalDocumentType { get; set; }
        public virtual ICollection<ApprovalNecessaryAccount> ApprovalNecessaryAccount { get; set; }
    }

    public partial class ApprovalNecessaryAccount
    {
        [Key]
        public int ID { get; set; }
        [ForeignKey("ApprovalLimitAmount")]
        public int ApprovalLimitAmtID { get; set; }
        [ForeignKey("Account")]
        public int AccountID { get; set; }
        public int AppType { get; set; }
        public virtual Account Account { get; set; }
        public virtual ApprovalLimitAmount ApprovalLimitAmount { get; set; }
    }

    //2021-01-04 : 지출문서의 집행관리,상태값 히스토리 모델

    
}
