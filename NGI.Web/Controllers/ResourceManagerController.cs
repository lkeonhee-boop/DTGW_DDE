using NGI.Common.Enums;
using NGI.Core.Models;
using NGI.Core.ViewModels;
using NGI.Core.WebInterfaces;
using NGI.Web.Filters;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NGI.Web.Controllers
{
    [LoginCheck]
    public class ResourceManagerController : BaseController
    {
        private readonly IServiceAuth _authDB;
        private readonly IResourceManager _resourceDB;
        public ResourceManagerController(IServiceAuth authDB, IResourceManager resourceDB)
        {
            _authDB = authDB;
            _resourceDB = resourceDB;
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
            ViewBag.FirstID = _resourceDB.GetFirstResourceID("All");
            ViewBag.MenuAuth = CheckAuth("Index");
            var resourceTypes = _resourceDB.GetResourceTypeAll();
            return View(resourceTypes);
        }

        [AjaxOnly]
        public ActionResult ResourceTypeList(int? resourceTypeID)
        {
            var resourceTypes = _resourceDB.GetResourceTypeAll();
            if (resourceTypeID != null && resourceTypeID != 0)
            {
                resourceTypes = resourceTypes.Where(m => m.ID == (int)resourceTypeID).ToList();
            }
            return View(resourceTypes);
        }

        [AjaxOnly]
        public ActionResult ResourceList(int resourceTypeID)
        {
            ViewBag.ResourceTypeID = resourceTypeID;
            ViewBag.MenuAuth = CheckAuth("Index");
            var resources = _resourceDB.GetResourceTargetsAll(resourceTypeID);
            return View(resources);
        }

        [AjaxOnly]
        public ActionResult ResourcesInfomation(int resourceTypeID)
        {
            ViewBag.MenuAuth = CheckAuth("Index");
            var resourceType = _resourceDB.GetResourceTypeByCode(resourceTypeID);
            ViewBag.ResourceType = resourceType;
            var resources = _resourceDB.GetResourceTargetsAll(resourceTypeID);
            return View(resources);
        }

        [AjaxOnly]
        public ActionResult ResourceInfomation(int resourceID)
        {
            ViewBag.MenuAuth = CheckAuth("Index");
            var resource = _resourceDB.GetResourceTargetByCode(resourceID);
            return View(resource);
        }


        #region 자원 C/U/D
        [AjaxOnly]
        public ActionResult CreateResource(int resourceTypeID)
        {
            ResourceVM vm = new ResourceVM()
            {
                ResourceTypeID = resourceTypeID,
                StateFlag = true,
                DetailChk = false,
                InsuranceChk = false
            };
            var resourceTypes = _resourceDB.GetResourceTypeAll();
            var resourceTypeLists = from resourceType in resourceTypes
                                    select new SelectListItem
                                    {
                                        Value = resourceType.ID.ToString(),
                                        Text = resourceType.Name,
                                        Selected = resourceType.ID == resourceTypeID ? true : false
                                    };
            ViewBag.ResourceTypeList = resourceTypeLists.ToList();

            ViewBag.ResourceType = resourceTypes.Where(m => m.ID == resourceTypeID).FirstOrDefault();

            return View(vm);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.생성, DirectObject = (int)ServiceDirectObject.자원예약관리)]
        public ActionResult CreateResource(ResourceVM vm, HttpPostedFileBase files)
        {
            if (ModelState.IsValid)
            {
                ResourceTarget rt = new ResourceTarget
                {
                    ResourceTypeID = vm.ResourceTypeID,
                    Name = vm.Name,
                    StateFlag = vm.StateFlag,
                    OrderNo = _resourceDB.GetResourceTargetMaxOrderNo(vm.ResourceTypeID)
                };

                ResourceDetail rd = new ResourceDetail
                {
                    ModelNo = vm.ModelNo,
                    PurchaseDate = vm.PurchaseDate,
                    Memo = vm.Memo,
                    InsuranceName = vm.InsuranceName,
                    EmergencyContact = vm.EmergencyContact,
                    ContactMan = vm.ContactMan,
                    InsuranceStartDate = vm.InsuranceStartDate,
                    InsuranceEndDate = vm.InsuranceEndDate
                };

                rt.ResourceDetail.Add(rd);
                _resourceDB.AddResourceTarget(rt, true, _accountID);

                string fileName = "resource_" + rt.ID;
                if (files != null && files.ContentLength > 0)
                {
                    string filExt = Path.GetExtension(files.FileName);
                    string fileFullName = fileName + filExt;
                    string filePath = Server.MapPath("~/UploadResource/ResourceImages/" + fileFullName);

                    bool existFile = System.IO.File.Exists(filePath);
                    if (existFile)
                    {
                        System.IO.File.Delete(filePath);
                    }
                    files.SaveAs(filePath);

                    rd.ImagePath = "/UploadResource/ResourceImages/" + fileFullName;
                    _resourceDB.EditResourceDetail(rd, true, _accountID);
                }

                string s = "resourceManagerAfterCreateEditResourceType('" + rt.ResourceTypeID + "','','2');";
                return JavaScript(s);
            }

            var resourceTypes = _resourceDB.GetResourceTypeAll();
            var resourceTypeLists = from resourceType in resourceTypes
                                    select new SelectListItem
                                    {
                                        Value = resourceType.ID.ToString(),
                                        Text = resourceType.Name,
                                        Selected = resourceType.ID == vm.ResourceTypeID ? true : false
                                    };
            ViewBag.ResourceTypeList = resourceTypeLists.ToList();
            ViewBag.ResourceType = resourceTypes.Where(m => m.ID == vm.ResourceTypeID).FirstOrDefault();

            return View(vm);
        }

        [AjaxOnly]
        public ActionResult EditResource(int resourceID)
        {
            var rt = _resourceDB.GetResourceTargetByCode(resourceID);
            var rd = rt.ResourceDetail.FirstOrDefault();
            ResourceVM vm = new ResourceVM()
            {
                ID = rt.ID,
                ResourceTypeID = rt.ResourceTypeID,
                ResourceDetailID = rd.ID,
                Name = rt.Name,
                StateFlag = rt.StateFlag,
                ModelNo = rd.ModelNo,
                PurchaseDate = rd.PurchaseDate,
                Memo = rd.Memo,
                InsuranceName = rd.InsuranceName,
                EmergencyContact = rd.EmergencyContact,
                ContactMan = rd.ContactMan,
                InsuranceStartDate = rd.InsuranceStartDate,
                InsuranceEndDate = rd.InsuranceEndDate,
                DetailChk = false,
                InsuranceChk = false,
                ImagePath = rd.ImagePath
            };

            if (rd.PurchaseDate != null || !string.IsNullOrEmpty(rd.Memo) || !string.IsNullOrEmpty(rd.Memo))
            {
                vm.DetailChk = true;
            }
            if (rd.InsuranceStartDate != null || rd.InsuranceEndDate != null || !string.IsNullOrEmpty(rd.InsuranceName) || !string.IsNullOrEmpty(rd.EmergencyContact) || !string.IsNullOrEmpty(rd.ContactMan))
            {
                vm.InsuranceChk = true;
            }

            var resourceTypes = _resourceDB.GetResourceTypeAll();
            var resourceTypeLists = from resourceType in resourceTypes
                                    select new SelectListItem
                                    {
                                        Value = resourceType.ID.ToString(),
                                        Text = resourceType.Name,
                                        Selected = resourceType.ID == vm.ResourceTypeID ? true : false
                                    };
            ViewBag.ResourceTypeList = resourceTypeLists.ToList();
            ViewBag.ResourceType = resourceTypes.Where(m => m.ID == vm.ResourceTypeID).FirstOrDefault();

            return View(vm);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.자원예약관리)]
        public ActionResult EditResource(ResourceVM vm, HttpPostedFileBase files)
        {
            if (ModelState.IsValid)
            {
                var rt = _resourceDB.GetResourceTargetByCode(vm.ID);
                rt.Name = vm.Name;
                rt.StateFlag = vm.StateFlag;
                rt.ResourceTypeID = vm.ResourceTypeID;
                _resourceDB.EditResourceTarget(rt, true, _accountID);

                var rd = _resourceDB.GetResourceDetailByCode(vm.ResourceDetailID);
                rd.ModelNo = vm.ModelNo;
                rd.PurchaseDate = vm.PurchaseDate;
                rd.Memo = vm.Memo;
                rd.InsuranceName = vm.InsuranceName;
                rd.EmergencyContact = vm.EmergencyContact;
                rd.ContactMan = vm.ContactMan;
                rd.InsuranceStartDate = vm.InsuranceStartDate;
                rd.InsuranceEndDate = vm.InsuranceEndDate;

                string fileName = "resource_" + rt.ID;
                if (files != null && files.ContentLength > 0)
                {
                    string filExt = Path.GetExtension(files.FileName);
                    string fileFullName = fileName + filExt;
                    string filePath = Server.MapPath("~/UploadResource/ResourceImages/" + fileFullName);

                    bool existFile = System.IO.File.Exists(filePath);
                    if (existFile)
                    {
                        System.IO.File.Delete(filePath);
                    }
                    files.SaveAs(filePath);

                    rd.ImagePath = "/UploadResource/ResourceImages/" + fileFullName;
                }

                _resourceDB.EditResourceDetail(rd, true, _accountID);

                string s = "resourceManagerAfterCreateEditResourceTarget('" + rt.ResourceTypeID + "','" + rt.ID + "');";
                return JavaScript(s);
            }

            var resourceTypes = _resourceDB.GetResourceTypeAll();
            var resourceTypeLists = from resourceType in resourceTypes
                                    select new SelectListItem
                                    {
                                        Value = resourceType.ID.ToString(),
                                        Text = resourceType.Name,
                                        Selected = resourceType.ID == vm.ResourceTypeID ? true : false
                                    };
            ViewBag.ResourceTypeList = resourceTypeLists.ToList();
            ViewBag.ResourceType = resourceTypes.Where(m => m.ID == vm.ResourceTypeID).FirstOrDefault();

            return View(vm);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.삭제, DirectObject = (int)ServiceDirectObject.자원예약관리)]
        public void DeleteResourceTarget(int resourceID)
        {
            var rd = _resourceDB.GetResourceDetailByResourceTargetCode(resourceID);
            if (rd != null)
            {
                if (!string.IsNullOrEmpty(rd.ImagePath))
                {
                    string filePath = Server.MapPath("~" + rd.ImagePath);

                    bool existFile = System.IO.File.Exists(filePath);
                    if (existFile)
                    {
                        System.IO.File.Delete(filePath);
                    }
                }
            }
            _resourceDB.DeleteResourceTarget(resourceID, true, _accountID);
        }
        #endregion

        #region 자원분류 C/U/D
        [AjaxOnly]
        public ActionResult CreateResourceType()
        {
            ResourceType rt = new ResourceType
            {
                StateFlag = true
            };
            return View(rt);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.생성, DirectObject = (int)ServiceDirectObject.자원예약관리)]
        public ActionResult CreateResourceType(ResourceType rt)
        {
            if (ModelState.IsValid)
            {
                _resourceDB.AddResourceType(rt, true, _accountID);
                string s = "resourceManagerAfterCreateEditResourceType('" + rt.ID + "','" + rt.Name + "','0');";
                return JavaScript(s);
            }
            return View(rt);
        }

        [AjaxOnly]
        public ActionResult EditResourceType(int resourceTypeID)
        {
            var rt = _resourceDB.GetResourceTypeByCode(resourceTypeID);
            return View(rt);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.자원예약관리)]
        public ActionResult EditResourceType(ResourceType rt)
        {
            if (ModelState.IsValid)
            {
                _resourceDB.EditResourceType(rt, true, _accountID);
                string s = "resourceManagerAfterCreateEditResourceType('" + rt.ID + "','" + rt.Name + "','1');";
                return JavaScript(s);
            }
            return View(rt);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.삭제, DirectObject = (int)ServiceDirectObject.자원예약관리)]
        public string DeleteResourceType(int resourceTypeID)
        {
            string result = "0";

            var rds = _resourceDB.GetResourceDetailByResourceTypeCode(resourceTypeID);
            foreach (var rd in rds)
            {
                if (!string.IsNullOrEmpty(rd.ImagePath))
                {
                    string filePath = Server.MapPath("~" + rd.ImagePath);

                    bool existFile = System.IO.File.Exists(filePath);
                    if (existFile)
                    {
                        System.IO.File.Delete(filePath);
                    }
                }
            }

            result = _resourceDB.DeleteResourceType(resourceTypeID, true, _accountID).ToString();
            return result;
        }

        #endregion


        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.자원예약관리)]
        public void ChangeSortingResource(int currentID, int newOrderNo)
        {
            _resourceDB.ChangeSortingResource(currentID, newOrderNo, true, _accountID);
        }


        [AjaxOnly]
        public ActionResult Clear()
        {
            return View();
        }

    }
}