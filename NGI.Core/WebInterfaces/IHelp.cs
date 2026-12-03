using NGI.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.WebInterfaces
{
    public interface IHelp
    {
        
        Help GetHelpByCode(int helpID);
        List<HelpGroup> GetTopHelpGroups();
        List<bool> GetChildCheckList(List<int> groupIDs);
        List<HelpGroup> GetHelpGroupsByParentCode(int groupID);
        List<Help> GetHelpsByGroupCode(int groupID);
        IQueryable<Help> GetHelpAll();




    }
}
