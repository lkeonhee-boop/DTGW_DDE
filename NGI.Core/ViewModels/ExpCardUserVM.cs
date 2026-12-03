using NGI.Common.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.ViewModels
{
    public class ExpCardUserVM
    {
        public int ExpCardID { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("사용자명")]
        public string UserName { get; set; }
        public int UserID { get; set; }
        [CustomDisplayNameAttribute("작성자명")]
        public string WriterName { get; set; }
        public int WriterID { get; set; }
        public bool SameAccount { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("사용시작일")]
        public DateTime StartDate { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("사용종료일")]
        public DateTime EndDate { get; set; }
    }
}
