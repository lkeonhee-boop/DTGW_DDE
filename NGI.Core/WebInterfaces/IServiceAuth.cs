using NGI.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.WebInterfaces
{
    public interface IServiceAuth
    {
        
        bool CheckAuthWindow(int menuID, int accountID);
        List<Menu> GetMenusByGroupCode(int groupID);
        List<bool> GetAuthsOfMenu(string controllerName, string actionName, int accountID);
        void AddGroupMenuAuthOfFixedGroup(int menuID);
        void RemoveGroupMenuAuthOfFixedGroup(int menuID);
        void AddAccountsToGroup(string[] idKey, int groupID, bool saveAudit, int auditAccountID);
        void DeleteAccountsFromGroup(string[] idKey, bool saveAudit, int auditAccountID);
        void AddMenusToGroup(string[] idKey, int groupID, bool saveAudit, int auditAccountID);
        void DeleteMenusFromGroup(string[] idKey, int groupID, bool saveAudit, int auditAccountID);
        void UpdateGroupMenuAuth(int gmaID, bool createAuth, bool updateAuth, bool deleteAuth, bool saveAudit, int auditAccountID);
        void AddGroupsToMenu(string[] idKey, int menuID, bool saveAudit, int auditAccountID);
        void DeleteGroupsFromMenu(string[] idKey, int menuID, bool saveAudit, int auditAccountID);

        //직원들 접속권한 강제부여 BL
        void InsertAccessLevel();
    }
}
