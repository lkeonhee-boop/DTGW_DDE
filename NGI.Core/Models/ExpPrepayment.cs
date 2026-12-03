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
    public partial class ExpPrepayment
    {
        public ExpPrepayment()
        {
            this.ExpAdjustmentPrepayment = new HashSet<ExpAdjustmentPrepayment>();
            this.ApprovalPrePayInfoHistory = new HashSet<ApprovalPrePayInfoHistory>();
            
        }
        [Key]
        public long ID { get; set; }
        [ForeignKey("ApprovalDocument")]
        public long ApprovalDocumentID { get; set; }
        [ForeignKey("Account")]
        public int UserID { get; set; }
        [ForeignKey("ExpStandRemark")]
        public int ExpStandRemarkID { get; set; }
        [ForeignKey("ExpAccount")]
        public int ExpAccountID { get; set; }
        [ForeignKey("ExpCurrency")]
        public int ExpCurrencyID { get; set; }
        [ForeignKey("ExpCostCenter")]
        public int ExpCostCenterID { get; set; }
        public string RequestReason { get; set; }
        public string Memo { get; set; }
        public decimal Amount { get; set; }
        public string BankName { get; set; }
        public string BankAccount { get; set; }
        public bool IsCash { get; set; }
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

        public virtual ApprovalDocument ApprovalDocument { get; set; }
        public virtual Account Account { get; set; }
        public virtual ExpStandRemark ExpStandRemark { get; set; }
        public virtual ExpAccount ExpAccount { get; set; }
        public virtual ExpCurrency ExpCurrency { get; set; }
        public virtual ExpCostCenter ExpCostCenter { get; set; }
        public virtual ICollection<ExpAdjustmentPrepayment> ExpAdjustmentPrepayment { get; set; }
        public virtual ICollection<ApprovalPrePayInfoHistory> ApprovalPrePayInfoHistory { get; set; }
        
    }

    

    public partial class ApprovalPrePayInfoHistory
    {
        [Key]
        public long ID { get; set; }
        [ForeignKey("ExpPrepayment")]
        public long ExpPrepaymentID { get; set; }
        [ForeignKey("Account")]
        public int AccountID { get; set; }
        public int ChangeData { get; set; }//1: 상태값변경, 2: 비고변경
        public DateTime RegDate { get; set; }
        public string PreData { get; set; }
        public string NextData { get; set; }
        public virtual ExpPrepayment ExpPrepayment { get; set; }
        public virtual Account Account { get; set; }

    }


    public partial class ExpPrepaymentTemp
    {
        [Key]
        public long ID { get; set; }
        [ForeignKey("ExpTempAccount")]
        public int TempAccountID { get; set; }
        [ForeignKey("Account")]
        public int UserID { get; set; }
        [ForeignKey("ExpStandRemark")]
        public int ExpStandRemarkID { get; set; }
        [ForeignKey("ExpAccount")]
        public int ExpAccountID { get; set; }
        [ForeignKey("ExpCurrency")]
        public int ExpCurrencyID { get; set; }
        [ForeignKey("ExpCostCenter")]
        public int ExpCostCenterID { get; set; }
        public string RequestReason { get; set; }
        public string Memo { get; set; }
        public decimal Amount { get; set; }
        public string BankName { get; set; }
        public string BankAccount { get; set; }
        public bool IsCash { get; set; }
        public Nullable<DateTime> AccountingDate { get; set; }//회계일자
        public Nullable<DateTime> DueDate { get; set; }//지급요청일
        public virtual ExpTempAccount ExpTempAccount { get; set; }
        public virtual Account Account { get; set; }
        public virtual ExpStandRemark ExpStandRemark { get; set; }
        public virtual ExpAccount ExpAccount { get; set; }
        public virtual ExpCurrency ExpCurrency { get; set; }
        public virtual ExpCostCenter ExpCostCenter { get; set; }
    }


    public partial class ExpTrafficTemp
    {
        public ExpTrafficTemp()
        {
            this.ExpTrafficEmpTemp = new HashSet<ExpTrafficEmpTemp>();

        }
        [Key]
        public long ID { get; set; }
        [ForeignKey("ExpTempAccount")]
        public int TempAccountID { get; set; }
        [ForeignKey("Account")]
        public int UserID { get; set; }              
        public string StartDate { get; set; }        
        public string EndDate { get; set; }
        public string StartPlace { get; set; }
        public string Destination { get; set; }
        public string Method { get; set; }
        public string FlightNumber { get; set; }
        public int PCnt { get; set; }        
        public int TrafficEmp { get; set; }
        public Decimal Mile { get; set; }
        public string Purpose { get; set; }
        public virtual ExpTempAccount ExpTempAccount { get; set; }        
        public virtual Account Account { get; set; }
        public virtual ICollection<ExpTrafficEmpTemp> ExpTrafficEmpTemp { get; set; }
    }

    public partial class ExpTrafficEmpTemp
    {
        [Key]
        public long ID { get; set; }
        [ForeignKey("ExpTrafficTemp")]
        public long ETrafficTempID { get; set; }
        [ForeignKey("Account")]
        public int AccountID { get; set; }
        public virtual ExpTrafficTemp ExpTrafficTemp { get; set; }
        public virtual Account Account { get; set; }
    }

    public partial class ExpTrafficAmtTemp
    {
        [Key]
        public long ID { get; set; }
        [ForeignKey("ExpTempAccount")]
        public int TempAccountID { get; set; }
        [ForeignKey("Account")]
        public int UserID { get; set; }
        public string TrafficType { get; set; }
        public string TrafficGbn { get; set; }
        public Decimal ExpTraffic { get; set; }
        public Decimal ExpHotel { get; set; }
        public Decimal ExpMeat { get; set; }
        public Decimal ExpPublic { get; set; }
        public Decimal ExpEtc { get; set; }
        public Decimal ExpTot { get; set; }
        public string ExpCurrency { get; set; }
        public string CardYn { get; set; }
        public string PreAmtYn { get; set; }
        public decimal PreAmt { get; set; }
        public string Remark { get; set; }
        public virtual ExpTempAccount ExpTempAccount { get; set; }
        public virtual Account Account { get; set; }

    }


    public partial class ExpTraffic
    {
        public ExpTraffic()
        {
            this.ExpTrafficEmp = new HashSet<ExpTrafficEmp>();

        }
        [Key]
        public long ID { get; set; }
        [ForeignKey("ApprovalDocument")]
        public long ApprovalDocumentID { get; set; }
        [ForeignKey("Account")]
        public int UserID { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string StartPlace { get; set; }
        public string Destination { get; set; }
        public string Method { get; set; }
        public string FlightNumber { get; set; }
        public int PCnt { get; set; }
        public int TrafficEmp { get; set; }
        public Decimal Mile { get; set; }
        public string Purpose { get; set; }
        public virtual ApprovalDocument ApprovalDocument { get; set; }
        public virtual Account Account { get; set; }
        public virtual ICollection<ExpTrafficEmp> ExpTrafficEmp { get; set; }
    }

    public partial class ExpTrafficEmp
    {
        [Key]
        public long ID { get; set; }
        [ForeignKey("ExpTraffic")]
        public long ETrafficID { get; set; }
        [ForeignKey("Account")]
        public int AccountID { get; set; }
        public virtual ExpTraffic ExpTraffic { get; set; }
        public virtual Account Account { get; set; }
    }

    public partial class ExpTrafficAmt
    {
        [Key]
        public long ID { get; set; }
        [ForeignKey("ApprovalDocument")]
        public long ApprovalDocumentID { get; set; }
        [ForeignKey("Account")]
        public int UserID { get; set; }
        public string TrafficType { get; set; }
        public string TrafficGbn { get; set; }
        public Decimal ExpTraffic { get; set; }
        public Decimal ExpHotel { get; set; }
        public Decimal ExpMeat { get; set; }
        public Decimal ExpPublic { get; set; }
        public Decimal ExpEtc { get; set; }
        public Decimal ExpTot { get; set; }
        public string ExpCurrency { get; set; }
        public string CardYn { get; set; }
        public string PreAmtYn { get; set; }
        public decimal PreAmt { get; set; }
        public string Remark { get; set; }
        public virtual ApprovalDocument ApprovalDocument { get; set; }
        public virtual Account Account { get; set; }

    }


    public partial class ExpAdjustmentPrepayment
    {
        [Key]
        public long ID { get; set; }
        [ForeignKey("ApprovalDocument")]
        public long ApprovalDocumentID { get; set; }
        [ForeignKey("ExpPrepayment")]
        public long PrepaymentID { get; set; }
        public int AdjustmentStatus { get; set; }

        public virtual ApprovalDocument ApprovalDocument { get; set; }
        public virtual ExpPrepayment ExpPrepayment { get; set; }
    }

    public partial class ExpAdjustment
    {

        [Key]
        public long ID { get; set; }
        [ForeignKey("ApprovalDocument")]
        public long ApprovalDocumentID { get; set; }
        [ForeignKey("ExpStandRemark")]
        public int ExpStandRemarkID { get; set; }
        [ForeignKey("ExpAccount")]
        public int ExpAccountID { get; set; }
        public string ExpMemo { get; set; }
        [ForeignKey("ExpCustomer")]
        public int ExpCustomerID { get; set; }
        public System.DateTime ExpDate { get; set; }
        [ForeignKey("ExpCurrency")]
        public int ExpCurrencyID { get; set; }
        public decimal SupplyAmt { get; set; }
        public decimal Vat { get; set; }
        public decimal TotalAmt { get; set; }
        [ForeignKey("ExpCostCenter")]
        public int ExpCostCenterID { get; set; }
        public string BankName { get; set; }
        public string BankAccount { get; set; }
        public Nullable<DateTime> AccountingDate { get; set; }//회계일자

        public virtual ApprovalDocument ApprovalDocument { get; set; }
        public virtual ExpAccount ExpAccount { get; set; }
        public virtual ExpCostCenter ExpCostCenter { get; set; }
        public virtual ExpCustomer ExpCustomer { get; set; }
        public virtual ExpStandRemark ExpStandRemark { get; set; }
        public virtual ExpCurrency ExpCurrency { get; set; }
    }


    public partial class ExpAdjustmentTemp
    {
        [Key]
        public long ID { get; set; }
        [ForeignKey("ExpTempAccount")]
        public int TempAccountID { get; set; }
        [ForeignKey("ExpStandRemark")]
        public int ExpStandRemarkID { get; set; }
        [ForeignKey("ExpAccount")]
        public int ExpAccountID { get; set; }
        public string ExpMemo { get; set; }
        [ForeignKey("ExpCustomer")]
        public int ExpCustomerID { get; set; }
        public System.DateTime ExpDate { get; set; }
        [ForeignKey("ExpCurrency")]
        public int ExpCurrencyID { get; set; }
        public decimal SupplyAmt { get; set; }
        public decimal Vat { get; set; }
        public decimal TotalAmt { get; set; }
        [ForeignKey("ExpCostCenter")]
        public int ExpCostCenterID { get; set; }
        public string BankName { get; set; }
        public string BankAccount { get; set; }
        public Nullable<DateTime> AccountingDate { get; set; }//회계일자

        public virtual ExpAccount ExpAccount { get; set; }
        public virtual ExpCostCenter ExpCostCenter { get; set; }
        public virtual ExpCustomer ExpCustomer { get; set; }
        public virtual ExpStandRemark ExpStandRemark { get; set; }
        public virtual ExpTempAccount ExpTempAccount { get; set; }
        public virtual ExpCurrency ExpCurrency { get; set; }
    }
}
