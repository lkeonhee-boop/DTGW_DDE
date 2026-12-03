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
    public partial class ResourceType
    {
        public ResourceType()
        {
            this.ResourceTarget = new HashSet<ResourceTarget>();
        }

        [Key]
        public int ID { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("자원분류명")]
        public string Name { get; set; }
        [CustomDisplayNameAttribute("표시아이콘")]
        public string IconClass { get; set; }
        [CustomDisplayNameAttribute("사용여부")]
        public bool StateFlag { get; set; }
        public string StateFlagStr
        {
            get
            {
                string s = _Language.Get("사용안함");
                if (StateFlag)
                {
                    s = _Language.Get("사용함");
                }
                return s;
            }
        }

        public virtual ICollection<ResourceTarget> ResourceTarget { get; set; }

    }

    public partial class ResourceTarget
    {
        public ResourceTarget()
        {
            this.ResourceDetail = new HashSet<ResourceDetail>();
            this.ResourceReservation = new HashSet<ResourceReservation>();
        }

        [Key]
        public int ID { get; set; }
        [ForeignKey("ResourceType")]
        public int ResourceTypeID { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("자원명")]
        public string Name { get; set; }
        [CustomDisplayNameAttribute("정렬번호")]
        public int OrderNo { get; set; }
        [CustomDisplayNameAttribute("사용여부")]
        public bool StateFlag { get; set; }
        public string StateFlagStr
        {
            get
            {
                string s = "사용안함";
                if (StateFlag)
                {
                    s = "사용함";
                }
                return s;
            }
        }

        public virtual ResourceType ResourceType { get; set; }
        public virtual ICollection<ResourceDetail> ResourceDetail { get; set; }
        public virtual ICollection<ResourceReservation> ResourceReservation { get; set; }
    }

    public partial class ResourceDetail
    {
        [Key]
        public int ID { get; set; }
        [ForeignKey("ResourceTarget")]
        public int ResourceTargetID { get; set; }
        [CustomDisplayNameAttribute("모델No")]
        public string ModelNo { get; set; }
        [CustomDisplayNameAttribute("이미지 경로")]
        public string ImagePath { get; set; }
        [CustomDisplayNameAttribute("구매일")]
        public DateTime? PurchaseDate { get; set; }
        [CustomDisplayNameAttribute("메모")]
        public string Memo { get; set; }
        [CustomDisplayNameAttribute("보험명")]
        public string InsuranceName { get; set; }
        [CustomDisplayNameAttribute("긴급연락처")]
        public string EmergencyContact { get; set; }
        [CustomDisplayNameAttribute("담당자")]
        public string ContactMan { get; set; }
        [CustomDisplayNameAttribute("보험시작일")]
        public DateTime? InsuranceStartDate { get; set; }
        [CustomDisplayNameAttribute("보험종료일")]
        public DateTime? InsuranceEndDate { get; set; }
        public virtual ResourceTarget ResourceTarget { get; set; }
    }

    public partial class ResourceReservation
    {
        [Key]
        public int ID { get; set; }
        [ForeignKey("ResourceTarget")]
        public int ResourceTargetID { get; set; }
        [ForeignKey("Account")]
        public int AccountID { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("예약시작일시")]
        public DateTime StartDate { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("예약종료일시")]
        public DateTime EndDate { get; set; }
        [CustomDisplayNameAttribute("하루종일여부")]
        public bool IsAllDay { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("예약내용")]
        public string Title { get; set; }

        public virtual ResourceTarget ResourceTarget { get; set; }
        public virtual Account Account { get; set; }

    }



}
