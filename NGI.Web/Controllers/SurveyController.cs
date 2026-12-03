using NGI.Common.Enums;
using NGI.Core.WebInterfaces;
using NGI.Web.Filters;
using PagedList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NGI.Web.Controllers
{
    [LoginCheck]
    public class SurveyController : BaseController
    {
        private readonly IServiceAuth _authDB;
        private readonly ISurveyManager _surveyManagerDB;
        private readonly ISurvey _surveyDB;
        public SurveyController(IServiceAuth authDB, ISurveyManager surveyManagerDB, ISurvey surveyDB)
        {
            _authDB = authDB;
            _surveyManagerDB = surveyManagerDB;
            _surveyDB = surveyDB;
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
            CheckSurveyStateFlag();//계속해서 기간만료된 것 체크
            ViewBag.MenuAuth = CheckAuth("Index");
            //설문중인 설문지 이고 내가 설문대상인 설문지중 또는 내가 열람자인 모든설문지 정렬은 최신순
            ViewBag.FirstSurveyID = _surveyDB.GetFirstSurveyID(_accountID);
            return View();
        }

        [AjaxOnly]
        public ActionResult SurveyList(int? page, int? stateFlag, string searchStr)
        {
            if (page == null || page == 0) { page = 1; }
            ViewBag.page = page;

            //설문중인 설문지 이고 내가 설문대상인 설문지중 또는 내가 열람자인 모든설문지 정렬은 최신순
            var surveies = _surveyDB.GetSurveyUseAll(_accountID);
            if (!string.IsNullOrEmpty(searchStr))
            {
                surveies = surveies.Where(m => m.Subject.Contains(searchStr) || m.SurveyDesc.Contains(searchStr));
            }
            ViewBag.SearchStr = searchStr;

            if (stateFlag != null && stateFlag != 0)
            {
                bool chk = false;
                if (stateFlag == 1)
                {
                    chk = true;
                }
                surveies = surveies.Where(m => m.StateFlag == chk);
            }
            ViewBag.StateFlag = stateFlag;

            int totalCount = surveies.Count();
            ViewBag.totalCount = totalCount;
            int pageSize = 15; // (pageCount ?? 10);
            int pageNumber = (page ?? 1);
            int maxPage = (totalCount / pageSize) + (totalCount % pageSize > 0 ? 1 : 0);
            ViewBag.MaxPage = maxPage;

            return View(surveies.ToPagedList(pageNumber, pageSize));
        }

        [AjaxOnly]
        public ActionResult SurveyInfomationTab(int surveyID)
        {
            var survey = _surveyManagerDB.GetSurveyByCode(surveyID);
            return View(survey);
        }

        [AjaxOnly]
        public ActionResult SurveyQuestionTab(int surveyID)
        {
            ViewBag.SurveyID = surveyID;
            var surveyAccount = _surveyDB.GetSurveyAccounBySurveyCodeAndAccountCode(surveyID, _accountID);
            ViewBag.SurveyAccount = surveyAccount;
            var questions = _surveyManagerDB.GetSurveyQuestionBySurveyCode(surveyID);
            return View(questions);
        }

        [AjaxOnly]
        public ActionResult SurveyResultTab(int surveyID)
        {
            bool readChk = _surveyDB.CheckReadingSurvey(surveyID, _accountID);
            ViewBag.ReadChk = readChk;
            var survey = _surveyManagerDB.GetSurveyByCode(surveyID);
            return View(survey);
        }

        [AjaxOnly]
        public ActionResult SurveyExampleAnswerList(int surveyID, int surveyExampleID)
        {
            bool isAnonymous = _surveyManagerDB.GetSurveyByCode(surveyID).IsAnonymous;
            ViewBag.IsAnonymous = isAnonymous;
            var surveyExample = _surveyDB.GetSurveyExampleByCode(surveyExampleID);
            ViewBag.SurveyExample = surveyExample;
            var surveyAnswers = _surveyDB.GetSurveyAnswersBySurveyExampleCode(surveyExampleID);
            return View(surveyAnswers);
        }


        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.설문조사)]
        public void SaveSubjectiveAnswer(int surveyQuestionID, string answer)
        {
            _surveyDB.AddAfterCheckSurveySubjectiveAnswer(surveyQuestionID, _accountID, answer, true);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.설문조사)]
        public void SaveAnswer(int surveyID, int exampleID, string subjectiveAnswer)
        {
            _surveyDB.AddAfterCheckSurveyAnswer(surveyID, exampleID, _accountID, subjectiveAnswer, true);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.시행, DirectObject = (int)ServiceDirectObject.설문조사)]
        public void SendSurvey(int surveyID)
        {
            _surveyDB.SendSurvey(surveyID, _accountID, true);
        }
        private void CheckSurveyStateFlag()
        {
            _surveyDB.CheckSurveyStateFlag();//설문지의 기간을 체크해서 만료된 것들을 자동종료처리한다.
        }
    }
}