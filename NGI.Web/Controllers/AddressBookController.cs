using NGI.Common.Resources;
using NGI.Common.Enums;
using NGI.Core.Models;
using NGI.Core.WebInterfaces;
using NGI.Web.Filters;
using PagedList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NGI.Web.Controllers
{
    [LoginCheck]
    public class AddressBookController : BaseController
    {
        private readonly IServiceAuth _authDB;
        private readonly IAddressBook _addressDB;
        private readonly IAccount _accountDB;
        public AddressBookController(IServiceAuth authDB, IAddressBook addressDB, IAccount accountDB)
        {
            _authDB = authDB;
            _addressDB = addressDB;
            _accountDB = accountDB;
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
        public ActionResult AddressBookTree(int groupType)
        {
            switch (groupType)
            {
                case 0:
                    ViewBag.AddressEGroups = _addressDB.GetAddressEGroupAllByAccountCode(_accountID);
                    ViewBag.AddressSGroups = _addressDB.GetAddressSGroupAll();
                    break;
                case 1:
                    ViewBag.AddressEGroups = _addressDB.GetAddressEGroupAllByAccountCode(_accountID);
                    break;
                case 2:
                    ViewBag.AddressSGroups = _addressDB.GetAddressSGroupAll();
                    break;
            }
            ViewBag.GroupType = groupType;
            return View();
        }

        [AjaxOnly]
        public ActionResult AddressBookList(int? pageCount, int viewType, int groupID, string searchStr)
        {
            ViewBag.MenuAuth = CheckAuth("Index");
            if (pageCount == null)
            {
                pageCount = 10;
            }
            ViewBag.PageCount = pageCount;
            ViewBag.SearchStr = searchStr;
            //viewType : 0 전체, 1:개인, 2:공유, 3:조직도
            ViewBag.ViewType = viewType;
            ViewBag.GroupID = groupID;
            return View();
        }

        [AjaxOnly]
        public ActionResult AddressEBookList(int? page, int pageCount, int groupID, string searchStr, string sort)
        {
            if (page == null || page == 0) { page = 1; }
            ViewBag.page = page;
            ViewBag.pageCount = pageCount;
            ViewBag.GroupID = groupID;

            string groupName = _Language.Get("전체");
            if (groupID != 0)
            {
                groupName = _addressDB.GetAddressEGroupByCode(groupID).GroupName;
            }
            ViewBag.Group = groupName;
            var addressEs = _addressDB.GetAddressEbooksByGroupCode(groupID, _accountID);
            if (!string.IsNullOrEmpty(searchStr))
            {
                addressEs = addressEs.Where(m => m.CompanyName.Contains(searchStr) || m.Name.Contains(searchStr) || m.Email.Contains(searchStr) || m.Mobile.Contains(searchStr));
            }
            ViewBag.SearchStr = searchStr;

            if (!string.IsNullOrEmpty(sort))
            {
                switch (sort)
                {
                    case "name":
                        addressEs = addressEs.OrderBy(m => m.Name);
                        break;
                    case "name_desc":
                        addressEs = addressEs.OrderByDescending(m => m.Name);
                        break;
                    case "company":
                        addressEs = addressEs.OrderBy(m => m.CompanyName);
                        break;
                    case "company_desc":
                        addressEs = addressEs.OrderByDescending(m => m.CompanyName);
                        break;
                    case "dept":
                        addressEs = addressEs.OrderBy(m => m.PartName);
                        break;
                    case "dept_desc":
                        addressEs = addressEs.OrderByDescending(m => m.PartName);
                        break;
                    case "mobile":
                        addressEs = addressEs.OrderBy(m => m.Mobile);
                        break;
                    case "mobile_desc":
                        addressEs = addressEs.OrderByDescending(m => m.Mobile);
                        break;
                    case "email":
                        addressEs = addressEs.OrderBy(m => m.Email);
                        break;
                    case "email_desc":
                        addressEs = addressEs.OrderByDescending(m => m.Email);
                        break;
                }
            }
            ViewBag.Sort = sort;

            int totalCount1 = addressEs.Count();
            ViewBag.totalCount = totalCount1;

            int pageSize1 = pageCount;//(pageCount ?? 5);
            int pageNumber1 = (page ?? 1);
            int maxPage1 = (totalCount1 / pageSize1) + (totalCount1 % pageSize1 > 0 ? 1 : 0);
            ViewBag.MaxPage = maxPage1;

            return View(addressEs.ToPagedList(pageNumber1, pageSize1));
        }

        [AjaxOnly]
        public ActionResult AddressSBookList(int? page, int pageCount, int groupID, string searchStr, string sort)
        {
            if (page == null || page == 0) { page = 1; }
            ViewBag.page = page;
            ViewBag.pageCount = pageCount;
            ViewBag.GroupID = groupID;

            string groupName = _Language.Get("전체");
            if (groupID != 0)
            {
                groupName = _addressDB.GetAddressSGroupByCode(groupID).GroupName;
            }
            ViewBag.Group = groupName;
            var addressSs = _addressDB.GetAddressSbooksByGroupCode(groupID);
            if (!string.IsNullOrEmpty(searchStr))
            {
                addressSs = addressSs.Where(m => m.CompanyName.Contains(searchStr) || m.Name.Contains(searchStr) || m.Email.Contains(searchStr) || m.Mobile.Contains(searchStr));
            }
            ViewBag.SearchStr = searchStr;

            if (!string.IsNullOrEmpty(sort))
            {
                switch (sort)
                {
                    case "name":
                        addressSs = addressSs.OrderBy(m => m.Name);
                        break;
                    case "name_desc":
                        addressSs = addressSs.OrderByDescending(m => m.Name);
                        break;
                    case "company":
                        addressSs = addressSs.OrderBy(m => m.CompanyName);
                        break;
                    case "company_desc":
                        addressSs = addressSs.OrderByDescending(m => m.CompanyName);
                        break;
                    case "dept":
                        addressSs = addressSs.OrderBy(m => m.PartName);
                        break;
                    case "dept_desc":
                        addressSs = addressSs.OrderByDescending(m => m.PartName);
                        break;
                    case "mobile":
                        addressSs = addressSs.OrderBy(m => m.Mobile);
                        break;
                    case "mobile_desc":
                        addressSs = addressSs.OrderByDescending(m => m.Mobile);
                        break;
                    case "email":
                        addressSs = addressSs.OrderBy(m => m.Email);
                        break;
                    case "email_desc":
                        addressSs = addressSs.OrderByDescending(m => m.Email);
                        break;
                }
            }
            ViewBag.Sort = sort;

            int totalCount1 = addressSs.Count();
            ViewBag.totalCount = totalCount1;

            int pageSize1 = pageCount;//(pageCount ?? 5);
            int pageNumber1 = (page ?? 1);
            int maxPage1 = (totalCount1 / pageSize1) + (totalCount1 % pageSize1 > 0 ? 1 : 0);
            ViewBag.MaxPage = maxPage1;

            return View(addressSs.ToPagedList(pageNumber1, pageSize1));
        }

        [AjaxOnly]
        public ActionResult AddressAccountList(int? page, int pageCount, int groupID, string searchStr, string sort)
        {
            if (page == null || page == 0) { page = 1; }
            ViewBag.page = page;
            ViewBag.pageCount = pageCount;
            ViewBag.GroupID = groupID;

            string groupName = _Language.Get("전체");
            if (groupID != 0)
            {
                groupName = _accountDB.GetDepartmentByCode(groupID).DepartmentName;
            }
            ViewBag.Group = groupName;
            var accounts = _accountDB.GetAccountsByDepartmentCode(groupID);
            accounts = accounts.Where(m => m.StateFlag);//사용중인 직원리스트만 표현
            if (!string.IsNullOrEmpty(searchStr))
            {
                accounts = accounts.Where(m => m.AccountName.Contains(searchStr) || m.Email.Contains(searchStr) || m.AccountDetail.FirstOrDefault().MobileNumber.Contains(searchStr));
            }
            ViewBag.SearchStr = searchStr;

            if (!string.IsNullOrEmpty(sort))
            {
                switch (sort)
                {
                    case "name":
                        accounts = accounts.OrderBy(m => m.AccountName);
                        break;
                    case "name_desc":
                        accounts = accounts.OrderByDescending(m => m.AccountName);
                        break;
                    case "position":
                        accounts = accounts.OrderBy(m => m.Position.OrderNo);
                        break;
                    case "position_desc":
                        accounts = accounts.OrderByDescending(m => m.Position.OrderNo);
                        break;
                    case "dept":
                        accounts = accounts.OrderBy(m => m.Department.DepartmentName);
                        break;
                    case "dept_desc":
                        accounts = accounts.OrderByDescending(m => m.Department.DepartmentName);
                        break;
                    case "mobile":
                        accounts = accounts.OrderBy(m => m.AccountDetail.FirstOrDefault().MobileNumber);
                        break;
                    case "mobile_desc":
                        accounts = accounts.OrderByDescending(m => m.AccountDetail.FirstOrDefault().MobileNumber);
                        break;
                    case "tel":
                        accounts = accounts.OrderBy(m => m.AccountDetail.FirstOrDefault().ExtentionNumber);
                        break;
                    case "tel_desc":
                        accounts = accounts.OrderByDescending(m => m.AccountDetail.FirstOrDefault().ExtentionNumber);
                        break;
                    case "email":
                        accounts = accounts.OrderBy(m => m.Email);
                        break;
                    case "email_desc":
                        accounts = accounts.OrderByDescending(m => m.Email);
                        break;
                }
            }
            ViewBag.Sort = sort;

            int totalCount1 = accounts.Count();
            ViewBag.totalCount = totalCount1;

            int pageSize1 = pageCount;//(pageCount ?? 5);
            int pageNumber1 = (page ?? 1);
            int maxPage1 = (totalCount1 / pageSize1) + (totalCount1 % pageSize1 > 0 ? 1 : 0);
            ViewBag.MaxPage = maxPage1;

            return View(accounts.ToPagedList(pageNumber1, pageSize1));
        }

        [AjaxOnly]
        public ActionResult AddressBookDetail(int flag, int accountID)
        {
            ViewBag.Flag = flag;
            switch (flag)
            {
                case 1:
                    var aeb = _addressDB.GetAddressEBookByCode(accountID);
                    ViewBag.Account = aeb;
                    break;
                case 2:
                    var asb = _addressDB.GetAddressSBookByCode(accountID);
                    ViewBag.Account = asb;
                    break;
                case 3:
                    var account = _accountDB.GetAccountByCode(accountID);
                    ViewBag.Account = account;
                    break;
            }
            return View();
        }

        [AjaxOnly]
        public ActionResult CreateAddressEGroup()
        {
            AddressEGroup aeg = new AddressEGroup
            {
                AccountID = _accountID,
                OrderNo = 1,
                StateFlag = true
            };
            return View(aeg);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.생성, DirectObject = (int)ServiceDirectObject.개인주소그룹)]
        public ActionResult CreateAddressEGroup(AddressEGroup aeg)
        {
            if (ModelState.IsValid)
            {
                aeg.OrderNo = _addressDB.GetAddressEGroupMaxOrderNo();
                _addressDB.AddAddressEGroup(aeg, true, _accountID);

                string s = "afterCreateEditAddressGroup('" + 1 + "','" + aeg.ID + "');";//주소록 타입, ID
                return JavaScript(s);
            }
            return View(aeg);
        }

        [AjaxOnly]
        public ActionResult EditAddressEGroup(int groupID)
        {
            var aeg = _addressDB.GetAddressEGroupByCode(groupID);
            return View(aeg);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.개인주소그룹)]
        public ActionResult EditAddressEGroup(AddressEGroup aeg)
        {
            if (ModelState.IsValid)
            {
                _addressDB.EditAddressEGroup(aeg, true, _accountID);

                string s = "afterCreateEditAddressGroup('" + 1 + "','" + aeg.ID + "');";//주소록 타입, ID
                return JavaScript(s);
            }
            return View(aeg);
        }

        [AjaxOnly]
        public ActionResult DeleteAddressEGroup(int groupID)
        {
            var aeg = _addressDB.GetAddressEGroupByCode(groupID);
            return View(aeg);
        }

        [AjaxOnly]
        [HttpPost, ActionName("DeleteAddressEGroup")]
        [ValidateAntiForgeryToken]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.삭제, DirectObject = (int)ServiceDirectObject.개인주소그룹)]
        public ActionResult DeleteAddressEGroupConfirm(int ID)
        {
            if (ModelState.IsValid)
            {
                _addressDB.DeleteAddressEGroup(ID, true, _accountID);
                string s = "afterCreateEditAddressGroup('" + 1 + "','" + 0 + "');";//주소록 타입, ID
                return JavaScript(s);
            }

            var aeg = _addressDB.GetAddressEGroupByCode(ID);
            return View(aeg);
        }

        [AjaxOnly]
        public ActionResult CreateAddressSGroup()
        {
            AddressSGroup asg = new AddressSGroup
            {
                OrderNo = 1,
                StateFlag = true
            };

            return View(asg);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.생성, DirectObject = (int)ServiceDirectObject.공유주소그룹)]
        public ActionResult CreateAddressSGroup(AddressSGroup asg)
        {
            if (ModelState.IsValid)
            {
                asg.OrderNo = _addressDB.GetAddressSGroupMaxOrderNo();
                _addressDB.AddAddressSGroup(asg, true, _accountID);

                string s = "afterCreateEditAddressGroup('" + 2 + "','" + asg.ID + "');";//주소록 타입, ID
                return JavaScript(s);
            }
            return View(asg);
        }

        [AjaxOnly]
        public ActionResult EditAddressSGroup(int groupID)
        {
            var asg = _addressDB.GetAddressSGroupByCode(groupID);
            return View(asg);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.공유주소그룹)]
        public ActionResult EditAddressSGroup(AddressSGroup asg)
        {
            if (ModelState.IsValid)
            {
                _addressDB.EditAddressSGroup(asg, true, _accountID);

                string s = "afterCreateEditAddressGroup('" + 2 + "','" + asg.ID + "');";//주소록 타입, ID
                return JavaScript(s);
            }
            return View(asg);
        }

        [AjaxOnly]
        public ActionResult DeleteAddressSGroup(int groupID)
        {
            var asg = _addressDB.GetAddressSGroupByCode(groupID);
            return View(asg);
        }

        [AjaxOnly]
        [HttpPost, ActionName("DeleteAddressSGroup")]
        [ValidateAntiForgeryToken]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.삭제, DirectObject = (int)ServiceDirectObject.공유주소그룹)]
        public ActionResult DeleteAddressSGroupConfirm(int ID)
        {
            if (ModelState.IsValid)
            {
                _addressDB.DeleteAddressSGroup(ID, true, _accountID);
                string s = "afterCreateEditAddressGroup('" + 2 + "','" + 0 + "');";//주소록 타입, ID
                return JavaScript(s);
            }

            var aeg = _addressDB.GetAddressEGroupByCode(ID);
            return View(aeg);
        }

        [AjaxOnly]
        public ActionResult CreateAddressEBook(int groupID)
        {
            AddressEBook aeb = new AddressEBook();

            var groups = _addressDB.GetAddressEGroupAllByAccountCode(_accountID);
            var groupLists = from ag in groups
                             select new SelectListItem
                             {
                                 Value = ag.ID.ToString(),
                                 Text = ag.GroupName,
                                 Selected = ag.ID == groupID ? true : false
                             };
            ViewBag.GroupList = groupLists.ToList();

            return View(aeb);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.생성, DirectObject = (int)ServiceDirectObject.개인주소록)]
        public ActionResult CreateAddressEBook(AddressEBook aeb)
        {
            if (ModelState.IsValid)
            {
                _addressDB.AddAddressEBook(aeb, true, _accountID);
                string s = "addressBookCallAddressBookList();";
                return JavaScript(s);
            }

            var groups = _addressDB.GetAddressEGroupAllByAccountCode(_accountID);
            var groupLists = from ag in groups
                             select new SelectListItem
                             {
                                 Value = ag.ID.ToString(),
                                 Text = ag.GroupName,
                                 Selected = ag.ID == aeb.AddressEGroupID ? true : false
                             };
            ViewBag.GroupList = groupLists.ToList();

            return View(aeb);
        }

        [AjaxOnly]
        public ActionResult CreateAddressSBook(int groupID)
        {
            AddressSBook asb = new AddressSBook
            {
                AccountID = _accountID
            };

            var groups = _addressDB.GetAddressSGroupAll();
            var groupLists = from ag in groups
                             select new SelectListItem
                             {
                                 Value = ag.ID.ToString(),
                                 Text = ag.GroupName,
                                 Selected = ag.ID == groupID ? true : false
                             };
            ViewBag.GroupList = groupLists.ToList();

            return View(asb);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.생성, DirectObject = (int)ServiceDirectObject.공유주소록)]
        public ActionResult CreateAddressSBook(AddressSBook asb)
        {
            asb.RegDate = DateTime.Now;
            if (ModelState.IsValid)
            {
                _addressDB.AddAddressSBook(asb, true, _accountID);
                string s = "addressBookCallAddressBookList();";
                return JavaScript(s);
            }

            var groups = _addressDB.GetAddressSGroupAll();
            var groupLists = from ag in groups
                             select new SelectListItem
                             {
                                 Value = ag.ID.ToString(),
                                 Text = ag.GroupName,
                                 Selected = ag.ID == asb.AddressSGroupID ? true : false
                             };
            ViewBag.GroupList = groupLists.ToList();

            return View(asb);
        }

        [AjaxOnly]
        public ActionResult EditAddressEBook(int addressID)
        {
            var aeb = _addressDB.GetAddressEBookByCode(addressID);
            var groups = _addressDB.GetAddressEGroupAllByAccountCode(_accountID);
            var groupLists = from ag in groups
                             select new SelectListItem
                             {
                                 Value = ag.ID.ToString(),
                                 Text = ag.GroupName,
                                 Selected = ag.ID == aeb.AddressEGroupID ? true : false
                             };
            ViewBag.GroupList = groupLists.ToList();
            return View(aeb);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.개인주소록)]
        public ActionResult EditAddressEBook(AddressEBook aeb)
        {
            if (ModelState.IsValid)
            {
                _addressDB.EditAddressEBook(aeb, true, _accountID);
                string s = "addressBookCallAddressBookList();";
                return JavaScript(s);
            }

            var groups = _addressDB.GetAddressEGroupAllByAccountCode(_accountID);
            var groupLists = from ag in groups
                             select new SelectListItem
                             {
                                 Value = ag.ID.ToString(),
                                 Text = ag.GroupName,
                                 Selected = ag.ID == aeb.AddressEGroupID ? true : false
                             };
            ViewBag.GroupList = groupLists.ToList();
            return View(aeb);
        }

        [AjaxOnly]
        public ActionResult EditAddressSBook(int addressID)
        {
            var asb = _addressDB.GetAddressSBookByCode(addressID);
            asb.AccountID = _accountID;
            var groups = _addressDB.GetAddressSGroupAll();
            var groupLists = from ag in groups
                             select new SelectListItem
                             {
                                 Value = ag.ID.ToString(),
                                 Text = ag.GroupName,
                                 Selected = ag.ID == asb.AddressSGroupID ? true : false
                             };
            ViewBag.GroupList = groupLists.ToList();
            return View(asb);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.공유주소록)]
        public ActionResult EditAddressSBook(AddressSBook asb)
        {
            asb.RegDate = DateTime.Now;
            if (ModelState.IsValid)
            {
                _addressDB.EditAddressSBook(asb, true, _accountID);
                string s = "addressBookCallAddressBookList();";
                return JavaScript(s);
            }

            var groups = _addressDB.GetAddressSGroupAll();
            var groupLists = from ag in groups
                             select new SelectListItem
                             {
                                 Value = ag.ID.ToString(),
                                 Text = ag.GroupName,
                                 Selected = ag.ID == asb.AddressSGroupID ? true : false
                             };
            ViewBag.GroupList = groupLists.ToList();

            return View(asb);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.삭제, DirectObject = (int)ServiceDirectObject.개인주소록)]
        public string DeleteAddressEBook(int[] idKey)
        {
            string result = "";
            try
            {
                _addressDB.DeleteAddressEBooks(idKey, true, _accountID);
                result = "success";
            }
            catch
            {
                result = "fail";
            }
            return result;
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.삭제, DirectObject = (int)ServiceDirectObject.공유주소록)]
        public string DeleteAddressSBook(int[] idKey)
        {
            string result = "";
            try
            {
                _addressDB.DeleteAddressSBooks(idKey, true, _accountID);
                result = "success";
            }
            catch
            {
                result = "fail";
            }
            return result;
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.개인주소그룹)]
        public void ChangeSortingAddressEGroup(int currentID, int newOrderNo)
        {
            _addressDB.ChangeSortingAddressEGroup(currentID, newOrderNo, true, _accountID);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.공유주소그룹)]
        public void ChangeSortingAddressSGroup(int currentID, int newOrderNo)
        {
            _addressDB.ChangeSortingAddressSGroup(currentID, newOrderNo, true, _accountID);
        }


        #region 대쉬보드UI
        [AjaxOnly]
        public ActionResult DashBoard()
        {
            return View();
        }

        [AjaxOnly]
        public ActionResult DashBoardAddressList(string addressType)
        {
            ViewBag.AddressType = addressType;
            var addressEs = _addressDB.GetAddressEbooksByGroupCode(0, _accountID);
            var eList = addressEs.Skip(0).Take(10).ToList();
            ViewBag.EList = eList;
            var addressSs = _addressDB.GetAddressSbooksByGroupCode(0);
            var sList = addressSs.Skip(0).Take(10).ToList();
            ViewBag.SList = sList;
            return View();
        }
        #endregion

    }
}