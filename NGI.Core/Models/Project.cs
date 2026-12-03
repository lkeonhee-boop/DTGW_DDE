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
    public partial class Project
    {
        public Project()
        {
            this.ProjectAccount = new HashSet<ProjectAccount>();
            this.ProjectScheduleReservation = new HashSet<ProjectScheduleReservation>();
            this.ProjectAttachment = new HashSet<ProjectAttachment>();
            this.ProjectContent = new HashSet<ProjectContent>();
        }

        [Key]
        public int ID { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("프로젝트명")]
        public string Name { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("프로젝트 시작일")]
        public DateTime StartDate { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("프로젝트 종료일")]
        public DateTime EndDate { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("프로젝트 진행률")]
        [Range(0, 100, ErrorMessage = "0 ~ 100%까지 가능합니다")]
        public int Progress { get; set; }
        [CustomDisplayNameAttribute("프로젝트 등록일시")]
        public DateTime RegDate { get; set; }
        [CustomDisplayNameAttribute("프로젝트 상태")]
        public int ProjectStatus { get; set; }//0:진행중, 1:보류중, 2:완료


        public virtual ICollection<ProjectAccount> ProjectAccount { get; set; }
        public virtual ICollection<ProjectScheduleReservation> ProjectScheduleReservation { get; set; }
        public virtual ICollection<ProjectAttachment> ProjectAttachment { get; set; }
        public virtual ICollection<ProjectContent> ProjectContent { get; set; }

    }

    public partial class ProjectAccount
    {
        [Key]
        public int ID { get; set; }
        [ForeignKey("Project")]
        public int ProjectID { get; set; }
        [ForeignKey("Account")]
        public int AccountID { get; set; }
        [CustomDisplayNameAttribute("프로젝트매니저 여부")]
        public bool IsProjectManager { get; set; }

        public virtual Project Project { get; set; }
        public virtual Account Account { get; set; }
    }

    public partial class ProjectScheduleReservation
    {

        public ProjectScheduleReservation()
        {
            this.ProjectScheduleReservationAccount = new HashSet<ProjectScheduleReservationAccount>();
        }

        [Key]
        public int ID { get; set; }
        [ForeignKey("Project")]
        public int ProjectID { get; set; }
        [ForeignKey("ScheduleReservation")]
        public int ScheduleReservationID { get; set; }
        [CustomDisplayNameAttribute("정렬번호")]
        public int OrderNo { get; set; }
        [CustomDisplayNameAttribute("태그칼라")]
        public string TagColor { get; set; }
        [CustomDisplayNameAttribute("이벤트 등록일시")]
        public DateTime RegDate { get; set; }
        [CustomDisplayNameAttribute("이벤트상태")]
        public int EventStatus { get; set; }//0:ToDo, 1:Working, 2:Done

        public virtual Project Project { get; set; }
        public virtual ScheduleReservation ScheduleReservation { get; set; }
        public virtual ICollection<ProjectScheduleReservationAccount> ProjectScheduleReservationAccount { get; set; }
    }

    public partial class ProjectScheduleReservationAccount
    {

        [Key]
        public int ID { get; set; }
        [ForeignKey("ProjectScheduleReservation")]
        public int ProjectScheduleReservationID { get; set; }
        [ForeignKey("Account")]
        public int AccountID { get; set; }

        public virtual ProjectScheduleReservation ProjectScheduleReservation { get; set; }
        public virtual Account Account { get; set; }

    }

    public partial class ProjectAttachment
    {
        [Key]
        public int ID { get; set; }
        [ForeignKey("Project")]
        public int ProjectID { get; set; }
        [ForeignKey("Account")]
        public int AccountID { get; set; }
        [CustomDisplayNameAttribute("파일명")]
        public string FileName { get; set; }
        [CustomDisplayNameAttribute("파일경로")]
        public string FilePath { get; set; }
        [CustomDisplayNameAttribute("파일용량")]
        public long FileSize { get; set; }
        [CustomDisplayNameAttribute("이벤트 등록일시")]
        public DateTime RegDate { get; set; }
        public virtual Project Project { get; set; }
        public virtual Account Account { get; set; }
    }

    public partial class ProjectContent
    {
        public ProjectContent()
        {
            this.ProjectContentAccount = new HashSet<ProjectContentAccount>();
        }

        [Key]
        public int ID { get; set; }
        [ForeignKey("Project")]
        public int ProjectID { get; set; }
        [CustomDisplayNameAttribute("이벤트내용")]
        public string Content { get; set; }
        [CustomDisplayNameAttribute("이벤트Text내용")]
        public string TextContent { get; set; }
        [CustomDisplayNameAttribute("이벤트 등록일시")]
        public DateTime RegDate { get; set; }
        [CustomDisplayNameAttribute("정렬번호")]
        public int OrderNo { get; set; }
        [CustomDisplayNameAttribute("태그칼라")]
        public string TagColor { get; set; }
        [CustomDisplayNameAttribute("이벤트상태")]
        public int EventStatus { get; set; }//0:ToDo, 1:Working, 2:Done


        public virtual Project Project { get; set; }
        public virtual ICollection<ProjectContentAccount> ProjectContentAccount { get; set; }
    }

    public partial class ProjectContentAccount
    {
        [Key]
        public int ID { get; set; }
        [ForeignKey("ProjectContent")]
        public int ProjectContentID { get; set; }
        [ForeignKey("Account")]
        public int AccountID { get; set; }
        public virtual ProjectContent ProjectContent { get; set; }
        public virtual Account Account { get; set; }
    }





}
