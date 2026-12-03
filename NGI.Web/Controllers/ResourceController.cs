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
    public class ResourceController : BaseController
    {
        private readonly IServiceAuth _authDB;
        private readonly IResourceTarget _resourceDB;
        private readonly IScheduleManager _scheduleManagerDB;
        private readonly IResourceManager _resourceManagerDB;

        public ResourceController(IServiceAuth authDB, IResourceTarget resourceDB, IResourceManager resourceManagerDB, IScheduleManager scheduleManagerDB)
        {
            _authDB = authDB;
            _resourceDB = resourceDB;
            _scheduleManagerDB = scheduleManagerDB;
            _resourceManagerDB = resourceManagerDB;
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
            int firstTypeID = _resourceManagerDB.GetFirstResourceID("Use");
            ViewBag.FirstTypeID = firstTypeID;
            int firstID = _resourceDB.GetFirstResourceID(firstTypeID);
            ViewBag.FirstID = firstID;
            ViewBag.MenuAuth = CheckAuth("Index");
            return View();
        }

        [AjaxOnly]
        public ActionResult ResourceTypeList()
        {
            var rts = _resourceDB.GetResourceTypeUseAll();
            return View(rts);
        }

        [AjaxOnly]
        public ActionResult ResourceList(int resourceTypeID)
        {
            var rts = _resourceDB.GetResourceTargetsByResourceTypeCode(resourceTypeID);
            return View(rts);
        }

        [AjaxOnly]
        public ActionResult ResourceSchaduleList(int resourceID)
        {
            //설정된 모든 휴일값 가져가기
            var holidays = _scheduleManagerDB.GetScheduleHolidayAll();
            ViewBag.Holidays = holidays;

            var resource = _resourceManagerDB.GetResourceTargetByCode(resourceID);
            ViewBag.Resource = resource;
            return View();
        }

        [AjaxOnly]
        public ActionResult ResourceDetailView(int resourceID)
        {
            var resource = _resourceManagerDB.GetResourceTargetByCode(resourceID);
            return View(resource);
        }

        [AjaxOnly]
        public ActionResult ResourceSchadule(int resourceID, int? reservationID, string startDate, string endDate)
        {
            ResourceReservation rr = new ResourceReservation
            {
                AccountID = _accountID,
                ResourceTargetID = resourceID
            };

            if (reservationID != null)
            {
                int rID = (Int32)reservationID;
                rr = _resourceDB.GetResourceReservatonByCode(rID);

                if (!string.IsNullOrEmpty(startDate))
                {
                    rr.StartDate = Convert.ToDateTime(startDate);
                }

                if (!string.IsNullOrEmpty(endDate))
                {
                    rr.EndDate = Convert.ToDateTime(endDate);
                }

            }
            else
            {
                var toDay = DateTime.Now;
                string startDayStr = toDay.ToString("yyyy-MM-dd 00:00");
                string endDayStr = toDay.ToString("yyyy-MM-dd 23:59");
                if (string.IsNullOrEmpty(startDate))
                {
                    rr.StartDate = Convert.ToDateTime(startDayStr);
                }
                else
                {
                    rr.StartDate = Convert.ToDateTime(startDate);
                }

                if (string.IsNullOrEmpty(endDate))
                {
                    rr.EndDate = Convert.ToDateTime(endDayStr);
                }
                else
                {
                    rr.EndDate = Convert.ToDateTime(endDate);
                }
            }

            var resource = _resourceManagerDB.GetResourceTargetByCode(resourceID);
            ViewBag.Resource = resource;
            return View(rr);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.생성, DirectObject = (int)ServiceDirectObject.자원예약)]
        public ActionResult ResourceSchadule(ResourceReservation rr)
        {
            if (ModelState.IsValid)
            {

                if (rr.StartDate < rr.EndDate)
                {
                    if (rr.StartDate.Date.ToString("yyyy-MM-dd") == rr.EndDate.Date.ToString("yyyy-MM-dd") && rr.StartDate.Hour == 0 && rr.StartDate.Minute == 0 && rr.EndDate.Hour == 23 && rr.EndDate.Minute == 59)
                    {
                        rr.IsAllDay = true;
                    }
                    else
                    {
                        rr.IsAllDay = false;
                    }

                    //저장인 경우
                    if (rr.ID == 0)
                    {
                        bool chk = _resourceDB.CheckDuplicateSchadule(rr.ResourceTargetID, rr.StartDate, rr.EndDate);
                        if (chk)
                        {
                            ModelState.AddModelError("Title", _Language.Get("이미 다른 예약정보가 있습니다"));
                        }
                        else
                        {
                            _resourceDB.AddResourceReservation(rr, true, _accountID);
                            string s = "resourceReloadCalendar('" + _Language.Get("자원예약이 등록되었습니다") + "');";
                            return JavaScript(s);
                        }
                    }
                    else
                    {
                        //수정인 경우
                        bool chk = _resourceDB.CheckDuplicateSchaduleForEdit(rr.ID, rr.ResourceTargetID, rr.StartDate, rr.EndDate);
                        if (chk)
                        {
                            ModelState.AddModelError("Title", _Language.Get("이미 다른 예약정보가 있습니다"));
                        }
                        else
                        {
                            _resourceDB.EditResourceReservation(rr, true, _accountID);
                            string s = "resourceReloadCalendar('" + _Language.Get("자원예약이 수정되었습니다") + "');";
                            return JavaScript(s);
                        }
                    }
                }
                else
                {
                    ModelState.AddModelError("StartDate", _Language.Get("날짜값을 체크하세요"));
                    ModelState.AddModelError("EndDate", _Language.Get("날짜값을 체크하세요"));
                }
            }

            var resource = _resourceManagerDB.GetResourceTargetByCode(rr.ResourceTargetID);
            ViewBag.Resource = resource;

            return View(rr);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.삭제, DirectObject = (int)ServiceDirectObject.자원예약)]
        public string ResourceDeleteSchadule(int reservationID)
        {
            string result = "fail";
            _resourceDB.DeleteResourceReservation(reservationID, true, _accountID);
            result = "success";
            return result;
        }


        [AjaxOnly]
        public JsonResult GetEventList(int resourceID, string start, string end)
        {
            start = start + " 00:00:01";
            end = end + " 23:59:59";
            DateTime StartDate = DateTime.Parse(start);
            DateTime EndDate = DateTime.Parse(end);
            var resourceEvents = _resourceDB.GetResourceReservatonsByResourceCode(resourceID, StartDate, EndDate);
            var eventList = from e in resourceEvents
                            select new
                            {
                                id = e.ID,
                                title = " " + e.Account.AccountName + " : " + e.Title,
                                start = e.StartDate.ToString("yyyy-MM-ddTHH:mm:ss"),
                                end = e.EndDate.ToString("yyyy-MM-ddTHH:mm:ss"),
                                allDay = e.IsAllDay,
                                backgroundColor = "#fff",
                                borderColor = "#e87c87",
                                textColor = "#e87c87"
                            };
            var rows = eventList.ToArray();
            return Json(rows, JsonRequestBehavior.AllowGet);
        }


        #region 대쉬보드UI
        [AjaxOnly]
        public ActionResult DashBoard()
        {
            return View();
        }

        [AjaxOnly]
        public ActionResult DashBoardReservationList()
        {
            var toDay = DateTime.Now.ToString("yyyy-MM-dd");
            string start = toDay + " 00:00:01";
            string end = toDay + " 23:59:59";
            DateTime StartDate = DateTime.Parse(start);
            DateTime EndDate = DateTime.Parse(end);
            var resourceEvents = _resourceDB.GetResourceReservatons(StartDate, EndDate);

            return View(resourceEvents);
        }
        #endregion


    }
}