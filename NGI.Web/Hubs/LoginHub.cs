using Microsoft.AspNet.SignalR;
using NGI.Common.Resources;
using NGI.Core;
using NGI.Core.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace NGI.Web.Hubs
{
    public class LoginHub : Hub
    {
        public override Task OnDisconnected(bool stopCalled)
        {
            var id = Context.ConnectionId;
            using (var db = new GroupwareEntities())
            {
                var lu = db.LoginAccount.Where(m => m.ConnectionId == id).FirstOrDefault();
                if (lu != null)
                {
                    lu.ConnectionId = "";
                    db.Entry(lu).State = EntityState.Modified;
                    db.SaveChanges();
                    Clients.All.RefreshLoginList();
                }
            }
            return base.OnDisconnected(stopCalled);
        }

        public void ConnectUser(int accountID)
        {
            var id = Context.ConnectionId;
            using (var db = new GroupwareEntities())
            {
                var lu = db.LoginAccount.Where(m => m.AccountID == accountID && !m.Account.IsSuperAdmin).FirstOrDefault();
                if (lu != null) {
                    var cID = lu.ConnectionId;
                    if (!string.IsNullOrEmpty(cID))
                    {
                        Clients.Client(cID).ForcedLogout();
                    }

                    //lu.ConnectionId = id;
                    db.Entry(lu).State = EntityState.Modified;
                    db.SaveChanges();

                    Clients.All.RefreshLoginList();
                }

            }

        }

        public void LogOff(int accountID)
        {
            using (var db = new GroupwareEntities())
            {
                var lu = db.LoginAccount.Where(m => m.AccountID == accountID).FirstOrDefault();
                if (lu != null)
                {
                    lu.ConnectionId = "";
                    db.Entry(lu).State = EntityState.Modified;
                    db.SaveChanges();
                    Clients.All.RefreshLoginList();
                }
            }
        }

        public void PushDocument(long docID, string flag)
        {
            //게시판[long], 쪽지[long], 전자결재[long]
            //게시판 : 게시판 - 공지사항, 조중현님이 신규글을 작성하였습니다., [ 타이틀 ]
            string title = "";
            string content = "";
            bool allChk = false;
            List<int> sendIDs = new List<int>();
            switch (flag)
            {
                case "board":
                    title = _Language.Get("게시판") + " - ";
                    using (var db = new GroupwareEntities())
                    {
                        var post = db.BoardPost.Find(docID);
                        allChk = post.Board.BoardOption.FirstOrDefault().AllUse;
                        title += post.Board.BoardName;
                        content = post.Account.AccountName + _Language.Get("님이 신규글을 작성하였습니다") + "<br/>";
                        content += post.Title;
                        if (!allChk)
                        {
                            sendIDs = db.BoardAccount.Where(m => m.BoardID == post.BoardID).Select(m => m.AccountID).ToList();
                        }
                    }
                    break;
                case "message":
                    title = _Language.Get("쪽지");
                    using (var db = new GroupwareEntities())
                    {
                        content = db.Message.Find(docID).Account.AccountName + _Language.Get("님이 쪽지를 보내셨습니다");
                        sendIDs = db.MessageAccount.Where(m => m.MessageID == docID).Select(m => m.AccountID).ToList();
                    }
                    break;
                case "approval":
                    title = _Language.Get("전자결재");
                    using (var db = new GroupwareEntities())
                    {
                        var doc = db.ApprovalDocument.Find(docID);
                        if (doc.IsApprovalEnd)
                        {
                            var als = db.ApprovalLine.Where(m => m.ApprovalDocumentID == docID && m.ApprovalType != 5).ToList();
                            sendIDs = als.Select(m => m.AccountID).ToList();
                            content = "<span onclick='CallSharedUIViewer(&#39;approval&#39;, &#39;0&#39;, &#39;" + doc.ID + "&#39;)'>" + "[" + @_Language.Get("결재완료") + "] : " + doc.Title + "</span>";
                        }
                        else
                        {
                            var als = db.ApprovalLine.Where(m => (m.ApprovalDocumentID == docID && m.IsCurrent) || (m.ApprovalDocumentID == docID && m.ApprovalType == 1 && m.IsNotice == false)).ToList();
                            sendIDs = als.Select(m => m.AccountID).ToList();
                            var alternativeAcccountIDs = als.Where(m => m.DelegatorID != 0).Select(m => m.DelegatorID).ToList();
                            if (alternativeAcccountIDs.Count() > 0)
                            {
                                sendIDs.AddRange(alternativeAcccountIDs);
                            }
                            var alh = db.ApprovalLineHistory.Where(m => m.ApprovalLine.ApprovalDocumentID == docID).OrderByDescending(m => m.ID).FirstOrDefault();

                            content = "<span onclick='CallSharedUIViewer(&#39;approval&#39;, &#39;0&#39;, &#39;" + doc.ID + "&#39;)'>[" + _Language.Get(alh.ApprovalType.Name) + "] : " + doc.Title + "</span>";
                        }
                    }
                    break;
            }

            if (allChk)
            {
                Clients.All.BroadCastPush(title, content);
            }
            else
            {
                foreach (var id in sendIDs)
                {
                    using (var db = new GroupwareEntities())
                    {
                        var lu = db.LoginAccount.Where(m => m.AccountID == id && !m.Account.IsSuperAdmin).FirstOrDefault();
                        if (lu != null)
                        {
                            var cID = lu.ConnectionId;
                            if (!string.IsNullOrEmpty(cID))
                            {
                                Clients.Client(cID).BroadCastPush(title, content);
                            }
                        }
                    }
                }
            }

        }

        public void CreateRoom(string[] idKey, int createAccountID)
        {
            RoomService room = new RoomService
            {
                RegDate = DateTime.Now,
                SaveState = false
            };

            string createName = "";

            using (var db = new GroupwareEntities())
            {
                db.RoomService.Add(room);
                db.SaveChanges();

                RoomAccount cc = new RoomAccount
                {
                    RoomServiceID = room.ID,
                    AccountID = createAccountID,
                    AccountType = true,
                    AccountState = 0
                };

                db.RoomAccount.Add(cc);
                db.SaveChanges();

                var lu = db.LoginAccount.Where(m => m.AccountID == createAccountID).FirstOrDefault();
                if (lu != null && lu.ConnectionId != "")
                {
                    Clients.Client(lu.ConnectionId).CreateRoom(room.ID);
                    createName = db.Account.Where(m => m.ID == createAccountID).Select(m => m.AccountName).FirstOrDefault();
                }

            }


            for (int i = 0; i < idKey.Length; i++)
            {
                string keys = idKey[i];
                int accountID = Convert.ToInt32(keys);

                using (var db = new GroupwareEntities())
                {
                    var lu = db.LoginAccount.Where(m => m.AccountID == accountID).FirstOrDefault();
                    if (lu != null && lu.ConnectionId != "")
                    {
                        RoomAccount ccc = new RoomAccount
                        {
                            RoomServiceID = room.ID,
                            AccountID = accountID,
                            AccountType = false,
                            AccountState = 0
                        };
                        db.RoomAccount.Add(ccc);
                        db.SaveChanges();

                        Clients.Client(lu.ConnectionId).InviteRoom(room.ID, createName);

                    }

                }

            }
        }

        public void AddAccountRoom(int roomID, string[] idKey, int createAccountID)
        {
            string createName = "";
            using (var db = new GroupwareEntities())
            {
                createName = db.Account.Find(createAccountID).AccountName;
                for (int i = 0; i < idKey.Length; i++)
                {
                    string keys = idKey[i];
                    int accountID = Convert.ToInt32(keys);

                    var lu = db.LoginAccount.Where(m => m.AccountID == accountID).FirstOrDefault();
                    if (lu != null && lu.ConnectionId != "")
                    {
                        var ra = db.RoomAccount.Where(m => m.RoomServiceID == roomID && m.AccountID == accountID).FirstOrDefault();
                        if (ra == null)
                        {
                            RoomAccount ccc = new RoomAccount
                            {
                                RoomServiceID = roomID,
                                AccountID = accountID,
                                AccountType = false,
                                AccountState = 0
                            };
                            db.RoomAccount.Add(ccc);
                            db.SaveChanges();
                        }
                        else
                        {
                            ra.AccountState = 0;
                            db.Entry(ra).State = EntityState.Modified;
                            db.SaveChanges();
                        }
                        Clients.Client(lu.ConnectionId).InviteRoom(roomID, createName);
                    }
                }
            }
        }

    }
}