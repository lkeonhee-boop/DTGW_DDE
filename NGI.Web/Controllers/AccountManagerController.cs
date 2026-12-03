using NGI.Core.WebInterfaces;
using NGI.Web.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PagedList;
using NGI.Common.Enums;
using NGI.Common.Helpers;
using NGI.Core.ViewModels;
using NGI.Core.Models;
using System.IO;
using NGI.Common.Resources;

namespace NGI.Web.Controllers
{
    [LoginCheck]
    public class AccountManagerController : BaseController
    {
        private readonly IServiceAuth _authDB;
        private readonly IAccount _accountDB;
        private readonly IWebMailManager _mailManagerDB;
        private readonly IApproval _approvalDB;
        public AccountManagerController(IServiceAuth authDB, IAccount accountDB, IWebMailManager mailManagerDB, IApproval approvalDB)
        {
            _authDB = authDB;
            _accountDB = accountDB;
            _mailManagerDB = mailManagerDB;
            _approvalDB = approvalDB;
        }

        private List<bool> CheckAuth(string viewName)
        {
            string controllerName = ControllerContext.RouteData.Values["controller"].ToString();
            string actionName = viewName;
            var menuAuth = _authDB.GetAuthsOfMenu(controllerName, actionName, _accountID);
            return menuAuth;
        }

        [DynamicAjaxOnly]
        [CheckAuth]
        public ActionResult Index()
        {
            ViewBag.MenuAuth = CheckAuth("Index");
            return View();
        }

        
        [AjaxOnly]
        public ActionResult AccountInfomation(int? page, int stateFlag, int deptID, string searchStr)
        {
            if (page == null || page == 0) { page = 1; }
            ViewBag.page = page;
            ViewBag.DeptID = deptID;

            string deptName = _Language.Get("전체직원");
            string deptFixed = "";
            if (deptID != 0)
            {
                var dept = _accountDB.GetDepartmentByCode(deptID);
                deptName = dept.DepartmentName;
                if (dept.IsFixed)
                {
                    deptFixed = "[" + _Language.Get("고정부서") + "]";
                }
            }
            ViewBag.DeptName = deptName;
            ViewBag.DeptFixed = deptFixed;
            //deptID = 0 이면 모든직원
            //var accounts = _accountDB.GetAccountsByDepartmentCode(deptID);
            var accounts = _accountDB.GetAccountsIncludeSubByDepartmentCode(deptID);

            if (stateFlag != 0)
            {
                bool chk = false;
                if (stateFlag == 1)
                {
                    chk = true;
                }
                accounts = accounts.Where(m => m.StateFlag == chk);
            }
            ViewBag.StateFlag = stateFlag;

            if (!string.IsNullOrEmpty(searchStr))
            {
                accounts = accounts.Where(m => m.EmpCd.Contains(searchStr) || m.AccountName.Contains(searchStr) || m.Email.Contains(searchStr) || m.Position.PositionName.Contains(searchStr));
            }
            ViewBag.SearchStr = searchStr;

            int totalCount = accounts.Count();
            ViewBag.totalCount = totalCount;

            int pageSize = 10;//(pageCount ?? 5);
            int pageNumber = (page ?? 1);
            int maxPage = (totalCount / pageSize) + (totalCount % pageSize > 0 ? 1 : 0);
            ViewBag.MaxPage = maxPage;

            return View(accounts.ToPagedList(pageNumber, pageSize));
        }

