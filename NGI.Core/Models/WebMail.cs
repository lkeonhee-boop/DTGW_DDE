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
    public partial class WebMailBoxType
    {
        public WebMailBoxType()
        {
            this.WebMailBox = new HashSet<WebMailBox>();
        }

        [Key]
        public int ID { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("메일함타입명")]
        public string Name { get; set; }
        [CustomDisplayNameAttribute("사용자메일함여부")]
        public bool IsCustom { get; set; }
        [CustomDisplayNameAttribute("사용여부")]
        public bool StateFlag { get; set; }
        public string StateFlagStr
        {
            get
            {
                string s = _Language.Get("사용안함");
                if (StateFlag)
                {
                    s = _Language.Get("사용");
                }
                return s;
            }
        }

        public virtual ICollection<WebMailBox> WebMailBox { get; set; }

    }
    public partial class WebMailBox
    {
        public WebMailBox()
        {
            this.WebMail = new HashSet<WebMail>();
            this.WebMailBoxFilter = new HashSet<WebMailBoxFilter>();
        }

        [Key]
        public int ID { get; set; }
        [ForeignKey("Account")]
        public int AccountID { get; set; }
        [ForeignKey("WebMailBoxType")]
        public int MailBoxTypeID { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("메일함명")]
        public string Name { get; set; }
        [CustomDisplayNameAttribute("부모메일함")]
        public int ParentID { get; set; }
        [CustomDisplayNameAttribute("사용여부")]
        public bool StateFlag { get; set; }
        [CustomDisplayNameAttribute("정렬번호")]
        public int OrderNo { get; set; }
        public string StateFlagStr
        {
            get
            {
                string s = _Language.Get("사용안함");
                if (StateFlag)
                {
                    s = _Language.Get("사용");
                }
                return s;
            }
        }

        public virtual Account Account { get; set; }
        public virtual WebMailBoxType WebMailBoxType { get; set; }
        public virtual ICollection<WebMail> WebMail { get; set; }
        public virtual ICollection<WebMailBoxFilter> WebMailBoxFilter { get; set; }
    }

    public partial class WebMailBoxFilter
    {
        [Key]
        public int ID { get; set; }
        [ForeignKey("WebMailBox")]
        public int MailBoxID { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("이메일")]
        [EmailAddress]
        public string MailAddress { get; set; }
        public virtual WebMailBox WebMailBox { get; set; }
    }

    public partial class WebMailTag
    {
        public WebMailTag()
        {
            this.WebMailTagMark = new HashSet<WebMailTagMark>();
        }
        [Key]
        public int ID { get; set; }
        [ForeignKey("Account")]
        public int AccountID { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("메일태그명")]
        public string Name { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("태그칼라")]
        public string TagColor { get; set; }

        public virtual Account Account { get; set; }
        public virtual ICollection<WebMailTagMark> WebMailTagMark { get; set; }
    }
    public partial class WebMail
    {
        public WebMail()
        {
            this.WebMailTagMark = new HashSet<WebMailTagMark>();
            this.WebMailAttachment = new HashSet<WebMailAttachment>();
        }

        [Key]
        public long ID { get; set; }
        [ForeignKey("WebMailBox")]
        public int MailBoxID { get; set; }
        [CustomDisplayNameAttribute("메일고유ID")]
        public string MailID { get; set; }
        [CustomDisplayNameAttribute("보낸사람메일")]
        public string Sends { get; set; }
        [CustomDisplayNameAttribute("보낸사람")]
        public string SendName { get; set; }
        [CustomDisplayNameAttribute("받는사람메일주소")]
        public string Receives { get; set; }
        [CustomDisplayNameAttribute("참조메일주소")]
        public string CCs { get; set; }
        [CustomDisplayNameAttribute("숨은참조메일주소")]
        public string Bccs { get; set; }
        [CustomDisplayNameAttribute("메일제목")]
        public string Title { get; set; }
        [CustomDisplayNameAttribute("중요메일")]
        public int MailPriority { get; set; }//0,1,2
        [CustomDisplayNameAttribute("HTML여부")]
        public bool IsBodyHtml { get; set; }
        [CustomDisplayNameAttribute("메일내용")]
        public string Content { get; set; }
        [CustomDisplayNameAttribute("메일Text내용")]
        public string TextContent { get; set; }
        [CustomDisplayNameAttribute("양식저장여부")]
        public bool IsSaveTemporary { get; set; }//true면 양식저장, false 양식저장아닌 메일
        [CustomDisplayNameAttribute("받은메일여부")]
        public bool IsReceive { get; set; }//true면 받은메일, false 보낸메일
        [CustomDisplayNameAttribute("삭제여부")]
        public bool IsWaste { get; set; }//true면 휴지통
        [CustomDisplayNameAttribute("완전삭제여부")]
        public bool IsDelete { get; set; }//true면 첨부파일만 삭제 => 중복메일수령을 막기위해 필요
        [CustomDisplayNameAttribute("읽음여부")]
        public bool IsOpen { get; set; }
        [CustomDisplayNameAttribute("보낸일시")]
        public DateTime SendDate { get; set; }
        [CustomDisplayNameAttribute("받은일시")]
        public DateTime ReceiveDate { get; set; }
        [CustomDisplayNameAttribute("메일용량")]
        public long MailSize { get; set; }
        public virtual WebMailBox WebMailBox { get; set; }
        public virtual ICollection<WebMailTagMark> WebMailTagMark { get; set; }
        public virtual ICollection<WebMailAttachment> WebMailAttachment { get; set; }
    }
    public partial class WebMailTagMark
    {
        [Key]
        public int ID { get; set; }
        [ForeignKey("WebMailTag")]
        public int TagID { get; set; }
        [ForeignKey("WebMail")]
        public long MailID { get; set; }
        public virtual WebMailTag WebMailTag { get; set; }
        public virtual WebMail WebMail { get; set; }
    }

    public partial class WebMailAttachment
    {
        [Key]
        public long ID { get; set; }
        [ForeignKey("WebMail")]
        public long MailID { get; set; }
        [CustomDisplayNameAttribute("파일명")]
        public string FileName { get; set; }
        [CustomDisplayNameAttribute("파일경로")]
        public string FilePath { get; set; }
        [CustomDisplayNameAttribute("파일용량")]
        public long FileSize { get; set; }
        [CustomDisplayNameAttribute("본문포함여부")]
        public bool IncludeContent { get; set; }
        [CustomDisplayNameAttribute("대용량여부")]
        public bool IsBigData { get; set; }

        public virtual WebMail WebMail { get; set; }
    }
}
