/* =====================================================================
   표준적요관리(손익범주) - 손익계정여부 수정 기능
   - 대상 DB : U_DTIR (GroupwareEntities)
   - ExpStandRemarkPLPopup.IsPLAccount
       NULL : 연결 계정(차변계정과목)으로 판단 (MainAccountID 첫자리 4~9 = 손익계정)  ← 기본값
       1/0  : 재경팀이 지정한 값 (계정 기준과 다를 때만 저장)
   - 결의서 작성화면 손익범주 표시/선택필수, 상신 시 손익범주 저장, 지출결의서 검토의 손익 라인 판단에 사용
   - 재실행해도 안전 (IF COL_LENGTH IS NULL)
   ===================================================================== */
IF COL_LENGTH(N'dbo.ExpStandRemarkPLPopup', N'IsPLAccount') IS NULL
    ALTER TABLE dbo.ExpStandRemarkPLPopup ADD IsPLAccount BIT NULL;
GO
