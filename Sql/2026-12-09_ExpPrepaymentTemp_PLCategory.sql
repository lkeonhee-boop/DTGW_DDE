/* =====================================================================
   2026-12-09 선급금신청서 / 선급금정산서 작성 화면 손익범주
   - 대상 DB : U_DTIR (GroupwareEntities)
   - 작성 중(Temp) 라인의 손익범주: 상신 시 ExpPrepayment.PLCategory / ExpAdjustment.PLCategory 로 복사
     (ExpPrepayment / ExpAdjustment 의 PLCategory 는 Sql/2026-12-09_ExpReview_Prepayment.sql 에서 추가)
   - PLCategory : 1 영업 / 2 투자 / 3 재무 (NULL = 미선택 → 상신 시 표준적요 기준 기본값 적용)
   - 재실행해도 안전하도록 작성

   ※ 배포 순서 주의: 이 스크립트를 먼저 실행한 뒤 프로그램을 배포해야 합니다.
   ===================================================================== */
IF COL_LENGTH(N'dbo.ExpPrepaymentTemp', N'PLCategory') IS NULL
    ALTER TABLE dbo.ExpPrepaymentTemp ADD PLCategory INT NULL;
GO
IF COL_LENGTH(N'dbo.ExpAdjustmentTemp', N'PLCategory') IS NULL
    ALTER TABLE dbo.ExpAdjustmentTemp ADD PLCategory INT NULL;
GO
