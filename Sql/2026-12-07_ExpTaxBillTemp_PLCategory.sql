/* =====================================================================
   지출결의서E-Tax(거래처) / 지출결의서E-Tax(임직원) 작성 화면 - 손익범주 입력 (재경팀)
   - 대상 DB : U_DTIR (GroupwareEntities)
   - 작성 중 라인에 손익범주 보관 → 상신 시 라인 테이블로 복사
       E-Tax(거래처) 전자세금계산서 : ExpTaxBillTemp.PLCategory         → ExpTaxBill.PLCategory
       E-Tax(거래처) 일반           : ExpCustomerTaxBillTemp.PLCategory → ExpCustomerTaxBill.PLCategory
       E-Tax(임직원)                : ExpETaxBillTemp.PLCategory        → ExpETaxBill.PLCategory
     (라인 테이블의 PLCategory 는 2026-12-03_ExpReview.sql 에서 추가됨)
   - 규칙은 지출결의서(일반, 법인카드)와 같음 (2026-12-04_ExpGeneralTemp_PLCategory.sql 참고)
   - 재실행해도 안전하도록 작성 (IF NOT EXISTS)
   ===================================================================== */

IF COL_LENGTH(N'dbo.ExpTaxBillTemp', N'PLCategory') IS NULL
    ALTER TABLE dbo.ExpTaxBillTemp ADD PLCategory INT NULL;
GO

IF COL_LENGTH(N'dbo.ExpCustomerTaxBillTemp', N'PLCategory') IS NULL
    ALTER TABLE dbo.ExpCustomerTaxBillTemp ADD PLCategory INT NULL;
GO

IF COL_LENGTH(N'dbo.ExpETaxBillTemp', N'PLCategory') IS NULL
    ALTER TABLE dbo.ExpETaxBillTemp ADD PLCategory INT NULL;
GO

SELECT COL_LENGTH(N'dbo.ExpTaxBillTemp', N'PLCategory') AS ExpTaxBillTemp_PLCategory,
       COL_LENGTH(N'dbo.ExpCustomerTaxBillTemp', N'PLCategory') AS ExpCustomerTaxBillTemp_PLCategory,
       COL_LENGTH(N'dbo.ExpETaxBillTemp', N'PLCategory') AS ExpETaxBillTemp_PLCategory;
GO
