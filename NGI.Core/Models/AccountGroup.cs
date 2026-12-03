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
    public partial class AccountGroup
    {
        public AccountGroup()
        {
            this.GroupMenuAuth = new HashSet<GroupMenuAuth>();
            this.Account = new HashSet<Account>();
        }

        [Key]
        public int ID { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("그룹명")]
        public string AccountGroupName { get; set; }
        [CustomDisplayNameAttribute("고정그룹여부")]
        public bool FixedAuthority { get; set; }
        [CustomDisplayNameAttribute("옵저버여부")]
        public bool IsAdmin { get; set; }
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

        public virtual ICollection<GroupMenuAuth> GroupMenuAuth { get; set; }
        public virtual ICollection<Account> Account { get; set; }

    }

    public partial class GroupMenuAuth
    {
        public int ID { get; set; }
        [ForeignKey("AccountGroup")]
        public int AccountGroupID { get; set; }
        [ForeignKey("Menu")]
        public int MenuID { get; set; }
        public bool CreateAuth { get; set; }
        public bool UpdateAuth { get; set; }
        public bool DeleteAuth { get; set; }

        public virtual AccountGroup AccountGroup { get; set; }
        public virtual Menu Menu { get; set; }
    }

}
