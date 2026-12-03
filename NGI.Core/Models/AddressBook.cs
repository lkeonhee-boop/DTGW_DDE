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
    public partial class AddressEGroup
    {
        public AddressEGroup()
        {
            this.AddressEBook = new HashSet<AddressEBook>();
        }
        [Key]
        public int ID { get; set; }
        [ForeignKey("Account")]
        public int AccountID { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("그룹명")]
        public string GroupName { get; set; }
        [CustomDisplayNameAttribute("정렬번호")]
        public int OrderNo { get; set; }
        [CustomDisplayNameAttribute("사용여부")]
        public bool StateFlag { get; set; }

        public virtual ICollection<AddressEBook> AddressEBook { get; set; }
        public virtual Account Account { get; set; }
    }

    public partial class AddressEBook
    {
        [Key]
        public int ID { get; set; }
        [ForeignKey("AddressEGroup")]
        public int AddressEGroupID { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("이름")]
        public string Name { get; set; }
        [CustomDisplayNameAttribute("회사명")]
        public string CompanyName { get; set; }
        [CustomDisplayNameAttribute("부서명")]
        public string PartName { get; set; }
        [CustomDisplayNameAttribute("직급명")]
        public string Position { get; set; }
        [CustomDisplayNameAttribute("전화")]
        public string Phone { get; set; }
        [CustomDisplayNameAttribute("팩스")]
        public string Fax { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("휴대폰번호")]
        public string Mobile { get; set; }
        [CustomDisplayNameAttribute("이메일")]
        public string Email { get; set; }
        [CustomDisplayNameAttribute("우편번호")]
        public string PostCode { get; set; }
        [CustomDisplayNameAttribute("주소")]
        public string Address1 { get; set; }
        [CustomDisplayNameAttribute("상세주소")]
        public string Address2 { get; set; }

        public virtual AddressEGroup AddressEGroup { get; set; }
    }

    public partial class AddressSGroup
    {
        public AddressSGroup()
        {
            this.AddressSBook = new HashSet<AddressSBook>();
        }

        [Key]
        public int ID { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("그룹명")]
        public string GroupName { get; set; }
        [CustomDisplayNameAttribute("정렬번호")]
        public int OrderNo { get; set; }
        [CustomDisplayNameAttribute("사용여부")]
        public bool StateFlag { get; set; }

        public virtual ICollection<AddressSBook> AddressSBook { get; set; }
    }

    public partial class AddressSBook
    {
        [Key]
        public int ID { get; set; }
        [ForeignKey("AddressSGroup")]
        public int AddressSGroupID { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("이름")]
        public string Name { get; set; }
        [CustomDisplayNameAttribute("회사명")]
        public string CompanyName { get; set; }
        [CustomDisplayNameAttribute("부서명")]
        public string PartName { get; set; }
        [CustomDisplayNameAttribute("직급명")]
        public string Position { get; set; }
        [CustomDisplayNameAttribute("전화")]
        public string Phone { get; set; }
        [CustomDisplayNameAttribute("팩스")]
        public string Fax { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("휴대폰번호")]
        public string Mobile { get; set; }
        [CustomDisplayNameAttribute("이메일")]
        public string Email { get; set; }
        [CustomDisplayNameAttribute("우편번호")]
        public string PostCode { get; set; }
        [CustomDisplayNameAttribute("주소")]
        public string Address1 { get; set; }
        [CustomDisplayNameAttribute("상세주소")]
        public string Address2 { get; set; }
        [CustomDisplayNameAttribute("등록직원ID")]
        public int AccountID { get; set; }
        [CustomDisplayNameAttribute("등록일시")]
        public DateTime RegDate { get; set; }
        public virtual Account Account { get; set; }
        public virtual AddressSGroup AddressSGroup { get; set; }
    }

}
