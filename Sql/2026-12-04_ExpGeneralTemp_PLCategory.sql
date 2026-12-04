/* =====================================================================
   지출결의서(일반, 법인카드) 작성 화면 - 일반 / 법인카드 지출내역 손익범주 입력 (재경팀)
   - 대상 DB : U_DTIR (GroupwareEntities)
   - 작성 중 라인에 손익범주 보관 → 상신 시 라인 테이블로 복사
       일반     : ExpGeneralTemp.PLCategory           → ExpGeneral.PLCategory
       법인카드 : ExpGeneralCardDetailTemp.PLCategory → ExpGeneralCardDetail.PLCategory
     (라인 테이블의 PLCategory 는 2026-12-03_ExpReview.sql 에서 추가됨)
   - 손익범주 1 영업 / 2 투자 / 3 재무, null = 미선택
     · 손익계정 라인(비용계정 코드 첫 자리 4~9): 기본값 영업, 작성자가 변경 가능
     · 팝업 사용 표준적요(ExpStandRemarkPLPopup.UsePopup = 1): 안내 팝업 + 선택필수
     · 손익계정이 아닌 라인: 표시하지 않고 저장하지 않음
   - 재실행해도 안전하도록 작성 (IF NOT EXISTS)
   ===================================================================== */

IF COL_LENGTH(N'dbo.ExpGeneralTemp', N'PLCategory') IS NULL
    ALTER TABLE dbo.ExpGeneralTemp ADD PLCategory INT NULL;
GO

IF COL_LENGTH(N'dbo.ExpGeneralCardDetailTemp', N'PLCategory') IS NULL
    ALTER TABLE dbo.ExpGeneralCardDetailTemp ADD PLCategory INT NULL;
GO

SELECT COL_LENGTH(N'dbo.ExpGeneralTemp', N'PLCategory') AS ExpGeneralTemp_PLCategory,
       COL_LENGTH(N'dbo.ExpGeneralCardDetailTemp', N'PLCategory') AS ExpGeneralCardDetailTemp_PLCategory;
GO
