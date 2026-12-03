using NGI.Core.WebInterfaces;
using NGI.Core.WebRepositories;
using System.Web.Mvc;
using Unity;
using Unity.Mvc5;

namespace NGI.Web
{
    public static class UnityConfig
    {
        public static void RegisterComponents()
        {
			var container = new UnityContainer();

            container.RegisterType<IChat, ChatRepo>();
            container.RegisterType<IAccount, AccountRepo>();
            container.RegisterType<IServiceAudit, ServiceAuditRepo>();
            container.RegisterType<IServiceAuth, ServiceAuthRepo>();
            container.RegisterType<IServiceMenu, ServiceMenuRepo>();
            container.RegisterType<IBoard, BoardRepo>();
            container.RegisterType<IBoardManager, BoardManagerRepo>();
            container.RegisterType<IAddressBook, AddressBookRepo>();
            container.RegisterType<ISurveyManager, SurveyManagerRepo>();
            container.RegisterType<ISurvey, SurveyRepo>();
            container.RegisterType<ISchedule, ScheduleRepo>();
            container.RegisterType<IScheduleManager, ScheduleManagerRepo>();
            container.RegisterType<IResourceTarget, ResourceTargetRepo>();
            container.RegisterType<IResourceManager, ResourceManagerRepo>();
            container.RegisterType<IMessage, MessageRepo>();
            container.RegisterType<IHelp, HelpRepo>();
            container.RegisterType<IShareFile, ShareFileRepo>();
            container.RegisterType<IWebMail, WebMailRepo>();
            container.RegisterType<IWebMailManager, WebMailManagerRepo>();
            container.RegisterType<IProject, ProjectRepo>();
            container.RegisterType<IProjectManager, ProjectManagerRepo>();
            container.RegisterType<IApproval, ApprovalRepo>();
            container.RegisterType<IApprovalManager, ApprovalManagerRepo>();
            container.RegisterType<IExpAccount, ExpAccountRepo>();
            container.RegisterType<IExpReview, ExpReviewRepo>();   // 2026-12-03 지출결의서 검토
            container.RegisterType<IExpCard, ExpCardRepo>();
            container.RegisterType<IExpGeneral, ExpGeneralRepo>();
            container.RegisterType<IExpPurchase, ExpPurchaseRepo>();
            container.RegisterType<ICustomApproval, CustomApprovalRepo>();
            container.RegisterType<IExpVendor, ExpVendorRepo>();
            container.RegisterType<ITaxBill, TaxBillRepo>();
            container.RegisterType<IExpTaxBill, ExpTaxBillRepo>();
            container.RegisterType<IExpPrepayment, ExpPrepaymentRepo>();
            container.RegisterType<IExpSeparation, ExpSeparationRepo>();
            container.RegisterType<IExpPayment, ExpPaymentRepo>();
            container.RegisterType<IExpCustom9Doc, ExpCustom9DocRepo>();
            container.RegisterType<IMonthDeadLine, MonthDeadLineRepo>();
            container.RegisterType<IFundExeManager, FundExeManagerRepo>();
            container.RegisterType<IVocManager, VocManagerRepo>();


            DependencyResolver.SetResolver(new UnityDependencyResolver(container));
        }
    }
}