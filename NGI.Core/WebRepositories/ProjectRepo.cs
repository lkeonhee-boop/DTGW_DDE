using NGI.Core.Models;
using NGI.Core.ViewModels;
using NGI.Core.WebInterfaces;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.WebRepositories
{
    public class ProjectRepo : IProject
    {
        protected GroupwareEntities _db;
        public ProjectRepo(GroupwareEntities db)
        {
            _db = db;
        }
      
        public int GetFirstProjectIDByStatus(int status, int accountID)
        {
            //status 0:진행중, 1:보류중, 2:완료
            var firstID = 0;
            firstID = _db.Project.Where(m => m.ProjectStatus == status && m.ProjectAccount.Where(p => p.AccountID == accountID).Any()).OrderBy(m => m.Name).Select(m => m.ID).FirstOrDefault();
            return firstID;
        }

        public List<Project> GetProjectsByStatus(int projectStatus, int account)
        {
            var projects = _db.Project.Where(m => m.ProjectStatus == projectStatus && m.ProjectAccount.Where(p => p.AccountID == account).Any()).OrderBy(m => m.Name).ToList();
            return projects;
        }

        public Project GetProjectByCode(int projectID)
        {
            var project = _db.Project.Find(projectID);
            return project;
        }

        public List<ProjectAttachment> GetProjectAttachmentsByProjectCode(int projectID)
        {
            var pas = _db.ProjectAttachment.Where(m => m.ProjectID == projectID).OrderByDescending(m => m.RegDate).ToList();
            return pas;
        }

        public List<ProjectScheduleReservation> GetProjectScheduleReservationsByProjectCode(int projectID)
        {
            var psrs = _db.ProjectScheduleReservation.Where(m => m.ProjectID == projectID).OrderBy(m => m.OrderNo).ToList();
            return psrs;
        }

        public List<ProjectContent> GetProjectContentsByProjectCode(int projectID)
        {
            var pcs = _db.ProjectContent.Where(m => m.ProjectID == projectID).OrderBy(m => m.OrderNo).ToList();
            return pcs;
        }

        public void DeleteProject(int projectID, bool saveAudit, int auditAccountID)
        {
            var project = _db.Project.Find(projectID);
            if (project != null)
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                _db.Project.Remove(project);
                _db.SaveChanges();
            }
        }

        public void AddMemberToProject(int projectID, int[] idKey, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            List<int> accountIDs = new List<int>(idKey);

            var preAccounts = _db.ProjectAccount.Where(m => m.ProjectID == projectID).ToList();
            foreach (var item in preAccounts)
            {
                if (!accountIDs.Where(m => m == item.AccountID).Any())
                {
                    _db.ProjectAccount.Remove(item);
                }
            }

            foreach (var item in accountIDs)
            {
                if (!preAccounts.Where(m => m.AccountID == item).Any())
                {
                    ProjectAccount pa = new ProjectAccount
                    {
                        ProjectID = projectID,
                        AccountID = item,
                        IsProjectManager = false
                    };
                    _db.ProjectAccount.Add(pa);
                }
            }
            _db.SaveChanges();
        }

        public void DeleteMemberToProject(int projectID, int[] idKey, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            List<int> accountIDs = new List<int>(idKey);
            var preAccounts = _db.ProjectAccount.Where(m => m.ProjectID == projectID).ToList();
            foreach (var item in preAccounts)
            {
                if (accountIDs.Where(m => m == item.AccountID).Any())
                {
                    _db.ProjectAccount.Remove(item);
                }
            }
            _db.SaveChanges();
        }

        public void AddProject(Project project, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.Project.Add(project);
            _db.SaveChanges();
        }

        public void EditProject(Project project, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.Entry(project).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public ProjectAttachment GetProjectAttachmentByCode(int id)
        {
            var file = _db.ProjectAttachment.Find(id);
            return file;
        }

        public List<string> GetProjectAttachmentPathsByProjectCode(int projectID)
        {
            var filePaths = _db.ProjectAttachment.Where(m => m.ProjectID == projectID).OrderBy(m => m.FileName).Select(m => m.FilePath).ToList();
            return filePaths;
        }

        //그리드 재정렬
        public void MoveSortingEvent(int newStatus, string eventID, int newOrder)
        {

            var arr = eventID.Split('_');
            int id = Convert.ToInt32(arr[1]);
            int startOrderNo = 0;
            int oriStatus = 0;
            List<ProjectContent> pcs = new List<ProjectContent>();
            List<ProjectScheduleReservation> psrs = new List<ProjectScheduleReservation>();

            if (newStatus < 0)
            {
                if (arr[0] == "0")
                {//contents
                    var content = _db.ProjectContent.Find(id);
                    startOrderNo = content.OrderNo;
                    oriStatus = content.EventStatus;
                    content.OrderNo = newOrder;
                    _db.Entry(content).State = EntityState.Modified;
                    pcs = _db.ProjectContent.Where(m => m.ID != id && m.EventStatus == oriStatus && m.ProjectID == content.ProjectID).ToList();
                    psrs = _db.ProjectScheduleReservation.Where(m => m.EventStatus == oriStatus && m.ProjectID == content.ProjectID).ToList();
                }
                else
                {
                    //schedule
                    var schedule = _db.ProjectScheduleReservation.Find(id);
                    startOrderNo = schedule.OrderNo;
                    oriStatus = schedule.EventStatus;
                    schedule.OrderNo = newOrder;
                    _db.Entry(schedule).State = EntityState.Modified;
                    pcs = _db.ProjectContent.Where(m => m.EventStatus == oriStatus && m.ProjectID == schedule.ProjectID).ToList();
                    psrs = _db.ProjectScheduleReservation.Where(m => m.ID != id && m.EventStatus == oriStatus && m.ProjectID == schedule.ProjectID).ToList();
                }

                List<ProjectEventVM> sortVms = new List<ProjectEventVM>();
                foreach (var item in pcs)
                {
                    ProjectEventVM vm = new ProjectEventVM
                    {
                        OrderNo = item.OrderNo,
                        ProjectContent = item
                    };
                    sortVms.Add(vm);
                }

                foreach (var item in psrs)
                {
                    ProjectEventVM vm = new ProjectEventVM
                    {
                        OrderNo = item.OrderNo,
                        ProjectScheduleReservation = item
                    };
                    sortVms.Add(vm);
                }
                sortVms = sortVms.OrderBy(m => m.OrderNo).ToList();
                int i = 1;
                foreach (var item in sortVms)
                {
                    if (i == newOrder)
                    {
                        i = i + 1;
                        if (item.ProjectContent == null)
                        {
                            var psr = item.ProjectScheduleReservation;
                            psr.OrderNo = i;
                            _db.Entry(psr).State = EntityState.Modified;
                        }
                        else
                        {
                            var pc = item.ProjectContent;
                            pc.OrderNo = i;
                            _db.Entry(pc).State = EntityState.Modified;
                        }
                    }
                    else
                    {
                        if (item.ProjectContent == null)
                        {
                            var psr = item.ProjectScheduleReservation;
                            psr.OrderNo = i;
                            _db.Entry(psr).State = EntityState.Modified;
                        }
                        else
                        {
                            var pc = item.ProjectContent;
                            pc.OrderNo = i;
                            _db.Entry(pc).State = EntityState.Modified;
                        }
                    }

                    i = i + 1;
                }
                _db.SaveChanges();
            }
            else
            {
                //그룹(ToDo,Working,Done)이 변경된 경우
                int projectID = 0;
                if (arr[0] == "0")
                {//contents
                    var content = _db.ProjectContent.Find(id);
                    startOrderNo = content.OrderNo;
                    oriStatus = content.EventStatus;
                    projectID = content.ProjectID;
                    content.OrderNo = newOrder;
                    content.EventStatus = newStatus;
                    _db.Entry(content).State = EntityState.Modified;
                    pcs = _db.ProjectContent.Where(m => m.ID != id && m.EventStatus == oriStatus && m.ProjectID == projectID).ToList();
                    psrs = _db.ProjectScheduleReservation.Where(m => m.EventStatus == oriStatus && m.ProjectID == projectID).ToList();
                }
                else
                {
                    //schedule
                    var schedule = _db.ProjectScheduleReservation.Find(id);
                    startOrderNo = schedule.OrderNo;
                    oriStatus = schedule.EventStatus;
                    projectID = schedule.ProjectID;
                    schedule.OrderNo = newOrder;
                    schedule.EventStatus = newStatus;
                    _db.Entry(schedule).State = EntityState.Modified;
                    pcs = _db.ProjectContent.Where(m => m.EventStatus == oriStatus && m.ProjectID == projectID).ToList();
                    psrs = _db.ProjectScheduleReservation.Where(m => m.ID != id && m.EventStatus == oriStatus && m.ProjectID == projectID).ToList();
                }

                List<ProjectEventVM> sortVms = new List<ProjectEventVM>();
                foreach (var item in pcs)
                {
                    ProjectEventVM vm = new ProjectEventVM
                    {
                        OrderNo = item.OrderNo,
                        ProjectContent = item
                    };
                    sortVms.Add(vm);
                }

                foreach (var item in psrs)
                {
                    ProjectEventVM vm = new ProjectEventVM
                    {
                        OrderNo = item.OrderNo,
                        ProjectScheduleReservation = item
                    };
                    sortVms.Add(vm);
                }
                sortVms = sortVms.OrderBy(m => m.OrderNo).ToList();
                int i = 1;

                foreach (var item in sortVms)
                {
                    if (item.ProjectContent == null)
                    {
                        var psr = item.ProjectScheduleReservation;
                        psr.OrderNo = i;
                        _db.Entry(psr).State = EntityState.Modified;
                    }
                    else
                    {
                        var pc = item.ProjectContent;
                        pc.OrderNo = i;
                        _db.Entry(pc).State = EntityState.Modified;
                    }

                    i = i + 1;
                }

                sortVms = new List<ProjectEventVM>();

                if (arr[0] == "0")
                {//contents
                    pcs = _db.ProjectContent.Where(m => m.ID != id && m.EventStatus == newStatus && m.ProjectID == projectID).ToList();
                    psrs = _db.ProjectScheduleReservation.Where(m => m.EventStatus == newStatus && m.ProjectID == projectID).ToList();
                }
                else
                {
                    //schedule
                    pcs = _db.ProjectContent.Where(m => m.EventStatus == newStatus && m.ProjectID == projectID).ToList();
                    psrs = _db.ProjectScheduleReservation.Where(m => m.ID != id && m.EventStatus == newStatus && m.ProjectID == projectID).ToList();
                }

                foreach (var item in pcs)
                {
                    ProjectEventVM vm = new ProjectEventVM
                    {
                        OrderNo = item.OrderNo,
                        ProjectContent = item
                    };
                    sortVms.Add(vm);
                }

                foreach (var item in psrs)
                {
                    ProjectEventVM vm = new ProjectEventVM
                    {
                        OrderNo = item.OrderNo,
                        ProjectScheduleReservation = item
                    };
                    sortVms.Add(vm);
                }
                sortVms = sortVms.OrderBy(m => m.OrderNo).ToList();
                i = 1;

                foreach (var item in sortVms)
                {
                    if (i == newOrder)
                    {
                        i = i + 1;
                        if (item.ProjectContent == null)
                        {
                            var psr = item.ProjectScheduleReservation;
                            psr.OrderNo = i;
                            _db.Entry(psr).State = EntityState.Modified;
                        }
                        else
                        {
                            var pc = item.ProjectContent;
                            pc.OrderNo = i;
                            _db.Entry(pc).State = EntityState.Modified;
                        }
                    }
                    else
                    {
                        if (item.ProjectContent == null)
                        {
                            var psr = item.ProjectScheduleReservation;
                            psr.OrderNo = i;
                            _db.Entry(psr).State = EntityState.Modified;
                        }
                        else
                        {
                            var pc = item.ProjectContent;
                            pc.OrderNo = i;
                            _db.Entry(pc).State = EntityState.Modified;
                        }
                    }

                    i = i + 1;
                }

                _db.SaveChanges();






            }
        }
        //이벤트 삭제시 재정렬
        private void reSortingEvent(int projectID, int eventStatus)
        {
            List<ProjectContent> pcs = new List<ProjectContent>();
            List<ProjectScheduleReservation> psrs = new List<ProjectScheduleReservation>();

            pcs = _db.ProjectContent.Where(m => m.EventStatus == eventStatus && m.ProjectID == projectID).ToList();
            psrs = _db.ProjectScheduleReservation.Where(m => m.EventStatus == eventStatus && m.ProjectID == projectID).ToList();

            List<ProjectEventVM> sortVms = new List<ProjectEventVM>();
            foreach (var item in pcs)
            {
                ProjectEventVM vm = new ProjectEventVM
                {
                    OrderNo = item.OrderNo,
                    ProjectContent = item
                };
                sortVms.Add(vm);
            }

            foreach (var item in psrs)
            {
                ProjectEventVM vm = new ProjectEventVM
                {
                    OrderNo = item.OrderNo,
                    ProjectScheduleReservation = item
                };
                sortVms.Add(vm);
            }
            sortVms = sortVms.OrderBy(m => m.OrderNo).ToList();
            int i = 1;

            foreach (var item in sortVms)
            {
                if (item.ProjectContent == null)
                {
                    var psr = item.ProjectScheduleReservation;
                    psr.OrderNo = i;
                    _db.Entry(psr).State = EntityState.Modified;
                }
                else
                {
                    var pc = item.ProjectContent;
                    pc.OrderNo = i;
                    _db.Entry(pc).State = EntityState.Modified;
                }
                i = i + 1;
            }

            _db.SaveChanges();
        }

        public ProjectContent GetProjectContentByCode(int id)
        {
            var content = _db.ProjectContent.Find(id);
            return content;
        }

        public List<ProjectAccount> GetProjectAccountsByProjectCode(int projectID)
        {
            var accounts = _db.ProjectAccount.Where(m => m.ProjectID == projectID).OrderByDescending(m => m.IsProjectManager).ToList();
            return accounts;
        }

        public int GetMaxOrderNoByEventStatus(int projectID, int eventStatus)
        {
            int maxOrderNo = 1;

            int chk1 = maxOrderNo + _db.ProjectContent.Where(m => m.ProjectID == projectID && m.EventStatus == eventStatus).DefaultIfEmpty().Max(p => p == null ? 0 : p.OrderNo);
            int chk2 = maxOrderNo + _db.ProjectScheduleReservation.Where(m => m.ProjectID == projectID && m.EventStatus == eventStatus).DefaultIfEmpty().Max(p => p == null ? 0 : p.OrderNo);
            if (chk1 > chk2)
            {
                maxOrderNo = chk1;
            }
            else
            {
                maxOrderNo = chk2;
            }
            return maxOrderNo;
        }

        public void AddProjectContent(ProjectContent pc, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.ProjectContent.Add(pc);
            _db.SaveChanges();
        }

        public void DeleteEvent(int eventType, int id, bool saveAudit, int auditAccountID)
        {
            if (eventType == 0)
            {
                var pc = _db.ProjectContent.Find(id);
                if (pc != null)
                {
                    _db.SaveAudit = saveAudit;
                    _db.AccountID = auditAccountID;
                    int status = pc.EventStatus;
                    int projectID = pc.ProjectID;
                    _db.ProjectContent.Remove(pc);
                    _db.SaveChanges();

                    reSortingEvent(projectID, status);
                }
            }
            else
            {
                var psr = _db.ProjectScheduleReservation.Find(id);
                if (psr != null)
                {
                    _db.SaveAudit = saveAudit;
                    _db.AccountID = auditAccountID;
                    int status = psr.EventStatus;
                    int projectID = psr.ProjectID;
                    int scheduleID = psr.ScheduleReservationID;
                    _db.ProjectScheduleReservation.Remove(psr);

                    //해당 스케쥴도 삭제한다.
                    var schedule = _db.ScheduleReservation.Find(scheduleID);
                    if (schedule != null)
                    {
                        _db.ScheduleReservation.Remove(schedule);
                    }
                    _db.SaveChanges();

                    reSortingEvent(projectID, status);
                }
            }
        }

        public void EditProjectContentAccount(int contentID, List<int> members, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            var pas = _db.ProjectContentAccount.Where(m => m.ProjectContentID == contentID).ToList();

            foreach (var pa in pas)
            {
                var chk = members.Where(m => m == pa.AccountID).Any();
                if (!chk)
                {
                    _db.ProjectContentAccount.Remove(pa);
                }
            }

            foreach (var id in members)
            {
                var chk = pas.Where(m => m.AccountID == id).Any();
                if (!chk)
                {
                    ProjectContentAccount pa = new ProjectContentAccount
                    {
                        ProjectContentID = contentID,
                        AccountID = id
                    };
                    _db.ProjectContentAccount.Add(pa);
                }
            }

            _db.SaveChanges();
        }

        public void EditProjectScheduleAccount(int psrID, List<int> members, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            var pas = _db.ProjectScheduleReservationAccount.Where(m => m.ProjectScheduleReservationID == psrID).ToList();

            foreach (var pa in pas)
            {
                var chk = members.Where(m => m == pa.AccountID).Any();
                if (!chk)
                {
                    _db.ProjectScheduleReservationAccount.Remove(pa);
                }
            }

            foreach (var id in members)
            {
                var chk = pas.Where(m => m.AccountID == id).Any();
                if (!chk)
                {
                    ProjectScheduleReservationAccount pa = new ProjectScheduleReservationAccount
                    {
                        ProjectScheduleReservationID = psrID,
                        AccountID = id
                    };
                    _db.ProjectScheduleReservationAccount.Add(pa);
                }
            }

            _db.SaveChanges();
        }

        public void EditProjectContent(ProjectContent pc, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.Entry(pc).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public void EditProjectScheduleReservation(ProjectScheduleReservation psr, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.Entry(psr).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public void AddProjectScheduleReservation(ProjectScheduleReservation psr, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.ProjectScheduleReservation.Add(psr);
            _db.SaveChanges();
        }

        public ProjectScheduleReservation GetProjectScheduleReservationsByCode(int eventID)
        {
            var psr = _db.ProjectScheduleReservation.Find(eventID);
            return psr;
        }

        public void AddProjectAttachment(ProjectAttachment pa, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.ProjectAttachment.Add(pa);
            _db.SaveChanges();
        }

        public void DeleteProjectAttachment(ProjectAttachment file, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.ProjectAttachment.Remove(file);
            _db.SaveChanges();
        }

    }
}
