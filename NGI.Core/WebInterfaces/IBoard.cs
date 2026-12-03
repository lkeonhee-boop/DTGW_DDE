using NGI.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.WebInterfaces
{
    public interface IBoard
    {
        
        int GetFirstBoardIDInUse(int accountID);
        List<Board> GetBoardsInUse(int accountID);
        IQueryable<BoardPost> GetBoardPostsByBoardCode(int boardID);
        List<BoardPost> GetBoardTopPostsByBoardCode(int boardID);
        bool CheckManagerOfBoard(int boardID, int accountID);
        List<BoardPost> GetChildBoardPostsByParentCode(long parentPostID);
        void SetBoardPostAccount(long boardPostID, int accountID, bool saveAudit);
        BoardPost GetBoardPostByCode(long boardPostID);
        bool CheckBoardViewAccountAuth(int boardID, int accountID);
        List<bool> GetMyAuthsOfBoardPost(int boardID, long boardPostID, int accountID);
        List<bool> GetMyAuthsOfBoard(int boardID, int accountID);
        void ApprovalBoardPost(long boardPostID, bool saveAudit, int auditAccountID);
        List<long> GetPreviousNextBoardPost(int boardID, long boardPostID);
        List<BoardAttachment> GetBoardAttachmentsByPostCode(long boardPostID);
        List<string> GetBoardAttachmentPathsByPostCode(long boardPostID);
        BoardAttachment GetBoardAttachmentByCode(long boardAttachmentID);
        List<BoardComment> GetBoardCommentsByPostCode(long boardPostID);
        void AddBoardComment(BoardComment bc, bool saveAudit, int auditAccountID);
        BoardComment GetBoardCommentByCode(long boardCommentID);
        void DeleteBoardComment(long boardCommentID, bool saveAudit, int auditAccountID);
        void EditBoardComment(BoardComment bc, bool saveAudit, int auditAccountID);
        List<BoardPostAccount> GetBoardPostsByPostCode(long boardPostID);
        long GetMyFirstSavePostID(int accountID);
        void AddBoardPost(BoardPost post, bool saveAudit, int auditAccountID);
        void EditBoardPost(BoardPost post, bool saveAudit, int auditAccountID);
        void AddBoardAttachment(BoardAttachment ba);
        void DeleteAttachmentFileByCode(long attachmentID);
        BoardPostCategory GetBoardPostCategoryByPostCode(long postID);
        void EditBoardPostCategory(BoardPostCategory bpc);
        void DeleteBoardPost(long boardPostID, bool saveAudit, int auditAccountID);
        List<BoardPost> GetBoardPostSaveTemp(int accountID);
        void AddBoardCategory(BoardPostCategory bpc, bool saveAudit, int auditAccountID);
        List<BoardPost> GetChildPostByParent(string directLine);
        int GetCountNotReadPost(int accountID);
    }
}
