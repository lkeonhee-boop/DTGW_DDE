using NGI.Core.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core
{
    public class GroupwareEntities : DbContext
    {
        public GroupwareEntities()
         : base("name=GroupwareEntities")
        {
            Database.SetInitializer<GroupwareEntities>(null);
        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();
        }

        public virtual DbSet<AccountGroup> AccountGroup { get; set; }
        public virtual DbSet<Account> Account { get; set; }
        public virtual DbSet<AccountVocManager> AccountVocManager { get; set; }
        public virtual DbSet<ServiceAudit> ServiceAudit { get; set; }
        public virtual DbSet<ServiceAuditDetail> ServiceAuditDetail { get; set; }
        public virtual DbSet<GroupMenuAuth> GroupMenuAuth { get; set; }
        public virtual DbSet<Menu> Menu { get; set; }
        public virtual DbSet<Department> Department { get; set; }
        public virtual DbSet<DepartmentAuthority> DepartmentAuthority { get; set; }
        public virtual DbSet<Position> Position { get; set; }
        public virtual DbSet<AccountDetail> AccountDetail { get; set; }
        public virtual DbSet<RoomService> RoomService { get; set; }
        public virtual DbSet<RoomAccount> RoomAccount { get; set; }
        public virtual DbSet<RoomAccountAttachment> RoomAccountAttachment { get; set; }
        public virtual DbSet<LoginAccount> LoginAccount { get; set; }
        public virtual DbSet<Board> Board { get; set; }
        public virtual DbSet<BoardManager> BoardManager { get; set; }
        public virtual DbSet<BoardAccount> BoardAccount { get; set; }
        public virtual DbSet<BoardViewAccount> BoardViewAccount { get; set; }
        public virtual DbSet<BoardCategory> BoardCategory { get; set; }
        public virtual DbSet<BoardPost> BoardPost { get; set; }
        public virtual DbSet<BoardPostCategory> BoardPostCategory { get; set; }
        public virtual DbSet<BoardOption> BoardOption { get; set; }
        public virtual DbSet<BoardAttachment> BoardAttachment { get; set; }
        public virtual DbSet<BoardComment> BoardComment { get; set; }
        public virtual DbSet<BoardPostAccount> BoardPostAccount { get; set; }
        public virtual DbSet<AddressEGroup> AddressEGroup { get; set; }
        public virtual DbSet<AddressEBook> AddressEBook { get; set; }
        public virtual DbSet<AddressSGroup> AddressSGroup { get; set; }
        public virtual DbSet<AddressSBook> AddressSBook { get; set; }
        public virtual DbSet<Survey> Survey { get; set; }
        public virtual DbSet<SurveyQuestion> SurveyQuestion { get; set; }
        public virtual DbSet<SurveySubjectiveAnswer> SurveySubjectiveAnswer { get; set; }
        public virtual DbSet<SurveyExample> SurveyExample { get; set; }
        public virtual DbSet<SurveyAnswer> SurveyAnswer { get; set; }
        public virtual DbSet<SurveyAccount> SurveyAccount { get; set; }
        public virtual DbSet<SurveyViewAccount> SurveyViewAccount { get; set; }
        public virtual DbSet<SurveyAttachment> SurveyAttachment { get; set; }
        public virtual DbSet<ScheduleBaseHoliday> ScheduleBaseHoliday { get; set; }
        public virtual DbSet<ScheduleHoliday> ScheduleHoliday { get; set; }
        public virtual DbSet<ScheduleReservation> ScheduleReservation { get; set; }
        public virtual DbSet<ResourceType> ResourceType { get; set; }
        public virtual DbSet<ResourceTarget> ResourceTarget { get; set; }
        public virtual DbSet<ResourceDetail> ResourceDetail { get; set; }
        public virtual DbSet<ResourceReservation> ResourceReservation { get; set; }

        public virtual DbSet<Message> Message { get; set; }
        public virtual DbSet<MessageAccount> MessageAccount { get; set; }
        public virtual DbSet<MessageAttachment> MessageAttachment { get; set; }

        public virtual DbSet<HelpGroup> HelpGroup { get; set; }
        public virtual DbSet<Help> Help { get; set; }

        public virtual DbSet<ShareFolder> ShareFolder { get; set; }

        public virtual DbSet<ShareFile> ShareFile { get; set; }

        public virtual DbSet<CompanyMailType> CompanyMailType { get; set; }
        public virtual DbSet<CompanyMail> CompanyMail { get; set; }
        public virtual DbSet<AccountMail> AccountMail { get; set; }
        public virtual DbSet<AccountEtcMail> AccountEtcMail { get; set; }
        public virtual DbSet<WebMailBoxType> WebMailBoxType { get; set; }
        public virtual DbSet<WebMailBox> WebMailBox { get; set; }
        public virtual DbSet<WebMailBoxFilter> WebMailBoxFilter { get; set; }
        public virtual DbSet<WebMailTag> WebMailTag { get; set; }
        public virtual DbSet<WebMail> WebMail { get; set; }
        public virtual DbSet<WebMailTagMark> WebMailTagMark { get; set; }
        public virtual DbSet<WebMailAttachment> WebMailAttachment { get; set; }
        public virtual DbSet<AccountMailSign> AccountMailSign { get; set; }
        public virtual DbSet<Project> Project { get; set; }
        public virtual DbSet<ProjectAccount> ProjectAccount { get; set; }
        public virtual DbSet<ProjectScheduleReservation> ProjectScheduleReservation { get; set; }
        public virtual DbSet<ProjectScheduleReservationAccount> ProjectScheduleReservationAccount { get; set; }
        public virtual DbSet<ProjectAttachment> ProjectAttachment { get; set; }
        public virtual DbSet<ProjectContent> ProjectContent { get; set; }
        public virtual DbSet<ProjectContentAccount> ProjectContentAccount { get; set; }

        public virtual DbSet<ApprovalCorporation> ApprovalCorporation { get; set; }
        public virtual DbSet<ApprovalCorporationAccount> ApprovalCorporationAccount { get; set; }
        public virtual DbSet<ApprovalPartBox> ApprovalPartBox { get; set; }
        public virtual DbSet<ApprovalPartDocumentBox> ApprovalPartDocumentBox { get; set; }
        public virtual DbSet<ApprovalDocumentType> ApprovalDocumentType { get; set; }
        public virtual DbSet<ApprovalForceAccount> ApprovalForceAccount { get; set; }
        public virtual DbSet<ApprovalParallelAccount> ApprovalParallelAccount { get; set; }
        public virtual DbSet<ApprovalSecurityType> ApprovalSecurityType { get; set; }
        public virtual DbSet<ApprovalSecurityTypeAccount> ApprovalSecurityTypeAccount { get; set; }
        public virtual DbSet<ApprovalAlternative> ApprovalAlternative { get; set; }
        public virtual DbSet<ApprovalDocument> ApprovalDocument { get; set; }
        public virtual DbSet<ApprovalRefferenceDocument> ApprovalRefferenceDocument { get; set; }
        public virtual DbSet<ApprovalPartDocument> ApprovalPartDocument { get; set; }
        public virtual DbSet<ApprovalAccountBox> ApprovalAccountBox { get; set; }
        public virtual DbSet<ApprovalAccountDocument> ApprovalAccountDocument { get; set; }
        public virtual DbSet<ApprovalDepartmentBox> ApprovalDepartmentBox { get; set; }
        public virtual DbSet<ApprovalDepartmentDocument> ApprovalDepartmentDocument { get; set; }
        public virtual DbSet<ApprovalLine> ApprovalLine { get; set; }
        public virtual DbSet<ApprovalParalleLine> ApprovalParalleLine { get; set; }
        public virtual DbSet<ApprovalType> ApprovalType { get; set; }
        public virtual DbSet<ApprovalLineHistory> ApprovalLineHistory { get; set; }
        public virtual DbSet<ApprovalParalleLineHistory> ApprovalParalleLineHistory { get; set; }
        public virtual DbSet<ApprovalComment> ApprovalComment { get; set; }
        public virtual DbSet<ApprovalParalleComment> ApprovalParalleComment { get; set; }
        public virtual DbSet<ApprovalAttachment> ApprovalAttachment { get; set; }
        public virtual DbSet<ApprovalDocumentBaseNumber> ApprovalDocumentBaseNumber { get; set; }
        public virtual DbSet<ApprovalLineManagement> ApprovalLineManagement { get; set; }
        public virtual DbSet<ApprovalLineSet> ApprovalLineSet { get; set; }
        public virtual DbSet<ApprovalAlert> ApprovalAlert { get; set; }

        public virtual DbSet<ExpAccount> ExpAccount { get; set; }
        public virtual DbSet<ExpAccountStandRemark> ExpAccountStandRemark { get; set; }
        public virtual DbSet<ExpBankGroup> ExpBankGroup { get; set; }
        public virtual DbSet<ExpCard> ExpCard { get; set; }
        public virtual DbSet<ExpCardApvList> ExpCardApvList { get; set; }
        public virtual DbSet<ExpCardCustomer> ExpCardCustomer { get; set; }
        public virtual DbSet<ExpCardMerch> ExpCardMerch { get; set; }
        public virtual DbSet<ExpCardUsePeriod> ExpCardUsePeriod { get; set; }
        public virtual DbSet<ExpCardUser> ExpCardUser { get; set; }
        public virtual DbSet<ExpComCode> ExpComCode { get; set; }
        public virtual DbSet<ExpCompany> ExpCompany { get; set; }
        public virtual DbSet<ExpCostCenter> ExpCostCenter { get; set; }
        public virtual DbSet<ExpCurrency> ExpCurrency { get; set; }
        public virtual DbSet<ExpCustomer> ExpCustomer { get; set; }
        public virtual DbSet<ExpExchangeRate> ExpExchangeRate { get; set; }
        public virtual DbSet<ExpGeneral> ExpGeneral { get; set; }
        public virtual DbSet<ExpGeneralCard> ExpGeneralCard { get; set; }
        public virtual DbSet<ExpGeneralCardDetail> ExpGeneralCardDetail { get; set; }
        public virtual DbSet<ExpGeneralCardDetailTemp> ExpGeneralCardDetailTemp { get; set; }
        public virtual DbSet<ExpGeneralCardTemp> ExpGeneralCardTemp { get; set; }
        public virtual DbSet<ExpGeneralTemp> ExpGeneralTemp { get; set; }
        public virtual DbSet<ExpStandRemark> ExpStandRemark { get; set; }
        public virtual DbSet<ExpTempAccount> ExpTempAccount { get; set; }
        public virtual DbSet<ExpTripPurpose> ExpTripPurpose { get; set; }
        public virtual DbSet<ExpVendGroup> ExpVendGroup { get; set; }
        public virtual DbSet<ExpPurchaseRequest> ExpPurchaseRequest { get; set; }
        public virtual DbSet<ExpPurchaseRequestTemp> ExpPurchaseRequestTemp { get; set; }
        public virtual DbSet<ExpPurchaseRequestCondition> ExpPurchaseRequestCondition { get; set; }
        public virtual DbSet<ExpVendor> ExpVendor { get; set; }
        public virtual DbSet<ExpVendorTemp> ExpVendorTemp { get; set; }
        public virtual DbSet<ExpTaxList> ExpTaxList { get; set; }
        public virtual DbSet<ExpCustomerTaxBill> ExpCustomerTaxBill { get; set; }
        public virtual DbSet<ExpTaxBill> ExpTaxBill { get; set; }
        public virtual DbSet<ExpCustomerTaxBillTemp> ExpCustomerTaxBillTemp { get; set; }
        public virtual DbSet<ExpTaxBillTemp> ExpTaxBillTemp { get; set; }
        public virtual DbSet<ExpApprovalCostCenter> ExpApprovalCostCenter { get; set; }
        public virtual DbSet<ExpETaxBill> ExpETaxBill { get; set; }
        public virtual DbSet<ExpETaxBillTemp> ExpETaxBillTemp { get; set; }
        public virtual DbSet<ExpPrepayment> ExpPrepayment { get; set; }
        public virtual DbSet<ExpPrepaymentTemp> ExpPrepaymentTemp { get; set; }
        public virtual DbSet<ExpTrafficTemp> ExpTrafficTemp { get; set; }
        public virtual DbSet<ExpTrafficAmtTemp> ExpTrafficAmtTemp { get; set; }
        public virtual DbSet<ExpTrafficEmpTemp> ExpTrafficEmpTemp { get; set; }
        public virtual DbSet<ExpTrafficAmt> ExpTrafficAmt { get; set; }
        public virtual DbSet<ExpTraffic> ExpTraffic { get; set; }
        public virtual DbSet<ExpTrafficEmp> ExpTrafficEmp { get; set; }
        public virtual DbSet<ExpSeparation> ExpSeparation { get; set; }
        public virtual DbSet<ExpSeparateStandRemark> ExpSeparateStandRemark { get; set; }
        public virtual DbSet<ExpSeparateHead> ExpSeparateHead { get; set; }
        public virtual DbSet<ExpSeparateHeadTemp> ExpSeparateHeadTemp { get; set; }
        public virtual DbSet<ExpSeparateFinancialPosition> ExpSeparateFinancialPosition { get; set; }
        public virtual DbSet<ExpSeparateFinancialPositionTemp> ExpSeparateFinancialPositionTemp { get; set; }
        public virtual DbSet<ExpPaymentReq> ExpPaymentReq { get; set; }
        public virtual DbSet<ExpPaymentTrans> ExpPaymentTrans { get; set; }
        public virtual DbSet<ExpPaymentDetail> ExpPaymentDetail { get; set; }
        public virtual DbSet<ExpStandRemarkCorporation> ExpStandRemarkCorporation { get; set; }
        public virtual DbSet<ExpVatCategory> ExpVatCategory { get; set; }
        public virtual DbSet<ExpRetailGroup> ExpRetailGroup { get; set; }
        public virtual DbSet<ExpStandRemarkCategory> ExpStandRemarkCategory { get; set; }
        public virtual DbSet<ExpStandRemarkPLPopup> ExpStandRemarkPLPopup { get; set; }
        public virtual DbSet<ExpReviewDocument> ExpReviewDocument { get; set; }
        public virtual DbSet<ExpAdjustment> ExpAdjustment { get; set; }
        public virtual DbSet<ExpAdjustmentPrepayment> ExpAdjustmentPrepayment { get; set; }
        public virtual DbSet<ExpAdjustmentTemp> ExpAdjustmentTemp { get; set; }
        public virtual DbSet<ExpPaymentStatus> ExpPaymentStatus { get; set; }
        public virtual DbSet<MonthDeadLine> MonthDeadLine { get; set; }
        public virtual DbSet<MonthDueDateManage> MonthDueDateManage { get; set; }
        public virtual DbSet<ApprovalLimitAmount> ApprovalLimitAmount { get; set; }
        public virtual DbSet<ApprovalNecessaryAccount> ApprovalNecessaryAccount { get; set; }

        public virtual DbSet<ApprovalCardPayInfoHistory> ApprovalCardPayInfoHistory { get; set; }
        public virtual DbSet<ApprovalGeneralPayInfoHistory> ApprovalGeneralPayInfoHistory { get; set; }
        public virtual DbSet<ApprovalTaxPayInfoHistory> ApprovalTaxPayInfoHistory { get; set; }
        public virtual DbSet<ApprovalCustomerTaxPayInfoHistory> ApprovalCustomerTaxPayInfoHistory { get; set; }
        public virtual DbSet<ApprovalETaxPayInfoHistory> ApprovalETaxPayInfoHistory { get; set; }
        public virtual DbSet<ApprovalPrePayInfoHistory> ApprovalPrePayInfoHistory { get; set; }




        public bool SaveAudit { get; set; }
        public int AccountID { get; set; }
        public override int SaveChanges()
        {
            if (SaveAudit)
            {
                long auditID = 0;
                auditID = this.ServiceAudit.Where(m => m.AccountID == AccountID).DefaultIfEmpty().Max(p => p == null ? 0 : p.ID);

                if (auditID != 0)
                {
                    var modifiedEntities = this.ChangeTracker.Entries()
                                            .Where(p => p.State == EntityState.Modified || p.State == EntityState.Added || p.State == EntityState.Deleted).ToList();

                    foreach (var change in modifiedEntities)
                    {
                        string oriStr = "";
                        string newStr = "";

                        int chkInt = 0;
                        if (change.State == EntityState.Added)
                        {
                            foreach (var prop in change.CurrentValues.PropertyNames)
                            {
                                string currentValue = "";
                                if (change.CurrentValues[prop] != null)
                                {
                                    currentValue = change.CurrentValues[prop].ToString();
                                    currentValue = currentValue.Replace(",", " ");
                                }

                                PropertyInfo propInfo = change.Entity.GetType().GetProperty(prop);
                                string name = "";
                                var att = propInfo.GetCustomAttributes(typeof(DisplayAttribute));
                                if (att.Count() > 0)
                                {
                                    var chk = (DisplayAttribute)att.FirstOrDefault();
                                    name = chk.Name;
                                }
                                else
                                {
                                    name = prop;
                                }

                                newStr += name + "|" + currentValue;
                                chkInt = chkInt + 1;
                                if (chkInt < change.CurrentValues.PropertyNames.Count())
                                {
                                    newStr += ",";
                                }

                            }
                        }
                        else if (change.State == EntityState.Modified)
                        {
                            var chks = change.GetDatabaseValues();

                            foreach (var prop in change.OriginalValues.PropertyNames)
                            {
                                PropertyInfo propInfo = change.Entity.GetType().GetProperty(prop);
                                string name = "";
                                var att = propInfo.GetCustomAttributes(typeof(DisplayAttribute));
                                if (att.Count() > 0)
                                {
                                    var chk = (DisplayAttribute)att.FirstOrDefault();
                                    name = chk.Name;
                                }
                                else
                                {
                                    name = prop;
                                }

                                string originalValue = "";
                                string currentValue = "";
                                if (chks.GetValue<object>(prop) != null)
                                {
                                    originalValue = chks.GetValue<object>(prop).ToString();
                                    originalValue = originalValue.Replace(",", " ");
                                }
                                if (change.CurrentValues[prop] != null)
                                {
                                    currentValue = change.CurrentValues[prop].ToString();
                                    currentValue = currentValue.Replace(",", " ");
                                }
                                oriStr += name + "|" + originalValue;
                                newStr += name + "|" + currentValue;
                                chkInt = chkInt + 1;
                                if (chkInt < change.CurrentValues.PropertyNames.Count())
                                {
                                    oriStr += ",";
                                    newStr += ",";
                                }

                            }
                        }
                        else if (change.State == EntityState.Deleted)
                        {
                            foreach (var prop in change.OriginalValues.PropertyNames)
                            {
                                PropertyInfo propInfo = change.Entity.GetType().GetProperty(prop);
                                string name = "";
                                var att = propInfo.GetCustomAttributes(typeof(DisplayAttribute));
                                if (att.Count() > 0)
                                {
                                    var chk = (DisplayAttribute)att.FirstOrDefault();
                                    name = chk.Name;
                                }
                                else
                                {
                                    name = prop;
                                }

                                string originalValue = "";
                                if (change.OriginalValues[prop] != null)
                                {
                                    originalValue = change.OriginalValues[prop].ToString();
                                    originalValue = originalValue.Replace(",", " ");
                                }

                                oriStr += name + "|" + originalValue;
                                chkInt = chkInt + 1;
                                if (chkInt < change.OriginalValues.PropertyNames.Count())
                                {
                                    oriStr += ",";
                                }

                            }
                        }

                        ServiceAuditDetail oriAudit = new ServiceAuditDetail
                        {
                            ServiceAuditID = auditID,
                            Detail = oriStr,
                            SaveType = 4//1: Input 로그, 2: Validation 로그, 3:요청처리결과로그,4:DB저장로그(origin),5:DB저장로그(new)
                        };
                        ServiceAuditDetail newAudit = new ServiceAuditDetail
                        {
                            ServiceAuditID = auditID,
                            Detail = newStr,
                            SaveType = 5//1: Input 로그, 2: Validation 로그, 3:요청처리결과로그,4:DB저장로그(origin),5:DB저장로그(new)
                        };
                        this.ServiceAuditDetail.Add(oriAudit);
                        this.ServiceAuditDetail.Add(newAudit);
                    }
                }

                SaveAudit = false;//초기화값
                return base.SaveChanges();

            }
            else
            {//저장로직에 대한 로그를 기록하지 않거나, 저장로직의 Clame 값이 존재하지 않는 경우
                return base.SaveChanges();
            }
        }
    }
}

