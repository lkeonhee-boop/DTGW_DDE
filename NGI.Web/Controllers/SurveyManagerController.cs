using NGI.Common.Enums;
using NGI.Core.Models;
using NGI.Core.WebInterfaces;
using NGI.Web.Filters;
using PagedList;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NGI.Web.Controllers
{
    [LoginCheck]
    public class SurveyManagerController : BaseController
    {
        private readonly ISurveyManager _surveyDB;
        private readonly IServiceAuth _authDB;
        private readonly IAccount _accountDB;
        public SurveyManagerController(IServiceAuth authDB, ISurveyManager surveyDB, IAccount accountDB)
        {
            _surveyDB = surveyDB;
            _accountDB = accountDB;
            _authDB = authDB;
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
            var firstID = _surveyDB.GetFirstSurveyID("All");// All/Use
            ViewBag.FirstID = firstID;
            return View();
        }

        [AjaxOnly]
        public ActionResult SurveyList(int? page, int? stateFlag, string searchStr)
        {
            if (page == null || page == 0) { page = 1; }
            ViewBag.page = page;
            ViewBag.StateFlag = stateFlag;
            ViewBag.SearchStr = searchStr;
            var surveies = _surveyDB.GetSurveyAll();

            if (stateFlag != null && stateFlag != 0)
            {
                if (stateFlag == 1)
                {
                    surveies = surveies.Where(m => m.StateFlag);//진행중
                }
                else
                {
                    surveies = surveies.Where(m => !m.StateFlag);
                }
            }

            if (!string.IsNullOrEmpty(searchStr))
            {
                surveies = surveies.Where(m => m.Subject.Contains(searchStr));
            }

            //전체직원 : 옵저버계정 제외 한 카운트 필요, 전체직원 대상인 경우 참여인원/전체직원,   참여인원/선택직원 표시에 필요함
            int totalParticipateCount = 0;
            totalParticipateCount = _accountDB.GetUseAccountCount();
            ViewBag.TotalParticipateCount = totalParticipateCount;

            int totalCount = surveies.Count();
            ViewBag.totalCount = totalCount;

            int pageSize = 10;//(pageCount ?? 5);
            int pageNumber = (page ?? 1);
            int maxPage = (totalCount / pageSize) + (totalCount % pageSize > 0 ? 1 : 0);
            ViewBag.MaxPage = maxPage;

            return View(surveies.ToPagedList(pageNumber, pageSize));
        }

        [AjaxOnly]
        public ActionResult SurveyQuestionList(int surveyID)
        {
            ViewBag.MenuAuth = CheckAuth("Index");//정렬수정시 필요
            var questions = _surveyDB.GetSurveyQuestionBySurveyCode(surveyID);
            ViewBag.SurveyID = surveyID;
            return View(questions);
        }

        [AjaxOnly]
        public ActionResult SurveyInfomation(int surveyID, int viewFlag)
        {
            ViewBag.ViewFlag = viewFlag;
            var survey = _surveyDB.GetSurveyByCode(surveyID);
            return View(survey);
        }

        [AjaxOnly]
        public ActionResult SurveyInfomationDetail(int surveyID)
        {
            ViewBag.MenuAuth = CheckAuth("Index");//첨부파일 삭제시 필요
            var survey = _surveyDB.GetSurveyByCode(surveyID);
            return View(survey);
        }

        [AjaxOnly]
        public ActionResult QuestionManager(int surveyID)
        {
            ViewBag.MenuAuth = CheckAuth("Index");
            ViewBag.SurveyID = surveyID;
            return View();
        }

        [ValidateInput(false)]
        [AjaxOnly]
        [ValidateAntiForgeryToken]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.생성, DirectObject = (int)ServiceDirectObject.설문조사관리)]
        public ActionResult QuestionManager(SurveyQuestion sq, string[] Example, bool[] IsSubjectiveExample)
        {
            ViewBag.MenuAuth = CheckAuth("Index");
            ViewBag.SurveyID = sq.SurveyID;
            sq.OrderNo = _surveyDB.GetSurveyQuestionMaxOrderNo(sq.SurveyID);
            _surveyDB.AddSurveyQuestion(sq, true, _accountID);
            if (!sq.IsSubjectiveQuestion)
            {
                List<SurveyExample> seList = new List<SurveyExample>();
                for (var i = 0; i < Example.Length; i++)
                {
                    SurveyExample se = new SurveyExample
                    {
                        SurveyQuestionID = sq.ID,
                        Example = Example[i],
                        IsSubjectiveExample = IsSubjectiveExample[i],
                        OrderNo = i + 1
                    };
                    seList.Add(se);
                }
                _surveyDB.AddSurveyExamples(seList, true, _accountID);
            }
            return View();
        }

        [AjaxOnly]
        public ActionResult QuestionList(int surveyID)
        {
            ViewBag.MenuAuth = CheckAuth("Index");
            var questions = _surveyDB.GetSurveyQuestionsBySurveyCode(surveyID);
            return View(questions);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.설문조사관리)]
        public string DeleteSurveyQuestion(int surveyQuestionID)
        {
            string result = "fail";
            _surveyDB.DeleteSurveyQuestion(surveyQuestionID, true, _accountID);
            result = "success";
            return result;
        }

        #region 설문지 CUD
        [AjaxOnly]
        public ActionResult CreateSurvey()
        {
            Survey survey = new Survey
            {
                AccountID = _accountID,
                StateFlag = true,
                IsParticipateAll = true,
                IsOpenView = true,
                IsAnonymous = false
            };
            return View(survey);
        }

        [ValidateInput(false)]
        [AjaxOnly]
        [ValidateAntiForgeryToken]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.생성, DirectObject = (int)ServiceDirectObject.설문조사관리)]
        public ActionResult CreateSurvey(Survey survey)
        {
            if (ModelState.IsValid)
            {
                var toDay = DateTime.Now;
                survey.RegDate = toDay;
                survey.StartDate = Convert.ToDateTime(survey.StartDate.ToShortDateString() + " 00:00:01");
                survey.EndDate = Convert.ToDateTime(survey.EndDate.ToShortDateString() + " 23:59:59");
                if (survey.IsParticipateAll)
                {
                    var accounts = _accountDB.GetAccountUseAll();
                    foreach (var account in accounts)
                    {
                        SurveyAccount sa = new SurveyAccount
                        {
                            AccountID = account.ID,
                            IsParticipate = false
                        };
                        survey.SurveyAccount.Add(sa);
                    }
                }

                _surveyDB.AddSurvey(survey, true, _accountID);
                string s = "checkFileUploader('" + survey.ID + "');";
                return JavaScript(s);
            }
            return View(survey);
        }

        [AjaxOnly]
        public ActionResult EditSurvey(int surveyID)
        {
            var survey = _surveyDB.GetSurveyByCode(surveyID);
            return View(survey);
        }

        [ValidateInput(false)]
        [AjaxOnly]
        [ValidateAntiForgeryToken]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.설문조사관리)]
        public ActionResult EditSurvey(Survey survey)
        {
            if (ModelState.IsValid)
            {
                survey.StartDate = Convert.ToDateTime(survey.StartDate.ToShortDateString() + " 00:00:01");
                survey.EndDate = Convert.ToDateTime(survey.EndDate.ToShortDateString() + " 23:59:59");
                _surveyDB.EditSurvey(survey, true, _accountID);
                string s = "checkFileUploader('" + survey.ID + "');";
                return JavaScript(s);
            }
            return View(survey);
        }


        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.삭제, DirectObject = (int)ServiceDirectObject.설문조사관리)]
        public int DeleteSurvey(int surveyID)
        {
            int firstID = 0;
            firstID = _surveyDB.DeleteSurveyByCode(surveyID, true, _accountID);

            string folderPath = Server.MapPath("~/UploadResource/Survey/Survey_" + surveyID);
            bool existFolder = Directory.Exists(folderPath);
            if (existFolder)
            {
                Directory.Delete(folderPath, true);
            }

            return firstID;
        }
        #endregion

        #region 설문정렬변경/설문문항 정렬변경
        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.설문조사관리)]
        public void ChangeSortingSurveyQuestion(int currentID, int newOrderNo)
        {
            _surveyDB.ChangeSortingSurveyQuestion(currentID, newOrderNo, true, _accountID);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.설문조사관리)]
        public void ChangeSortingSurveyExample(int currentID, int newOrderNo)
        {
            _surveyDB.ChangeSortingSurveyExample(currentID, newOrderNo, true, _accountID);

        }
        #endregion
        #region 옵션변경에 따른 뷰들
        [AjaxOnly]
        public ActionResult SurveyUseAccountView(int surveyID)
        {
            var accounts = _surveyDB.GetSurveyAccounsBySurveyCode(surveyID);
            return View(accounts);
        }
        [AjaxOnly]
        public ActionResult SurveyReadingAccountView(int surveyID)
        {
            var accounts = _surveyDB.GetSurveyViewAccounsBySurveyCode(surveyID);
            return View(accounts);
        }
        #endregion
        #region 옵션변경
        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.설문조사관리)]
        public string ChangeSurveyViewOpen(int surveyID, bool isOpenView)
        {
            string result = "fail";
            _surveyDB.ChangeSurveyViewOpen(surveyID, isOpenView, true, _accountID);
            result = "success";
            return result;
        }
        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.설문조사관리)]
        public string ChangeParticipateAccount(int surveyID, bool isParticipateAll)
        {
            string result = "fail";
            _surveyDB.ChangeParticipateAccount(surveyID, isParticipateAll, true, _accountID);
            result = "success";
            return result;
        }
        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.설문조사관리)]
        public void ChangeSurveyReadingAccounts(int surveyID, int[] idKey)
        {
            _surveyDB.ChangeSurveyReadingAccounts(surveyID, idKey, true, _accountID);
        }
        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.설문조사관리)]
        public void ChangeSurveyUseAccounts(int surveyID, int[] idKey)
        {
            _surveyDB.ChangeSurveyUseAccounts(surveyID, idKey, true, _accountID);
        }
        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.설문조사관리)]
        public void DeleteReadingAccount(int surveyViewAccountID)
        {
            _surveyDB.DeleteReadingAccount(surveyViewAccountID, true, _accountID);
        }
        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.설문조사관리)]
        public void DeleteUserAccount(int surveyAccountID)
        {
            _surveyDB.DeleteUserAccount(surveyAccountID, true, _accountID);
        }
        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.설문조사관리)]
        public void DeleteUserAccountAll(int surveyID)
        {
            _surveyDB.DeleteUserAccountAll(surveyID, true, _accountID);
        }
        #endregion

        [AjaxOnly]
        public ActionResult Clear()
        {
            return View();
        }

    }
}