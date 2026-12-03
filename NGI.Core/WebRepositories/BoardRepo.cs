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
    public class BoardRepo : IBoard
    {
        protected GroupwareEntities _db;
        public BoardRepo(GroupwareEntities db)
        {
            _db = db;
        }
        public int GetFirstBoardIDInUse(int accountID)
        {
            int boardID = 0;
            boardID = _db.Board.Where(m => m.StateFlag && (m.BoardManager.Where(p => p.AccountID == accountID).Any() || m.BoardOption.Where(v => v.AllUse).Any() || m.BoardAccount.Where(a => a.AccountID == accountID).Any())).OrderBy(m => m.OrderNo).Select(m => m.ID).FirstOrDefault();
            return boardID;
        }

        public List<Board> GetBoardsInUse(int accountID)
        {
            var boards = _db.Board.Where(m => m.StateFlag && (m.BoardManager.Where(p => p.AccountID == accountID).Any() || m.BoardOption.Where(v => v.AllUse).Any() || m.BoardAccount.Where(a => a.AccountID == accountID).Any())).OrderBy(m => m.OrderNo).ToList();
            return boards;
        }

        public IQueryable<BoardPost> GetBoardPostsByBoardCode(int boardID)
        {
            var posts = _db.BoardPost.Where(m => m.BoardID == boardID && m.SaveTemporary == false && m.TopLocation == false).AsQueryable();
            return posts;
        }

        public List<BoardPost> GetBoardTopPostsByBoardCode(int boardID)
        {
            var topPosts = _db.BoardPost.Where(m => m.BoardID == boardID && m.TreeLevel == 0 && m.SaveTemporary == false && m.TopLocation == true).OrderByDescending(m => m.ID).ToList();
            return topPosts;
        }

        public bool CheckManagerOfBoard(int boardID, int accountID)
        {
            bool chk = false;
            chk = _db.BoardManager.Where(m => m.BoardID == boardID && m.AccountID == accountID).Any();
            return chk;
        }

        public List<BoardPost> GetChildBoardPostsByParentCode(long parentPostID)
        {
            var posts = _db.BoardPost.Where(m => m.ParentID == parentPostID && m.ViewApproval).OrderByDescending(m => m.ID).ToList();
            return posts;
        }

        public void SetBoardPostAccount(long boardPostID, int accountID, bool saveAudit)
        {
            var chk = _db.BoardPostAccount.Where(m => m.BoardPostID == boardPostID && m.AccountID == accountID).Any();
            if (!chk)
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = accountID;
                BoardPostAccount bpa = new BoardPostAccount
                {
                    BoardPostID = boardPostID,
                    AccountID = accountID,
                    ReadDate = DateTime.Now
                };
                _db.BoardPostAccount.Add(bpa);
                _db.SaveChanges();
            }
        }

        public BoardPost GetBoardPostByCode(long boardPostID)
        {
            var post = _db.BoardPost.Find(boardPostID);
            return post;
        }

        public bool CheckBoardViewAccountAuth(int boardID, int accountID)
        {
            bool chk = _db.BoardViewAccount.Where(m => m.BoardID == boardID && m.AccountID == accountID).Any();
            return chk;
        }

        //게시글에 대한 직원의 권한
        public List<bool> GetMyAuthsOfBoardPost(int boardID, long boardPostID, int accountID)
        {
            List<bool> result = new List<bool>();
            bool createAuth = false;// 답글/댓글 쓸때 필요함
            bool updateAuth = false;
            bool deleteAuth = false;

            bool isManager = CheckManagerOfBoard(boardID, accountID);
            var option = _db.BoardOption.Where(m => m.BoardID == boardID).FirstOrDefault();
            //관리자인 경우
            if (isManager)
            {
                createAuth = true;//답글/댓글 쓸때 필요함 관리자는 무조건 가능
                updateAuth = option.ManagerEdit;
                deleteAuth = option.ManagerDelete;
            }

            //내글인지 확인, 내글이라면 수정-삭제 권한있는지 확인, 답글작성을 위해 write권한도 확인
            bool postMine = _db.BoardPost.Where(m => m.ID == boardPostID && m.AccountID == accountID).Any();
            if (option.AllUse)
            {//게시판 전체직원 사용

                if (!isManager)
                {
                    createAuth = option.CreateAuth;
                }

                if (postMine && option.UpdateAuth && !updateAuth)
                {
                    updateAuth = true;
                }

                if (postMine && option.DeleteAuth && !deleteAuth)
                {
                    deleteAuth = true;
                }
            }
            else
            {
                //게시판 일부직원만 사용인 경우
                var boardAccount = _db.BoardAccount.Where(m => m.BoardID == boardID && m.AccountID == accountID).FirstOrDefault();
                if (boardAccount != null)
                {
                    if (!isManager)
                    {
                        createAuth = boardAccount.CreateAuth;
                    }

                    if (postMine && boardAccount.UpdateAuth && !updateAuth)
                    {
                        updateAuth = true;
                    }

                    if (postMine && boardAccount.DeleteAuth && !deleteAuth)
                    {
                        deleteAuth = true;
                    }
                }
            }

            result.Add(createAuth);
            result.Add(updateAuth);
            result.Add(deleteAuth);
            return result;
        }

        //게시판에 대한 직원의 권한
        public List<bool> GetMyAuthsOfBoard(int boardID, int accountID)
        {
            List<bool> result = new List<bool>();
            bool createAuth = false;// 답글/댓글 쓸때 필요함
            bool updateAuth = false;
            bool deleteAuth = false;

            bool isManager = CheckManagerOfBoard(boardID, accountID);
            var option = _db.BoardOption.Where(m => m.BoardID == boardID).FirstOrDefault();
            //관리자인 경우
            if (isManager)
            {
                createAuth = true;//답글/댓글 쓸때 필요함 관리자는 무조건 가능
                updateAuth = option.ManagerEdit;
                deleteAuth = option.ManagerDelete;
            }

            if (option != null) {
                if (option.AllUse)
                {//게시판 전체직원 사용

                    if (!isManager)
                    {
                        createAuth = option.CreateAuth;
                    }

                    if (option.UpdateAuth && !updateAuth)
                    {
                        updateAuth = true;
                    }

                    if (option.DeleteAuth && !deleteAuth)
                    {
                        deleteAuth = true;
                    }
                }
                else
                {
                    //게시판 일부직원만 사용인 경우
                    var boardAccount = _db.BoardAccount.Where(m => m.BoardID == boardID && m.AccountID == accountID).FirstOrDefault();
                    if (boardAccount != null)
                    {
                        if (!isManager)
                        {
                            createAuth = boardAccount.CreateAuth;
                        }

                        if (boardAccount.UpdateAuth && !updateAuth)
                        {
                            updateAuth = true;
                        }

                        if (boardAccount.DeleteAuth && !deleteAuth)
                        {
                            deleteAuth = true;
                        }
                    }
                }
            }
            

            result.Add(createAuth);
            result.Add(updateAuth);
            result.Add(deleteAuth);
            return result;
        }

        public void ApprovalBoardPost(long boardPostID, bool saveAudit, int auditAccountID)
        {
            var bp = _db.BoardPost.Find(boardPostID);
            if (bp != null)
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                bp.ViewApproval = true;
                _db.Entry(bp).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }


        public List<long> GetPreviousNextBoardPost(int boardID, long boardPostID)
        {
            List<long> preNextIDs = new List<long>();
            long preID = _db.BoardPost.Where(m => m.ID < boardPostID && m.BoardID == boardID && m.SaveTemporary == false && m.TreeLevel == 0 && m.ViewApproval && m.TopLocation == false).OrderByDescending(m => m.ID).Select(m => m.ID).FirstOrDefault();
            long nextID = _db.BoardPost.Where(m => m.ID > boardPostID && m.BoardID == boardID && m.SaveTemporary == false && m.TreeLevel == 0 && m.ViewApproval && m.TopLocation == false).OrderBy(m => m.ID).Select(m => m.ID).FirstOrDefault();
            preNextIDs.Add(preID);
            preNextIDs.Add(nextID);
            return preNextIDs;
        }

        public List<BoardAttachment> GetBoardAttachmentsByPostCode(long boardPostID)
        {
            var files = _db.BoardAttachment.Where(m => m.BoardPostID == boardPostID).OrderBy(m => m.ID).ToList();
            return files;
        }

        public List<string> GetBoardAttachmentPathsByPostCode(long boardPostID)
        {
            var filePaths = _db.BoardAttachment.Where(m => m.BoardPostID == boardPostID).OrderBy(m => m.ID).Select(m => m.FilePath).ToList();
            return filePaths;
        }

        public BoardAttachment GetBoardAttachmentByCode(long boardAttachmentID)
        {
            var ba = _db.BoardAttachment.Find(boardAttachmentID);
            return ba;
        }

        public List<BoardComment> GetBoardCommentsByPostCode(long boardPostID)
        {
            var comments = _db.BoardComment.Where(m => m.BoardPostID == boardPostID).OrderByDescending(m => m.ID).ToList();
            return comments;
        }

        public void AddBoardComment(BoardComment bc, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.BoardComment.Add(bc);
            _db.SaveChanges();
        }

        public BoardComment GetBoardCommentByCode(long boardCommentID)
        {
            var bc = _db.BoardComment.Find(boardCommentID);
            return bc;
        }
        public void DeleteBoardComment(long boardCommentID, bool saveAudit, int auditAccountID)
        {
            var bc = _db.BoardComment.Find(boardCommentID);
            if (bc != null)
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                _db.BoardComment.Remove(bc);
                _db.SaveChanges();
            }
        }

        public void EditBoardComment(BoardComment bc, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.Entry(bc).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public List<BoardPostAccount> GetBoardPostsByPostCode(long boardPostID)
        {
            var bpas = _db.BoardPostAccount.Where(m => m.BoardPostID == boardPostID).OrderBy(m => m.Account.Position.OrderNo).ToList();
            return bpas;
        }

        public long GetMyFirstSavePostID(int accountID)
        {
            var id = _db.BoardPost.Where(m => m.AccountID == accountID && m.SaveTemporary).OrderByDescending(m => m.Title).Select(m => m.ID).FirstOrDefault();
            return id;
        }

        public void AddBoardPost(BoardPost post, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.BoardPost.Add(post);
            _db.SaveChanges();
        }

        public void EditBoardPost(BoardPost post, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.Entry(post).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public void AddBoardAttachment(BoardAttachment ba)
        {
            _db.BoardAttachment.Add(ba);
            _db.SaveChanges();
        }

        public void DeleteAttachmentFileByCode(long attachmentID)
        {
            var file = _db.BoardAttachment.Find(attachmentID);
            _db.BoardAttachment.Remove(file);
            _db.SaveChanges();
        }

        public BoardPostCategory GetBoardPostCategoryByPostCode(long postID)
        {
            var bpc = _db.BoardPostCategory.Where(m => m.BoardPostID == postID).FirstOrDefault();
            return bpc;
        }

        public void EditBoardPostCategory(BoardPostCategory bpc)
        {
            _db.Entry(bpc).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public void DeleteBoardPost(long boardPostID, bool saveAudit, int auditAccountID)
        {
            var post = _db.BoardPost.Find(boardPostID);
            if (post != null)
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                var childs = _db.BoardPost.Where(m => m.DirectLine.Contains(post.DirectLine)).ToList();
                _db.BoardPost.RemoveRange(childs);
                _db.BoardPost.Remove(post);
                _db.SaveChanges();
            }
        }

        public List<BoardPost> GetBoardPostSaveTemp(int accountID)
        {
            var posts = _db.BoardPost.Where(m => m.AccountID == accountID && m.SaveTemporary == true).OrderByDescending(m => m.Title).ToList();
            return posts;
        }

        public void AddBoardCategory(BoardPostCategory bpc, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.BoardPostCategory.Add(bpc);
            _db.SaveChanges();
        }

        public List<BoardPost> GetChildPostByParent(string directLine)
        {
            var childs = _db.BoardPost.Where(m => m.DirectLine.Contains(directLine)).ToList();
            return childs;
        }

        public int GetCountNotReadPost(int accountID)
        {
            int count = 0;
            var boardIDs = _db.Board.Where(m => m.StateFlag && (m.BoardManager.Where(p => p.AccountID == accountID).Any() || m.BoardOption.Where(v => v.AllUse).Any() || m.BoardAccount.Where(a => a.AccountID == accountID).Any())).Select(m => m.ID).ToList();
            count = _db.BoardPost.Where(m => boardIDs.Contains(m.BoardID) && m.SaveTemporary == false && m.BoardPostAccount.Where(p => p.AccountID == accountID).Count() == 0).Count();
            return count;
        }

    }
}
