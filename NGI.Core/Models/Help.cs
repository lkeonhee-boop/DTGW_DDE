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
    public class HelpGroup
    {
        public HelpGroup()
        {
            this.Help = new HashSet<Help>();
        }

        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ID { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("그룹명")]
        public string Name { get; set; }
        public int ParentID { get; set; }
        public string DirectLine { get; set; }
        [CustomDisplayNameAttribute("정렬번호")]
        public int OrderNo { get; set; }
        [CustomDisplayNameAttribute("사용여부")]
        public bool StateFlag { get; set; }
        public string StateFlagStr
        {
            get
            {
                string s = _Language.Get("사용중지");
                if (StateFlag)
                {
                    s = _Language.Get("사용중");
                }
                return s;
            }
        }
        public virtual ICollection<Help> Help { get; set; }
    }

    public class Help
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ID { get; set; }
        [ForeignKey("HelpGroup")]
        public int HelpGroupID { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("도움말제목")]
        public string Name { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("도움말")]
        public string Content { get; set; }
        [CustomDisplayNameAttribute("정렬번호")]
        public int OrderNo { get; set; }
        [CustomDisplayNameAttribute("사용여부")]
        public bool StateFlag { get; set; }
        public string StateFlagStr
        {
            get
            {
                string s = _Language.Get("사용중지");
                if (StateFlag)
                {
                    s = _Language.Get("사용중");
                }
                return s;
            }
        }
        public virtual HelpGroup HelpGroup { get; set; }
    }
}
