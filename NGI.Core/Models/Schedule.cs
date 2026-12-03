using NGI.Common.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.Models
{
    public partial class ScheduleBaseHoliday
    {
        [Key]
        public int ID { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("휴일/기념일 명")]
        public string HolidayName { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("휴일/기념일 시작일")]
        public DateTime StartDate { get; set; }
        [CustomDisplayNameAttribute("휴일/기념일 종료일")]
        public DateTime EndDate { get; set; }
        [CustomDisplayNameAttribute("휴일/기념일 타입")]
        public int HolidayType { get; set; }//0:공휴일, 1:회사 휴무일, 2: 회사 기념일
        public string HolidayTypeStr
        {
            get
            {
                string s = _Language.Get("공휴일");
                switch (HolidayType)
                {
                    case 0:
                        s = _Language.Get("공휴일");
                        break;
                    case 1:
                        s = _Language.Get("회사 휴무일");
                        break;
                    case 2:
                        s = _Language.Get("회사 기념일");
                        break;
                }
                return s;
            }
        }

        public string HolidayTypeColoeStr
        {
            get
            {
                string s = "color:red;";
                switch (HolidayType)
                {
                    case 0:
                        s = "color:red;";
                        break;
                    case 1:
                        s = "color:red;";
                        break;
                    case 2:
                        s = "color:blue;";
                        break;
                }
                return s;
            }
        }
    }

    public partial class ScheduleHoliday
    {
        [Key]
        public int ID { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("휴일/기념일 명")]
        public string HolidayName { get; set; }
        [CustomDisplayNameAttribute("휴일/기념일 시작일")]
        public DateTime StartDate { get; set; }
        [CustomDisplayNameAttribute("휴일/기념일 종료일")]
        public DateTime EndDate { get; set; }
        [CustomDisplayNameAttribute("휴일/기념일 타입")]
        public int HolidayType { get; set; }//0:공휴일, 1:회사 휴무일, 2: 회사 기념일
        public string HolidayTypeStr
        {
            get
            {
                string s = _Language.Get("공휴일");
                switch (HolidayType)
                {
                    case 0:
                        s = _Language.Get("공휴일");
                        break;
                    case 1:
                        s = _Language.Get("회사 휴무일");
                        break;
                    case 2:
                        s = _Language.Get("회사 기념일");
                        break;
                }
                return s;
            }
        }

        public string HolidayTypeColoeStr
        {
            get
            {
                string s = "color:red;";
                switch (HolidayType)
                {
                    case 0:
                        s = "color:red;";
                        break;
                    case 1:
                        s = "color:red;";
                        break;
                    case 2:
                        s = "color:blue;";
                        break;
                }
                return s;
            }
        }
    }

    public partial class ScheduleReservation
    {
        public ScheduleReservation()
        {
            this.ProjectScheduleReservation = new HashSet<ProjectScheduleReservation>();
        }

        [Key]
        public int ID { get; set; }
        [ForeignKey("Account")]
        public int AccountID { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("예약시작일시")]
        public DateTime StartDate { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("예약종료일시")]
        public DateTime EndDate { get; set; }
        [CustomDisplayNameAttribute("하루종일여부")]
        public bool IsAllDay { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("예약내용")]
        public string Title { get; set; }
        [CustomDisplayNameAttribute("회사[1]/부서[2]/개인[3]")]//0전체
        public int OpenType { get; set; }
        public string EventColor { get; set; }
        [CustomDisplayNameAttribute("완료여부")]
        public bool Done { get; set; }
        [CustomDisplayNameAttribute("반복없음(0)/매년(1)/매월(2)")]
        public int RepeatType { get; set; }
        [CustomDisplayNameAttribute("알림여부")]
        public bool IsNotice { get; set; }

        public virtual Account Account { get; set; }

        public virtual ICollection<ProjectScheduleReservation> ProjectScheduleReservation { get; set; }

    }



}
