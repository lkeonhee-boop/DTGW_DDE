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
    public class ServiceMenuRepo : IServiceMenu
    {
        protected GroupwareEntities _db;
        public ServiceMenuRepo(GroupwareEntities db)
        {
            _db = db;
        }
     
        public Menu GetMenuByCode(int menuID)
        {
            var menu = _db.Menu.Find(menuID);
            return menu;
        }

        public List<Menu> GetTopMenus()
        {
            var menus = _db.Menu.Where(m => m.StateFlag == true && m.ParentID == 0).OrderBy(m => m.OrderNo).ToList();
            return menus;
        }

        public List<Menu> GetTopMenusAll()
        {
            var menus = _db.Menu.Where(m => m.ParentID == 0).OrderBy(m => m.OrderNo).ToList();
            return menus;
        }

        public List<bool> GetChildExistChkList(List<int> menuIDs)
        {
            List<bool> chkList = new List<bool>();
            foreach (var id in menuIDs)
            {
                var chk = _db.Menu.Where(m => m.ParentID == id).Any();
                chkList.Add(chk);
            }
            return chkList;
        }

        public List<GroupMenuAuth> GetGroupAuthByAccountCode(int accountID)
        {
            var groupID = _db.Account.Where(m => m.ID == accountID).Select(m => m.AccountGroupID).FirstOrDefault();
            var gmas = _db.GroupMenuAuth.Where(m => m.AccountGroupID == groupID && m.Menu.StateFlag == true).ToList();
            return gmas;
        }

        public List<Menu> GetSubMenus(int menuID)
        {
            var menus = _db.Menu.Where(m => m.StateFlag == true && m.ParentID == menuID).OrderBy(m => m.OrderNo).ToList();
            return menus;
        }

        public List<Menu> GetSubMenusAll(int menuID)
        {
            var menus = _db.Menu.Where(m => m.ParentID == menuID).OrderBy(m => m.OrderNo).ToList();
            return menus;
        }

        public void AddMenu(Menu menu, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.Menu.Add(menu);
            _db.SaveChanges();
        }

        public void EditMenu(Menu menu, int oldParentID, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            if (oldParentID != menu.ParentID)
            {
                var menus = _db.Menu.Where(m => m.ParentID == oldParentID && m.ID != menu.ID).OrderBy(m => m.OrderNo).ToList();
                int i = 1;
                foreach (var item in menus)
                {
                    item.OrderNo = i;
                    _db.Entry(item).State = EntityState.Modified;
                    i = i + 1;
                }
            }
            _db.Entry(menu).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public void EditMenu(Menu menu, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.Entry(menu).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public void ChangeSortingMenu(int currentID, int newOrderNo, bool saveAudit, int auditAccountID)
        {
            int parentID = _db.Menu.Where(m => m.ID == currentID).Select(m => m.ParentID).FirstOrDefault();
            var menus = _db.Menu.Where(m => m.ParentID == parentID).OrderBy(m => m.OrderNo).ToList();
            int i = 1;
            foreach (var item in menus)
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

        public bool GetChildUseMenuExistMenu(int menuID)
        {
            var chk = _db.Menu.Where(m => m.ParentID == menuID && m.StateFlag).Any();
            return chk;
        }

        public List<Menu> GetClickMenuAll()
        {
            var menus = _db.Menu.Where(m => m.ClickType).OrderBy(m => m.MenuName).ToList();
            return menus;
        }
        public List<GroupMenuAuth> GetGroupMenuAuthsByGroupCode(int groupID)
        {
            var gmas = _db.GroupMenuAuth.Where(m => m.Menu.StateFlag && m.Menu.ClickType && m.AccountGroupID == groupID).OrderBy(m => m.Menu.MenuName).ToList();
            return gmas;
        }
        public List<Menu> GetClickMenusUseAll()
        {
            var menus = _db.Menu.Where(m => m.StateFlag == true && m.ClickType).OrderBy(m => m.MenuName).ToList();
            return menus;
        }
        public int GetFirstClickMenuID()
        {
            var menuID = _db.Menu.Where(m => m.ClickType).OrderBy(m => m.MenuName).Select(m => m.ID).FirstOrDefault();
            return menuID;
        }
        public List<AccountGroup> GetGroupsByMenuCode(int menuID)
        {
            var accoutGroups = _db.GroupMenuAuth.Where(m => m.MenuID == menuID && m.AccountGroup.IsAdmin == false).Select(m => m.AccountGroup).OrderBy(m => m.AccountGroupName).ToList();
            return accoutGroups;
        }

        public List<Menu> GetMyMenusAll(int accountID)
        {
            var groupID = _db.Account.Where(m => m.ID == accountID).Select(m => m.AccountGroupID).FirstOrDefault();
            var gmas = _db.GroupMenuAuth.Where(m => m.AccountGroupID == groupID && m.Menu.StateFlag == true && m.Menu.ClickType).Select(m => m.Menu).OrderBy(m => m.ParentID).ThenBy(m => m.OrderNo).ToList();
            return gmas;
        }
    }
}
