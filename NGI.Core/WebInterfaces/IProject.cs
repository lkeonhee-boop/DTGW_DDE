using NGI.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.WebInterfaces
{
    public interface IProject
    {
        
        int GetFirstProjectIDByStatus(int status, int accountID);
        List<Project> GetProjectsByStatus(int projectStatus, int account);
        Project GetProjectByCode(int projectID);
        List<ProjectAttachment> GetProjectAttachmentsByProjectCode(int projectID);
        List<ProjectScheduleReservation> GetProjectScheduleReservationsByProjectCode(int projectID);
        List<ProjectContent> GetProjectContentsByProjectCode(int projectID);
        void DeleteProject(int projectID, bool saveAudit, int auditAccountID);
        void AddMemberToProject(int projectID, int[] idKey, bool saveAudit, int auditAccountID);
        void DeleteMemberToProject(int projectID, int[] idKey, bool saveAudit, int auditAccountID);
        void AddProject(Project project, bool saveAudit, int auditAccountID);
        void EditProject(Project project, bool saveAudit, int auditAccountID);
        ProjectAttachment GetProjectAttachmentByCode(int id);
        List<string> GetProjectAttachmentPathsByProjectCode(int projectID);
        void MoveSortingEvent(int newStatus, string eventID, int newOrder);
        ProjectContent GetProjectContentByCode(int id);
        List<ProjectAccount> GetProjectAccountsByProjectCode(int projectID);
        void AddProjectContent(ProjectContent pc, bool saveAudit, int auditAccountID);
        int GetMaxOrderNoByEventStatus(int projectID, int eventStatus);
        void DeleteEvent(int eventType, int id, bool saveAudit, int auditAccountID);
        void EditProjectContentAccount(int contentID, List<int> members, bool saveAudit, int auditAccountID);
        void EditProjectScheduleAccount(int psrID, List<int> members, bool saveAudit, int auditAccountID);
        void EditProjectContent(ProjectContent pc, bool saveAudit, int auditAccountID);
        void EditProjectScheduleReservation(ProjectScheduleReservation psr, bool saveAudit, int auditAccountID);
        void AddProjectScheduleReservation(ProjectScheduleReservation psr, bool saveAudit, int auditAccountID);
        ProjectScheduleReservation GetProjectScheduleReservationsByCode(int eventID);
        void AddProjectAttachment(ProjectAttachment pa, bool saveAudit, int auditAccountID);
        void DeleteProjectAttachment(ProjectAttachment file, bool saveAudit, int auditAccountID);
    }
}
