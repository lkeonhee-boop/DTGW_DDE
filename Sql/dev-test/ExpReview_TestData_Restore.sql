/* =====================================================================
   지출결의서 검토 테스트 데이터 원복 (개발 DB U_DTIR 전용)
   ExpReview_TestData_Setup.sql 실행 전 상태로 되돌림
   - 추가한 검토 라인 / 검토그룹 / 테스트 중 생긴 결재 이력 / 검토 승인 기록 삭제
   - 기존 결재선 순서·상태, 라인 검토값 복원
   ※ 감사로그(ServiceAudit)는 남김
   ===================================================================== */
SET NOCOUNT ON;
SET XACT_ABORT ON;

IF OBJECT_ID('dbo.zz_ERTest_Docs') IS NULL
BEGIN
    RAISERROR(N'원복할 테스트 데이터가 없습니다.', 16, 1);
    RETURN;
END

BEGIN TRAN;

DECLARE @maxHist BIGINT = (SELECT MaxHistoryID FROM dbo.zz_ERTest_MaxHist);

DELETE h FROM dbo.ApprovalParalleLineHistory h
JOIN dbo.ApprovalParalleLine p ON p.ID = h.ApprovalLineID
JOIN dbo.zz_ERTest_Docs t ON t.DocID = p.ApprovalDocumentID;

DELETE p FROM dbo.ApprovalParalleLine p JOIN dbo.zz_ERTest_Docs t ON t.DocID = p.ApprovalDocumentID;

DELETE h FROM dbo.ApprovalLineHistory h
JOIN dbo.ApprovalLine l ON l.ID = h.ApprovalLineID
JOIN dbo.zz_ERTest_Docs t ON t.DocID = l.ApprovalDocumentID
WHERE h.ID > @maxHist;

DELETE r FROM dbo.ExpReviewDocument r JOIN dbo.zz_ERTest_Docs t ON t.DocID = r.ApprovalDocumentID;

-- 추가된 결재 라인(검토 라인 등) 삭제 후 기존 라인 값 복원
DELETE l FROM dbo.ApprovalLine l JOIN dbo.zz_ERTest_Docs t ON t.DocID = l.ApprovalDocumentID
WHERE NOT EXISTS (SELECT 1 FROM dbo.zz_ERTest_ApprovalLine b WHERE b.ID = l.ID);

UPDATE l SET l.AccountID = b.AccountID, l.OrderNo = b.OrderNo, l.ApprovalType = b.ApprovalType, l.IsCurrent = b.IsCurrent,
             l.IsApproval = b.IsApproval, l.IsAlternative = b.IsAlternative, l.DelegatorID = b.DelegatorID
FROM dbo.ApprovalLine l JOIN dbo.zz_ERTest_ApprovalLine b ON b.ID = l.ID;

-- 테스트 중 지워진 결재 라인이 있으면 다시 넣음
SET IDENTITY_INSERT dbo.ApprovalLine ON;
INSERT INTO dbo.ApprovalLine (ID, AccountID, ApprovalDocumentID, OrderNo, ApprovalType, IsCurrent, IsApproval, IsAlternative, DelegatorID, IsNotice, IsForce)
SELECT b.ID, b.AccountID, b.ApprovalDocumentID, b.OrderNo, b.ApprovalType, b.IsCurrent, b.IsApproval, b.IsAlternative, b.DelegatorID, b.IsNotice, b.IsForce
FROM dbo.zz_ERTest_ApprovalLine b WHERE NOT EXISTS (SELECT 1 FROM dbo.ApprovalLine l WHERE l.ID = b.ID);
SET IDENTITY_INSERT dbo.ApprovalLine OFF;

UPDATE d SET d.IsApprovalEnd = 0 FROM dbo.ApprovalDocument d JOIN dbo.zz_ERTest_Docs t ON t.DocID = d.ID;

-- 라인 검토값
UPDATE x SET x.ReviewYn = b.ReviewYn, x.PLCategory = b.PLCategory, x.ReviewAccountID = b.ReviewAccountID, x.ReviewDate = b.ReviewDate
FROM dbo.ExpGeneral x JOIN dbo.zz_ERTest_Lines b ON b.Kind = 'G' AND b.ID = x.ID;
UPDATE x SET x.ReviewYn = b.ReviewYn, x.PLCategory = b.PLCategory, x.ReviewAccountID = b.ReviewAccountID, x.ReviewDate = b.ReviewDate
FROM dbo.ExpGeneralCardDetail x JOIN dbo.zz_ERTest_Lines b ON b.Kind = 'C' AND b.ID = x.ID;
UPDATE x SET x.ReviewYn = b.ReviewYn, x.PLCategory = b.PLCategory, x.ReviewAccountID = b.ReviewAccountID, x.ReviewDate = b.ReviewDate
FROM dbo.ExpTaxBill x JOIN dbo.zz_ERTest_Lines b ON b.Kind = 'T' AND b.ID = x.ID;
UPDATE x SET x.ReviewYn = b.ReviewYn, x.PLCategory = b.PLCategory, x.ReviewAccountID = b.ReviewAccountID, x.ReviewDate = b.ReviewDate
FROM dbo.ExpCustomerTaxBill x JOIN dbo.zz_ERTest_Lines b ON b.Kind = 'U' AND b.ID = x.ID;
UPDATE x SET x.ReviewYn = b.ReviewYn, x.PLCategory = b.PLCategory, x.ReviewAccountID = b.ReviewAccountID, x.ReviewDate = b.ReviewDate
FROM dbo.ExpETaxBill x JOIN dbo.zz_ERTest_Lines b ON b.Kind = 'E' AND b.ID = x.ID;

DECLARE @docs NVARCHAR(200) = STUFF((SELECT ',' + CAST(DocID AS NVARCHAR) FROM dbo.zz_ERTest_Docs FOR XML PATH('')), 1, 1, '');

DROP TABLE dbo.zz_ERTest_Lines;
DROP TABLE dbo.zz_ERTest_MaxHist;
DROP TABLE dbo.zz_ERTest_ApprovalLine;
DROP TABLE dbo.zz_ERTest_Docs;

COMMIT;

SELECT N'원복 완료: ' + @docs AS Result;
