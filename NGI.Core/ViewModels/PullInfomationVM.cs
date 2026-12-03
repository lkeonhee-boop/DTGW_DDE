using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.ViewModels
{
    public class PullInfomationVM
    {
        public int MenuID { get; set; }
        public string MenuLink { get; set; }
        public string MenuName { get; set; }
        public bool CheckAuth { get; set; }
        public int Counter { get; set; }
        public List<PushVM> PushVM { get; set; }
    }
}
