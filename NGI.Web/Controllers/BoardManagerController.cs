using NGI.Common.Enums;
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
    public class BoardManagerController : BaseController
    {
        private readonly IServiceAuth _authDB;
        private readonly IBoardManager _boardDB;
        public BoardManagerController(IServiceAuth authDB, IBoardManager boardDB)
        {
            _authDB = authDB;
            _boardDB = boardDB;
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
            var firstBoardID = _boardDB.GetFirstBoardID();
            ViewBag.FirstBoardID = firstBoardID;
            return View();
        }

        [AjaxOnly]
        public ActionResult BoardList()
        {
            var boards = _boardDB.GetBoardAll();
            return View(boards);
        }

        [AjaxOnly]
        public ActionResult BoardInfomation(int boardID)
        {
            ViewBag.MenuAuth = CheckAuth("Index");
            var board = _boardDB.GetBoardByCode(boardID);
            return View(board);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.게시판관리)]
        public void ChangeSortingBoard(int currentID, int newOrderNo)
        {
            _boardDB.ChangeSortingBoard(currentID, newOrderNo, true, _accountID);
        }
        #region 게시판 CU/분류 CU
        [AjaxOnly]
        public ActionResult CreateBoard()
        {
            Board board = new Board
            {
                BoardType = true,
                OrderNo = 1,
                StateFlag = true
            };
            return View(board);
        }

        [AjaxOnly]
        [ValidateAntiForgeryToken]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.생성, DirectObject = (int)ServiceDirectObject.게시판관리)]
        public ActionResult CreateBoard(Board board)
        {
            if (ModelState.IsValid)
            {
                board.OrderNo = _boardDB.GetBoardMaxOrderNo();
                //게시판 타입 수정불가함 => 이미 게시글이 있는 경우 문제발생
                _boardDB.AddBoard(board, true, _accountID);
                string s = "afterCreateEditBoard('" + board.ID + "');";
                return JavaScript(s);
            }
            return View(board);
        }

        [AjaxOnly]
        public ActionResult EditBoard(int boardID)
        {
            var board = _boardDB.GetBoardByCode(boardID);
            return View(board);
        }

        [AjaxOnly]
        [ValidateAntiForgeryToken]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.게시판관리)]
        public ActionResult EditBoard(Board board)
        {
            if (ModelState.IsValid)
            {
                //갤러리 = 답글 사용못함
                _boardDB.EditBoard(board, true, _accountID);
                string s = "afterCreateEditBoard('" + board.ID + "');";
                return JavaScript(s);
            }
            return View(board);
        }

        [AjaxOnly]
        public ActionResult CreateBoardCategory(int boardID)
        {
            BoardCategory bc = new BoardCategory
            {
                BoardID = boardID,
                OrderNo = 1,
                StateFlag = true
            };
            return View(bc);
        }

        [AjaxOnly]
        [ValidateAntiForgeryToken]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.생성, DirectObject = (int)ServiceDirectObject.게시판관리)]
        public ActionResult CreateBoardCategory(BoardCategory bc)
        {
            if (ModelState.IsValid)
            {
                bc.OrderNo = _boardDB.GetBoardCategoryMaxOrderNo(bc.BoardID);
                _boardDB.AddBoardCategory(bc, true, _accountID);
                string s = "afterCreateEditBoardCategory('" + bc.ID + "');";
                return JavaScript(s);
            }
            return View(bc);
        }

        [AjaxOnly]
        public ActionResult EditBoardCategory(int boardCategoryID)
        {
            var bc = _boardDB.GetBoardCategoryByCode(boardCategoryID);
            return View(bc);
        }

        [AjaxOnly]
        [ValidateAntiForgeryToken]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.게시판관리)]
        public ActionResult EditBoardCategory(BoardCategory bc)
        {
            if (ModelState.IsValid)
            {
                //사용안함 처리시 하위글 체크하고, 있으면 변경불가 알림
                var chk = _boardDB.EditBoardCategory(bc, true, _accountID);
                string s = "afterCreateEditBoardCategory('" + bc.ID + "');";
                if (!chk)
                {
                    s = "afterCreateEditBoardCategory('" + 0 + "');";
                }
                return JavaScript(s);
            }
            return View(bc);
        }
        #endregion

        #region 게시판 권한/옵션 유저뷰들
        [AjaxOnly]
        public ActionResult BoardInformationUseAccountView(int boardID)
        {
            ViewBag.MenuAuth = CheckAuth("Index");
            var boardAccounts = _boardDB.GetBoardAccountsByBoardCode(boardID);
            return View(boardAccounts);
        }

        [AjaxOnly]
        public ActionResult BoardInformationBoardManagerView(int boardID)
        {
            var borardManagers = _boardDB.GetBoardManagersByBoardCode(boardID);
            return View(borardManagers);
        }

        [AjaxOnly]
        public ActionResult BoardInformationBoardCategoryView(int boardID)
        {
            bool useCategory = _boardDB.GetBoardOptionByBoardCode(boardID).UseCategory;
            ViewBag.UseCategory = useCategory;
            var boradCategories = _boardDB.GetBoardCategoriesByBoardCode(boardID);
            return View(boradCategories);
        }

        [AjaxOnly]
        public ActionResult BoardInformationUseReadingListView(int boardID)
        {
            var bvas = _boardDB.GetBoardViewAccountsByBoardCode(boardID);
            return View(bvas);
        }
        #endregion

        #region 게시판 권한/옵션 변경처리
        //게시판 첨부파일
        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.게시판관리)]
        public string ChangeCapacityLimit(int boardID, int capacityLimit)
        {
            string result;
            try
            {
                _boardDB.ChangeCapacityLimit(boardID, capacityLimit, true, _accountID);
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
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.게시판관리)]
        public string ChangeUseAttachment(int boardID, bool useAttachments)
        {
            string result;
            try
            {
                _boardDB.ChangeUseAttachment(boardID, useAttachments, true, _accountID);
                result = "success";
            }
            catch
            {
                result = "fail";
            }
            return result;
        }
        //게시판 댓글
        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.게시판관리)]
        public string ChangeUseComment(int boardID, bool useComment)
        {
            string result;
            try
            {
                _boardDB.ChangeUseComment(boardID, useComment, true, _accountID);
                result = "success";
            }
            catch
            {
                result = "fail";
            }
            return result;
        }
        //게시판 답글
        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.게시판관리)]
        public string ChangeUseReply(int boardID, bool useReply)
        {
            string result;
            try
            {
                _boardDB.ChangeUseReply(boardID, useReply, true, _accountID);
                result = "success";
            }
            catch
            {
                result = "fail";
            }
            return result;
        }
        //게시글 열람리스트 표현여부 및 일부직원에 표현
        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.게시판관리)]
        public void ChangeBoardViewAccounts(int boardID, int[] idKey)
        {
            _boardDB.ChangeBoardViewAccounts(boardID, idKey, true, _accountID);
        }
        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.게시판관리)]
        public void ChangeUseReadingListViewAccountType(int boardID, bool useChk)
        {
            _boardDB.ChangeUseReadingListViewAccountType(boardID, useChk, true, _accountID);
        }
        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.게시판관리)]
        public void DeleteBoardViewAccount(int boardViewAccountID)
        {
            _boardDB.DeleteBoardViewAccount(boardViewAccountID, true, _accountID);
        }
        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.게시판관리)]
        public void UseReadingList(int boardID, bool useChk)
        {
            _boardDB.UseReadingList(boardID, useChk, true, _accountID);
        }

        //게시판 분류글 사용/옵션 처리
        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.게시판관리)]
        public void ChangeSortingBoardCategory(int boardID, int currentID, int newOrderNo)
        {
            _boardDB.ChangeSortingBoardCategory(boardID, currentID, newOrderNo, true, _accountID);
        }


        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.게시판관리)]
        public string DeleteCategory(int boardCategoryID)
        {
            string result = "fail";
            bool chk = _boardDB.DeleteCategory(boardCategoryID, true, _accountID);
            if (chk)
            {
                result = "success";
            }
            return result;
        }
        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.게시판관리)]
        public void UseBoardCategory(int boardID, bool useChk)
        {
            _boardDB.UseBoardCategory(boardID, useChk, true, _accountID);
        }


        //게시판 관리자 사용/권한
        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.게시판관리)]
        public void DeleteManager(int boardManagerID)
        {
            _boardDB.DeleteManager(boardManagerID, true, _accountID);
        }
        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.게시판관리)]
        public void ChangeBoardManagers(int boardID, int[] idKey)
        {
            _boardDB.ChangeBoardManagers(boardID, idKey, true, _accountID);
        }
        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.게시판관리)]
        public void ChangeManagerAuth(int boardID, bool[] idKey)
        {
            _boardDB.ChangeManagerAuth(boardID, idKey, true, _accountID);
        }
        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.게시판관리)]
        public void UseBoardManagerAuth(int boardID, bool useChk)
        {
            _boardDB.UseBoardManagerAuth(boardID, useChk, true, _accountID);
        }


        //게시판 사용자 권한/옵션
        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.게시판관리)]
        public void ChangeAccountAuth(int boardID, bool allChk)
        {
            _boardDB.ChangeAccountAuth(boardID, allChk, true, _accountID);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.게시판관리)]
        public void ChangeAllAccountAuth(int boardID, bool[] idKey)
        {
            _boardDB.ChangeAllAccountAuth(boardID, idKey, true, _accountID);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.게시판관리)]
        public void ChangeBoardUseAccounts(int boardID, int[] idKey)
        {
            _boardDB.ChangeBoardUseAccounts(boardID, idKey, true, _accountID);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.게시판관리)]
        public void DeleteUserAccount(int boardAccountID)
        {
            _boardDB.DeleteUserAccount(boardAccountID, true, _accountID);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.게시판관리)]
        public void ChangeAccountEachAuth(int boardAccountID, bool[] idKey)
        {
            _boardDB.ChangeAccountEachAuth(boardAccountID, idKey, true, _accountID);
        }
        #endregion


    }
}