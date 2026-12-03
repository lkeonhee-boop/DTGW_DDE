using NGI.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.WebInterfaces
{
    public interface IAccount
    {
        
        Account GetAccountByCode(int accountID);
        Account GetAccountByEmpCode(string empCode);
        AccountGroup GetAccountGroupByCode(int groupID);
        AccountGroup GetAccountGroupByAccountCode(int accountID);
        void AddAccount(Account account, bool saveAudit, int auditAccountID);
        void EditAccount(Account account, bool saveAudit, int auditAccountID);
        List<AccountGroup> GetFixedAccountGroups();
        Department GetDepartmentByCode(int deptID);
        List<Department> GetDepartmentsByCodes(List<int> deptIDs);
        List<Department> GetDepartmentsByParentCode(int deptID);
        List<Department> GetDepartmentUseAll();
        List<bool> GetChildCheckDepartment(List<int> deptIDs);
        IQueryable<Department> GetChildDepartmentsByParentCode(int deptID);
        Account GetAccountByLoginfo(string email, string pw);
        bool CheckLoginUser(int accountID);
        bool CheckEmailDuplication(string email, int? accountID);
        List<LoginAccount> GetLoginAccounts();
        int GetDeptMaxOrderNo(int deptID);
        void AddDepartment(Department dept, bool saveAudit, int auditAccountID);
        void EditDepartment(Department dept, bool saveAudit, int auditAccountID);
        List<Position> GetPositionAll();
        List<Position> GetPositionUseAll();
        void ChangeSortingPosition(int productID, int newOrderNo, bool saveAudit, int auditAccountID);
        int GetPositionMaxOrderNo();
        void AddPosition(Position position, bool saveAudit, int auditAccountID);
        Position GetPositionByCode(int positionID);
        void EditPosition(Position position, bool saveAudit, int auditAccountID);
        List<Account> GetAccountAll();
        void AddAccountGroup(AccountGroup group, bool saveAudit, int auditAccountID);
        void EditAccountGroup(AccountGroup group, bool saveAudit, int auditAccountID);
        int GetFirstAccountGroupID();
        List<AccountGroup> GetAccountGroupAll();
        List<AccountGroup> GetAccountGroupUseAll();
        IQueryable<Account> GetAccountsByGroupCode(int groupID);
        IQueryable<Account> GetAccountsByDepartmentCode(int deptID);
        IQueryable<Account> GetAccountsIncludeSubByDepartmentCode(int deptID);
        AccountDetail GetAccountDetailByAccountCode(int accountID);
        void EditAccountDetail(AccountDetail ad, bool saveAudit, int auditAccountID);
        void AddAccountDetail(AccountDetail ad, bool saveAudit, int auditAccountID);
        int GetUseAccountCount();
        List<Account> GetAccountUseAll();
        List<Account> GetAccountsByCodes(List<int> ids);
        List<Account> GetAccountsByCodes2(List<int> ids);
        void EditLoginAccount(int accountID,bool isMobile);
        void RefreshChatRoom(int accountID);
        IQueryable<Account> GetAccountQueryableUseAll();
        IQueryable<Account> GetAccountQueryableAll();
        int GetAccountIDByEmailAddress(string emailAddress);
        int GetMasterAccountID();
        int GetMasterDeptID();
        int CheckLoginFail(string email, string pw);
        void CheckDateLoginAccount(int accountID);
        List<Department> GetParentDeptsByDefaultCode(int defaultDeptID);

        Department GetDepartmentByCheckCodes(int chkInt,int deptID);
        int GetFirstAccountID();


        bool CheckParentDeptAuthorityByChildCode(int accountID, int deptID);
        void DeleteDeptAuthority(int accountID, int deptID, bool saveAudit, int auditAccountID);
        string AddDeptAuthority(int accountID, int deptID, bool saveAudit, int auditAccountID);
        void EditAccessAuthority(int accountID, int accessLevel, string baseLevel, string flag, bool saveAudit, int auditAccountID);
        List<DepartmentAuthority> GetDepartmentAuthoritiesByAccountCode(int accountID);

        List<string> GetCompanyNosByAccountCode(int accountID);
        
    }
}
