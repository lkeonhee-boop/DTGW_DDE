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
    public partial class ExpCompany
    {
        public ExpCompany()
        {
            this.ExpAccount = new HashSet<ExpAccount>();
            this.ExpBankGroup = new HashSet<ExpBankGroup>();
            this.ExpCustomer = new HashSet<ExpCustomer>();
            this.ExpExchangeRate = new HashSet<ExpExchangeRate>();
            this.ExpStandRemark = new HashSet<ExpStandRemark>();
            this.ExpVendGroup = new HashSet<ExpVendGroup>();
            this.ExpVatCategory = new HashSet<ExpVatCategory>();

        }
        [Key]
        public int ID { get; set; }
        public string DataArea { get; set; }
        public string Name { get; set; }
        public string LanguageId { get; set; }
        public string AccountingCurrency { get; set; }

        public virtual ICollection<ExpAccount> ExpAccount { get; set; }
        public virtual ICollection<ExpBankGroup> ExpBankGroup { get; set; }
        public virtual ICollection<ExpCustomer> ExpCustomer { get; set; }
        public virtual ICollection<ExpExchangeRate> ExpExchangeRate { get; set; }
        public virtual ICollection<ExpStandRemark> ExpStandRemark { get; set; }
        public virtual ICollection<ExpVendGroup> ExpVendGroup { get; set; }
        public virtual ICollection<ExpVatCategory> ExpVatCategory { get; set; }
    }
    public partial class ExpAccount
    {
        public ExpAccount()
        {
            this.ExpTaxBill = new HashSet<ExpTaxBill>();
            this.ExpTaxBillTemp = new HashSet<ExpTaxBillTemp>();
            this.ExpCustomerTaxBill = new HashSet<ExpCustomerTaxBill>();
            this.ExpCustomerTaxBillTemp = new HashSet<ExpCustomerTaxBillTemp>();

            this.ExpAccountStandRemark = new HashSet<ExpAccountStandRemark>();
            this.ExpGeneral = new HashSet<ExpGeneral>();
            this.ExpGeneralCardDetail = new HashSet<ExpGeneralCardDetail>();
            this.ExpGeneralCardDetailTemp = new HashSet<ExpGeneralCardDetailTemp>();
            this.ExpGeneralTemp = new HashSet<ExpGeneralTemp>();
            this.ExpETaxBill = new HashSet<ExpETaxBill>();
            this.ExpETaxBillTemp = new HashSet<ExpETaxBillTemp>();
            this.ExpPrepayment = new HashSet<ExpPrepayment>();
            this.ExpPrepaymentTemp = new HashSet<ExpPrepaymentTemp>();            
            this.ExpSeparateStandRemark = new HashSet<ExpSeparateStandRemark>();
            this.ExpSeparateFinancialPosition = new HashSet<ExpSeparateFinancialPosition>();
            this.ExpSeparateFinancialPositionTemp = new HashSet<ExpSeparateFinancialPositionTemp>();

            this.ExpAdjustment = new HashSet<ExpAdjustment>();
            this.ExpAdjustmentTemp = new HashSet<ExpAdjustmentTemp>();
        }

        [Key]
        public int ID { get; set; }
        [ForeignKey("ExpCompany")]
        public int ExpCompanyID { get; set; }
        public string DataArea { get; set; }
        public string Coa { get; set; }
        public string MainAccountID { get; set; }
        public string Name { get; set; }
        public string NameEng { get; set; }
        public int IsExpense { get; set; }
        public bool UseYn { get; set; }
        public bool TaxYn { get; set; }
        public string UseYnFlagStr
        {
            get
            {
                string s = _Language.Get("미사용");
                if (UseYn)
                {
                    s = _Language.Get("사용");
                }
                return s;
            }
        }
        public string TaxYnFlagStr
        {
            get
            {
                string s = _Language.Get("미사용");
                if (TaxYn)
                {
                    s = _Language.Get("사용");
                }
                return s;
            }
        }

        public virtual ExpCompany ExpCompany { get; set; }
        public virtual ICollection<ExpTaxBill> ExpTaxBill { get; set; }
        public virtual ICollection<ExpTaxBillTemp> ExpTaxBillTemp { get; set; }
        public virtual ICollection<ExpCustomerTaxBill> ExpCustomerTaxBill { get; set; }
        public virtual ICollection<ExpCustomerTaxBillTemp> ExpCustomerTaxBillTemp { get; set; }

        public virtual ICollection<ExpAccountStandRemark> ExpAccountStandRemark { get; set; }
        public virtual ICollection<ExpGeneral> ExpGeneral { get; set; }
        public virtual ICollection<ExpGeneralCardDetail> ExpGeneralCardDetail { get; set; }
        public virtual ICollection<ExpGeneralCardDetailTemp> ExpGeneralCardDetailTemp { get; set; }
        public virtual ICollection<ExpGeneralTemp> ExpGeneralTemp { get; set; }
        public virtual ICollection<ExpETaxBill> ExpETaxBill { get; set; }
        public virtual ICollection<ExpETaxBillTemp> ExpETaxBillTemp { get; set; }
        public virtual ICollection<ExpPrepayment> ExpPrepayment { get; set; }
        public virtual ICollection<ExpPrepaymentTemp> ExpPrepaymentTemp { get; set; }
        public virtual ICollection<ExpSeparateStandRemark> ExpSeparateStandRemark { get; set; }
        public virtual ICollection<ExpSeparateFinancialPosition> ExpSeparateFinancialPosition { get; set; }
        public virtual ICollection<ExpSeparateFinancialPositionTemp> ExpSeparateFinancialPositionTemp { get; set; }

        public virtual ICollection<ExpAdjustment> ExpAdjustment { get; set; }
        public virtual ICollection<ExpAdjustmentTemp> ExpAdjustmentTemp { get; set; }
    }

    public partial class ExpStandRemarkCategory
    {
        public ExpStandRemarkCategory()
        {
            this.ExpStandRemark = new HashSet<ExpStandRemark>();
        }

        [Key]
        public int ID { get; set; }
        public string Name_Kor { get; set; }
        public string Name_Eng { get; set; }

        public virtual ICollection<ExpStandRemark> ExpStandRemark { get; set; }

    }


    public partial class ExpStandRemark
    {
        public ExpStandRemark()
        {
            this.ExpTaxBill = new HashSet<ExpTaxBill>();
            this.ExpTaxBillTemp = new HashSet<ExpTaxBillTemp>();
            this.ExpCustomerTaxBill = new HashSet<ExpCustomerTaxBill>();
            this.ExpCustomerTaxBillTemp = new HashSet<ExpCustomerTaxBillTemp>();
            this.ExpAccountStandRemark = new HashSet<ExpAccountStandRemark>();

            this.ExpGeneral = new HashSet<ExpGeneral>();
            this.ExpGeneralCardDetail = new HashSet<ExpGeneralCardDetail>();
            this.ExpGeneralCardDetailTemp = new HashSet<ExpGeneralCardDetailTemp>();
            this.ExpGeneralTemp = new HashSet<ExpGeneralTemp>();
            this.ExpETaxBill = new HashSet<ExpETaxBill>();
            this.ExpETaxBillTemp = new HashSet<ExpETaxBillTemp>();
            this.ExpPrepayment = new HashSet<ExpPrepayment>();
            this.ExpPrepaymentTemp = new HashSet<ExpPrepaymentTemp>();
            this.ExpStandRemarkCorporation = new HashSet<ExpStandRemarkCorporation>();
            this.ExpAdjustment = new HashSet<ExpAdjustment>();
            this.ExpAdjustmentTemp = new HashSet<ExpAdjustmentTemp>();
        }

        [Key]
        public int ID { get; set; }
        [ForeignKey("ExpCompany")]
        public int ExpCompanyID { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string NameEng { get; set; }
        public bool UseExp { get; set; }
        public bool UseCard { get; set; }
        public bool UseTrip { get; set; }
        public bool UseTax { get; set; }
        public bool UsePre { get; set; }
        public decimal VatRate { get; set; }
        public bool UseYn { get; set; }
        [ForeignKey("ExpVatCategory")]
        public int ExpVatCategoryID { get; set; }
        [ForeignKey("ExpStandRemarkCategory")]
        public int ExpStandRemarkCategoryID { get; set; }
        public string UseTaxFlagStr
        {
            get
            {
                string s = _Language.Get("미사용");
                if (UseTax)
                {
                    s = _Language.Get("사용");
                }
                return s;
            }
        }
        public string UseTripFlagStr
        {
            get
            {
                string s = _Language.Get("미사용");
                if (UseTrip)
                {
                    s = _Language.Get("사용");
                }
                return s;
            }
        }
        public string UseCardFlagStr
        {
            get
            {
                string s = _Language.Get("미사용");
                if (UseCard)
                {
                    s = _Language.Get("사용");
                }
                return s;
            }
        }
        public string UseExpFlagStr
        {
            get
            {
                string s = _Language.Get("미사용");
                if (UseExp)
                {
                    s = _Language.Get("사용");
                }
                return s;
            }
        }
        public string UseYnFlagStr
        {
            get
            {
                string s = _Language.Get("미사용");
                if (UseYn)
                {
                    s = _Language.Get("사용");
                }
                return s;
            }
        }
        public string UsePreFlagStr
        {
            get
            {
                string s = _Language.Get("미사용");
                if (UsePre)
                {
                    s = _Language.Get("사용");
                }
                return s;
            }
        }
        public virtual ExpCompany ExpCompany { get; set; }
        public virtual ExpVatCategory ExpVatCategory { get; set; }
        public virtual ExpStandRemarkCategory ExpStandRemarkCategory { get; set; }

        public virtual ICollection<ExpTaxBill> ExpTaxBill { get; set; }
        public virtual ICollection<ExpTaxBillTemp> ExpTaxBillTemp { get; set; }
        public virtual ICollection<ExpCustomerTaxBill> ExpCustomerTaxBill { get; set; }
        public virtual ICollection<ExpCustomerTaxBillTemp> ExpCustomerTaxBillTemp { get; set; }

        public virtual ICollection<ExpAccountStandRemark> ExpAccountStandRemark { get; set; }
        public virtual ICollection<ExpGeneral> ExpGeneral { get; set; }
        public virtual ICollection<ExpGeneralCardDetail> ExpGeneralCardDetail { get; set; }
        public virtual ICollection<ExpGeneralCardDetailTemp> ExpGeneralCardDetailTemp { get; set; }
        public virtual ICollection<ExpGeneralTemp> ExpGeneralTemp { get; set; }
        public virtual ICollection<ExpETaxBill> ExpETaxBill { get; set; }
        public virtual ICollection<ExpETaxBillTemp> ExpETaxBillTemp { get; set; }
        public virtual ICollection<ExpPrepayment> ExpPrepayment { get; set; }
        public virtual ICollection<ExpPrepaymentTemp> ExpPrepaymentTemp { get; set; }
        public virtual ICollection<ExpStandRemarkCorporation> ExpStandRemarkCorporation { get; set; }
        public virtual ICollection<ExpAdjustment> ExpAdjustment { get; set; }
        public virtual ICollection<ExpAdjustmentTemp> ExpAdjustmentTemp { get; set; }


    }

    public partial class ExpStandRemarkCorporation
    {
        [Key]
        public int ID { get; set; }
        [ForeignKey("ExpStandRemark")]
        public int ExpStandRemarkID { get; set; }
        [ForeignKey("ApprovalCorporation")]
        public int CorporationID { get; set; }

        public virtual ApprovalCorporation ApprovalCorporation { get; set; }
        public virtual ExpStandRemark ExpStandRemark { get; set; }


    }

    public partial class ExpAccountStandRemark
    {

        [Key]
        public int ID { get; set; }
        [ForeignKey("ExpStandRemark")]
        public int StandRemarkID { get; set; }
        [ForeignKey("ExpAccount")]
        public int ExpAccountID { get; set; }
        public string PartType { get; set; }//C: 차변, D:대변, V: 부가세

        public virtual ExpAccount ExpAccount { get; set; }
        public virtual ExpStandRemark ExpStandRemark { get; set; }
    }


    public partial class ExpCustomer
    {
        public ExpCustomer()
        {
            this.ExpTaxBill = new HashSet<ExpTaxBill>();
            this.ExpTaxBillTemp = new HashSet<ExpTaxBillTemp>();
            this.ExpCustomerTaxBillTemp = new HashSet<ExpCustomerTaxBillTemp>();
            this.ExpCustomerTaxBill = new HashSet<ExpCustomerTaxBill>();

            this.ExpCardCustomer = new HashSet<ExpCardCustomer>();
            this.ExpGeneral = new HashSet<ExpGeneral>();
            this.ExpGeneralTemp = new HashSet<ExpGeneralTemp>();
            this.ExpSeparateFinancialPosition = new HashSet<ExpSeparateFinancialPosition>();
            this.ExpSeparateFinancialPositionTemp = new HashSet<ExpSeparateFinancialPositionTemp>();
            this.ExpAdjustment = new HashSet<ExpAdjustment>();
            this.ExpAdjustmentTemp = new HashSet<ExpAdjustmentTemp>();
        }
        [Key]
        public int ID { get; set; }
        [ForeignKey("ExpCompany")]
        public int ExpCompanyID { get; set; }
        [ForeignKey("ExpVendGroup")]
        public int ExpVendGroupID { get; set; }
        public string DataArea { get; set; }
        public string VendGroup { get; set; }
        public string AccountNum { get; set; }
        public string VendName { get; set; }
        public string VatKrAddress { get; set; }
        public string VatKrBizRegNo { get; set; }
        public string Currency { get; set; }
        public int CurrencyID { get; set; }
        public string BankAccount { get; set; }
        public Nullable<int> ExpBankGroupID { get; set; }
        public string BankGroupID { get; set; }
        public string BankAccountNum { get; set; }
        public int? BankCurrencyID { get; set; }
        public string BankCurrencyCode { get; set; }
        public bool UseYn { get; set; }
        public int IsEmp { get; set; }
        public string OwnerName { get; set; }
        public string SwiftCode { get; set; }
        public string IbanCode { get; set; }
        public string PhoneNo { get; set; }
        public string FaxNo { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        public string BankAccountOwner { get; set; }
        public string BankAddress { get; set; }
        public string YOURACCOUNTNUM { get; set; }


        public string ZipCode { get; set; }
        [ForeignKey("ExpRetailGroup")]
        public int RetailGroupID { get; set; }


        public virtual ExpCompany ExpCompany { get; set; }
        public virtual ExpVendGroup ExpVendGroup { get; set; }
        public virtual ExpRetailGroup ExpRetailGroup { get; set; }
        public virtual ICollection<ExpCardCustomer> ExpCardCustomer { get; set; }
        public virtual ICollection<ExpGeneral> ExpGeneral { get; set; }
        public virtual ICollection<ExpGeneralTemp> ExpGeneralTemp { get; set; }
        public virtual ICollection<ExpSeparateFinancialPosition> ExpSeparateFinancialPosition { get; set; }
        public virtual ICollection<ExpSeparateFinancialPositionTemp> ExpSeparateFinancialPositionTemp { get; set; }
        public virtual ICollection<ExpAdjustment> ExpAdjustment { get; set; }
        public virtual ICollection<ExpAdjustmentTemp> ExpAdjustmentTemp { get; set; }
        public virtual ICollection<ExpTaxBill> ExpTaxBill { get; set; }
        public virtual ICollection<ExpTaxBillTemp> ExpTaxBillTemp { get; set; }
        public virtual ICollection<ExpCustomerTaxBillTemp> ExpCustomerTaxBillTemp { get; set; }
        public virtual ICollection<ExpCustomerTaxBill> ExpCustomerTaxBill { get; set; }
    }

    public partial class ExpVendGroup
    {
        public ExpVendGroup()
        {
            this.ExpCustomer = new HashSet<ExpCustomer>();
            this.ExpVendor = new HashSet<ExpVendor>();
            this.ExpVendorTemp = new HashSet<ExpVendorTemp>();

        }

        [Key]
        public int ID { get; set; }
        [ForeignKey("ExpCompany")]
        public int ExpCompanyID { get; set; }
        public string DataArea { get; set; }
        public string VendorGroup { get; set; }
        public string Name { get; set; }

        public bool RetailCheck { get; set; }//true 면  ExpRetailGroupID => 1[선택없음] 값이 아니어야 한다

        public virtual ExpCompany ExpCompany { get; set; }
        public virtual ICollection<ExpCustomer> ExpCustomer { get; set; }
        public virtual ICollection<ExpVendor> ExpVendor { get; set; }
        public virtual ICollection<ExpVendorTemp> ExpVendorTemp { get; set; }

    }

    public partial class ExpCard
    {
        public ExpCard()
        {
            this.ExpCardUser = new HashSet<ExpCardUser>();
            this.ExpCardCustomer = new HashSet<ExpCardCustomer>();
            this.ExpCardApvList = new HashSet<ExpCardApvList>();
        }

        public int ID { get; set; }
        [ForeignKey("ExpComCode")]
        public int ComCodeID { get; set; }
        public string BankCd { get; set; }
        public string CardNo { get; set; }
        public string BizNo { get; set; }
        public string BizNm { get; set; }
        public string Name { get; set; }
        public string NameEng { get; set; }
        public string CardDiv { get; set; }
        public string CardProdDiv { get; set; }
        public string CardGrade { get; set; }
        public string NickName { get; set; }
        public string ExprTrm { get; set; }
        public Nullable<bool> CardSts { get; set; }
        public string ApprDate { get; set; }
        public string IssueDate { get; set; }
        public Nullable<decimal> CardLmtAmt { get; set; }
        public Nullable<decimal> CardRestAmt { get; set; }
        public Nullable<decimal> OverSeaLmtAmt { get; set; }
        public Nullable<decimal> OverSeaRestAmt { get; set; }
        public Nullable<bool> UseSts { get; set; }
        public string TmntDate { get; set; }
        public string EdiCardState { get; set; }
        public string EidCardType { get; set; }
        public string CardGroupName { get; set; }
        public string ApplyBankCode { get; set; }
        public string ApplyAccountNum { get; set; }
        public bool UseYn { get; set; }
        public string EmpCd { get; set; }
        public string DataArea { get; set; }
        public string AccountNum { get; set; }
        public string Currency { get; set; }
        public string BusinessArea { get; set; }
        public System.DateTime RegitDate { get; set; }
        public string CardBrandName { get; set; }
        public string Remark { get; set; }
        public string CardNoEnc { get; set; }
        //사용여부, 추가사항 확인불가
        public string UseYnFlagStr
        {
            get
            {
                string s = _Language.Get("미사용");
                if (UseYn)
                {
                    s = _Language.Get("사용");
                }
                return s;
            }
        }
        public virtual ExpComCode ExpComCode { get; set; }
        public virtual ICollection<ExpCardUser> ExpCardUser { get; set; }
        public virtual ICollection<ExpCardCustomer> ExpCardCustomer { get; set; }
        public virtual ICollection<ExpCardApvList> ExpCardApvList { get; set; }

    }

    public partial class ExpCardUser
    {
        public ExpCardUser()
        {
            this.ExpCardUsePeriod = new HashSet<ExpCardUsePeriod>();
        }

        [Key]
        public int ID { get; set; }
        [ForeignKey("ExpCard")]
        public int ExpCardID { get; set; }
        public int UserType { get; set; }//0: 소유자, 1: 사용자, 2: 작성자
        [ForeignKey("Account")]
        public int AccountID { get; set; }

        public virtual Account Account { get; set; }
        public virtual ExpCard ExpCard { get; set; }
        public virtual ICollection<ExpCardUsePeriod> ExpCardUsePeriod { get; set; }
    }

    public partial class ExpCardUsePeriod
    {
        [Key]
        public int ID { get; set; }
        [ForeignKey("ExpCardUser")]
        public int ExpCardUserID { get; set; }
        public System.DateTime StartDate { get; set; }
        public System.DateTime EndDate { get; set; }

        public virtual ExpCardUser ExpCardUser { get; set; }
    }


    public partial class ExpComCode
    {
        public ExpComCode()
        {
            this.ExpCard = new HashSet<ExpCard>();
        }
        [Key]
        public int ID { get; set; }
        public string ComGroup { get; set; }
        public string ComCode { get; set; }
        public string ComName { get; set; }
        public string ComNameEng { get; set; }
        public int ComSortSeq { get; set; }

        public virtual ICollection<ExpCard> ExpCard { get; set; }
    }

    public partial class ExpCardCustomer
    {
        [Key]
        public int ID { get; set; }
        [ForeignKey("ExpCard")]
        public int ExpCardID { get; set; }
        [ForeignKey("ExpCustomer")]
        public int ExpCustomerID { get; set; }

        public virtual ExpCard ExpCard { get; set; }
        public virtual ExpCustomer ExpCustomer { get; set; }
    }


    public partial class ExpBankGroup
    {
        [Key]
        public int ID { get; set; }
        [ForeignKey("ExpCompany")]
        public int ExpCompanyID { get; set; }
        public string DataArea { get; set; }
        public string BankGroupID { get; set; }
        public string RegistrationNum { get; set; }
        public string Name { get; set; }

        public virtual ExpCompany ExpCompany { get; set; }
    }
    public partial class ExpVatCategory
    {
        public ExpVatCategory()
        {
            this.ExpStandRemark = new HashSet<ExpStandRemark>();
        }
        [Key]
        public int ID { get; set; }
        [ForeignKey("ExpCompany")]
        public int ExpCompanyID { get; set; }
        public string DataArea { get; set; }
        public string Category { get; set; }
        public string Name { get; set; }
        public string Taxgroup { get; set; }
        public string Taxitemgroup { get; set; }
        public string Taxcode { get; set; }
        public int Taxexemption { get; set; }
        public int Invtype { get; set; }
        public virtual ExpCompany ExpCompany { get; set; }

        public virtual ICollection<ExpStandRemark> ExpStandRemark { get; set; }
    }

    public partial class MonthDeadLine
    {
        [Key]
        public int ID { get; set; }
        public DateTime PerMonth { get; set; }
        public Nullable<System.DateTime> DeadLineDate { get; set; }
        public int Status { get; set; }
        public Nullable<System.DateTime> CreateDate { get; set; }
        public string CreaterName { get; set; }
        public Nullable<System.DateTime> EditDate { get; set; }
        public string EditorName { get; set; }//Nullable


        public string StatusStr
        {
            get
            {
                string s = "Close";
                switch (Status) {
                    case 1:
                        s = "Close";
                        break;
                    case 2:
                        s = "Open";
                        break;
                }
                return s;
            }
        }



    }

    public partial class MonthDueDateManage
    {
        [Key]
        public int ID { get; set; }
        public DateTime PerMonth { get; set; }
        public bool UseYn { get; set; }
        public Nullable<System.DateTime> DueDate1 { get; set; }
        public Nullable<System.DateTime> DueDate2 { get; set; }
        public Nullable<System.DateTime> DueDate3 { get; set; }
        public Nullable<System.DateTime> DueDate4 { get; set; }
        public Nullable<System.DateTime> DueDate5 { get; set; }
        public Nullable<System.DateTime> DueDate6 { get; set; }
        public Nullable<System.DateTime> DueDate7 { get; set; }
        public Nullable<System.DateTime> DueDate8 { get; set; }
        public Nullable<System.DateTime> DueDate9 { get; set; }
        public Nullable<System.DateTime> DueDate10 { get; set; }
        public Nullable<System.DateTime> CreateDate { get; set; }
        public string CreaterName { get; set; }
        public Nullable<System.DateTime> EditDate { get; set; }
        public string EditorName { get; set; }//Nullable

    }
}
