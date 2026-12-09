/* =====================================================================
   2026-12-09 지출결의서 검토 대상 추가: 선급금신청서(CustomType 7) / 선급금정산서(10)
   - 대상 DB : U_DTIR (GroupwareEntities)
   - 라인 테이블 ExpPrepayment(선급금신청서), ExpAdjustment(선급금정산서)에 검토 컬럼 추가
     (2026-12-03_ExpReview.sql 과 같은 컬럼)
   - 재실행해도 안전하도록 작성 (IF NOT EXISTS)

   ※ 배포 순서 주의: 이 스크립트를 먼저 실행한 뒤 프로그램을 배포해야 합니다.
     (라인 엔터티에 컬럼이 추가되므로, 컬럼이 없으면 기존 선급금 화면도 오류가 납니다)
   ※ 검토 단계: 선급금신청서/선급금정산서 문서종류에도 결재선 강제 검토그룹(ApprovalForceAccount, ApprovalType 6)을
     설정해야 상신 시 검토 단계가 들어가고 지출결의서 검토 화면에 조회됩니다 (전자결재 관리 화면에서 설정).
   ===================================================================== */
DECLARE @tables TABLE (Name SYSNAME);
INSERT INTO @tables VALUES (N'ExpPrepayment'), (N'ExpAdjustment');

DECLARE @t SYSNAME, @sql NVARCHAR(MAX);
DECLARE c CURSOR LOCAL FAST_FORWARD FOR SELECT Name FROM @tables;
OPEN c;
FETCH NEXT FROM c INTO @t;
WHILE @@FETCH_STATUS = 0
BEGIN
    IF COL_LENGTH(N'dbo.' + @t, N'PLCategory') IS NULL
    BEGIN
        SET @sql = N'ALTER TABLE dbo.' + QUOTENAME(@t) + N' ADD
            PLCategory      INT      NULL,
            ReviewYn        BIT      NOT NULL CONSTRAINT ' + QUOTENAME(N'DF_' + @t + N'_ReviewYn') + N' DEFAULT (0),
            ReviewAccountID INT      NULL,
            ReviewDate      DATETIME NULL;';
        EXEC sp_executesql @sql;
    END
    FETCH NEXT FROM c INTO @t;
END
CLOSE c;
DEALLOCATE c;
GO

SELECT TABLE_NAME, COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME IN (N'ExpPrepayment', N'ExpAdjustment') AND COLUMN_NAME IN (N'PLCategory', N'ReviewYn', N'ReviewAccountID', N'ReviewDate')
ORDER BY TABLE_NAME, COLUMN_NAME;
GO
