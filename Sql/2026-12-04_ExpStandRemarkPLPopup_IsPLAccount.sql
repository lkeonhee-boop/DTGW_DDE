/* =====================================================================
   표준적요관리(손익범주) - 손익계정여부 수정 기능
   - 대상 DB : U_DTIR (GroupwareEntities)
   - ExpStandRemarkPLPopup.IsPLAccount
       1 : Y, 0 : N  (화면에서 저장할 때 선택한 값 그대로)
       NULL / 레코드 없음 : 연결 계정(차변계정과목)으로 판단 (MainAccountID 첫자리 4~9 = 손익계정)
   - 결의서 작성화면 손익범주 표시/선택필수, 상신 시 손익범주 저장, 지출결의서 검토의 손익 라인 판단에 사용
   - 재실행해도 안전 (IF COL_LENGTH IS NULL)
   ===================================================================== */
IF COL_LENGTH(N'dbo.ExpStandRemarkPLPopup', N'IsPLAccount') IS NULL
    ALTER TABLE dbo.ExpStandRemarkPLPopup ADD IsPLAccount BIT NULL;
GO

/* 이미 있는 설정 레코드는 연결 계정 기준 값으로 채움 (Y = 1, N = 0) */
UPDATE p
SET    p.IsPLAccount = CASE WHEN LEFT(a.MainAccountID, 1) IN ('4','5','6','7','8','9') THEN 1 ELSE 0 END
FROM   dbo.ExpStandRemarkPLPopup p
OUTER APPLY (SELECT TOP 1 ea.MainAccountID
             FROM dbo.ExpAccountStandRemark x JOIN dbo.ExpAccount ea ON ea.ID = x.ExpAccountID
             WHERE x.StandRemarkID = p.ExpStandRemarkID AND x.PartType = 'C') a
WHERE  p.IsPLAccount IS NULL;
GO
