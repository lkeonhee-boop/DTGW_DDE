using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.Models
{
    public partial class DT_EA_COAVIEW
    {
        [Key]
        [Column(Order = 0)]
        public string DATAAREA { get; set; }
        [Key]
        [Column(Order = 1)]
        public string COA { get; set; }
        [Key]
        [Column(Order = 2)]
        public string MAINACCOUNTID { get; set; }
        [Key]
        [Column(Order = 3)]
        public System.DateTime ACTIVEFROM { get; set; }
        [Key]
        [Column(Order = 4)]
        public System.DateTime ACTIVETO { get; set; }

        public long PARTITION { get; set; }
        public long RECID { get; set; }
        [Column("PARTITION#2")]
        public long PARTITION2 { get; set; }
        
        public string NAME { get; set; }
        public int TYPE { get; set; }
        public int ISEXPENSE { get; set; }
        [Column("PARTITION#3")]
        public long PARTITION3 { get; set; }
        public int ISBLOCKEDFORMANUALENTRY { get; set; }
        
        public int ISSUSPENDED { get; set; }
        [Column("PARTITION#4")]
        public long PARTITION4 { get; set; }
        [Column("PARTITION#5")]
        public long PARTITION5 { get; set; }
    }
}
