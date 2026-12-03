using NGI.Core.Models;
using NGI.Core.WebInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.WebRepositories
{
    public class HelpRepo : IHelp
    {
        protected GroupwareEntities _db;
        public HelpRepo(GroupwareEntities db)
        {
            _db = db;
        }
    
        public Help GetHelpByCode(int helpID)
        {
            var help = _db.Help.Find(helpID);
            return help;
        }

        public List<HelpGroup> GetTopHelpGroups()
        {
            var groups = _db.HelpGroup.Where(m => m.ParentID == 0 && m.StateFlag).OrderBy(m => m.OrderNo).ToList();
            return groups;
        }

        public List<bool> GetChildCheckList(List<int> groupIDs)
        {
            List<bool> chkList = new List<bool>();
            foreach (var id in groupIDs)
            {
                var chk = _db.HelpGroup.Where(m => m.ParentID == id && m.StateFlag).Any();
                chkList.Add(chk);
            }
            return chkList;
        }

        public List<HelpGroup> GetHelpGroupsByParentCode(int groupID)
        {
            var groups = _db.HelpGroup.Where(m => m.ParentID == groupID && m.StateFlag).OrderBy(m => m.OrderNo).ToList();
            return groups;
        }

        public List<Help> GetHelpsByGroupCode(int groupID)
        {
            var helps = _db.Help.Where(m => m.HelpGroupID == groupID && m.StateFlag).OrderBy(m => m.OrderNo).ToList();
            return helps;
        }

        public IQueryable<Help> GetHelpAll()
        {
            var helps = _db.Help.OrderBy(m => m.HelpGroupID).ThenBy(m => m.OrderNo).AsQueryable();
            return helps;
        }
    }
}
