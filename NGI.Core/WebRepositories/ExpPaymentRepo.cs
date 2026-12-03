using NGI.Core.Models;
using NGI.Core.WebInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.WebRepositories
{
    public class ExpPaymentRepo : IExpPayment
    {
        protected GroupwareEntities _db;
        public ExpPaymentRepo(GroupwareEntities db)
        {
            _db = db;
        }

        public List<ExpPaymentDetail> GetExpPaymentDetailsByTransCode(long id) {
            var eprs = _db.ExpPaymentDetail.Where(m => m.DetailID == id).OrderBy(m => m.ID).ToList();
            return eprs;
        }

    }
}
