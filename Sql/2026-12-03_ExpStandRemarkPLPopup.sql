/* =====================================================================
   표준적요별 손익범주 선택안내 팝업 설정 (재경팀)
   - 대상 DB : U_DTIR (GroupwareEntities)
   - 화면    : 경비기준정보관리 > 표준적요관리(손익범주)  (ExpStandRemarkPLController)
   - 레코드가 없는 표준적요는 '사용 안함'으로 간주 (신규 표준적요 기본값)
   - 재실행해도 안전하도록 작성 (IF NOT EXISTS)
   ===================================================================== */

IF OBJECT_ID(N'dbo.ExpStandRemarkPLPopup', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ExpStandRemarkPLPopup
    (
        ExpStandRemarkID INT            NOT NULL,
        UsePopup         BIT            NOT NULL CONSTRAINT DF_ExpStandRemarkPLPopup_UsePopup DEFAULT (0),
        GuideMessage     NVARCHAR(200)  NULL,
        ModifyAccountID  INT            NULL,
        ModifyDate       DATETIME       NULL,
        CONSTRAINT PK_ExpStandRemarkPLPopup PRIMARY KEY CLUSTERED (ExpStandRemarkID),
        -- 표준적요 삭제 시 설정도 함께 삭제
        CONSTRAINT FK_ExpStandRemarkPLPopup_ExpStandRemark FOREIGN KEY (ExpStandRemarkID)
            REFERENCES dbo.ExpStandRemark (ID) ON DELETE CASCADE
    );
END
GO

/* =====================================================================
   메뉴 등록: 경비기준정보관리 > 표준적요관리(손익범주)
   - 표준적요관리(ID 29) 바로 다음 순서로 넣고, 권한은 표준적요관리(29)와 동일하게 복사
   - 메뉴 아이콘: Views/Menu/WindowMenu.cshtml 의 .menuLeftMenu_{새 메뉴 ID}
   ===================================================================== */
IF NOT EXISTS (SELECT 1 FROM dbo.Menu WHERE ControllerName = N'ExpStandRemarkPL' AND ActionName = N'Index')
BEGIN
    SET XACT_ABORT ON;
    BEGIN TRAN;

    DECLARE @ParentID INT = (SELECT ParentID FROM dbo.Menu WHERE ID = 29);
    DECLARE @OrderNo  INT = (SELECT OrderNo  FROM dbo.Menu WHERE ID = 29) + 1;

    UPDATE dbo.Menu SET OrderNo = OrderNo + 1 WHERE ParentID = @ParentID AND OrderNo >= @OrderNo;

    INSERT INTO dbo.Menu (MenuName, ControllerName, ActionName, ClickType, ParentID, StateFlag, OrderNo)
    VALUES (N'표준적요관리(손익범주)', N'ExpStandRemarkPL', N'Index', 1, @ParentID, 1, @OrderNo);

    DECLARE @MenuID INT = SCOPE_IDENTITY();

    INSERT INTO dbo.GroupMenuAuth (AccountGroupID, MenuID, CreateAuth, UpdateAuth, DeleteAuth)
    SELECT AccountGroupID, @MenuID, CreateAuth, UpdateAuth, DeleteAuth
    FROM dbo.GroupMenuAuth WHERE MenuID = 29;

    COMMIT;
END
GO

SELECT ID, MenuName, ControllerName, ParentID, OrderNo FROM dbo.Menu WHERE ControllerName = N'ExpStandRemarkPL';
GO

/* 감사로그: ServiceDirectObject enum 에 '표준적요관리'(=46) 추가됨.
   ServiceAudit 를 코드표로 조회하는 화면/리포트가 있다면 46 = 표준적요관리 를 추가하세요. */


/* =====================================================================
   [선택] 최초 적용: 재경팀 전달 목록 기준 일괄 등록
   - 아래 @List 에 법인 ID(ExpCompanyID)와 표준적요코드, 안내 문구를 채워 실행
   - 이미 설정이 있으면 덮어씀
   ===================================================================== */
/*
DECLARE @ModifyAccountID INT = 0;   -- 작업자 계정 ID
DECLARE @List TABLE (ExpCompanyID INT, Code NVARCHAR(20), GuideMessage NVARCHAR(200));

INSERT INTO @List (ExpCompanyID, Code, GuideMessage) VALUES
 (1, N'0231', N'손익범주 확인'),
 (1, N'0415', N'손익범주 확인');

MERGE dbo.ExpStandRemarkPLPopup AS T
USING (
    SELECT sr.ID AS ExpStandRemarkID, l.GuideMessage
    FROM @List l
    JOIN dbo.ExpStandRemark sr ON sr.ExpCompanyID = l.ExpCompanyID AND sr.Code = l.Code
) AS S
ON T.ExpStandRemarkID = S.ExpStandRemarkID
WHEN MATCHED THEN
    UPDATE SET UsePopup = 1, GuideMessage = S.GuideMessage, ModifyAccountID = @ModifyAccountID, ModifyDate = GETDATE()
WHEN NOT MATCHED THEN
    INSERT (ExpStandRemarkID, UsePopup, GuideMessage, ModifyAccountID, ModifyDate)
    VALUES (S.ExpStandRemarkID, 1, S.GuideMessage, @ModifyAccountID, GETDATE());

-- 목록에 있으나 매칭되지 않은 코드 확인
SELECT l.* FROM @List l
LEFT JOIN dbo.ExpStandRemark sr ON sr.ExpCompanyID = l.ExpCompanyID AND sr.Code = l.Code
WHERE sr.ID IS NULL;
*/
