using NGI.Core.Models;
using NGI.Core.WebInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;

namespace NGI.Core.WebRepositories
{
    public class ChatRepo : IChat
    {
        protected GroupwareEntities _db;
        public ChatRepo(GroupwareEntities db)
        {
            _db = db;
        }

        public RoomService GetRoomServiceByCode(int roomID)
        {
            var room = _db.RoomService.Include(m => m.RoomAccount).Where(m => m.ID == roomID).FirstOrDefault();
            return room;
        }

        public List<Account> GetAccountsByCodes(List<int> ids)
        {
            var accounts = _db.Account.Where(m => ids.Contains(m.ID)).ToList();
            return accounts;
        }

        public List<string> GetAttachmentsOfRoomService(int roomID, List<int> attachIDLists)
        {
            var paths = _db.RoomAccountAttachment.Where(m => m.RoomAccount.RoomServiceID == roomID && attachIDLists.Contains(m.ID)).Select(m => m.FilePath).ToList();
            return paths;
        }

        public List<string> GetAttachmentsOfRoomServiceByRoomCode(int roomID)
        {
            var paths = _db.RoomAccountAttachment.Where(m => m.RoomAccount.RoomServiceID == roomID).Select(m => m.FilePath).ToList();
            return paths;
        }

        public int GetRoomAccountId(int roomID, int accountID)
        {
            var rcID = _db.RoomAccount.Where(m => m.RoomServiceID == roomID && m.AccountID == accountID).Select(m => m.ID).FirstOrDefault();
            return rcID;
        }

        public void AddRoomAccountAttachment(RoomAccountAttachment ra)
        {
            _db.RoomAccountAttachment.Add(ra);
            _db.SaveChanges();
        }

        public RoomAccountAttachment GetAttachmentOfRoomService(int id)
        {
            var file = _db.RoomAccountAttachment.Find(id);
            return file;
        }


    }
}
