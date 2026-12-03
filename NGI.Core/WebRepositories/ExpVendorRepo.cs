using NGI.Core.Models;
using NGI.Core.WebInterfaces;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.WebRepositories
{
    public class ExpVendorRepo : IExpVendor
    {
        protected GroupwareEntities _db;
        public ExpVendorRepo(GroupwareEntities db)
        {
            _db = db;
        }

        public ExpVendorTemp GetExpVendorTemp(int accountID)
        {
            var eprt = _db.ExpVendorTemp.Where(m => m.ExpTempAccount.AccountID == accountID && m.ExpTempAccount.TempType == 3).FirstOrDefault();
            return eprt;
        }

        public List<ExpVendGroup> GetExpVendGroupAllByCompanyID(int companyID)
        {
            var vendGroups = _db.ExpVendGroup.Where(m => m.ExpCompanyID == companyID).OrderBy(m => m.ID).ToList();
            return vendGroups;
        }

        public List<ExpBankGroup> GetExpBankGroupByCompanyID(int companyID)
        {
            var bankGroups = _db.ExpBankGroup.Where(m => m.ExpCompanyID == companyID).OrderBy(m => m.ID).ToList();
            return bankGroups;
        }

        public ExpTempAccount GetExpTempAccountByAccountCode(int accountID, int tempType) {
            var eta = _db.ExpTempAccount.Where(m => m.AccountID == accountID && m.TempType == tempType).FirstOrDefault();
            return eta;
        }

        public ExpVendorTemp AddExpVendorTemp(int accountID) {
            var eta = _db.ExpTempAccount.Where(m => m.AccountID == accountID && m.TempType == 3).FirstOrDefault();
            var evg = _db.ExpVendGroup.OrderBy(m => m.ID).FirstOrDefault();
            var cur = _db.ExpCurrency.Where(m => m.Code == "KRW").FirstOrDefault();
            //신청구분 신규:0 , 변경:2 , 중지:1
            //국내:1, 국외:0 
            ExpVendorTemp evt = new ExpVendorTemp { 
                TempAccountID = eta.ID,
                InputText = "",
                InputType = 0,
                VendGroupID = evg.ID,
                DomesticCheck = 1,
                VendorName = "",
                RepresentName = "",
                BizReqno = "",
                PhoneNo = "",
                FaxNo = "",
                AddressText = "",
                MobileNo = "",
                Email = "",
                CurrencyID = cur.ID,
                CustomerID = 0,
                IsCheckVATNum = 1,//국내/국외 DomesticCheck 동시에 값 컨트롤
                IsHold = 0,//중지일때만 1, InputType 동시에 값 컨트롤
                BankCurrencyID = 0,
                BankgroupID = 0,
                AccountNum = "",
                SwiftNo = "",
                BankIban = "",
                BankAccountOwner = "",
                BankAddress = "",
                ZipCode = "",
                RetailGroupID = 1
            };
            _db.ExpVendorTemp.Add(evt);
            _db.SaveChanges();

            return evt;
        }

        public ExpCustomer GetExpCustomerByCode(int custCode) {
            var cust = _db.ExpCustomer.Find(custCode);
            return cust;
        }

        public void ChangeInputType(long tempID, int inputType) {
            var evt = _db.ExpVendorTemp.Find(tempID);

            var evg = _db.ExpVendGroup.OrderBy(m => m.ID).FirstOrDefault();
            var cur = _db.ExpCurrency.Where(m => m.Code == "KRW").FirstOrDefault();

            evt.InputText = "";
            evt.InputType = inputType;
            evt.VendGroupID = evg.ID;
            evt.DomesticCheck = 1;
            evt.VendorName = "";
            evt.RepresentName = "";
            evt.BizReqno = "";
            evt.PhoneNo = "";
            evt.FaxNo = "";
            evt.AddressText = "";
            evt.MobileNo = "";
            evt.Email = "";
            evt.CurrencyID = cur.ID;
            evt.CustomerID = 0;
            evt.IsCheckVATNum = 1;//국내/국외 DomesticCheck 동시에 값 컨트롤
            evt.BankCurrencyID = 0;
            evt.BankgroupID = 0;
            evt.AccountNum = "";
            evt.SwiftNo = "";
            evt.BankIban = "";
            evt.BankAccountOwner = "";
            evt.BankAddress = "";
            evt.ZipCode = "";
            evt.RetailGroupID = 1;
            //신청구분 신규:0 , 변경:2 , 중지:1
            switch (inputType) {
                case 0:
                    evt.IsHold = 0;
                    break;
                case 1:
                    evt.IsHold = inputType;
                    break;
                case 2:
                    evt.IsHold = 0;
                    break;
            }
            _db.Entry(evt).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public void ChangeCustomer(int accountID, int custID) {
            var cust = _db.ExpCustomer.Find(custID);
            var evt = _db.ExpVendorTemp.Where(m => m.ExpTempAccount.AccountID == accountID && m.ExpTempAccount.TempType == 3).FirstOrDefault();

            evt.VendGroupID = cust.ExpVendGroupID;
            evt.DomesticCheck = 1;
            evt.VendorName = cust.VendName;
            evt.RepresentName = cust.OwnerName;
            evt.BizReqno = cust.VatKrBizRegNo;
            evt.PhoneNo = cust.PhoneNo;
            evt.FaxNo = cust.FaxNo;
            evt.AddressText = cust.VatKrAddress;
            evt.MobileNo = cust.MobileNo;
            evt.Email = cust.Email;
            evt.CurrencyID = cust.CurrencyID;
            evt.CustomerID = cust.ID;
            evt.IsCheckVATNum = 1;//국내/국외 DomesticCheck 동시에 값 컨트롤
            evt.BankCurrencyID = cust.BankCurrencyID;
            evt.BankgroupID = cust.ExpBankGroupID;
            evt.AccountNum = cust.BankAccountNum;
            evt.SwiftNo = cust.SwiftCode;
            evt.BankIban = cust.IbanCode;
            evt.BankAccountOwner = cust.BankAccountOwner;
            evt.BankAddress = cust.BankAddress;
            evt.ZipCode = cust.ZipCode;
            evt.RetailGroupID = cust.RetailGroupID;

            if (evt.BankCurrencyID == null) {
                evt.BankCurrencyID = 0;
            }

            if (evt.BankgroupID == null) {
                evt.BankgroupID = 0;
            }

            _db.Entry(evt).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public void ChangeInputText(long tempID, string inputText) {
            var evt = _db.ExpVendorTemp.Find(tempID);
            evt.InputText = inputText;
            _db.Entry(evt).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public void ChangeVendGroupID(long tempID, int vendGroupID) {
            var evt = _db.ExpVendorTemp.Find(tempID);
            evt.VendGroupID = vendGroupID;
            _db.Entry(evt).State = EntityState.Modified;
            _db.SaveChanges();

            var evg = evt.ExpVendGroup;
            if (!evg.RetailCheck) {
                evt.RetailGroupID = 1;
                _db.Entry(evt).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public void ChangeRetailGroupID(long tempID, int retailGroupID) {
            var evt = _db.ExpVendorTemp.Find(tempID);
            evt.RetailGroupID = retailGroupID;
            _db.Entry(evt).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public void ChangeDomesticCheck(long tempID, int domesticCheck) {
            var evt = _db.ExpVendorTemp.Find(tempID);
            evt.DomesticCheck = domesticCheck;
            evt.IsCheckVATNum = domesticCheck;//국내/국외 DomesticCheck 동시에 값 컨트롤
            if (evt.DomesticCheck == 0)
            {
                evt.BizReqno = "";
            }
            else {
                var customerID = evt.CustomerID;
                var ec = _db.ExpCustomer.Find(customerID);
                if (ec != null) {
                    var bNo = _db.ExpCustomer.Find(customerID).VatKrBizRegNo;
                    evt.BizReqno = bNo;
                }
            }
            _db.Entry(evt).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public void ChangeText(long tempID, string textVal, string flag) {
            var evt = _db.ExpVendorTemp.Find(tempID);
            switch (flag) {
                case "custom4DocVendorName":
                    evt.VendorName = textVal;
                    break;
                case "custom4DocRepresentName":
                    evt.RepresentName = textVal;
                    break;
                case "custom4DocBizReqno":
                    evt.BizReqno = textVal;
                    break;
                case "custom4DocPhoneNo":
                    evt.PhoneNo = textVal;
                    break;
                case "custom4DocFaxNo":
                    evt.FaxNo = textVal;
                    break;
                case "custom4DocAddressText":
                    evt.AddressText = textVal;
                    break;
                case "custom4DocMobileNo":
                    evt.MobileNo = textVal;
                    break;
                case "custom4DocEmail":
                    evt.Email = textVal;
                    break;
                case "custom4DocSwiftNo":
                    evt.SwiftNo = textVal;
                    break;
                case "custom4DocBankAccountOwner":
                    evt.BankAccountOwner = textVal;
                    break;
                case "custom4DocAccountNum":
                   // evt.AccountNum = textVal;
                    evt.AccountNum = NGI.Common.Helpers.Encrypts.EncryptByAES256(textVal);

                    break;
                case "custom4DocBankIban":
                    evt.BankIban = textVal;
                    break;
                case "custom4DocBankAddress":
                    evt.BankAddress = textVal;
                    break;
            }
            _db.Entry(evt).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public void ChangeCurrencyID(long tempID, int currencyID) {
            var evt = _db.ExpVendorTemp.Find(tempID);
            evt.CurrencyID = currencyID;
            _db.Entry(evt).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public void ChangeBankgroupID(long tempID, int bankGroupID) {
            var evt = _db.ExpVendorTemp.Find(tempID);
            evt.BankgroupID = bankGroupID;
            _db.Entry(evt).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public void ChangeBankCurrencyID(long tempID, int bankCurrencyID) {
            var evt = _db.ExpVendorTemp.Find(tempID);
            evt.BankCurrencyID = bankCurrencyID;
            _db.Entry(evt).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public int CheckValidationExpVendor(int accountID) {
            int result = 0;
            //3 : 구매처등록
            var evt = _db.ExpVendorTemp.Where(m => m.ExpTempAccount.AccountID == accountID && m.ExpTempAccount.TempType == 3).FirstOrDefault();
            //사유 1, 회사명 2, 대표자 3, 국내일때 사업자등록번호 국외는 제외 4, 변경-중지인 경우 CustomerID = 0 일수 없다 5
            if (string.IsNullOrEmpty(evt.InputText))
            {
                result = 1;
                return result;
            }

            if (string.IsNullOrEmpty(evt.VendorName))
            {
                result = 2;
                return result;
            }

            if (string.IsNullOrEmpty(evt.RepresentName))
            {
                result = 3;
                return result;
            }

            if (string.IsNullOrEmpty(evt.BizReqno))
            {
                if (evt.DomesticCheck == 1) {
                    result = 4;
                    return result;
                }
                
            }

            if (evt.CustomerID == 0 || evt.CustomerID == null) {
                //신청구분 신규:0 , 변경:2 , 중지:1
                if (evt.InputType != 0)
                {
                    result = 5;
                    return result;
                }
            }

            if (evt.ExpVendGroup.RetailCheck) {
                if (evt.RetailGroupID == 1)
                {
                    result = 9;
                    return result;
                }
            }

            //BankAccount 값이 있는 경우에만
            if (!string.IsNullOrEmpty(evt.AccountNum)) {
                //2021-01-28 : VOC 177 중지시에만 환종 필수 아님으로 수정
                if (evt.BankCurrencyID == 0 && evt.InputType != 1)
                {
                    result = 6;
                    return result;
                }

                if (evt.BankgroupID == 0)
                {
                    result = 7;
                    return result;
                }

                if (string.IsNullOrEmpty(evt.BankAccountOwner))
                {
                    result = 8;
                    return result;
                }

                //스위프트 코드는 필수 항목에서 제외함.
                //if (string.IsNullOrEmpty(evt.SwiftNo))
                //{
                //    result = 9;
                //    return result;
                //}
            }

            //if (evt.DomesticCheck == 1) {
            //    var busNo = evt.BizReqno.Replace("-","");
            //    if (!BusinessNoChk(busNo)) {
            //        result = 10;
            //        return result;
            //    }
            //}

            //if (!string.IsNullOrEmpty(evt.BankIban)) {
            //    if (!ValidateBankAccount(evt.BankIban)) {
            //        result = 11;
            //        return result;
            //    }
            //}

            return result;
        }

        //사업자등록번호 유효성 체크
        private bool BusinessNoChk(string biz_no)
        {
            int sum = 0;
            int checknum = 0;
            int[] arrNumList = new int[10];
            int[] arrCheckNum = { 1, 3, 7, 1, 3, 7, 1, 3, 5 };

            for (int i = 0; i < 10; i++)
            {
                arrNumList[i] = Convert.ToInt32(biz_no[i].ToString());
            }

            for (int i = 0; i < 9; i++)
            {
                sum += arrNumList[i] * arrCheckNum[i];
            }
            sum += ((arrNumList[8] * 5) / 10);
            checknum = (10 - sum % 10) % 10;

            return (checknum == arrNumList[9]);
        }

        private bool ValidateBankAccount(string bankAccount)
        {
            bankAccount = bankAccount.ToUpper(); //IN ORDER TO COPE WITH THE REGEX BELOW
            if (String.IsNullOrEmpty(bankAccount))
                return false;
            else if (bankAccount.Length < 4)
                return false;
            else if (System.Text.RegularExpressions.Regex.IsMatch(bankAccount, "^[A-Z0-9]"))
            {
                bankAccount = bankAccount.Replace(" ", String.Empty);
                string bank =
                bankAccount.Substring(4, bankAccount.Length - 4) + bankAccount.Substring(0, 4);
                int asciiShift = 55;
                StringBuilder sb = new StringBuilder();
                foreach (char c in bank)
                {
                    int v;
                    if (Char.IsLetter(c)) v = c - asciiShift;
                    else v = int.Parse(c.ToString());
                    sb.Append(v);
                }
                string checkSumString = sb.ToString();
                int checksum = int.Parse(checkSumString.Substring(0, 1));
                for (int i = 1; i < checkSumString.Length; i++)
                {
                    int v = int.Parse(checkSumString.Substring(i, 1));
                    checksum *= 10;
                    checksum += v;
                    checksum %= 97;
                }
                return checksum == 1;
            }
            else
                return false;
        }

        public ExpCurrency GetExpCurrencyByCode(int currencyID) {
            var cur = _db.ExpCurrency.Find(currencyID);
            return cur;
        }

        public ExpBankGroup GetExpBankGroupByCode(int bankGroupID) {
            var bankGroup = _db.ExpBankGroup.Find(bankGroupID);
            return bankGroup;
        }

        public List<ExpRetailGroup> GetExpRetailGroupAll() {
            var lists = _db.ExpRetailGroup.OrderBy(m => m.ID).ToList();
            return lists;
        }

        public void ChangeZipCode(long tempID, string zipCode, string address) {
            var evt = _db.ExpVendorTemp.Find(tempID);
            evt.ZipCode = zipCode;
            evt.AddressText = address;
            _db.Entry(evt).State = EntityState.Modified;
            _db.SaveChanges();
        }

    }
}
