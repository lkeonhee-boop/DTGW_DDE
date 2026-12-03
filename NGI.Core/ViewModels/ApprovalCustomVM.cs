using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.ViewModels
{
    public class ApprovalCustomVM
    {
        //Custom 전자결재 문서를 위한 별도 뷰모델
        //For Custom2

        //For Custom3
        public bool IncludeVat { get; set; }
        public int ExpCurrencyID { get; set; }
        public string Custom2Purpose { get; set; }
        public DateTime Custom2StartDate { get; set; }
        public DateTime Custom2EndDate { get; set; }
        public int custom5DocCostCenterID { get; set; }
        public string refNo { get; set; }
        public string Custom10PrepaymentIDs { get; set; }
    }

    public class ApprovalDocumentRefferenceVM {
        public string DocumentNo { get; set; }
        public string ApprovalDocumentTypeName { get; set; }
        public string Title { get; set; }
        public decimal Amount { get; set; }
        public string AccountName { get; set; }
        public string DepartmentName { get; set; }
        public DateTime? requestDate { get; set; }
        public DateTime? appDate { get; set; }

        public string appStatus { get; set; }
        public int ApprovalDocumentTypeID { get; set; }
        public string ShortName { get; set; }
        public long ApprovalDocumentID { get; set; }
        public DateTime RegDate { get; set; }
        public bool IsApprovalEnd { get; set; }
        public int AccountID { get; set; }
        public string EmpCd { get; set; }
        public int DepartmentID { get; set; }
        public string ExternalCode { get; set; }
        public int TotalCount { get; set; }
        public string CorporationName { get; set; }
    }


}
