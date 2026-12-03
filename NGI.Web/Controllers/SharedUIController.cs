using ICSharpCode.SharpZipLib.Zip;
using NGI.Common.Enums;
using NGI.Common.Resources;
using NGI.Core.Models;
using NGI.Core.WebInterfaces;
using NGI.Web.Filters;
using OfficeOpenXml;
using PagedList;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using NReco.PdfGenerator;

namespace NGI.Web.Controllers
{
    [LoginCheck]
    public class SharedUIController : BaseController
    {
        private readonly IAccount _accountDB;
        private readonly IAddressBook _addressBookDB;
        private readonly IBoard _boardDB;
        private readonly ISurveyManager _surveyManagerDB;
        private readonly IMessage _messageDB;
        private readonly IServiceAuth _authDB;
        private readonly IShareFile _shareDB;
        private readonly IWebMail _mailDB;
        private readonly IProject _projectDB;
        private readonly IApprovalManager _approvalManagerDB;
        private readonly IApproval _approvalDB;
        private readonly IExpAccount _expAccountDB;
        private readonly IWebMailManager _webMailManager;
        public SharedUIController(IAccount accountDB, IAddressBook addressBookDB, IBoard boardDB, ISurveyManager surveyManagerDB, IMessage messageDB, IServiceAuth authDB, IShareFile shareDB, IWebMail mailDB, IProject projectDB, IApprovalManager approvalManagerDB, IApproval approvalDB, IExpAccount expAccountDB, IWebMailManager webMailManager)
        {
            _accountDB = accountDB;
            _addressBookDB = addressBookDB;
            _boardDB = boardDB;
            _surveyManagerDB = surveyManagerDB;
            _messageDB = messageDB;
            _authDB = authDB;
            _shareDB = shareDB;
            _mailDB = mailDB;
            _projectDB = projectDB;
            _approvalManagerDB = approvalManagerDB;
            _approvalDB = approvalDB;
            _expAccountDB = expAccountDB;
            _webMailManager = webMailManager;
        }

        #region 재사용 조직도
        [AjaxOnly]
        public ActionResult OrganizationTree(string useType, string viewType, string returnVal)
        {
            //useType : All - Use 사용중인것만, viewType : Dept/Account  받는함수 : returnVal+"_receiveOrganizationTree(deptID, accountID, viewIdentity)"
            ViewBag.UseType = useType;
            ViewBag.ViewType = viewType;
            ViewBag.ReturnVal = returnVal;//viewIdentity(returnVal + "_organization_" + item.DepartmentID + "_" + item.ID) , 콜백함수에 명칭으로 사용해야 함

            return View();
        }

        [AjaxOnly]
        public ActionResult OrganizationDeptTree(string useType, string viewType, string returnVal, int deptID)
        {

            ViewBag.UseType = useType;
            ViewBag.ViewType = viewType;
            ViewBag.ReturnVal = returnVal;//viewIdentity , 콜백함수에 명칭으로 사용해야 함

            //deptID = 0 최상위 부서들 호출
            var depts = _accountDB.GetDepartmentsByParentCode(deptID);

            //추후에 추가시 아래 switch문에 추가할것
            switch (useType)
            {
                case "All":
                    break;
                case "Use":
                    depts = depts.Where(m => m.StateFlag).ToList();
                    break;
            }
            var deptIDs = depts.Select(m => m.ID).ToList();
            var childCheckDepartment = _accountDB.GetChildCheckDepartment(deptIDs);
            ViewBag.ChildCheckDepartment = childCheckDepartment;

            return View(depts);
        }

        [AjaxOnly]
        public ActionResult OrganizationAccountTree(string useType, string returnVal, int deptID)
        {
            ViewBag.ReturnVal = returnVal;//viewIdentity , 콜백함수에 명칭으로 사용해야 함
            var accounts = _accountDB.GetAccountsByDepartmentCode(deptID);
            switch (useType)
            {
                case "All":
                    break;
                case "Use":
                    accounts = accounts.Where(m => m.StateFlag);
                    break;
            }
            return View(accounts);
        }
        #endregion

        #region 직원선택 윈도우
        [AjaxOnly]
        public ActionResult SelectAccountWindow(string viewTypeSharedUI, string returnWindow, string returnManuName)
        {
            // option : 쿠키값에서 체크 => viewTypeSharedUI[true/false,true/false,true/false] : 텝(임직원,개인,공유)을 보이는 방법, 리스트방식/그리드 방식
            // returnManuName : 직원선택 타이틀에 표시
            // 받는쪽 콜백함수 명칭 returnWindow + "_receiveWindowAll(deptID, accountIDs[배열-전체선택시 필요])"
            // returnWindow : viewIdentity , 콜백함수에 명칭으로 사용해야 함
            // 최종리턴 파라미터 => deptID(*,-1(개인주소록),-2(공유주소록)) , accountID(직원ID, AddressEBookID(개인), AddressSBookID(공유))
            ViewBag.ViewTypeSharedUI = viewTypeSharedUI;
            ViewBag.ReturnWindow = returnWindow;
            ViewBag.ReturnManuName = returnManuName;

            //쿠키값 확인후 table(0)/grid(1) 면 해당 listViewType ViewBack 처리 기본값 grid
            HttpCookie cookie = Request.Cookies["_selectAccount"];

            if (cookie != null)
            {
                cookie.Expires = DateTime.Now.AddDays(10);
            }
            else
            {
                cookie = new HttpCookie("_selectAccount")
                {
                    Value = "0",
                    Expires = DateTime.Now.AddDays(10)
                };
            }
            Response.Cookies.Add(cookie);
            return View();
        }

        #region 문서상세 윈도우
        [AjaxOnly]
        public ActionResult DocumentDetailWindow(long docID, string CallType)
        {
            _approvalDB.CheckRefferenceAccount(docID, _accountID);
            var doc = _approvalDB.GetApprovalDocumentByCode(docID);
            var alhs = _approvalDB.GetApprovalLineHistoriesByDocumentCode(docID);
            ViewBag.Alhs = alhs;
            ViewBag.CallType = CallType;

            return View(doc);
        }
        #endregion

        [AjaxOnly]
        public ActionResult AddressEGroup(string useType, string viewType, string returnVal)
        {
            ViewBag.ReturnVal = returnVal;//viewIdentity , 콜백함수에 명칭으로 사용해야 함
            var aegs = _addressBookDB.GetAddressEGroupsByAccountCode(_accountID);
            return View(aegs);
        }

        [AjaxOnly]
        public ActionResult AddressSGroup(string useType, string viewType, string returnVal)
        {
            ViewBag.ReturnVal = returnVal;//viewIdentity , 콜백함수에 명칭으로 사용해야 함
            var asgs = _addressBookDB.GetAddressSGroupsUseAll();
            return View(asgs);
        }

        [AjaxOnly]
        public ActionResult SelectAccountList(int? page, int tabNo, int deptID, string searchStr)
        {
            ViewBag.DeptID = deptID;
            ViewBag.TabNo = tabNo;
            ViewBag.SearchStr = searchStr;

            if (Request.Cookies["_selectAccount"]?.Value == "0")
            {
                //table
                if (page == null || page == 0) { page = 1; }
                ViewBag.page = page;
                switch (tabNo)
                {
                    case 0://조직도
                        //var accounts = _accountDB.GetAccountsByDepartmentCode(deptID);
                        var accounts = _accountDB.GetAccountsIncludeSubByDepartmentCode(deptID);
                        accounts = accounts.Where(m => m.StateFlag);
                        //대표이사 예외처리
                        accounts = accounts.Where(m => m.EmpCd != "2000001");
                     //   accounts = accounts.Where(m => m.Email != "charleskim@jejudreamtower.com");
                        if (!string.IsNullOrEmpty(searchStr))
                        {
                            accounts = accounts.Where(m => m.AccountName.Contains(searchStr) || m.Email.Contains(searchStr) || m.EmpCd.Contains(searchStr));
                        }

                        int totalCount = accounts.Count();
                        ViewBag.totalCount = totalCount;

                        int pageSize = 6;//(pageCount ?? 5);
                        int pageNumber = (page ?? 1);
                        int maxPage = (totalCount / pageSize) + (totalCount % pageSize > 0 ? 1 : 0);
                        ViewBag.MaxPage = maxPage;

                        ViewBag.AccountList = accounts.ToPagedList(pageNumber, pageSize);

                        break;
                    case 1://개인주소록
                        var addressEs = _addressBookDB.GetAddressEbooksByGroupCode(deptID, _accountID);
                        if (!string.IsNullOrEmpty(searchStr))
                        {
                            addressEs = addressEs.Where(m => m.Name.Contains(searchStr) || m.Email.Contains(searchStr));
                        }

                        int totalCount1 = addressEs.Count();
                        ViewBag.totalCount = totalCount1;

                        int pageSize1 = 6;//(pageCount ?? 5);
                        int pageNumber1 = (page ?? 1);
                        int maxPage1 = (totalCount1 / pageSize1) + (totalCount1 % pageSize1 > 0 ? 1 : 0);
                        ViewBag.MaxPage = maxPage1;

                        ViewBag.AccountList = addressEs.ToPagedList(pageNumber1, pageSize1);
                        break;
                    case 2://공유주소록
                        var addressSHs = _addressBookDB.GetAddressSbooksByGroupCode(deptID);
                        if (!string.IsNullOrEmpty(searchStr))
                        {
                            addressSHs = addressSHs.Where(m => m.Name.Contains(searchStr) || m.Email.Contains(searchStr));
                        }

                        int totalCount2 = addressSHs.Count();
                        ViewBag.totalCount = totalCount2;

                        int pageSize2 = 6;//(pageCount ?? 5);
                        int pageNumber2 = (page ?? 1);
                        int maxPage2 = (totalCount2 / pageSize2) + (totalCount2 % pageSize2 > 0 ? 1 : 0);
                        ViewBag.MaxPage = maxPage2;

                        ViewBag.AccountList = addressSHs.ToPagedList(pageNumber2, pageSize2);
                        break;
                }
            }
            else
            {
                //grid
                switch (tabNo)
                {
                    case 0:
                        //var accounts = _accountDB.GetAccountsByDepartmentCode(deptID);
                        var accounts = _accountDB.GetAccountsIncludeSubByDepartmentCode(deptID);
                        accounts = accounts.Where(m => m.StateFlag);

                        if (!string.IsNullOrEmpty(searchStr))
                        {
                            accounts = accounts.Where(m => m.AccountName.Contains(searchStr) || m.Email.Contains(searchStr));
                        }

                        int totalCount = accounts.Count();
                        ViewBag.totalCount = totalCount;
                        ViewBag.AccountList = accounts.ToList();
                        break;
                    case 1:
                        var addressEs = _addressBookDB.GetAddressEbooksByGroupCode(deptID, _accountID);
                        if (!string.IsNullOrEmpty(searchStr))
                        {
                            addressEs = addressEs.Where(m => m.Name.Contains(searchStr) || m.Email.Contains(searchStr));
                        }

                        int totalCount1 = addressEs.Count();
                        ViewBag.totalCount = totalCount1;
                        ViewBag.AccountList = addressEs.ToList();
                        break;
                    case 2:
                        var addressSHs = _addressBookDB.GetAddressSbooksByGroupCode(deptID);
                        if (!string.IsNullOrEmpty(searchStr))
                        {
                            addressSHs = addressSHs.Where(m => m.Name.Contains(searchStr) || m.Email.Contains(searchStr));
                        }

                        int totalCount2 = addressSHs.Count();
                        ViewBag.totalCount = totalCount2;
                        ViewBag.AccountList = addressSHs.ToList();
                        break;
                }
            }
            return View();
        }

