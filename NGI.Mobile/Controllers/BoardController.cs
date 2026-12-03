using NGI.Common.Resources;
using NGI.Core.WebInterfaces;
using NGI.Mobile.Filters;
using PagedList;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.Mvc;

namespace NGI.Mobile.Controllers
{
    [LoginCheck]
    public class BoardController : BaseController
    {
        private readonly IServiceAuth _authDB;
        private readonly IBoard _boardDB;
        private readonly IBoardManager _boardManagerDB;
        public BoardController(IServiceAuth authDB, IBoard boardDB, IBoardManager boardManagerDB)
        {
            _authDB = authDB;
            _boardDB = boardDB;
            _boardManagerDB = boardManagerDB;
        }

        private List<bool> CheckAuth(string viewName)
        {
            string controllerName = ControllerContext.RouteData.Values["controller"].ToString();
            string actionName = viewName;
            var menuAuth = _authDB.GetAuthsOfMenu(controllerName, actionName, _accountID);
            return menuAuth;
        }

        public ActionResult Index()
        {
            var firstBoardID = _boardDB.GetFirstBoardIDInUse(_accountID);
            ViewBag.FirstBoardID = firstBoardID;
            return View();
        }

        [AjaxOnly]
        public ActionResult BoardCategorySelect(int boardID) {
            //옵션 호출
            var board = _boardManagerDB.GetBoardByCode(boardID);
            //ViewBag.Board = board;
            var option = board.BoardOption.FirstOrDefault();

            ViewBag.BoardCategoryLists = null;
            if (option.UseCategory)
            {
                //분류(카테고리)사용일때 카테고리 리스트 얻기
                var boardCategories = _boardManagerDB.GetBoardCategoriesUseByBoardCode(boardID);
                SelectListItem selListItem = new SelectListItem() { Value = "0", Text = _Language.Get("전체") + "[" + boardCategories.Sum(m => m.BoardPostCategory.Count()) + "]" };
                List<SelectListItem> newList = new List<SelectListItem>
                {
                    selListItem
                };
                var boardCategoryLists = from bc in boardCategories
                                         select new SelectListItem
                                         {
                                             Value = bc.ID.ToString(),
                                             Text = bc.BoardCategoryName + " [" + boardCategories.Where(m => m.ID == bc.ID).Sum(m => m.BoardPostCategory.Count()) + "]"
                                         };
                newList.AddRange(boardCategoryLists);
                ViewBag.BoardCategoryLists = newList;
            }
            return View();
        }

        [AjaxOnly]
        public ActionResult SubMenu()
        {
            var boards = _boardDB.GetBoardsInUse(_accountID);

            return View(boards);
        }

        [AjaxOnly]
        public ActionResult BoardTypeList(int? page, int? pageCount, int boardID, int boardCategoryID, int boardWaitingPost, string startDateStr, string endDateStr, string searchStr, string sorting)
        {
            var board = _boardManagerDB.GetBoardByCode(boardID);
            ViewBag.BoardType = true;
            if (board != null)
            {
                ViewBag.BoardType = board.BoardType;
            }
            ViewBag.page = page;
            ViewBag.PageCount = pageCount;
            ViewBag.BoardID = boardID;
            ViewBag.BoardCategoryID = boardCategoryID;
            ViewBag.BoardWaitingPost = boardWaitingPost;
            ViewBag.StartDateStr = startDateStr;
            ViewBag.EndDateStr = endDateStr;
            ViewBag.SearchStr = searchStr;
            ViewBag.Sorting = sorting;
            return View();
        }

