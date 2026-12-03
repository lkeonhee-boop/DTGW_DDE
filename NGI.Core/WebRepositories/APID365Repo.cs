using NGI.Core.Models;
using NGI.Core.WebInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.WebRepositories
{
    public class APID365Repo : IAPID365
    {
        protected GroupWareAPIEntities _db;
        public APID365Repo(GroupWareAPIEntities db)
        {
            _db = db;
        }

        public List<DT_EA_COAVIEW> GetTest() {
            var list = _db.DT_EA_COAVIEW.ToList();
            return list;
        }

    }
}
