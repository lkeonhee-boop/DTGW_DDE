using NGI.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.WebInterfaces
{
    public interface IChat
    {
        RoomService GetRoomServiceByCode(int roomID);
        List<Account> GetAccountsByCodes(List<int> ids);
        List<string> GetAttachmentsOfRoomService(int roomID, List<int> attachIDLists);
        List<string> GetAttachmentsOfRoomServiceByRoomCode(int roomID);
        int GetRoomAccountId(int roomID, int accountID);
        void AddRoomAccountAttachment(RoomAccountAttachment ra);
        RoomAccountAttachment GetAttachmentOfRoomService(int id);
    }
}
