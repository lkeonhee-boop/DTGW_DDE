/* 개발 DB 테스트용 (커밋 제외): 지출결의서E-Tax(거래처 9, 임직원 10) 강제 결재선에 검토그룹 3904 추가
   - 사업부 4 (Jeju Dream Tower), 검토자: 4(이건희), 2191(김지수)
   - 지출결의서(일반, 법인카드)(4)와 같은 구성 → 상신하면 결재선에 검토 단계가 들어가 지출결의서 검토에 조회됨 */
INSERT ApprovalForceAccount(AccountID, ApprovalDocumentTypeID, OrderNo, ApprovalType, CorporationID)
SELECT 3904, t.T, 1, 6, 4 FROM (VALUES (9),(10)) t(T)
WHERE NOT EXISTS (SELECT 1 FROM ApprovalForceAccount f WHERE f.AccountID=3904 AND f.ApprovalDocumentTypeID=t.T AND f.CorporationID=4);

INSERT ApprovalParallelAccount(ApprovalDocumentTypeID, GroupID, AccountID, IsForce, CorporationID)
SELECT t.T, 3904, a.A, 0, 4 FROM (VALUES (9),(10)) t(T) CROSS JOIN (VALUES (4),(2191)) a(A)
WHERE NOT EXISTS (SELECT 1 FROM ApprovalParallelAccount p WHERE p.GroupID=3904 AND p.ApprovalDocumentTypeID=t.T AND p.CorporationID=4 AND p.AccountID=a.A);

/* 샘플 문서 954 J-ETE-2026-12-001 (E-Tax 임직원, 작성자 4) 결재선 보정
   - 상신 시 검토그룹 구성원(4, 2191)이 모두 결재선에 있어 검토 단계가 빠졌음 → 검토 단계를 현재 차례로 넣고
     검토그룹에 4(이건희)·2191 지정 → 이건희로 지출결의서 검토에서 조회/처리 가능 */
IF NOT EXISTS (SELECT 1 FROM ApprovalLine WHERE ApprovalDocumentID = 954 AND ApprovalType = 6)
BEGIN
    UPDATE ApprovalLine SET OrderNo = OrderNo + 1 WHERE ApprovalDocumentID = 954 AND ApprovalType <> 1 AND OrderNo >= 2;
    INSERT ApprovalLine(ApprovalDocumentID, AccountID, OrderNo, ApprovalType, IsCurrent, IsAlternative, IsApproval, DelegatorID, IsNotice, IsForce)
    VALUES (954, 3904, 2, 6, 1, 0, 0, 0, 0, 1);
END
INSERT ApprovalParalleLine(ApprovalDocumentID, GroupID, AccountID, IsCurrent, IsAlternative, IsApproval, DelegatorID, IsNotice, IsForce)
SELECT 954, 3904, a.A, 1, 0, 0, 0, 0, 0 FROM (VALUES (4),(2191)) a(A)
WHERE NOT EXISTS (SELECT 1 FROM ApprovalParalleLine p WHERE p.ApprovalDocumentID = 954 AND p.GroupID = 3904 AND p.AccountID = a.A);

/* 샘플 문서 955 J-ETV-2026-12-001 (E-Tax 거래처, 작성자 4): 정상 상신으로 검토 단계(2191) 생성됨
   → 작성자 본인은 검토그룹에서 자동 제외되므로 테스트용으로 4(이건희)를 검토그룹에 추가 */
INSERT ApprovalParalleLine(ApprovalDocumentID, GroupID, AccountID, IsCurrent, IsAlternative, IsApproval, DelegatorID, IsNotice, IsForce)
SELECT 955, 3904, 4, 1, 0, 0, 0, 0, 0
WHERE NOT EXISTS (SELECT 1 FROM ApprovalParalleLine p WHERE p.ApprovalDocumentID = 955 AND p.GroupID = 3904 AND p.AccountID = 4);
