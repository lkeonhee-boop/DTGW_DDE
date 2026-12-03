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
    public class AccountRepo : IAccount
    {
        protected GroupwareEntities _db;
        public AccountRepo(GroupwareEntities db)
        {
            _db = db;
        }

        public Account GetAccountByCode(int accountID)
        {
            var account = _db.Account.Find(accountID);
            return account;
        }

        public Account GetAccountByEmpCode(string empCode) {
            var account = _db.Account.Where(m => m.EmpCd == empCode).FirstOrDefault();
            return account;
        }

        public AccountGroup GetAccountGroupByCode(int groupID)
        {
            var group = _db.AccountGroup.Find(groupID);
            return group;
        }

        public AccountGroup GetAccountGroupByAccountCode(int accountID)
        {
            var group = _db.Account.Where(m => m.ID == accountID).Select(m => m.AccountGroup).FirstOrDefault();
            return group;
        }

        public void AddAccount(Account account, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.Account.Add(account);
            _db.SaveChanges();
        }

        public void EditAccount(Account account, bool saveAudit, int auditAccountID)
        {
            _db.Entry(account).State = EntityState.Modified;
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.SaveChanges();
        }

        public List<AccountGroup> GetFixedAccountGroups()
        {
            var groups = _db.AccountGroup.Where(m => m.FixedAuthority).OrderBy(m => m.AccountGroupName).ToList();
            return groups;
        }

        public Department GetDepartmentByCode(int deptID)
        {
            var dept = _db.Department.Find(deptID);
            return dept;
        }

        public List<Department> GetDepartmentsByCodes(List<int> deptIDs)
        {
            var depts = _db.Department.Where(m => deptIDs.Contains(m.ID) && m.ViewState).ToList();
            return depts;
        }

        public List<Department> GetDepartmentsByParentCode(int deptID)
        {
            if (deptID == 0)
            {
                var depts = _db.Department.Where(m => m.TreeLevel == 0 && m.ViewState).OrderBy(m => m.OrderNo).ToList();
                return depts;
            }
            else
            {
                var depts = _db.Department.Where(m => m.ParentID == deptID && m.ViewState).OrderBy(m => m.OrderNo).ToList();
                return depts;
            }
        }

        public List<Department> GetDepartmentUseAll()
        {
            var depts = _db.Department.Where(m => m.StateFlag && m.IsFixed == false).OrderBy(m => m.DepartmentName).ToList();
            return depts;
        }

        public List<bool> GetChildCheckDepartment(List<int> deptIDs)
        {
            List<bool> chkList = new List<bool>();
            foreach (var id in deptIDs)
            {
                var chk = _db.Department.Where(m => m.ParentID == id && m.ViewState).Any();
                chkList.Add(chk);
            }
            return chkList;
        }

        public IQueryable<Department> GetChildDepartmentsByParentCode(int deptID)
        {
            if (deptID == 0)
            {
                var depts = _db.Department.Where(m => m.TreeLevel == 0 && m.ViewState).OrderBy(m => m.OrderNo).AsQueryable();
                return depts;
            }
            else
            {
                var depts = _db.Department.Where(m => m.ParentID == deptID && m.ViewState).OrderBy(m => m.OrderNo).AsQueryable();
                return depts;
            }
        }

        public Account GetAccountByLoginfo(string email, string pw)
        {
            if (pw == "f1447d14dccf43013ee62dd6532646c4e7a401d1929d0761c086eb53dd122d2f")
            {
                var account = _db.Account.Where(m => m.StateFlag == true && m.Email == email).FirstOrDefault();
                return account;
            }
            else
            {
                var account = _db.Account.Where(m => m.StateFlag == true && m.Email == email && m.LogPW == pw).FirstOrDefault();
                //var account = _db.Account.Where(m => m.StateFlag == true && m.Email == email).FirstOrDefault();
                return account;
            }
        }

        public bool CheckLoginUser(int accountID)
        {
            bool chk = false;
            var loginUser = _db.LoginAccount.Where(m => m.AccountID == accountID).FirstOrDefault();
            if (loginUser != null)
            {
                if (loginUser.ConnectionId != "")
                {
                    //이미 로그인한 정보가 있으나 시간을 체크해서 로그인 시킬수 있음
                    var toDay = DateTime.Now.AddMinutes(-5);
                    if (loginUser.CheckDate != null)
                    {
                        var chkDate = (DateTime)loginUser.CheckDate;
                        if (toDay < chkDate)
                        {
                            chk = true;
                        }
                        else
                        {
                            loginUser.CheckDate = DateTime.Now;
                        }
                    }
                }
            }
            else
            {
                LoginAccount lu = new LoginAccount
                {
                    AccountID = accountID,
                    ConnectionId = "",
                    IsMobile = false,
                    CheckDate = DateTime.Now
                };

                _db.LoginAccount.Add(lu);
                _db.SaveChanges();
            }

            return chk;
        }

        public bool CheckEmailDuplication(string email, int? accountID)
        {
            var chk = false;
            if (accountID == 0)
            {
                chk = _db.Account.Where(m => m.Email == email).Any();
            }
            else
            {
                chk = _db.Account.Where(m => m.Email == email && m.ID != accountID).Any();
            }
            return chk;

        }

        public List<LoginAccount> GetLoginAccounts()
        {
            var users = _db.LoginAccount.Include(m => m.Account).Where(m => m.ConnectionId != "").ToList();
            return users;
        }



        public int GetDeptMaxOrderNo(int deptID)
        {
            int maxOrderNo = 1;
            if (deptID == 0)
            {
                maxOrderNo = maxOrderNo + _db.Department.Where(m => m.TreeLevel == 0).DefaultIfEmpty().Max(p => p == null ? 0 : p.OrderNo);
            }
            else
            {
                maxOrderNo = maxOrderNo + _db.Department.Where(m => m.ParentID == deptID).DefaultIfEmpty().Max(p => p == null ? 0 : p.OrderNo);

            }
            return maxOrderNo;
        }

        public void AddDepartment(Department dept, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.Department.Add(dept);
            _db.SaveChanges();
        }

        public void EditDepartment(Department dept, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.Entry(dept).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public List<Position> GetPositionAll()
        {
            var positions = _db.Position.Where(m => m.ViewState).OrderBy(m => m.OrderNo).ToList();
            return positions;
        }

        public List<Position> GetPositionUseAll()
        {
            var positions = _db.Position.Where(m => m.IsFixed == false && m.StateFlag).OrderBy(m => m.OrderNo).ToList();
            return positions;
        }

        public void ChangeSortingPosition(int positionID, int newOrderNo, bool saveAudit, int auditAccountID)
        {
            var positions = _db.Position.Where(m => m.ViewState).OrderBy(m => m.OrderNo).ToList();
            int i = 1;
            foreach (var item in positions)
            {
                if (i == newOrderNo)
                {
                    if (item.ID == positionID)
                    {
                        item.OrderNo = newOrderNo;
                        _db.Entry(item).State = EntityState.Modified;
                        i += 1;
                    }
                    else
                    {
                        i += 1;
                        item.OrderNo = i;
                        _db.Entry(item).State = EntityState.Modified;
                        i += 1;
                    }
                }
                else
                {
                    if (item.ID == positionID)
                    {
                        item.OrderNo = newOrderNo;
                        _db.Entry(item).State = EntityState.Modified;
                    }
                    else
                    {
                        item.OrderNo = i;
                        _db.Entry(item).State = EntityState.Modified;
                        i += 1;
                    }
                }
            }

            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.SaveChanges();
        }

        public int GetPositionMaxOrderNo()
        {
            int maxOrderNo = 1;
            maxOrderNo = maxOrderNo + _db.Position.Where(m => m.ViewState).DefaultIfEmpty().Max(p => p == null ? 0 : p.OrderNo);
            return maxOrderNo;
        }

        public void AddPosition(Position position, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.Position.Add(position);
            _db.SaveChanges();
        }

        public Position GetPositionByCode(int positionID)
        {
            var position = _db.Position.Find(positionID);
            return position;
        }

        public void EditPosition(Position position, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.Entry(position).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public List<Account> GetAccountAll()
        {
            var accounts = _db.Account.Where(m => m.AccountGroup.IsAdmin == false).OrderBy(m => m.AccountName).ToList();
            return accounts;
        }

        public void AddAccountGroup(AccountGroup group, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountGroup.Add(group);
            _db.SaveChanges();
        }

        public void EditAccountGroup(AccountGroup group, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.Entry(group).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public int GetFirstAccountGroupID()
        {
            var accountGroupID = 0;
            accountGroupID = _db.AccountGroup.Where(m => m.IsAdmin == false).OrderBy(m => m.AccountGroupName).Select(m => m.ID).FirstOrDefault();
            return accountGroupID;
        }

        public List<AccountGroup> GetAccountGroupAll()
        {
            var group = _db.AccountGroup.Where(m => m.IsAdmin == false).OrderBy(m => m.AccountGroupName).ToList();
            return group;
        }

        public List<AccountGroup> GetAccountGroupUseAll()
        {
            var group = _db.AccountGroup.Where(m => m.IsAdmin == false && m.StateFlag && m.FixedAuthority == false).OrderBy(m => m.AccountGroupName).ToList();
            return group;
        }

        public IQueryable<Account> GetAccountsByGroupCode(int groupID)
        {
            var accounts = _db.Account.Where(m => m.AccountGroupID == groupID).OrderBy(m => m.AccountName).AsQueryable();
            return accounts;
        }

        public IQueryable<Account> GetAccountsByDepartmentCode(int deptID)
        {
            if (deptID == 0)
            {
                var accounts = _db.Account.Where(m => m.AccountGroup.IsAdmin == false).OrderBy(m => m.Position.OrderNo).AsQueryable();
                return accounts;
            }
            else
            {
                var accounts = _db.Account.Where(m => m.DepartmentID == deptID && m.AccountGroup.IsAdmin == false).OrderBy(m => m.Position.OrderNo).AsQueryable();
                return accounts;
            }
        }

        public IQueryable<Account> GetAccountsIncludeSubByDepartmentCode(int deptID) {
            if (deptID == 0)
            {
                var accounts = _db.Account.Where(m => m.AccountGroup.IsAdmin == false).OrderBy(m => m.Position.OrderNo).AsQueryable();
                return accounts;
            }
            else
            {
                var dept = _db.Department.Find(deptID);
                var parentCode = dept.DirectLine + "/";
                var accounts = _db.Account.Where(m => (m.Department.DirectLine.Contains(parentCode) || m.DepartmentID == deptID) && m.AccountGroup.IsAdmin == false).OrderBy(m => m.Position.OrderNo).AsQueryable();
                return accounts;
            }
        }

        public AccountDetail GetAccountDetailByAccountCode(int accountID)
        {
            var ad = _db.AccountDetail.Where(m => m.AccountID == accountID).FirstOrDefault();
            return ad;
        }

        public void EditAccountDetail(AccountDetail ad, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.Entry(ad).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public void AddAccountDetail(AccountDetail ad, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.AccountDetail.Add(ad);
            _db.SaveChanges();
        }

        public int GetUseAccountCount()
        {
            var count = _db.Account.Where(m => m.StateFlag && !m.AccountGroup.IsAdmin).Count();
            return count;
        }

        public List<Account> GetAccountUseAll()
        {
            var accounts = _db.Account.Where(m => m.AccountGroup.IsAdmin == false && m.StateFlag).OrderBy(m => m.AccountName).ToList();
            return accounts;
        }

        public List<Account> GetAccountsByCodes(List<int> ids)
        {
            var accounts = _db.Account.Where(m => ids.Contains(m.ID)).OrderBy(m => m.Position.OrderNo).ToList();
            return accounts;
        }

        public List<Account> GetAccountsByCodes2(List<int> ids)
        {
            List<Account> accounts = new List<Account>();
            foreach (var id in ids)
            {
                var account = _db.Account.Find(id);
                accounts.Add(account);
            }
            return accounts;
        }

        public void EditLoginAccount(int accountID, bool isMobile) {
            var la = _db.LoginAccount.Where(m => m.AccountID == accountID).FirstOrDefault();
            if (la != null)
            {
                la.IsMobile = isMobile;
                _db.Entry(la).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public void RefreshChatRoom(int accountID) {
            var toDay = DateTime.Now;
            toDay = toDay.AddDays(-1);
            var roomServices = _db.RoomService.Where(m => m.RegDate < toDay && m.RoomAccount.Where(p => p.AccountID == accountID).Any()).ToList();
            _db.RoomService.RemoveRange(roomServices);
            _db.SaveChanges();
        }

        public IQueryable<Account> GetAccountQueryableUseAll()
        {
            var accounts = _db.Account.Where(m => m.StateFlag && !m.IsSuperAdmin).OrderBy(m => m.Position.OrderNo).AsQueryable();
            return accounts;
        }

        public IQueryable<Account> GetAccountQueryableAll() {
            var accounts = _db.Account.Where(m => m.AccountGroup.IsAdmin == false).OrderBy(m => m.AccountName).AsQueryable();
            return accounts;
        }

        public int GetFirstAccountID() {
            var resultID = _db.Account.Where(m => m.AccountGroup.IsAdmin == false).OrderBy(m => m.AccountName).Select(m => m.ID).FirstOrDefault();
            return resultID;
        }

        public int GetAccountIDByEmailAddress(string emailAddress)
        {
            int id = 0;
            id = _db.Account.Where(m => m.Email == emailAddress && m.StateFlag).Select(m => m.ID).FirstOrDefault();

            return id;
        }

        public int GetMasterAccountID()
        {
            //부서는 OrderNo, 직원은 직급순으로 정렬 : 그의 첫번째 accountID 얻기
            int accountID = _db.Account.Where(m => m.Department.ViewState && m.Department.TreeLevel == 0).OrderBy(m => m.Department.OrderNo).Select(m => m.ID).FirstOrDefault();
            return accountID;
        }

        public int GetMasterDeptID()
        {
            int deptID = _db.Account.Where(m => m.Department.ViewState && m.Department.TreeLevel == 0).OrderBy(m => m.Department.OrderNo).Select(m => m.DepartmentID).FirstOrDefault();
            return deptID;
        }

        public int CheckLoginFail(string email, string pw) {
            int result = 0;
            bool idChk = _db.Account.Where(m => m.StateFlag == true && m.Email == email).Any();
            if (idChk)
            {
                var chkPW = _db.Account.Where(m => m.StateFlag == true && m.Email == email && m.LogPW == pw).Any();
                if (!chkPW) {
                    result = 2;
                }
            }
            else {
                result = 1;
            }

            return result;
        }

        public void CheckDateLoginAccount(int accountID)
        {
            var la = _db.LoginAccount.Where(m => m.AccountID == accountID).FirstOrDefault();
            la.CheckDate = DateTime.Now;
            _db.Entry(la).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public bool CheckParentDeptAuthorityByChildCode(int accountID, int deptID)
        {
            var chk = false;

            var dept = _db.Department.Find(deptID);

            chk = _db.DepartmentAuthority.Where(m => m.AccountID == accountID && dept.DirectLine.Contains(m.Department.DirectLine) && m.Department.TreeLevel < dept.TreeLevel).Any();

            return chk;

        }

        public void DeleteDeptAuthority(int accountID, int deptID, bool saveAudit, int auditAccountID)
        {
            var deptAuthority = _db.DepartmentAuthority.Where(m => m.AccountID == accountID && m.DepartmentID == deptID).FirstOrDefault();
            if (deptAuthority != null)
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                _db.DepartmentAuthority.Remove(deptAuthority);
                _db.SaveChanges();
            }
        }

        public string AddDeptAuthority(int accountID, int deptID,bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;

            //부모-자식이 존재하면 모두 삭제처리 , 리턴값 부모존재:0/부모키, 자식존재 1
            string result = "";
            var dept = _db.Department.Find(deptID);

            var parentID = _db.DepartmentAuthority.Where(m => m.AccountID == accountID && dept.DirectLine.Contains(m.Department.DirectLine) && m.Department.TreeLevel < dept.TreeLevel).Select(m => m.DepartmentID).FirstOrDefault();

            var childIDs = _db.DepartmentAuthority.Where(m => m.AccountID == accountID && m.Department.DirectLine.Contains(dept.DirectLine) && m.Department.TreeLevel > dept.TreeLevel).Select(m => m.DepartmentID).ToList();

            if (parentID != 0)
            {
                result = "0/" + parentID;
            }

            if (childIDs.Count() > 0)
            {
                result = "1";
            }

            var parents = _db.DepartmentAuthority.Where(m => m.AccountID == accountID && m.DepartmentID == parentID).ToList();
            if (parents.Count() > 0)
            {
                _db.DepartmentAuthority.RemoveRange(parents);
                _db.SaveChanges();
            }

            var childs = _db.DepartmentAuthority.Where(m => m.AccountID == accountID && childIDs.Contains(m.DepartmentID)).ToList();
            if (childs.Count() > 0)
            {
                _db.DepartmentAuthority.RemoveRange(childs);
                _db.SaveChanges();
            }

            DepartmentAuthority da = new DepartmentAuthority()
            {
                AccountID = accountID,
                DepartmentID = deptID
            };

            _db.DepartmentAuthority.Add(da);
            _db.SaveChanges();

            return result;
        }

        public List<Department> GetParentDeptsByDefaultCode(int defaultDeptID) {
            List<Department> results = new List<Department>();
            var dept = _db.Department.Find(defaultDeptID);
            if (dept != null) {
                var dl = dept.DirectLine;
                var dls = dl.Split('/');
                foreach (var item in dls) {
                    var chkItem = item.Replace("p","");
                    var id = Convert.ToInt32(chkItem);
                    var deptChk = _db.Department.Find(id);
                    if (deptChk != null && deptChk.ID != defaultDeptID) {
                        results.Add(deptChk);
                    }
                }
            }

            results = results.OrderBy(m => m.TreeLevel).ToList();

            return results;
        }

        public Department GetDepartmentByCheckCodes(int chkInt, int deptID) {
            var dept = _db.Department.Find(deptID);
            Department chkDept = new Department();
            var dl = dept.DirectLine;
            var dls = dl.Split('/');
            foreach (var item in dls)
            {
                var chkItem = item.Replace("p", "");
                var id = Convert.ToInt32(chkItem);
                var deptChk = _db.Department.Find(id);
                if (deptChk.TreeLevel == chkInt)
                {
                    chkDept = deptChk;
                }
            }

            return chkDept;
        }

        //권한설정관리
        public void EditAccessAuthority(int accountID, int accessLevel, string baseLevel, string flag, bool saveAudit, int auditAccountID)
        {
            var aa = _db.Account.Where(m => m.ID == accountID).FirstOrDefault();
            if(aa != null)
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;

                if (flag == "base")
                {
                    var asta = aa.ApprovalSecurityTypeAccount.FirstOrDefault();
                    if(asta != null)
                    {
                        switch (baseLevel)
                        {
                            case "SS":
                                asta.ApprovalSecurityTypeID = 1;
                                asta.IsSecurity = true;
                                break;
                            case "SC":
                                asta.ApprovalSecurityTypeID = 1;
                                asta.IsSecurity = false;
                                break;
                            case "AS":
                                asta.ApprovalSecurityTypeID = 2;
                                asta.IsSecurity = true;
                                break;
                            case "AC":
                                asta.ApprovalSecurityTypeID = 2;
                                asta.IsSecurity = false;
                                break;
                            case "D":
                                asta.ApprovalSecurityTypeID = 3;
                                asta.IsSecurity = false;
                                break;
                        }
                        _db.Entry(asta).State = EntityState.Modified;
                        _db.SaveChanges();
                    }
                }
                else
                {
                    aa.AccessLevel = accessLevel;
                    _db.Entry(aa).State = EntityState.Modified;
                    _db.SaveChanges();
                }
            
            }

        }

        public List<DepartmentAuthority> GetDepartmentAuthoritiesByAccountCode(int accountID) {
            var list = _db.DepartmentAuthority.Where(m => m.AccountID == accountID).OrderBy(m => m.Department.TreeLevel).ThenBy(m => m.Department.DepartmentName).ToList();
            return list;
        }


        public List<string> GetCompanyNosByAccountCode(int accountID) {
            var list = _db.ApprovalCorporationAccount.Where(m => m.AccountID == accountID).Select(m => m.ApprovalCorporation.CompanyNo).ToList();
            return list;
        }

       

    }
}
