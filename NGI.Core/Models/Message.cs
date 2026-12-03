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
    public partial class Message
    {
        public Message()
        {
            this.MessageAccount = new HashSet<MessageAccount>();
            this.MessageAttachment = new HashSet<MessageAttachment>();
        }

        [Key]
        public long ID { get; set; }
        [ForeignKey("Account")]
        public int AccountID { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("쪽지내용")]
        public string Content { get; set; }
        [CustomDisplayNameAttribute("임시저장")]
        public bool SaveTemporary { get; set; }
        [CustomDisplayNameAttribute("삭제여부")]
        public bool IsDelete { get; set; }
        [CustomDisplayNameAttribute("보낸일시")]
        public DateTime SendDate { get; set; }
        public virtual Account Account { get; set; }

        public virtual ICollection<MessageAccount> MessageAccount { get; set; }
        public virtual ICollection<MessageAttachment> MessageAttachment { get; set; }

    }

    public partial class MessageAccount
    {
        [Key]
        public long ID { get; set; }
        [ForeignKey("Message")]
        public long MessageID { get; set; }
        [ForeignKey("Account")]
        public int AccountID { get; set; }
        [CustomDisplayNameAttribute("읽은여부")]
        public bool IsRead { get; set; }
        [CustomDisplayNameAttribute("삭제여부")]
        public bool IsDelete { get; set; }
        [CustomDisplayNameAttribute("읽은일시")]
        public DateTime ReadDate { get; set; }

        public virtual Message Message { get; set; }
        public virtual Account Account { get; set; }
    }


    public partial class MessageAttachment
    {
        [Key]
        public long ID { get; set; }
        [ForeignKey("Message")]
        public long MessageID { get; set; }
        [CustomDisplayNameAttribute("파일명")]
        public string FileName { get; set; }
        [CustomDisplayNameAttribute("파일경로")]
        public string FilePath { get; set; }
        [CustomDisplayNameAttribute("파일용량")]
        public long FileSize { get; set; }
        [CustomDisplayNameAttribute("본문포함여부")]
        public bool IncludeContent { get; set; }

        public virtual Message Message { get; set; }
    }

}
