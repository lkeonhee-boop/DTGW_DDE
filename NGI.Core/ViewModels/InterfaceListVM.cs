using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.ViewModels
{
    public class InterfaceListVM
    {
        public int ID { get; set; }
        public string Section { get; set; }
        public DateTime RegDt { get; set; }        
        public string Remark { get; set; }
        public int checkBtn { get; set; }
    }
}
