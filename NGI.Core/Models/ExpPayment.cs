using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.Models
{
    public partial class ExpPaymentReq
    {
        public ExpPaymentReq()
        {
            this.ExpPaymentTrans = new HashSet<ExpPaymentTrans>();
        }
        [Key]
        public long ID { get; set; }
        [ForeignKey("ApprovalDocument")]
        public long DocumentID { get; set; }
        public string Dataareaid { get; set; }
        public string Journalnum { get; set; }
        public string Requestkey { get; set; }
        public Nullable<System.DateTime> ReqDate { get; set; }
        public string Description { get; set; }
        public string Createemployee { get; set; }
        public string Businessarea { get; set; }
        public string Businessunit { get; set; }
        public string Eadocno { get; set; }
        public string Requestdate { get; set; }
        public Nullable<long> Partition { get; set; }
        public Nullable<long> Recid { get; set; }
        public Nullable<int> Recversion { get; set; }
        public Nullable<System.DateTime> Modifieddatetime { get; set; }
        public string Modifiedby { get; set; }
        public Nullable<System.DateTime> Createddatetime { get; set; }
        public string Createdby { get; set; }

        public virtual ApprovalDocument ApprovalDocument { get; set; }
        public virtual ICollection<ExpPaymentTrans> ExpPaymentTrans { get; set; }
    }


    public partial class ExpPaymentTrans
    {
        public ExpPaymentTrans()
        {
            this.ExpPaymentDetail = new HashSet<ExpPaymentDetail>();
        }
        [Key]
        public long ID { get; set; }
        [ForeignKey("ExpPaymentReq")]
        public long ReqID { get; set; }
        public System.DateTime TransDateD { get; set; }
        public string Vendorname { get; set; }
        public decimal Amountcur { get; set; }
        public string Currencycode { get; set; }
        public decimal Exchrate { get; set; }
        public decimal Amountmst { get; set; }
        public string Paymenttype { get; set; }
        public string Paymentaccount { get; set; }
        public string Requestkey { get; set; }
        public long Transrecid { get; set; }
        public string Vendoraccount { get; set; }
        public Nullable<int> Offsetaccounttype { get; set; }
        public string Transdate { get; set; }
        public string Dataareaid { get; set; }
        public Nullable<long> Partition { get; set; }
        public Nullable<long> Recid { get; set; }
        public Nullable<int> Recversion { get; set; }
        public Nullable<System.DateTime> Modifieddatetime { get; set; }
        public string Modifiedby { get; set; }
        public Nullable<System.DateTime> Createddatetime { get; set; }
        public Nullable<long> Createdtransactionid { get; set; }

        public virtual ICollection<ExpPaymentDetail> ExpPaymentDetail { get; set; }
        public virtual ExpPaymentReq ExpPaymentReq { get; set; }
    }

    public partial class ExpPaymentDetail
    {
        [Key]
        public long ID { get; set; }
        [ForeignKey("ExpPaymentTrans")]
        public long DetailID { get; set; }
        public System.DateTime InDate { get; set; }
        public string Vendorname { get; set; }
        public decimal Amountcur { get; set; }
        public string Currencycode { get; set; }
        public decimal Exchrate { get; set; }
        public decimal Amountmst { get; set; }
        public string Requestkey { get; set; }
        public long Transrecid { get; set; }
        public Nullable<long> Detailrecid { get; set; }
        public Nullable<long> Vendtransrecid { get; set; }
        public string Vendoraccount { get; set; }
        public string Transdate { get; set; }
        public string Dataareaid { get; set; }
        public Nullable<long> Partition { get; set; }
        public Nullable<long> Recid { get; set; }
        public Nullable<int> Recversion { get; set; }
        public Nullable<System.DateTime> Modifieddatetime { get; set; }
        public string Modifiedby { get; set; }
        public Nullable<System.DateTime> Createddatetime { get; set; }
        public string Createdby { get; set; }
        public string Invoice { get; set; }
        public string Description { get; set; }
        public string RefDocumentNo { get; set; }//2022-05-27 : 지급기안서 지출관련문서 참조키
        public Nullable<long> RefDocID { get; set; }//2022-05-27 : 지급기안서 지출관련문서 참조키

        public virtual ExpPaymentTrans ExpPaymentTrans { get; set; }
    }


    public partial class ExpPaymentStatus{
        [Key]
        public long ID { get; set; }
        [ForeignKey("ApprovalDocument")]
        public long ApprovalDocumentID { get; set; }
        public bool IsReturn { get; set; }
        public virtual ApprovalDocument ApprovalDocument { get; set; }
    }

}
