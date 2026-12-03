using NGI.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.ViewModels
{
    public class ExpTaxBillVM
    {
        public List<ExpTaxBillTemp> ExpTaxBillTemps { get; set; }
        public List<ExpCustomerTaxBillTemp> ExpCustomerTaxBillTemps { get; set; }
        public List<ExpCurrency> ExpCurrency { get; set; }
    }
}
