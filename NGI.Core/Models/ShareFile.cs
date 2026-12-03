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
    public class ShareFolder
    {
        public ShareFolder()
        {
            this.ShareFile = new HashSet<ShareFile>();
        }
        [Key]
        public int ID { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("폴더명")]
        [RegularExpression(@"^[^\\\./:\*\?\""<>\|]{1}[^\\/:\*\?\""<>\|]{0,254}$", ErrorMessage = "폴더명은 특수문자 및 길이제한이 있습니다")]
        public string Name { get; set; }
        public int ParentID { get; set; }
        public string DirectLine { get; set; }
        [CustomDisplayNameAttribute("폴더경로")]
        public string FolderPath { get; set; }
        [CustomDisplayNameAttribute("생성일시")]
        public DateTime RegDate { get; set; }
        public virtual ICollection<ShareFile> ShareFile { get; set; }
    }

    public class ShareFile
    {
        [Key]
        public int ID { get; set; }
        [ForeignKey("ShareFolder")]
        public int FolderID { get; set; }
        [ForeignKey("Account")]
        public int AccountID { get; set; }
        [CustomDisplayNameAttribute("파일명")]
        public string FileName { get; set; }
        [CustomDisplayNameAttribute("파일경로")]
        public string FilePath { get; set; }
        [CustomDisplayNameAttribute("파일용량")]
        public long FileSize { get; set; }
        [CustomDisplayNameAttribute("생성일시")]
        public DateTime RegDate { get; set; }

        public virtual ShareFolder ShareFolder { get; set; }
        public virtual Account Account { get; set; }
    }
}
