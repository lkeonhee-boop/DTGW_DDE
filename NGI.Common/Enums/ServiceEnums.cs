using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Common.Enums
{
    public enum ServiceDirectObject
    {
        로그인 = 1,
        로그아웃,
        사용자정보,
        부서정보,
        직급정보,
        그룹권한,
        그룹,
        직원정보,
        비밀번호초기화,
        개인주소그룹,
        개인주소록,
        공유주소그룹,
        공유주소록,
        게시판관리,
        설문조사관리,
        자원예약관리,
        스케쥴관리,
        웹메일관리,
        전자결재관리,
        전자결재,
        웹메일,
        게시판,
        스케쥴,
        쪽지,
        설문조사,
        자원예약,
        주소록,
        자료실,
        프로젝트,
        프로젝트이벤트,
        법인정보,
        문서서식,
        결재선관리,
        알림설정,
        대리결재,
        결재문서회수,
        결재처리,
        전자결재알림,
        D365연동,
        월마감관리,
        접근권한관리,
        자금집행관리,
        지급요청일관리,
        세금계산서,
        개인정보,
        표준적요관리,   //2026-12-03 손익범주 팝업 설정 감사로그 (값 추가는 반드시 맨 뒤에)
        지출결의서검토, //2026-12-03 지출결의서 검토 (라인 수정/검토 승인)
    }

    public enum ServiceAct
    {
        시행 = 1,
        검색,
        생성,
        수정,
        삭제,
        업로드,
        다운로드,
        실패
    }
}
