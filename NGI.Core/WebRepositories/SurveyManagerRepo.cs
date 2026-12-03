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
    public class SurveyManagerRepo : ISurveyManager
    {
        protected GroupwareEntities _db;
        public SurveyManagerRepo(GroupwareEntities db)
        {
            _db = db;
        }
        public int GetFirstSurveyID(string flag)
        {
            int firstID = 0;
            if (flag == "All")
            {
                firstID = _db.Survey.OrderByDescending(m => m.ID).Select(m => m.ID).FirstOrDefault();
            }
            else
            {
                firstID = _db.Survey.Where(m => m.StateFlag).OrderByDescending(m => m.ID).Select(m => m.ID).FirstOrDefault();
            }

            return firstID;
        }

        public IQueryable<Survey> GetSurveyAll()
        {
            var surveies = _db.Survey.OrderByDescending(m => m.ID).AsQueryable();
            return surveies;
        }

        public List<SurveyQuestion> GetSurveyQuestionBySurveyCode(int surveyID)
        {
            var questions = _db.SurveyQuestion.Where(m => m.SurveyID == surveyID).OrderBy(m => m.OrderNo).ToList();
            return questions;
        }

        public void ChangeSortingSurveyQuestion(int currentID, int newOrderNo, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            int surveyID = _db.SurveyQuestion.Where(m => m.ID == currentID).Select(m => m.SurveyID).FirstOrDefault();
            var sqs = _db.SurveyQuestion.Where(m => m.SurveyID == surveyID).OrderBy(m => m.OrderNo).ToList();
            int i = 1;
            foreach (var item in sqs)
            {
                if (i == newOrderNo)
                {
                    if (item.ID == currentID)
                    {
                        item.OrderNo = newOrderNo;
                        _db.Entry(item).State = EntityState.Modified;
                        i = i + 1;
                    }
                    else
                    {
                        i = i + 1;
                        item.OrderNo = i;
                        _db.Entry(item).State = EntityState.Modified;
                        i = i + 1;
                    }

                }
                else
                {
                    if (item.ID == currentID)
                    {
                        item.OrderNo = newOrderNo;
                        _db.Entry(item).State = EntityState.Modified;
                    }
                    else
                    {
                        item.OrderNo = i;
                        _db.Entry(item).State = EntityState.Modified;
                        i = i + 1;
                    }
                }
            }
            _db.SaveChanges();
        }

        public void ChangeSortingSurveyExample(int currentID, int newOrderNo, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            int surveyQuestionID = _db.SurveyExample.Where(m => m.ID == currentID).Select(m => m.SurveyQuestionID).FirstOrDefault();
            var ses = _db.SurveyExample.Where(m => m.SurveyQuestionID == surveyQuestionID).OrderBy(m => m.OrderNo).ToList();
            int i = 1;
            foreach (var item in ses)
            {
                if (i == newOrderNo)
                {
                    if (item.ID == currentID)
                    {
                        item.OrderNo = newOrderNo;
                        _db.Entry(item).State = EntityState.Modified;
                        i = i + 1;
                    }
                    else
                    {
                        i = i + 1;
                        item.OrderNo = i;
                        _db.Entry(item).State = EntityState.Modified;
                        i = i + 1;
                    }

                }
                else
                {
                    if (item.ID == currentID)
                    {
                        item.OrderNo = newOrderNo;
                        _db.Entry(item).State = EntityState.Modified;
                    }
                    else
                    {
                        item.OrderNo = i;
                        _db.Entry(item).State = EntityState.Modified;
                        i = i + 1;
                    }
                }
            }
            _db.SaveChanges();
        }

        public Survey GetSurveyByCode(int surveyID)
        {
            var survey = _db.Survey.Find(surveyID);
            return survey;
        }

        public List<SurveyAttachment> GetSurveyAttachmentsBySurveyCode(int intID)
        {
            var files = _db.SurveyAttachment.Where(m => m.SurveyID == intID).OrderBy(m => m.ID).ToList();
            return files;
        }

        public SurveyAttachment GetSurveyAttachmentByCode(int fileID)
        {
            var file = _db.SurveyAttachment.Find(fileID);
            return file;
        }

        public void DeleteAttachmentFileByCode(int fileID)
        {
            var file = _db.SurveyAttachment.Find(fileID);
            if (file != null)
            {
                _db.SurveyAttachment.Remove(file);
                _db.SaveChanges();
            }
        }

        public void ChangeParticipateAccount(int surveyID, bool isParticipateAll, bool saveAudit, int auditAccountID)
        {
            var survey = _db.Survey.Find(surveyID);
            if (survey != null)
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                if (isParticipateAll)
                {
                    //전체 직원 참여인 경우 선택참여직원빼고 나머지 직원들 생성
                    var oldAccountIDs = _db.SurveyAccount.Where(m => m.SurveyID == surveyID).Select(m => m.AccountID).ToList();
                    var accountIDs = _db.Account.Where(m => m.StateFlag && !m.AccountGroup.IsAdmin).Select(m => m.ID).ToList();
                    foreach (var id in accountIDs)
                    {
                        var chk = false;
                        if (oldAccountIDs.Count() > 0)
                        {
                            chk = oldAccountIDs.Where(m => m == id).Any();
                        }
                        if (!chk)
                        {
                            SurveyAccount sa = new SurveyAccount
                            {
                                SurveyID = surveyID,
                                AccountID = id,
                                IsParticipate = false
                            };
                            _db.SurveyAccount.Add(sa);
                        }
                    }
                }
                survey.IsParticipateAll = isParticipateAll;
                _db.Entry(survey).State = EntityState.Modified;

                _db.SaveChanges();
            }
        }

        public void ChangeSurveyViewOpen(int surveyID, bool isOpenView, bool saveAudit, int auditAccountID)
        {
            var survey = _db.Survey.Find(surveyID);
            if (survey != null)
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                survey.IsOpenView = isOpenView;
                if (isOpenView)
                {
                    var sva = _db.SurveyViewAccount.Where(m => m.SurveyID == surveyID).ToList();
                    _db.SurveyViewAccount.RemoveRange(sva);
                }
                _db.Entry(survey).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }


        public List<SurveyAccount> GetSurveyAccounsBySurveyCode(int surveyID)
        {
            var accounts = _db.SurveyAccount.Where(m => m.SurveyID == surveyID).OrderBy(m => m.Account.Position.OrderNo).ToList();
            return accounts;
        }

        public void ChangeSurveyUseAccounts(int surveyID, int[] idKey, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            List<int> accountIDs = new List<int>(idKey);

            var preAccounts = _db.SurveyAccount.Where(m => m.SurveyID == surveyID).ToList();
            foreach (var item in preAccounts)
            {
                if (!accountIDs.Where(m => m == item.AccountID).Any())
                {
                    _db.SurveyAccount.Remove(item);
                }
            }

            foreach (var item in accountIDs)
            {
                if (!preAccounts.Where(m => m.AccountID == item).Any())
                {
                    SurveyAccount sa = new SurveyAccount
                    {
                        SurveyID = surveyID,
                        AccountID = item,
                        IsParticipate = false
                    };
                    _db.SurveyAccount.Add(sa);
                }
            }
            _db.SaveChanges();
        }

        public void ChangeSurveyReadingAccounts(int surveyID, int[] idKey, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            List<int> accountIDs = new List<int>(idKey);

            var preAccounts = _db.SurveyViewAccount.Where(m => m.SurveyID == surveyID).ToList();
            foreach (var item in preAccounts)
            {
                if (!accountIDs.Where(m => m == item.AccountID).Any())
                {
                    _db.SurveyViewAccount.Remove(item);
                }
            }

            foreach (var item in accountIDs)
            {
                if (!preAccounts.Where(m => m.AccountID == item).Any())
                {
                    SurveyViewAccount sa = new SurveyViewAccount
                    {
                        SurveyID = surveyID,
                        AccountID = item
                    };
                    _db.SurveyViewAccount.Add(sa);
                }
            }
            _db.SaveChanges();
        }

        public void DeleteUserAccount(int surveyAccountID, bool saveAudit, int auditAccountID)
        {
            var sa = _db.SurveyAccount.Find(surveyAccountID);
            if (sa != null)
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                _db.SurveyAccount.Remove(sa);
                _db.SaveChanges();
            }
        }

        public void DeleteUserAccountAll(int surveyID, bool saveAudit, int auditAccountID)
        {
            var accounts = _db.SurveyAccount.Where(m => m.SurveyID == surveyID).ToList();
            if (accounts.Count() > 0)
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                _db.SurveyAccount.RemoveRange(accounts);
                _db.SaveChanges();
            }
        }

        public void DeleteReadingAccount(int surveyViewAccountID, bool saveAudit, int auditAccountID)
        {
            var sa = _db.SurveyViewAccount.Find(surveyViewAccountID);
            if (sa != null)
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                _db.SurveyViewAccount.Remove(sa);
                _db.SaveChanges();
            }
        }

        public List<SurveyViewAccount> GetSurveyViewAccounsBySurveyCode(int surveyID)
        {
            var accounts = _db.SurveyViewAccount.Where(m => m.SurveyID == surveyID).OrderBy(m => m.Account.Position.OrderNo).ToList();
            return accounts;
        }

        public void AddSurvey(Survey survey, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.Survey.Add(survey);
            _db.SaveChanges();
        }

        public void AddSurveyAttachment(SurveyAttachment sa)
        {
            _db.SurveyAttachment.Add(sa);
            _db.SaveChanges();
        }

        public void EditSurvey(Survey survey, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.Entry(survey).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public int DeleteSurveyByCode(int surveyID, bool saveAudit, int auditAccountID)
        {
            int firstID = 0;
            var survey = _db.Survey.Find(surveyID);
            if (survey != null)
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                _db.Survey.Remove(survey);
                _db.SaveChanges();

                firstID = GetFirstSurveyID("All");
            }

            return firstID;
        }

        public List<SurveyQuestion> GetSurveyQuestionsBySurveyCode(int surveyID)
        {
            var questions = _db.SurveyQuestion.Where(m => m.SurveyID == surveyID).OrderBy(m => m.OrderNo).ToList();
            return questions;
        }

        public int GetSurveyQuestionMaxOrderNo(int surveyID)
        {
            int maxOrderNo = 1;
            maxOrderNo = maxOrderNo + _db.SurveyQuestion.DefaultIfEmpty().Max(p => p == null ? 0 : p.OrderNo);
            return maxOrderNo;
        }

        public void AddSurveyQuestion(SurveyQuestion sq, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.SurveyQuestion.Add(sq);
            _db.SaveChanges();
        }

        public void AddSurveyExamples(List<SurveyExample> se, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.SurveyExample.AddRange(se);
            _db.SaveChanges();
        }

        public void DeleteSurveyQuestion(int surveyQuestionID, bool saveAudit, int auditAccountID)
        {
            var sq = _db.SurveyQuestion.Find(surveyQuestionID);
            if (sq != null)
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                _db.SurveyQuestion.Remove(sq);
                _db.SaveChanges();
            }
        }

        public List<string> GetSurveyAttachmentPathsBySurveyCode(int surveyID)
        {
            var filePaths = _db.SurveyAttachment.Where(m => m.SurveyID == surveyID).OrderBy(m => m.ID).Select(m => m.FilePath).ToList();
            return filePaths;
        }



    }
}
