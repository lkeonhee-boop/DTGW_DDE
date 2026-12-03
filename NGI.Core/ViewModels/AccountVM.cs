using NGI.Common.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.ViewModels
{
    public class AccountVM
    {
        public int ID { get; set; }
        public int DepartmentID { get; set; }
        public int PositionID { get; set; }
        public int AccountGroupID { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("직원명")]
        public string AccountName { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("이메일 / ID")]
        [EmailAddress]
        public string Email { get; set; }
        [CustomDisplayNameAttribute("보안 IP")]
        public string SecurityIP { get; set; }
        [CustomDisplayNameAttribute("사용여부")]
        public bool StateFlag { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("비밀키")]
        public string SecurityWord { get; set; }
        [CustomDisplayNameAttribute("사진경로")]
        public string ImagePath { get; set; }
        [CustomDisplayNameAttribute("사인이미지경로")]
        public string SignPath { get; set; }
        [CustomDisplayNameAttribute("성별")]
        public bool Gender { get; set; }
        [CustomDisplayNameAttribute("음/양력")]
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
        public bool IsSuperAdmin { get; set; }
        public string EmpCd { get; set; }
        public int AccessLevel { get; set; }
        public bool IsJDT { get; set; }
        public bool IsLTE { get; set; }
        public bool IsHCS { get; set; }
        public int DelegatorID { get; set; }
    }
}
