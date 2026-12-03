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
    public partial class ExpPurchaseRequest
    {
        [Key]
        public long ID { get; set; }
        [ForeignKey("ApprovalDocument")]
        public long ApprovalDocumentID { get; set; }
        public string Name { get; set; }
        public decimal Quantity { get; set; }
        public int UnitID { get; set; }
        public decimal UnitAmo { get; set; }
        public decimal TotalAmo { get; set; }

        public virtual ApprovalDocument ApprovalDocument { get; set; }
    }

    public partial class ExpPurchaseRequestTemp
    {
        [Key]
        public long ID { get; set; }
        [ForeignKey("ExpTempAccount")]
        public int TempAccountID { get; set; }
        public string Name { get; set; }
        public decimal Quantity { get; set; }
        public int UnitID { get; set; }
        public decimal UnitAmo { get; set; }
        public decimal TotalAmo { get; set; }

        public virtual ExpTempAccount ExpTempAccount { get; set; }
    }

    public partial class ExpPurchaseRequestCondition
    {
        [Key]
        public long ID { get; set; }
        [ForeignKey("ApprovalDocument")]
        public long ApprovalDocumentID { get; set; }
        public bool IncludeVat { get; set; }
        public int ExpCurrencyID { get; set; }

        public string IncludeVatStr
        {
            get
            {
                string s = _Language.Get("미포함");
                if (IncludeVat)
                {
                    s = _Language.Get("포함");
                }
                return s;
            }
        }

        public virtual ApprovalDocument ApprovalDocument { get; set; }
    }

}
