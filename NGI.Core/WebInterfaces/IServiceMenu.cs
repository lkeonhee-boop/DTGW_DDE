using NGI.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.WebInterfaces
{
    public interface IServiceMenu
    {
        
        Menu GetMenuByCode(int menuID);
        List<Menu> GetTopMenus();
        List<Menu> GetTopMenusAll();
        List<bool> GetChildExistChkList(List<int> menuIDs);
        List<GroupMenuAuth> GetGroupAuthByAccountCode(int accountID);
        List<Menu> GetSubMenus(int menuID);
        List<Menu> GetSubMenusAll(int menuID);
        void AddMenu(Menu menu, bool saveAudit, int auditAccountID);
        void EditMenu(Menu menu, int oldParentID, bool saveAudit, int auditAccountID);
        void EditMenu(Menu menu, bool saveAudit, int auditAccountID);
        void ChangeSortingMenu(int currentID, int newOrderNo, bool saveAudit, int auditAccountID);
        bool GetChildUseMenuExistMenu(int menuID);
        List<Menu> GetClickMenuAll();
        List<GroupMenuAuth> GetGroupMenuAuthsByGroupCode(int groupID);
        List<Menu> GetClickMenusUseAll();
        int GetFirstClickMenuID();
        List<AccountGroup> GetGroupsByMenuCode(int menuID);
        List<Menu> GetMyMenusAll(int accountID);
    }
}
