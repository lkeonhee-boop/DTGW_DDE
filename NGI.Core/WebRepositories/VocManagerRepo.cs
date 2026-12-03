using NGI.Core.Models;
using NGI.Core.WebInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.WebRepositories
{
   public class VocManagerRepo : IVocManager
    {
        protected GroupwareEntities _db;
        public VocManagerRepo(GroupwareEntities db) { _db = db; }

        public List<AccountVocManager> GetVOCManagerListAll()
        {
            var managers = _db.AccountVocManager.ToList();
            return managers;
        }

        public void AddVOCManager(int[] idKey)
        {
            List<int> accountIDs = new List<int>(idKey);
            var preAccounts = _db.AccountVocManager.ToList();
            foreach (var ac in preAccounts)
            {
                if (!accountIDs.Where(m => m == ac.AccountID).Any())
                {
                    _db.AccountVocManager.Remove(ac);
                }
            }

            foreach (var accountID in accountIDs)
            {
                if (!preAccounts.Where(m => m.AccountID == accountID).Any())
                {
                    var account = _db.Account.Find(accountID);
                    var number = "";
                    var detail = account.AccountDetail.FirstOrDefault();
                    if(detail != null)
                    {
                        number = detail.MobileNumber;
                    }
                    AccountVocManager avm = new AccountVocManager
                    {
                        CompanyCode = 31,
                        AccountID = accountID,
                        AccountName = account.AccountName,
                        Email = account.Email,
                        ManagerType = "user",
                        MobileNumber = number
                    };
                    _db.AccountVocManager.Add(avm);
                }
            }
          
            _db.SaveChanges();
        }

        public void DeleteVOCManager(int idKey)
        {
            var manager = _db.AccountVocManager.Find(idKey);
            _db.AccountVocManager.Remove(manager);
            _db.SaveChanges();
        }

    }
}
