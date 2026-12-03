using NGI.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.WebInterfaces
{
    public interface IBoardManager
    {
        
        int GetFirstBoardID();
        List<Board> GetBoardAll();
        void ChangeSortingBoard(int currentID, int newOrderNo, bool saveAudit, int auditAccountID);
        void ChangeSortingBoardCategory(int boardID, int currentID, int newOrderNo, bool saveAudit, int auditAccountID);
        Board GetBoardByCode(int boardID);
        void ChangeAccountAuth(int boardID, bool allChk, bool saveAudit, int auditAccountID);
        void ChangeAllAccountAuth(int boardID, bool[] idKey, bool saveAudit, int auditAccountID);
        List<BoardAccount> GetBoardAccountsByBoardCode(int boardID);
        void ChangeBoardUseAccounts(int boardID, int[] idKey, bool saveAudit, int auditAccountID);
        void DeleteUserAccount(int boardAccountID, bool saveAudit, int auditAccountID);
        void ChangeAccountEachAuth(int boardAccountID, bool[] idKey, bool saveAudit, int auditAccountID);
        void UseBoardManagerAuth(int boardID, bool useChk, bool saveAudit, int auditAccountID);
        List<BoardManager> GetBoardManagersByBoardCode(int boardID);
        void ChangeManagerAuth(int boardID, bool[] idKey, bool saveAudit, int auditAccountID);
        void ChangeBoardManagers(int boardID, int[] idKey, bool saveAudit, int auditAccountID);
        int GetBoardMaxOrderNo();
        void AddBoard(Board board, bool saveAudit, int auditAccountID);
        void EditBoard(Board board, bool saveAudit, int auditAccountID);
        void DeleteManager(int boardManagerID, bool saveAudit, int auditAccountID);
        List<BoardCategory> GetBoardCategoriesByBoardCode(int boardID);
        List<BoardCategory> GetBoardCategoriesUseByBoardCode(int boardID);
        void UseBoardCategory(int boardID, bool useChk, bool saveAudit, int auditAccountID);
        BoardOption GetBoardOptionByBoardCode(int boardID);
        bool DeleteCategory(int boardCategoryID, bool saveAudit, int auditAccountID);
        BoardCategory GetBoardCategoryByCode(int boardCategoryID);
        void AddBoardCategory(BoardCategory bc, bool saveAudit, int auditAccountID);
        bool EditBoardCategory(BoardCategory bc, bool saveAudit, int auditAccountID);
        int GetBoardCategoryMaxOrderNo(int boardID);
        void UseReadingList(int boardID, bool useChk, bool saveAudit, int auditAccountID);
        List<BoardViewAccount> GetBoardViewAccountsByBoardCode(int boardID);
        void DeleteBoardViewAccount(int boardViewAccountID, bool saveAudit, int auditAccountID);
        void ChangeUseReadingListViewAccountType(int boardID, bool useChk, bool saveAudit, int auditAccountID);
        void ChangeBoardViewAccounts(int boardID, int[] idKey, bool saveAudit, int auditAccountID);
        void ChangeUseReply(int boardID, bool useReply, bool saveAudit, int auditAccountID);
        void ChangeUseComment(int boardID, bool useComment, bool saveAudit, int auditAccountID);
        void ChangeUseAttachment(int boardID, bool useAttachments, bool saveAudit, int auditAccountID);
        void ChangeCapacityLimit(int boardID, int capacityLimit, bool saveAudit, int auditAccountID);
    }
}
