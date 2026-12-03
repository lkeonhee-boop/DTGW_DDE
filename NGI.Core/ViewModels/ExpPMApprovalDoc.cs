using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.ViewModels
{
    public class ExpPMApprovalDoc
    {
        public string DataArea { get; set; }
        public string Name { get; set; }
        public string EA_DocNo { get; set; }
        public int EADocType { get; set; }
        public string CostCenter_Writer { get; set; }
        public string Writer { get; set; }
        public int TotalRowCount { get; set; }
    }
}
