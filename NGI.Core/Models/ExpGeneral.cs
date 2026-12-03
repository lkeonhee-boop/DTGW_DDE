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
    public partial class ExpTempAccount
    {
        public ExpTempAccount()
        {
            this.ExpTaxBillTemp = new HashSet<ExpTaxBillTemp>();
            this.ExpCustomerTaxBillTemp = new HashSet<ExpCustomerTaxBillTemp>();
            this.ExpGeneralCardTemp = new HashSet<ExpGeneralCardTemp>();
            this.ExpGeneralTemp = new HashSet<ExpGeneralTemp>();
            this.ExpPurchaseRequestTemp = new HashSet<ExpPurchaseRequestTemp>();
            this.ExpVendorTemp = new HashSet<ExpVendorTemp>();
            this.ExpETaxBillTemp = new HashSet<ExpETaxBillTemp>();
            this.ExpPrepaymentTemp = new HashSet<ExpPrepaymentTemp>();
            this.ExpTrafficTemp = new HashSet<ExpTrafficTemp>();
            this.ExpTrafficAmtTemp = new HashSet<ExpTrafficAmtTemp>();
            this.ExpSeparateHeadTemp = new HashSet<ExpSeparateHeadTemp>();
            this.ExpSeparateFinancialPositionTemp = new HashSet<ExpSeparateFinancialPositionTemp>();
            this.ExpAdjustmentTemp = new HashSet<ExpAdjustmentTemp>();
        }
        [Key]
        public int ID { get; set; }
        [ForeignKey("Account")]
        public int AccountID { get; set; }
        public int TempType { get; set; }//0:경비일반입력 Temp, 1: 경비카드입력 Temp

        public virtual Account Account { get; set; }
        public virtual ICollection<ExpGeneralCardTemp> ExpGeneralCardTemp { get; set; }
        public virtual ICollection<ExpGeneralTemp> ExpGeneralTemp { get; set; }
        public virtual ICollection<ExpPurchaseRequestTemp> ExpPurchaseRequestTemp { get; set; }
        public virtual ICollection<ExpVendorTemp> ExpVendorTemp { get; set; }
        public virtual ICollection<ExpETaxBillTemp> ExpETaxBillTemp { get; set; }
        public virtual ICollection<ExpPrepaymentTemp> ExpPrepaymentTemp { get; set; }
        public virtual ICollection<ExpTrafficTemp> ExpTrafficTemp { get; set; }
        public virtual ICollection<ExpTrafficAmtTemp> ExpTrafficAmtTemp { get; set; }
        public virtual ICollection<ExpSeparateHeadTemp> ExpSeparateHeadTemp { get; set; }
        public virtual ICollection<ExpSeparateFinancialPositionTemp> ExpSeparateFinancialPositionTemp { get; set; }
        public virtual ICollection<ExpAdjustmentTemp> ExpAdjustmentTemp { get; set; }
        public virtual ICollection<ExpTaxBillTemp> ExpTaxBillTemp { get; set; }
        public virtual ICollection<ExpCustomerTaxBillTemp> ExpCustomerTaxBillTemp { get; set; }


    }

    public partial class ExpGeneralTemp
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
        public string ExpRemark { get; set; }//비고
        [ForeignKey("ExpCustomer")]
        public int ExpCustomerID { get; set; }
        public System.DateTime ExpDate { get; set; }
        [ForeignKey("ExpCurrency")]
        public int ExpCurrencyID { get; set; }
        public decimal ExchangeRate { get; set; }
        public decimal ExchangeAmt { get; set; }
        public decimal SupplyAmt { get; set; }
        public decimal Vat { get; set; }
        public decimal TotalAmt { get; set; }
        public Nullable<System.DateTime> AppDate { get; set; }
        [ForeignKey("ExpCostCenter")]
        public int ExpCostCenterID { get; set; }
        public string BankName { get; set; }
        public string BankAccount { get; set; }
        public Nullable<DateTime> AccountingDate { get; set; }
        public Nullable<DateTime> DueDate { get; set; }//지급요청일

        public virtual Account Account { get; set; }
        public virtual ExpAccount ExpAccount { get; set; }
        public virtual ExpCostCenter ExpCostCenter { get; set; }
        public virtual ExpCurrency ExpCurrency { get; set; }
        public virtual ExpCustomer ExpCustomer { get; set; }
        public virtual ExpStandRemark ExpStandRemark { get; set; }
        public virtual ExpTempAccount ExpTempAccount { get; set; }
    }

    public partial class ExpGeneralCardTemp
    {
        public ExpGeneralCardTemp()
        {
            this.ExpGeneralCardDetailTemp = new HashSet<ExpGeneralCardDetailTemp>();
        }

        [Key]
        public long ID { get; set; }
        [ForeignKey("ExpTempAccount")]
        public int TempAccountID { get; set; }
        public int ExpInputType { get; set; }
        [ForeignKey("ExpCardApvList")]
        public long ExpCardApvListID { get; set; }
        public decimal SupplyAmt { get; set; }
        public decimal Vat { get; set; }
        public decimal TotalAmt { get; set; }
        public Nullable<DateTime> AccountingDate { get; set; }//회계일자
        public Nullable<DateTime> DueDate { get; set; }//지급요청일

        public virtual ExpCardApvList ExpCardApvList { get; set; }
        public virtual ExpTempAccount ExpTempAccount { get; set; }
        public virtual ICollection<ExpGeneralCardDetailTemp> ExpGeneralCardDetailTemp { get; set; }
    }

    public partial class ExpGeneralCardDetailTemp
    {
        [Key]
        public long ID { get; set; }
        [ForeignKey("ExpGeneralCardTemp")]
        public long GeneralCardTempID { get; set; }
        [ForeignKey("Account")]
        public int UserID { get; set; }
        [ForeignKey("ExpStandRemark")]
        public int ExpStandRemarkID { get; set; }
        [ForeignKey("ExpAccount")]
        public int ExpAccountID { get; set; }
        public string ExpRemark { get; set; }
        public decimal SupplyAmt { get; set; }
        public decimal Vat { get; set; }
        public decimal TotalAmt { get; set; }
        [ForeignKey("ExpCostCenter")]
        public int ExpCostCenterID { get; set; }

        public virtual Account Account { get; set; }
        public virtual ExpAccount ExpAccount { get; set; }
        public virtual ExpCostCenter ExpCostCenter { get; set; }
        public virtual ExpGeneralCardTemp ExpGeneralCardTemp { get; set; }
        public virtual ExpStandRemark ExpStandRemark { get; set; }
    }

    public partial class ExpCardMerch
    {
        [Key]
        public long ID { get; set; }
        [ForeignKey("ExpCardApvList")]
        public long ExpCardApvListID { get; set; }
        public string MerchBizNo { get; set; }
        public string MerchName { get; set; }
        public string MerchOwnerName { get; set; }
        public string MerchZipcode { get; set; }
        public string MerchAddr1 { get; set; }
        public string MerchAddr2 { get; set; }
        public string MerchTel { get; set; }
        public string DataArea { get; set; }
        public string IF_RESULT { get; set; }
        public string AccountNum { get; set; }
        public string BusinessArea { get; set; }
        public string Currency { get; set; }
        public string EmpCd { get; set; }
        public System.DateTime RegitDate { get; set; }

        public virtual ExpCardApvList ExpCardApvList { get; set; }
    }

    public partial class ExpCardApvList
    {
        public ExpCardApvList()
        {
            this.ExpCardMerch = new HashSet<ExpCardMerch>();
            this.ExpGeneralCard = new HashSet<ExpGeneralCard>();
            this.ExpGeneralCardTemp = new HashSet<ExpGeneralCardTemp>();
        }

        [Key]
        public long ID { get; set; }
        [ForeignKey("ExpCard")]
        public int ExpCardID { get; set; }
        public string Bizno { get; set; }
        public string Bankcd { get; set; }
        public string Cardno { get; set; }
        public string Apvno { get; set; }
        public string Collno { get; set; }
        public string Seq { get; set; }
        public string Purchdt { get; set; }
        public string Purchtm { get; set; }
        public string Cardnicknm { get; set; }
        public string Apvdt { get; set; }
        public string ApvTm { get; set; }
        public string Acqudsnc { get; set; }
        public string Currcd { get; set; }
        public Nullable<decimal> Apvtot { get; set; }
        public Nullable<decimal> Acqutot { get; set; }
        public Nullable<decimal> Acquexch { get; set; }
        public Nullable<decimal> Usdacqutot { get; set; }
        public Nullable<decimal> Convfee { get; set; }
        public Nullable<decimal> Purchtot { get; set; }
        public string Insttype { get; set; }
        public string Settdt { get; set; }
        public string Ovrsuseyn { get; set; }
        public string Purchyn { get; set; }
        public string Mestbizno { get; set; }
        public string Mestnm { get; set; }
        public string Mestreprnm { get; set; }
        public string Mesttelno { get; set; }
        public string Mestzipcd { get; set; }
        public string Mestaddr1 { get; set; }
        public string Mestaddr2 { get; set; }
        public string Cardtpbznm { get; set; }
        public string Cardtpbzcd { get; set; }
        public string Mesttaxttypinfo { get; set; }
        public string Mesttaxttypinfodt { get; set; }
        public string Mestcessdt { get; set; }
        public string Partacqucanyn { get; set; }
        public string Noneappryn { get; set; }
        public string Servtypeyn { get; set; }
        public Nullable<decimal> Srvfee { get; set; }
        public Nullable<decimal> Discamt { get; set; }
        public Nullable<decimal> Curracqutot { get; set; }
        public Nullable<decimal> Comm { get; set; }
        public Nullable<decimal> Splyamt { get; set; }
        public Nullable<decimal> Vatamt { get; set; }
        public Nullable<decimal> Orgsplyamt { get; set; }
        public Nullable<decimal> Orgvatamt { get; set; }
        public string Mestno { get; set; }
        public string Orgcollno { get; set; }
        public string Cancno { get; set; }
        public string Vatyn { get; set; }
        public string Cardgrpnm { get; set; }
        public string Apprbankcd { get; set; }
        public string Appracctno { get; set; }
        public int ApvStatus { get; set; }//ApvStatus 10: 미작성 20: 진행중 30: 완료 40: 개인납부 50: 상계처리
        public DateTime AppDate { get; set; }
        public int UserID { get; set; }
        public int WriterID { get; set; }
        public string Remark { get; set; }
        //public string CardNoEnc { get; set; }
        public string ApvStatusStr
        {
            get
            {
                //ApvStatus 10: 미작성 20: 진행중 30: 완료 40: 개인납부 50: 상계처리
                string s = _Language.Get("미작성");
                switch (ApvStatus)
                {
                    case 10:
                        s = _Language.Get("미작성");
                        break;
                    case 20:
                        s = _Language.Get("진행중");
                        break;
                    case 30:
                        s = _Language.Get("완료");
                        break;
                    case 40:
                        s = _Language.Get("개인납부");
                        break;
                    case 50:
                        s = _Language.Get("상계처리");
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

        public virtual ExpCard ExpCard { get; set; }
        public virtual ICollection<ExpCardMerch> ExpCardMerch { get; set; }
        public virtual ICollection<ExpGeneralCard> ExpGeneralCard { get; set; }
        public virtual ICollection<ExpGeneralCardTemp> ExpGeneralCardTemp { get; set; }
    }

    public partial class ExpGeneralCard
    {
        public ExpGeneralCard()
        {
            this.ExpGeneralCardDetail = new HashSet<ExpGeneralCardDetail>();
            this.ApprovalCardPayInfoHistory = new HashSet<ApprovalCardPayInfoHistory>();
            
        }
        [Key]
        public long ID { get; set; }
        [ForeignKey("ApprovalDocument")]
        public long ApprovalDocumentID { get; set; }
        public int ExpInputType { get; set; }// A:0 기업형/B:1 개인형
        [ForeignKey("ExpCardApvList")]
        public long ExpCardApvListID { get; set; }
        public decimal SupplyAmt { get; set; }
        public decimal Vat { get; set; }
        public decimal TotalAmt { get; set; }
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
        public virtual ExpCardApvList ExpCardApvList { get; set; }
        public virtual ICollection<ExpGeneralCardDetail> ExpGeneralCardDetail { get; set; }
        public virtual ICollection<ApprovalCardPayInfoHistory> ApprovalCardPayInfoHistory { get; set; }
        
    }

    public partial class ExpGeneralCardDetail
    {
        [Key]
        public long ID { get; set; }
        [ForeignKey("ExpGeneralCard")]
        public long GeneralCardID { get; set; }
        [ForeignKey("Account")]
        public int UserID { get; set; }
        [ForeignKey("ExpStandRemark")]
        public int ExpStandRemarkID { get; set; }
        [ForeignKey("ExpAccount")]
        public int ExpAccountID { get; set; }
        public string ExpRemark { get; set; }
        public decimal SupplyAmt { get; set; }
        public decimal Vat { get; set; }
        public decimal TotalAmt { get; set; }
        [ForeignKey("ExpCostCenter")]
        public int ExpCostCenterID { get; set; }

        public virtual Account Account { get; set; }
        public virtual ExpAccount ExpAccount { get; set; }
        public virtual ExpCostCenter ExpCostCenter { get; set; }
        public virtual ExpGeneralCard ExpGeneralCard { get; set; }
        public virtual ExpStandRemark ExpStandRemark { get; set; }
    }

    public partial class ApprovalCardPayInfoHistory
    {
        [Key]
        public long ID { get; set; }
        [ForeignKey("ExpGeneralCard")]
        public long ExpGeneralCardID { get; set; }
        [ForeignKey("Account")]
        public int AccountID { get; set; }
        public int ChangeData { get; set; }//1: 상태값변경, 2: 비고변경
        public DateTime RegDate { get; set; }
        public string PreData { get; set; }
        public string NextData { get; set; }
        public virtual ExpGeneralCard ExpGeneralCard { get; set; }
        public virtual Account Account { get; set; }

    }


    public partial class ExpCurrency
    {
        public ExpCurrency()
        {
            this.ExpExchangeRate = new HashSet<ExpExchangeRate>();
            this.ExpGeneral = new HashSet<ExpGeneral>();
            this.ExpGeneralTemp = new HashSet<ExpGeneralTemp>();
            this.ExpVendor = new HashSet<ExpVendor>();
            this.ExpVendorTemp = new HashSet<ExpVendorTemp>();
            this.ExpPrepayment = new HashSet<ExpPrepayment>();
            this.ExpPrepaymentTemp = new HashSet<ExpPrepaymentTemp>();
            this.ExpSeparateHead = new HashSet<ExpSeparateHead>();
            this.ExpSeparateHeadTemp = new HashSet<ExpSeparateHeadTemp>();
            this.ExpAdjustment = new HashSet<ExpAdjustment>();
            this.ExpAdjustmentTemp = new HashSet<ExpAdjustmentTemp>();

            //2021-04-30 추가개발건으로 추가됨
            this.ExpCustomerTaxBill = new HashSet<ExpCustomerTaxBill>();
            this.ExpCustomerTaxBillTemp = new HashSet<ExpCustomerTaxBillTemp>();
        }
        [Key]
        public int ID { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }

        public virtual ICollection<ExpExchangeRate> ExpExchangeRate { get; set; }
        public virtual ICollection<ExpGeneral> ExpGeneral { get; set; }
        public virtual ICollection<ExpGeneralTemp> ExpGeneralTemp { get; set; }
        public virtual ICollection<ExpVendor> ExpVendor { get; set; }
        public virtual ICollection<ExpVendorTemp> ExpVendorTemp { get; set; }
        public virtual ICollection<ExpPrepayment> ExpPrepayment { get; set; }
        public virtual ICollection<ExpPrepaymentTemp> ExpPrepaymentTemp { get; set; }
        public virtual ICollection<ExpSeparateHead> ExpSeparateHead { get; set; }
        public virtual ICollection<ExpSeparateHeadTemp> ExpSeparateHeadTemp { get; set; }
        public virtual ICollection<ExpAdjustment> ExpAdjustment { get; set; }
        public virtual ICollection<ExpAdjustmentTemp> ExpAdjustmentTemp { get; set; }


        //2021-04-30 추가개발건으로 추가됨
        public virtual ICollection<ExpCustomerTaxBill> ExpCustomerTaxBill { get; set; }
        public virtual ICollection<ExpCustomerTaxBillTemp> ExpCustomerTaxBillTemp { get; set; }

    }

    public partial class ExpExchangeRate
    {
        [Key]
        public long ID { get; set; }
        [ForeignKey("ExpCompany")]
        public int ExpCompanyID { get; set; }
        [ForeignKey("ExpCurrency")]
        public int ExpCurrencyID { get; set; }
        public string DataArea { get; set; }
        public string Code { get; set; }
        public System.DateTime FromDate { get; set; }
        public decimal ExchangeRate { get; set; }

        public virtual ExpCompany ExpCompany { get; set; }
        public virtual ExpCurrency ExpCurrency { get; set; }
    }

    public partial class ExpGeneral
    {
        public ExpGeneral()
        {
            this.ApprovalGeneralPayInfoHistory = new HashSet<ApprovalGeneralPayInfoHistory>();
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
        public string ExpRemark { get; set; }
        [ForeignKey("ExpCustomer")]
        public int ExpCustomerID { get; set; }
        public System.DateTime ExpDate { get; set; }
        [ForeignKey("ExpCurrency")]
        public int ExpCurrencyID { get; set; }
        public decimal ExchangeRate { get; set; }
        public decimal ExchangeAmt { get; set; }
        public decimal SupplyAmt { get; set; }
        public decimal Vat { get; set; }
        public decimal TotalAmt { get; set; }
        public Nullable<System.DateTime> AppDate { get; set; }
        [ForeignKey("ExpCostCenter")]
        public int ExpCostCenterID { get; set; }
        public string BankName { get; set; }
        public string BankAccount { get; set; }
        public Nullable<DateTime> AccountingDate { get; set; }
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
        public virtual Account Account { get; set; }
        public virtual ApprovalDocument ApprovalDocument { get; set; }
        public virtual ExpAccount ExpAccount { get; set; }
        public virtual ExpCostCenter ExpCostCenter { get; set; }
        public virtual ExpCurrency ExpCurrency { get; set; }
        public virtual ExpCustomer ExpCustomer { get; set; }
        public virtual ExpStandRemark ExpStandRemark { get; set; }

        public virtual ICollection<ApprovalGeneralPayInfoHistory> ApprovalGeneralPayInfoHistory { get; set; }
        
    }

    public partial class ApprovalGeneralPayInfoHistory
    {
        [Key]
        public long ID { get; set; }
        [ForeignKey("ExpGeneral")]
        public long ExpGeneralID { get; set; }
        [ForeignKey("Account")]
        public int AccountID { get; set; }
        public int ChangeData { get; set; }//1: 상태값변경, 2: 비고변경
        public DateTime RegDate { get; set; }
        public string PreData { get; set; }
        public string NextData { get; set; }
        public virtual ExpGeneral ExpGeneral { get; set; }
        public virtual Account Account { get; set; }

    }

    public partial class ExpCostCenter
    {
        public ExpCostCenter()
        {
            this.ExpGeneral = new HashSet<ExpGeneral>();
            this.ExpGeneralCardDetail = new HashSet<ExpGeneralCardDetail>();
            this.ExpGeneralCardDetailTemp = new HashSet<ExpGeneralCardDetailTemp>();
            this.ExpGeneralTemp = new HashSet<ExpGeneralTemp>();
            this.ExpApprovalCostCenter = new HashSet<ExpApprovalCostCenter>();
            this.ExpETaxBill = new HashSet<ExpETaxBill>();
            this.ExpETaxBillTemp = new HashSet<ExpETaxBillTemp>();
            this.ExpPrepayment = new HashSet<ExpPrepayment>();
            this.ExpPrepaymentTemp = new HashSet<ExpPrepaymentTemp>();
            this.ExpSeparateFinancialPosition = new HashSet<ExpSeparateFinancialPosition>();
            this.ExpSeparateFinancialPositionTemp = new HashSet<ExpSeparateFinancialPositionTemp>();
            this.ExpAdjustment = new HashSet<ExpAdjustment>();
            this.ExpAdjustmentTemp = new HashSet<ExpAdjustmentTemp>();

            //2021-04-21 추가개발로 수정
            this.ExpTaxBill = new HashSet<ExpTaxBill>();
            this.ExpTaxBillTemp = new HashSet<ExpTaxBillTemp>();
            this.ExpCustomerTaxBill = new HashSet<ExpCustomerTaxBill>();
            this.ExpCustomerTaxBillTemp = new HashSet<ExpCustomerTaxBillTemp>();

        }
        [Key]
        public int ID { get; set; }
        public string Name { get; set; }
        public string CostCode { get; set; }
        public bool UseYn { get; set; }
        public string DTBUSINESSUNIT { get; set; }
        public string DTBUSINESSAREA { get; set; }
        public string DTDIVISION { get; set; }

        public virtual ICollection<ExpGeneral> ExpGeneral { get; set; }
        public virtual ICollection<ExpGeneralCardDetail> ExpGeneralCardDetail { get; set; }
        public virtual ICollection<ExpGeneralCardDetailTemp> ExpGeneralCardDetailTemp { get; set; }
        public virtual ICollection<ExpGeneralTemp> ExpGeneralTemp { get; set; }
        public virtual ICollection<ExpApprovalCostCenter> ExpApprovalCostCenter { get; set; }
        public virtual ICollection<ExpETaxBill> ExpETaxBill { get; set; }
        public virtual ICollection<ExpETaxBillTemp> ExpETaxBillTemp { get; set; }
        public virtual ICollection<ExpPrepayment> ExpPrepayment { get; set; }
        public virtual ICollection<ExpPrepaymentTemp> ExpPrepaymentTemp { get; set; }
        public virtual ICollection<ExpSeparateFinancialPosition> ExpSeparateFinancialPosition { get; set; }
        public virtual ICollection<ExpSeparateFinancialPositionTemp> ExpSeparateFinancialPositionTemp { get; set; }
        public virtual ICollection<ExpAdjustment> ExpAdjustment { get; set; }
        public virtual ICollection<ExpAdjustmentTemp> ExpAdjustmentTemp { get; set; }

        //2021-04-21 추가개발로 수정
        public virtual ICollection<ExpTaxBill> ExpTaxBill { get; set; }
        public virtual ICollection<ExpCustomerTaxBill> ExpCustomerTaxBill { get; set; }
        public virtual ICollection<ExpTaxBillTemp> ExpTaxBillTemp { get; set; }
        public virtual ICollection<ExpCustomerTaxBillTemp> ExpCustomerTaxBillTemp { get; set; }

    }

    public partial class ExpTripPurpose
    {
        [Key]
        public long ID { get; set; }
        [ForeignKey("ApprovalDocument")]
        public long ApprovalDocumentID { get; set; }
        public System.DateTime StartDate { get; set; }
        public System.DateTime EndDate { get; set; }
        public string Purpose { get; set; }

        public virtual ApprovalDocument ApprovalDocument { get; set; }
    }


}