        [AjaxOnly]
        public ActionResult CreateAccount(int deptID)
        {
            //고정부서인지 확인용
            var checkDept = _accountDB.GetDepartmentByCode(deptID);
            ViewBag.IsFixed = checkDept.IsFixed;

            AccountVM vm = new AccountVM
            {
                DepartmentID = deptID,
                Gender = true,//0:여자, 1:남자
                BirthdayType = true,//0:음력, 1:양력
                StateFlag = true,
                IsSuperAdmin = false
            };

            var positions = _accountDB.GetPositionUseAll();
            positions = positions.OrderByDescending(m => m.OrderNo).ToList();
            var positionLists = from position in positions
                                select new SelectListItem
                                {
                                    Value = position.ID.ToString(),
                                    Text = position.PositionName
                                };
            ViewBag.PositionList = positionLists.ToList();

            var depts = _accountDB.GetDepartmentUseAll();
            var deptLists = from dept in depts
                            select new SelectListItem
                            {
                                Value = dept.ID.ToString(),
                                Text = dept.DepartmentName,
                                Selected = dept.ID == vm.DepartmentID ? true : false
                            };
            ViewBag.DepartmentList = deptLists.ToList();

            var groups = _accountDB.GetAccountGroupUseAll();
            var groupLists = from ag in groups
                             select new SelectListItem
                             {
                                 Value = ag.ID.ToString(),
                                 Text = ag.AccountGroupName
                             };
            ViewBag.AccountGroupList = groupLists.ToList();
            ViewBag.SecurityLevel = "D";
            return View(vm);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.생성, DirectObject = (int)ServiceDirectObject.직원정보)]
        public ActionResult CreateAccount(AccountVM vm, HttpPostedFileBase file1, HttpPostedFileBase file2, string mailPassword, string securityLevel)
        {
            if (ModelState.IsValid)
            {
                //이메일중복 체크
                bool chkEmail = _accountDB.CheckEmailDuplication(vm.Email, 0);
                if (!chkEmail)
                {
                    var toDay = DateTime.Now;
                    //Account 저장
                    Account account = new Account
                    {
                        DepartmentID = vm.DepartmentID,
                        PositionID = vm.PositionID,
                        AccountGroupID = vm.AccountGroupID,
                        Email = vm.Email,
                        LogPW = Encrypts.EncryptSHA256(vm.Email),
                        AccountName = vm.AccountName,
                        RegDate = toDay,
                        StateFlag = vm.StateFlag,
                        IsSuperAdmin = false,
                        SecurityIP = vm.SecurityIP,
                        SecurityWord = vm.SecurityWord,
                        IsJDT = vm.IsJDT,
                        IsLTE = vm.IsLTE,
                        IsHCS = vm.IsHCS

                    };

                    AccountDetail ad = new AccountDetail
                    {
                        Gender = vm.Gender,
                        BirthdayType = vm.BirthdayType,
                        Birthday = vm.Birthday,
                        ExtentionNumber = vm.ExtentionNumber,
                        MobileNumber = vm.MobileNumber,
                        ZipCode = vm.ZipCode,
                        Address1 = vm.Address1,
                        Address2 = vm.Address2
                    };

                    account.AccountDetail.Add(ad);
                    _accountDB.AddAccount(account, true, _accountID);

                    //파일이 존재하면 파일저장, 저장후 AccountDetail 경로 수정
                    string fileName = account.AccountName + "_" + account.ID;
                    string fileFullName = "";
                    string filePath = "";
                    string filExt = "";
                    if (file1 != null && file1.ContentLength > 0)
                    {
                        filExt = Path.GetExtension(file1.FileName);
                        fileFullName = fileName + filExt;

                        filePath = Server.MapPath("~/UploadResource/MemberImages/" + fileFullName);
                        ad.ImagePath = "/UploadResource/MemberImages/" + fileFullName;


                        bool existFile = System.IO.File.Exists(filePath);
                        if (existFile)
                        {
                            System.IO.File.Delete(filePath);
                        }
                        file1.SaveAs(filePath);
                    }

                    if (file2 != null && file2.ContentLength > 0)
                    {
                        filExt = Path.GetExtension(file2.FileName);
                        fileFullName = fileName + filExt;

                        filePath = Server.MapPath("~/UploadResource/MemberSigns/" + fileFullName);
                        ad.SignPath = "/UploadResource/MemberSigns/" + fileFullName;


                        bool existFile = System.IO.File.Exists(filePath);
                        if (existFile)
                        {
                            System.IO.File.Delete(filePath);
                        }
                        file2.SaveAs(filePath);
                    }

                    //mailPassword 값이 존재하는 경우 => AccountEmail 존재여부에 따라 신규생성 하거나, 수정
                    var ac = _mailManagerDB.GetAccountMailByAccountID(account.ID);
                    if (ac == null)
                    {
                        if (string.IsNullOrEmpty(mailPassword))
                        {
                            mailPassword = "";
                        }
                        AccountMail accountMail = new AccountMail
                        {
                            AccountID = account.ID,
                            Password = mailPassword,
                            LimitedCapacity = 2,
                            NotificationCapacity = 90,
                            IsSign = false
                        };
                        _mailManagerDB.AddAccountMail(accountMail, true, _accountID);
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(mailPassword))
                        {
                            ac.Password = mailPassword;
                            _mailManagerDB.EditAccountMail(ac, true, _accountID);
                        }
                    }

                    //securityLevel SS/SC/AS/AC/D
                    if (!string.IsNullOrEmpty(securityLevel))
                    {
                        int astID = 3;//S/A/D
                        bool securityType = false;
                        switch (securityLevel)
                        {
                            case "SS":
                                astID = 1;//S/A/D
                                securityType = true;
                                break;
                            case "SC":
                                astID = 1;//S/A/D
                                break;
                            case "AS":
                                astID = 2;//S/A/D
                                securityType = true;
                                break;
                            case "AC":
                                astID = 2;//S/A/D
                                break;
                        }

                        ApprovalSecurityTypeAccount asta = new ApprovalSecurityTypeAccount
                        {
                            AccountID = account.ID,
                            ApprovalSecurityTypeID = astID,
                            IsSecurity = securityType
                        };
                        _approvalDB.AddApprovalSecurityTypeAccount(asta, true, _accountID);
                    }

                    string s = "accountManagerCallAccountInfomation();";
                    return JavaScript(s);
                }
                else
                {
                    ModelState.AddModelError("Email", _Language.Get("중복 이메일(아이디)이 이미 존재합니다"));
                }

            }


