using NGI.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.WebInterfaces
{
    public interface IExpPayment
    {
        List<ExpPaymentDetail> GetExpPaymentDetailsByTransCode(long id);
    }
}
