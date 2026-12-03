using NGI.Common.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.Models
{
    public partial class Menu
    {
        public Menu()
        {
            this.GroupMenuAuth = new HashSet<GroupMenuAuth>();
        }
        
        [Key]
        public int ID { get; set; }
        [CustomDisplayNameAttribute("메뉴명")]
        public string MenuName { get; set; }
        [CustomDisplayNameAttribute("컨트롤러명")]
        public string ControllerName { get; set; }
        [CustomDisplayNameAttribute("액션명")]
        public string ActionName { get; set; }
        [CustomDisplayNameAttribute("링크여부")]
        public bool ClickType { get; set; }
        [CustomDisplayNameAttribute("부모메뉴ID")]
        public int ParentID { get; set; }
        //0:메뉴를 표시안함[권한체크], 1:메뉴표시함
        [CustomDisplayNameAttribute("사용여부")]
        public bool StateFlag { get; set; }
        [CustomDisplayNameAttribute("정렬번호")]
        public int OrderNo { get; set; }
        public virtual ICollection<GroupMenuAuth> GroupMenuAuth { get; set; }
    }
}
