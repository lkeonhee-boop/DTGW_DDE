using NGI.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.WebInterfaces
{
    public interface IMessage
    {
        
        IQueryable<Message> GetMessagesAll(int accountID);
        IQueryable<Message> GetSendMessages(int accountID);
        IQueryable<Message> GetReceiveMessages(int accountID);
        Message GetMessageByCode(long messageID, int accountID, bool saveAudit);
        Message GetMessageByCode(long messageID);
        void DeleteMessages(string[] idKey, int accountID, string flag, bool saveAudit);
        void DeleteMessageOne(long messageID, int accountID, string flag, bool saveAudit);
        void DeleteRealMessage(long messageID, bool saveAudit, int auditAccountID);
        bool CheckDeleteMessage(long messageID);
        long GetMyFirstSaveMessageID(int accountID);
        List<Message> GetMessageSaveTemp(int accountID);
        void AddMessageSaveTemporary(Message message, bool saveAudit, int auditAccountID);
        void AddMessage(Message message, bool saveAudit, int auditAccountID);
        void AddMessageAttachment(MessageAttachment ma);
        List<MessageAttachment> GetMessageAttachmentsByMessageCode(long messageID);
        List<string> GetMessageAttachmentPathsByMessageCode(long messageID);
        MessageAttachment GetMessageAttachmentByCode(long messageFileID);
        void ReadMessages(List<long> meassageIDs, int accountID, bool saveAudit);
        int GetCountNotReadMessage(int accountID);
    }
}
