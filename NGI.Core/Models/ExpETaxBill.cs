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
    public partial class ExpETaxBill
    {
        public ExpETaxBill()
        {
            this.ApprovalETaxPayInfoHistory = new HashSet<ApprovalETaxPayInfoHistory>();
        }

        [Key]
        public long ID { get; set; }
        [ForeignKey("ApprovalDocument")]
        public long ApprovalDocumentID { get; set; }
        [ForeignKey("ExpTaxList")]
        public long ExpTaxListID { get; set; }
        [ForeignKey("ExpStandRemark")]
        public int ExpStandRemarkID { get; set; }
        [ForeignKey("ExpAccount")]
        public int ExpAccountID { get; set; }
        [ForeignKey("Account")]
        public int UserID { get; set; }
        public string Memo { get; set; }
        public decimal SupplyAmt { get; set; }
        public decimal Vat { get; set; }
        public decimal TotalAmt { get; set; }
        [ForeignKey("ExpCostCenter")]
        public int ExpCostCenterID { get; set; }
        public string BankName { get; set; }
        public string BankAccount { get; set; }
        public Nullable<DateTime> AccountingDate { get; set; }//회계일자
        public Nullable<DateTime> DueDate { get; set; }//지급요청일
        public int PayStatus { get; set; }//0 : 미지급, 1: 지급완료, 2:지급취소
        public string PayRemark { get; set; }
        public string PayStatusStr
        {
            get
            {
                string s = _Language.Get("미지급");
                switch (PayStatus)
                {
                    case 0:
                        s = _Language.Get("미지급");
                        break;
                    case 1:
                        s = _Language.Get("지급완료");
                        break;
                    case 2:
                        s = _Language.Get("지급취소");
                        break;
                }
                return s;
            }
        }

        public virtual ExpAccount ExpAccount { get; set; }
        public virtual ExpCostCenter ExpCostCenter { get; set; }
        public virtual Account Account { get; set; }
        public virtual ExpStandRemark ExpStandRemark { get; set; }
        public virtual ExpTaxList ExpTaxList { get; set; }
        public virtual ApprovalDocument ApprovalDocument { get; set; }
        public virtual ICollection<ApprovalETaxPayInfoHistory> ApprovalETaxPayInfoHistory { get; set; }
    }

    

    public partial class ApprovalETaxPayInfoHistory
    {
        [Key]
        public long ID { get; set; }
        [ForeignKey("ExpETaxBill")]
        public long ExpETaxBillID { get; set; }
        [ForeignKey("Account")]
        public int AccountID { get; set; }
        public int ChangeData { get; set; }//1: 상태값변경, 2: 비고변경
        public DateTime RegDate { get; set; }
        public string PreData { get; set; }
        public string NextData { get; set; }
        public virtual ExpETaxBill ExpETaxBill { get; set; }
        public virtual Account Account { get; set; }

    }

    public partial class ExpETaxBillTemp
    {
        [Key]
        public long ID { get; set; }
        [ForeignKey("ExpTempAccount")]
        public int TempAccountID { get; set; }
        [ForeignKey("ExpTaxList")]
        public long ExpTaxListID { get; set; }
        [ForeignKey("ExpStandRemark")]
        public int ExpStandRemarkID { get; set; }
        [ForeignKey("ExpAccount")]
        public int ExpAccountID { get; set; }
        [ForeignKey("Account")]
        public int UserID { get; set; }
        public string Memo { get; set; }
        public decimal SupplyAmt { get; set; }
        public decimal Vat { get; set; }
        public decimal TotalAmt { get; set; }
        [ForeignKey("ExpCostCenter")]
        public int ExpCostCenterID { get; set; }
        public string BankName { get; set; }
        public string BankAccount { get; set; }
        public Nullable<DateTime> AccountingDate { get; set; }//회계일자
        public Nullable<DateTime> DueDate { get; set; }//지급요청일
        public virtual ExpAccount ExpAccount { get; set; }
        public virtual ExpCostCenter ExpCostCenter { get; set; }
        public virtual Account Account { get; set; }
        public virtual ExpStandRemark ExpStandRemark { get; set; }
        public virtual ExpTaxList ExpTaxList { get; set; }
        public virtual ExpTempAccount ExpTempAccount { get; set; }
    }
}
