using NGI.Core.WebInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.WebRepositories
{
    public class ProjectManagerRepo : IProjectManager
    {
        protected GroupwareEntities _db;
        public ProjectManagerRepo(GroupwareEntities db)
        {
            _db = db;
        }
       
    }
}
