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
    public class AddressBookRepo : IAddressBook
    {
        protected GroupwareEntities _db;
        public AddressBookRepo(GroupwareEntities db)
        {
            _db = db;
        }

        public IQueryable<AddressEBook> GetAddressEbooksByGroupCode(int groupID, int accountID)
        {
            if (groupID == 0)
            {
                var addressEBooks = _db.AddressEBook.Where(m => m.AddressEGroup.AccountID == accountID).OrderBy(m => m.Name).AsQueryable();
                return addressEBooks;
            }
            else
            {
                var addressEBooks = _db.AddressEBook.Where(m => m.AddressEGroup.AccountID == accountID && m.AddressEGroupID == groupID).OrderBy(m => m.Name).AsQueryable();
                return addressEBooks;
            }
        }

        public IQueryable<AddressSBook> GetAddressSbooksByGroupCode(int groupID)
        {
            if (groupID == 0)
            {
                var addressSBooks = _db.AddressSBook.OrderBy(m => m.Name).AsQueryable();
                return addressSBooks;
            }
            else
            {
                var addressSBooks = _db.AddressSBook.Where(m => m.AddressSGroupID == groupID).OrderBy(m => m.Name).AsQueryable();
                return addressSBooks;
            }
        }

        public List<AddressEGroup> GetAddressEGroupAllByAccountCode(int accountID)
        {
            var aegs = _db.AddressEGroup.Where(m => m.AccountID == accountID).OrderBy(m => m.OrderNo).ToList();
            return aegs;
        }
        public List<AddressSGroup> GetAddressSGroupAll()
        {
            var asgs = _db.AddressSGroup.OrderBy(m => m.OrderNo).ToList();
            return asgs;
        }

        public List<AddressEGroup> GetAddressEGroupsByAccountCode(int accountID)
        {
            var aegs = _db.AddressEGroup.Where(m => m.StateFlag && m.AccountID == accountID).OrderBy(m => m.OrderNo).ToList();
            return aegs;
        }
        public List<AddressSGroup> GetAddressSGroupsUseAll()
        {
            var asgs = _db.AddressSGroup.Where(m => m.StateFlag).OrderBy(m => m.OrderNo).ToList();
            return asgs;
        }

        public AddressEGroup GetAddressEGroupByCode(int groupID)
        {
            var aeg = _db.AddressEGroup.Find(groupID);
            return aeg;
        }

        public AddressSGroup GetAddressSGroupByCode(int groupID)
        {
            var asg = _db.AddressSGroup.Find(groupID);
            return asg;
        }

        public AddressEBook GetAddressEBookByCode(int aebID)
        {
            var aeb = _db.AddressEBook.Find(aebID);
            return aeb;
        }

        public AddressSBook GetAddressSBookByCode(int asbID)
        {
            var asb = _db.AddressSBook.Find(asbID);
            return asb;
        }

        public int GetAddressEGroupMaxOrderNo()
        {
            int maxOrderNo = 1;
            maxOrderNo = maxOrderNo + _db.AddressEGroup.DefaultIfEmpty().Max(p => p == null ? 0 : p.OrderNo);
            return maxOrderNo;
        }

        public void AddAddressEGroup(AddressEGroup aeg, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.AddressEGroup.Add(aeg);
            _db.SaveChanges();
        }

        public void EditAddressEGroup(AddressEGroup aeg, bool saveAudit, int auditAccountID)
        {
            _db.Entry(aeg).State = EntityState.Modified;
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.SaveChanges();
        }

        public void DeleteAddressEGroup(int groupID, bool saveAudit, int auditAccountID)
        {
            AddressEGroup aeg = _db.AddressEGroup.Find(groupID);
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.AddressEGroup.Remove(aeg);
            _db.SaveChanges();
        }

        public void AddAddressEBook(AddressEBook aeb, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.AddressEBook.Add(aeb);
            _db.SaveChanges();
        }

        public void EditAddressEBook(AddressEBook aeb, bool saveAudit, int auditAccountID)
        {
            _db.Entry(aeb).State = EntityState.Modified;
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.SaveChanges();
        }

        public void DeleteAddressEBooks(int[] idKey, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            for (int i = 0; i < idKey.Length; i++)
            {
                int key = idKey[i];
                var aeb = _db.AddressEBook.Find(key);
                _db.AddressEBook.Remove(aeb);
            }
            _db.SaveChanges();

        }

        public void ChangeSortingAddressEGroup(int currentID, int newOrderNo, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            int accountID = _db.AddressEGroup.Where(m => m.ID == currentID).Select(m => m.AccountID).FirstOrDefault();
            var aegs = _db.AddressEGroup.Where(m => m.AccountID == accountID).OrderBy(m => m.OrderNo).ToList();
            int i = 1;
            foreach (var item in aegs)
            {
                if (i == newOrderNo)
                {
                    if (item.ID == currentID)
                    {
                        item.OrderNo = newOrderNo;
                        _db.Entry(item).State = EntityState.Modified;
                        i = i + 1;
                    }
                    else
                    {
                        i = i + 1;
                        item.OrderNo = i;
                        _db.Entry(item).State = EntityState.Modified;
                        i = i + 1;
                    }

                }
                else
                {
                    if (item.ID == currentID)
                    {
                        item.OrderNo = newOrderNo;
                        _db.Entry(item).State = EntityState.Modified;
                    }
                    else
                    {
                        item.OrderNo = i;
                        _db.Entry(item).State = EntityState.Modified;
                        i = i + 1;
                    }
                }
            }
            _db.SaveChanges();
        }


        public int GetAddressSGroupMaxOrderNo()
        {
            int maxOrderNo = 1;
            maxOrderNo = maxOrderNo + _db.AddressSGroup.DefaultIfEmpty().Max(p => p == null ? 0 : p.OrderNo);
            return maxOrderNo;
        }
        public void AddAddressSGroup(AddressSGroup asg, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.AddressSGroup.Add(asg);
            _db.SaveChanges();
        }

        public void EditAddressSGroup(AddressSGroup asg, bool saveAudit, int auditAccountID)
        {
            _db.Entry(asg).State = EntityState.Modified;
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.SaveChanges();
        }

        public void DeleteAddressSGroup(int groupID, bool saveAudit, int auditAccountID)
        {
            AddressSGroup asg = _db.AddressSGroup.Find(groupID);
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.AddressSGroup.Remove(asg);
            _db.SaveChanges();
        }

        public void AddAddressSBook(AddressSBook asb, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.AddressSBook.Add(asb);
            _db.SaveChanges();
        }

        public void EditAddressSBook(AddressSBook asb, bool saveAudit, int auditAccountID)
        {
            _db.Entry(asb).State = EntityState.Modified;
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.SaveChanges();
        }

        public void DeleteAddressSBooks(int[] idKey, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            for (int i = 0; i < idKey.Length; i++)
            {
                int key = idKey[i];
                var asb = _db.AddressSBook.Find(key);
                _db.AddressSBook.Remove(asb);
            }
            _db.SaveChanges();
        }

        public void ChangeSortingAddressSGroup(int currentID, int newOrderNo, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            var asgs = _db.AddressSGroup.OrderBy(m => m.OrderNo).ToList();
            int i = 1;
            foreach (var item in asgs)
            {
                if (i == newOrderNo)
                {
                    if (item.ID == currentID)
                    {
                        item.OrderNo = newOrderNo;
                        _db.Entry(item).State = EntityState.Modified;
                        i = i + 1;
                    }
                    else
                    {
                        i = i + 1;
                        item.OrderNo = i;
                        _db.Entry(item).State = EntityState.Modified;
                        i = i + 1;
                    }
                }
                else
                {
                    if (item.ID == currentID)
                    {
                        item.OrderNo = newOrderNo;
                        _db.Entry(item).State = EntityState.Modified;
                    }
                    else
                    {
                        item.OrderNo = i;
                        _db.Entry(item).State = EntityState.Modified;
                        i = i + 1;
                    }
                }
            }
            _db.SaveChanges();
        }

        public int GetAddressEBookIDByEmailAddress(string emailAddress)
        {
            int id = 0;
            id = _db.AddressEBook.Where(m => m.Email == emailAddress).Select(m => m.ID).FirstOrDefault();
            return id;
        }

        public int GetAddressSBookIDByEmailAddress(string emailAddress)
        {
            int id = 0;
            id = _db.AddressSBook.Where(m => m.Email == emailAddress).Select(m => m.ID).FirstOrDefault();
            return id;
        }



    }
}
