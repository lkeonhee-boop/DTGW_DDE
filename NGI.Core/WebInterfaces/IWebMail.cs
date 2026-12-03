using NGI.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.WebInterfaces
{
    public interface IWebMail
    {
        
        int GetLimitedCapacity(int accountID);
        int CheckMailBox(int accountID);
        void CreateMailBoxByAccountID(int accountID, bool saveAudit);
        List<WebMailBox> GetMailBoxesByAccountID(int accountID);
        List<WebMailBox> GetAllMailBoxesByAccountID(int accountID);
        List<WebMailTag> GetMailTagsByAccountID(int accountID);
        int GetPriorityCountByAccountID(int accountID);
        int GetNotReadCountByAccountID(int accountID);
        int GetReceiveBoxIDByAccountID(int accountID);
        IQueryable<WebMail> GetMailsByBoxType(string boxType, int? boxID, int accountID);
        AccountMail GetAccountMailByAccountID(int accountID);
        bool CheckDuplicateMail(string messageID, int accountID);
        int GetReceiveMailBoxID(string sendEmail, int accountID);
        void AddWebMail(WebMail mail);
        void AddWebMailWithFile(WebMail mail, long oriMailID, int accountID);
        void AddWebMailAttachment(WebMailAttachment wa);
        long GetFirstMailIDFromByMailBoxID(int boxID);
        WebMail GetWebMailByCode(long mailID);
        void ChangeReadMail(long[] idKey);
        List<long> WeasteWebMail(long[] idKey, int accountID);
        long WeasteOneWebMail(long mailID, int accountID);
        List<long> DeleteWeasteBox(int accountID);
        List<long> DeleteSpamBox(int accountID);
        void ChangeMailReadOrNot(long mailID, bool isRead);
        void ChangeMailImportanceOrNot(long mailID, int importance);
        void SpamWebMail(long[] idKey, int accountID);
        void SpamMail(long mailID, int accountID);
        bool CheckSpamMailBox(int? boxID, int accountID);
        bool CheckMoveMailBox(int? boxID, int accountID);
        bool CheckWeasteMailBox(int? boxID, int accountID);
        void MoveSelectMail(long[] idKey, int boxID, int accountID);
        WebMailTag GetWebMailTagByCode(int tagID);
        WebMailBox GetWebMailBoxByCode(int boxID);
        List<WebMailTag> GetWebMailTagAll(int accountID);
        bool CheckDuplicateTag(string name, int accountID);
        bool CheckDuplicateTag2(string name, int tagID, int accountID);
        void AddWebMailTag(WebMailTag tag, bool saveAudit, int auditAccountID);
        void EditWebMailTag(WebMailTag tag, bool saveAudit, int auditAccountID);
        void DeleteWebMailTag(int tagID, bool saveAudit, int auditAccountID);
        bool CheckDuplicateMailBox(string name, int boxID, int accountID);
        void AddWebMailBox(WebMailBox box, bool saveAudit, int auditAccountID);
        void EditWebMailBox(WebMailBox box, bool saveAudit, int auditAccountID);
        void DeleteWebMailBox(int boxID, bool saveAudit, int auditAccountID);
        void ChangeMailTagOrNot(long mailID, int tagID, bool isTag);
        List<WebMailAttachment> GetWebMailAttachmentsByMailCode(long mailID);
        List<string> GetWebMailAttachmentPathsByMailCode(long mailID);
        List<string> GetWebMailBigAttachmentPathByCode(long longID);
        WebMailAttachment GetWebMailAttachmentByCode(long fileID);
        int GetTempMailBoxID(int accountID);
        void AddWebMailSaveTemporary(WebMail mail, bool saveAudit, int auditAccountID);
        long GetMyFirstSaveWebMailID(int accountID);
        List<WebMail> GetWebMailSaveTemp(int accountID);
        int GetSendMailBoxID(int accountID);
        void EditWebMail(WebMail mail);
        List<long> DeleteAllMailInMailBox(int boxID, int accountID);
        void ChangeSortingWebMailBox(int currentID, int newOrderNo, int accountID, bool saveAudit);
        List<WebMailBoxFilter> GetWebMailBoxFilterByBoxCode(int boxID);
        void AddWebMailBoxFilter(int boxID, string mailAddress, bool saveAudit, int auditAccountID);
        void EditWebMailBoxFilter(int filterID, string mailAddress, bool saveAudit, int auditAccountID);
        void DeleteWebMailBoxFilter(int filterID, bool saveAudit, int auditAccountID);
        void CreateEditMailAccountPassword(string mailPassword, int accountID, bool saveAudit);
        bool CheckAccountMail(int accountID);
        void AddAccountMailSign(int accountMailID, string signContent, bool saveAudit, int auditAccountID);
        void EditAccountMailSign(int mailSignID, string signContent, bool saveAudit, int auditAccountID);
        void EditAccountMailUseSign(int accountMailID, bool useSign, bool saveAudit, int auditAccountID);
        void DeleteAccountMailSign(int mailSignID, bool saveAudit, int auditAccountID);
        void UseAccountMailSign(int mailSignID, bool saveAudit, int auditAccountID);
        void DeleteWebMailAttachment(WebMailAttachment file);
        int GetCountNotReadWebMail(int accountID);
        void DeleteWebMail(long mailID, bool saveAudit, int auditAccountID);
    }
}