        [AjaxOnly]
        public ActionResult GallaryList(int? page, int? pageCount, int boardID, int boardCategoryID, int boardWaitingPost, string startDateStr, string endDateStr, string searchStr, string sorting)
        {
            if (page == null || page == 0) { page = 1; }
            ViewBag.page = page;
            if (pageCount == null)
            {
                pageCount = 10;
            }
            ViewBag.PageCount = pageCount;
            ViewBag.BoardID = boardID;
            ViewBag.BoardCategoryID = boardCategoryID;
            ViewBag.BoardWaitingPost = boardWaitingPost;

            ViewBag.MenuAuth = CheckAuth("Index");
            //0. 메뉴에 대한권한 And 게시판에 대한 권한 이어야 true
            //1. 게시판에 대한 권한 얻기 : 메니져인지 아닌지 메니져의 권한 create,update,delte 확인, 메니져가 아니면 전체직원의 권한 또는 일부직원만의 권한 얻기
            List<bool> boardAuths = _boardDB.GetMyAuthsOfBoard(boardID, _accountID);
            ViewBag.BoardAuths = boardAuths;

            var toDay = DateTime.Now;
            var endDay = Convert.ToDateTime(toDay.AddDays(1).ToShortDateString());
            var startDay = Convert.ToDateTime(toDay.AddMonths(-1).ToShortDateString());

            if (!string.IsNullOrEmpty(startDateStr))
            {
                startDay = Convert.ToDateTime(startDateStr);
            }
            ViewBag.StartDateStr = startDateStr;
            if (!string.IsNullOrEmpty(endDateStr))
            {
                endDay = Convert.ToDateTime(endDateStr).AddDays(1);
            }
            ViewBag.EndDateStr = endDateStr;

            //공지글(최상위글)은 갤러리리스트에서 호출하지 않음
            //var topPosts = _boardDB.GetBoardTopPostsByBoardCode(boardID);
            //ViewBag.topPosts = topPosts;

            //옵션 호출
            var board = _boardManagerDB.GetBoardByCode(boardID);
            ViewBag.Board = board;
            var option = board.BoardOption.FirstOrDefault();

            var boardPosts = _boardDB.GetBoardPostsByBoardCode(boardID);
            boardPosts = boardPosts.OrderByDescending(m => m.ID);

            //카테고리구분 사용 및 카테고리 값이 존재할때
            if (boardCategoryID != 0 && option.UseCategory)
            {
                boardPosts = boardPosts.Where(m => m.BoardPostCategory.Where(p => p.BoardCategoryID == boardCategoryID).Any());
            }

            boardPosts = boardPosts.Where(m => m.RegDate < endDay && m.RegDate > startDay);

            //일반게시글요청:0 인지 승인대기글:1 요청인지
            //본인이 관리자인지 확인
            var chkManager = _boardDB.CheckManagerOfBoard(boardID, _accountID);
            ViewBag.IsManager = chkManager;
            if (boardWaitingPost == 0)
            {//일반게시글 리스트 요청아닌 경우
                boardPosts = boardPosts.Where(m => m.ViewApproval && m.TreeLevel == 0);
            }
            else
            {
                //승인대기글 리스트 요청인 경우
                if (chkManager)
                {
                    boardPosts = boardPosts.Where(m => !m.ViewApproval);
                }
                else
                {
                    boardPosts = boardPosts.Where(m => !m.ViewApproval && m.AccountID == _accountID);
                }
            }

            if (!string.IsNullOrEmpty(searchStr))
            {
                boardPosts = boardPosts.Where(m => m.Title.Contains(searchStr) || m.Account.AccountName.Contains(searchStr));
            }
            ViewBag.SearchStr = searchStr;

            if (!string.IsNullOrEmpty(sorting))
            {
                switch (sorting)
                {
                    case "title":
                        boardPosts = boardPosts.OrderBy(m => m.Title);
                        break;
                    case "title_desc":
                        boardPosts = boardPosts.OrderByDescending(m => m.Title);
                        break;
                    case "name":
                        boardPosts = boardPosts.OrderBy(m => m.Account.AccountName);
                        break;
                    case "name_desc":
                        boardPosts = boardPosts.OrderByDescending(m => m.Account.AccountName);
                        break;
                    case "category":
                        boardPosts = boardPosts.OrderBy(m => m.BoardPostCategory.FirstOrDefault().BoardCategory.BoardCategoryName);
                        break;
                    case "category_desc":
                        boardPosts = boardPosts.OrderByDescending(m => m.BoardPostCategory.FirstOrDefault().BoardCategory.BoardCategoryName);
                        break;
                    case "regDate":
                        boardPosts = boardPosts.OrderBy(m => m.RegDate);
                        break;
                    case "regDate_desc":
                        boardPosts = boardPosts.OrderByDescending(m => m.RegDate);
                        break;
                    case "views":
                        boardPosts = boardPosts.OrderBy(m => m.BoardPostAccount.Count());
                        break;
                    case "views_desc":
                        boardPosts = boardPosts.OrderByDescending(m => m.BoardPostAccount.Count());
                        break;
                    default:
                        boardPosts = boardPosts.OrderByDescending(m => m.ID);
                        break;
                }
            }
            ViewBag.Sorting = sorting;

            ViewBag.BoardCategoryLists = null;
            if (option.UseCategory)
            {
                //분류(카테고리)사용일때 카테고리 리스트 얻기
                var boardCategories = _boardManagerDB.GetBoardCategoriesUseByBoardCode(boardID);
                SelectListItem selListItem = new SelectListItem() { Value = "0", Text = _Language.Get("전체") + "[" + boardCategories.Sum(m => m.BoardPostCategory.Count()) + "]" };
                List<SelectListItem> newList = new List<SelectListItem>
                {
                    selListItem
                };
                var boardCategoryLists = from bc in boardCategories
                                         select new SelectListItem
                                         {
                                             Value = bc.ID.ToString(),
                                             Text = bc.BoardCategoryName + " [" + boardCategories.Where(m => m.ID == bc.ID).Sum(m => m.BoardPostCategory.Count()) + "]",
                                             Selected = bc.ID == boardCategoryID ? true : false
                                         };
                newList.AddRange(boardCategoryLists);
                ViewBag.BoardCategoryLists = newList;
            }

            int totalCount = boardPosts.Count();
            ViewBag.totalCount = totalCount;
            int pageSize = (pageCount ?? 10); // (pageCount ?? 10);
            int pageNumber = (page ?? 1);
            int maxPage = (totalCount / pageSize) + (totalCount % pageSize > 0 ? 1 : 0);
            ViewBag.MaxPage = maxPage;

            return View(boardPosts.ToPagedList(pageNumber, pageSize));
        }
        [AjaxOnly]
        public ActionResult PostList(int? page, int boardID, int boardCategoryID, int boardWaitingPost, string startDateStr, string endDateStr, string searchStr, string sorting)
        {
            if (page == null || page == 0) { page = 1; }
            ViewBag.page = page;
            
            ViewBag.BoardID = boardID;
            ViewBag.BoardCategoryID = boardCategoryID;
            ViewBag.BoardWaitingPost = boardWaitingPost;

            ViewBag.MenuAuth = CheckAuth("Index");
            //0. 메뉴에 대한권한 And 게시판에 대한 권한 이어야 true
            //1. 게시판에 대한 권한 얻기 : 메니져인지 아닌지 메니져의 권한 create,update,delte 확인, 메니져가 아니면 전체직원의 권한 또는 일부직원만의 권한 얻기
            List<bool> boardAuths = _boardDB.GetMyAuthsOfBoard(boardID, _accountID);
            ViewBag.BoardAuths = boardAuths;

            var toDay = DateTime.Now;
            var endDay = Convert.ToDateTime(toDay.AddDays(1).ToShortDateString());
            var startDay = Convert.ToDateTime(toDay.AddMonths(-1).ToShortDateString());

            if (!string.IsNullOrEmpty(startDateStr))
            {
                startDay = Convert.ToDateTime(startDateStr);
            }
            ViewBag.StartDateStr = startDateStr;
            if (!string.IsNullOrEmpty(endDateStr))
            {
                endDay = Convert.ToDateTime(endDateStr).AddDays(1);
            }
            ViewBag.EndDateStr = endDateStr;

            //공지글(최상위글)은 따로 호출
            var topPosts = _boardDB.GetBoardTopPostsByBoardCode(boardID);
            ViewBag.topPosts = topPosts;

            //옵션 호출
            var board = _boardManagerDB.GetBoardByCode(boardID);
            ViewBag.Board = board;
            var option = board.BoardOption.FirstOrDefault();

            var boardPosts = _boardDB.GetBoardPostsByBoardCode(boardID);
            boardPosts = boardPosts.OrderByDescending(m => m.ID);

            //카테고리구분 사용 및 카테고리 값이 존재할때
            if (boardCategoryID != 0 && option.UseCategory)
            {
                boardPosts = boardPosts.Where(m => m.BoardPostCategory.Where(p => p.BoardCategoryID == boardCategoryID).Any());
            }

            boardPosts = boardPosts.Where(m => m.RegDate < endDay && m.RegDate > startDay);

            //일반게시글요청:0 인지 승인대기글:1 요청인지
            //본인이 관리자인지 확인
            if (boardWaitingPost == 0)
            {
                //승인대기글 리스트 요청아닌 경우
                boardPosts = boardPosts.Where(m => m.ViewApproval && m.TreeLevel == 0);
            }
            else
            {
                //승인대기글 리스트 요청인 경우, 메니져이면 승인요청온 모든글, 아니면 자신이 요청한 글들 표현
                var chkManager = _boardDB.CheckManagerOfBoard(boardID, _accountID);
                if (chkManager)
                {
                    boardPosts = boardPosts.Where(m => !m.ViewApproval);
                }
                else
                {
                    boardPosts = boardPosts.Where(m => !m.ViewApproval && m.AccountID == _accountID);
                }
            }

            if (!string.IsNullOrEmpty(searchStr))
            {
                boardPosts = boardPosts.Where(m => m.Title.Contains(searchStr) || m.PostContent.Contains(searchStr) || m.Account.AccountName.Contains(searchStr));
            }
            ViewBag.SearchStr = searchStr;

            if (!string.IsNullOrEmpty(sorting))
            {
                switch (sorting)
                {
                    case "title":
                        boardPosts = boardPosts.OrderBy(m => m.Title);
                        break;
                    case "title_desc":
                        boardPosts = boardPosts.OrderByDescending(m => m.Title);
                        break;
                    case "name":
                        boardPosts = boardPosts.OrderBy(m => m.Account.AccountName);
                        break;
                    case "name_desc":
                        boardPosts = boardPosts.OrderByDescending(m => m.Account.AccountName);
                        break;
                    case "category":
                        boardPosts = boardPosts.OrderBy(m => m.BoardPostCategory.FirstOrDefault().BoardCategory.BoardCategoryName);
                        break;
                    case "category_desc":
                        boardPosts = boardPosts.OrderByDescending(m => m.BoardPostCategory.FirstOrDefault().BoardCategory.BoardCategoryName);
                        break;
                    case "regDate":
                        boardPosts = boardPosts.OrderBy(m => m.RegDate);
                        break;
                    case "regDate_desc":
                        boardPosts = boardPosts.OrderByDescending(m => m.RegDate);
                        break;
                    case "views":
                        boardPosts = boardPosts.OrderBy(m => m.BoardPostAccount.Count());
                        break;
                    case "views_desc":
                        boardPosts = boardPosts.OrderByDescending(m => m.BoardPostAccount.Count());
                        break;
                    default:
                        boardPosts = boardPosts.OrderByDescending(m => m.ID);
                        break;
                }
            }
            ViewBag.Sorting = sorting;

            int totalCount = boardPosts.Count();
            ViewBag.totalCount = totalCount;
            int pageSize = 7; // (pageCount ?? 10);
            int pageNumber = (page ?? 1);
            int maxPage = (totalCount / pageSize) + (totalCount % pageSize > 0 ? 1 : 0);
            ViewBag.MaxPage = maxPage;

            int start = ((int)page - 1) * pageSize;
            var boardList = boardPosts.Skip(start).Take(pageSize).ToList();

            return View(boardList);
        }


