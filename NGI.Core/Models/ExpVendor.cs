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
    public partial class ExpVendor
    {
        [Key]
        public long ID { get; set; }
        [ForeignKey("ApprovalDocument")]
        public long ApprovalDocumentID { get; set; }
        public string InputText { get; set; }
        public int InputType { get; set; }//신청구분 신규:0 , 변경:2 , 중지:1
        [ForeignKey("ExpVendGroup")]
        public int VendGroupID { get; set; }
        public int DomesticCheck { get; set; }//국내:1, 국외:0 
        public string VendorName { get; set; }
        public string RepresentName { get; set; }
        public string BizReqno { get; set; }
        public string PhoneNo { get; set; }
        public string FaxNo { get; set; }
        public string AddressText { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        [ForeignKey("ExpCurrency")]
        public int CurrencyID { get; set; }
        public Nullable<int> CustomerID { get; set; }
        public string CreatedByBusinessArea { get; set; }
        public string CreatedByEmpl { get; set; }
        public int IsCheckVATNum { get; set; }
        public int IsHold { get; set; }
        public Nullable<int> BankCurrencyID { get; set; }
        public Nullable<int> BankgroupID { get; set; }
        public string AccountNum { get; set; }
        public string SwiftNo { get; set; }
        public string BankIban { get; set; }
        public string BankAccountOwner { get; set; }
        public string BankAddress { get; set; }
        public string ZipCode { get; set; }
        [ForeignKey("ExpRetailGroup")]
        public int RetailGroupID { get; set; }
        public string InputTypeStr
        {
            get
            {
                //신청구분 신규:0 , 변경:2 , 중지:1
                string s = _Language.Get("신규");
                switch (InputType) {
                    case 0:
                        s = _Language.Get("신규");
                        break;
                    case 1:
                        s = _Language.Get("중지");
                        break;
                    case 2:
                        s = _Language.Get("변경");
                        break;
                }
                return s;
            }
        }

        public string DomesticCheckStr
        {
            get
            {
                //국내:1, 국외:0 
                string s = _Language.Get("국내");
                switch (DomesticCheck)
                {
                    case 0:
                        s = _Language.Get("국외");
                        break;
                    case 1:
                        s = _Language.Get("국내");
                        break;
                }
                return s;
            }
        }
        
        public virtual ApprovalDocument ApprovalDocument { get; set; }
        public virtual ExpCurrency ExpCurrency { get; set; }
        public virtual ExpVendGroup ExpVendGroup { get; set; }
        public virtual ExpRetailGroup ExpRetailGroup { get; set; }
    }

    public partial class ExpVendorTemp
    {
        [Key]
        public long ID { get; set; }
        [ForeignKey("ExpTempAccount")]
        public int TempAccountID { get; set; }
        public string InputText { get; set; }
        public int InputType { get; set; }
        [ForeignKey("ExpVendGroup")]
        public int VendGroupID { get; set; }
        public int DomesticCheck { get; set; }
        public string VendorName { get; set; }
        public string RepresentName { get; set; }
        public string BizReqno { get; set; }
        public string PhoneNo { get; set; }
        public string FaxNo { get; set; }
        public string AddressText { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        [ForeignKey("ExpCurrency")]
        public int CurrencyID { get; set; }
        public Nullable<int> CustomerID { get; set; }
        public string CreatedByBusinessArea { get; set; }
        public string CreatedByEmpl { get; set; }
        public int IsCheckVATNum { get; set; }
        public int IsHold { get; set; }
        public Nullable<int> BankCurrencyID { get; set; }
        public Nullable<int> BankgroupID { get; set; }
        public string AccountNum { get; set; }
        public string SwiftNo { get; set; }
        public string BankIban { get; set; }
        public string BankAccountOwner { get; set; }
        public string BankAddress { get; set; }
        public string ZipCode { get; set; }
        [ForeignKey("ExpRetailGroup")]
        public int RetailGroupID { get; set; }

        public virtual ExpTempAccount ExpTempAccount { get; set; }
        public virtual ExpCurrency ExpCurrency { get; set; }
        public virtual ExpVendGroup ExpVendGroup { get; set; }
        public virtual ExpRetailGroup ExpRetailGroup { get; set; }
        
    }

    public partial class ExpRetailGroup {
        public ExpRetailGroup()
        {
            this.ExpCustomer = new HashSet<ExpCustomer>();
            this.ExpVendor = new HashSet<ExpVendor>();
            this.ExpVendorTemp = new HashSet<ExpVendorTemp>();
        }

        [Key]
        public int ID { get; set; }
        public string DataArea { get; set; }
        public string Lineofbusinessid { get; set; }
        public string Description { get; set; }


        public virtual ICollection<ExpCustomer> ExpCustomer { get; set; }
        public virtual ICollection<ExpVendor> ExpVendor { get; set; }
        public virtual ICollection<ExpVendorTemp> ExpVendorTemp { get; set; }
    }

}
