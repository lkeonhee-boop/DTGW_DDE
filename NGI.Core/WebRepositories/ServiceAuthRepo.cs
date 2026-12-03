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
    public class ServiceAuthRepo : IServiceAuth
    {
        protected GroupwareEntities _db;
        public ServiceAuthRepo(GroupwareEntities db)
        {
            _db = db;
        }

        public bool CheckAuthWindow(int menuID, int accountID)
        {
            var chk = false;
            var groupID = _db.Account.Where(m => m.ID == accountID).Select(m => m.AccountGroupID).FirstOrDefault();
            if (groupID == 0)
            {
                return chk;
            }
            chk = _db.GroupMenuAuth.Where(m => m.MenuID == menuID && m.AccountGroupID == groupID && m.AccountGroup.StateFlag).Any();
            return chk;
        }

        public List<Menu> GetMenusByGroupCode(int groupID)
        {
            var menus = _db.GroupMenuAuth.Where(m => m.Menu.StateFlag && m.AccountGroupID == groupID && m.Menu.ClickType).Select(m => m.Menu).OrderBy(m => m.ParentID).ThenBy(m => m.OrderNo).ToList();
            return menus;

        }

        public List<bool> GetAuthsOfMenu(string controllerName, string actionName, int accountID)
        {
            List<bool> menuAuth = new List<bool>
            {
                false,
                false,
                false
            };

            //group이 변경되었을 수 있으므로 실시간 호출
            var groupID = _db.Account.Where(m => m.ID == accountID).Select(m => m.AccountGroupID).FirstOrDefault();
            if (groupID == 0)
            {
                return menuAuth;
            }

            var groupMenuAuth = _db.GroupMenuAuth.Where(m => m.Menu.ControllerName == controllerName && m.Menu.ActionName == actionName && m.AccountGroupID == groupID).FirstOrDefault();
            if (groupMenuAuth != null)
            {
                menuAuth[0] = groupMenuAuth.CreateAuth;
                menuAuth[1] = groupMenuAuth.UpdateAuth;
                menuAuth[2] = groupMenuAuth.DeleteAuth;
            }
            return menuAuth;
        }

        public void AddGroupMenuAuthOfFixedGroup(int menuID)
        {
            var groupIDs = _db.AccountGroup.Where(m => m.StateFlag && m.FixedAuthority).Select(m => m.ID).ToList();
            foreach (var groupID in groupIDs)
            {
                var chk = _db.GroupMenuAuth.Where(m => m.MenuID == menuID && m.AccountGroupID == groupID).Any();
                if (!chk)
                {
                    GroupMenuAuth gma = new GroupMenuAuth
                    {
                        MenuID = menuID,
                        AccountGroupID = groupID,
                        CreateAuth = true,
                        UpdateAuth = true,
                        DeleteAuth = true
                    };
                    _db.GroupMenuAuth.Add(gma);
                }
            }
            _db.SaveChanges();
        }

        public void RemoveGroupMenuAuthOfFixedGroup(int menuID)
        {
            var menus = _db.GroupMenuAuth.Where(m => m.MenuID == menuID).ToList();
            if (menus.Count() > 0)
            {
                _db.GroupMenuAuth.RemoveRange(menus);
                _db.SaveChanges();
            }

        }

        public void AddAccountsToGroup(string[] idKey, int groupID, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            for (int i = 0; i < idKey.Length; i++)
            {
                string keys = idKey[i];
                int accountID = Convert.ToInt32(keys);
                var account = _db.Account.Find(accountID);
                if (account != null)
                {
                    account.AccountGroupID = groupID;
                    _db.Entry(account).State = EntityState.Modified;
                }
            }
            _db.SaveChanges();
        }

        public void DeleteAccountsFromGroup(string[] idKey, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            List<string> list = new List<string>(idKey);
            var accountIDs = list.Select(int.Parse).ToList();
            var accounts = _db.Account.Where(m => accountIDs.Contains(m.ID)).ToList();
            int gID = _db.AccountGroup.Where(m => m.AccountGroupName == "DefaultGroup").Select(m => m.ID).FirstOrDefault();
            foreach (var account in accounts)
            {
                account.AccountGroupID = gID;
                _db.Entry(account).State = EntityState.Modified;
            }
            _db.SaveChanges();
        }

        public void AddMenusToGroup(string[] idKey, int groupID, bool saveAudit, int auditAccountID)
        {
            for (int i = 0; i < idKey.Length; i++)
            {
                string keys = idKey[i];
                int menuID = Convert.ToInt32(keys);

                GroupMenuAuth gma = new GroupMenuAuth
                {
                    MenuID = menuID,
                    AccountGroupID = groupID,
                    CreateAuth = true,
                    UpdateAuth = true,
                    DeleteAuth = true
                };
                _db.GroupMenuAuth.Add(gma);
            }
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.SaveChanges();
        }
        public void DeleteMenusFromGroup(string[] idKey, int groupID, bool saveAudit, int auditAccountID)
        {
            List<string> list = new List<string>(idKey);
            var menuIDs = list.Select(int.Parse).ToList();
            var groupAuths = _db.GroupMenuAuth.Where(m => menuIDs.Contains(m.MenuID) && m.AccountGroupID == groupID).ToList();
            _db.GroupMenuAuth.RemoveRange(groupAuths);
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.SaveChanges();
        }

        public void UpdateGroupMenuAuth(int gmaID, bool createAuth, bool updateAuth, bool deleteAuth, bool saveAudit, int auditAccountID)
        {
            var gma = _db.GroupMenuAuth.Find(gmaID);
            if (gma != null)
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                gma.CreateAuth = createAuth;
                gma.UpdateAuth = updateAuth;
                gma.DeleteAuth = deleteAuth;

                _db.Entry(gma).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public void AddGroupsToMenu(string[] idKey, int menuID, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            for (int i = 0; i < idKey.Length; i++)
            {
                string keys = idKey[i];
                int groupID = Convert.ToInt32(keys);

                GroupMenuAuth gma = new GroupMenuAuth
                {
                    MenuID = menuID,
                    AccountGroupID = groupID,
                    CreateAuth = true,
                    UpdateAuth = true,
                    DeleteAuth = true
                };
                _db.GroupMenuAuth.Add(gma);
            }
            _db.SaveChanges();
        }

        public void DeleteGroupsFromMenu(string[] idKey, int menuID, bool saveAudit, int auditAccountID)
        {
            List<string> list = new List<string>(idKey);
            var groupIDs = list.Select(int.Parse).ToList();
            var groupAuths = _db.GroupMenuAuth.Where(m => groupIDs.Contains(m.AccountGroupID) && m.MenuID == menuID).ToList();
            _db.GroupMenuAuth.RemoveRange(groupAuths);
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.SaveChanges();
        }


        public void InsertAccessLevel() {
            var accounts = _db.Account.ToList();
            foreach (var item in accounts) {
                var dept = _db.Department.Where(m => m.ID == item.DepartmentID).FirstOrDefault();
                if (dept != null) {
                    item.AccessLevel = dept.TreeLevel;
                    _db.Entry(item).State = EntityState.Modified;
                }
            }
            _db.SaveChanges();
        }

    }
}
