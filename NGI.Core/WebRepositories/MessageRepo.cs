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
    public class MessageRepo : IMessage
    {
        protected GroupwareEntities _db;
        public MessageRepo(GroupwareEntities db) { _db = db; }
        
        public IQueryable<Message> GetMessagesAll(int accountID)
        {
            var messages = _db.Message.Where(m => ((m.AccountID == accountID && !m.IsDelete) || m.MessageAccount.Where(p => p.AccountID == accountID && !p.IsDelete).Any()) && !m.SaveTemporary).OrderByDescending(m => m.SendDate).AsQueryable();

            return messages;
        }

        public IQueryable<Message> GetSendMessages(int accountID)
        {
            var messages = _db.Message.Where(m => m.AccountID == accountID && !m.IsDelete && !m.SaveTemporary).OrderByDescending(m => m.SendDate).AsQueryable();
            return messages;
        }

        public IQueryable<Message> GetReceiveMessages(int accountID)
        {
            var messages = _db.Message.Where(m => m.MessageAccount.Where(p => p.AccountID == accountID && !p.IsDelete).Any() && !m.SaveTemporary).OrderByDescending(m => m.SendDate).AsQueryable();
            return messages;
        }

        public Message GetMessageByCode(long messageID, int accountID, bool saveAudit)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = accountID;
            var ma = _db.MessageAccount.Where(m => m.AccountID == accountID && m.MessageID == messageID && !m.IsDelete && !m.IsRead).FirstOrDefault();
            if (ma != null)
            {
                ma.IsRead = true;
                ma.ReadDate = DateTime.Now;
                _db.Entry(ma).State = EntityState.Modified;
                _db.SaveChanges();
            }
            var message = _db.Message.Find(messageID);
            return message;
        }

        public void DeleteMessages(string[] idKey, int accountID, string flag, bool saveAudit)
        {
            //flag : send, receive
            _db.SaveAudit = saveAudit;
            _db.AccountID = accountID;
            List<string> list = new List<string>(idKey);
            var messageIDs = list.Select(long.Parse).ToList();

            foreach (var messageID in messageIDs)
            {
                switch (flag)
                {
                    case "send":
                        var message = _db.Message.Find(messageID);
                        if (message.AccountID == accountID)
                        {
                            message.IsDelete = true;
                            _db.Entry(message).State = EntityState.Modified;
                        }
                        break;
                    case "receive":
                        var mas = _db.MessageAccount.Where(m => m.AccountID == accountID && m.MessageID == messageID).ToList();
                        foreach (var item in mas)
                        {
                            item.IsDelete = true;
                            _db.Entry(item).State = EntityState.Modified;
                        }
                        break;
                }
            }
            _db.SaveChanges();
        }

        public void DeleteMessageOne(long messageID, int accountID, string flag, bool saveAudit)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = accountID;
            switch (flag)
            {
                case "send":
                    var message = _db.Message.Find(messageID);
                    if (message.AccountID == accountID)
                    {
                        message.IsDelete = true;
                        _db.Entry(message).State = EntityState.Modified;
                    }
                    break;
                case "receive":
                    var ma = _db.MessageAccount.Where(m => m.AccountID == accountID && m.MessageID == messageID).FirstOrDefault();
                    if (ma != null)
                    {
                        ma.IsDelete = true;
                        _db.Entry(ma).State = EntityState.Modified;
                    }
                    break;
            }
            _db.SaveChanges();
        }

        public void DeleteRealMessage(long messageID, bool saveAudit, int auditAccountID)
        {
            var message = _db.Message.Find(messageID);
            if (message != null)
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                _db.Message.Remove(message);
                _db.SaveChanges();
            }
        }

        public bool CheckDeleteMessage(long messageID)
        {
            bool chk = false;
            //보낸사람이 삭제인지 체크
            chk = _db.Message.Where(m => m.ID == messageID && m.IsDelete).Any();

            if (chk)
            {
                //받은사람들중에 삭제하지 않은 사람이 있는지 체크
                bool reChk = _db.MessageAccount.Where(m => m.MessageID == messageID && !m.IsDelete).Any();
                if (reChk)
                {
                    //삭제하지 않은 사람이 존재하면 삭제하면 안됨
                    chk = false;
                }
            }

            return chk;
        }

        public long GetMyFirstSaveMessageID(int accountID)
        {
            long firstID = 0;
            firstID = _db.Message.Where(m => m.AccountID == accountID && m.SaveTemporary).OrderBy(m => m.ID).Select(m => m.ID).FirstOrDefault();
            return firstID;
        }

        public List<Message> GetMessageSaveTemp(int accountID)
        {
            var messages = _db.Message.Where(m => m.AccountID == accountID && m.SaveTemporary).OrderBy(m => m.ID).ToList();
            return messages;
        }

        public Message GetMessageByCode(long messageID)
        {
            var message = _db.Message.Find(messageID);
            return message;
        }

        public void AddMessageSaveTemporary(Message message, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.Message.Add(message);
            _db.SaveChanges();
        }

        public void AddMessage(Message message, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.Message.Add(message);
            _db.SaveChanges();
        }

        public void AddMessageAttachment(MessageAttachment ma)
        {
            _db.MessageAttachment.Add(ma);
            _db.SaveChanges();
        }

        public List<MessageAttachment> GetMessageAttachmentsByMessageCode(long messageID)
        {
            var files = _db.MessageAttachment.Where(m => m.MessageID == messageID).OrderBy(m => m.ID).ToList();
            return files;
        }

        public List<string> GetMessageAttachmentPathsByMessageCode(long messageID)
        {
            var filePaths = _db.MessageAttachment.Where(m => m.MessageID == messageID).OrderBy(m => m.ID).Select(m => m.FilePath).ToList();
            return filePaths;
        }

        public MessageAttachment GetMessageAttachmentByCode(long messageFileID)
        {
            var file = _db.MessageAttachment.Find(messageFileID);
            return file;
        }

        public void ReadMessages(List<long> meassageIDs, int accountID, bool saveAudit)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = accountID;
            var toDay = DateTime.Now;
            foreach (var item in meassageIDs)
            {
                var ma = _db.MessageAccount.Where(m => m.AccountID == accountID && m.MessageID == item && !m.IsRead).FirstOrDefault();
                if (ma != null)
                {
                    ma.IsRead = true;
                    ma.ReadDate = toDay;
                    _db.Entry(ma).State = EntityState.Modified;
                }
            }
            _db.SaveChanges();
        }

        public int GetCountNotReadMessage(int accountID)
        {
            int count = 0;
            count = _db.Message.Where(m => m.MessageAccount.Where(p => p.AccountID == accountID && !p.IsRead && !p.IsDelete).Any()).Count();
            return count;
        }

    }
}
