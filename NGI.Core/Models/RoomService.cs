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
    public partial class RoomService
    {
        public RoomService()
        {
            this.RoomAccount = new HashSet<RoomAccount>();
        }

        [Key]
        public int ID { get; set; }
        [CustomDisplayNameAttribute("생성일시")]
        public DateTime RegDate { get; set; }
        [CustomDisplayNameAttribute("사용여부")]
        public bool StateFlag { get; set; }
        [CustomDisplayNameAttribute("저장여부")]
        public bool SaveState { get; set; }
        public virtual ICollection<RoomAccount> RoomAccount { get; set; }
    }


    public partial class RoomAccount
    {
        public RoomAccount()
        {
            this.RoomAccountAttachment = new HashSet<RoomAccountAttachment>();
        }

        [Key]
        public int ID { get; set; }
        [ForeignKey("RoomService")]
        public int RoomServiceID { get; set; }
        [ForeignKey("Account")]
        public int AccountID { get; set; }
        public bool AccountType { get; set; }
        public int AccountState { get; set; }
        public string ConnectionId { get; set; }
        public virtual RoomService RoomService { get; set; }
        public virtual Account Account { get; set; }
        public virtual ICollection<RoomAccountAttachment> RoomAccountAttachment { get; set; }
    }


    public class RoomAccountAttachment
    {
        [Key]
        public int ID { get; set; }
        [ForeignKey("RoomAccount")]
        public int RoomAccountID { get; set; }
        public string FilePath { get; set; }
        public string FileName { get; set; }
        public virtual RoomAccount RoomAccount { get; set; }

    }


}
