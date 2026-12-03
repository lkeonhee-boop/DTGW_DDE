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
    public partial class Board
    {
        public Board()
        {
            this.BoardManager = new HashSet<BoardManager>();
            this.BoardViewAccount = new HashSet<BoardViewAccount>();
            this.BoardOption = new HashSet<BoardOption>();
            this.BoardAccount = new HashSet<BoardAccount>();
            this.BoardCategory = new HashSet<BoardCategory>();
            this.BoardPost = new HashSet<BoardPost>();
        }

        [Key]
        public int ID { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("게시판명")]
        public string BoardName { get; set; }
        [CustomDisplayNameAttribute("게시판타입")]
        public bool BoardType { get; set; }//0:갤러리게시판 ,1:일반게시판
        [CustomDisplayNameAttribute("정렬번호")]
        public int OrderNo { get; set; }
        [CustomDisplayNameAttribute("사용여부")]
        public bool StateFlag { get; set; }
        public string BoardTypeStr
        {
            get
            {
                string s = _Language.Get("갤러리");
                if (BoardType)
                {
                    s = _Language.Get("일반");
                }
                return s;
            }
        }

        public virtual ICollection<BoardManager> BoardManager { get; set; }
        public virtual ICollection<BoardViewAccount> BoardViewAccount { get; set; }
        public virtual ICollection<BoardOption> BoardOption { get; set; }
        public virtual ICollection<BoardAccount> BoardAccount { get; set; }
        public virtual ICollection<BoardCategory> BoardCategory { get; set; }
        public virtual ICollection<BoardPost> BoardPost { get; set; }
    }

    public partial class BoardManager
    {
        [Key]
        public int ID { get; set; }
        [ForeignKey("Board")]
        public int BoardID { get; set; }
        [ForeignKey("Account")]
        public int AccountID { get; set; }

        public virtual Account Account { get; set; }
        public virtual Board Board { get; set; }
    }

    public partial class BoardAccount
    {
        [Key]
        public int ID { get; set; }
        [ForeignKey("Board")]
        public int BoardID { get; set; }
        [ForeignKey("Account")]
        public int AccountID { get; set; }
        [CustomDisplayNameAttribute("생성권한")]
        public bool CreateAuth { get; set; }
        [CustomDisplayNameAttribute("수정권한")]
        public bool UpdateAuth { get; set; }
        [CustomDisplayNameAttribute("삭제권한")]
        public bool DeleteAuth { get; set; }

        public virtual Board Board { get; set; }
        public virtual Account Account { get; set; }
    }

    public partial class BoardViewAccount
    {
        [Key]
        public int ID { get; set; }
        [ForeignKey("Board")]
        public int BoardID { get; set; }
        [ForeignKey("Account")]
        public int AccountID { get; set; }

        public virtual Account Account { get; set; }
        public virtual Board Board { get; set; }
    }

    public partial class BoardCategory
    {
        public BoardCategory()
        {
            this.BoardPostCategory = new HashSet<BoardPostCategory>();
        }

        [Key]
        public int ID { get; set; }
        [ForeignKey("Board")]
        public int BoardID { get; set; }
        [CustomRequired]
        [CustomDisplayNameAttribute("게시판 글분류명")]
        public string BoardCategoryName { get; set; }
        [CustomDisplayNameAttribute("정렬번호")]
        public int OrderNo { get; set; }
        [CustomDisplayNameAttribute("사용여부")]
        public bool StateFlag { get; set; }

        public virtual Board Board { get; set; }
        public virtual ICollection<BoardPostCategory> BoardPostCategory { get; set; }
    }

    public partial class BoardPost
    {
        public BoardPost()
        {
            this.BoardAttachment = new HashSet<BoardAttachment>();
            this.BoardComment = new HashSet<BoardComment>();
            this.BoardPostCategory = new HashSet<BoardPostCategory>();
            this.BoardPostAccount = new HashSet<BoardPostAccount>();
        }

        [Key]
        public long ID { get; set; }
        [ForeignKey("Board")]
        public int BoardID { get; set; }
        [ForeignKey("Account")]
        public int AccountID { get; set; }
        [CustomDisplayNameAttribute("제목")]
        [CustomRequiredAttribute]
        public string Title { get; set; }
        [CustomDisplayNameAttribute("게시내용")]
        public string PostContent { get; set; }
        [CustomDisplayNameAttribute("최상위게시여부")]
        public bool TopLocation { get; set; }
        [CustomDisplayNameAttribute("게시승인여부")]
        public bool ViewApproval { get; set; }
        [CustomDisplayNameAttribute("작성일시")]
        public DateTime RegDate { get; set; }
        [CustomDisplayNameAttribute("수정일시")]
        public DateTime UpdateDate { get; set; }
        [CustomDisplayNameAttribute("임시저장여부")]
        public bool SaveTemporary { get; set; }
        [CustomDisplayNameAttribute("부모게시글ID")]
        public long ParentID { get; set; }
        [CustomDisplayNameAttribute("게시글레벨")]
        public int TreeLevel { get; set; }
        [CustomDisplayNameAttribute("직계라인")]
        public string DirectLine { get; set; }

        public virtual Board Board { get; set; }
        public virtual Account Account { get; set; }
        public virtual ICollection<BoardAttachment> BoardAttachment { get; set; }
        public virtual ICollection<BoardComment> BoardComment { get; set; }
        public virtual ICollection<BoardPostCategory> BoardPostCategory { get; set; }
        public virtual ICollection<BoardPostAccount> BoardPostAccount { get; set; }
    }

    public partial class BoardPostCategory
    {
        [Key]
        public int ID { get; set; }
        [ForeignKey("BoardPost")]
        public long BoardPostID { get; set; }
        [ForeignKey("BoardCategory")]
        public int BoardCategoryID { get; set; }

        public virtual BoardCategory BoardCategory { get; set; }
        public virtual BoardPost BoardPost { get; set; }
    }

    public partial class BoardOption
    {
        [Key]
        public int ID { get; set; }
        [ForeignKey("Board")]
        public int BoardID { get; set; }
        [CustomDisplayNameAttribute("전체직원사용여부")]
        public bool AllUse { get; set; }
        [CustomDisplayNameAttribute("관리자사용여부")]
        public bool UseManager { get; set; }
        [CustomDisplayNameAttribute("카페고리사용여부")]
        public bool UseCategory { get; set; }
        [CustomDisplayNameAttribute("첨부파일사용여부")]
        public bool UseAttachments { get; set; }
        [CustomDisplayNameAttribute("게시글당첨부용량")]
        public int CapacityLimit { get; set; }
        [CustomDisplayNameAttribute("승인사용여부")]
        public bool UseReply { get; set; }
        [CustomDisplayNameAttribute("댓글사용여부")]
        public bool UseComment { get; set; }
        [CustomDisplayNameAttribute("열람자 보는여부")]
        public bool UseReading { get; set; }
        [CustomDisplayNameAttribute("전체직원시 작성여부")]
        public bool CreateAuth { get; set; }
        [CustomDisplayNameAttribute("전체직원시 게시글수정여부")]
        public bool UpdateAuth { get; set; }
        [CustomDisplayNameAttribute("전체직원시 게시글삭제여부")]
        public bool DeleteAuth { get; set; }
        [CustomDisplayNameAttribute("관리자 승인사용여부")]
        public bool ManagerApproval { get; set; }
        [CustomDisplayNameAttribute("관리자 삭제가능여부")]
        public bool ManagerDelete { get; set; }
        [CustomDisplayNameAttribute("관리자 수정가능여부")]
        public bool ManagerEdit { get; set; }
        [CustomDisplayNameAttribute("열람자 전체보는여부")]
        public bool ViewAll { get; set; }

        public virtual Board Board { get; set; }
    }

    public partial class BoardAttachment
    {
        [Key]
        public long ID { get; set; }
        [ForeignKey("BoardPost")]
        public long BoardPostID { get; set; }
        [CustomDisplayNameAttribute("파일명")]
        public string FileName { get; set; }
        [CustomDisplayNameAttribute("파일경로")]
        public string FilePath { get; set; }
        [CustomDisplayNameAttribute("파일용량")]
        public long FileSize { get; set; }
        [CustomDisplayNameAttribute("본문포함여부")]
        public bool IncludeContent { get; set; }

        public virtual BoardPost BoardPost { get; set; }
    }

    public partial class BoardComment
    {
        [Key]
        public long ID { get; set; }
        [ForeignKey("BoardPost")]
        public long BoardPostID { get; set; }
        [ForeignKey("Account")]
        public int AccountID { get; set; }
        [CustomDisplayNameAttribute("댓글")]
        public string Comment { get; set; }
        [CustomDisplayNameAttribute("작성일시")]
        public DateTime RegDate { get; set; }

        public virtual Account Account { get; set; }
        public virtual BoardPost BoardPost { get; set; }
    }

    public partial class BoardPostAccount
    {
        [Key]
        public long ID { get; set; }
        [ForeignKey("BoardPost")]
        public long BoardPostID { get; set; }
        [ForeignKey("Account")]
        public int AccountID { get; set; }
        [CustomDisplayNameAttribute("읽은일시")]
        public DateTime ReadDate { get; set; }

        public virtual Account Account { get; set; }
        public virtual BoardPost BoardPost { get; set; }
    }

}
