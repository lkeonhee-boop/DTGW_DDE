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
    public class BoardManagerRepo : IBoardManager
    {
        protected GroupwareEntities _db;
        public BoardManagerRepo(GroupwareEntities db)
        {
            _db = db;
        }
        
        public int GetFirstBoardID()
        {
            int boardID = 0;
            boardID = _db.Board.OrderBy(m => m.OrderNo).Select(m => m.ID).FirstOrDefault();
            return boardID;
        }

        public List<Board> GetBoardAll()
        {
            var boards = _db.Board.OrderBy(m => m.OrderNo).ToList();
            return boards;
        }

        public void ChangeSortingBoard(int currentID, int newOrderNo, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            var boards = _db.Board.OrderBy(m => m.OrderNo).ToList();
            int i = 1;
            foreach (var item in boards)
            {
                if (i == newOrderNo)
                {
                    if (item.ID == currentID)
                    {
                        item.OrderNo = newOrderNo;
                        _db.Entry(item).State = EntityState.Modified;
                        i = i + 1;
                    }
                    else
                    {
                        i = i + 1;
                        item.OrderNo = i;
                        _db.Entry(item).State = EntityState.Modified;
                        i = i + 1;
                    }

                }
                else
                {
                    if (item.ID == currentID)
                    {
                        item.OrderNo = newOrderNo;
                        _db.Entry(item).State = EntityState.Modified;
                    }
                    else
                    {
                        item.OrderNo = i;
                        _db.Entry(item).State = EntityState.Modified;
                        i = i + 1;
                    }
                }
            }
            _db.SaveChanges();
        }

        public void ChangeSortingBoardCategory(int boardID, int currentID, int newOrderNo, bool saveAudit, int auditAccountID)
        {
            //boardID 필요
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            var categories = _db.BoardCategory.Where(m => m.BoardID == boardID).OrderBy(m => m.OrderNo).ToList();
            int i = 1;
            foreach (var item in categories)
            {
                if (i == newOrderNo)
                {
                    if (item.ID == currentID)
                    {
                        item.OrderNo = newOrderNo;
                        _db.Entry(item).State = EntityState.Modified;
                        i = i + 1;
                    }
                    else
                    {
                        i = i + 1;
                        item.OrderNo = i;
                        _db.Entry(item).State = EntityState.Modified;
                        i = i + 1;
                    }

                }
                else
                {
                    if (item.ID == currentID)
                    {
                        item.OrderNo = newOrderNo;
                        _db.Entry(item).State = EntityState.Modified;
                    }
                    else
                    {
                        item.OrderNo = i;
                        _db.Entry(item).State = EntityState.Modified;
                        i = i + 1;
                    }
                }
            }
            _db.SaveChanges();
        }

        public Board GetBoardByCode(int boardID)
        {
            var board = _db.Board.Find(boardID);
            return board;
        }

        public void ChangeAccountAuth(int boardID, bool allChk, bool saveAudit, int auditAccountID)
        {
            var bo = _db.BoardOption.Where(m => m.BoardID == boardID).FirstOrDefault();
            if (bo != null)
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                bo.AllUse = allChk;
                if (!allChk)
                {
                    bo.CreateAuth = false;
                    bo.UpdateAuth = false;
                    bo.DeleteAuth = false;
                }
                else
                {
                    //전체 사용자인 경우 일부사용자들 삭제
                    var boardAccounts = _db.BoardAccount.Where(m => m.BoardID == bo.BoardID).ToList();
                    if (boardAccounts != null)
                    {
                        _db.BoardAccount.RemoveRange(boardAccounts);
                    }
                }
                _db.Entry(bo).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public void ChangeAllAccountAuth(int boardID, bool[] idKey, bool saveAudit, int auditAccountID)
        {
            var bo = _db.BoardOption.Where(m => m.BoardID == boardID).FirstOrDefault();
            if (bo != null)
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                if (bo.AllUse)
                {
                    bo.CreateAuth = idKey[0];
                    bo.UpdateAuth = idKey[1];
                    bo.DeleteAuth = idKey[2];
                    _db.Entry(bo).State = EntityState.Modified;
                    _db.SaveChanges();
                }
            }
        }

        public List<BoardAccount> GetBoardAccountsByBoardCode(int boardID)
        {
            var bas = _db.BoardAccount.Where(m => m.BoardID == boardID).OrderBy(m => m.Account.Position.OrderNo).ToList();
            return bas;
        }

        public void ChangeBoardUseAccounts(int boardID, int[] idKey, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            List<int> accountIDs = new List<int>(idKey);

            var preAccounts = _db.BoardAccount.Where(m => m.BoardID == boardID).ToList();
            foreach (var item in preAccounts)
            {
                if (!accountIDs.Where(m => m == item.AccountID).Any())
                {
                    _db.BoardAccount.Remove(item);
                }
            }

            foreach (var item in accountIDs)
            {
                if (!preAccounts.Where(m => m.AccountID == item).Any())
                {
                    BoardAccount ba = new BoardAccount
                    {
                        BoardID = boardID,
                        AccountID = item,
                        CreateAuth = true,
                        UpdateAuth = true,
                        DeleteAuth = true
                    };
                    _db.BoardAccount.Add(ba);
                }
            }
            _db.SaveChanges();
        }

        public void DeleteUserAccount(int boardAccountID, bool saveAudit, int auditAccountID)
        {
            var ba = _db.BoardAccount.Find(boardAccountID);
            if (ba != null)
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                _db.BoardAccount.Remove(ba);
                _db.SaveChanges();
            }
        }

        public void ChangeAccountEachAuth(int boardAccountID, bool[] idKey, bool saveAudit, int auditAccountID)
        {
            var ba = _db.BoardAccount.Find(boardAccountID);
            if (ba != null)
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                ba.CreateAuth = idKey[0];
                ba.UpdateAuth = idKey[1];
                ba.DeleteAuth = idKey[2];
                _db.Entry(ba).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public void UseBoardManagerAuth(int boardID, bool useChk, bool saveAudit, int auditAccountID)
        {
            var bo = _db.BoardOption.Where(m => m.BoardID == boardID).FirstOrDefault();
            if (bo != null)
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                bo.UseManager = useChk;
                if (!useChk)
                {
                    bo.ManagerApproval = false;
                    bo.ManagerEdit = false;
                    bo.ManagerDelete = false;
                    var bms = _db.BoardManager.Where(m => m.BoardID == boardID).ToList();
                    _db.BoardManager.RemoveRange(bms);
                }
                _db.Entry(bo).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public List<BoardManager> GetBoardManagersByBoardCode(int boardID)
        {
            var bms = _db.BoardManager.Where(m => m.BoardID == boardID).ToList();
            return bms;
        }

        public void ChangeManagerAuth(int boardID, bool[] idKey, bool saveAudit, int auditAccountID)
        {
            var bo = _db.BoardOption.Where(m => m.BoardID == boardID).FirstOrDefault();
            if (bo != null)
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                if (bo.UseManager)
                {
                    bo.ManagerApproval = idKey[0];
                    bo.ManagerEdit = idKey[1];
                    bo.ManagerDelete = idKey[2];
                    _db.Entry(bo).State = EntityState.Modified;
                    _db.SaveChanges();
                }
            }
        }

        public void ChangeBoardManagers(int boardID, int[] idKey, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            List<int> accountIDs = new List<int>(idKey);

            var preAccounts = _db.BoardManager.Where(m => m.BoardID == boardID).ToList();
            foreach (var item in preAccounts)
            {
                if (!accountIDs.Where(m => m == item.AccountID).Any())
                {
                    _db.BoardManager.Remove(item);
                }
            }

            foreach (var item in accountIDs)
            {
                if (!preAccounts.Where(m => m.AccountID == item).Any())
                {
                    BoardManager bm = new BoardManager
                    {
                        BoardID = boardID,
                        AccountID = item
                    };
                    _db.BoardManager.Add(bm);
                }
            }
            _db.SaveChanges();
        }

        public int GetBoardMaxOrderNo()
        {
            int maxOrderNo = 1;
            maxOrderNo = maxOrderNo + _db.Board.DefaultIfEmpty().Max(p => p == null ? 0 : p.OrderNo);
            return maxOrderNo;
        }

        public void AddBoard(Board board, bool saveAudit, int auditAccountID)
        {
            //추가작업: 갤러리게시판 기본옵션, 일반게시판 기본옵션 셋팅
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;

            bool useAttachment = true;
            int capacityLimit = 100;
            //0:갤러리게시판 ,1:일반게시판
            if (!board.BoardType)
            {
                useAttachment = true;
                capacityLimit = 100;
            }

            BoardOption bo = new BoardOption
            {
                AllUse = true,
                UseManager = false,
                UseCategory = false,
                UseAttachments = useAttachment,
                CapacityLimit = capacityLimit,
                UseReply = false,
                UseComment = false,
                UseReading = false,//열람리스트 표현여부
                CreateAuth = true,
                UpdateAuth = true,
                DeleteAuth = true,
                ManagerApproval = false,
                ManagerDelete = false,
                ManagerEdit = false,
                ViewAll = false,//열람리스트 표현 대상 true => 전체직원에 표현
            };
            board.BoardOption.Add(bo);
            _db.Board.Add(board);
            _db.SaveChanges();

        }

        public void EditBoard(Board board, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.Entry(board).State = EntityState.Modified;
            _db.SaveChanges();
        }


        public void DeleteManager(int boardManagerID, bool saveAudit, int auditAccountID)
        {
            var bm = _db.BoardManager.Find(boardManagerID);
            if (bm != null)
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                _db.BoardManager.Remove(bm);
                _db.SaveChanges();
            }
        }

        public List<BoardCategory> GetBoardCategoriesByBoardCode(int boardID)
        {
            var boardCategories = _db.BoardCategory.Where(m => m.BoardID == boardID).OrderBy(m => m.OrderNo).ToList();
            return boardCategories;
        }

        public List<BoardCategory> GetBoardCategoriesUseByBoardCode(int boardID)
        {
            var boardCategories = _db.BoardCategory.Where(m => m.BoardID == boardID && m.StateFlag).OrderBy(m => m.OrderNo).ToList();
            return boardCategories;
        }

        public void UseBoardCategory(int boardID, bool useChk, bool saveAudit, int auditAccountID)
        {
            var bo = _db.BoardOption.Where(m => m.BoardID == boardID).FirstOrDefault();
            if (bo != null)
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                bo.UseCategory = useChk;
                _db.Entry(bo).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public BoardOption GetBoardOptionByBoardCode(int boardID)
        {
            var bo = _db.BoardOption.Where(m => m.BoardID == boardID).FirstOrDefault();
            return bo;
        }

        public bool DeleteCategory(int boardCategoryID, bool saveAudit, int auditAccountID)
        {
            bool chk = true;
            bool result = false;
            chk = _db.BoardPostCategory.Where(m => m.BoardCategoryID == boardCategoryID).Any();
            if (!chk)
            {
                var bc = _db.BoardCategory.Find(boardCategoryID);
                if (bc != null)
                {
                    _db.SaveAudit = saveAudit;
                    _db.AccountID = auditAccountID;
                    _db.BoardCategory.Remove(bc);
                    _db.SaveChanges();
                    result = true;
                }
            }
            return result;
        }

        public BoardCategory GetBoardCategoryByCode(int boardCategoryID)
        {
            var bc = _db.BoardCategory.Find(boardCategoryID);
            return bc;
        }

        public bool EditBoardCategory(BoardCategory bc, bool saveAudit, int auditAccountID)
        {
            var chk = false;
            var result = false;
            chk = _db.BoardPostCategory.Where(m => m.BoardCategoryID == bc.ID).Any();
            if (chk && !bc.StateFlag)
            {
                return result;
            }
            else
            {
                result = true;
            }

            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.Entry(bc).State = EntityState.Modified;
            _db.SaveChanges();
            return result;
        }

        public int GetBoardCategoryMaxOrderNo(int boardID)
        {
            int maxOrderNo = 1;
            maxOrderNo = maxOrderNo + _db.BoardCategory.Where(m => m.BoardID == boardID).DefaultIfEmpty().Max(p => p == null ? 0 : p.OrderNo);
            return maxOrderNo;
        }

        public void AddBoardCategory(BoardCategory bc, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.BoardCategory.Add(bc);
            _db.SaveChanges();
        }

        public void UseReadingList(int boardID, bool useChk, bool saveAudit, int auditAccountID)
        {
            var bo = _db.BoardOption.Where(m => m.BoardID == boardID).FirstOrDefault();

            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            bo.UseReading = useChk;
            if (!useChk)
            {
                bo.ViewAll = false;
                //열람리스트 표현 안함일때, 리스트 삭제
                var bvas = _db.BoardViewAccount.Where(m => m.BoardID == bo.BoardID).ToList();
                if (bvas != null)
                {
                    _db.BoardViewAccount.RemoveRange(bvas);
                }
            }
            else
            {
                bo.ViewAll = true;
            }

            _db.Entry(bo).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public List<BoardViewAccount> GetBoardViewAccountsByBoardCode(int boardID)
        {
            var bvas = _db.BoardViewAccount.Where(m => m.BoardID == boardID).ToList();
            return bvas;
        }

        public void DeleteBoardViewAccount(int boardViewAccountID, bool saveAudit, int auditAccountID)
        {
            var bva = _db.BoardViewAccount.Find(boardViewAccountID);
            if (bva != null)
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                _db.BoardViewAccount.Remove(bva);
                _db.SaveChanges();
            }
        }

        public void ChangeUseReadingListViewAccountType(int boardID, bool useChk, bool saveAudit, int auditAccountID)
        {
            var bo = _db.BoardOption.Where(m => m.BoardID == boardID).FirstOrDefault();
            if (bo != null)
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;

                bo.ViewAll = useChk;
                if (useChk)
                {
                    //전체직원이 볼수 있는 경우, BoardViewAccount 레코드 모두 삭제
                    var bvas = _db.BoardViewAccount.Where(m => m.BoardID == boardID).ToList();
                    _db.BoardViewAccount.RemoveRange(bvas);
                }
                _db.Entry(bo).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public void ChangeBoardViewAccounts(int boardID, int[] idKey, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            List<int> accountIDs = new List<int>(idKey);

            var preAccounts = _db.BoardViewAccount.Where(m => m.BoardID == boardID).ToList();
            foreach (var item in preAccounts)
            {
                if (!accountIDs.Where(m => m == item.AccountID).Any())
                {
                    _db.BoardViewAccount.Remove(item);
                }
            }

            foreach (var item in accountIDs)
            {
                if (!preAccounts.Where(m => m.AccountID == item).Any())
                {
                    BoardViewAccount bva = new BoardViewAccount
                    {
                        BoardID = boardID,
                        AccountID = item
                    };
                    _db.BoardViewAccount.Add(bva);
                }
            }
            _db.SaveChanges();
        }

        public void ChangeUseReply(int boardID, bool useReply, bool saveAudit, int auditAccountID)
        {
            var bo = _db.BoardOption.Where(m => m.BoardID == boardID).FirstOrDefault();
            if (bo != null)
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                bo.UseReply = useReply;
                _db.Entry(bo).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public void ChangeUseComment(int boardID, bool useComment, bool saveAudit, int auditAccountID)
        {
            var bo = _db.BoardOption.Where(m => m.BoardID == boardID).FirstOrDefault();
            if (bo != null)
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                bo.UseComment = useComment;
                _db.Entry(bo).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public void ChangeUseAttachment(int boardID, bool useAttachments, bool saveAudit, int auditAccountID)
        {
            var bo = _db.BoardOption.Where(m => m.BoardID == boardID).FirstOrDefault();
            if (bo != null)
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                bo.UseAttachments = useAttachments;
                if (useAttachments)
                {
                    bo.CapacityLimit = 10;
                }
                else
                {
                    bo.CapacityLimit = 0;
                }
                _db.Entry(bo).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public void ChangeCapacityLimit(int boardID, int capacityLimit, bool saveAudit, int auditAccountID)
        {
            var bo = _db.BoardOption.Where(m => m.BoardID == boardID).FirstOrDefault();
            if (bo != null)
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                if (bo.UseAttachments)
                {
                    bo.CapacityLimit = capacityLimit;
                }
                else
                {
                    bo.CapacityLimit = 0;
                }
                _db.Entry(bo).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

    }
}
