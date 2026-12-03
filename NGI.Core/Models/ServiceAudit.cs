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
    public partial class ServiceAudit
    {
        public ServiceAudit()
        {
            this.ServiceAuditDetail = new HashSet<ServiceAuditDetail>();
        }
        [Key]
        public long ID { get; set; }
        [ForeignKey("Account")]
        public int AccountID { get; set; }
        [CustomDisplayNameAttribute("행위자")]
        public string Name { get; set; }
        [CustomDisplayNameAttribute("언제")]
        public DateTime WhenDate { get; set; }
        [CustomDisplayNameAttribute("어디서")]
        public string WhereString { get; set; }
        [CustomDisplayNameAttribute("무엇을")]
        public int DirectObject { get; set; }
        [CustomDisplayNameAttribute("행위")]
        public int Act { get; set; }
        [CustomDisplayNameAttribute("로그레벨")]
        public int LogLevel { get; set; }
        [CustomDisplayNameAttribute("IP주소")]
        public string IPAddress { get; set; }

        public virtual Account Account { get; set; }
        public virtual ICollection<ServiceAuditDetail> ServiceAuditDetail { get; set; }
    }

    public partial class ServiceAuditDetail
    {
        [Key]
        public long ID { get; set; }
        [ForeignKey("ServiceAudit")]
        public long ServiceAuditID { get; set; }
        [CustomDisplayNameAttribute("상세내용")]
        public string Detail { get; set; }
        [CustomDisplayNameAttribute("상세타입")]
        public int SaveType { get; set; }

        public virtual ServiceAudit ServiceAudit { get; set; }
    }
}
