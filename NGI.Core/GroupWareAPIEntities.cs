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
    public class GroupWareAPIEntities : DbContext
    {
        public GroupWareAPIEntities()
         : base("name=GroupwareAPIEntities")
        {
            Database.SetInitializer<GroupwareEntities>(null);
        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();
        }

        public virtual DbSet<DT_EA_COAVIEW> DT_EA_COAVIEW { get; set; }

    }
}
