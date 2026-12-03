using NGI.Common.Resources;
using NGI.Core.Models;
using NGI.Core.WebInterfaces;
using NGI.Mobile.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NGI.Mobile.Controllers
{
    [LoginCheck]
    public class SharedUIController : BaseController
    {
        private readonly IAccount _accountDB;
        private readonly IAddressBook _addressBookDB;
        private readonly IBoard _boardDB;
        private readonly ISurveyManager _surveyManagerDB;
        private readonly IMessage _messageDB;
        private readonly IServiceAuth _authDB;
        private readonly IShareFile _shareDB;
        private readonly IWebMail _mailDB;
        private readonly IProject _projectDB;
        private readonly IApprovalManager _approvalManagerDB;
        private readonly IApproval _approvalDB;
        public SharedUIController(IAccount accountDB, IAddressBook addressBookDB, IBoard boardDB, ISurveyManager surveyManagerDB, IMessage messageDB, IServiceAuth authDB, IShareFile shareDB, IWebMail mailDB, IProject projectDB, IApprovalManager approvalManagerDB, IApproval approvalDB)
        {
            _accountDB = accountDB;
            _addressBookDB = addressBookDB;
            _boardDB = boardDB;
            _surveyManagerDB = surveyManagerDB;
            _messageDB = messageDB;
            _authDB = authDB;
            _shareDB = shareDB;
            _mailDB = mailDB;
            _projectDB = projectDB;
            _approvalManagerDB = approvalManagerDB;
            _approvalDB = approvalDB;
        }

        #region 첨부된 파일뷰
        [AjaxOnly]
        public ActionResult SharedUIAttachment(string caller, int id, long longID)
        {
            ViewBag.Caller = caller;
            switch (caller)
            {
                case "Board"://일반게시글 뷰
                    var files = _boardDB.GetBoardAttachmentsByPostCode(longID);
                    ViewBag.Files = files;
                    ViewBag.LongID = longID;
                    break;
                case "Survey"://설문조사
                    var surveyFiles = _surveyManagerDB.GetSurveyAttachmentsBySurveyCode(id);
                    ViewBag.Files = surveyFiles;
                    ViewBag.LongID = id;
                    break;
            }
            return View();
        }
        #endregion


        #region 댓글
        [AjaxOnly]
        public ActionResult SharedUIComment(string caller, int id, long longID)
        {
            //게시글의 댓글을 불러와서 보여주고 자신의 글은 수정/삭제 가능 : 댓글은 권한(메뉴/게시판)과 무관하게 개발
            bool isApprovalEnd = false;
            bool isRef = false;
            if (caller == "Approval")
            {
                var doc = _approvalDB.GetApprovalDocumentByCode(longID);
                if (doc.IsApprovalEnd)
                {
                    isApprovalEnd = true;
                }
                isRef = doc.ApprovalLine.Where(m => m.AccountID == _accountID && m.ApprovalType == 1).Any();
            }
            ViewBag.IsApprovalEnd = isApprovalEnd;
            ViewBag.IsRef = isRef;
            ViewBag.Caller = caller;
            ViewBag.LongID = longID;
            ViewBag.IntID = id;
            return View();
        }

        [AjaxOnly]
        public ActionResult SharedUICommentList(string caller, int id, long longID)
        {
            bool isApprovalEnd = false;
            if (caller == "Approval")
            {
                var doc = _approvalDB.GetApprovalDocumentByCode(longID);
                if (doc.IsApprovalEnd)
                {
                    isApprovalEnd = true;
                }
            }
            ViewBag.IsApprovalEnd = isApprovalEnd;

            ViewBag.Caller = caller;
            switch (caller)
            {
                case "Board"://게시판 댓글리스트
                    var comments = _boardDB.GetBoardCommentsByPostCode(longID);
                    ViewBag.Comments = comments;
                    break;
                case "Approval"://전자결재 댓글리스트
                    var comments2 = _approvalDB.GetApprovalCommentsByDocumentCode(longID);
                    ViewBag.Comments = comments2;
                    var appParalle2 = _approvalDB.GetApprovalParalleLineByDocumentCode(longID);
                    ViewBag.AppParalle = appParalle2;
                    break;
                case "ApprovalParalle"://전자결재 댓글리스트
                    var comments3 = _approvalDB.GetApprovalCommentsByDocumentCode(longID).OrderBy(m => m.RegDate).ToList();
                    ViewBag.Comments = comments3;
                    var appParalle = _approvalDB.GetApprovalParalleLineByDocumentCode(longID);
                    ViewBag.AppParalle = appParalle;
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
                case "Board"://게시판 댓글저장/수정/삭제
                    switch (controlType)
                    {
                        case "add":
                            BoardComment bc = new BoardComment
                            {
                                BoardPostID = longID,
                                AccountID = _accountID,
                                Comment = comment,
                                RegDate = toDay
                            };
                            _boardDB.AddBoardComment(bc, false, _accountID);
                            break;
                        case "edit":
                            var editBC = _boardDB.GetBoardCommentByCode(editLongID);
                            editBC.Comment = comment;
                            editBC.RegDate = toDay;
                            _boardDB.EditBoardComment(editBC, false, _accountID);
                            break;
                        case "delete":
                            _boardDB.DeleteBoardComment(editLongID, false, _accountID);
                            break;

                    }
                    break;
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

            return RedirectToAction("SharedUICommentList", "SharedUI", new { caller, id, longID });
        }
        #endregion


        #region 읽은사람
        [AjaxOnly]
        public ActionResult SharedUIReadingAccountList(string caller, int id, long longID)
        {
            ViewBag.Caller = caller;
            switch (caller)
            {
                case "Board"://게시글을 읽은 직원들
                    var readingAccounts = _boardDB.GetBoardPostsByPostCode(longID);
                    ViewBag.ReadingAccounts = readingAccounts;
                    ViewBag.LongID = longID;
                    break;
            }
            return View();
        }
        #endregion

        #region 파일다운로드
        [HttpPost]
        public FileResult Download(string caller, int id, long longID)
        {
            string filePath = "";
            string fileName = "";
            switch (caller)
            {
                case "Board":
                    var file = _boardDB.GetBoardAttachmentByCode(longID);
                    filePath = file.FilePath;
                    fileName = file.FileName;
                    break;
                case "Survey":
                    var surveyFile = _surveyManagerDB.GetSurveyAttachmentByCode(id);
                    filePath = surveyFile.FilePath;
                    fileName = surveyFile.FileName;
                    break;
                case "Message":
                    var messageFile = _messageDB.GetMessageAttachmentByCode(longID);
                    filePath = messageFile.FilePath;
                    fileName = messageFile.FileName;
                    break;
                case "WebMail":
                    var mailFile = _mailDB.GetWebMailAttachmentByCode(longID);
                    filePath = mailFile.FilePath;
                    fileName = mailFile.FileName;
                    break;
            }

            var tempOutPutPath = Server.MapPath(Url.Content(filePath));
            bool existFile = System.IO.File.Exists(tempOutPutPath);
            if (existFile)
            {
                byte[] finalResult = System.IO.File.ReadAllBytes(tempOutPutPath);

                if (finalResult == null || !finalResult.Any())
                    throw new Exception(String.Format("No Files found with Image"));

                return File(finalResult, "application/plain", fileName);
            }
            else {
                throw new Exception(String.Format("No Files found with Image"));
            }
        }
        #endregion

        #region 이미지/동영상/전자결재문서 뷰어
        [AjaxOnly]
        public ActionResult SharedUIViewer(string caller, int id, long longID)
        {
            //단일건으로 이미지, 동영상, 전자결재문서를 보는 뷰어
            ViewBag.Caller = caller;
            switch (caller)
            {
                case "projectFile":
                    var file = _projectDB.GetProjectAttachmentByCode(id);
                    ViewBag.File = file;
                    break;
                case "projectContent":
                    var content = _projectDB.GetProjectContentByCode(id);
                    ViewBag.Content = content;
                    break;
                case "approvalManager":
                    var documentType = _approvalManagerDB.GetApprovalDocumentTypeByCode(id);
                    ViewBag.Content = documentType;
                    break;
                case "approvalAttachment":
                    var file2 = _approvalDB.GetApprovalAttachmentByCode(longID);
                    ViewBag.File = file2;
                    break;
                case "board":
                    var boardContent = _boardDB.GetBoardPostByCode(longID);
                    ViewBag.Content = boardContent;
                    break;
                case "message":
                    var messageContent = _messageDB.GetMessageByCode(longID);
                    ViewBag.Content = messageContent;
                    break;
            }
            return View();
        }
        #endregion

    }
}