        #region 게시글 뷰 : 일반/갤러리
        [AjaxOnly]
        public ActionResult PostView(long boardPostID, string searchingStr)
        {
            ViewBag.SearchingStr = searchingStr;//내용검색 표시에 필요

            //게시글 리딩 저장처리
            _boardDB.SetBoardPostAccount(boardPostID, _accountID, false);
            var post = _boardDB.GetBoardPostByCode(boardPostID);

            //이전글/다음글 얻기
            List<long> previousNext = _boardDB.GetPreviousNextBoardPost(post.BoardID, post.ID);
            ViewBag.PreviousNext = previousNext;
            //옵션 호출
            var option = _boardManagerDB.GetBoardOptionByBoardCode(post.BoardID);
            ViewBag.Option = option;

            var chkManger = _boardDB.CheckManagerOfBoard(post.BoardID, _accountID);
            ViewBag.ChkManager = chkManger;

            ViewBag.ChkViewReadingList = false;
            //관리자더라도 게시글열람리스트는 기본적으로 볼수 없음 => 볼려면 관리자를 게시판관리에서 BoardViewAccount에 추가해야함
            if (option.UseReading)
            {
                if (option.ViewAll)
                {
                    ViewBag.ChkViewReadingList = true;
                }
                else
                {
                    ViewBag.ChkViewReadingList = _boardDB.CheckBoardViewAccountAuth(post.BoardID, _accountID);
                }
            }

            ViewBag.MenuAuth = CheckAuth("Index");
            //1. 메뉴에 대한권한 And 게시판에 대한 권한 이어야 true
            //2. 게시글에 대한 권한 얻기 : 메니져인지, 내글인지, 전체직원사용의 create,update,delte 권한 또는 일부사용자의 create,update,delte 권한 확인
            List<bool> boardAuths = _boardDB.GetMyAuthsOfBoardPost(post.BoardID, boardPostID, _accountID);
            ViewBag.BoardAuths = boardAuths;

            return View(post);
        }

