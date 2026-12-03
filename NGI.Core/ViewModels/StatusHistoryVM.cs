using NGI.Common.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.ViewModels
{

    public class StatusHistoryVM
    {
        public string AccountName { get; set; }
        public DateTime RegDate { get; set; }
        public int ChangeData { get; set; }//1: 상태값변경, 2: 비고변경
        public string PreData { get; set; }
        public string NextData { get; set; }

        public string ChangeDataStr
        {
            get
            {
                string s = _Language.Get("지급상태값 변경");
                if (ChangeData == 2)
                {
                    s = _Language.Get("비고값 변경");
                }
                return s;
            }
        }
    }
}
