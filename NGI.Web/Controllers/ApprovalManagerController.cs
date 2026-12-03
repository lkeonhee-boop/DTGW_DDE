using NGI.Common.Enums;
using NGI.Common.Resources;
using NGI.Core.Models;
using NGI.Core.WebInterfaces;
using NGI.Web.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NGI.Web.Controllers
{
    [LoginCheck]
    public class ApprovalManagerController : BaseController
    {
        private readonly IServiceAuth _authDB;
        private readonly IApprovalManager _approvalManagerDB;
        private readonly IWebMailManager _webMailManager;
        public ApprovalManagerController(IServiceAuth authDB, IApprovalManager approvalManagerDB, IWebMailManager webMailManager)
        {
            _authDB = authDB;
            _approvalManagerDB = approvalManagerDB;
            _webMailManager = webMailManager;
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

        #region 법인 및 소속직원관리 텝
        [AjaxOnly]
        public ActionResult CorporationTab()
        {
            ViewBag.MenuAuth = CheckAuth("Index");
            int firstCorporationID = _approvalManagerDB.GetFirstCorporationID();
            ViewBag.FirstCorporationID = firstCorporationID;
            return View();
        }

        [AjaxOnly]
        [HttpPost]    
        public void ChangeAttachFileLimit(int capacity)
        {
            _webMailManager.ChangeCompanyCapacity(capacity);
        }

        [AjaxOnly]
        public ActionResult AttachFileLimit()
        {
            ViewBag.MenuAuth = CheckAuth("Index");

            var cmb = _webMailManager.GetCompanyMailByCode();

            return View(cmb);
        }

        [AjaxOnly]
        public ActionResult CorporationList()
        {
            var corporationList = _approvalManagerDB.GetApprovalCorporationList("all");//all/use
            return View(corporationList);
        }

        [AjaxOnly]
        public ActionResult AccountControllSubTab(int corporationID,string searchStr)
        {
            ViewBag.SearchStr = searchStr;

            ViewBag.MenuAuth = CheckAuth("Index");
            var corporation = _approvalManagerDB.GetApprovalCorporationByCode(corporationID);
            return View(corporation);
        }

        [AjaxOnly]
        public ActionResult DocumentBoxStatusSubTab()
        {
            return View();
        }

        [AjaxOnly]
        public ActionResult CreateCorporation()
        {
            ApprovalCorporation ac = new ApprovalCorporation
            {
                StateFlag = true,
                IsPriority = false
            };
            return View(ac);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.생성, DirectObject = (int)ServiceDirectObject.법인정보)]
        public ActionResult CreateCorporation(ApprovalCorporation ac)
        {
            if (ModelState.IsValid)
            {

                _approvalManagerDB.AddApprovalCorporation(ac, true, _accountID);

                string s = "approvalManagerCreateEditAfterCorporation('" + ac.ID + "');";
                return JavaScript(s);
            }

            return View(ac);
        }

        [AjaxOnly]
        public ActionResult EditCorporation(int corporationID)
        {
            var cor = _approvalManagerDB.GetApprovalCorporationByCode(corporationID);
            return View(cor);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.법인정보)]
        public ActionResult EditCorporation(ApprovalCorporation ac)
        {
            if (ModelState.IsValid)
            {
                _approvalManagerDB.EditApprovalCorporation(ac, true, _accountID);
                string s = "approvalManagerCreateEditAfterCorporation('" + ac.ID + "');";
                return JavaScript(s);
            }
            return View(ac);
        }

        [AjaxOnly]
        public ActionResult EditCorporation2(int corporationID)
        {
            var cor = _approvalManagerDB.GetApprovalCorporationByCode(corporationID);
            return View(cor);
        }
        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.법인정보)]
        public ActionResult EditCorporation2(ApprovalCorporation ac)
        {
            if (ModelState.IsValid)
            {
                _approvalManagerDB.EditApprovalCorporation(ac, true, _accountID);
                string s = "approvalManagerCreateEditAfterCorporation('" + ac.ID + "');";
                return JavaScript(s);
            }
            return View(ac);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.법인정보)]
        public void AddAccountToCorporation(int corporationID, int[] idKey)
        {
            _approvalManagerDB.AddAccountToCorporation(corporationID, idKey, true, _accountID);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.법인정보)]
        public void CorporationAccount(int corporationID, string flag)
        {
            _approvalManagerDB.CorporationAccount(corporationID, flag, true, _accountID);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.법인정보)]
        public void DeleteAccountToCorporation(int corporationID, int accountID)
        {
            _approvalManagerDB.DeleteAccountToCorporation(corporationID, accountID, true, _accountID);
        }
        #endregion

        #region 결재문서 관리 텝
        [AjaxOnly]
        public ActionResult DocumentTab()
        {
            ViewBag.MenuAuth = CheckAuth("Index");
            int firstDocumentTypeID = _approvalManagerDB.GetFirstDocumentTypeID();
            ViewBag.FirstDocumentTypeID = firstDocumentTypeID;

            var corporations = _approvalManagerDB.GetApprovalCorporationList("use");
            var corporationID = corporations.Select(m=>m.ID).FirstOrDefault();
            ViewBag.CorporationID = corporationID;

            string corName = _Language.Get("사업부");
            var cor = _approvalManagerDB.GetPriorityCorporation();
            if (cor != null)
            {
                corName = cor.ShortName;
            }

            ViewBag.CorName = corName;

            var baseNumbers = _approvalManagerDB.GetDocumentBaseNumbers();
            ViewBag.BaseNumbers = baseNumbers;
            return View();
        }

        [AjaxOnly]
        public ActionResult DocumentList(string searchStr)
        {
            ViewBag.MenuAuth = CheckAuth("Index");
            var dts = _approvalManagerDB.GetApprovalDocumentTypeAll();
            if (!string.IsNullOrEmpty(searchStr))
            {
                dts = dts.Where(m => m.Name.Contains(searchStr)).OrderBy(m => m.Name).ToList();
            }
            ViewBag.SearchStr = searchStr;
            return View(dts);
        }

        [AjaxOnly]
        public ActionResult BaseDocumentConfig()
        {
            ViewBag.MenuAuth = CheckAuth("Index");
            string corName = _Language.Get("사업부");
            var cor = _approvalManagerDB.GetPriorityCorporation();
            if (cor != null)
            {
                corName = cor.ShortName;
            }

            ViewBag.CorName = corName;
            var baseNumbers = _approvalManagerDB.GetDocumentBaseNumbers();
            ViewBag.BaseNumbers = baseNumbers;
            return View();
        }

        [AjaxOnly]
        public ActionResult DocumentConfig(int documentTypeID, int corporationID)
        {
            ViewBag.MenuAuth = CheckAuth("Index");
            string corName = _Language.Get("사업부");
            var cor = _approvalManagerDB.GetPriorityCorporation();
            if (cor != null)
            {
                corName = cor.ShortName;
            }
            ViewBag.CorName = corName;

            var corporations = _approvalManagerDB.GetApprovalCorporationList("use");
            ViewBag.CorporationLists = corporations;
            if(corporationID == 0)
            {
                 corporationID = corporations.Select(m=>m.ID).FirstOrDefault();
            }
            ViewBag.CorporationID = corporationID;


            var documentType = _approvalManagerDB.GetApprovalDocumentTypeByCode(documentTypeID);
            return View(documentType);
        }

        [AjaxOnly]
        public ActionResult CreateDocumentFormat()
        {
            ApprovalDocumentType type = new ApprovalDocumentType
            {
                OrderNo = 1,
                StateFlag = true,
                AccountID = _accountID,
                AppLineType = 1,
                IsSign = false,
                CustomType = 0
            };
            return View(type);
        }

        [ValidateInput(false)]
        [AjaxOnly]
        [ValidateAntiForgeryToken]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.생성, DirectObject = (int)ServiceDirectObject.문서서식)]
        public ActionResult CreateDocumentFormat(ApprovalDocumentType document)
        {
            if (ModelState.IsValid)
            {
                //maxOrder, Base Number
                document.OrderNo = _approvalManagerDB.GetMaxOrderNoByDocumentType();
                var baseNumbers = _approvalManagerDB.GetDocumentBaseNumbers();
                foreach (var item in baseNumbers)
                {
                    switch (item.Name)
                    {
                        case "corporation":
                            document.DNo1 = item.IsCheck;
                            break;
                        case "department":
                            document.DNo2 = item.IsCheck;
                            break;
                        case "document":
                            document.DNo3 = item.IsCheck;
                            break;
                        case "year":
                            document.DNo4 = item.IsCheck;
                            break;
                        case "month":
                            document.DNo5 = item.IsCheck;
                            break;
                        case "number":
                            document.DocumentNo = item.StringLength;
                            document.Separator = item.Separator;
                            break;
                    }
                }
                _approvalManagerDB.AddApprovalDocumentType(document, true, _accountID);
                string s = "approvalManagerDocumentFormatAfterCreateEdit('" + document.ID + "');";
                return JavaScript(s);
            }

            return View(document);
        }

        [AjaxOnly]
        public ActionResult EditDocumentFormat(int documentTypeID)
        {
            var document = _approvalManagerDB.GetApprovalDocumentTypeByCode(documentTypeID);
            return View(document);
        }

        [ValidateInput(false)]
        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.문서서식)]
        public ActionResult EditDocumentFormat(ApprovalDocumentType document)
        {
            if (ModelState.IsValid)
            {
                _approvalManagerDB.EditApprovalDocumentType(document, true, _accountID);
                string s = "approvalManagerDocumentFormatAfterCreateEdit('" + document.ID + "');";
                return JavaScript(s);
            }
            return View(document);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.문서서식)]
        public void AddAccountToAgreement(int documentTypeID, int corporationID, int[] idKey)
        {
            _approvalManagerDB.AddAccountToAgreement(documentTypeID, corporationID ,idKey, true, _accountID);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.문서서식)]
        public void DeleteAllAccountToAgreement(int documentTypeID, int corporationID)
        {
            _approvalManagerDB.DeleteAllAccountToAgreement(documentTypeID, corporationID, true, _accountID);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.문서서식)]
        public void DeleteAccountToAgreement(int documentTypeID, int accountID, int corporationID)
        {
            _approvalManagerDB.DeleteAccountToAgreement(documentTypeID, accountID, corporationID, true, _accountID);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.문서서식)]
        public void AddAccountToRefference(int documentTypeID, int[] idKey, int corporationID)
        {
            _approvalManagerDB.AddAccountToRefference(documentTypeID, idKey, corporationID, true, _accountID);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.문서서식)]
        public void DeleteAllAccountToRefference(int documentTypeID, int corporationID)
        {
            _approvalManagerDB.DeleteAllAccountToRefference(documentTypeID, corporationID, true, _accountID);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.문서서식)]
        public void DeleteAccountToRefference(int documentTypeID, int accountID, int corporationID)
        {
            _approvalManagerDB.DeleteAccountToRefference(documentTypeID, accountID, corporationID,true, _accountID);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.문서서식)]
        public void AddAccountToApproval(int documentTypeID, int corporationID, int[] idKey)
        {
            _approvalManagerDB.AddAccountToApproval(documentTypeID, corporationID, idKey, true, _accountID);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.문서서식)]
        public void AddAccountToApproval2(int documentTypeID, int corporationID, int[] idKey, int[] idNumber)
        {
            _approvalManagerDB.AddAccountToApproval2(documentTypeID, corporationID, idKey, idNumber, true, _accountID);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.문서서식)]
        public void ChangeEndApproval2(int documentTypeID, int corporationID, int[] idKey, int[] idNumber, int[] idType)
        {
            _approvalManagerDB.ChangeEndApproval2(documentTypeID, corporationID, idKey, idNumber, idType, true, _accountID);

        }

        //병렬부서 및 선택병렬부서 결재라인 컨트롤 전체뷰
        [AjaxOnly]

        public ActionResult MakeApprovalWrapView(int documentTypeID, int corporationID, int ealtID)
        {
            ViewBag.MenuAuth = CheckAuth("Index");
            string corName = _Language.Get("사업부");
            var cor = _approvalManagerDB.GetPriorityCorporation();
            if (cor != null)
            {
                corName = cor.ShortName;
            }
            ViewBag.CorName = corName;

            var corporations = _approvalManagerDB.GetApprovalCorporationList("use");
            ViewBag.CorporationLists = corporations;
            if (corporationID == 0)
            {
                corporationID = corporations.Select(m => m.ID).FirstOrDefault();
            }
            ViewBag.CorporationID = corporationID;
            ViewBag.DocumentTypeID = documentTypeID;
            ViewBag.GroupId = ealtID;

            var documentType = _approvalManagerDB.GetApprovalDocumentTypeByCode(documentTypeID);
            return View(documentType);

            //var apas = _approvalManagerDB.GetApprovalParallelAccounts(ealtID).ToList();
            //return View(apas);
            ////return View();
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.문서서식)]
        public void AddAccountParallel(int documentTypeID, int corporationID, int[] idKey, int grpID)
        {
            _approvalManagerDB.AddAccountParallel(documentTypeID, corporationID, idKey, grpID, true, _accountID);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.문서서식)]
        public void ChangeApprovalType(int documentTypeID, int corporationID, int chgAccountID, int chgApprovalType)
        {
            _approvalManagerDB.ChangeApprovalType(documentTypeID, corporationID, chgAccountID, chgApprovalType, true, _accountID);

        }
        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.문서서식)]
        public void DeleteAccountToApproval2(int documentTypeID, int accountID, int corporationID)
        {
            _approvalManagerDB.DeleteAccountToApproval2(documentTypeID, accountID, corporationID, true, _accountID);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.문서서식)]
        public void AddAccountToApprovalDept(int documentTypeID, int corporationID)
        {
            _approvalManagerDB.AddAccountToApprovalDept(documentTypeID, corporationID, true, _accountID);
            
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.문서서식)]
        public void DeleteAllAccountToApproval(int documentTypeID, int corporationID)
        {
            _approvalManagerDB.DeleteAllAccountToApproval(documentTypeID, corporationID, true, _accountID);            
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.문서서식)]
        public void DeleteAccountToParalle(int documentTypeID, int corporationID,int groupID, int accountID)
        {
            _approvalManagerDB.DeleteAccountToParalle(documentTypeID, groupID, accountID, corporationID, true, _accountID);
            
        }
        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.문서서식)]
        public void DeleteAccountToApproval(int documentTypeID, int accountID, int corporationID)
        {
            _approvalManagerDB.DeleteAccountToApproval(documentTypeID, accountID, corporationID, true, _accountID);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.문서서식)]
        public void ChangeEndApproval(int documentTypeID, int endAccountID)
        {
            _approvalManagerDB.ChangeEndApproval(documentTypeID, endAccountID, true, _accountID);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.문서서식)]
        public void ChangeForceApprovalParalle(int documentTypeID,int pGroupId, int eAccountID, int iForce)
        {
            _approvalManagerDB.ChangeForceApprovalParalle(documentTypeID, pGroupId, eAccountID, iForce, true, _accountID);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.문서서식)]
        public void ChangeDocumentTypeNumber(int documentTypeID, string[] numbers, int numDigit, int separator)
        {
            _approvalManagerDB.ChangeDocumentTypeNumber(documentTypeID, numbers, numDigit, separator, true, _accountID);
        }

        //2022-05-26 : 문서별 보안타입 기본값 설정 기능 추가
        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.문서서식)]
        public void ChangeSecurityType(int documentTypeID, int securityType)
        {
            _approvalManagerDB.ChangeSecurityType(documentTypeID, securityType, true, _accountID);
        }

        //2022-05-26 : 문서별 보안타입 기본값 설정 기능 추가
        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.문서서식)]
        public void ChangeIsFixed(int documentTypeID, bool isFixed)
        {
            _approvalManagerDB.ChangeIsFixed(documentTypeID, isFixed, true, _accountID);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.문서서식)]
        public void ChangeBaseDocumentNumber(string[] baseNumbers, int baseNumDigit, int baseSeparator)
        {
            _approvalManagerDB.ChangeBaseDocumentNumber(baseNumbers, baseNumDigit, baseSeparator, true, _accountID);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.문서서식)]
        public void ChangeSortingDocumentType(int currentID, int newOrderNo)
        {
            _approvalManagerDB.ChangeSortingDocumentType(currentID, newOrderNo, true, _accountID);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.문서서식)]
        public void ChangeIsSign(int documentTypeID, bool isSign)
        {
            _approvalManagerDB.ChangeIsSign(documentTypeID, isSign, true, _accountID);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.문서서식)]
        public void ChangeAppLine(int documentTypeID, int appLine)
        {
            _approvalManagerDB.ChangeAppLine(documentTypeID, appLine, true, _accountID);
        }

        [AjaxOnly]
        public ActionResult ApprovalLineForm1()
        {
            return View();
        }

        [AjaxOnly]
        public ActionResult ApprovalLineForm2()
        {
            return View();
        }

        [AjaxOnly]
        public ActionResult ApprovalLineForm3()
        {
            return View();
        }

        [AjaxOnly]
        public ActionResult ApprovalLineForm()
        {
            return View();
        }
        [AjaxOnly]
        public ActionResult MakeApprovalAccountLine(int documentTypeID, int corporationID, int ealtID)
        {
            ViewBag.MenuAuth = CheckAuth("Index");
            string corName = _Language.Get("사업부");
            var cor = _approvalManagerDB.GetPriorityCorporation();
            if (cor != null)
            {
                corName = cor.ShortName;
            }
            ViewBag.CorName = corName;

            var corporations = _approvalManagerDB.GetApprovalCorporationList("use");
            ViewBag.CorporationLists = corporations;
            if (corporationID == 0)
            {
                corporationID = corporations.Select(m => m.ID).FirstOrDefault();
            }
            ViewBag.CorporationID = corporationID;

            ViewBag.GroupId = ealtID;

            var documentType = _approvalManagerDB.GetApprovalDocumentTypeByCode(documentTypeID);
            return View(documentType);

            //var apas = _approvalManagerDB.GetApprovalParallelAccounts(ealtID).ToList();
            //return View(apas);
            ////return View();
        }
        #endregion
    }
}