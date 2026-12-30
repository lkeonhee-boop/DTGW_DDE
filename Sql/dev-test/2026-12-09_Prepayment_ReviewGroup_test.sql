/* 개발 DB 테스트용 (커밋 제외): 선급금신청서(12) / 선급금정산서(1015) 강제 결재선에 검토그룹 3904 추가
   - 사업부 4 (Jeju Dream Tower), 검토자: 4(이건희), 2191(김지수) — E-Tax 테스트와 같은 구성
   - 진행 중 샘플 문서 696 J-CAR-2021-08-001 / 697 J-CAS-2021-08-001 (작성자 3301, 다음 결재 2270)에
     검토 단계를 현재 차례로 넣어 지출결의서 검토에서 조회/처리 가능하게 함 */
INSERT ApprovalForceAccount(AccountID, ApprovalDocumentTypeID, OrderNo, ApprovalType, CorporationID)
SELECT 3904, t.T, 1, 6, 4 FROM (VALUES (12),(1015)) t(T)
WHERE NOT EXISTS (SELECT 1 FROM ApprovalForceAccount f WHERE f.AccountID=3904 AND f.ApprovalDocumentTypeID=t.T AND f.CorporationID=4);

INSERT ApprovalParallelAccount(ApprovalDocumentTypeID, GroupID, AccountID, IsForce, CorporationID)
SELECT t.T, 3904, a.A, 0, 4 FROM (VALUES (12),(1015)) t(T) CROSS JOIN (VALUES (4),(2191)) a(A)
WHERE NOT EXISTS (SELECT 1 FROM ApprovalParallelAccount p WHERE p.GroupID=3904 AND p.ApprovalDocumentTypeID=t.T AND p.CorporationID=4 AND p.AccountID=a.A);

DECLARE @d BIGINT;
DECLARE c CURSOR LOCAL FAST_FORWARD FOR SELECT v FROM (VALUES (CAST(696 AS BIGINT)),(697)) x(v);
OPEN c; FETCH NEXT FROM c INTO @d;
WHILE @@FETCH_STATUS = 0
BEGIN
    IF NOT EXISTS (SELECT 1 FROM ApprovalLine WHERE ApprovalDocumentID = @d AND ApprovalType = 6)
    BEGIN
        UPDATE ApprovalLine SET OrderNo = OrderNo + 1, IsCurrent = 0 WHERE ApprovalDocumentID = @d AND ApprovalType <> 4 AND OrderNo >= 2;
        INSERT ApprovalLine(ApprovalDocumentID, AccountID, OrderNo, ApprovalType, IsCurrent, IsAlternative, IsApproval, DelegatorID, IsNotice, IsForce)
        VALUES (@d, 3904, 2, 6, 1, 0, 0, 0, 0, 1);
    END
    INSERT ApprovalParalleLine(ApprovalDocumentID, GroupID, AccountID, IsCurrent, IsAlternative, IsApproval, DelegatorID, IsNotice, IsForce)
    SELECT @d, 3904, a.A, 1, 0, 0, 0, 0, 0 FROM (VALUES (4),(2191)) a(A)
    WHERE NOT EXISTS (SELECT 1 FROM ApprovalParalleLine p WHERE p.ApprovalDocumentID = @d AND p.GroupID = 3904 AND p.AccountID = a.A);
    FETCH NEXT FROM c INTO @d;
END
CLOSE c; DEALLOCATE c;
