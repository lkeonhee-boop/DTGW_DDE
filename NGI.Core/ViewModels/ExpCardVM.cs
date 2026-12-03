using NGI.Common.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.ViewModels
{
    public class ExpCardVM
    {
        public int ExpCardID { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("소유자명")]
        public string OwnerName { get; set; }
        public int AccountID { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("지급거래처")]
        public string CustomerName { get; set; }
        public int CustomerID { get; set; }
        public bool UseYn { get; set; }
    }
}
