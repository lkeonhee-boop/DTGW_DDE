using NGI.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.WebInterfaces
{
    public interface IExpVendor
    {
        ExpVendorTemp GetExpVendorTemp(int accountID);
        List<ExpVendGroup> GetExpVendGroupAllByCompanyID(int companyID);
        List<ExpBankGroup> GetExpBankGroupByCompanyID(int companyID);
        ExpTempAccount GetExpTempAccountByAccountCode(int accountID, int tempType);
        ExpVendorTemp AddExpVendorTemp(int accountID);
        ExpCustomer GetExpCustomerByCode(int custCode);
        void ChangeInputType(long tempID,int inputType);
        void ChangeCustomer(int accountID, int custID);
        void ChangeInputText(long tempID,string inputText);
        void ChangeVendGroupID(long tempID, int vendGroupID);
        void ChangeRetailGroupID(long tempID, int retailGroupID);
        void ChangeDomesticCheck(long tempID, int domesticCheck);
        void ChangeText(long tempID, string textVal,string flag);
        void ChangeCurrencyID(long tempID,int currencyID);
        void ChangeBankgroupID(long tempID, int bankGroupID);
        void ChangeBankCurrencyID(long tempID, int bankCurrencyID);
        int CheckValidationExpVendor(int accountID);
        ExpCurrency GetExpCurrencyByCode(int currencyID);
        ExpBankGroup GetExpBankGroupByCode(int bankGroupID);
        List<ExpRetailGroup> GetExpRetailGroupAll();
        void ChangeZipCode(long tempID, string zipCode, string address);
    }
}
