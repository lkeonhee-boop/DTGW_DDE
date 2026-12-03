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
    public partial class ExpTaxList
    {
        public ExpTaxList()
        {
            this.ExpTaxBill = new HashSet<ExpTaxBill>();
            this.ExpTaxBillTemp = new HashSet<ExpTaxBillTemp>();
            this.ExpETaxBill = new HashSet<ExpETaxBill>();
            this.ExpETaxBillTemp = new HashSet<ExpETaxBillTemp>();
            
        }

        [Key]
        public long ID { get; set; }
        public string InvoicerCorpNum { get; set; }
        public string InvoicerCEOName { get; set; }
        public string NTSSendKey { get; set; }
        public DateTime IssueDT { get; set; }
        public Nullable<int> ExpCurrencyID { get; set; }
        public Nullable<decimal> ExpRate { get; set; }
        public string ItemName { get; set; }
        public decimal SupplyAmt { get; set; }
        public decimal Vat { get; set; }
        public decimal TotalAmt { get; set; }
        public string InvoicerCorpName { get; set; }
        public string InvoicerEmail { get; set; }
        public Nullable<int> ExpCustomerID { get; set; }
        public int TaxStatus { get; set; }//10:미작성, 20:진행중, 30:완료
        public string NTSSendDT { get; set; }
        public string WriteDate { get; set; }
        public string ModifyCode { get; set; }
        public int TaxType { get; set; }
        public string TaxTypeName { get; set; }
        public Nullable<int> PurposeType { get; set; }
        public string InvoicerTaxRegID { get; set; }
        public string InvoicerAddr { get; set; }
        public string InvoicerBizType { get; set; }
        public string InvoicerBizClass { get; set; }
        public string InvoicerContactName { get; set; }
        public string InvoiceeCorpNum { get; set; }
        public string InvoiceeTaxRegID { get; set; }
        public string InvoiceeCorpName { get; set; }
        public string InvoiceeCEOName { get; set; }
        public string InvoiceeAddr { get; set; }
        public string InvoiceeBizType { get; set; }
        public string InvoiceeBizClass { get; set; }
        public string InvoiceeContactName { get; set; }
        public string InvoiceeEmail { get; set; }
        public string BrokerCorpNum { get; set; }
        public string BrokerTaxRegID { get; set; }
        public string BrokerCorpName { get; set; }
        public string BrokerCEOName { get; set; }
        public string BrokerAddr { get; set; }
        public string BrokerBizType { get; set; }
        public string BrokerBizClass { get; set; }
        public string BrokerContactName { get; set; }
        public string BrokerEmail { get; set; }
        public string AmountTotal { get; set; }
        public string TaxTotal { get; set; }
        public string TotalAmount { get; set; }
        public string Cash { get; set; }
        public string ChkBill { get; set; }
        public string Note { get; set; }
        public string Credit { get; set; }
        public string Remark1 { get; set; }
        public string Remark2 { get; set; }
        public string Remark3 { get; set; }
        public string CorpNum { get; set; }
        public string TaxRegID { get; set; }
        public string CorpName { get; set; }
        public string CEOName { get; set; }
        public DateTime WriteDateTime { get; set; }
        public string TaxStatusStr
        {
            get
            {
                //10:미작성, 20:진행중, 30:완료
                string s = _Language.Get("미작성");
                switch (TaxStatus) {
                    case 10:
                        s = _Language.Get("미작성");
                        break;
                    case 20:
                        s = _Language.Get("진행중");
                        break;
                    case 30:
                        s = _Language.Get("완료");
                        break;
                    case 60:
                        s = _Language.Get("임시저장");
                        break;
                    case 70:
                        s = _Language.Get("반려");
                        break;
                }

                return s;
            }
        }
        public string InvoicerCorpNumSe { get; set; }

        public virtual ICollection<ExpTaxBill> ExpTaxBill { get; set; }
        public virtual ICollection<ExpTaxBillTemp> ExpTaxBillTemp { get; set; }
        public virtual ICollection<ExpETaxBill> ExpETaxBill { get; set; }
        public virtual ICollection<ExpETaxBillTemp> ExpETaxBillTemp { get; set; }

        
    }

    public partial class ExpCustomerTaxBill
    {
        public ExpCustomerTaxBill()
        {
            this.ApprovalCustomerTaxPayInfoHistory = new HashSet<ApprovalCustomerTaxPayInfoHistory>();
        }

        [Key]
        public long ID { get; set; }
        [ForeignKey("ApprovalDocument")]
        public long ApprovalDocumentID { get; set; }
        [ForeignKey("ExpStandRemark")]
        public int ExpStandRemarkID { get; set; }
        [ForeignKey("ExpAccount")]
        public int ExpAccountID { get; set; }
        [ForeignKey("ExpCustomer")]
        public int ExpCustomerID { get; set; }
        public string Memo { get; set; }
        public decimal SupplyAmt { get; set; }
        public decimal Vat { get; set; }
        public decimal TotalAmt { get; set; }
        public string ExpSector { get; set; }//업종
        public System.DateTime PublicationDate { get; set; }
        public string NTSSendKey { get; set; }
        [ForeignKey("ExpCostCenter")]
        public int ExpCostCenterID { get; set; }
        [ForeignKey("ExpCurrency")]
        public int ExpCurrencyID { get; set; }
        public decimal ExchangeRate { get; set; }
        public decimal ExchangeAmt { get; set; }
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
        public virtual ExpAccount ExpAccount { get; set; }
        public virtual ExpCustomer ExpCustomer { get; set; }
        public virtual ExpStandRemark ExpStandRemark { get; set; }
        public virtual ExpCostCenter ExpCostCenter { get; set; }
        public virtual ExpCurrency ExpCurrency { get; set; }
        public virtual ICollection<ApprovalCustomerTaxPayInfoHistory> ApprovalCustomerTaxPayInfoHistory { get; set; }
        
    }

    
    public partial class ApprovalCustomerTaxPayInfoHistory
    {
        [Key]
        public long ID { get; set; }
        [ForeignKey("ExpCustomerTaxBill")]
        public long ExpCustomerTaxBillID { get; set; }
        [ForeignKey("Account")]
        public int AccountID { get; set; }
        public int ChangeData { get; set; }//1: 상태값변경, 2: 비고변경
        public DateTime RegDate { get; set; }
        public string PreData { get; set; }
        public string NextData { get; set; }
        public virtual ExpCustomerTaxBill ExpCustomerTaxBill { get; set; }
        public virtual Account Account { get; set; }

    }

    public partial class ExpTaxBill
    {
        public ExpTaxBill()
        {
            this.ApprovalTaxPayInfoHistory = new HashSet<ApprovalTaxPayInfoHistory>();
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
        [ForeignKey("ExpCustomer")]
        public int ExpCustomerID { get; set; }
        public string Memo { get; set; }
        public decimal SupplyAmt { get; set; }
        public decimal Vat { get; set; }
        public decimal TotalAmt { get; set; }
        [ForeignKey("ExpCostCenter")]
        public int ExpCostCenterID { get; set; }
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
        public virtual ExpAccount ExpAccount { get; set; }
        public virtual ExpCustomer ExpCustomer { get; set; }
        public virtual ExpStandRemark ExpStandRemark { get; set; }
        public virtual ExpTaxList ExpTaxList { get; set; }
        public virtual ExpCostCenter ExpCostCenter { get; set; }
        public virtual ICollection<ApprovalTaxPayInfoHistory> ApprovalTaxPayInfoHistory { get; set; }
        
    }

    

    public partial class ApprovalTaxPayInfoHistory
    {
        [Key]
        public long ID { get; set; }
        [ForeignKey("ExpTaxBill")]
        public long ExpTaxBillID { get; set; }
        [ForeignKey("Account")]
        public int AccountID { get; set; }
        public int ChangeData { get; set; }//1: 상태값변경, 2: 비고변경
        public DateTime RegDate { get; set; }
        public string PreData { get; set; }
        public string NextData { get; set; }
        public virtual ExpTaxBill ExpTaxBill { get; set; }
        public virtual Account Account { get; set; }

    }

    public partial class ExpCustomerTaxBillTemp
    {
        [Key]
        public long ID { get; set; }
        [ForeignKey("ExpTempAccount")]
        public int TempAccountID { get; set; }
        [ForeignKey("ExpStandRemark")]
        public int ExpStandRemarkID { get; set; }
        [ForeignKey("ExpAccount")]
        public int ExpAccountID { get; set; }
        [ForeignKey("ExpCustomer")]
        public int ExpCustomerID { get; set; }
        public string Memo { get; set; }
        public decimal SupplyAmt { get; set; }
        public decimal Vat { get; set; }
        public decimal TotalAmt { get; set; }
        public string ExpSector { get; set; }
        public System.DateTime PublicationDate { get; set; }
        public string NTSSendKey { get; set; }
        [ForeignKey("ExpCostCenter")]
        public int ExpCostCenterID { get; set; }
        [ForeignKey("ExpCurrency")]
        public int ExpCurrencyID { get; set; }
        public decimal ExchangeRate { get; set; }
        public decimal ExchangeAmt { get; set; }
        public Nullable<DateTime> AccountingDate { get; set; }//회계일자
        public Nullable<DateTime> DueDate { get; set; }//지급요청일

        public virtual ExpAccount ExpAccount { get; set; }
        public virtual ExpCustomer ExpCustomer { get; set; }
        public virtual ExpStandRemark ExpStandRemark { get; set; }
        public virtual ExpTempAccount ExpTempAccount { get; set; }
        public virtual ExpCostCenter ExpCostCenter { get; set; }
        public virtual ExpCurrency ExpCurrency { get; set; }
    }

    public partial class ExpTaxBillTemp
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
        [ForeignKey("ExpCustomer")]
        public int ExpCustomerID { get; set; }
        public string Memo { get; set; }
        public decimal SupplyAmt { get; set; }
        public decimal Vat { get; set; }
        public decimal TotalAmt { get; set; }
        [ForeignKey("ExpCostCenter")]
        public int ExpCostCenterID { get; set; }
        public Nullable<DateTime> AccountingDate { get; set; }//회계일자
        public Nullable<DateTime> DueDate { get; set; }//지급요청일
        public virtual ExpAccount ExpAccount { get; set; }
        public virtual ExpCustomer ExpCustomer { get; set; }
        public virtual ExpStandRemark ExpStandRemark { get; set; }
        public virtual ExpTaxList ExpTaxList { get; set; }
        public virtual ExpTempAccount ExpTempAccount { get; set; }
        public virtual ExpCostCenter ExpCostCenter { get; set; }
    }

    public partial class ExpApprovalCostCenter {
        [Key]
        public long ID { get; set; }
        [ForeignKey("ApprovalDocument")]
        public long ApprovalDocumentID { get; set; }
        [ForeignKey("ExpCostCenter")]
        public int ExpCostCenterID { get; set; }
        public virtual ApprovalDocument ApprovalDocument { get; set; }
        public virtual ExpCostCenter ExpCostCenter { get; set; }
    }

}