        [AjaxOnly]
        [HttpPost]
        public string SharedUISelectAccountChangeViewType(string listView)
        {
            string result = "success";
            try
            {
                HttpCookie cookie = Request.Cookies["_selectAccount"];

                if (cookie != null)
                {
                    Response.Cookies.Remove("_selectAccount");
                    cookie.Expires = DateTime.Now.AddDays(-10);
                    cookie.Value = null;
                    Response.SetCookie(cookie);

                    HttpCookie newCookie = new HttpCookie("_selectAccount")
                    {
                        Value = listView,
                        Expires = DateTime.Now.AddDays(10)
                    };
                    Response.SetCookie(newCookie);
                }
                else
                {
                    cookie = new HttpCookie("_selectAccount")
                    {
                        Value = listView,
                        Expires = DateTime.Now.AddDays(15)
                    };
                    Response.Cookies.Add(cookie);
                }
                
            }
            catch
            {
                result = "fail";
            }
            return result;
        }
        #endregion

        #region 재사용 에디터
        [AjaxOnly]
        public ActionResult SharedEditor(string widthStr, string heightStr, string idName, string tagName, string placeHolder, string filePath, int intID, long longID)
        {
            ViewBag.WidthStr = widthStr;
            ViewBag.HeightStr = heightStr;
            ViewBag.IdName = idName;
            ViewBag.TagName = tagName;
            ViewBag.PlaceHolder = placeHolder;
            ViewBag.FilePath = filePath;
            switch (filePath)
            {
                case "ProjectTemp"://프로젝트글 가져오기 : 수정시 글내용을 에디터에 넣어 주어야 함 HTML이라 자바스크립트 또는 푸쉬로는 길이 한계등이 있음
                    var projectContent = _projectDB.GetProjectContentByCode(intID);
                    if (projectContent != null)
                    {
                        ViewBag.PostContent = projectContent.Content;
                    }
                    break;
                case "BoardTemp"://일반게시글 : 수정시 글내용을 에디터에 넣어 주어야 함 HTML이라 자바스크립트 또는 푸쉬로는 길이 한계등이 있음
                    var post = _boardDB.GetBoardPostByCode(longID);
                    if (post != null)
                    {
                        ViewBag.PostContent = post.PostContent;
                    }
                    break;
                case "SurveyTemp"://설문글 가져오기 : 수정시 글내용을 에디터에 넣어 주어야 함 HTML이라 자바스크립트 또는 푸쉬로는 길이 한계등이 있음
                    var survey = _surveyManagerDB.GetSurveyByCode(intID);
                    if (survey != null)
                    {
                        ViewBag.PostContent = survey.SurveyDesc;
                    }
                    break;
                case "WebMailTemp"://웹메일 가져오기 : 수정시 글내용을 에디터에 넣어 주어야 함 HTML이라 자바스크립트 또는 푸쉬로는 길이 한계등이 있음
                    var mail = _mailDB.GetWebMailByCode(longID);
                    if (mail != null)
                    {
                        var tempBoxID = _mailDB.GetTempMailBoxID(_accountID);
                        if (mail.MailBoxID != tempBoxID)
                        {
                            string reContent = "<br/><br/><br/><br/><br/> -----Original Message----- <br/>{0}<br/><br/><br/>{1}";
                            string header = "From : " + mail.SendName + " " + mail.Sends + "<br/>";
                            header = header + "To : " + mail.Receives + "<br/>";
                            header = header + "Cc : " + mail.CCs + "<br/>";
                            header = header + "Sent : " + mail.SendDate.ToString("yyyy-MM-dd HH:mm") + "<br/>";
                            header = header + "Subject : " + mail.Title;
                            string content = string.Format(reContent, header, mail.Content);
                            ViewBag.PostContent = content;
                        }
                        else
                        {
                            ViewBag.PostContent = mail.Content;
                        }
                    }
                    break;
                case "ApprovalTemp":
                    if (intID != 0)
                    {
                        //문서서식을 호출하여 컨텐츠를 가져올때
                        var docType = _approvalManagerDB.GetApprovalDocumentTypeByCode(intID);

                        //if(intID == 2026)  //QA
                        if (intID == 2025) //LIVE
                        {
                            StringBuilder strText = new StringBuilder(1024);
                            if (LCookie == "ko-KR")
                            {
                                strText.Clear();
                                strText.Append("<span style=\"font-size:16px\"><strong><em>** </em><em>해당 칸에 내용 기입 시</em><em>, </em><em>본 작성요령 가이드라인은 삭제 후 작성바랍니다 </em><em>**</em></strong></span><br/>");
                                strText.Append("&nbsp;<br/>");
                                strText.Append("<span style=\"display:none\">&nbsp;</span><span style=\"font-size:16px\"><strong>[작성요령]</strong></span><span style=\"display:none\">&nbsp;</span>");
                                strText.Append("<div style=\"margin-left:0.31in; text-align:left\"><span style=\"font-size:12pt\">-</span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">&lsquo;</span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">목적</span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">&rsquo;</span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">란에 출장</span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">/</span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">교육의 목적을 반드시 작성해주세요</span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">.</span></div>");
                                strText.Append("<div style=\"margin-left:0.31in; text-align:left\"><span style=\"font-size:12pt\">-</span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">&lsquo;</span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">적요</span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">(</span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">산출기준 등</span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">)&rsquo;</span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">란에 예산 산출 기준을 작성해주세요</span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">. </span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">내용이 </span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">2</span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">줄 이상인 경우에는 본 란을 활용해서 작성해주세요</span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">.<br/>Ex) 1</span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">인 </span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">* </span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">숙박 </span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">* 1</span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">박 </span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">= 70,000</span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">원</span><br/>");
                                strText.Append("<span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">&nbsp;&nbsp;&nbsp;&nbsp; 1</span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">인 </span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">* </span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">항공</span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">(</span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">김포 </span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">&ndash; </span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">제주</span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">) *</span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\"> 왕복 </span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">= 140,000</span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">원 등</span></div>&nbsp;<br/><span style=\"font-size:16px\"><strong>[</strong><strong>여비기준</strong><strong> </strong><strong>참고</strong><strong>]</strong></span>");
                                strText.Append("<div style=\"margin-left:0.31in; text-align:left\"><span style=\"font-size:12pt\">-</span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">교통비 </span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">: </span><span style=\"color:red; font-family:'맑은 고딕'; font-size:12pt\">장거리 교통비</span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">(</span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">자동차 요금</span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">, </span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">철도 요금</span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">, </span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">선박 요금</span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">, </span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">항공 요금</span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">)</span></div>");
                                strText.Append("<div style=\"margin-left:0.31in; text-align:left\"><span style=\"font-size:12pt\">-</span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">일비</span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\"> </span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">: </span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">식음료비</span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">, </span><span style=\"color:red; font-family:'맑은 고딕'; font-size:12pt\">현지</span><span style=\"color:red; font-family:'맑은 고딕'; font-size:12pt\">(</span><span style=\"color:red; font-family:'맑은 고딕'; font-size:12pt\">시내</span><span style=\"color:red; font-family:'맑은 고딕'; font-size:12pt\">) </span><span style=\"color:red; font-family:'맑은 고딕'; font-size:12pt\">교통비</span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">, </span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">잡비</span></div>");
                                strText.Append("<div style=\"margin-left:0.31in; text-align:left\"><span style=\"font-size:12pt\">-</span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">숙박비 </span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">: </span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">회사 제공 숙박시설 이외의 숙박요금</span></div>");
                                strText.Append("<div style=\"margin-left:0.31in; text-align:left\"><span style=\"font-size:12pt\">-</span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">공공요금 </span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">: </span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">각종 발급 수수료</span></div>");
                                strText.Append("<div style=\"margin-left:0.31in; text-align:left\"><span style=\"font-size:12pt\">-</span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">기타경비 </span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">: </span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">통신비</span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">, </span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">화물운송비</span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">, </span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">광고비</span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">, </span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">판촉비</span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\"> 등</span></div>");
                            }else
                            {
                                strText.Clear();
                                strText.Append("<span style=\"font-size:16px\"><strong><em>** Please delete these guidelines before completing the form<em> </em>**</em></strong></span><br/>&nbsp;<br/>");
                                strText.Append("<strong><span style=\"font-size:16px\">[Instructions]</span></strong>");
                                strText.Append("<div style=\"margin-left:0.19in; text-align:left\"><span style=\"font-size:12pt\">-</span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">&lsquo;Purpose&rsquo; : Please clearly state the purpose of the business trip or training.</span></div>");
                                strText.Append("<div style=\"margin-left:0.19in; text-align:left\"><span style=\"font-size:12pt\">-</span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">&lsquo;Remarks&rsquo; : Please provide a detailed breakdown of the estimated expenses and the basis for calculation. If the description requires<br/>");
                                strText.Append("two or more lines, please use this section.<br/>");
                                strText.Append("Examples) 1 person x Accommodation x 1 night = KRW 70,000<br/>");
                                strText.Append("&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; 1 person x Round-trip airfare (Gimpo &ndash; Jeju) = KRW 140,000</span></div>");
                                strText.Append("<div style=\"margin-left:0.19in; text-align:left\">&nbsp;</div>");
                                strText.Append("<div style=\"margin-left:0.19in; text-align:left\">&nbsp;</div>");
                                strText.Append("<span style=\"font-size:16px\"><strong>[Expense Guidelines]</strong></span>");
                                strText.Append("<div style=\"margin-left:0.19in; text-align:left\"><span style=\"font-size:12pt\">-</span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">Transportation : </span><span style=\"color:red; font-family:'맑은 고딕'; font-size:12pt\">Long-distance transportation expenses</span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\"> (car, train, ferry and airfare)</span></div>");
                                strText.Append("<div style=\"margin-left:0.19in; text-align:left\"><span style=\"font-size:12pt\">-</span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">Per Diem : Meals, </span><span style=\"color:red; font-family:'맑은 고딕'; font-size:12pt\">local transportation</span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">, and incidental expenses.</span></div>");
                                strText.Append("<div style=\"margin-left:0.19in; text-align:left\"><span style=\"font-size:12pt\">-</span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">Accommodation : Lodging expenses other than company-provided accommodation.</span></div>");
                                strText.Append("<div style=\"margin-left:0.19in; text-align:left\"><span style=\"font-size:12pt\">-</span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">Official Fees : Various document issuance and administrative fees.</span></div>");
                                strText.Append("<div style=\"margin-left:0.19in; text-align:left\"><span style=\"font-size:12pt\">-</span><span style=\"color:black; font-family:'맑은 고딕'; font-size:12pt\">Others : Communication expenses, freight charges, advertising, promotional expenses, etc.</span></div>");

                            }
                            ViewBag.PostContent = strText.ToString();
                        }
                        else
                        {
                            ViewBag.PostContent = docType.DocumentContent;
                        }
                        


                    }
                    else
                    {
                        if (longID != 0)
                        {
                            var doc = _approvalDB.GetApprovalDocumentByCode(longID);
                            ViewBag.PostContent = doc.DocumentContent;
                        }
                    }
                    break;
            }
            return View();
        }

        public ActionResult ImageFileUpload(HttpPostedFileBase upload, string savePath)
        {
            string fileName = "";
            var toDay = DateTime.Now.ToString("yyyyMMdd");
            try
            {
                if (upload != null)
                {
                    string fpath = Server.MapPath("~/UploadResource/" + savePath + "/" + toDay);
                    bool exists_SubFolder = Directory.Exists(fpath);
                    if (!exists_SubFolder)
                    {
                        Directory.CreateDirectory(fpath);
                    }

                    fileName = Path.GetFileName(upload.FileName);
                    string filePath = Server.MapPath("~/UploadResource/" + savePath + "/" + toDay + "/" + fileName);

                    string newFileName = Path.GetFileNameWithoutExtension(fileName);
                    newFileName = newFileName.Replace(".", "_");
                    newFileName = Server.UrlDecode(newFileName);
                    string filExt = Path.GetExtension(fileName);

                    bool chkExist = true;

                    int i = 0;
                    //동일명 파일이름 재구성
                    while (chkExist)
                    {
                        bool existFile = System.IO.File.Exists(filePath);//변경된 파일경로로 다시 존재하는지 체크
                        if (!existFile)
                        {
                            upload.SaveAs(filePath);
                            chkExist = false;
                        }
                        else
                        {
                            i = i + 1;
                            //파일명에 _i를 더함
                            fileName = newFileName + "_" + i + filExt;
                            filePath = Server.MapPath("~/UploadResource/" + savePath + "/" + toDay + "/" + fileName);
                        }

                    }
                }
            }
            catch
            {
                return Json(new { uploaded = 0, error = new { message = $"[Error]" + _Language.Get("에러가 발생하였습니다") } });
            }
            string url = Request.Url.GetLeftPart(UriPartial.Authority) + "/UploadResource/" + savePath + "/" + toDay + "/" + fileName;
            return Json(new { uploaded = 1, fileName, url });
        }


        #endregion

        #region 이미지/동영상 슬라이드 뷰어
        [AjaxOnly]
        public ActionResult SharedUISliderView(string caller, int id)
        {
            ViewBag.Caller = caller;
            switch (caller)
            {
                case "Gallay Board":
                    var post = _boardDB.GetBoardPostByCode(id);
                    ViewBag.Post = post;
                    break;
            }
            return View();
        }
        #endregion

        #region 이미지/동영상/전자결재문서 뷰어
        //[AjaxOnly]
        public ActionResult SharedUIViewer(string caller, int id, long longID)
        {
            //단일건으로 이미지, 동영상, 전자결재문서를 보는 뷰어
            ViewBag.Caller = caller;
            switch (caller)
            {
                case "projectFile":
                    var file = _projectDB.GetProjectAttachmentByCode(id);
                    ViewBag.File = file;
                    break;
                case "projectContent":
                    var content = _projectDB.GetProjectContentByCode(id);
                    ViewBag.Content = content;
                    break;
                case "approvalManager":
                    var documentType = _approvalManagerDB.GetApprovalDocumentTypeByCode(id);
                    ViewBag.Content = documentType;
                    break;
                case "approval":
                    ViewBag.DocID = longID;
                    break;
                case "approvalAttachment":
                    var file2 = _approvalDB.GetApprovalAttachmentByCode(longID);
                    ViewBag.File = file2;
                    break;
                case "board":
                    var boardContent = _boardDB.GetBoardPostByCode(longID);
                    ViewBag.Content = boardContent;
                    break;
                case "message":
                    var messageContent = _messageDB.GetMessageByCode(longID);
                    ViewBag.Content = messageContent;
                    break;
            }
            return View();
        }
        #endregion

        #region 모든문서 첨부파일뷰
        [AjaxOnly]
        public ActionResult SharedUIAttachment(string caller, int id, long longID)
        {
            ViewBag.Caller = caller;
            switch (caller)
            {
                case "Board"://일반게시글 뷰
                    var files = _boardDB.GetBoardAttachmentsByPostCode(longID);
                    ViewBag.Files = files;
                    ViewBag.LongID = longID;
                    break;
                case "Survey"://설문조사
                    var surveyFiles = _surveyManagerDB.GetSurveyAttachmentsBySurveyCode(id);
                    ViewBag.Files = surveyFiles;
                    ViewBag.LongID = id;
                    break;
                case "Message"://쪽지
                    var messageFiles = _messageDB.GetMessageAttachmentsByMessageCode(longID);
                    ViewBag.Files = messageFiles;
                    ViewBag.LongID = longID;
                    break;
                case "WebMail"://웹메일
                    var mailFiles = _mailDB.GetWebMailAttachmentsByMailCode(longID);
                    ViewBag.Files = mailFiles;
                    ViewBag.LongID = longID;
                    break;
            }
            return View();
        }

        [HttpPost]
        public FileResult DownloadZipFile(string caller, int id, long longID)
        {
            string folderStr = "/" + caller;
            switch (caller)
            {
                case "Board":
                    folderStr = folderStr + "/Post_" + longID;
                    break;
                case "Survey":
                    folderStr = folderStr + "/Survey_" + id;
                    break;
                case "Message":
                    folderStr = folderStr + "/Message_" + longID;
                    break;
                case "WebMail":
                    folderStr = folderStr + "/WebMail_" + _accountID + "/Mail_" + longID;
                    break;
            }

            string fpath = Server.MapPath("~/UploadResource/" + caller + folderStr);
            bool exists_SubFolder = Directory.Exists(fpath);
            if (!exists_SubFolder)
            {
                Directory.CreateDirectory(fpath);
            }


            var fileName = string.Format("{0}_Files.zip", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
            var tempOutPutPath = Server.MapPath(Url.Content("/UploadResource/" + caller + folderStr + "/")) + fileName;

            using (ZipOutputStream s = new ZipOutputStream(System.IO.File.Create(tempOutPutPath)))
            {
                s.SetLevel(9); // 0-9, 9 being the highest compression  

                byte[] buffer = new byte[4096];

                List<string> filePaths = new List<string>();
                switch (caller)
                {
                    case "Board":
                        filePaths = _boardDB.GetBoardAttachmentPathsByPostCode(longID);
                        break;
                    case "Survey":
                        filePaths = _surveyManagerDB.GetSurveyAttachmentPathsBySurveyCode(id);
                        break;
                    case "Message":
                        filePaths = _messageDB.GetMessageAttachmentPathsByMessageCode(longID);
                        break;
                    case "WebMail":
                        filePaths = _mailDB.GetWebMailAttachmentPathsByMailCode(longID);
                        break;
                }


                List<string> files = new List<string>();
                foreach (var item in filePaths)
                {
                    files.Add(Server.MapPath(item));
                }

                for (int i = 0; i < files.Count; i++)
                {
                    ZipEntry entry = new ZipEntry(Path.GetFileName(files[i]))
                    {
                        DateTime = DateTime.Now,
                        IsUnicodeText = true
                    };
                    s.PutNextEntry(entry);

                    using (FileStream fs = System.IO.File.OpenRead(files[i]))
                    {
                        int sourceBytes;
                        do
                        {
                            sourceBytes = fs.Read(buffer, 0, buffer.Length);
                            s.Write(buffer, 0, sourceBytes);
                        } while (sourceBytes > 0);
                    }
                }
                s.Finish();
                s.Flush();
                s.Close();

            }

            byte[] finalResult = System.IO.File.ReadAllBytes(tempOutPutPath);
            if (System.IO.File.Exists(tempOutPutPath))
                System.IO.File.Delete(tempOutPutPath);

            bool delFolder = Directory.Exists(fpath);
            if (delFolder)
            {
                Directory.Delete(fpath);
            }

            if (finalResult == null || !finalResult.Any())
                throw new Exception(String.Format("No Files found with Image"));

            return File(finalResult, "application/zip", fileName);
        }

        [HttpPost]
        public FileResult Download(string caller, int id, long longID)
        {
            string filePath = "";
            string fileName = "";
            switch (caller)
            {
                case "Board":
                    var file = _boardDB.GetBoardAttachmentByCode(longID);
                    //filePath = file.FilePath.Replace("/",@"\");
                    filePath = file.FilePath;
                    fileName = file.FileName;
                    break;
                case "Survey":
                    var surveyFile = _surveyManagerDB.GetSurveyAttachmentByCode(id);
                    filePath = surveyFile.FilePath;
                    fileName = surveyFile.FileName;
                    break;
                case "Message":
                    var messageFile = _messageDB.GetMessageAttachmentByCode(longID);
                    filePath = messageFile.FilePath;
                    fileName = messageFile.FileName;
                    break;
                case "WebMail":
                    var mailFile = _mailDB.GetWebMailAttachmentByCode(longID);
                    filePath = mailFile.FilePath;
                    fileName = mailFile.FileName;
                    break;
            }

            //var tempOutPutPath = @"\\dcpnpwofilv01.kjdtir.lottetour.com\e-Accounting$" + filePath;
            var tempOutPutPath = Server.MapPath(Url.Content(filePath));
            byte[] finalResult = System.IO.File.ReadAllBytes(tempOutPutPath);

            if (finalResult == null || !finalResult.Any())
                throw new Exception(String.Format("No Files found with Image"));

            return File(finalResult, "application/plain", fileName);
        }
        #endregion

        #region 문서 수정시 첨부파일뷰-삭제기능
        [AjaxOnly]
        public ActionResult SharedUploadedFile(string caller, int intID, long longID, bool? noPermission)
        {
            ViewBag.Caller = caller;
            ViewBag.LongID = longID;
            ViewBag.IntID = intID;
            if (noPermission == null)
            {
                noPermission = false;
            }
            ViewBag.NoPermission = noPermission;
            return View();
        }

        [AjaxOnly]
        public ActionResult SharedUploadedFileList(string caller, int intID, long longID, bool? noPermission)
        {
            ViewBag.Caller = caller;
            ViewBag.NoPermission = noPermission;
            switch (caller)
            {
                case "Board"://일반게시글 뷰
                    var files = _boardDB.GetBoardAttachmentsByPostCode(longID);
                    ViewBag.Files = files;
                    ViewBag.LongID = longID;
                    break;
                case "SurveyRead"://설문조사관리자 뷰
                case "Survey"://설문조사관리자 뷰
                    var surveyFiles = _surveyManagerDB.GetSurveyAttachmentsBySurveyCode(intID);
                    ViewBag.Files = surveyFiles;
                    ViewBag.LongID = longID;
                    break;
            }
            return View();
        }

        [AjaxOnly]
        [HttpPost]
        public string DeleteAttachmentFile(string caller, int intID, long longID)
        {
            string result = "fail";
            try
            {
                switch (caller)
                {
                    case "Board"://일반게시글 수정
                    case "BoardGallary"://갤러리게시글 수정
                        var file = _boardDB.GetBoardAttachmentByCode(longID);
                        long postID = file.BoardPostID;
                        string filePath = Server.MapPath(file.FilePath);
                        bool existFile = System.IO.File.Exists(filePath);
                        if (existFile)
                        {
                            System.IO.File.Delete(filePath);
                        }
                        string filePathArr = file.FilePath.Replace("/" + file.FileName, "");
                        _boardDB.DeleteAttachmentFileByCode(longID);

                        var files = _boardDB.GetBoardAttachmentsByPostCode(postID);
                        if (files.Count() == 0)
                        {
                            string folderPath = Server.MapPath("~" + filePathArr);
                            bool existFolder = Directory.Exists(folderPath);
                            if (existFolder)
                            {
                                Directory.Delete(folderPath, true);
                            }
                        }

                        result = "success";
                        break;
                    case "Survey"://설문조사 관리
                    case "SurveyRead"://설문조사관리자 뷰
                        int id = Convert.ToInt32(longID);
                        var surveyFile = _surveyManagerDB.GetSurveyAttachmentByCode(id);
                        int surveyID = surveyFile.SurveyID;
                        string surveyFilePath = Server.MapPath(surveyFile.FilePath);
                        bool existFileSurvey = System.IO.File.Exists(surveyFilePath);
                        if (existFileSurvey)
                        {
                            System.IO.File.Delete(surveyFilePath);
                        }
                        string surveyFolderPath = surveyFile.FilePath.Replace("/" + surveyFile.FileName, "");
                        _surveyManagerDB.DeleteAttachmentFileByCode(id);

                        var suveyFiles = _surveyManagerDB.GetSurveyAttachmentsBySurveyCode(surveyID);
                        if (suveyFiles.Count() == 0)
                        {
                            string folderPath = Server.MapPath("~" + surveyFolderPath);
                            bool existFolder = Directory.Exists(folderPath);
                            if (existFolder)
                            {
                                Directory.Delete(folderPath, true);
                            }
                        }

                        result = "success";
                        break;
                }
            }
            catch
            {
                result = "fail";
            }

            return result;
        }
        #endregion

        #region 모든문서 열람자리스트
        [AjaxOnly]
        public ActionResult SharedUIReadingAccountList(string caller, int id, long longID)
        {
            ViewBag.Caller = caller;
            switch (caller)
            {
                case "Board"://게시글을 읽은 직원들
                    var readingAccounts = _boardDB.GetBoardPostsByPostCode(longID);
                    ViewBag.ReadingAccounts = readingAccounts;
                    ViewBag.LongID = longID;
                    break;
            }
            return View();
        }
        #endregion

        #region 모든문서 댓글
        [AjaxOnly]
        public ActionResult SharedUIComment(string caller, int id, long longID)
        {
            //게시글의 댓글을 불러와서 보여주고 자신의 글은 수정/삭제 가능 : 댓글은 권한(메뉴/게시판)과 무관하게 개발
            bool isApprovalEnd = false;
            bool isRef = false;
            if (caller == "Approval")
            {
                var doc = _approvalDB.GetApprovalDocumentByCode(longID);
                if (doc.IsApprovalEnd)
                {
                    isApprovalEnd = true;
                }
                isRef = doc.ApprovalLine.Where(m => m.AccountID == _accountID && m.ApprovalType == 1).Any();
            }
            
            ViewBag.IsApprovalEnd = isApprovalEnd;
            ViewBag.IsRef = isRef;

            ViewBag.Caller = caller;
            ViewBag.LongID = longID;
            ViewBag.IntID = id;
            return View();
        }

        [AjaxOnly]
        public ActionResult SharedUICommentList(string caller, int id, long longID)
        {
            bool isApprovalEnd = false;
            if (caller == "Approval")
            {
                var doc = _approvalDB.GetApprovalDocumentByCode(longID);
                if (doc.IsApprovalEnd)
                {
                    isApprovalEnd = true;
                }
            }
            ViewBag.IsApprovalEnd = isApprovalEnd;

            ViewBag.Caller = caller;
            switch (caller)
            {
                case "Board"://게시판 댓글리스트
                    var comments = _boardDB.GetBoardCommentsByPostCode(longID);
                    ViewBag.Comments = comments;
                    break;
                case "Approval"://전자결재 댓글리스트
                    var comments2 = _approvalDB.GetApprovalCommentsByDocumentCode(longID).OrderBy(m => m.RegDate).ToList();
                    ViewBag.Comments = comments2;
                    var appParalle2 = _approvalDB.GetApprovalParalleLineByDocumentCode(longID);
                    ViewBag.AppParalle = appParalle2;
                    break;
                case "ApprovalParalle"://전자결재 댓글리스트
                    var comments3 = _approvalDB.GetApprovalCommentsByDocumentCode(longID).OrderBy(m => m.RegDate).ToList();
                    ViewBag.Comments = comments3;
                    var appParalle = _approvalDB.GetApprovalParalleLineByDocumentCode(longID);
                    ViewBag.AppParalle = appParalle;
                    break;
            }
            return View();
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ControlComment(int id, long longID, string caller, int editIntID, long editLongID, string controlType, string comment)
        {
            if (string.IsNullOrEmpty(comment) && controlType != "delete")
            {
                return JavaScript("alert(" + _Language.Get("댓글의 입력값이 없습니다") + ")");
            }
            DateTime toDay = DateTime.Now;
            switch (caller)
            {
                case "Board"://게시판 댓글저장/수정/삭제
                    switch (controlType)
                    {
                        case "add":
                            BoardComment bc = new BoardComment
                            {
                                BoardPostID = longID,
                                AccountID = _accountID,
                                Comment = comment,
                                RegDate = toDay
                            };
                            _boardDB.AddBoardComment(bc, false, _accountID);
                            break;
                        case "edit":
                            var editBC = _boardDB.GetBoardCommentByCode(editLongID);
                            editBC.Comment = comment;
                            editBC.RegDate = toDay;
                            _boardDB.EditBoardComment(editBC, false, _accountID);
                            break;
                        case "delete":
                            _boardDB.DeleteBoardComment(editLongID, false, _accountID);
                            break;

                    }
                    break;
                case "Approval"://전자결재 댓글저장/수정/삭제
                    switch (controlType)
                    {
                        case "add":
                            var als = _approvalDB.GetApprovalLinesByDocumentCode(longID);
                            var al = als.Where(m => m.AccountID == _accountID).OrderByDescending(m => m.ApprovalType).FirstOrDefault();
                            ApprovalComment ac = new ApprovalComment
                            {
                                ApprovalDocumentID = longID,
                                ApprovalLineID = al.ID,
                                Comment = comment,
                                RegDate = toDay
                            };
                            _approvalDB.AddApprovalComment(ac);
                            break;
                        case "edit":
                            var editBC = _approvalDB.GetApprovalCommentByCode(editLongID);
                            editBC.Comment = comment;
                            editBC.RegDate = toDay;
                            _approvalDB.EditApprovalComment(editBC);
                            break;
                        case "delete":
                            _approvalDB.DeleteApprovalComment(editLongID);
                            break;

                    }
                    break;
                case "ApprovalParalle"://전자결재 댓글저장/수정/삭제
                    switch (controlType)
                    {
                        case "add":
                            var als = _approvalDB.GetApprovalParalleLineByDocumentCode(longID);
                            var al = als.Where(m => m.AccountID == _accountID).FirstOrDefault();

                            ApprovalParalleComment ac = new ApprovalParalleComment
                            {
                                ApprovalDocumentID = longID,
                                ApprovalParalleLineID = al.ID,
                                Comment = comment,
                                RegDate = toDay
                            };
                            _approvalDB.AddApprovalParalleComment(ac);
                            break;
                        case "edit":
                            var editBC = _approvalDB.GetApprovalParalleCommentByCode(editLongID);
                            editBC.Comment = comment;
                            editBC.RegDate = toDay;
                            _approvalDB.EditApprovalParalleComment(editBC);
                            break;
                        case "delete":
                            _approvalDB.DeleteApprovalParalleComment(editLongID);
                            break;

                    }
                    break;
            }

            return RedirectToAction("SharedUICommentList", "SharedUI", new { caller, id, longID });
        }
        #endregion

        #region 재사용 양식선택 UI
        [AjaxOnly]
        public ActionResult SelectDocumentWindow(string returnWindow, string returnManuName)
        {
            // returnManuName : 양식선택 타이틀에 표시
            // 받는쪽 콜백함수 명칭 returnWindow + "_receiveWindow()"
            // returnWindow : viewIdentity , 콜백함수에 명칭으로 사용해야 함
            // 최종리턴 파라미터 => long boardPostID
            ViewBag.ReturnWindow = returnWindow;
            ViewBag.ReturnManuName = returnManuName;

            //docType , 0: 없음 1:게시판 > 2:쪽지 > 3:웹메일 > 4:전자결재문서 <<<< 모두 long 타입설계 할것
            int docType = 0;
            var firstID = _boardDB.GetMyFirstSavePostID(_accountID);
            if (firstID == 0)
            {
                //게시판 첫번째 ID 없는 경우 웹메일에서 찾기 >>>> 순차적으로 계속해서 찾음
                //firstID = 쪽지에서 양식 첫번째 ID 찾기
                firstID = _messageDB.GetMyFirstSaveMessageID(_accountID);
                if (firstID == 0)
                {
                    //firstID = 웹메일에서 양식 첫번째 ID 찾기
                    firstID = _mailDB.GetMyFirstSaveWebMailID(_accountID);
                    if (firstID == 0)
                    {
                        //firstID = 전자결재에서 양식 첫번째 ID 찾기
                        if (firstID == 0)
                        {
                        }
                        else
                        {
                            docType = 4;
                        }
                    }
                    else
                    {
                        docType = 3;
                    }
                }
                else
                {
                    docType = 2;
                }
            }
            else
            {
                docType = 1;
            }

            ViewBag.DocType = docType;
            ViewBag.FirstDocID = firstID;
            return View();
        }

        [AjaxOnly]
        public ActionResult SelectDocumentList(string searchStr)
        {
            //게시판 > 쪽지 > 웹메일 > 전자결재문서 <<<< 모두 long 타입설계 할것
            var posts = _boardDB.GetBoardPostSaveTemp(_accountID);
            if (!string.IsNullOrEmpty(searchStr))
            {
                posts = posts.Where(m => m.Title.Contains(searchStr) || m.PostContent.Contains(searchStr)).ToList();
            }
            ViewBag.Posts = posts;

            var messages = _messageDB.GetMessageSaveTemp(_accountID);
            if (!string.IsNullOrEmpty(searchStr))
            {
                messages = messages.Where(m => m.Content.Contains(searchStr)).ToList();
            }
            ViewBag.Messages = messages;

            var mails = _mailDB.GetWebMailSaveTemp(_accountID);
            if (!string.IsNullOrEmpty(searchStr))
            {
                mails = mails.Where(m => m.Title.Contains(searchStr) || m.Content.Contains(searchStr)).ToList();
            }
            ViewBag.Mails = mails;

            ViewBag.SearchStr = searchStr;
            return View();
        }

        [AjaxOnly]
        public ActionResult SelectDocumentView(int docType, long docID)
        {
            ViewBag.DocType = docType;
            ViewBag.DocID = docID;
            //docType , 0: 없음 1:게시판 > 2:쪽지 > 3:웹메일 > 4:전자결재문서 <<<< 모두 long 타입설계 할것
            switch (docType)
            {
                case 1:
                    var post = _boardDB.GetBoardPostByCode(docID);
                    ViewBag.Post = post;
                    break;
                case 2:
                    var message = _messageDB.GetMessageByCode(docID);
                    ViewBag.Message = message;
                    break;
                case 3:
                    var mail = _mailDB.GetWebMailByCode(docID);
                    ViewBag.Mail = mail;
                    break;
                case 4:
                    break;
            }

            return View();
        }

        [AjaxOnly]
        [HttpPost]
        public string DeleteDocument(int docType, long docID)
        {
            string result = "fail";
            //docType , 0: 없음 1:게시판 > 2:웹메일 > 3:전자결재문서 <<<< 모두 long 타입설계 할것
            switch (docType)
            {
                case 1:
                    _boardDB.DeleteBoardPost(docID, false, _accountID);
                    result = "success";
                    break;
                case 2:
                    _messageDB.DeleteRealMessage(docID, false, _accountID);
                    result = "success";
                    break;
                case 3:
                    _mailDB.DeleteWebMail(docID, false, _accountID);
                    result = "success";
                    break;
                case 4:
                    result = "success";
                    break;
            }
            return result;
        }

        #endregion

        #region 파일업로드 재사용UI
        [AjaxOnly]
        public ActionResult SharedUIFileUploader(string idName, string fileExts, int capacityLimit, string callBackFunction, string appName, bool? callBackParemeter)
        {
            var cmb = _webMailManager.GetCompanyMailByCode();            
            //capacityLimit = 0 은 무제한용량
            ViewBag.CapacityLimit = cmb.LimitedCapacity; 
            ViewBag.IdName = idName;
            ViewBag.FileExts = fileExts;
            ViewBag.CallBackFunction = callBackFunction;
            ViewBag.AppName = appName;
            ViewBag.CallBackParemeter = callBackParemeter;
            return View();
        }

        [AjaxOnly]
        [HttpPost]
        public void FileUpload(IEnumerable<HttpPostedFileBase> postFile, string appName, long parentID, string includeFileName)
        {
            if (postFile != null)
            {
                string fileName = "";
                foreach (var file in postFile)
                {
                    if (file != null && file.ContentLength > 0)
                    {
                        fileName = Path.GetFileName(file.FileName);
                        string newFileName = Path.GetFileNameWithoutExtension(file.FileName);
                        newFileName = newFileName.Replace(".", "_");
                        newFileName = Server.UrlDecode(newFileName);
                        string filExt = Path.GetExtension(file.FileName);
                        fileName = newFileName + filExt;

                        string boardStr = "";
                        string postStr = "";
                        string folderPath = "";
                        string filePath = "";
                        switch (appName)
                        {
                            case "Board":
                                var post = _boardDB.GetBoardPostByCode(parentID);
                                boardStr = "/Board/Board_" + post.BoardID;
                                postStr = "/Post_" + post.ID;
                                boardStr = boardStr + postStr;
                                folderPath = Server.MapPath("~/UploadResource" + boardStr);
                                break;
                            case "Survey":
                                int surveyID = (Int32)parentID;
                                boardStr = "/Survey/Survey_" + surveyID;
                                folderPath = Server.MapPath("~/UploadResource" + boardStr);
                                break;
                            case "Message":
                                boardStr = "/Message/Message_" + parentID;
                                folderPath = Server.MapPath("~/UploadResource" + boardStr);
                                break;
                            case "WebMail":
                                boardStr = "/WebMail/WebMail_" + _accountID + "/Mail_" + parentID;
                                folderPath = Server.MapPath("~/UploadResource" + boardStr);
                                break;
                            case "Approval":
                                boardStr = "/Approval/Document_" + parentID;
                                folderPath = Server.MapPath("~/UploadResource" + boardStr);
                                break;
                        }

                        bool exists_SubFolder = Directory.Exists(folderPath);
                        if (!exists_SubFolder)
                        {
                            Directory.CreateDirectory(folderPath);
                        }

                        filePath = Server.MapPath("~/UploadResource" + boardStr + "/" + fileName);

                        bool inculddFileChk = false;
                        string[] chkFileName = includeFileName.Split(',');
                        for (int j = 0; j < chkFileName.Length; j++)
                        {
                            if (fileName == chkFileName[j].ToString())
                            {
                                inculddFileChk = true;
                            }
                        }

                        bool chkExist = true;
                        int i = 0;
                        //동일명 파일이름 재구성
                        while (chkExist)
                        {
                            bool existFile = System.IO.File.Exists(filePath);
                            if (!existFile)
                            {
                                file.SaveAs(filePath);
                                chkExist = false;
                                switch (appName)
                                {
                                    case "Board":
                                        var post = _boardDB.GetBoardPostByCode(parentID);
                                        BoardAttachment ba = new BoardAttachment
                                        {
                                            BoardPostID = post.ID,
                                            FileName = fileName,
                                            FilePath = "/UploadResource" + boardStr + "/" + fileName,
                                            IncludeContent = inculddFileChk,
                                            FileSize = file.ContentLength
                                        };
                                        _boardDB.AddBoardAttachment(ba);
                                        break;
                                    case "Survey":
                                        int surveyID = (Int32)parentID;
                                        SurveyAttachment sa = new SurveyAttachment
                                        {
                                            SurveyID = surveyID,
                                            FileName = fileName,
                                            FilePath = "/UploadResource" + boardStr + "/" + fileName,
                                            IncludeContent = inculddFileChk,
                                            FileSize = file.ContentLength
                                        };
                                        _surveyManagerDB.AddSurveyAttachment(sa);
                                        break;
                                    case "Message":
                                        //int surveyID = (Int32)parentID;
                                        MessageAttachment ma = new MessageAttachment
                                        {
                                            MessageID = parentID,
                                            FileName = fileName,
                                            FilePath = "/UploadResource" + boardStr + "/" + fileName,
                                            IncludeContent = inculddFileChk,
                                            FileSize = file.ContentLength
                                        };
                                        _messageDB.AddMessageAttachment(ma);
                                        break;
                                    case "WebMail":
                                        //메일의 대용량 체크 => 100MB 1024*1024*100 = 104857600
                                        bool chkBig = false;
                                        if (file.ContentLength > 104857600)
                                        {
                                            chkBig = true;
                                        }
                                        WebMailAttachment wa = new WebMailAttachment
                                        {
                                            MailID = parentID,
                                            FileName = fileName,
                                            FilePath = "/UploadResource" + boardStr + "/" + fileName,
                                            IncludeContent = inculddFileChk,
                                            FileSize = file.ContentLength,
                                            IsBigData = chkBig
                                        };
                                        _mailDB.AddWebMailAttachment(wa);
                                        break;
                                    case "Approval":
                                        var als = _approvalDB.GetApprovalLinesByDocumentCode(parentID);
                                        var al = als.Where(m => m.AccountID == _accountID).OrderByDescending(m => m.ApprovalType).FirstOrDefault();
                                        ApprovalAttachment aa = new ApprovalAttachment
                                        {
                                            ApprovalDocumentID = parentID,
                                            ApprovalLineID = al.ID,
                                            FileName = fileName,
                                            FilePath = "/UploadResource" + boardStr + "/" + fileName,
                                            FileSize = file.ContentLength,
                                            RegDate = DateTime.Now
                                        };
                                        _approvalDB.AddApprovalAttachment(aa);
                                        break;
                                }

                            }
                            i = i + 1;
                            //파일명에 _i를 더함
                            fileName = newFileName + "_" + i + filExt;
                            filePath = Server.MapPath("~/UploadResource" + boardStr + "/" + fileName);
                        }
                    }
                }
            }
        }

        #endregion

        #region 자료실연동 재사용UI
        [AjaxOnly]
        public ActionResult SharedUIReferenceRoom(string appName, bool isGallary)
        {
            //권한, MDI , 이미지 파일만 가능한지 , MenuID = 13
            var menuAuth = _authDB.CheckAuthWindow(13, _accountID);
            ViewBag.MenuAuth = menuAuth;
            ViewBag.appName = appName;
            ViewBag.IsGallary = isGallary;
            return View();
        }

        [AjaxOnly]
        public ActionResult SharedUIReferenceRoomFileList(string appName, bool isGallary, string referFileIDs, int? delFileID, int?[] includeContentIDs)
        {
            ViewBag.appName = appName;
            ViewBag.IsGallary = isGallary;
            ViewBag.includeContentIDs = includeContentIDs;
            //이미지 파일만 가능한지
            //이미지 파일인지, 중복된 파일이 존재하는 지 체크, 파일삭제인 경우
            bool chkDuplicate = false;
            bool chkNotImage = false;
            List<int> chkIDs = new List<int>();
            if (!string.IsNullOrEmpty(referFileIDs))
            {
                var fileIDs = referFileIDs.Split(',');

                List<int> fileIDLists = new List<int>();
                fileIDLists = fileIDs.Select(m => int.Parse(m)).ToList();
                //중복파일 체크
                foreach (var item in fileIDLists)
                {
                    if (fileIDLists.Where(m => m == item).Count() > 1)
                    {
                        chkDuplicate = true;
                    }
                }

                chkIDs = fileIDLists.Distinct().ToList();

                //파일삭제인 경우
                if (delFileID != null)
                {
                    int chkDelFileID = (int)delFileID;
                    chkIDs = chkIDs.Where(m => m != chkDelFileID).ToList();
                }

                var files = _shareDB.GetShareFilesByCodes(chkIDs);
                if (isGallary)
                {
                    foreach (var item in files)
                    {
                        string fileName = item.FileName;
                        string[] chk = fileName.Split('.');
                        switch (chk[1].ToLower())
                        {
                            case "jpg":
                            case "jpeg":
                            case "gif":
                            case "png":
                            case "bmp":
                            case "mp4":
                                break;
                            default:
                                chkNotImage = true;
                                files = files.Where(m => m.ID != item.ID).ToList();
                                chkIDs = chkIDs.Where(m => m != item.ID).ToList();
                                break;
                        }
                    }
                }
                ViewBag.Files = files;
            }

            ViewBag.ReferFileIDs = chkIDs.ToArray();
            ViewBag.chkDuplicate = chkDuplicate;
            ViewBag.chkNotImage = chkNotImage;
            return View();
        }

        [AjaxOnly]
        [HttpPost]
        public string CopySharedUIReferenceRoomFileList(string appName, long docID, string referFileIDs, int[] includeContentIDs)
        {
            string result = "fail";
            try
            {
                //Board, BoardGallary, Message, Approval, WebMail 마다 모델 생성해서 DB 추가
                //해당 파일은 물리적 경로에 따라 자료실에서 파일을 복사해 온다. 이때 동명인 파일이 있는 경우 파일명을 변경한다.
                if (!string.IsNullOrEmpty(referFileIDs))
                {
                    var fileIDs = referFileIDs.Split(',');

                    List<int> fileIDLists = new List<int>();
                    fileIDLists = fileIDs.Select(m => int.Parse(m)).ToList();
                    var files = _shareDB.GetShareFilesByCodes(fileIDLists);
                    string folderPath = "";

                    switch (appName)
                    {
                        case "Board":
                        case "BoardGallary":
                            var post = _boardDB.GetBoardPostByCode(docID);
                            folderPath = "/UploadResource/Board/Board_" + post.BoardID + "/Post_" + post.ID;
                            break;
                        case "Message":
                            folderPath = "/UploadResource/Message/Message_" + docID;
                            break;
                        case "WebMail":
                            folderPath = "/UploadResource/WebMail/WebMail_" + _accountID + "/Mail_" + docID;
                            break;
                        case "Approval":
                            folderPath = "/UploadResource/Approval/Document_" + docID;
                            break;
                    }

                    string ChkfolderPath = Server.MapPath("~" + folderPath);

                    bool exists_SubFolder = Directory.Exists(ChkfolderPath);
                    if (!exists_SubFolder)
                    {
                        Directory.CreateDirectory(ChkfolderPath);
                    }

                    string filePath = "";
                    string fileName = "";
                    foreach (var file in files)
                    {
                        fileName = file.FileName;

                        bool inculddFileChk = false;
                        if (includeContentIDs != null) {
                            for (int j = 0; j < includeContentIDs.Length; j++)
                            {
                                if (file.ID == includeContentIDs[j])
                                {
                                    inculddFileChk = true;
                                }
                            }
                        }

                        filePath = Server.MapPath("~" + folderPath + "/" + file.FileName);
                        bool chkExist = true;


                        string newFileName = Path.GetFileNameWithoutExtension(file.FileName);
                        string filExt = Path.GetExtension(file.FileName);
                        int i = 0;
                        //동일명 파일이름 재구성
                        while (chkExist)
                        {
                            bool existFile = System.IO.File.Exists(filePath);
                            if (!existFile)
                            {
                                string oriFilePath = Server.MapPath("~" + file.FilePath);
                                System.IO.File.Copy(oriFilePath, filePath);
                                chkExist = false;

                                switch (appName)
                                {
                                    case "Board":
                                    case "BoardGallary":
                                        BoardAttachment ba = new BoardAttachment
                                        {
                                            BoardPostID = docID,
                                            FileName = fileName,
                                            FilePath = folderPath + "/" + fileName,
                                            IncludeContent = inculddFileChk,
                                            FileSize = file.FileSize
                                        };
                                        _boardDB.AddBoardAttachment(ba);
                                        break;
                                    case "Message":
                                        MessageAttachment ma = new MessageAttachment
                                        {
                                            MessageID = docID,
                                            FileName = fileName,
                                            FilePath = folderPath + "/" + fileName,
                                            IncludeContent = inculddFileChk,
                                            FileSize = file.FileSize
                                        };
                                        _messageDB.AddMessageAttachment(ma);
                                        break;
                                    case "WebMail":
                                        //메일의 대용량 체크 => 100MB 1024*1024*100 = 104857600
                                        bool chkBig = false;
                                        if (file.FileSize > 104857600)
                                        {
                                            chkBig = true;
                                        }
                                        WebMailAttachment wa = new WebMailAttachment
                                        {
                                            MailID = docID,
                                            FileName = fileName,
                                            FilePath = folderPath + "/" + fileName,
                                            IncludeContent = inculddFileChk,
                                            FileSize = file.FileSize,
                                            IsBigData = chkBig
                                        };
                                        _mailDB.AddWebMailAttachment(wa);
                                        break;
                                    case "Approval":
                                        var als = _approvalDB.GetApprovalLinesByDocumentCode(docID);
                                        var al = als.Where(m => m.AccountID == _accountID).OrderByDescending(m => m.ApprovalType).FirstOrDefault();
                                        ApprovalAttachment aa = new ApprovalAttachment
                                        {
                                            ApprovalDocumentID = docID,
                                            ApprovalLineID = al.ID,
                                            FileName = fileName,
                                            FilePath = folderPath + "/" + fileName,
                                            FileSize = file.FileSize,
                                            RegDate = DateTime.Now
                                        };
                                        _approvalDB.AddApprovalAttachment(aa);
                                        break;
                                }
                            }
                            i = i + 1;
                            //파일명에 _i를 더함
                            fileName = newFileName + "_" + i + filExt;
                            filePath = Server.MapPath("~" + folderPath + "/" + fileName);
                        }
                    }
                }

                result = "success";
            }
            catch
            {
                result = "fail";
            }
            return result;
        }

        #endregion

        #region PDF 다운로드
        [HttpPost]
        [ValidateInput(false)]
        public FileResult ConvertorPDF(FormCollection collection)
        {
            string htmlString = collection["pdfContent"];
            string appLineHtml = collection["appLine"];
            string customDocumnetContentHtml = collection["customDocumnetContent"];
            string checkPage = collection["checkPage"];
            string pdfType = collection["pdfType"];
            string docType = "";
            string title = "";
            string docNumber = "";
            string keepYear = "";
            string isSecurity = "";
            string corName = "";
            string regDate = "";
            string name = "";
            string deptName = "";
            string sendName = "";
            string sendDate = "";
            string receiveDate = "";
            string docIdStr = "";

            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE html>");
            sb.Append("<html>");
            sb.Append("<head><meta http-equiv='Content-Type' content='text/html;charset=utf-8'/></head><body>");

            switch (pdfType)
            {
                case "approval":
                    docType = collection["docType"];
                    title = collection["title"];
                    docNumber = collection["docNumber"];
                    keepYear = collection["keepYear"];
                    isSecurity = collection["isSecurity"];
                    corName = collection["corName"];
                    regDate = collection["regDate"];
                    name = collection["name"];
                    deptName = collection["deptName"];
                    docIdStr = collection["docID"];

                    sb.Append("<div style='text-align:center;font-size:24px;font-weight:bold;padding: 10px 0;'>");
                    sb.Append(docType);
                    sb.Append("</div>");
                    sb.Append("<div style='padding:10px 5px;'>");
                    sb.Append(appLineHtml);
                    sb.Append("</div");
                    sb.Append("<div style='padding:10px 5px;'>");
                    sb.Append("<div style='border: 1px solid #eee;padding: 10px 4px;background: #fefefe;'>");
                    sb.Append("<table style='width:100%;border-spacing: 0;border-collapse: collapse;'>");
                    sb.Append("<colgroup>");
                    sb.Append("<col width='15%' />");
                    sb.Append("<col width='35%' />");
                    sb.Append("<col width='15%' />");
                    sb.Append("<col width='35%' />");
                    sb.Append("</colgroup>");
                    sb.Append("<tr>");
                    sb.Append("<td style='height: 46px;vertical-align: middle;padding-left: 16px;'>" + _Language.Get("문서번호") + "</td>");
                    sb.Append("<td style='height: 46px;vertical-align: middle;padding-left: 16px;'>" + docNumber + "</td>");
                    sb.Append("<td style='height: 46px;vertical-align: middle;padding-left: 16px;'>");
                    sb.Append("<span style='border-left:1px solid #d1d1d1;padding-left:10px;'>" + _Language.Get("보안문서 여부") + "</span>");
                    sb.Append("</td>");
                    sb.Append("<td style='height: 46px;vertical-align: middle;padding-left: 16px;'>" + isSecurity + "</td>");
                    sb.Append("</tr>");
                    sb.Append("<tr>");
                    sb.Append("<td style='height: 46px;vertical-align: middle;padding-left: 16px;'>" + _Language.Get("사업부") + "</td>");
                    sb.Append("<td style='height: 46px;vertical-align: middle;padding-left: 16px;'>" + corName + "</td>");
                    sb.Append("<td style='height: 46px;vertical-align: middle;padding-left: 16px;'>");
                    sb.Append("<span style='border-left:1px solid #d1d1d1;padding-left:10px;'>" + _Language.Get("작성일자") + "</span>");
                    sb.Append("</td>");
                    sb.Append("<td style='height: 46px;vertical-align: middle;padding-left: 16px;'>");
                    sb.Append(regDate);
                    sb.Append("</td>");
                    sb.Append("</tr>");
                    sb.Append("<tr>");
                    sb.Append("<td style='height: 46px;vertical-align: middle;padding-left: 16px;'>" + _Language.Get("작성자") + "</td>");
                    sb.Append("<td style='height: 46px;vertical-align: middle;padding-left: 16px;'>" + name + "</td>");
                    sb.Append("<td style='height: 46px;vertical-align: middle;padding-left: 16px;'>");
                    sb.Append("<span style='border-left:1px solid #d1d1d1;padding-left:10px;'>" + _Language.Get("작성부서") + "</span>");
                    sb.Append("</td>");
                    sb.Append("<td style='height: 46px;vertical-align: middle;padding-left: 16px;'>" + deptName + "</td>");
                    sb.Append("</tr>");
                    sb.Append("</table>");
                    sb.Append("</div>");
                    sb.Append("</div>");
                    sb.Append("<div style='padding:16px 5px 16px 10px;'>");
                    sb.Append("<span style='font-size:16px;'>" + _Language.Get("제목") + "</span> : <span style='font-size:16px;margin-left:10px;'>" + title + "</span>");
                    sb.Append("</div>");
                    //다국어 제목 추가사항 표시
                    switch (LCookie.ToLower()) {
                        case "ko-kr":
                        case "":
                            sb.Append("<div style='padding:0 5px;margin-bottom:16px;'>");
                            sb.Append("<div style='border: 1px solid #eee;padding: 10px;'>");
                            sb.Append("<div style='text-align: center;padding-bottom: 10px;'>");
                            sb.Append("본 인(본 팀)은 아래와 같이");
                            sb.Append("<span style='font-weight: bold;font-size:13px;'> < "+ title + " > </span>");
                            sb.Append("을 기획하오니 재가하여 주시기 바랍니다");
                            sb.Append("</div>");
                            sb.Append("<div style='text-align: center;'>");
                            sb.Append("<span style='margin-right:8px;'>-</span><span>"+_Language.Get("아래")+ "</span><span style='margin-left:8px;'>-</span>");
                            sb.Append("</div>");
                            sb.Append("</div>");
                            sb.Append("</div>");
                            break;
                        case "en-us":
                        case "zh-cn":
                            sb.Append("<div style='padding:0 5px;margin-bottom:16px;'>");
                            sb.Append("<div style='border: 1px solid #eee;padding: 10px;'>");
                            sb.Append("<div style='text-align: center;padding-bottom: 10px;'>");
                            sb.Append("This person (this team) plans");
                            sb.Append("<span style='font-weight: bold;font-size:13px;'> < " + title + " > </span>");
                            sb.Append("as follows, so please confirm and approve");
                            sb.Append("</div>");
                            sb.Append("<div style='text-align: center;'>");
                            sb.Append("-<span>" + _Language.Get("아래") + "</span>-");
                            sb.Append("</div>");
                            sb.Append("</div>");
                            sb.Append("</div>");
                            break;
                    }
                    
                    htmlString = sb + customDocumnetContentHtml + htmlString;
                    long docID = Convert.ToInt64(docIdStr);

                    //결재시 전달사항
                    var appHistories = _approvalDB.GetApprovalLineHistoriesByDocumentCode(docID);

                    var appParalleHis = _approvalDB.GetApprovalParalleLineHistoriesByDocumentCode(docID);

                    appHistories = appHistories.Where(m => !string.IsNullOrEmpty(m.Comment)).OrderBy(p => p.RegDate).ToList();
                    if (appHistories.Count() > 0) {
                        StringBuilder sbH = new StringBuilder();
                        sbH.Append("<div style='margin:10px 0; font-size: 12px;'>");
                        sbH.Append("<div style='line-height:30px;padding:0 0 0 2px;font-size: 12px;'>&nabla; " + _Language.Get("전달사항") + "</div>");
                        sbH.Append("<table style='width:100%;border-collapse:collapse;border-spacing:0px;font-size: 12px;'>");
                        foreach (var appH in appHistories)
                        {
                            Account appAccount = null;
                            if (appParalleHis.Where(m => m.ApprovalLineID == appH.ApprovalLineID).Count() >0)
                            {
                                var appParalles = appParalleHis.Where(m => m.ApprovalLineID == appH.ApprovalLineID).FirstOrDefault();

                                appAccount = appParalles.ApprovalParalleLine.Account;
                            }else
                            {
                                appAccount = appH.ApprovalLine.Account;
                            }
                            
                            //if (Model.ApprovalParalleLine.Where(m => m.ID == item.ApprovalLineID).Count() > 0)
                            //{
                            //    var appParalles = Model.ApprovalParalleLine.Where(m => m.ID == item.ApprovalLineID).FirstOrDefault();

                            //    var account = appParalles.Account;


                            //    var appAccount = appH.ApprovalLine.Account;
                            var aName = appAccount.AccountName + " " + appAccount.Position.PositionName;

                            sbH.Append("<tr>");
                            sbH.Append("<td style='border:solid #ddd;border-width: 1px 1px 0px 1px; padding:0 5px 0 5px;'>");
                            sbH.Append("<div style='float:left;line-height:24px;font-size: 12px;'>"+ aName + "</div>");
                            sbH.Append("<div style='float:left;width:1px;height:12px;margin:6px 5px 0 4px;border-left:1px solid #eee;'></div>");
                            sbH.Append("<div style='float:left;line-height:24px;font-size: 12px;'>"+ appH.RegDate.ToString("yyyy-MM-dd") + "</div>");
                            sbH.Append("</td>");
                            sbH.Append("</tr>");
                            sbH.Append("<tr>");
                            sbH.Append("<td style='border: solid #ddd;border-width: 0px 1px 1px 1px; padding:0 5px 0 5px;'>");
                            sbH.Append("<div style='line-height:24px;font-size: 12px;border-top:1px solid #eee;'>"+ appH.Comment + "</div>");
                            sbH.Append("</td>");
                            sbH.Append("</tr>");
                        }

                        sbH.Append("</table>");
                        sbH.Append("</div>");

                        htmlString = htmlString + sbH;

                    }

                    //댓글
                    var appcomment = _approvalDB.GetApprovalCommentsByDocumentCode(docID);

                    appcomment = appcomment.Where(m => !string.IsNullOrEmpty(m.Comment)).OrderBy(p => p.RegDate).ToList();

                    var appParalleLine = _approvalDB.GetApprovalParalleLineByDocumentCode(docID);

                    if (appcomment.Count() > 0)
                    {
                        StringBuilder sbH = new StringBuilder();
                        sbH.Append("<div style='margin:10px 0; font-size: 12px;'>");
                        sbH.Append("<div style='line-height:30px;padding:0 0 0 2px;font-size: 12px;'>&nabla; " + _Language.Get("댓글") + "</div>");
                        sbH.Append("<table style='width:100%;border-collapse:collapse;border-spacing:0px;font-size: 12px;'>");
                        foreach (var appC in appcomment)
                        {
                            Account appAccount = null;
                            if(appParalleLine.Where(m=>m.ID == appC.ApprovalLineID).Any())
                            {   
                                appAccount = appParalleLine.Where(m => m.ID == appC.ApprovalLineID).FirstOrDefault().Account;
                            }
                            else
                            {
                                appAccount = appC.ApprovalLine.Account;
                            }
                            //if (appcomment.Where(m => m.ApprovalLineID == appC.ApprovalLineID).Count() > 0)
                            //{
                            //    var appParalles = appParalleHis.Where(m => m.ApprovalLineID == appH.ApprovalLineID).FirstOrDefault();

                            //    appAccount = appParalles.ApprovalParalleLine.Account;
                            //}
                            //else
                            //{
                           // appAccount = appC.ApprovalLine.Account;
                            //}

                            //if (Model.ApprovalParalleLine.Where(m => m.ID == item.ApprovalLineID).Count() > 0)
                            //{
                            //    var appParalles = Model.ApprovalParalleLine.Where(m => m.ID == item.ApprovalLineID).FirstOrDefault();

                            //    var account = appParalles.Account;


                            //    var appAccount = appH.ApprovalLine.Account;
                            var aName = appAccount.AccountName + " " + appAccount.Position.PositionName;

                            sbH.Append("<tr>");
                            sbH.Append("<td style='border:solid #ddd;border-width: 1px 1px 0px 1px; padding:0 5px 0 5px;'>");
                            sbH.Append("<div style='float:left;line-height:24px;font-size: 12px;'>" + aName + "</div>");
                            sbH.Append("<div style='float:left;width:1px;height:12px;margin:6px 5px 0 4px;border-left:1px solid #eee;'></div>");
                            sbH.Append("<div style='float:left;line-height:24px;font-size: 12px;'>" + appC.RegDate.ToString("yyyy-MM-dd") + "</div>");
                            sbH.Append("</td>");
                            sbH.Append("</tr>");
                            sbH.Append("<tr>");
                            sbH.Append("<td style='border: solid #ddd;border-width: 0px 1px 1px 1px; padding:0 5px 0 5px;'>");
                            sbH.Append("<div style='line-height:24px;font-size: 12px;border-top:1px solid #eee;'>" + appC.Comment + "</div>");
                            sbH.Append("</td>");
                            sbH.Append("</tr>");
                        }

                        sbH.Append("</table>");
                        sbH.Append("</div>");

                        htmlString = htmlString + sbH;

                    }
                    //댓글 종료

                    //첨부파일
                    var docFiles = _approvalDB.GetApprovalAttachmentsByDocumentCode(docID);
                    if (docFiles.Count() > 0) {
                        StringBuilder sb2 = new StringBuilder();
                        sb2.Append("<div style='margin:10px 0; font-size: 12px;'>");
                        sb2.Append("<div style='line-height:30px;padding:0 0 0 2px;font-size: 12px;'>&nabla; " + _Language.Get("첨부파일") + "</div>");
                        sb2.Append("<table style='width:100%;border-collapse:collapse;border-spacing:0px;font-size: 12px;'>");

                        foreach (var file in docFiles) {
                            var account = file.ApprovalLine.Account;
                            string uploadName = account.AccountName;

                            sb2.Append("<tr>");
                            sb2.Append("<td style='border:1px solid #ddd;padding:0 5px 0 5px;'>");
                            sb2.Append("<div style='float:left;line-height:24px;font-size: 12px;'>"+ uploadName + "</div>");
                            sb2.Append("<div style='float:left;width:1px;height:12px;margin:6px 5px 0 4px;border-left:1px solid #eee;'></div>");
                            sb2.Append("<div style='float:left;line-height:24px;font-size: 12px;'>"+ file.RegDate.ToString("yyyy-MM-dd") + "</div>");
                            sb2.Append("<div style='float:left;width:1px;height:12px;margin:6px 5px 0 4px;border-left:1px solid #eee;'></div>");
                            sb2.Append("<div style='float:left;line-height:24px;font-size: 12px;'>"+ file.FileName + " </div>");
                            sb2.Append("</td></tr>");
                        }

                        sb2.Append("</table>");
                        sb2.Append("</div>");

                        htmlString = htmlString + sb2;
                    }

                    htmlString = htmlString + "</body></html>";
                    break;
                case "board":
                    title = collection["title"];

                    sb.Append("<div style='padding:16px 5px 16px 10px;'>");
                    sb.Append("<span style='font-size:16px;'" + _Language.Get("제목") + ":" + title + "</span>");
                    sb.Append("</div>");

                    htmlString = sb + htmlString + "</body></html>";

                    break;
                case "webMail":
                    title = collection["title"];
                    sendName = collection["sendName"];
                    sendDate = collection["sendDate"];
                    receiveDate = collection["receiveDate"];

                    sb.Append("<div style='padding:16px 5px 16px 10px;'>");
                    sb.Append("<span style='font-size:16px;'>" + _Language.Get("제목") + ":" + title + "</span>");
                    sb.Append("</div>");

                    sb.Append("<div style='padding:5px;'>");
                    sb.Append("<div style='padding: 10px 5px 22px 5px;border-bottom:1px solid #d1d1d1;'>");
                    sb.Append("<table style='width:100%;border-spacing:0;border-collapse: collapse;'>");
                    sb.Append("<tr>");
                    sb.Append("<th scope='col' width='80px' style='font-size:12px;vertical-align: top;text-align: left;'>" + _Language.Get("보낸사람") + "</th>");
                    sb.Append("<td style='font-size:12px;vertical-align: top;text-align: left;'>");
                    sb.Append("<span>" + sendName + "</span>");
                    sb.Append("</td>");
                    sb.Append("</tr>");
                    sb.Append("<tr>");
                    sb.Append("<td colspan='2'>");
                    sb.Append("<span style='font-size: 11px;color: #808080;display:inline-block;margin-top:10px;padding-right:6px;'>" + _Language.Get("보낸일시") + ":" + sendDate + "</span>");
                    sb.Append("<span style='font-size: 11px;color: #808080;display:inline-block;margin-top:10px;'>|&nbsp;&nbsp;" + _Language.Get("받은일시") + ":" + receiveDate + "</span>");
                    sb.Append("</td>");
                    sb.Append("</tr>");
                    sb.Append("</table>");
                    sb.Append("</div>");
                    sb.Append("</div>");
                    htmlString = sb + htmlString + "</body></html>";

                    break;
            }

            var htmlToPdf = new HtmlToPdfConverter();

            htmlToPdf.Margins.Left = 10;
            htmlToPdf.Margins.Right = 10;
            htmlToPdf.Margins.Top = 20;
            htmlToPdf.Margins.Bottom = 10;
            
            var pageOrientation = PageOrientation.Portrait;

            if (checkPage == "Landscape")
            {
                pageOrientation = PageOrientation.Landscape;
                htmlToPdf.Margins.Left = 20;
                htmlToPdf.Margins.Right = 10;
                htmlToPdf.Margins.Top = 10;
                htmlToPdf.Margins.Bottom = 10;
            }

            htmlToPdf.Size = PageSize.A4;
            htmlToPdf.Orientation = pageOrientation;

            FileResult fileResult = new FileContentResult(htmlToPdf.GeneratePdf(htmlString, null), "application/pdf");

            var fileName = string.Format("{0}.pdf", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));

            switch (pdfType) {
                case "approval":
                    docNumber = collection["docNumber"];
                    fileName = string.Format("{0}.pdf", docNumber);
                    break;
            }

            fileResult.FileDownloadName = fileName;
            return fileResult;
        }
        #endregion

        #region excel 다운로드
        public FileResult ConvertorExcel(int corID) {

            var fileName = string.Format("{0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
            using (var package = new ExcelPackage())
            {

                var worksheet = package.Workbook.Worksheets.FirstOrDefault(x => x.Name == _Language.Get("표준적요"));
                worksheet = package.Workbook.Worksheets.Add(_Language.Get("표준적요"));
                //worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                var standRemarks = _expAccountDB.GetExpStandRemarks(corID);
                int totalCount = standRemarks.Count();
                var list = standRemarks.ToList();

                worksheet.Column(1).Width = 60;
                worksheet.Column(2).Width = 60;

                worksheet.Column(3).Width = 30;
                worksheet.Column(4).Width = 30;
                worksheet.Column(5).Width = 30;
                worksheet.Column(6).Width = 30;
                worksheet.Column(7).Width = 30;
                worksheet.Column(8).Width = 30;
                worksheet.Column(9).Width = 30;
                worksheet.Column(10).Width = 30;

                worksheet.Column(11).Width = 60;
                worksheet.Column(12).Width = 30;
                worksheet.Column(13).Width = 60;
                worksheet.Column(14).Width = 30;
                worksheet.Column(15).Width = 60;
                worksheet.Column(16).Width = 30;
                worksheet.Column(17).Width = 60;

                worksheet.Cells[1, 1].Value = "Description_Kor";
                worksheet.Cells[1, 2].Value = "Description_Eng";
                worksheet.Cells[1, 3].Value = "Payment (General)";
                worksheet.Cells[1, 4].Value = "Corporate Card";
                worksheet.Cells[1, 5].Value = "Travel Exp.";
                worksheet.Cells[1, 6].Value = "E-TAX";
                worksheet.Cells[1, 7].Value = "CashAdv";
                worksheet.Cells[1, 8].Value = "VAT Rate";
                worksheet.Cells[1, 9].Value = "Using Y/N";
                worksheet.Cells[1, 10].Value = "VAT Category";
                worksheet.Cells[1, 11].Value = "Cr.Account";
                worksheet.Cells[1, 12].Value = "Cr.Account Number";
                worksheet.Cells[1, 13].Value = "Dr.Account";
                worksheet.Cells[1, 14].Value = "Dr.Account Number";
                worksheet.Cells[1, 15].Value = "VAT Account";
                worksheet.Cells[1, 16].Value = "VAT Account Number";
                worksheet.Cells[1, 17].Value = "Category";
                

                var dAreas = _expAccountDB.GetApprovalCorporations(); // ApprovalCorporation
                int z = 18;
                foreach (var dArea in dAreas) {
                    worksheet.Column(z).Width = 30;
                    worksheet.Cells[1, z].Value = dArea.AreaCode;
                    z = z + 1;
                }

                worksheet.Row(1).Height = 30;

                worksheet.Row(1).Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                worksheet.Row(1).Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;

                ExcelRange cells = worksheet.Cells[1, 1, 1, (z - 1)];

                // Assign borders
                cells.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                cells.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                cells.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                cells.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;

                Color colFromHex = System.Drawing.ColorTranslator.FromHtml("#e2efda");
                cells.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                cells.Style.Fill.BackgroundColor.SetColor(colFromHex);

                worksheet.View.FreezePanes(2, 3);

                worksheet.Column(8).Style.Numberformat.Format = "#,##0.00";
                worksheet.Column(12).Style.Numberformat.Format = "@";
                worksheet.Column(14).Style.Numberformat.Format = "@";
                worksheet.Column(16).Style.Numberformat.Format = "@";

                for (int i = 2; i <= (totalCount+1); i++) {
                    int j = i - 2;
                    worksheet.Row(i).Height = 20;
                    var item = list[j];
                    worksheet.Cells[i, 1].Value = item.Name;
                    worksheet.Cells[i, 2].Value = item.NameEng;
                    int payment = 0;
                    if (item.UseExp) {
                        payment = 1;
                    }
                    int card = 0;
                    if (item.UseCard) {
                        card = 1;
                    }
                    int trip = 0;
                    if (item.UseTrip)
                    {
                        trip = 1;
                    }
                    int etax = 0;
                    if (item.UseTax)
                    {
                        etax = 1;
                    }

                    int cashAdv = 0;
                    if (item.UsePre)
                    {
                        cashAdv = 1;
                    }

                    int useStr = 0;
                    if (item.UseYn)
                    {
                        useStr = 1;
                    }
                    worksheet.Cells[i, 3].Value = payment;
                    worksheet.Cells[i, 4].Value = card;
                    worksheet.Cells[i, 5].Value = trip;
                    worksheet.Cells[i, 6].Value = etax;
                    worksheet.Cells[i, 7].Value = cashAdv;
                    worksheet.Cells[i, 8].Value = item.VatRate;
                    worksheet.Cells[i, 9].Value = useStr;
                    var vatParent = item.ExpVatCategory;
                    if (vatParent.ID != 1) {
                        worksheet.Cells[i, 10].Value = vatParent.Category;
                    }

                    var childCr = item.ExpAccountStandRemark.Where(m => m.PartType == "D").FirstOrDefault();
                    if (childCr != null) {
                        worksheet.Cells[i, 11].Value = childCr.ExpAccount.NameEng;
                        worksheet.Cells[i, 12].Value = childCr.ExpAccount.MainAccountID;
                    }

                    var childDr = item.ExpAccountStandRemark.Where(m => m.PartType == "C").FirstOrDefault();
                    if (childDr != null)
                    {
                        worksheet.Cells[i, 13].Value = childDr.ExpAccount.NameEng;
                        worksheet.Cells[i, 14].Value = childDr.ExpAccount.MainAccountID;
                    }

                    var childV = item.ExpAccountStandRemark.Where(m => m.PartType == "V").FirstOrDefault();
                    if (childV != null)
                    {
                        if (childV.ID != 1) {
                            worksheet.Cells[i, 15].Value = childV.ExpAccount.NameEng;
                            worksheet.Cells[i, 16].Value = childV.ExpAccount.MainAccountID;
                        }
                        
                    }

                    var standCategory = item.ExpStandRemarkCategory;
                    if (standCategory != null) {
                        worksheet.Cells[i, 17].Value = standCategory.Name_Kor + " [ "+ standCategory.Name_Eng + " ]";
                    }

                    z = 18;
                    foreach (var dArea in dAreas)
                    {
                        var chk = item.ExpStandRemarkCorporation.Where(m => m.CorporationID == dArea.ID).Any();
                        if (chk)
                        {
                            worksheet.Cells[i, z].Value = 1;
                        }
                        else {
                            worksheet.Cells[i, z].Value = 0;
                        }
                        z = z + 1;
                    }
                }

                var FileBytesArray = package.GetAsByteArray();
                FileResult fileResult = new FileContentResult(FileBytesArray, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
                {
                    FileDownloadName = fileName
                };
                return fileResult;
            }

        }
        #endregion

        [AjaxOnly]
        public ActionResult LoadingInfomationView(int ing, int total, string callFunction)
        {
            ViewBag.ing = ing;
            ViewBag.total = total;
            ViewBag.callFunction = callFunction;
            return View();
        }

        [AjaxOnly]
        public ActionResult Clear()
        {
            return View();
        }

    }
}