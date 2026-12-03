using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.ViewModels
{
    public class FundExcelPM
    {
        public string Name { get; set; }
        public string DocumentNo { get; set; }
        public string Title { get; set; }
        public long RowNo { get; set; }
        public decimal TotalAmt { get; set; }

        public string AccountNum { get; set; }
        public string VendName { get; set; }

        public string BankName { get; set; }

        public string BankAccountNum { get; set; }
        public string BankAccountOwner { get; set; }
        public string SwiftCode { get; set; }

        public DateTime? DueDate { get; set; }
        public string Curreny { get; set; } 

        public string WriteUser { get; set; }

        public string CorporationName { get; set; }

        public string CostCenterName { get; set; }
        public string PayHistoryPreData { get; set; }

        public string PayHistoryAccountName { get; set; }

        public DateTime? PayHistoryDate { get; set; }

        public string PayRemark { get; set; }

    }
}
