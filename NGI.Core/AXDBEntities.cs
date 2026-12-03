using NGI.Core.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core
{
    public class AXDBEntities : DbContext
    {
        public AXDBEntities()
         : base("name=AXDBEntities")
        {
            Database.SetInitializer<GroupwareEntities>(null);
        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();
        }

        public virtual DbSet<DT_EA_PAYMENTREQ> DT_EA_PAYMENTREQ { get; set; }
        public virtual DbSet<DT_EA_PAYMENTTRANS> DT_EA_PAYMENTTRANS { get; set; }
        public virtual DbSet<DT_EA_PAYMENTDETAIL> DT_EA_PAYMENTDETAIL { get; set; }


    }
}