            var positions = _accountDB.GetPositionUseAll();
            positions = positions.OrderByDescending(m => m.OrderNo).ToList();
            var positionLists = from position in positions
                                select new SelectListItem
                                {
                                    Value = position.ID.ToString(),
                                    Text = position.PositionName,
                                    Selected = position.ID == vm.PositionID ? true : false
                                };
            ViewBag.PositionList = positionLists.ToList();

            var depts = _accountDB.GetDepartmentUseAll();
            var deptLists = from dept in depts
                            select new SelectListItem
                            {
                                Value = dept.ID.ToString(),
                                Text = dept.DepartmentName,
                                Selected = dept.ID == vm.DepartmentID ? true : false
                            };
            ViewBag.DepartmentList = deptLists.ToList();

            var groups = _accountDB.GetAccountGroupUseAll();
            var groupLists = from ag in groups
                             select new SelectListItem
                             {
                                 Value = ag.ID.ToString(),
                                 Text = ag.AccountGroupName,
                                 Selected = ag.ID == vm.AccountGroupID ? true : false
                             };
            ViewBag.AccountGroupList = groupLists.ToList();

            ViewBag.SecurityLevel = securityLevel;

            return View(vm);
        }

        [AjaxOnly]
        public ActionResult EditAccount(int accountID)
        {
            var account = _accountDB.GetAccountByCode(accountID);

            //마스터계정은 부서/그룹/직급 변환불가

            AccountVM vm = new AccountVM
            {
                ID = account.ID,
                DepartmentID = account.DepartmentID,
                PositionID = account.PositionID,
                AccountGroupID = account.AccountGroupID,
                AccountName = account.AccountName,
                Email = account.Email,
                IsSuperAdmin = account.IsSuperAdmin,
                SecurityIP = account.SecurityIP,
                SecurityWord = account.SecurityWord,
                StateFlag = account.StateFlag,
                Gender = true,//0:여자, 1:남자
                BirthdayType = true,//0:음력, 1:양력
                EmpCd = account.EmpCd,
                AccessLevel = account.AccessLevel,
                IsJDT = account.IsJDT,
                IsLTE = account.IsLTE,
                IsHCS = account.IsHCS,
                DelegatorID = account.DelegatorID
            };

            if (account.AccountDetail.Count() > 0)
            {
                var ad = account.AccountDetail.FirstOrDefault();
                vm.ImagePath = ad.ImagePath;
                vm.SignPath = ad.SignPath;
                vm.Gender = ad.Gender;
                vm.BirthdayType = ad.BirthdayType;
                vm.Birthday = ad.Birthday;
                vm.ExtentionNumber = ad.ExtentionNumber;
                vm.MobileNumber = ad.MobileNumber;
                vm.ZipCode = ad.ZipCode;
                vm.Address1 = ad.Address1;
                vm.Address2 = ad.Address2;
            }
            else
            {
                var toDay = DateTime.Now;
                vm.Gender = true;
                vm.BirthdayType = true;
                vm.Birthday = toDay.AddYears(-20);
            }

            var positions = _accountDB.GetPositionUseAll();
            positions = positions.OrderByDescending(m => m.OrderNo).ToList();
            var positionLists = from position in positions
                                select new SelectListItem
                                {
                                    Value = position.ID.ToString(),
                                    Text = position.PositionName,
                                    Selected = position.ID == account.PositionID ? true : false
                                };
            ViewBag.PositionList = positionLists.ToList();

            var depts = _accountDB.GetDepartmentUseAll();
            var deptLists = from dept in depts
                            select new SelectListItem
                            {
                                Value = dept.ID.ToString(),
                                Text = dept.DepartmentName,
                                Selected = dept.ID == account.DepartmentID ? true : false
                            };
            ViewBag.DepartmentList = deptLists.ToList();

            var groups = _accountDB.GetAccountGroupUseAll();
            var groupLists = from ag in groups
                             select new SelectListItem
                             {
                                 Value = ag.ID.ToString(),
                                 Text = ag.AccountGroupName,
                                 Selected = ag.ID == account.AccountGroupID ? true : false
                             };
            ViewBag.AccountGroupList = groupLists.ToList();

            var asta = account.ApprovalSecurityTypeAccount.FirstOrDefault();
            string securityLevel = "D";
            if (asta != null)
            {
                securityLevel = asta.ApprovalSecurityType.Name;
                if (securityLevel != "D")
                {
                    if (asta.IsSecurity)
                    {
                        securityLevel = securityLevel + "S";
                    }
                    else
                    {
                        securityLevel = securityLevel + "C";
                    }
                }
            }
            ViewBag.SecurityLevel = securityLevel;

            string delegatorName = "";
            var dlgn = _accountDB.GetAccountByCode(account.DelegatorID);
            if (dlgn != null)
            {
                delegatorName = dlgn.AccountName;
            }
            ViewBag.DelegatorName = delegatorName;
            return View(vm);
        }

        [AjaxOnly]
        public ActionResult AccessLevelView(int deptID,int accountID) {
            var account = _accountDB.GetAccountByCode(accountID);
            ViewBag.Account = account;

            //원래 자기부서인지 바뀐부서인지 체크 필요
            ViewBag.DeptID = deptID;

            var depts = _accountDB.GetParentDeptsByDefaultCode(deptID);
            return View(depts);    
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.직원정보)]
        public ActionResult EditAccount(AccountVM vm, HttpPostedFileBase file1, HttpPostedFileBase file2, string mailPassword, string securityLevel)
        {
            if (ModelState.IsValid)
            {
                //이메일중복 체크
                bool chkEmail = _accountDB.CheckEmailDuplication(vm.Email, vm.ID);
                if (!chkEmail)
                {
                    var account = _accountDB.GetAccountByCode(vm.ID);
                    account.DepartmentID = vm.DepartmentID;
                    account.PositionID = vm.PositionID;
                    account.AccountGroupID = vm.AccountGroupID;
                    account.Email = vm.Email;
                    account.AccountName = vm.AccountName;
                    account.StateFlag = vm.StateFlag;
                    account.IsSuperAdmin = vm.IsSuperAdmin;
                    account.SecurityIP = vm.SecurityIP;
                    account.SecurityWord = vm.SecurityWord;
                    account.EmpCd = vm.EmpCd;
                    account.AccessLevel = vm.AccessLevel;
                    account.IsJDT = vm.IsJDT;
                    account.IsLTE = vm.IsLTE;
                    account.IsHCS = vm.IsHCS;
                    account.DelegatorID = vm.DelegatorID;

                    _accountDB.EditAccount(account, true, _accountID);

                    //파일이 존재하면 파일저장, 저장후 AccountDetail 경로 수정
                    string fileName = account.AccountName + "_" + account.ID;
                    string fileFullName = "";
                    string filePath = "";
                    string filExt = "";
                    string imagePath = vm.ImagePath;
                    string signPath = vm.SignPath;


                    if (file1 != null && file1.ContentLength > 0)
                    {
                        filExt = Path.GetExtension(file1.FileName);
                        fileFullName = fileName + filExt;

                        filePath = Server.MapPath("~/UploadResource/MemberImages/" + fileFullName);
                        imagePath = "/UploadResource/MemberImages/" + fileFullName;

                        bool existFile = System.IO.File.Exists(filePath);
                        if (existFile)
                        {
                            System.IO.File.Delete(filePath);
                        }
                        file1.SaveAs(filePath);
                    }

                    if (file2 != null && file2.ContentLength > 0)
                    {
                        filExt = Path.GetExtension(file2.FileName);
                        fileFullName = fileName + filExt;

                        filePath = Server.MapPath("~/UploadResource/MemberSigns/" + fileFullName);
                        signPath = "/UploadResource/MemberSigns/" + fileFullName;

                        bool existFile = System.IO.File.Exists(filePath);
                        if (existFile)
                        {
                            System.IO.File.Delete(filePath);
                        }
                        file2.SaveAs(filePath);
                    }

                    if (account.AccountDetail.Count() > 0)
                    {
                        var ad = _accountDB.GetAccountDetailByAccountCode(vm.ID);
                        ad.ImagePath = imagePath;
                        ad.SignPath = signPath;
                        ad.Gender = vm.Gender;
                        ad.BirthdayType = vm.BirthdayType;
                        ad.Birthday = vm.Birthday;
                        ad.ExtentionNumber = vm.ExtentionNumber;
                        ad.MobileNumber = vm.MobileNumber;
                        ad.ZipCode = vm.ZipCode;
                        ad.Address1 = vm.Address1;
                        ad.Address2 = vm.Address2;
                        _accountDB.EditAccountDetail(ad, true, _accountID);
                    }
                    else
                    {
                        AccountDetail ad = new AccountDetail
                        {
                            AccountID = vm.ID,
                            ImagePath = imagePath,
                            SignPath = signPath,
                            Gender = vm.Gender,
                            BirthdayType = vm.BirthdayType,
                            Birthday = vm.Birthday,
                            ExtentionNumber = vm.ExtentionNumber,
                            MobileNumber = vm.MobileNumber,
                            ZipCode = vm.ZipCode,
                            Address1 = vm.Address1,
                            Address2 = vm.Address2,
                        };
                        _accountDB.AddAccountDetail(ad, true, _accountID);
                    }


                    //mailPassword 값이 존재하는 경우 => AccountEmail 존재여부에 따라 신규생성 하거나, 수정
                    var ac = _mailManagerDB.GetAccountMailByAccountID(account.ID);
                    if (ac == null)
                    {
                        if (string.IsNullOrEmpty(mailPassword))
                        {
                            mailPassword = "";
                        }
                        AccountMail accountMail = new AccountMail
                        {
                            AccountID = account.ID,
                            Password = mailPassword,
                            LimitedCapacity = 2,
                            NotificationCapacity = 90,
                            IsSign = false
                        };
                        _mailManagerDB.AddAccountMail(accountMail, true, _accountID);
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(mailPassword))
                        {
                            ac.Password = mailPassword;
                            _mailManagerDB.EditAccountMail(ac, true, _accountID);
                        }
                    }

                    //securityLevel SS/SC/AS/AC/D
                    if (!string.IsNullOrEmpty(securityLevel))
                    {
                        int astID = 3;//S/A/D
                        bool securityType = false;
                        switch (securityLevel)
                        {
                            case "SS":
                                astID = 1;//S/A/D
                                securityType = true;
                                break;
                            case "SC":
                                astID = 1;//S/A/D
                                break;
                            case "AS":
                                astID = 2;//S/A/D
                                securityType = true;
                                break;
                            case "AC":
                                astID = 2;//S/A/D
                                break;
                        }
                        _approvalDB.EditApprovalSecurityTypeAccount(account.ID, astID, securityType, true, _accountID);
                    }

                    string s = "accountManagerCallAccountInfomation();";
                    return JavaScript(s);
                }
                else
                {
                    ModelState.AddModelError("Email", _Language.Get("중복 이메일(아이디)이 이미 존재합니다"));
                }


            }

            var positions = _accountDB.GetPositionUseAll();
            positions = positions.OrderByDescending(m => m.OrderNo).ToList();
            var positionLists = from position in positions
                                select new SelectListItem
                                {
                                    Value = position.ID.ToString(),
                                    Text = position.PositionName,
                                    Selected = position.ID == vm.PositionID ? true : false
                                };
            ViewBag.PositionList = positionLists.ToList();

            var depts = _accountDB.GetDepartmentUseAll();
            var deptLists = from dept in depts
                            select new SelectListItem
                            {
                                Value = dept.ID.ToString(),
                                Text = dept.DepartmentName,
                                Selected = dept.ID == vm.DepartmentID ? true : false
                            };
            ViewBag.DepartmentList = deptLists.ToList();

            var groups = _accountDB.GetAccountGroupUseAll();
            var groupLists = from ag in groups
                             select new SelectListItem
                             {
                                 Value = ag.ID.ToString(),
                                 Text = ag.AccountGroupName,
                                 Selected = ag.ID == vm.AccountGroupID ? true : false
                             };
            ViewBag.AccountGroupList = groupLists.ToList();

            ViewBag.SecurityLevel = securityLevel;

            return View(vm);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 1, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.비밀번호초기화)]
        public string ResetPassword(int accountID)
        {
            string result = "success";
            try
            {
                var account = _accountDB.GetAccountByCode(accountID);
                account.LogPW = Encrypts.EncryptSHA256(account.Email);
                _accountDB.EditAccount(account, true, _accountID);
            }
            catch
            {
                result = "fail";
            }
            return result;
        }

        [AjaxOnly]
        public ActionResult DetailAccount(int accountID)
        {
            var account = _accountDB.GetAccountByCode(accountID);
            var dept = account.Department;
            var deptLevel = dept.TreeLevel;
            var strChk = _Language.Get("소속 부서만") + " ["+ deptLevel + "]";
            if (deptLevel != account.AccessLevel) {
                if (account.AccessLevel == -1)
                {
                    strChk = _Language.Get("전체 하위부서")+" [-1]";
                }
                else {
                    var deptChk = _accountDB.GetDepartmentByCheckCodes(account.AccessLevel, dept.ID);
                    strChk = deptChk.DepartmentName + " ["+deptChk.TreeLevel+"]";
                }
            }
            if(account.AccessLevel ==9)
            {
                strChk = "";
            }
            ViewBag.StrChk = strChk;

            return View(account);
        }


        [AjaxOnly]
        public ActionResult Clear()
        {
            return View();
        }


    }
}