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
    public partial class Survey
    {
        public Survey()
        {
            this.SurveyQuestion = new HashSet<SurveyQuestion>();
            this.SurveyAccount = new HashSet<SurveyAccount>();
            this.SurveyAttachment = new HashSet<SurveyAttachment>();
        }
        [Key]
        public int ID { get; set; }
        [ForeignKey("Account")]
        public int AccountID { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("설문제목")]
        public string Subject { get; set; }
        [CustomDisplayNameAttribute("설문내용")]
        public string SurveyDesc { get; set; }//HTML 설문조사의 목적등을 자유롭게 기술
        [CustomDisplayNameAttribute("등록일시")]
        public DateTime RegDate { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("설문시작일시")]
        public DateTime StartDate { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("설문종료일시")]
        public DateTime EndDate { get; set; }
        [CustomDisplayNameAttribute("설문종료여부")]
        public bool StateFlag { get; set; }
        [CustomDisplayNameAttribute("전체직원참여여부")]
        public bool IsParticipateAll { get; set; }//전체참여 여부
        [CustomDisplayNameAttribute("설문결과열람여부")]
        public bool IsOpenView { get; set; }//설문조사 결과를 전체오픈할건지 여부
        [CustomDisplayNameAttribute("익명설문여부")]
        public bool IsAnonymous { get; set; }//익명 참여여부
        public string StateFlagStr
        {
            get
            {
                string s = _Language.Get("설문종료");
                if (StateFlag)
                {
                    s = _Language.Get("설문진행중");
                }
                return s;
            }
        }

        public virtual Account Account { get; set; }
        public virtual ICollection<SurveyQuestion> SurveyQuestion { get; set; }
        public virtual ICollection<SurveyAccount> SurveyAccount { get; set; }
        public virtual ICollection<SurveyAttachment> SurveyAttachment { get; set; }
        public virtual ICollection<SurveyViewAccount> SurveyViewAccount { get; set; }

    }

    public partial class SurveyQuestion
    {
        public SurveyQuestion()
        {
            this.SurveyExample = new HashSet<SurveyExample>();
            this.SurveySubjectiveAnswer = new HashSet<SurveySubjectiveAnswer>();
        }

        [Key]
        public int ID { get; set; }
        [ForeignKey("Survey")]
        public int SurveyID { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("설문")]
        public string Question { get; set; }//질문 HTML형식
        [CustomDisplayNameAttribute("주관식여부")]
        public bool IsSubjectiveQuestion { get; set; }//주관식 문제인지 여부
        [CustomDisplayNameAttribute("정렬번호")]
        public int OrderNo { get; set; }//문제 노출순서
        public virtual Survey Survey { get; set; }
        public virtual ICollection<SurveyExample> SurveyExample { get; set; }
        public virtual ICollection<SurveySubjectiveAnswer> SurveySubjectiveAnswer { get; set; }
    }

    public partial class SurveySubjectiveAnswer
    {
        [Key]
        public int ID { get; set; }
        [ForeignKey("SurveyQuestion")]
        public int SurveyQuestionID { get; set; }
        [ForeignKey("SurveyAccount")]
        public int SurveyAccountID { get; set; }
        [CustomDisplayNameAttribute("주관식 답변")]
        public string SubjectiveAnswer { get; set; }//주관식 답변
        public virtual SurveyQuestion SurveyQuestion { get; set; }
        public virtual SurveyAccount SurveyAccount { get; set; }
    }

    public partial class SurveyExample
    {
        public SurveyExample()
        {
            this.SurveyAnswer = new HashSet<SurveyAnswer>();
        }
        [Key]
        public int ID { get; set; }
        [ForeignKey("SurveyQuestion")]
        public int SurveyQuestionID { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("설문항목")]
        public string Example { get; set; }
        [CustomDisplayNameAttribute("주관식형항목여부")]
        public bool IsSubjectiveExample { get; set; }
        [CustomDisplayNameAttribute("정렬번호")]
        public int OrderNo { get; set; }
        public virtual SurveyQuestion SurveyQuestion { get; set; }
        public virtual ICollection<SurveyAnswer> SurveyAnswer { get; set; }
    }

    public partial class SurveyAnswer
    {
        [Key]
        public int ID { get; set; }
        [ForeignKey("SurveyExample")]
        public int SurveyExampleID { get; set; }
        [ForeignKey("SurveyAccount")]
        public int SurveyAccountID { get; set; }
        [CustomDisplayNameAttribute("객관식설문 주관형답변")]
        public string SubjectiveAnswer { get; set; }//객관식문제 보기중 => 기타 : 주관식입력을 받을때
        public virtual SurveyExample SurveyExample { get; set; }
        public virtual SurveyAccount SurveyAccount { get; set; }
    }

    public partial class SurveyAccount
    {
        public SurveyAccount()
        {
            this.SurveyAnswer = new HashSet<SurveyAnswer>();
            this.SurveySubjectiveAnswer = new HashSet<SurveySubjectiveAnswer>();
        }
        [Key]
        public int ID { get; set; }
        [ForeignKey("Survey")]
        public int SurveyID { get; set; }
        [ForeignKey("Account")]
        public int AccountID { get; set; }
        [CustomDisplayNameAttribute("설문참여여부")]
        public bool IsParticipate { get; set; }
        public virtual Survey Survey { get; set; }
        public virtual Account Account { get; set; }
        public virtual ICollection<SurveyAnswer> SurveyAnswer { get; set; }
        public virtual ICollection<SurveySubjectiveAnswer> SurveySubjectiveAnswer { get; set; }
    }

    public partial class SurveyViewAccount
    {
        [Key]
        public int ID { get; set; }
        [ForeignKey("Survey")]
        public int SurveyID { get; set; }
        [ForeignKey("Account")]
        public int AccountID { get; set; }

        public virtual Account Account { get; set; }
        public virtual Survey Survey { get; set; }
    }

    public partial class SurveyAttachment
    {
        [Key]
        public int ID { get; set; }
        [ForeignKey("Survey")]
        public int SurveyID { get; set; }
        [CustomDisplayNameAttribute("파일명")]
        public string FileName { get; set; }
        [CustomDisplayNameAttribute("파일경로")]
        public string FilePath { get; set; }
        [CustomDisplayNameAttribute("파일용량")]
        public long FileSize { get; set; }
        [CustomDisplayNameAttribute("본문포함여부")]
        public bool IncludeContent { get; set; }
        public virtual Survey Survey { get; set; }
    }

}
