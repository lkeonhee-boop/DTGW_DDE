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
    public partial class CompanyMailType
    {
        public CompanyMailType()
        {
            this.CompanyMail = new HashSet<CompanyMail>();
            this.AccountEtcMail = new HashSet<AccountEtcMail>();
        }
        [Key]
        public int ID { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("메일서비스명")]
        public string Name { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("SMTP Domain")]
        public string SMTPDomain { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("POP Domain")]
        public string POPDomain { get; set; }
        [CustomDisplayNameAttribute("SSL 사용여부")]
        public bool IsSSL { get; set; }
        [CustomDisplayNameAttribute("보내는 PORT")]
        public int SendPort { get; set; }
        [CustomDisplayNameAttribute("받는 PORT")]
        public int ReceivePort { get; set; }
        [CustomDisplayNameAttribute("사용여부")]
        public bool StateFlag { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("메일회사로고")]
        public string LogoClass { get; set; }
        [CustomDisplayNameAttribute("메일계정아이디 타입")]//true : 이메일주소 전체, false : 앞쪽 아이디만
        public bool AccountType { get; set; }
        public string StateFlagStr
        {
            get
            {
                string s = _Language.Get("사용중지");
                switch (StateFlag)
                {
                    case true:
                        s = _Language.Get("사용");
                        break;
                    case false:
                        s = _Language.Get("사용중지");
                        break;
                }
                return s;
            }
        }

        public virtual ICollection<CompanyMail> CompanyMail { get; set; }
        public virtual ICollection<AccountEtcMail> AccountEtcMail { get; set; }

    }

    public partial class CompanyMail
    {
        [Key]
        public int ID { get; set; }
        [ForeignKey("CompanyMailType")]
        public int MailTypeID { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("전체메일용량(GB)")]
        public int LimitedCapacity { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("알림용량비율(%)")]
        [Range(50, 99, ErrorMessage = "50% ~ 99%값만 가능합니다")]
        public int NotificationCapacity { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("메일당 용량제한(MB)")]
        [Range(10, 1000, ErrorMessage = "10MB ~ 1000MB값만 가능합니다")]
        public int CapacityLimitPerCase { get; set; }
        public virtual CompanyMailType CompanyMailType { get; set; }
    }

    
}
