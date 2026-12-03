using ICSharpCode.SharpZipLib.Zip;
using NGI.Common.Enums;
using NGI.Common.Resources;
using NGI.Core.Models;
using NGI.Core.ViewModels;
using NGI.Core.WebInterfaces;
using NGI.Web.Filters;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;

namespace NGI.Web.Controllers
{
    [LoginCheck]
    public class ProjectController : BaseController
    {
        private readonly IServiceAuth _authDB;
        private readonly IProject _projectDB;
        private readonly ISchedule _scheduleDB;
        public ProjectController(IServiceAuth authDB, IProject projectDB, ISchedule scheduleDB)
        {
            _authDB = authDB;
            _projectDB = projectDB;
            _scheduleDB = scheduleDB;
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
            ViewBag.FirstProjectID = _projectDB.GetFirstProjectIDByStatus(0, _accountID);//0:진행중, 1:보류중, 2:완료
            return View();
        }

        [AjaxOnly]
        public ActionResult ProjectList(int projectStatus, string searchStr)
        {
            var projectList = _projectDB.GetProjectsByStatus(projectStatus, _accountID);
            if (!string.IsNullOrEmpty(searchStr))
            {
                projectList = projectList.Where(m => m.Name.Contains(searchStr)).OrderBy(m => m.Name).ToList();
            }
            ViewBag.SearchStr = searchStr;

            return View(projectList);
        }

        [AjaxOnly]
        public ActionResult ProjectView(int projectID)
        {
            var project = _projectDB.GetProjectByCode(projectID);
            return View(project);
        }

        [AjaxOnly]
        public ActionResult EventView(int projectID, string eventFilter, int?[] accounts)
        {
            List<ProjectContent> pcs = new List<ProjectContent>();
            List<ProjectScheduleReservation> psrs = new List<ProjectScheduleReservation>();
            //all, editor,schedule
            switch (eventFilter)
            {
                case "all":
                    pcs = _projectDB.GetProjectContentsByProjectCode(projectID);
                    psrs = _projectDB.GetProjectScheduleReservationsByProjectCode(projectID);
                    break;
                case "editor":
                    pcs = _projectDB.GetProjectContentsByProjectCode(projectID);
                    break;
                case "schedule":
                    psrs = _projectDB.GetProjectScheduleReservationsByProjectCode(projectID);
                    break;
            }

            var files = _projectDB.GetProjectAttachmentsByProjectCode(projectID);
            if (accounts != null)
            {
                if (accounts.Length > 0)
                {
                    List<int> ids = new List<int>();
                    foreach (var id in accounts)
                    {
                        int accountID = (int)id;
                        ids.Add(accountID);
                    }

                    pcs = pcs.Where(m => m.ProjectContentAccount.Where(p => ids.Contains(p.AccountID)).Any()).OrderBy(m => m.OrderNo).ToList();
                    psrs = psrs.Where(m => m.ProjectScheduleReservationAccount.Where(p => ids.Contains(p.AccountID)).Any()).OrderBy(m => m.OrderNo).ToList();
                    files = files.Where(m => ids.Contains(m.AccountID)).OrderByDescending(m => m.RegDate).ToList();
                }
            }

            //todos
            List<ProjectEventVM> todoVms = new List<ProjectEventVM>();
            var todoContents = pcs.Where(m => m.EventStatus == 0).OrderBy(m => m.OrderNo).ToList();
            var todoSchedules = psrs.Where(m => m.EventStatus == 0).OrderBy(m => m.OrderNo).ToList();
            foreach (var item in todoContents)
            {
                ProjectEventVM vm = new ProjectEventVM
                {
                    OrderNo = item.OrderNo,
                    ProjectContent = item
                };
                todoVms.Add(vm);
            }

            foreach (var item in todoSchedules)
            {
                ProjectEventVM vm = new ProjectEventVM
                {
                    OrderNo = item.OrderNo,
                    ProjectScheduleReservation = item
                };
                todoVms.Add(vm);
            }
            todoVms = todoVms.OrderBy(m => m.OrderNo).ToList();

            //workings
            List<ProjectEventVM> workingVms = new List<ProjectEventVM>();
            var workingContents = pcs.Where(m => m.EventStatus == 1).OrderBy(m => m.OrderNo).ToList();
            var workingSchedules = psrs.Where(m => m.EventStatus == 1).OrderBy(m => m.OrderNo).ToList();
            foreach (var item in workingContents)
            {
                ProjectEventVM vm = new ProjectEventVM
                {
                    OrderNo = item.OrderNo,
                    ProjectContent = item
                };
                workingVms.Add(vm);
            }

            foreach (var item in workingSchedules)
            {
                ProjectEventVM vm = new ProjectEventVM
                {
                    OrderNo = item.OrderNo,
                    ProjectScheduleReservation = item
                };
                workingVms.Add(vm);
            }
            workingVms = workingVms.OrderBy(m => m.OrderNo).ToList();
            //dones
            List<ProjectEventVM> doneVms = new List<ProjectEventVM>();
            var doneContents = pcs.Where(m => m.EventStatus == 2).OrderBy(m => m.OrderNo).ToList();
            var doneSchedules = psrs.Where(m => m.EventStatus == 2).OrderBy(m => m.OrderNo).ToList();
            foreach (var item in doneContents)
            {
                ProjectEventVM vm = new ProjectEventVM
                {
                    OrderNo = item.OrderNo,
                    ProjectContent = item
                };
                doneVms.Add(vm);
            }

            foreach (var item in doneSchedules)
            {
                ProjectEventVM vm = new ProjectEventVM
                {
                    OrderNo = item.OrderNo,
                    ProjectScheduleReservation = item
                };
                doneVms.Add(vm);
            }
            doneVms = doneVms.OrderBy(m => m.OrderNo).ToList();

            ViewBag.TodoVms = todoVms;
            ViewBag.WorkingVms = workingVms;
            ViewBag.DoneVms = doneVms;
            ViewBag.EventFilter = eventFilter;

            return View(files);
        }

