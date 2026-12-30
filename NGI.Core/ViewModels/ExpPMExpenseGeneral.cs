using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.ViewModels
{
    public class ExpPMExpenseGeneral
    {
        public string DataArea { get; set; }
        public string EA_DocNo { get; set; }
        public int LineNumber { get; set; }
        public DateTime TransDate { get; set; }
        public DateTime DocumentDate { get; set; }
        public string CurrencyCode { get; set; }
        public decimal ExchRate { get; set; }
        public string InvoiceId { get; set; }
        public string TaxNumber { get; set; }
        public string CardNo { get; set; }
        public string EmployeeId { get; set; }
        public string Costcenter { get; set; }
        public int AccountType { get; set; }
        public int ExpenseType { get; set; }
        public string Credit_AccountNum { get; set; }
        public decimal Credit_AmountMST { get; set; }
        public decimal Credit_AmountCur { get; set; }
        public string Credit_Txt { get; set; }
        public DateTime Credit_DueDate { get; set; }
        public string Debit_AccountNum { get; set; }
        public string Debit_MainAccount { get; set; }
        public string Debit_PostingProfile { get; set; }
        public string Debit_VATAccount { get; set; }
        public decimal Debit_AmountMST { get; set; }
        public decimal Devit_AmountCur { get; set; }
        public string Debit_TXT { get; set; }
        public int IsVAT { get; set; }
        public string VATCategory { get; set; }
        public decimal BaseAmountMST { get; set; }
        public decimal BaseAmountCur { get; set; }
        public decimal VAT_AmountMST { get; set; }
        public decimal VAT_AmountCur { get; set; }
        public string VAT_TXT { get; set; }
        public string VAT_MainAccount { get; set; }
        public int LimitCheck { get; set; }
        public string FinancingCategory { get; set; }

    }
}
