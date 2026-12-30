/* =====================================================================
   지출결의서 검토 테스트 데이터 (개발 DB U_DTIR 전용 - 운영 실행 금지)
   - 기존 결의서 결재선에 검토 단계(ApprovalType 6, 검토그룹 3904)를 넣고
     검토그룹 구성원 = 이건희(Account.ID 4)
   - 원복: ExpReview_TestData_Restore.sql
   ---------------------------------------------------------------------
   문서                서식                 만들어지는 상태
   721 J-ERG-2021-08-006 지출결의서(법인카드)   회계 검토중 (내 차례)
   690 J-ERG-2021-08-001 지출결의서(일반)       회계 검토중 (내 차례)
   695 J-ETV-2021-08-001 E-Tax(거래처)          회계 검토중 (내 차례)
   694 J-ETE-2021-08-001 E-Tax(임직원)          회계 검토중 (내 차례)
   684 J-ERT-2021-07-007 지출결의서(교육,출장)   회계 검토중 (내 차례)
   474 J-ERG-2021-06-030 지출결의서(일반)       검토 전 (앞 결재자 차례)
   469 H-ERG-2021-06-001 지출결의서(일반)       검토 승인 (검토 단계 결재됨)
   ===================================================================== */
SET NOCOUNT ON;
SET XACT_ABORT ON;

IF OBJECT_ID('dbo.zz_ERTest_Docs') IS NOT NULL
BEGIN
    RAISERROR(N'이미 테스트 데이터가 있습니다. 먼저 ExpReview_TestData_Restore.sql 을 실행하세요.', 16, 1);
    RETURN;
END

DECLARE @Reviewer INT = 4;        -- 이건희
DECLARE @GroupID  INT = 3904;     -- 검토그룹 (기존 검토그룹 계정)

BEGIN TRAN;

-- 대상: InsertOrder = 검토 단계를 넣을 순서, Mode 1 = 검토 차례, 2 = 검토 전, 3 = 검토 승인
CREATE TABLE dbo.zz_ERTest_Docs (DocID BIGINT PRIMARY KEY, InsertOrder INT NOT NULL, Mode INT NOT NULL);
INSERT INTO dbo.zz_ERTest_Docs VALUES (721, 2, 1), (690, 2, 1), (695, 2, 1), (694, 2, 1), (684, 2, 1), (474, 3, 2), (469, 2, 3);

-- 백업 (원복용)
SELECT l.* INTO dbo.zz_ERTest_ApprovalLine FROM dbo.ApprovalLine l JOIN dbo.zz_ERTest_Docs t ON t.DocID = l.ApprovalDocumentID;
SELECT ISNULL(MAX(ID), 0) AS MaxHistoryID INTO dbo.zz_ERTest_MaxHist FROM dbo.ApprovalLineHistory;
SELECT 'G' AS Kind, x.ID, x.ReviewYn, x.PLCategory, x.ReviewAccountID, x.ReviewDate INTO dbo.zz_ERTest_Lines
FROM dbo.ExpGeneral x JOIN dbo.zz_ERTest_Docs t ON t.DocID = x.ApprovalDocumentID;
INSERT INTO dbo.zz_ERTest_Lines SELECT 'C', x.ID, x.ReviewYn, x.PLCategory, x.ReviewAccountID, x.ReviewDate
FROM dbo.ExpGeneralCardDetail x JOIN dbo.ExpGeneralCard c ON c.ID = x.GeneralCardID JOIN dbo.zz_ERTest_Docs t ON t.DocID = c.ApprovalDocumentID;
INSERT INTO dbo.zz_ERTest_Lines SELECT 'T', x.ID, x.ReviewYn, x.PLCategory, x.ReviewAccountID, x.ReviewDate
FROM dbo.ExpTaxBill x JOIN dbo.zz_ERTest_Docs t ON t.DocID = x.ApprovalDocumentID;
INSERT INTO dbo.zz_ERTest_Lines SELECT 'U', x.ID, x.ReviewYn, x.PLCategory, x.ReviewAccountID, x.ReviewDate
FROM dbo.ExpCustomerTaxBill x JOIN dbo.zz_ERTest_Docs t ON t.DocID = x.ApprovalDocumentID;
INSERT INTO dbo.zz_ERTest_Lines SELECT 'E', x.ID, x.ReviewYn, x.PLCategory, x.ReviewAccountID, x.ReviewDate
FROM dbo.ExpETaxBill x JOIN dbo.zz_ERTest_Docs t ON t.DocID = x.ApprovalDocumentID;

