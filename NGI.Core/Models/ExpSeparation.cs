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
    public partial class ExpSeparation
    {
        public ExpSeparation()
        {
            this.ExpSeparateStandRemark = new HashSet<ExpSeparateStandRemark>();
        }

        [Key]
        public long ID { get; set; }
        [CustomRequired]
        [CustomDisplayName("분개유형")]
        public string Name { get; set; }

        public virtual ICollection<ExpSeparateStandRemark> ExpSeparateStandRemark { get; set; }
    }

    public partial class ExpSeparateStandRemark
    {
        [Key]
        public long ID { get; set; }
        [ForeignKey("ExpSeparation")]
        public long SeparationID { get; set; }
        [CustomRequired]
        [CustomDisplayName("분개유형")]
        public string StandRemark { get; set; }
        [ForeignKey("ExpAccount")]
        public int ExpAccountID { get; set; }
        public bool CorporationNecessary { get; set; }
        public bool CostCenterNecessary { get; set; }
        public bool IsType { get; set; }

        public string CorporationNecessaryStr
        {
            get
            {
                string s = _Language.Get("아니오");
                if (CorporationNecessary)
                {
                    s = _Language.Get("예");
                }
                return s;
            }
        }

        public string CostCenterNecessaryStr
        {
            get
            {
                string s = _Language.Get("아니오");
                if (CostCenterNecessary)
                {
                    s = _Language.Get("예");
                }
                return s;
            }
        }

        public string IsTypeStr
        {
            get
            {
                string s = _Language.Get("차변");
                if (IsType)
                {
                    s = _Language.Get("대변");
                }
                return s;
            }
        }

        public virtual ExpSeparation ExpSeparation { get; set; }
        public virtual ExpAccount ExpAccount { get; set; }
    }


    public partial class ExpSeparateHead
    {
        [Key]
        public long ID { get; set; }

        [ForeignKey("ApprovalDocument")]
        public long ApprovalDocumentID { get; set; }
        public string SeparationName { get; set; }
        public DateTime SeparateDate { get; set; }
        [ForeignKey("ExpCurrency")]
        public int ExpCurrencyID { get; set; }
        public decimal ExchangeRate { get; set; }
        public Nullable<DateTime> AccountingDate { get; set; }//회계일자

        public virtual ApprovalDocument ApprovalDocument { get; set; }
        public virtual ExpCurrency ExpCurrency { get; set; }
    }

    public partial class ExpSeparateHeadTemp
    {
        [Key]
        public long ID { get; set; }

        [ForeignKey("ExpTempAccount")]
        public int TempAccountID { get; set; }
        public string SeparationName { get; set; }
        public DateTime SeparateDate { get; set; }
        [ForeignKey("ExpCurrency")]
        public int ExpCurrencyID { get; set; }
        public decimal ExchangeRate { get; set; }
        public Nullable<DateTime> AccountingDate { get; set; }//회계일자
        public virtual ExpTempAccount ExpTempAccount { get; set; }
        public virtual ExpCurrency ExpCurrency { get; set; }
    }

    public partial class ExpSeparateFinancialPosition
    {
        [Key]
        public long ID { get; set; }
        [ForeignKey("ApprovalDocument")]
        public long ApprovalDocumentID { get; set; }
        public string StandRemark { get; set; }
        public string Memo { get; set; }

        [ForeignKey("ExpAccount")]
        public int ExpAccountID { get; set; }
        public decimal Debere { get; set; }
        public decimal Credere { get; set; }
        public decimal KRWAmo { get; set; }
        public bool CorporationNecessary { get; set; }
        public bool CostCenterNecessary { get; set; }
        [ForeignKey("ExpCustomer")]
        public int ExpCustomerID { get; set; }
        [ForeignKey("ExpCostCenter")]
        public int ExpCostCenterID { get; set; }
        public bool IsType { get; set; }

        public virtual ApprovalDocument ApprovalDocument { get; set; }
        public virtual ExpAccount ExpAccount { get; set; }
        public virtual ExpCustomer ExpCustomer { get; set; }
        public virtual ExpCostCenter ExpCostCenter { get; set; }

    }

    public partial class ExpSeparateFinancialPositionTemp
    {
        [Key]
        public long ID { get; set; }
        [ForeignKey("ExpTempAccount")]
        public int TempAccountID { get; set; }
        public string StandRemark { get; set; }
        public string Memo { get; set; }
        
        [ForeignKey("ExpAccount")]
        public int ExpAccountID { get; set; }
        public decimal Debere { get; set; }
        public decimal Credere { get; set; }
        public decimal KRWAmo { get; set; }
        public bool CorporationNecessary { get; set; }
        public bool CostCenterNecessary { get; set; }
        [ForeignKey("ExpCustomer")]
        public int ExpCustomerID { get; set; }
        [ForeignKey("ExpCostCenter")]
        public int ExpCostCenterID { get; set; }
        public bool IsType { get; set; }
        public virtual ExpTempAccount ExpTempAccount { get; set; }
        public virtual ExpAccount ExpAccount { get; set; }
        public virtual ExpCustomer ExpCustomer { get; set; }
        public virtual ExpCostCenter ExpCostCenter { get; set; }

    }

    

}
