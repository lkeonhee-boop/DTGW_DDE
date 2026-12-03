using NGI.Core.Models;
using NGI.Core.WebInterfaces;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.WebRepositories
{
    public class SurveyRepo : ISurvey
    {
        protected GroupwareEntities _db;
        public SurveyRepo(GroupwareEntities db)
        {
            _db = db;
        }
       
        public void CheckSurveyStateFlag()
        {
            var surveies = _db.Survey.Where(m => m.StateFlag).ToList();
            var toDay = DateTime.Now;
            foreach (var item in surveies)
            {
                if (toDay > item.EndDate)
                {
                    item.StateFlag = false;
                    _db.Entry(item).State = EntityState.Modified;
                    _db.SaveChanges();
                }
            }
        }

        public int GetFirstSurveyID(int accountID)
        {
            var firstID = 0;
            firstID = _db.Survey.Where(m => (m.StateFlag && m.SurveyAccount.Where(p => p.AccountID == accountID).Any()) || m.SurveyViewAccount.Where(p => p.AccountID == accountID).Any() || m.IsOpenView).OrderByDescending(m => m.EndDate).Select(m => m.ID).FirstOrDefault();
            return firstID;
        }

        public IQueryable<Survey> GetSurveyUseAll(int accountID)
        {
            var surveies = _db.Survey.Where(m => (m.StateFlag && m.SurveyAccount.Where(p => p.AccountID == accountID).Any()) || m.SurveyViewAccount.Where(p => p.AccountID == accountID).Any() || m.IsOpenView).OrderByDescending(m => m.EndDate).AsQueryable();
            return surveies;
        }

        public bool CheckParticipateSurvey(int surveyID, int accountID)
        {
            var chk = false;
            chk = _db.SurveyAccount.Where(m => m.SurveyID == surveyID && m.AccountID == accountID).Any();
            return chk;
        }

        public bool CheckReadingSurvey(int surveyID, int accountID)
        {
            var chk = false;
            var survey = _db.Survey.Find(surveyID);
            if (survey != null)
            {
                chk = survey.IsOpenView;
            }
            if (!chk)
            {
                chk = _db.SurveyViewAccount.Where(m => m.SurveyID == surveyID && m.AccountID == accountID).Any();
            }
            return chk;
        }

        public SurveyAccount GetSurveyAccounBySurveyCodeAndAccountCode(int surveyID, int accountID)
        {
            var sa = _db.SurveyAccount.Where(m => m.SurveyID == surveyID && m.AccountID == accountID).FirstOrDefault();
            return sa;
        }

        public void AddAfterCheckSurveySubjectiveAnswer(int surveyQuestionID, int accountID, string answer, bool saveAudit)
        {
            //이미 답변한 레코드 있는지 확인하고 있으면 수정, 없으면 신규답변 생성
            _db.SaveAudit = saveAudit;
            _db.AccountID = accountID;
            var chk = _db.SurveySubjectiveAnswer.Where(m => m.SurveyQuestionID == surveyQuestionID && m.SurveyAccount.AccountID == accountID).Any();
            if (chk)
            {
                var ssa = _db.SurveySubjectiveAnswer.Where(m => m.SurveyQuestionID == surveyQuestionID && m.SurveyAccount.AccountID == accountID).FirstOrDefault();
                ssa.SubjectiveAnswer = answer;
                _db.Entry(ssa).State = EntityState.Modified;
            }
            else
            {
                int surveyID = _db.SurveyQuestion.Where(m => m.ID == surveyQuestionID).Select(m => m.SurveyID).FirstOrDefault();
                int saID = _db.SurveyAccount.Where(m => m.SurveyID == surveyID && m.AccountID == accountID).Select(m => m.ID).FirstOrDefault();
                SurveySubjectiveAnswer sa = new SurveySubjectiveAnswer
                {
                    SurveyQuestionID = surveyQuestionID,
                    SurveyAccountID = saID,
                    SubjectiveAnswer = answer
                };
                _db.SurveySubjectiveAnswer.Add(sa);
            }
            _db.SaveChanges();
        }

        public void AddAfterCheckSurveyAnswer(int surveyID, int exampleID, int accountID, string subjectiveAnswer, bool saveAudit)
        {
            //이미 답변한 레코드 있는지 확인하고 있으면 삭제하고, 없으면 신규답변 생성
            int saID = _db.SurveyAccount.Where(m => m.SurveyID == surveyID && m.AccountID == accountID).Select(m => m.ID).FirstOrDefault();
            _db.SaveAudit = saveAudit;
            _db.AccountID = accountID;
            //설문ID 가져오기
            var sqID = _db.SurveyExample.Where(m => m.ID == exampleID).Select(m => m.SurveyQuestionID).FirstOrDefault();
            var chk = _db.SurveyAnswer.Where(m => m.SurveyAccount.AccountID == accountID && m.SurveyExample.SurveyQuestionID == sqID).Any();
            if (chk)
            {
                var saa = _db.SurveyAnswer.Where(m => m.SurveyAccount.AccountID == accountID && m.SurveyExample.SurveyQuestionID == sqID).FirstOrDefault();
                saa.SurveyExampleID = exampleID;
                saa.SubjectiveAnswer = subjectiveAnswer;
                _db.Entry(saa).State = EntityState.Modified;
            }
            else
            {
                SurveyAnswer sa = new SurveyAnswer
                {
                    SurveyExampleID = exampleID,
                    SurveyAccountID = saID,
                    SubjectiveAnswer = subjectiveAnswer
                };
                _db.SurveyAnswer.Add(sa);
            }
            _db.SaveChanges();
        }

        public void SendSurvey(int surveyID, int accountID, bool saveAudit)
        {
            var account = _db.SurveyAccount.Where(m => m.AccountID == accountID && m.SurveyID == surveyID).FirstOrDefault();
            if (account != null)
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = accountID;
                account.IsParticipate = true;
                _db.SaveChanges();
            }
        }

        public List<SurveyAnswer> GetSurveyAnswersBySurveyExampleCode(int surveyExampleID)
        {
            var sas = _db.SurveyAnswer.Where(m => m.SurveyExampleID == surveyExampleID && m.SurveyAccount.IsParticipate).OrderBy(m => m.SurveyAccount.Account.Position.OrderNo).ToList();
            return sas;
        }

        public SurveyExample GetSurveyExampleByCode(int surveyExampleID)
        {
            var se = _db.SurveyExample.Find(surveyExampleID);
            return se;
        }

        public int GetCountNotParticipateSurvey(int accountID)
        {
            int count = 0;
            count = _db.SurveyAccount.Where(m => m.Survey.StateFlag && m.AccountID == accountID && !m.IsParticipate).Count();
            return count;
        }

    }
}