-- 라인 검토값 초기화 (깨끗한 상태에서 테스트)
UPDATE x SET ReviewYn = 0, PLCategory = NULL, ReviewAccountID = NULL, ReviewDate = NULL FROM dbo.ExpGeneral x JOIN dbo.zz_ERTest_Docs t ON t.DocID = x.ApprovalDocumentID;
UPDATE x SET ReviewYn = 0, PLCategory = NULL, ReviewAccountID = NULL, ReviewDate = NULL FROM dbo.ExpGeneralCardDetail x JOIN dbo.ExpGeneralCard c ON c.ID = x.GeneralCardID JOIN dbo.zz_ERTest_Docs t ON t.DocID = c.ApprovalDocumentID;
UPDATE x SET ReviewYn = 0, PLCategory = NULL, ReviewAccountID = NULL, ReviewDate = NULL FROM dbo.ExpTaxBill x JOIN dbo.zz_ERTest_Docs t ON t.DocID = x.ApprovalDocumentID;
UPDATE x SET ReviewYn = 0, PLCategory = NULL, ReviewAccountID = NULL, ReviewDate = NULL FROM dbo.ExpCustomerTaxBill x JOIN dbo.zz_ERTest_Docs t ON t.DocID = x.ApprovalDocumentID;
UPDATE x SET ReviewYn = 0, PLCategory = NULL, ReviewAccountID = NULL, ReviewDate = NULL FROM dbo.ExpETaxBill x JOIN dbo.zz_ERTest_Docs t ON t.DocID = x.ApprovalDocumentID;
DELETE r FROM dbo.ExpReviewDocument r JOIN dbo.zz_ERTest_Docs t ON t.DocID = r.ApprovalDocumentID;

-- 검토 단계 자리 만들기: InsertOrder 이후 결재자를 한 칸씩 뒤로
UPDATE l SET l.OrderNo = l.OrderNo + 1
FROM dbo.ApprovalLine l JOIN dbo.zz_ERTest_Docs t ON t.DocID = l.ApprovalDocumentID
WHERE l.ApprovalType <> 1 AND l.OrderNo >= t.InsertOrder;

-- 검토 차례(Mode 1): 기존 현재 결재자는 대기로
UPDATE l SET l.IsCurrent = 0
FROM dbo.ApprovalLine l JOIN dbo.zz_ERTest_Docs t ON t.DocID = l.ApprovalDocumentID
WHERE t.Mode = 1;

-- 검토 라인
INSERT INTO dbo.ApprovalLine (AccountID, ApprovalDocumentID, OrderNo, ApprovalType, IsCurrent, IsApproval, IsAlternative, DelegatorID, IsNotice, IsForce)
SELECT @GroupID, t.DocID, t.InsertOrder, 6,
       CASE WHEN t.Mode = 1 THEN 1 ELSE 0 END,
       CASE WHEN t.Mode = 3 THEN 1 ELSE 0 END,
       0, 0, 0, 0
FROM dbo.zz_ERTest_Docs t;

-- 검토그룹 구성원 (이건희)
INSERT INTO dbo.ApprovalParalleLine (ApprovalDocumentID, GroupID, AccountID, IsCurrent, IsAlternative, IsApproval, DelegatorID, IsNotice, IsForce)
SELECT t.DocID, @GroupID, @Reviewer,
       CASE WHEN t.Mode = 1 THEN 1 ELSE 0 END, 0,
       CASE WHEN t.Mode = 3 THEN 1 ELSE 0 END, 0, 0, 0
FROM dbo.zz_ERTest_Docs t;

-- 검토 승인 상태(Mode 3): 검토 이력(의견) + 라인 검토완료 + 검토 승인 기록
INSERT INTO dbo.ApprovalParalleLineHistory (ApprovalTypeID, ApprovalLineID, RegDate, Comment)
SELECT 6, p.ID, GETDATE(), N'[테스트] 검토 완료 - 영업 손익'
FROM dbo.ApprovalParalleLine p JOIN dbo.zz_ERTest_Docs t ON t.DocID = p.ApprovalDocumentID
WHERE t.Mode = 3 AND p.AccountID = @Reviewer AND p.GroupID = @GroupID;

UPDATE x SET ReviewYn = 1, PLCategory = 1, ReviewAccountID = @Reviewer, ReviewDate = GETDATE()
FROM dbo.ExpGeneral x JOIN dbo.zz_ERTest_Docs t ON t.DocID = x.ApprovalDocumentID JOIN dbo.ExpAccount a ON a.ID = x.ExpAccountID
WHERE t.Mode = 3 AND LEFT(a.MainAccountID, 1) BETWEEN '4' AND '9';

INSERT INTO dbo.ExpReviewDocument (ApprovalDocumentID, ReviewAccountID, ReviewDate, ApproveDate)
SELECT t.DocID, @Reviewer, GETDATE(), GETDATE() FROM dbo.zz_ERTest_Docs t WHERE t.Mode = 3;

COMMIT;

-- 결과
SELECT t.DocID, d.DocumentNo, t.Mode,
       STUFF((SELECT ', ' + CONCAT(l.OrderNo, ':', CASE l.ApprovalType WHEN 2 THEN N'합의' WHEN 4 THEN N'결재' WHEN 5 THEN N'결재완료' WHEN 6 THEN N'검토' ELSE CAST(l.ApprovalType AS NVARCHAR) END,
                                   CASE WHEN l.IsCurrent = 1 THEN N'(현재)' WHEN l.IsApproval = 1 THEN N'(완료)' ELSE N'' END)
              FROM dbo.ApprovalLine l WHERE l.ApprovalDocumentID = t.DocID AND l.ApprovalType <> 1 ORDER BY l.OrderNo FOR XML PATH('')), 1, 2, '') AS ApprovalLine
FROM dbo.zz_ERTest_Docs t JOIN dbo.ApprovalDocument d ON d.ID = t.DocID
ORDER BY t.Mode, t.DocID;
