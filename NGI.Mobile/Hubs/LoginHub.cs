using Microsoft.AspNet.SignalR;
using NGI.Core;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace NGI.Mobile.Hubs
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
                if (lu != null)
                {
                    var cID = lu.ConnectionId;
                    if (!string.IsNullOrEmpty(cID))
                    {
                        Clients.Client(cID).ForcedLogout();
                    }

                    lu.ConnectionId = id;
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
    }
}