        [AjaxOnly]
        public ActionResult PostChildList(long parentPostID, bool UseCategory, bool UseAttachments, bool UseComment, string ParentCategoryName, string SearchingStr)
        {
            ViewBag.UseCategory = UseCategory;
            ViewBag.UseAttachments = UseAttachments;
            ViewBag.UseComment = UseComment;
            ViewBag.ParentCategoryName = ParentCategoryName;
            ViewBag.SearchingStr = SearchingStr;
            var posts = _boardDB.GetChildBoardPostsByParentCode(parentPostID);
            return View(posts);
        }
        #endregion

        #region 게시글 삭제
        [AjaxOnly]
        [HttpPost]
        public string DeleteBoardPost(long boardPostID)
        {
            string result = "fail";
            try
            {
                var post = _boardDB.GetBoardPostByCode(boardPostID);
                string folderPath = Server.MapPath("~/UploadResource/Board/Board_" + post.BoardID + "/Post_" + post.ID);
                bool existFolder = Directory.Exists(folderPath);
                if (existFolder)
                {
                    Directory.Delete(folderPath, true);
                }

                var childs = _boardDB.GetChildPostByParent(post.DirectLine);
                foreach (var child in childs)
                {
                    folderPath = Server.MapPath("~/UploadResource/Board/Board_" + post.BoardID + "/Post_" + child.ID);
                    existFolder = Directory.Exists(folderPath);
                    if (existFolder)
                    {
                        Directory.Delete(folderPath, true);
                    }
                }

                _boardDB.DeleteBoardPost(boardPostID, true, _accountID);
                result = "success";
            }
            catch
            {
                result = "fail";
            }
            return result;
        }
        #endregion

    }
}