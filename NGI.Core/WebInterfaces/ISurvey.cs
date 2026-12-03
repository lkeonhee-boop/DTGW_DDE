using NGI.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.WebInterfaces
{
    public interface ISurvey
    {
        
        void CheckSurveyStateFlag();
        int GetFirstSurveyID(int accountID);
        IQueryable<Survey> GetSurveyUseAll(int accountID);
        bool CheckParticipateSurvey(int surveyID, int accountID);
        bool CheckReadingSurvey(int surveyID, int accountID);
        SurveyAccount GetSurveyAccounBySurveyCodeAndAccountCode(int surveyID, int accountID);
        void AddAfterCheckSurveySubjectiveAnswer(int surveyQuestionID, int accountID, string answer, bool saveAudit);
        void AddAfterCheckSurveyAnswer(int surveyID, int exampleID, int accountID, string subjectiveAnswer, bool saveAudit);
        void SendSurvey(int surveyID, int accountID, bool saveAudit);
        List<SurveyAnswer> GetSurveyAnswersBySurveyExampleCode(int surveyExampleID);
        SurveyExample GetSurveyExampleByCode(int surveyExampleID);
        int GetCountNotParticipateSurvey(int accountID);
    }
}
