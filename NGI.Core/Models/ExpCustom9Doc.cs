using NGI.Common.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.Models
{
    public partial class DT_EA_PAYMENTDETAIL
    {
        [Key]
        public long RECID { get; set; }
        public string REQUESTKEY { get; set; }
        public long TRANSRECID { get; set; }
        public long DETAILRECID { get; set; }
        public long VENDTRANSRECID { get; set; }
        public string VENDORACCOUNT { get; set; }
        public string VENDORNAME { get; set; }
        public decimal AMOUNTCUR { get; set; }
        public string CURRENCYCODE { get; set; }
        public decimal EXCHRATE { get; set; }
        public decimal AMOUNTMST { get; set; }
        public string TRANSDATE { get; set; }
        public string DATAAREAID { get; set; }
        public long PARTITION { get; set; }
        public int RECVERSION { get; set; }
        public System.DateTime MODIFIEDDATETIME { get; set; }
        public string MODIFIEDBY { get; set; }
        public System.DateTime CREATEDDATETIME { get; set; }
        public string CREATEDBY { get; set; }
        public string INVOICE { get; set; }
        public string DESCRIPTION { get; set; }
        public string EADOCNO { get; set; }
    }


    public partial class DT_EA_PAYMENTREQ
    {
        [Key]
        public long RECID { get; set; }
        public string JOURNALNUM { get; set; }
        public string DESCRIPTION { get; set; }
        public string CREATEEMPLOYEE { get; set; }
        public string REQUESTKEY { get; set; }
        public string BUSINESSAREA { get; set; }
        public string BUSINESSUNIT { get; set; }
        public string EADOCNO { get; set; }
        public string REQUESTDATE { get; set; }
        public string DATAAREAID { get; set; }
        public long PARTITION { get; set; }
        public int RECVERSION { get; set; }
        public System.DateTime MODIFIEDDATETIME { get; set; }
        public string MODIFIEDBY { get; set; }
        public System.DateTime CREATEDDATETIME { get; set; }
        public string CREATEDBY { get; set; }
    }

    public partial class DT_EA_PAYMENTTRANS
    {
        [Key]
        public long RECID { get; set; }
        public string REQUESTKEY { get; set; }
        public long TRANSRECID { get; set; }
        public decimal AMOUNTMST { get; set; }
        public string VENDORACCOUNT { get; set; }
        public string VENDORNAME { get; set; }
        public decimal AMOUNTCUR { get; set; }
        public string CURRENCYCODE { get; set; }
        public decimal EXCHRATE { get; set; }
        public int OFFSETACCOUNTTYPE { get; set; }
        public string PAYMENTTYPE { get; set; }
        public string PAYMENTACCOUNT { get; set; }
        public string TRANSDATE { get; set; }
        public string DATAAREAID { get; set; }
        public long PARTITION { get; set; }
        public int RECVERSION { get; set; }
        public System.DateTime MODIFIEDDATETIME { get; set; }
        public string MODIFIEDBY { get; set; }
        public System.DateTime CREATEDDATETIME { get; set; }
        public long CREATEDTRANSACTIONID { get; set; }
    }

}
