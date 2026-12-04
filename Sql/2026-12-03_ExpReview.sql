/* =====================================================================
   지출결의서 검토 (재경팀)
   - 대상 DB : U_DTIR (GroupwareEntities)
   - 화면    : 지출결의서 검토 (ExpReviewController)
   - 대상    : 상신된 지출결의서(일반, 법인카드) / E-Tax(거래처) / E-Tax(임직원)
   - 재실행해도 안전하도록 작성 (IF NOT EXISTS)

   ※ 배포 순서 주의: 이 스크립트를 먼저 실행한 뒤 프로그램을 배포해야 합니다.
     (라인 엔터티에 컬럼이 추가되므로, 컬럼이 없으면 기존 지출결의서 화면도 오류가 납니다)
   ===================================================================== */

/* ---------------------------------------------------------------------
   1. 라인 테이블에 검토 컬럼 추가 (5개 라인 테이블 동일)
      PLCategory      : 손익범주 1 영업 / 2 투자 / 3 재무 (NULL = 미지정)
      ReviewYn        : 검토 여부 0 미검토 / 1 검토완료
      ReviewAccountID : 마지막으로 검토 정보를 저장한 사람 (Account.ID)
      ReviewDate      : 마지막 저장 일시
   --------------------------------------------------------------------- */
DECLARE @tables TABLE (Name SYSNAME);
INSERT INTO @tables VALUES (N'ExpGeneral'), (N'ExpGeneralCardDetail'), (N'ExpTaxBill'), (N'ExpCustomerTaxBill'), (N'ExpETaxBill');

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

/* ---------------------------------------------------------------------
   2. 결의서 단위 검토 승인
      - 손익 라인이 모두 '검토완료'일 때 [검토 승인] 하면 1건 저장
      - 검토 승인 = 전자결재 검토 단계 결재(다음 결재자로 진행). 이후 결재 과정은 기존 방식 그대로
   --------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.ExpReviewDocument', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ExpReviewDocument
    (
        ApprovalDocumentID BIGINT   NOT NULL,
        ReviewAccountID    INT      NOT NULL,   -- 검토 승인자 (Account.ID)
        ReviewDate         DATETIME NOT NULL,
        CONSTRAINT PK_ExpReviewDocument PRIMARY KEY CLUSTERED (ApprovalDocumentID),
        CONSTRAINT FK_ExpReviewDocument_ApprovalDocument FOREIGN KEY (ApprovalDocumentID)
            REFERENCES dbo.ApprovalDocument (ID) ON DELETE CASCADE
    );
END
GO

/* 2-1. 검토 승인일 (2026-12-04)
      - ApproveDate = 검토 승인(전자결재 검토 단계 결재) 일시, 반려되면 NULL
      - 검토 의견은 따로 저장하지 않음: 검토 승인/반려 시 전자결재 검토 이력(ApprovalParalleLineHistory.Comment)에 기록 */
IF COL_LENGTH('dbo.ExpReviewDocument', 'ApproveDate') IS NULL
BEGIN
    ALTER TABLE dbo.ExpReviewDocument ADD ApproveDate DATETIME NULL;
END
GO
UPDATE dbo.ExpReviewDocument SET ApproveDate = ReviewDate WHERE ApproveDate IS NULL;   -- 기존 행 = 검토 승인 기록
GO

/* ---------------------------------------------------------------------
   3. 메뉴 등록: 표준적요관리(손익범주) 바로 다음 순서
      - 권한은 표준적요관리(ID 29)와 동일하게 복사 → 필요 시 권한관리 화면에서 조정
      - 메뉴 권한은 화면을 여는 데만 사용. 반려/저장/검토 승인은 결의서 결재선의 검토 단계 대상자가 자기 차례일 때만
      - 메뉴 아이콘: Views/Menu/WindowMenu.cshtml 의 .menuLeftMenu_{새 메뉴 ID}
   --------------------------------------------------------------------- */
IF NOT EXISTS (SELECT 1 FROM dbo.Menu WHERE ControllerName = N'ExpReview' AND ActionName = N'Index')
BEGIN
    SET XACT_ABORT ON;
    BEGIN TRAN;

    DECLARE @BaseID INT = ISNULL((SELECT TOP 1 ID FROM dbo.Menu WHERE ControllerName = N'ExpStandRemarkPL' AND ActionName = N'Index'), 29);
    DECLARE @ParentID INT = (SELECT ParentID FROM dbo.Menu WHERE ID = @BaseID);
    DECLARE @OrderNo  INT = (SELECT OrderNo  FROM dbo.Menu WHERE ID = @BaseID) + 1;

    UPDATE dbo.Menu SET OrderNo = OrderNo + 1 WHERE ParentID = @ParentID AND OrderNo >= @OrderNo;

    INSERT INTO dbo.Menu (MenuName, ControllerName, ActionName, ClickType, ParentID, StateFlag, OrderNo)
    VALUES (N'지출결의서 검토', N'ExpReview', N'Index', 1, @ParentID, 1, @OrderNo);

    DECLARE @MenuID INT = SCOPE_IDENTITY();

    INSERT INTO dbo.GroupMenuAuth (AccountGroupID, MenuID, CreateAuth, UpdateAuth, DeleteAuth)
    SELECT AccountGroupID, @MenuID, CreateAuth, UpdateAuth, DeleteAuth
    FROM dbo.GroupMenuAuth WHERE MenuID = 29;

    COMMIT;
END
GO

SELECT ID, MenuName, ControllerName, ParentID, OrderNo FROM dbo.Menu WHERE ControllerName = N'ExpReview';
GO

/* 감사로그: ServiceDirectObject enum 에 '지출결의서검토'(=47) 추가.
   라인 수정/검토 승인은 감사로그 > 지출결의서검토 > [상세] 에서 변경 전/후 확인 */
