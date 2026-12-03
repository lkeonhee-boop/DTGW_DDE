using NGI.Common.Enums;
using NGI.Common.Resources;
using NGI.Core.Models;
using NGI.Core.WebInterfaces;
using NGI.Web.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NGI.Web.Controllers
{
    [LoginCheck]
    public class ScheduleController : BaseController
    {
        private readonly IServiceAuth _authDB;
        private readonly ISchedule _scheduleDB;
        private readonly IScheduleManager _scheduleManagerDB;
        private readonly IProject _projectDB;
        public ScheduleController(IServiceAuth authDB, ISchedule scheduleDB, IScheduleManager scheduleManagerDB, IProject projectDB)
        {
            _authDB = authDB;
            _scheduleDB = scheduleDB;
            _scheduleManagerDB = scheduleManagerDB;
            _projectDB = projectDB;
        }

        private List<bool> CheckAuth(string viewName)
        {
            string controllerName = ControllerContext.RouteData.Values["controller"].ToString();
            string actionName = viewName;
            var menuAuth = _authDB.GetAuthsOfMenu(controllerName, actionName, _accountID);
            return menuAuth;
        }

        [DynamicAjaxOnly]
        [CheckAuth]
        public ActionResult Index()
        {
            ViewBag.MenuAuth = CheckAuth("Index");
            return View();
        }

        [AjaxOnly]
        public ActionResult MyScheduleList(int scheduleViewType)
        {
            //설정된 모든 휴일값 가져가기
            var holidays = _scheduleManagerDB.GetScheduleHolidayAll();
            ViewBag.Holidays = holidays;

            ViewBag.ScheduleViewType = scheduleViewType;
            return View();
        }

        
        [AjaxOnly]
        public ActionResult MySchedule(int? reservationID, string startDate, string endDate)
        {
            ScheduleReservation sr = new ScheduleReservation
            {
                AccountID = _accountID,
                OpenType = 3,//회사[1]/부서[2]/개인[3]
                Done = false,
                RepeatType = 0,//반복없음(0)/매년(1)/매월(2)
                IsNotice = false,
                EventColor = "#e87c87"
            };

            if (reservationID != null)
            {
                int rID = (Int32)reservationID;
                sr = _scheduleDB.GetScheduleReservationByCode(rID);

                if (!string.IsNullOrEmpty(startDate))
                {
                    sr.StartDate = Convert.ToDateTime(startDate);
                }

                if (!string.IsNullOrEmpty(endDate))
                {
                    sr.EndDate = Convert.ToDateTime(endDate);
                }
            }
            else
            {
                var toDay = DateTime.Now;
                string startDayStr = toDay.ToString("yyyy-MM-dd 00:00");
                string endDayStr = toDay.ToString("yyyy-MM-dd 23:59");
                if (string.IsNullOrEmpty(startDate))
                {
                    sr.StartDate = Convert.ToDateTime(startDayStr);
                }
                else
                {
                    sr.StartDate = Convert.ToDateTime(startDate);
                }

                if (string.IsNullOrEmpty(endDate))
                {
                    sr.EndDate = Convert.ToDateTime(endDayStr);
                }
                else
                {
                    sr.EndDate = Convert.ToDateTime(endDate);
                }
            }

            //프로젝트 리스트 추가 => 프로젝트와 연동되는 스케쥴 등록
            var projectList = _projectDB.GetProjectsByStatus(0, _accountID);//status 0:진행중, 1:보류중, 2:완료
            ViewBag.ProjectList = projectList;
            ViewBag.ProjectID = 0;
            return View(sr);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.생성, DirectObject = (int)ServiceDirectObject.스케쥴)]
        public ActionResult MySchedule(ScheduleReservation sr, int ProjectID)
        {
            if (ModelState.IsValid)
            {
                if (sr.StartDate < sr.EndDate)
                {
                    if (sr.StartDate.Date.ToString("yyyy-MM-dd") == sr.EndDate.Date.ToString("yyyy-MM-dd") && sr.StartDate.Hour == 0 && sr.StartDate.Minute == 0 && sr.EndDate.Hour == 23 && sr.EndDate.Minute == 59)
                    {
                        sr.IsAllDay = true;
                    }
                    else
                    {
                        sr.IsAllDay = false;
                    }

                    switch (sr.OpenType)
                    {
                        case 2://부서공개
                            sr.EventColor = "#526ea7";
                            break;
                        case 1://회사공개
                            sr.EventColor = "#479b78";
                            break;
                    }

                    //저장인 경우
                    if (sr.ID == 0)
                    {
                        _scheduleDB.AddScheduleReservation(sr, true, _accountID);

                        //프로젝트 연동인 경우
                        if (ProjectID > 0)
                        {
                            ProjectScheduleReservation psr = new ProjectScheduleReservation
                            {
                                ProjectID = ProjectID,
                                ScheduleReservationID = sr.ID,
                                OrderNo = _projectDB.GetMaxOrderNoByEventStatus(ProjectID, 0),//0 : Todo
                                TagColor = "#f4f4f4",
                                RegDate = DateTime.Now,
                                EventStatus = 0 //0 : Todo
                            };

                            ProjectScheduleReservationAccount pcaa = new ProjectScheduleReservationAccount
                            {
                                AccountID = _accountID
                            };
                            psr.ProjectScheduleReservationAccount.Add(pcaa);
                            _projectDB.AddProjectScheduleReservation(psr, false, _accountID);
                        }

                        string s = "scheduleReloadCalendar('" + _Language.Get("스케쥴이 등록되었습니다") + "');";
                        return JavaScript(s);
                    }
                    else
                    {
                        //수정인 경우
                        _scheduleDB.EditScheduleReservation(sr, true, _accountID);
                        string s = "scheduleReloadCalendar('" + _Language.Get("스케쥴이 수정되었습니다") + "');";
                        return JavaScript(s);
                    }
                }
                else
                {

                    ModelState.AddModelError("StartDate", _Language.Get("날짜값을 체크하세요"));
                    ModelState.AddModelError("EndDate", _Language.Get("날짜값을 체크하세요"));
                }
            }

            //프로젝트 리스트 추가 => 프로젝트와 연동되는 스케쥴 등록
            var projectList = _projectDB.GetProjectsByStatus(0, _accountID);//status 0:진행중, 1:보류중, 2:완료
            ViewBag.ProjectList = projectList;
            ViewBag.ProjectID = ProjectID;
            return View(sr);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.삭제, DirectObject = (int)ServiceDirectObject.스케쥴)]
        public string DeleteSchedule(int reservationID)
        {
            string result = "fail";
            _scheduleDB.DeleteScheduleReservation(reservationID, true, _accountID);
            result = "success";
            return result;
        }

        [AjaxOnly]
        public JsonResult GetEventList(int scheduleViewType, string start, string end)
        {
            //"회사[1]/부서[2]/개인[3]")]0전체

            start = start + " 00:00:01";
            end = end + " 23:59:59";
            DateTime StartDate = DateTime.Parse(start);
            DateTime EndDate = DateTime.Parse(end);
            var resourceEvents = _scheduleDB.GetEventList(scheduleViewType, _accountID, StartDate, EndDate);
            var eventList = from e in resourceEvents
                            select new
                            {
                                id = e.ID,
                                title = " " + e.Account.AccountName + " : " + e.Title,
                                start = e.StartDate.ToString("yyyy-MM-ddTHH:mm:ss"),
                                end = e.EndDate.ToString("yyyy-MM-ddTHH:mm:ss"),
                                allDay = e.IsAllDay,
                                backgroundColor = "#fff",
                                borderColor = e.EventColor,
                                done = e.Done,
                                textColor = e.EventColor
                            };

            var repeatEvents = _scheduleDB.GetRepeatEvents(scheduleViewType, _accountID, StartDate, EndDate);

            foreach (var item in repeatEvents)
            {
                string chkStr1 = "";
                string chkStr2 = "";
                string chkStr3 = "";
                string chkStr4 = "";
                string chkStr5 = "";
                string chkStr6 = "";
                switch (item.RepeatType)
                {
                    case 1:
                        chkStr1 = StartDate.ToString("yyyy") + "-" + item.StartDate.ToString("MM-dd HH:mm:ss");
                        chkStr2 = StartDate.ToString("yyyy") + "-" + item.EndDate.ToString("MM-dd HH:mm:ss");

                        if (StartDate.Year != EndDate.Year)
                        {
                            chkStr3 = EndDate.ToString("yyyy") + "-" + item.StartDate.ToString("MM-dd HH:mm:ss");
                            chkStr4 = EndDate.ToString("yyyy") + "-" + item.EndDate.ToString("MM-dd HH:mm:ss");
                        }

                        bool chk = true;
                        if (DateTime.TryParse(chkStr1, out DateTime startDateNew))
                        {
                            item.StartDate = startDateNew;
                        }
                        else
                        {
                            chk = false;
                        }

                        if (chk)
                        {
                            if (DateTime.TryParse(chkStr2, out DateTime endDateNew))
                            {
                                item.EndDate = endDateNew;
                            }
                            else
                            {
                                chk = false;
                            }
                        }

                        if (chk && ((item.StartDate >= StartDate && item.EndDate <= EndDate) || (item.EndDate > StartDate && item.StartDate < StartDate) || (item.StartDate < EndDate && item.EndDate > EndDate)))
                        {
                            var newArr1 = new
                            {
                                id = item.ID,
                                title = " " + item.Account.AccountName + " : " + item.Title,
                                start = item.StartDate.ToString("yyyy-MM-ddTHH:mm:ss"),
                                end = item.EndDate.ToString("yyyy-MM-ddTHH:mm:ss"),
                                allDay = item.IsAllDay,
                                backgroundColor = "#fff",
                                borderColor = item.EventColor,
                                done = item.Done,
                                textColor = item.EventColor
                            };
                            eventList = eventList.Append(newArr1);
                        }

                        chk = true;

                        if (chk && StartDate.Year != EndDate.Year)
                        {
                            if (DateTime.TryParse(chkStr3, out DateTime startDateNew2))
                            {
                                item.StartDate = startDateNew2;
                            }
                            else
                            {
                                chk = false;
                            }

                            if (chk)
                            {
                                if (DateTime.TryParse(chkStr4, out DateTime endDateNew2))
                                {
                                    item.EndDate = endDateNew2;
                                }
                                else
                                {
                                    chk = false;
                                }
                            }

                            if (chk && ((item.StartDate >= StartDate && item.EndDate <= EndDate) || (item.EndDate > StartDate && item.StartDate < StartDate) || (item.StartDate < EndDate && item.EndDate > EndDate)))
                            {
                                var newArr2 = new
                                {
                                    id = item.ID,
                                    title = " " + item.Account.AccountName + " : " + item.Title,
                                    start = item.StartDate.ToString("yyyy-MM-ddTHH:mm:ss"),
                                    end = item.EndDate.ToString("yyyy-MM-ddTHH:mm:ss"),
                                    allDay = item.IsAllDay,
                                    backgroundColor = "#fff",
                                    borderColor = item.EventColor,
                                    done = item.Done,
                                    textColor = item.EventColor
                                };
                                eventList = eventList.Append(newArr2);
                            }
                        }

                        break;
                    case 2:
                        chkStr1 = StartDate.ToString("yyyy-MM") + "-" + item.StartDate.ToString("dd HH:mm:ss");
                        chkStr2 = StartDate.ToString("yyyy-MM") + "-" + item.EndDate.ToString("dd HH:mm:ss");

                        if (StartDate.Month != EndDate.Month)
                        {
                            chkStr3 = StartDate.AddMonths(1).ToString("yyyy-MM") + "-" + item.StartDate.ToString("dd HH:mm:ss");
                            chkStr4 = StartDate.AddMonths(1).ToString("yyyy-MM") + "-" + item.EndDate.ToString("dd HH:mm:ss");
                        }

                        if (StartDate.AddMonths(2).Month == EndDate.Month)
                        {
                            chkStr5 = StartDate.AddMonths(2).ToString("yyyy-MM") + "-" + item.StartDate.ToString("dd HH:mm:ss");
                            chkStr6 = StartDate.AddMonths(2).ToString("yyyy-MM") + "-" + item.EndDate.ToString("dd HH:mm:ss");
                        }

                        bool chk2 = true;
                        if (DateTime.TryParse(chkStr1, out DateTime startDateNew5))
                        {
                            item.StartDate = startDateNew5;
                        }
                        else
                        {
                            chk2 = false;
                        }

                        if (chk2)
                        {
                            if (DateTime.TryParse(chkStr2, out DateTime endDateNew6))
                            {
                                item.EndDate = endDateNew6;
                            }
                            else
                            {
                                chk2 = false;
                            }
                        }

                        if (chk2 && ((item.StartDate >= StartDate && item.EndDate <= EndDate) || (item.EndDate > StartDate && item.StartDate < StartDate) || (item.StartDate < EndDate && item.EndDate > EndDate)))
                        {
                            var newArr3 = new
                            {
                                id = item.ID,
                                title = " " + item.Account.AccountName + " : " + item.Title,
                                start = item.StartDate.ToString("yyyy-MM-ddTHH:mm:ss"),
                                end = item.EndDate.ToString("yyyy-MM-ddTHH:mm:ss"),
                                allDay = item.IsAllDay,
                                backgroundColor = "#fff",
                                borderColor = item.EventColor,
                                done = item.Done,
                                textColor = item.EventColor
                            };
                            eventList = eventList.Append(newArr3);
                        }

                        chk2 = true;

                        if (chk2 && StartDate.Month != EndDate.Month)
                        {
                            if (DateTime.TryParse(chkStr3, out DateTime startDateNew2))
                            {
                                item.StartDate = startDateNew2;
                            }
                            else
                            {
                                chk2 = false;
                            }

                            if (chk2)
                            {
                                if (DateTime.TryParse(chkStr4, out DateTime endDateNew2))
                                {
                                    item.EndDate = endDateNew2;
                                }
                                else
                                {
                                    chk2 = false;
                                }
                            }

                            if (chk2 && ((item.StartDate >= StartDate && item.EndDate <= EndDate) || (item.EndDate > StartDate && item.StartDate < StartDate) || (item.StartDate < EndDate && item.EndDate > EndDate)))
                            {
                                var newArr4 = new
                                {
                                    id = item.ID,
                                    title = " " + item.Account.AccountName + " : " + item.Title,
                                    start = item.StartDate.ToString("yyyy-MM-ddTHH:mm:ss"),
                                    end = item.EndDate.ToString("yyyy-MM-ddTHH:mm:ss"),
                                    allDay = item.IsAllDay,
                                    backgroundColor = "#fff",
                                    borderColor = item.EventColor,
                                    done = item.Done,
                                    textColor = item.EventColor
                                };
                                eventList = eventList.Append(newArr4);
                            }
                        }

                        chk2 = true;

                        if (chk2 && StartDate.AddMonths(2).Month == EndDate.Month)
                        {
                            if (DateTime.TryParse(chkStr5, out DateTime startDateNew2))
                            {
                                item.StartDate = startDateNew2;
                            }
                            else
                            {
                                chk2 = false;
                            }

                            if (chk2)
                            {
                                if (DateTime.TryParse(chkStr6, out DateTime endDateNew2))
                                {
                                    item.EndDate = endDateNew2;
                                }
                                else
                                {
                                    chk2 = false;
                                }
                            }

                            if (chk2 && ((item.StartDate >= StartDate && item.EndDate <= EndDate) || (item.EndDate > StartDate && item.StartDate < StartDate) || (item.StartDate < EndDate && item.EndDate > EndDate)))
                            {
                                var newArr5 = new
                                {
                                    id = item.ID,
                                    title = " " + item.Account.AccountName + " : " + item.Title,
                                    start = item.StartDate.ToString("yyyy-MM-ddTHH:mm:ss"),
                                    end = item.EndDate.ToString("yyyy-MM-ddTHH:mm:ss"),
                                    allDay = item.IsAllDay,
                                    backgroundColor = "#fff",
                                    borderColor = item.EventColor,
                                    done = item.Done,
                                    textColor = item.EventColor
                                };
                                eventList = eventList.Append(newArr5);
                            }
                        }

                        break;
                }
            }
            var rows = eventList.ToArray();
            return Json(rows, JsonRequestBehavior.AllowGet);
        }

        [AjaxOnly]
        [HttpPost]
        public string ConvertLunnar(string solarDate)
        {
            DateTime solarDate1 = DateTime.Parse(solarDate);
            System.Globalization.KoreanLunisolarCalendar ksc = new System.Globalization.KoreanLunisolarCalendar();
            int year = ksc.GetYear(solarDate1);
            int month = ksc.GetMonth(solarDate1);
            int day = ksc.GetDayOfMonth(solarDate1);
            bool isLeapMonth;
            //윤달계산
            if (ksc.GetMonthsInYear(year) > 12)
            {
                int leapMonth = ksc.GetLeapMonth(year);
                if (month >= leapMonth)
                {
                    isLeapMonth = (month == leapMonth);
                    month--;
                }
            }
            string returnValue = "<span style='margin-left:5px;color:#aac0fc;font-size:11px;'>" + _Language.Get("음력") + "(" + month + "." + day + ")" + "</span>";
            return returnValue;
        }

        [AjaxOnly]
        [HttpPost]
        public string CheckHoliday(string checkDate)
        {
            string returnValue = "";
            checkDate = checkDate + " 01:00:00";
            DateTime chkDate = DateTime.Parse(checkDate);

            var scheduleHolidays = _scheduleDB.GetScheduleHolidayByToday(chkDate);
            if (scheduleHolidays.Count() == 0)
            {
                returnValue = "nothing";
            }
            else
            {
                foreach (var item in scheduleHolidays)
                {
                    if (item.HolidayType == 0 || item.HolidayType == 1)
                    {
                        returnValue = returnValue + "<span style='margin-left:5px;color:red;font-size:11px;'>" + item.HolidayName + "</span>";
                    }
                    else
                    {
                        returnValue = returnValue + "<span style='margin-left:5px;color:blue;font-size:11px;'>" + item.HolidayName + "</span>";
                    }
                }
            }
            return returnValue;
        }

        #region 대쉬보드UI
        [AjaxOnly]
        public ActionResult DashBoard()
        {
            return View();
        }

        [AjaxOnly]
        public ActionResult DashBoardScheduleList(int scheduleType, string selectStr)
        {
            //"회사[1]/부서[2]/개인[3]")]0전체

            if (string.IsNullOrEmpty(selectStr))
            {
                selectStr = DateTime.Now.ToString("yyyy-MM-dd");
            }

            string start = selectStr + " 00:00:01";
            string end = selectStr + " 23:59:59";
            DateTime StartDate = DateTime.Parse(start);
            DateTime EndDate = DateTime.Parse(end);

            var resourceEvents = _scheduleDB.GetEventList(scheduleType, _accountID, StartDate, EndDate);
            var repeatEvents = _scheduleDB.GetRepeatEvents(scheduleType, _accountID, StartDate, EndDate);
            var filters = CheckRepeatEvents(repeatEvents, StartDate, EndDate);
            foreach (var item in filters)
            {
                var chk = resourceEvents.Where(m => m.ID == item.ID).Any();
                if (!chk)
                {
                    resourceEvents.Add(item);
                }
            }

            return View(resourceEvents.OrderBy(m => m.StartDate.TimeOfDay).ToList());
        }

        private List<ScheduleReservation> CheckRepeatEvents(List<ScheduleReservation> repeatEvents, DateTime StartDate, DateTime EndDate)
        {

            List<ScheduleReservation> results = new List<ScheduleReservation>();
            foreach (var item in repeatEvents)
            {
                string chkStr1 = "";
                string chkStr2 = "";
                string chkStr3 = "";
                string chkStr4 = "";
                string chkStr5 = "";
                string chkStr6 = "";
                switch (item.RepeatType)
                {
                    case 1://매년반복
                        chkStr1 = StartDate.ToString("yyyy") + "-" + item.StartDate.ToString("MM-dd HH:mm:ss");
                        chkStr2 = StartDate.ToString("yyyy") + "-" + item.EndDate.ToString("MM-dd HH:mm:ss");

                        if (StartDate.Year != EndDate.Year)
                        {
                            chkStr3 = EndDate.ToString("yyyy") + "-" + item.StartDate.ToString("MM-dd HH:mm:ss");
                            chkStr4 = EndDate.ToString("yyyy") + "-" + item.EndDate.ToString("MM-dd HH:mm:ss");
                        }

                        bool chk = true;
                        if (DateTime.TryParse(chkStr1, out DateTime startDateNew))
                        {
                            item.StartDate = startDateNew;
                        }
                        else
                        {
                            chk = false;
                        }

                        if (chk)
                        {
                            if (DateTime.TryParse(chkStr2, out DateTime endDateNew))
                            {
                                item.EndDate = endDateNew;
                            }
                            else
                            {
                                chk = false;
                            }
                        }

                        if (chk && ((item.StartDate >= StartDate && item.EndDate <= EndDate) || (item.EndDate > StartDate && item.StartDate < StartDate) || (item.StartDate < EndDate && item.EndDate > EndDate)))
                        {

                            results.Add(item);
                        }

                        chk = true;

                        if (chk && StartDate.Year != EndDate.Year)
                        {
                            if (DateTime.TryParse(chkStr3, out DateTime startDateNew2))
                            {
                                item.StartDate = startDateNew2;
                            }
                            else
                            {
                                chk = false;
                            }

                            if (chk)
                            {
                                if (DateTime.TryParse(chkStr4, out DateTime endDateNew2))
                                {
                                    item.EndDate = endDateNew2;
                                }
                                else
                                {
                                    chk = false;
                                }
                            }

                            if (chk && ((item.StartDate >= StartDate && item.EndDate <= EndDate) || (item.EndDate > StartDate && item.StartDate < StartDate) || (item.StartDate < EndDate && item.EndDate > EndDate)))
                            {
                                results.Add(item);
                            }

                        }

                        break;
                    case 2://매월반복
                        chkStr1 = StartDate.ToString("yyyy-MM") + "-" + item.StartDate.ToString("dd HH:mm:ss");
                        chkStr2 = StartDate.ToString("yyyy-MM") + "-" + item.EndDate.ToString("dd HH:mm:ss");

                        if (StartDate.Month != EndDate.Month)
                        {
                            chkStr3 = StartDate.AddMonths(1).ToString("yyyy-MM") + "-" + item.StartDate.ToString("dd HH:mm:ss");
                            chkStr4 = StartDate.AddMonths(1).ToString("yyyy-MM") + "-" + item.EndDate.ToString("dd HH:mm:ss");
                        }

                        if (StartDate.AddMonths(2).Month == EndDate.Month)
                        {
                            chkStr5 = StartDate.AddMonths(2).ToString("yyyy-MM") + "-" + item.StartDate.ToString("dd HH:mm:ss");
                            chkStr6 = StartDate.AddMonths(2).ToString("yyyy-MM") + "-" + item.EndDate.ToString("dd HH:mm:ss");
                        }

                        bool chk2 = true;
                        if (DateTime.TryParse(chkStr1, out DateTime startDateNew5))
                        {
                            item.StartDate = startDateNew5;
                        }
                        else
                        {
                            chk2 = false;
                        }

                        if (chk2)
                        {
                            if (DateTime.TryParse(chkStr2, out DateTime endDateNew6))
                            {
                                item.EndDate = endDateNew6;
                            }
                            else
                            {
                                chk2 = false;
                            }
                        }

                        if (chk2 && ((item.StartDate >= StartDate && item.EndDate <= EndDate) || (item.EndDate > StartDate && item.StartDate < StartDate) || (item.StartDate < EndDate && item.EndDate > EndDate)))
                        {
                            results.Add(item);
                        }

                        chk2 = true;

                        if (chk2 && StartDate.Month != EndDate.Month)
                        {
                            if (DateTime.TryParse(chkStr3, out DateTime startDateNew2))
                            {
                                item.StartDate = startDateNew2;
                            }
                            else
                            {
                                chk2 = false;
                            }

                            if (chk2)
                            {
                                if (DateTime.TryParse(chkStr4, out DateTime endDateNew2))
                                {
                                    item.EndDate = endDateNew2;
                                }
                                else
                                {
                                    chk2 = false;
                                }
                            }

                            if (chk2 && ((item.StartDate >= StartDate && item.EndDate <= EndDate) || (item.EndDate > StartDate && item.StartDate < StartDate) || (item.StartDate < EndDate && item.EndDate > EndDate)))
                            {
                                results.Add(item);
                            }
                        }

                        chk2 = true;
                        if (chk2 && StartDate.AddMonths(2).Month == EndDate.Month)
                        {
                            if (DateTime.TryParse(chkStr5, out DateTime startDateNew2))
                            {
                                item.StartDate = startDateNew2;
                            }
                            else
                            {
                                chk2 = false;
                            }

                            if (chk2)
                            {
                                if (DateTime.TryParse(chkStr6, out DateTime endDateNew2))
                                {
                                    item.EndDate = endDateNew2;
                                }
                                else
                                {
                                    chk2 = false;
                                }
                            }

                            if (chk2 && ((item.StartDate >= StartDate && item.EndDate <= EndDate) || (item.EndDate > StartDate && item.StartDate < StartDate) || (item.StartDate < EndDate && item.EndDate > EndDate)))
                            {
                                results.Add(item);
                            }

                        }

                        break;
                }

            }




            return results;

        }
        #endregion


    }
}