        [AjaxOnly]
        [HttpPost]
        public string MoveSortingEvent(int newStatus, string eventID, int newOrder)
        {
            string result = "fail";
            try
            {
                _projectDB.MoveSortingEvent(newStatus, eventID, newOrder);
                result = "success";
            }
            catch
            {
                result = "fail";
            }

            return result;
        }

        [AjaxOnly]
        [HttpPost]
        public int GetFirstProjectID(int projectStatus)
        {
            int firstID = _projectDB.GetFirstProjectIDByStatus(projectStatus, _accountID);//0:진행중, 1:보류중, 2:완료
            return firstID;
        }

        #region 프로젝트 CUD
        [AjaxOnly]
        public ActionResult CreateProject()
        {
            var toDay = DateTime.Now;
            Project project = new Project
            {
                StartDate = toDay,
                EndDate = toDay.AddDays(7),
                Progress = 0,
                RegDate = toDay,
                ProjectStatus = 0,//0:진행중, 1:보류중, 2:완료
            };
            return View(project);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.생성, DirectObject = (int)ServiceDirectObject.프로젝트)]
        public ActionResult CreateProject(Project project)
        {
            if (ModelState.IsValid)
            {
                ProjectAccount pa = new ProjectAccount
                {
                    AccountID = _accountID,
                    IsProjectManager = true
                };

                project.RegDate = DateTime.Now;

                project.ProjectAccount.Add(pa);
                _projectDB.AddProject(project, true, _accountID);

                string folderPath = Server.MapPath("~/UploadResource/Project/Project_" + project.ID);
                bool existFolder = Directory.Exists(folderPath);
                if (!existFolder)
                {
                    Directory.CreateDirectory(folderPath);
                }

                string s = "projectCreateEditAfterProject('" + project.ID + "','" + project.ProjectStatus + "');";
                return JavaScript(s);
            }
            return View(project);
        }

