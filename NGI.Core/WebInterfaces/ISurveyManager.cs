using NGI.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.WebInterfaces
{
    public interface ISurveyManager
    {
        
        int GetFirstSurveyID(string flag);
        IQueryable<Survey> GetSurveyAll();
        List<SurveyQuestion> GetSurveyQuestionBySurveyCode(int surveyID);
        void ChangeSortingSurveyQuestion(int currentID, int newOrderNo, bool saveAudit, int auditAccountID);
        void ChangeSortingSurveyExample(int currentID, int newOrderNo, bool saveAudit, int auditAccountID);
        Survey GetSurveyByCode(int surveyID);
        List<SurveyAttachment> GetSurveyAttachmentsBySurveyCode(int intID);
        SurveyAttachment GetSurveyAttachmentByCode(int fileID);
        void DeleteAttachmentFileByCode(int fileID);
        void ChangeParticipateAccount(int surveyID, bool isParticipateAll, bool saveAudit, int auditAccountID);
        void ChangeSurveyViewOpen(int surveyID, bool isOpenView, bool saveAudit, int auditAccountID);
        List<SurveyAccount> GetSurveyAccounsBySurveyCode(int surveyID);
        void ChangeSurveyUseAccounts(int surveyID, int[] idKey, bool saveAudit, int auditAccountID);
        void ChangeSurveyReadingAccounts(int surveyID, int[] idKey, bool saveAudit, int auditAccountID);
        void DeleteUserAccount(int surveyAccountID, bool saveAudit, int auditAccountID);
        void DeleteUserAccountAll(int surveyID, bool saveAudit, int auditAccountID);
        void DeleteReadingAccount(int surveyViewAccountID, bool saveAudit, int auditAccountID);
        List<SurveyViewAccount> GetSurveyViewAccounsBySurveyCode(int surveyID);
        void AddSurvey(Survey survey, bool saveAudit, int auditAccountID);
        void AddSurveyAttachment(SurveyAttachment sa);
        void EditSurvey(Survey survey, bool saveAudit, int auditAccountID);
        int DeleteSurveyByCode(int surveyID, bool saveAudit, int auditAccountID);
        List<SurveyQuestion> GetSurveyQuestionsBySurveyCode(int surveyID);
        int GetSurveyQuestionMaxOrderNo(int surveyID);
        void AddSurveyQuestion(SurveyQuestion sq, bool saveAudit, int auditAccountID);
        void AddSurveyExamples(List<SurveyExample> se, bool saveAudit, int auditAccountID);
        void DeleteSurveyQuestion(int surveyQuestionID, bool saveAudit, int auditAccountID);
        List<string> GetSurveyAttachmentPathsBySurveyCode(int surveyID);


    }
}
