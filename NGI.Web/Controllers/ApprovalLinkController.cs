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
    public class ApprovalLinkController : BaseController
    {
        private readonly IApproval _approvalDB;
        private readonly IAccount _accountDB;
        public ApprovalLinkController(IApproval approvalDB, IAccount accountDB)
        {
            _approvalDB = approvalDB;
            _accountDB = accountDB;
        }

        [DynamicAjaxOnly]
        public ActionResult Index(string refno)
        {
            long docID = 0;
            if (!string.IsNullOrEmpty(refno))
            {
                docID = Convert.ToInt64(refno);
            }

            string errorMessage = _Language.Get("페이지를 찾을 수 없거나 문서가 삭제되었습니다");
            var doc = _approvalDB.GetApprovalDocumentByCode(docID);
            if (doc != null)
            {
                if (doc.IsApprovalEnd)
                {
                    return RedirectToAction("ApprovedDocumentView", "ApprovalLink", new { docID = docID });
                }
                else
                {
                    var currentMe = doc.ApprovalLine.Where(m => m.IsCurrent && m.AccountID == _accountID).Any();
                    if (currentMe)
                    {
                        return RedirectToAction("ApprovalDocumentView", "ApprovalLink", new { docID = docID });
                    }
                    else
                    {

                        var chk = doc.ApprovalLine.Where(m => m.AccountID == _accountID && ((!m.IsCurrent && m.ApprovalType == 1) || (!m.IsCurrent && m.IsApproval))).Any();

                        if (chk)
                        {
                            return RedirectToAction("ApprovalDocumentView", "ApprovalLink", new { docID = docID });
                        }
                        else 
                        {
                            var chk2 = doc.ApprovalParalleLine.Where(m => m.AccountID == _accountID && m.IsCurrent && !m.IsApproval).Any();
                            if (chk2)
                            {
                                return RedirectToAction("ApprovalDocumentView", "ApprovalLink", new { docID = docID });
                            }
                            else
                            {
                                return RedirectToAction("ApprovalDocumentView", "ApprovalLink", new { docID = docID });
                                //errorMessage = _Language.Get("본 문서는 반려 또는 회수 된 문서 입니다");
                            }
                        }
                    }
                }
            }

            ViewBag.ErrorMessage = errorMessage;

            return View();
        }

        public ActionResult ApprovalDocumentView(long docID)
        {
            //참조자인 경우 참조처리
            _approvalDB.CheckRefferenceAccount(docID, _accountID);
            var doc = _approvalDB.GetApprovalDocumentByCode(docID);
            string boxType = "refference";

            var currentMe = doc.ApprovalLine.Where(m => m.IsCurrent && m.AccountID == _accountID).Any();
            if(!currentMe)
            {
                currentMe = doc.ApprovalParalleLine.Where(m => m.IsCurrent && m.AccountID == _accountID).Any();
            }

            if (currentMe)
            {
                boxType = "myBox";
            }
            else
            {
                //ing : 작성자 나이고, 두번째 결재자가 커런트이고, 
                if (doc.AccountID == _accountID)
                {
                    var chk = doc.ApprovalLine.Where(m => m.OrderNo == 2 && m.IsCurrent && m.IsApproval == false).Any();
                    if (chk)
                    {
                        boxType = "ing";
                    }
                }
            }

            ViewBag.BoxType = boxType;


            //2022-06-17 : 결재라인에 사용중지된 직원이 있는경우 알림처리
            var checkAccounts = _approvalDB.CheckAccountUseNot(docID);
            ViewBag.CheckAccounts = checkAccounts;

            return View(doc);
        }


        public ActionResult ApprovedDocumentView(long docID)
        {
            //참조자인 경우 참조처리
            _approvalDB.CheckRefferenceAccount(docID, _accountID);
            var doc = _approvalDB.GetApprovalDocumentByCode(docID);
            var alhs = _approvalDB.GetApprovalLineHistoriesByDocumentCode(docID);
            ViewBag.Alhs = alhs;
            return View(doc);
        }

        [AjaxOnly]
        public ActionResult ApprovalComment(long docID)
        {
            var alhs = _approvalDB.GetApprovalLineHistoriesByDocumentCode(docID);
            var apls = _approvalDB.GetApprovalParalleLineByDocumentCode(docID);
            var als = _approvalDB.GetApprovalLinesByDocumentCode(docID);
            var alhs2 = _approvalDB.GetApprovalLineHistoriesByDocumentCode2(docID);

            ViewBag.AppLine = als;
            ViewBag.AppParalleLine = apls;
            ViewBag.AppLineHis = alhs2;
            return View(alhs);
        }

        [AjaxOnly]
        public ActionResult ApprovalAttachmentDoc(long docID)
        {
            var doc = _approvalDB.GetApprovalDocumentByCode(docID);
            var currentAl = doc.ApprovalLine.Where(m => m.IsCurrent).FirstOrDefault();
            bool chkDelegator = false;
            if (currentAl != null)
            {
                if (currentAl.DelegatorID == _accountID)
                {
                    chkDelegator = true;
                }
            }

            string isDelegator = "approval";
            if (chkDelegator || doc.IsApprovalEnd)
            {
                isDelegator = "approved";
            }

            var meChk = false;
            if (doc.AccountID == _accountID)
            {
                meChk = true;
            }
            ViewBag.MeChk = meChk;

            var refDocs = _approvalDB.GetRefferenceDocumentsByParentDocumentCode(docID);
            var docs = _approvalDB.GetApprovalDocumentsByCodes(refDocs.Select(m => m.RefferenceID).ToList());
            ViewBag.Docs = docs;
            ViewBag.CallType = isDelegator;
            List<int> ids2 = new List<int>();
            if (refDocs.Count() > 0)
            {
                ids2 = refDocs.Select(m => m.AccountID).ToList();
            }
            var accounts = _accountDB.GetAccountsByCodes(ids2);
            ViewBag.Accounts = accounts;
            return View(refDocs);
        }

        [AjaxOnly]
        public ActionResult ApprovalAttachmentFile(long docID)
        {
            var doc = _approvalDB.GetApprovalDocumentByCode(docID);
            var currentAl = doc.ApprovalLine.Where(m => m.IsCurrent).FirstOrDefault();
            bool chkDelegator = false;
            if (currentAl != null)
            {
                if (currentAl.DelegatorID == _accountID)
                {
                    chkDelegator = true;
                }
            }

            string isDelegator = "approval";
            if (chkDelegator || doc.IsApprovalEnd)
            {
                isDelegator = "approved";
            }

            var meChk = false;
            if (doc.AccountID == _accountID)
            {
                meChk = true;
            }
            ViewBag.MeChk = meChk;

            var files = _approvalDB.GetApprovalAttachmentsByDocumentCode(docID);
            ViewBag.CallType = isDelegator;
            return View(files);
        }

        [AjaxOnly]
        public ActionResult ApprovalLineView(long docID)
        {
            var applines = _approvalDB.GetApprovalLinesByDocumentCode(docID);
            return View(applines);
        }

        [AjaxOnly]
        public ActionResult ApprovalLineFormat(long docID)
        {
            var doc = _approvalDB.GetApprovalDocumentByCode(docID);
            ViewBag.ApprovalLineType = doc.ApprovalLineType;
            ViewBag.IsSign = doc.IsSign;
            var als = _approvalDB.GetApprovalLinesByDocumentCode(docID);
            var aps = _approvalDB.GetApprovalParalleLineByDocumentCode(docID);
            ViewBag.ApprovalParalleLine = aps;//.ToArray();
            ViewBag.USERID = _accountID;
            return View(als);
        }

        #region 댓글
        [AjaxOnly]
        public ActionResult SharedUIComment(string caller, int id, long longID)
        {
            //게시글의 댓글을 불러와서 보여주고 자신의 글은 수정/삭제 가능 : 댓글은 권한(메뉴/게시판)과 무관하게 개발
            ViewBag.Caller = caller;
            ViewBag.LongID = longID;
            ViewBag.IntID = id;
            return View();
        }

        [AjaxOnly]
        public ActionResult SharedUICommentList(string caller, int id, long longID)
        {
            ViewBag.Caller = caller;
            switch (caller)
            {
                case "Approval"://전자결재 댓글리스트
                    var comments2 = _approvalDB.GetApprovalCommentsByDocumentCode(longID);
                    ViewBag.Comments = comments2;
                    var appParalle2 = _approvalDB.GetApprovalParalleLineByDocumentCode(longID);
                    ViewBag.AppParalle = appParalle2;
                    break;
            }
            return View();
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ControlComment(int id, long longID, string caller, int editIntID, long editLongID, string controlType, string comment)
        {
            if (string.IsNullOrEmpty(comment) && controlType != "delete")
            {
                return JavaScript("alert(" + _Language.Get("댓글의 입력값이 없습니다") + ")");
            }
            DateTime toDay = DateTime.Now;
            switch (caller)
            {
                case "Approval"://전자결재 댓글저장/수정/삭제
                    switch (controlType)
                    {
                        case "add":
                            var als = _approvalDB.GetApprovalLinesByDocumentCode(longID);
                            var al = als.Where(m => m.AccountID == _accountID).OrderByDescending(m => m.ApprovalType).FirstOrDefault();
                            ApprovalComment ac = new ApprovalComment
                            {
                                ApprovalDocumentID = longID,
                                ApprovalLineID = al.ID,
                                Comment = comment,
                                RegDate = toDay
                            };
                            _approvalDB.AddApprovalComment(ac);
                            break;
                        case "edit":
                            var editBC = _approvalDB.GetApprovalCommentByCode(editLongID);
                            editBC.Comment = comment;
                            editBC.RegDate = toDay;
                            _approvalDB.EditApprovalComment(editBC);
                            break;
                        case "delete":
                            _approvalDB.DeleteApprovalComment(editLongID);
                            break;

                    }
                    break;
                case "ApprovalParalle"://전자결재 댓글저장/수정/삭제
                    switch (controlType)
                    {
                        case "add":
                            var als = _approvalDB.GetApprovalParalleLineByDocumentCode(longID);
                            var al = als.Where(m => m.AccountID == _accountID).FirstOrDefault();

                            ApprovalParalleComment ac = new ApprovalParalleComment
                            {
                                ApprovalDocumentID = longID,
                                ApprovalParalleLineID = al.ID,
                                Comment = comment,
                                RegDate = toDay
                            };
                            _approvalDB.AddApprovalParalleComment(ac);
                            break;
                        case "edit":
                            var editBC = _approvalDB.GetApprovalParalleCommentByCode(editLongID);
                            editBC.Comment = comment;
                            editBC.RegDate = toDay;
                            _approvalDB.EditApprovalParalleComment(editBC);
                            break;
                        case "delete":
                            _approvalDB.DeleteApprovalParalleComment(editLongID);
                            break;

                    }
                    break;
            }

            return RedirectToAction("SharedUICommentList", "ApprovalLink", new { caller, id, longID });
        }
        #endregion


        #region D365에서 문서번호를 통해 문서보기만 하는 기능
        [DynamicAjaxOnly]
        public ActionResult DocumentView(string refno) {
            refno = HttpUtility.UrlDecode(refno);
            var doc = _approvalDB.GetApprovalDocumentByDocCode(refno);
            if (doc != null)
            {
                if (doc.IsApprovalEnd)
                {
                    return RedirectToAction("ApprovedDocumentView", "ApprovalLink", new { docID = doc.ID });
                }
            }
            return View();
        }
        #endregion


    }
}