        [AjaxOnly]
        public ActionResult EditProject(int projectID)
        {
            var project = _projectDB.GetProjectByCode(projectID);
            return View(project);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.프로젝트)]
        public ActionResult EditProject(Project project)
        {
            if (ModelState.IsValid)
            {
                project.RegDate = DateTime.Now;
                _projectDB.EditProject(project, true, _accountID);
                string s = "projectCreateEditAfterProject('" + project.ID + "','" + project.ProjectStatus + "');";
                return JavaScript(s);
            }
            return View(project);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.삭제, DirectObject = (int)ServiceDirectObject.프로젝트)]
        public string DeleteProject(int projectID)
        {
            string result = "fail";
            try
            {
                _projectDB.DeleteProject(projectID, true, _accountID);

                string folderPath = Server.MapPath("~/UploadResource/Project/Project_" + projectID);
                bool existFolder = Directory.Exists(folderPath);
                if (existFolder)
                {
                    Directory.Delete(folderPath, true);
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

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.프로젝트)]
        public void AddMemberToProject(int projectID, int[] idKey)
        {
            _projectDB.AddMemberToProject(projectID, idKey, true, _accountID);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.프로젝트)]
        public void DeleteMemberToProject(int projectID, int[] idKey)
        {
            _projectDB.DeleteMemberToProject(projectID, idKey, true, _accountID);
        }

        #region 컨텐츠이벤트 CUD
        [AjaxOnly]
        public ActionResult CreateProjectContent(int projectID)
        {
            ProjectContent pc = new ProjectContent
            {
                ProjectID = projectID,
                EventStatus = 0 //0:ToDo, 1:Working, 2:Done
            };

            var projectMembers = _projectDB.GetProjectAccountsByProjectCode(projectID);
            ViewBag.ProjectMembers = projectMembers;
            return View(pc);
        }

        [ValidateInput(false)]
        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.생성, DirectObject = (int)ServiceDirectObject.프로젝트이벤트)]
        public ActionResult CreateProjectContent(ProjectContent pc, int[] contentMember)
        {
            if (ModelState.IsValid)
            {
                var toDay = DateTime.Now;
                pc.RegDate = toDay;
                if (contentMember != null)
                {
                    foreach (var id in contentMember)
                    {
                        ProjectContentAccount pca = new ProjectContentAccount
                        {
                            AccountID = id
                        };
                        pc.ProjectContentAccount.Add(pca);
                    }
                }

                ProjectContentAccount pcaa = new ProjectContentAccount
                {
                    AccountID = _accountID
                };
                pc.ProjectContentAccount.Add(pcaa);

                pc.TextContent = Regex.Replace(pc.Content, @"<[^>]*>", string.Empty);
                pc.TextContent = pc.TextContent.Replace("\n", "");
                pc.TextContent = pc.TextContent.Replace("\r", "");
                pc.TextContent = pc.TextContent.Replace("\t", " ");

                //orderNo Max 값처리
                pc.OrderNo = _projectDB.GetMaxOrderNoByEventStatus(pc.ProjectID, pc.EventStatus);
                _projectDB.AddProjectContent(pc, true, _accountID);

                string s = "projectCallEventListView();";
                return JavaScript(s);
            }

            var projectMembers = _projectDB.GetProjectAccountsByProjectCode(pc.ProjectID);
            ViewBag.ProjectMembers = projectMembers;
            return View(pc);
        }

        [AjaxOnly]
        public ActionResult EditProjectContent(int eventID)
        {
            var projectContent = _projectDB.GetProjectContentByCode(eventID);

            var projectMembers = _projectDB.GetProjectAccountsByProjectCode(projectContent.ProjectID);
            ViewBag.ProjectMembers = projectMembers;
            return View(projectContent);
        }

        [ValidateInput(false)]
        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.프로젝트이벤트)]
        public ActionResult EditProjectContent(ProjectContent pc, int[] contentMember)
        {
            if (ModelState.IsValid)
            {
                var toDay = DateTime.Now;
                pc.RegDate = toDay;
                //작성자는 기본으로 추가, 기존인원 수정시 변경처리
                List<int> members = new List<int>();
                members.Add(_accountID);
                if (contentMember != null)
                {
                    foreach (var id in contentMember)
                    {
                        members.Add(id);
                    }
                }

                _projectDB.EditProjectContentAccount(pc.ID, members, true, _accountID);//멤버 재구성

                pc.TextContent = Regex.Replace(pc.Content, @"<[^>]*>", string.Empty);
                pc.TextContent = pc.TextContent.Replace("\n", "");
                pc.TextContent = pc.TextContent.Replace("\r", "");
                pc.TextContent = pc.TextContent.Replace("\t", " ");

                _projectDB.EditProjectContent(pc, true, _accountID);

                string s = "projectCallEventListView();";
                return JavaScript(s);
            }

            var projectMembers = _projectDB.GetProjectAccountsByProjectCode(pc.ProjectID);
            ViewBag.ProjectMembers = projectMembers;

            return View(pc);
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.삭제, DirectObject = (int)ServiceDirectObject.프로젝트이벤트)]
        public string DeleteEvent(int eventType, int id)
        {
            string result = "fail";

            _projectDB.DeleteEvent(eventType, id, true, _accountID);
            result = "success";

            return result;
        }
        #endregion

        #region 스케쥴이벤트 CUD
        [AjaxOnly]
        public ActionResult CreateProjectSchedule(int projectID)
        {

            var toDay = DateTime.Now;
            string startDayStr = toDay.ToString("yyyy-MM-dd 00:00");
            string endDayStr = toDay.ToString("yyyy-MM-dd 23:59");
            ScheduleReservation sr = new ScheduleReservation
            {
                AccountID = _accountID,
                OpenType = 1,//회사[1]/부서[2]/개인[3] : 프로젝트의 스케쥴은 기본값 회사공개
                Done = false,
                RepeatType = 0,//반복없음(0)/매년(1)/매월(2)
                IsNotice = false,
                EventColor = "#479b78",
                StartDate = Convert.ToDateTime(startDayStr),
                EndDate = Convert.ToDateTime(endDayStr)
            };

            ViewBag.ProjectID = projectID;
            var projectMembers = _projectDB.GetProjectAccountsByProjectCode(projectID);
            ViewBag.ProjectMembers = projectMembers;
            return View(sr);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.생성, DirectObject = (int)ServiceDirectObject.프로젝트이벤트)]
        public ActionResult CreateProjectSchedule(ScheduleReservation sr, int[] scheduleMember, int ProjectID, string TagColor)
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
                        case 3://개인공개
                            sr.EventColor = "#e87c87";
                            break;
                        case 2://부서공개
                            sr.EventColor = "#526ea7";
                            break;
                        case 1://회사공개
                            sr.EventColor = "#479b78";
                            break;
                    }

                    _scheduleDB.AddScheduleReservation(sr, false, _accountID);
                    //스케쥴 등록 => 기존 BL 이용
                    ProjectScheduleReservation psr = new ProjectScheduleReservation
                    {
                        ProjectID = ProjectID,
                        ScheduleReservationID = sr.ID,
                        OrderNo = _projectDB.GetMaxOrderNoByEventStatus(ProjectID, 0),//0 : Todo
                        TagColor = TagColor,
                        RegDate = DateTime.Now,
                        EventStatus = 0 //0 : Todo
                    };

                    if (scheduleMember != null)
                    {
                        foreach (var id in scheduleMember)
                        {
                            ProjectScheduleReservationAccount psra = new ProjectScheduleReservationAccount
                            {
                                AccountID = id
                            };
                            psr.ProjectScheduleReservationAccount.Add(psra);
                        }
                    }

                    ProjectScheduleReservationAccount pcaa = new ProjectScheduleReservationAccount
                    {
                        AccountID = _accountID
                    };
                    psr.ProjectScheduleReservationAccount.Add(pcaa);

                    _projectDB.AddProjectScheduleReservation(psr, true, _accountID);

                    //orderNo Max 값처리
                    string s = "projectCallEventListView();";
                    return JavaScript(s);
                }
                else
                {
                    ModelState.AddModelError("StartDate", _Language.Get("날짜값을 체크하세요"));
                    ModelState.AddModelError("EndDate", _Language.Get("날짜값을 체크하세요"));
                }
            }

            ViewBag.TagColor = TagColor;
            ViewBag.ScheduleMember = scheduleMember;
            ViewBag.ProjectID = ProjectID;
            var projectMembers = _projectDB.GetProjectAccountsByProjectCode(ProjectID);
            ViewBag.ProjectMembers = projectMembers;
            return View(sr);
        }

        [AjaxOnly]
        public ActionResult EditProjectSchedule(int eventID)
        {
            var psr = _projectDB.GetProjectScheduleReservationsByCode(eventID);
            var schedule = _scheduleDB.GetScheduleReservationByCode(psr.ScheduleReservationID);

            ViewBag.ProjectScheduleID = eventID;
            ViewBag.TagColor = psr.TagColor;
            ViewBag.ScheduleMember = psr.ProjectScheduleReservationAccount.Select(m => m.AccountID).ToArray();
            var projectMembers = _projectDB.GetProjectAccountsByProjectCode(psr.ProjectID);
            ViewBag.ProjectMembers = projectMembers;
            return View(schedule);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.수정, DirectObject = (int)ServiceDirectObject.프로젝트이벤트)]
        public ActionResult EditProjectSchedule(ScheduleReservation sr, int projectScheduleID, int[] scheduleMember, string TagColor)
        {
            var psr = _projectDB.GetProjectScheduleReservationsByCode(projectScheduleID);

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
                        case 3://개인공개
                            sr.EventColor = "#e87c87";
                            break;
                        case 2://부서공개
                            sr.EventColor = "#526ea7";
                            break;
                        case 1://회사공개
                            sr.EventColor = "#479b78";
                            break;
                    }

                    _scheduleDB.EditScheduleReservation(sr, false, _accountID);
                    //스케쥴 등록 => 기존 BL 이용

                    //작성자는 기본으로 추가, 기존인원 수정시 변경처리
                    List<int> members = new List<int>();
                    members.Add(_accountID);
                    if (scheduleMember != null)
                    {
                        foreach (var id in scheduleMember)
                        {
                            members.Add(id);
                        }
                    }

                    _projectDB.EditProjectScheduleAccount(psr.ID, members, true, _accountID);//멤버 재구성

                    psr.TagColor = TagColor;
                    psr.RegDate = DateTime.Now;

                    _projectDB.EditProjectScheduleReservation(psr, true, _accountID);

                    //orderNo Max 값처리
                    string s = "projectCallEventListView();";
                    return JavaScript(s);
                }
                else
                {
                    ModelState.AddModelError("StartDate", "날짜값을 체크하세요");
                    ModelState.AddModelError("EndDate", "날짜값을 체크하세요");
                }
            }


            ViewBag.ProjectScheduleID = projectScheduleID;
            ViewBag.TagColor = TagColor;
            ViewBag.ScheduleMember = scheduleMember;
            var projectMembers = _projectDB.GetProjectAccountsByProjectCode(psr.ProjectID);
            ViewBag.ProjectMembers = projectMembers;
            return View(sr);
        }
        #endregion

        #region 파일업로드
        [AjaxOnly]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.업로드, DirectObject = (int)ServiceDirectObject.프로젝트이벤트)]
        public ActionResult FileUploader(IEnumerable<HttpPostedFileBase> fileData, int projectID)
        {
            try
            {
                string fileName = "";
                foreach (var file in fileData)
                {
                    if (file != null && file.ContentLength > 0)
                    {
                        string newFileName = Path.GetFileNameWithoutExtension(file.FileName);
                        newFileName = newFileName.Replace(".", "_");
                        newFileName = Server.UrlDecode(newFileName);
                        string filExt = Path.GetExtension(file.FileName);
                        fileName = newFileName + filExt;
                        string filePath = Server.MapPath("~/UploadResource/Project/Project_" + projectID + "/" + fileName);

                        bool chkExist = true;
                        int i = 0;
                        //동일명 파일이름 재구성
                        while (chkExist)
                        {
                            bool existFile = System.IO.File.Exists(filePath);//변경된 파일경로로 다시 존재하는지 체크
                            if (!existFile)
                            {
                                file.SaveAs(filePath);
                                chkExist = false;

                                ProjectAttachment pa = new ProjectAttachment
                                {
                                    ProjectID = projectID,
                                    AccountID = _accountID,
                                    FileName = fileName,
                                    FilePath = "/UploadResource/Project/Project_" + projectID + "/" + fileName,
                                    FileSize = file.ContentLength,
                                    RegDate = DateTime.Now
                                };
                                _projectDB.AddProjectAttachment(pa, true, _accountID);

                            }
                            i = i + 1;
                            //파일명에 _i를 더함
                            fileName = newFileName + "_" + i + filExt;
                            filePath = Server.MapPath("~/UploadResource/Project/Project_" + projectID + "/" + fileName);
                        }

                    }
                }

                Content("Success");
            }
            catch
            {
                Content("Fail");
            }


            return Content("Success");
        }
        #endregion

        [HttpPost]
        public FileResult DownloadZipFile(int projectID)
        {
            string fpath = Server.MapPath("~/UploadResource/ProjectTemp/Project_" + projectID);

            bool exists_SubFolder = Directory.Exists(fpath);
            if (!exists_SubFolder)
            {
                Directory.CreateDirectory(fpath);
            }
            var fileName = string.Format("{0}_Files.zip", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
            var tempOutPutPath = Server.MapPath(Url.Content("/UploadResource/ProjectTemp/Project_" + projectID + "/")) + fileName;
            using (ZipOutputStream s = new ZipOutputStream(System.IO.File.Create(tempOutPutPath)))
            {
                s.SetLevel(9); // 0-9, 9 being the highest compression  

                byte[] buffer = new byte[4096];

                List<string> filePaths = new List<string>();
                filePaths = _projectDB.GetProjectAttachmentPathsByProjectCode(projectID);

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
        public FileResult Download(int fileID)
        {
            var mailFile = _projectDB.GetProjectAttachmentByCode(fileID);
            string filePath = mailFile.FilePath;
            string fileName = mailFile.FileName;

            var tempOutPutPath = Server.MapPath(Url.Content(filePath));
            byte[] finalResult = System.IO.File.ReadAllBytes(tempOutPutPath);

            if (finalResult == null || !finalResult.Any())
                throw new Exception(String.Format("No Files found with Image"));

            return File(finalResult, "application/plain", fileName);
        }

        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.삭제, DirectObject = (int)ServiceDirectObject.프로젝트이벤트)]
        public string DeleteProjectAttachment(int fileID)
        {
            string resulut = "fail";
            try
            {
                var file = _projectDB.GetProjectAttachmentByCode(fileID);

                string filePath = Server.MapPath(file.FilePath);
                bool existFileSurvey = System.IO.File.Exists(filePath);
                if (existFileSurvey)
                {
                    System.IO.File.Delete(filePath);
                }
                _projectDB.DeleteProjectAttachment(file, true, _accountID);

                resulut = "success";
            }
            catch
            {
                resulut = "fail";
            }
            return resulut;
        }

    }
}