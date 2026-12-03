using NGI.Common.Resources;
using NGI.Core.ViewModels;
using NGI.Core.WebInterfaces;
using NGI.Web.Filters;
using OpenPop.Pop3;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NGI.Web.Controllers
{
    [LoginCheck]
    public class MenuController : BaseController
    {
        private readonly IAccount _accountDB;
        private readonly IServiceMenu _menuDB;
        private readonly IServiceAuth _authDB;
        private readonly ISchedule _scheduleDB;
        private readonly IBoard _boardDB;
        private readonly IMessage _messageDB;
        private readonly ISurvey _surveyDB;
        private readonly IWebMail _mailDB;
        private readonly IWebMailManager _mailManagerDB;
        private readonly IApproval _approvalDB;

        public MenuController(IServiceMenu menuDB, IAccount accountDB, IServiceAuth authDB, ISchedule scheduleDB, IBoard boardDB, IMessage messageDB, ISurvey surveyDB, IWebMail mailDB, IWebMailManager mailManagerDB, IApproval approvalDB)
        {
            _menuDB = menuDB;
            _accountDB = accountDB;
            _authDB = authDB;
            _scheduleDB = scheduleDB;
            _boardDB = boardDB;
            _messageDB = messageDB;
            _surveyDB = surveyDB;
            _mailDB = mailDB;
            _mailManagerDB = mailManagerDB;
            _approvalDB = approvalDB;
        }

        #region 메뉴뷰들
        [AjaxOnly]
        public ActionResult WindowMenu()
        {
            var myMenus = _menuDB.GetMyMenusAll(_accountID);
            ViewBag.MyMenus = myMenus;
            var account = _accountDB.GetAccountByCode(_accountID);
            ViewBag.Account = account;
            return View();
        }

        [AjaxOnly]
        public ActionResult WindowLeftMenu()
        {
            var account = _accountDB.GetAccountByCode(_accountID);
            return View(account);
        }

        [AjaxOnly]
        public ActionResult TopMenuList()
        {
            var menus = _menuDB.GetTopMenus();
            var menuIDs = menus.Select(m => m.ID).ToList();
            var chkList = _menuDB.GetChildExistChkList(menuIDs);
            ViewBag.ChildExistChkList = chkList;
            var authMenus = _menuDB.GetGroupAuthByAccountCode(_accountID);
            ViewBag.AuthMenus = authMenus;

            return View(menus);
        }

        [AjaxOnly]
        public ActionResult SubMenuList(int menuID)
        {
            var menus = _menuDB.GetSubMenus(menuID);
            var menuIDs = menus.Select(m => m.ID).ToList();
            var chkList = _menuDB.GetChildExistChkList(menuIDs);
            ViewBag.ChildExistChkList = chkList;

            var authMenus = _menuDB.GetGroupAuthByAccountCode(_accountID);
            ViewBag.AuthMenus = authMenus;

            return View(menus);
        }
        #endregion


        [AjaxOnly]
        public ActionResult PullInfomation()
        {
            //권한을 체크해야함 : 웹메일[8],스케쥴[10],전자결재[7], 게시판[9], 쪽지[14], 설문조사[15]
            var authMenus = _menuDB.GetGroupAuthByAccountCode(_accountID);
            List<PullInfomationVM> vms = new List<PullInfomationVM>();

            //전자결재[7] 카운터 : 내 결재함에 존재하는 전자결재 문서 카운트 => 대결 포함
            var chkApprovalAuth = authMenus.Where(m => m.MenuID == 7).FirstOrDefault();
            PullInfomationVM avm = new PullInfomationVM
            {
                MenuID = 7,
                Counter = 0,
                CheckAuth = false
            };
            if (chkApprovalAuth != null)
            {
                avm.Counter = CountNotConfirmApproval();
                avm.CheckAuth = true;
                avm.MenuLink = "/" + chkApprovalAuth.Menu.ControllerName + "/" + chkApprovalAuth.Menu.ActionName;
                avm.MenuName = chkApprovalAuth.Menu.MenuName;
            }
            vms.Add(avm);

            //웹메일[8] 카운터 : 읽지않음 메일 카운트
            var chkWebMailAuth = authMenus.Where(m => m.MenuID == 8).FirstOrDefault();
            PullInfomationVM wvm = new PullInfomationVM
            {
                MenuID = 8,
                Counter = 0,
                CheckAuth = false
            };
            if (chkWebMailAuth != null)
            {
                wvm.Counter = CountNotReadWebMail();
                wvm.CheckAuth = true;

                string countStr = GetCountReceiveMail();
                List<PushVM> pms = new List<PushVM>();
                if (countStr != "fail")
                {
                    int count = Convert.ToInt32(countStr);
                    if (count > 0)
                    {
                        PushVM pm = new PushVM
                        {
                            Title = _Language.Get("메일서버에서 받을 메일") + " : " + count + _Language.Get("건"),
                            Content = _Language.Get("받을 메일이") + "<span style='font-weight:bold;' class='text-danger'>" + count + "</span>" + _Language.Get("건 있습니다") + "</br>" + _Language.Get("웹메일에서 메일받기를 클릭하세요")
                        };
                        pms.Add(pm);
                        wvm.PushVM = pms;
                    }
                }

                //회사용량 Push : 웹메일관리 메뉴에 접근 가능한자(그룹), 마스트 계정인 경우 용량 체크해서 오버시 푸쉬
                var companyPush = GetPushCompanyWebMailLimitCapacity();
                if (companyPush != null)
                {
                    pms.Add(companyPush);
                }
                //개인용량 Push : 용량 체크해서 오버시 푸쉬
                var accountPush = GetPushWebMailLimitCapacity();
                if (accountPush != null)
                {
                    pms.Add(accountPush);
                }

                wvm.MenuLink = "/" + chkWebMailAuth.Menu.ControllerName + "/" + chkWebMailAuth.Menu.ActionName;
                wvm.MenuName = chkWebMailAuth.Menu.MenuName;
            }
            vms.Add(wvm);
            //오늘의 스케쥴[10] 카운터 , 알림 체크 => 5분전 이내인 것 모두
            var chkScheduleAuth = authMenus.Where(m => m.MenuID == 10).FirstOrDefault();
            PullInfomationVM svm = new PullInfomationVM
            {
                MenuID = 10,
                Counter = 0,
                CheckAuth = false
            };

            if (chkScheduleAuth != null)
            {
                svm.Counter = CountScheduleToDay();
                svm.CheckAuth = true;
                svm.PushVM = PushEventsSchedule();
                svm.MenuLink = "/" + chkScheduleAuth.Menu.ControllerName + "/" + chkScheduleAuth.Menu.ActionName;
                svm.MenuName = chkScheduleAuth.Menu.MenuName;
            }
            vms.Add(svm);
            //게시판[9] => 읽지않은 내가 접근할 수 있는 게시판의 글수, 공지포함
            var chkBoardAuth = authMenus.Where(m => m.MenuID == 9).FirstOrDefault();
            PullInfomationVM bvm = new PullInfomationVM
            {
                MenuID = 9,
                Counter = 0,
                CheckAuth = false
            };
            if (chkBoardAuth != null)
            {
                bvm.Counter = CountNotReadPost();
                bvm.CheckAuth = true;
                bvm.MenuLink = "/" + chkBoardAuth.Menu.ControllerName + "/" + chkBoardAuth.Menu.ActionName;
                bvm.MenuName = chkBoardAuth.Menu.MenuName;
            }
            vms.Add(bvm);

            //쪽지[14] => 읽지않은 받은쪽지 수
            var chkMessageAuth = authMenus.Where(m => m.MenuID == 14).FirstOrDefault();
            PullInfomationVM mvm = new PullInfomationVM
            {
                MenuID = 14,
                Counter = 0,
                CheckAuth = false
            };
            if (chkMessageAuth != null)
            {
                mvm.Counter = CountNotReadMessage();
                mvm.CheckAuth = true;
                mvm.MenuLink = "/" + chkMessageAuth.Menu.ControllerName + "/" + chkMessageAuth.Menu.ActionName;
                mvm.MenuName = chkMessageAuth.Menu.MenuName;
            }
            vms.Add(mvm);
            //설문조사[15] => 참여하지 않은 설문조사 건수
            var chkSurveyAuth = authMenus.Where(m => m.MenuID == 15).FirstOrDefault();
            PullInfomationVM suvm = new PullInfomationVM
            {
                MenuID = 15,
                Counter = 0,
                CheckAuth = false
            };
            if (chkSurveyAuth != null)
            {
                suvm.Counter = CountNotParticipateSurvey();
                suvm.CheckAuth = true;
                suvm.MenuLink = "/" + chkSurveyAuth.Menu.ControllerName + "/" + chkSurveyAuth.Menu.ActionName;
                suvm.MenuName = chkSurveyAuth.Menu.MenuName;
            }
            vms.Add(suvm);

            return View(vms);
        }

        #region pull Information 메서드들
        private PushVM GetPushWebMailLimitCapacity()
        {
            PushVM pv = null;
            var am = _mailDB.GetAccountMailByAccountID(_accountID);
            if (am != null)
            {
                int lc = 1;
                if (am != null)
                {
                    lc = am.LimitedCapacity;
                }
                //설정된 값이 없으면 1GB 기본
                long maxStorage = 1073741824;//1GB
                if (lc > 0)
                {
                    maxStorage = lc * maxStorage;
                }
                long useStorage = UseMailStorage();
                int usePercentage = (int)(useStorage / (maxStorage / 100));
                if (am.NotificationCapacity < usePercentage)
                {
                    int counter = 0;
                    decimal number = (decimal)useStorage;
                    while (Math.Round(number / 1024) >= 1)
                    {
                        number = number / 1024;
                        counter++;
                    }

                    string[] suffixes = { "Bytes", "KB", "MB", "GB", "TB", "PB" };
                    string mailSize = string.Format("{0:n1} {1}", number, suffixes[counter]);

                    pv = new PushVM
                    {
                        Title = _Language.Get("웹메일용량을 체크 하세요"),
                        Content = _Language.Get("전체 용량") + ":" + lc.ToString() + "GB" + "<br/>" + _Language.Get("현재 사용량") + ":" + mailSize
                    };
                }
            }
            return pv;
        }
        private long UseMailStorage()
        {
            long useStorage = 0;
            string ChkfolderPath = Server.MapPath("~/UploadResource/WebMail/WebMail_" + _accountID);
            bool exists_SubFolder = Directory.Exists(ChkfolderPath);
            if (!exists_SubFolder)
            {
                Directory.CreateDirectory(ChkfolderPath);
            }

            DirectoryInfo dir = new DirectoryInfo(ChkfolderPath);
            useStorage = dir.EnumerateFiles("*.*", SearchOption.AllDirectories).Sum(fi => fi.Length);
            return useStorage;
        }
        private PushVM GetPushCompanyWebMailLimitCapacity()
        {
            PushVM pv = null;
            //21 웹메일관리 메뉴ID
            var chk = _authDB.CheckAuthWindow(21, _accountID);
            if (chk)
            {
                var companyMail = _mailManagerDB.GetCompanyMailByCode();
                int cc = 100;
                if (companyMail != null)
                {
                    cc = companyMail.LimitedCapacity;
                }
                long companyMaxStorage = 1073741824;//1GB
                if (cc > 0)
                {
                    companyMaxStorage = cc * companyMaxStorage;
                }
                long useCompanyStorage = UseMailCompanyStorage();//UseMailCompanyStorage();
                int usePercentage = (int)(useCompanyStorage / (companyMaxStorage / 100));
                if (companyMail.NotificationCapacity < usePercentage)
                {
                    int counter = 0;
                    decimal number = (decimal)useCompanyStorage;
                    while (Math.Round(number / 1024) >= 1)
                    {
                        number = number / 1024;
                        counter++;
                    }

                    string[] suffixes = { "Bytes", "KB", "MB", "GB", "TB", "PB" };
                    string mailSize = string.Format("{0:n1} {1}", number, suffixes[counter]);

                    pv = new PushVM
                    {
                        Title = _Language.Get("회사메일용량을 체크 하세요"),
                        Content = _Language.Get("전체 용량") + ":" + cc.ToString() + " GB <br/>" + _Language.Get("현재 사용량") + ":" + mailSize
                    };
                }

            }
            return pv;
        }

        private long UseMailCompanyStorage()
        {
            long useStorage = 0;
            string ChkfolderPath = Server.MapPath("~/UploadResource/WebMail");
            bool exists_SubFolder = Directory.Exists(ChkfolderPath);
            if (!exists_SubFolder)
            {
                Directory.CreateDirectory(ChkfolderPath);
            }

            DirectoryInfo dir = new DirectoryInfo(ChkfolderPath);
            useStorage = dir.EnumerateFiles("*.*", SearchOption.AllDirectories).Sum(fi => fi.Length);
            return useStorage;
        }
        private string GetCountReceiveMail()
        {
            string result = "fail";
            int count = 0;
            var ac = _mailDB.GetAccountMailByAccountID(_accountID);
            if (!string.IsNullOrEmpty(ac.Password))
            {
                var cmt = _mailManagerDB.GetCompanyMailTypeByCompanyCode();
                try
                {
                    //using (Pop3Client client = new Pop3Client())
                    //{
                    //    string emailAccount = ac.Account.Email;
                    //    if (!cmt.AccountType)
                    //    {
                    //        var arr = emailAccount.Split('@');
                    //        emailAccount = arr[0];
                    //    }

                    //    client.Connect(cmt.POPDomain, cmt.ReceivePort, cmt.IsSSL);//useSsl
                    //    client.Authenticate(emailAccount, ac.Password, AuthenticationMethod.UsernameAndPassword); //서버인증
                    //    count = client.GetMessageCount(); //받은메일의 메시지 개수
                    //    client.Disconnect();
                    //}
                    result = count.ToString();
                }
                catch
                {
                    result = "fail";
                }
            }

            return result;
        }

        private int CountNotReadWebMail()
        {
            int count = 0;
            count = _mailDB.GetCountNotReadWebMail(_accountID);
            return count;
        }

        public int CountNotParticipateSurvey()
        {
            int count = 0;
            count = _surveyDB.GetCountNotParticipateSurvey(_accountID);
            return count;
        }

        private int CountNotReadMessage()
        {
            int count = 0;
            count = _messageDB.GetCountNotReadMessage(_accountID);
            return count;
        }

        private int CountNotConfirmApproval()
        {
            int count = 0;
            count = _approvalDB.GetApprovalMyBoxCount(_accountID);//내 결재함 카운트
            return count;
        }
        private int CountNotReadPost()
        {
            int count = 0;
            count = _boardDB.GetCountNotReadPost(_accountID);
            return count;
        }

        private List<PushVM> PushEventsSchedule()
        {
            List<PushVM> eventList = new List<PushVM>();
            var toDay = DateTime.Now;
            var StartDate = toDay;//현재시간
            var EndDate = toDay.AddMinutes(5);//5분후

            var resourceEvents = _scheduleDB.GetAlertEventList(_accountID, StartDate, EndDate);
            var lists = from e in resourceEvents
                        select new PushVM
                        {
                            Title = e.StartDate.ToString("yyyy.MM.dd HH:mm") + "~" + e.EndDate.ToString("yyyy.MM.dd HH:mm"),
                            Content = e.Title
                        };
            eventList = lists.ToList();
            return eventList;
        }
        private int CountScheduleToDay()
        {
            int result = 0;
            var toDay = DateTime.Now;
            string startDayStr = toDay.ToString("yyyy-MM-dd 00:00");
            string endDayStr = toDay.ToString("yyyy-MM-dd 23:59");
            var StartDate = Convert.ToDateTime(startDayStr);
            var EndDate = Convert.ToDateTime(endDayStr);
            result = _scheduleDB.GetCountScheduleToDay(_accountID, StartDate, EndDate);
            return result;
        }
        #endregion

        [AjaxOnly]
        public ActionResult Clear()
        {
            return View();
        }
    }
}