using NGI.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.ViewModels
{
    public class ExpGeneralTempVM
    {
        public List<ExpGeneralTemp> ExpGeneralTemps { get; set; }
        public List<ExpGeneralCardTemp> ExpGeneralCardTemps { get; set; }

        public List<ExpCurrency> ExpCurrency { get; set; }
    }
}
