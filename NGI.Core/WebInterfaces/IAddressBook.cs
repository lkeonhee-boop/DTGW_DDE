using NGI.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.WebInterfaces
{
    public interface IAddressBook
    {
        
        IQueryable<AddressEBook> GetAddressEbooksByGroupCode(int groupID, int accountID);
        IQueryable<AddressSBook> GetAddressSbooksByGroupCode(int groupID);
        List<AddressEGroup> GetAddressEGroupAllByAccountCode(int accountID);
        List<AddressSGroup> GetAddressSGroupAll();
        List<AddressEGroup> GetAddressEGroupsByAccountCode(int accountID);
        List<AddressSGroup> GetAddressSGroupsUseAll();
        AddressEGroup GetAddressEGroupByCode(int groupID);
        AddressSGroup GetAddressSGroupByCode(int groupID);
        AddressEBook GetAddressEBookByCode(int aebID);
        AddressSBook GetAddressSBookByCode(int asbID);
        int GetAddressEGroupMaxOrderNo();
        void AddAddressEGroup(AddressEGroup aeg, bool saveAudit, int auditAccountID);
        void EditAddressEGroup(AddressEGroup aeg, bool saveAudit, int auditAccountID);
        void DeleteAddressEGroup(int groupID, bool saveAudit, int auditAccountID);
        void AddAddressEBook(AddressEBook aeb, bool saveAudit, int auditAccountID);
        void EditAddressEBook(AddressEBook aeb, bool saveAudit, int auditAccountID);
        void DeleteAddressEBooks(int[] idKey, bool saveAudit, int auditAccountID);
        void ChangeSortingAddressEGroup(int currentID, int newOrderNo, bool saveAudit, int auditAccountID);

        int GetAddressSGroupMaxOrderNo();
        void AddAddressSGroup(AddressSGroup asg, bool saveAudit, int auditAccountID);
        void EditAddressSGroup(AddressSGroup asg, bool saveAudit, int auditAccountID);
        void DeleteAddressSGroup(int groupID, bool saveAudit, int auditAccountID);
        void AddAddressSBook(AddressSBook asb, bool saveAudit, int auditAccountID);
        void EditAddressSBook(AddressSBook asb, bool saveAudit, int auditAccountID);
        void DeleteAddressSBooks(int[] idKey, bool saveAudit, int auditAccountID);
        void ChangeSortingAddressSGroup(int currentID, int newOrderNo, bool saveAudit, int auditAccountID);
        int GetAddressEBookIDByEmailAddress(string emailAddress);
        int GetAddressSBookIDByEmailAddress(string emailAddress);
    }
}
