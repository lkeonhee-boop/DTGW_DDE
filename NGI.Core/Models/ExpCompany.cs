using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.Models
{

        public partial class ExpCompany
        {
            public ExpCompany()
            {
                this.ExpAccount = new HashSet<ExpAccount>();
            }

            public int ID { get; set; }
            public string DATAAREA { get; set; }
            public string NAME { get; set; }
            public string ACCOUNTINGCURRENCY { get; set; }
            public Nullable<int> BusinessUnitID { get; set; }
            public System.DateTime RegitDate { get; set; }

            public virtual ICollection<ExpAccount> ExpAccount { get; set; }
            public virtual ExpBusinessUnit ExpBusinessUnit { get; set; }
        }

        public partial class ExpAccount
        {
            public int ID { get; set; }
            public int CompanyId { get; set; }
            public string Coa { get; set; }
            public string Mainaccountid { get; set; }
            public string Name { get; set; }
            public string Type { get; set; }
            public Nullable<int> Isexpense { get; set; }
            public Nullable<int> Isblockedformanualentry { get; set; }
            public Nullable<System.DateTime> Activefrom { get; set; }
            public Nullable<System.DateTime> Activeto { get; set; }
            public Nullable<int> Issuspended { get; set; }
            public bool UseYn { get; set; }
            public bool TaxYn { get; set; }

            public virtual ExpCompany ExpCompany { get; set; }
        }

        public partial class ExpBusinessUnit
        {
            public ExpBusinessUnit()
            {
                this.ExpCompany = new HashSet<ExpCompany>();
            }

            public int ID { get; set; }
            public Nullable<int> Omoperatingunittype { get; set; }
            public string Code { get; set; }
            public string Name { get; set; }
            public string Groupdimension { get; set; }
            public Nullable<int> ISBLOCKEDFORMANUALENTRY { get; set; }
            public Nullable<System.DateTime> Activefrom { get; set; }
            public Nullable<System.DateTime> Activeto { get; set; }
            public Nullable<int> Issuspended { get; set; }
            public string Omoperatingunittypename { get; set; }

            public virtual ICollection<ExpCompany> ExpCompany { get; set; }
        }



   
}
