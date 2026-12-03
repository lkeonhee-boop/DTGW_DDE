using NGI.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.WebInterfaces
{
    public interface IExpCustom9Doc
    {
        List<DT_EA_PAYMENTTRANS> GetDT_EA_PAYMENTTRANS(string requestkey, string dataarea);
        List<DT_EA_PAYMENTDETAIL> GetDT_EA_PAYMENTDETAIL(string requestkey, long transrecid);
        List<DT_EA_PAYMENTREQ> GetDT_EA_PAYMENTREQ(string requestkey, string dataarea);
        int CheckValidationExpPaymentReq(string refNo, int accountID);
    }
}
