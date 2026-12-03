using NGI.Common.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.ViewModels
{
    public class ResourceVM
    {
        public int ID { get; set; }
        public int ResourceTypeID { get; set; }
        public int ResourceDetailID { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("자원명")]
        public string Name { get; set; }
        [CustomDisplayNameAttribute("사용여부")]
        public bool StateFlag { get; set; }
        [CustomDisplayNameAttribute("이미지경로")]
        public string ImagePath { get; set; }
        [CustomDisplayNameAttribute("모델No")]
        public string ModelNo { get; set; }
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
        public bool DetailChk { get; set; }
        public bool InsuranceChk { get; set; }
    }
}
