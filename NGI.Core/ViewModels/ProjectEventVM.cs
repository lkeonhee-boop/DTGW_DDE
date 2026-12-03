using NGI.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.ViewModels
{
    public class ProjectEventVM
    {
        public ProjectContent ProjectContent { get; set; }
        public ProjectScheduleReservation ProjectScheduleReservation { get; set; }
        public int OrderNo { get; set; }
    }
}
