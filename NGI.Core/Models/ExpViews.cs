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
        [Column(Order = 3)]
        public string MAINACCOUNTID { get; set; }
        public string NAME { get; set; }
        public int TYPE { get; set; }
        public int ISEXPENSE { get; set; }
        public int ISBLOCKEDFORMANUALENTRY { get; set; }
        [Key]
        [Column(Order = 4)]
        public System.DateTime ACTIVEFROM { get; set; }
        [Key]
        [Column(Order = 5)]
        public System.DateTime ACTIVETO { get; set; }
        public int ISSUSPENDED { get; set; }
    }

    public partial class DT_EA_COMPANYVIEW
    {
        [Key]
        public string DATAAREA { get; set; }
        public string NAME { get; set; }
        public string ACCOUNTINGCURRENCY { get; set; }
        public string LANGUAGEID { get; set; }
    }
}
