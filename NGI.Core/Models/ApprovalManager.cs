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
    public partial class ApprovalCorporation
    {
        public ApprovalCorporation()
        {
            this.ApprovalPartBox = new HashSet<ApprovalPartBox>();
            this.ApprovalCorporationAccount = new HashSet<ApprovalCorporationAccount>();
            this.ApprovalDocument = new HashSet<ApprovalDocument>();
            this.ExpStandRemarkCorporation = new HashSet<ExpStandRemarkCorporation>();

        }

        [Key]
        public int ID { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("법인회사명")]
        public string Name { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("짧은이름")]
        public string ShortName { get; set; }
        [CustomRequiredAttribute]
        [RegularExpression(@"[0-9]{6}-[0-9]{7}", ErrorMessage = "법인등록번호의 형식은 xxxxxx-xxxxxxx 입니다")]
        [CustomDisplayNameAttribute("법인등록번호")]
        public string CorporationNo { get; set; }
        [CustomRequiredAttribute]
        [RegularExpression(@"[0-9]{3}-[0-9]{2}-[0-9]{5}", ErrorMessage = "사업자등록번호의 형식은 xxx-xx-xxxxx 입니다")]
        [CustomDisplayNameAttribute("사업자등록번호")]
        public string CompanyNo { get; set; }
        [CustomDisplayNameAttribute("사용여부")]
        public bool StateFlag { get; set; }
        [CustomDisplayNameAttribute("대표회사여부")]
        public bool IsPriority { get; set; }
        public string AreaCode { get; set; }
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
        [CustomRequiredAttribute]
        [RegularExpression(@"[0-9]{3}-[0-9]{2}-[0-9]{5}", ErrorMessage = "사업자등록번호의 형식은 xxx-xx-xxxxx 입니다")]
        [CustomDisplayNameAttribute("사업자등록번호")]
        public string CompanyNo2 { get; set; }

        public virtual ICollection<ApprovalPartBox> ApprovalPartBox { get; set; }
        public virtual ICollection<ApprovalCorporationAccount> ApprovalCorporationAccount { get; set; }
        public virtual ICollection<ApprovalDocument> ApprovalDocument { get; set; }
        public virtual ICollection<ExpStandRemarkCorporation> ExpStandRemarkCorporation { get; set; }


    }

    public partial class ApprovalCorporationAccount
    {
        [Key]
        public int ID { get; set; }
        [ForeignKey("ApprovalCorporation")]
        public int ApprovalCorporationID { get; set; }
        [ForeignKey("Account")]
        public int AccountID { get; set; }

        public virtual ApprovalCorporation ApprovalCorporation { get; set; }
        public virtual Account Account { get; set; }


    }

    public partial class ApprovalPartBox
    {
        public ApprovalPartBox()
        {
            this.ApprovalPartDocumentBox = new HashSet<ApprovalPartDocumentBox>();
        }
        [Key]
        public int ID { get; set; }
        [ForeignKey("ApprovalCorporation")]
        public int ApprovalCorporationID { get; set; }
        [ForeignKey("Department")]
        public int DepartmentID { get; set; }
        [CustomDisplayNameAttribute("부서명")]
        public string Name { get; set; }


        public virtual ApprovalCorporation ApprovalCorporation { get; set; }
        public virtual Department Department { get; set; }
        public virtual ICollection<ApprovalPartDocumentBox> ApprovalPartDocumentBox { get; set; }


    }

    public partial class ApprovalPartDocumentBox
    {
        public ApprovalPartDocumentBox()
        {
            this.ApprovalPartDocument = new HashSet<ApprovalPartDocument>();

        }
        [Key]
        public int ID { get; set; }
        [ForeignKey("ApprovalPartBox")]
        public int ApprovalPartBoxID { get; set; }
        [ForeignKey("ApprovalDocumentType")]
        public int DocumentTypeID { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("문서별 문서함")]
        public string Name { get; set; }

        public virtual ApprovalPartBox ApprovalPartBox { get; set; }
        public virtual ApprovalDocumentType ApprovalDocumentType { get; set; }
        public virtual ICollection<ApprovalPartDocument> ApprovalPartDocument { get; set; }


    }


    public partial class ApprovalDocumentType
    {
        public ApprovalDocumentType()
        {
            this.ApprovalForceAccount = new HashSet<ApprovalForceAccount>();
            this.ApprovalParallelAccount = new HashSet<ApprovalParallelAccount>();
            this.ApprovalDocument = new HashSet<ApprovalDocument>();
            this.ApprovalPartDocumentBox = new HashSet<ApprovalPartDocumentBox>();
            this.ApprovalAccountBox = new HashSet<ApprovalAccountBox>();
            this.ApprovalDepartmentBox = new HashSet<ApprovalDepartmentBox>();

            this.ApprovalLimitAmount = new HashSet<ApprovalLimitAmount>();

        }
        [Key]
        public int ID { get; set; }
        [ForeignKey("Account")]
        public int AccountID { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("보관년한")]
        public int KeepYear { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("문서종류명")]
        public string Name { get; set; }
        [CustomDisplayNameAttribute("정렬번호")]
        public int OrderNo { get; set; }
        [CustomDisplayNameAttribute("사용여부")]
        public bool StateFlag { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("문서 내용")]
        public string DocumentContent { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("짧은이름")]
        public string ShortName { get; set; }
        [CustomDisplayNameAttribute("문서번호")]
        public int DocumentNo { get; set; }
        [CustomDisplayNameAttribute("회사명")]
        public bool DNo1 { get; set; }
        [CustomDisplayNameAttribute("부서명")]
        public bool DNo2 { get; set; }
        [CustomDisplayNameAttribute("서식명")]
        public bool DNo3 { get; set; }
        [CustomDisplayNameAttribute("년도")]
        public bool DNo4 { get; set; }
        [CustomDisplayNameAttribute("월단위")]
        public bool DNo5 { get; set; }
        [CustomDisplayNameAttribute("구분자")]
        public int Separator { get; set; }//0:- 1:/ 2:. 3:없음[띄어쓰기]
        [CustomDisplayNameAttribute("서명여부")]
        public bool IsSign { get; set; }//0:결재, 1:서명
        [CustomDisplayNameAttribute("결재폼종류")]
        public int AppLineType { get; set; }//1:결재폼1, 2:결재폼2
        public int CustomType { get; set; }//1:경비기안서(일반,법인카드)
        public int SecurityType { get; set; }//0:일반 1:보안 2:비밀
        public bool IsFixed { get; set; }//강제 수정불가여부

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
        public virtual Account Account { get; set; }
        public virtual ICollection<ApprovalForceAccount> ApprovalForceAccount { get; set; }
        public virtual ICollection<ApprovalParallelAccount> ApprovalParallelAccount { get; set; }
        public virtual ICollection<ApprovalDocument> ApprovalDocument { get; set; }
        public virtual ICollection<ApprovalPartDocumentBox> ApprovalPartDocumentBox { get; set; }
        public virtual ICollection<ApprovalAccountBox> ApprovalAccountBox { get; set; }
        public virtual ICollection<ApprovalDepartmentBox> ApprovalDepartmentBox { get; set; }

        public virtual ICollection<ApprovalLimitAmount> ApprovalLimitAmount { get; set; }


    }
    public partial class ApprovalForceAccount
    {
        [Key]
        public int ID { get; set; }
        [ForeignKey("Account")]
        public int AccountID { get; set; }
        [ForeignKey("ApprovalDocumentType")]
        public int ApprovalDocumentTypeID { get; set; }
        public int OrderNo { get; set; }
        public int ApprovalType { get; set; }//5:결재완료 1:참조 2:합의 4:결재
        public int CorporationID { get; set; }//사업부별 결재라인 선택

        public virtual Account Account { get; set; }
        public virtual ApprovalDocumentType ApprovalDocumentType { get; set; }

    }
    public partial class ApprovalParallelAccount
    {
        [Key]
        public int ID { get; set; }
        [ForeignKey("Account")]
        public int AccountID { get; set; }
        [ForeignKey("ApprovalDocumentType")]
        public int ApprovalDocumentTypeID { get; set; }
        public int GroupID { get; set; }
        public bool IsForce { get; set; }// 1:필수, 0:일반
        public int CorporationID { get; set; }//사업부별 결재라인 선택

        public virtual Account Account { get; set; }
        public virtual ApprovalDocumentType ApprovalDocumentType { get; set; }

    }
    public partial class ApprovalSecurityType
    {
        public ApprovalSecurityType()
        {
            this.ApprovalSecurityTypeAccount = new HashSet<ApprovalSecurityTypeAccount>();
        }
        [Key]
        public int ID { get; set; }
        [CustomDisplayNameAttribute("권한종류")]
        public string Name { get; set; }
        public virtual ICollection<ApprovalSecurityTypeAccount> ApprovalSecurityTypeAccount { get; set; }

    }

    public partial class ApprovalSecurityTypeAccount
    {
        [Key]
        public int ID { get; set; }
        [ForeignKey("Account")]
        public int AccountID { get; set; }
        [ForeignKey("ApprovalSecurityType")]
        public int ApprovalSecurityTypeID { get; set; }
        [CustomDisplayNameAttribute("보안문서접근권한")]
        public bool IsSecurity { get; set; }
        public virtual Account Account { get; set; }
        public virtual ApprovalSecurityType ApprovalSecurityType { get; set; }

    }


}

