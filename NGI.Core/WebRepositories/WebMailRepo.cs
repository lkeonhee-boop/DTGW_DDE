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
    public class WebMailRepo : IWebMail
    {
        protected GroupwareEntities _db;
        public WebMailRepo(GroupwareEntities db)
        {
            _db = db;
        }

        public int GetLimitedCapacity(int accountID)
        {
            int lc = 1;
            var am = _db.AccountMail.Where(m => m.AccountID == accountID).FirstOrDefault();
            if (am != null)
            {
                lc = am.LimitedCapacity;
            }

            return lc;
        }

        public int CheckMailBox(int accountID)
        {
            var chkBox = _db.WebMailBox.Where(m => m.AccountID == accountID).Count();
            return chkBox;
        }

        public void CreateMailBoxByAccountID(int accountID, bool saveAudit)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = accountID;
            var boxTypes = _db.WebMailBoxType.Where(m => m.StateFlag).OrderBy(m => m.ID).ToList();
            int i = 1;
            foreach (var box in boxTypes)
            {
                WebMailBox wb = new WebMailBox
                {
                    AccountID = accountID,
                    MailBoxTypeID = box.ID,
                    Name = box.Name,
                    ParentID = 0,
                    StateFlag = true,
                    OrderNo = i
                };
                _db.WebMailBox.Add(wb);
                i = i + 1;
            }

            _db.SaveChanges();
        }

        public List<WebMailBox> GetMailBoxesByAccountID(int accountID)
        {
            var boxes = _db.WebMailBox.Where(m => m.StateFlag && m.AccountID == accountID).OrderBy(m => m.OrderNo).ToList();
            return boxes;
        }

        public List<WebMailBox> GetAllMailBoxesByAccountID(int accountID)
        {
            var boxes = _db.WebMailBox.Where(m => m.AccountID == accountID).OrderBy(m => m.OrderNo).ToList();
            return boxes;
        }

        public List<WebMailTag> GetMailTagsByAccountID(int accountID)
        {
            var tags = _db.WebMailTag.Where(m => m.AccountID == accountID).OrderBy(m => m.Name).ToList();
            return tags;
        }

        public int GetPriorityCountByAccountID(int accountID)
        {
            //휴지통, 스팸메일함 제외
            int spamBoxID = _db.WebMailBox.Where(m => m.AccountID == accountID && m.Name == "스팸메일함").Select(m => m.ID).FirstOrDefault();
            int count = _db.WebMail.Where(m => m.WebMailBox.AccountID == accountID && m.WebMailBox.StateFlag && m.MailBoxID != spamBoxID && m.MailPriority == 2 && m.IsDelete == false && m.IsWaste == false).Count();
            return count;
        }

        public int GetNotReadCountByAccountID(int accountID)
        {
            //휴지통, 스팸메일함 제외
            int spamBoxID = _db.WebMailBox.Where(m => m.AccountID == accountID && m.Name == "스팸메일함").Select(m => m.ID).FirstOrDefault();
            int count = _db.WebMail.Where(m => m.WebMailBox.AccountID == accountID && m.WebMailBox.StateFlag && m.MailBoxID != spamBoxID && m.IsDelete == false && m.IsWaste == false && m.IsOpen == false).Count();
            return count;
        }

        public int GetReceiveBoxIDByAccountID(int accountID)
        {
            int boxID = _db.WebMailBox.Where(m => m.WebMailBoxType.IsCustom && m.AccountID == accountID).Select(m => m.ID).FirstOrDefault();
            return boxID;
        }

        public IQueryable<WebMail> GetMailsByBoxType(string boxType, int? boxID, int accountID)
        {
            int selectBoxID = 0;
            if (boxID != null)
            {
                selectBoxID = (int)boxID;
            }

            //중요메일함 : important, 안읽은메일함 : notRead, 상단받은메일함 : receive1, 태그 : tag / mailBox_tag_tag.ID, 하단받은메일함 : receive2, 
            // 사용자받은메일함 : childBox / mailBox_receive_item.ID, 그외메일함 : mailBox / mailBox_mailBox_item.ID, 웹메일 설정 : config / mailBox_config <<< 이값은 넘어오지 않음
            //스팸메일함/휴지통/완전삭제/양식저장은 기본함에서 제외
            int spamBoxID = _db.WebMailBox.Where(m => m.AccountID == accountID && m.Name == "스팸메일함").Select(m => m.ID).FirstOrDefault();
            int weasteBoxID = _db.WebMailBox.Where(m => m.AccountID == accountID && m.Name == "휴지통").Select(m => m.ID).FirstOrDefault();
            int tempBoxID = _db.WebMailBox.Where(m => m.AccountID == accountID && m.Name == "임시보관함").Select(m => m.ID).FirstOrDefault();
            int sendBoxID = _db.WebMailBox.Where(m => m.AccountID == accountID && m.Name == "보낸메일함").Select(m => m.ID).FirstOrDefault();
            switch (boxType)
            {
                case "important"://보낸메일/받은메일
                    var mails1 = _db.WebMail.Where(m => m.WebMailBox.AccountID == accountID && m.MailBoxID != spamBoxID && m.IsSaveTemporary == false && m.IsDelete == false && m.IsWaste == false && m.MailPriority == 2).OrderByDescending(m => m.IsReceive).AsQueryable();
                    return mails1;
                case "notRead"://읽지않은메일
                    var mails2 = _db.WebMail.Where(m => m.WebMailBox.AccountID == accountID && m.MailBoxID != spamBoxID && m.IsSaveTemporary == false && m.IsDelete == false && m.IsWaste == false && m.IsReceive && m.IsOpen == false).OrderByDescending(m => m.ReceiveDate).AsQueryable();
                    return mails2;
                case "tag"://보낸메일/받은메일
                    var mails3 = _db.WebMail.Where(m => m.WebMailBox.AccountID == accountID && m.MailBoxID != spamBoxID && m.IsSaveTemporary == false && m.WebMailTagMark.Where(p => p.TagID == selectBoxID).Any() && m.IsDelete == false && m.IsWaste == false).OrderByDescending(m => m.ReceiveDate).AsQueryable();
                    return mails3;
                case "mailBox"://그외보관함 : 임시보관함, 보낸메일함, 스팸메일함, 휴지통
                    if (selectBoxID == tempBoxID)
                    {
                        //IsSaveTemporary = true : 양식저장시 사용함
                        var mails4 = _db.WebMail.Where(m => m.MailBoxID == tempBoxID && m.IsDelete == false && m.IsWaste == false && m.IsReceive == false && m.IsSaveTemporary == false).OrderByDescending(m => m.SendDate).AsQueryable();
                        return mails4;
                    }
                    else if (selectBoxID == sendBoxID)
                    {
                        var mails4 = _db.WebMail.Where(m => m.MailBoxID == sendBoxID && m.IsSaveTemporary == false && m.IsDelete == false && m.IsWaste == false && m.IsReceive == false).OrderByDescending(m => m.SendDate).AsQueryable();
                        return mails4;
                    }
                    else if (selectBoxID == spamBoxID)
                    {
                        var mails4 = _db.WebMail.Where(m => m.MailBoxID == spamBoxID && m.IsSaveTemporary == false && m.IsDelete == false && m.IsWaste == false && m.IsReceive).OrderByDescending(m => m.ReceiveDate).AsQueryable();
                        return mails4;
                    }
                    else
                    {
                        var mailAlls = _db.WebMail.Where(m => m.MailBoxID == weasteBoxID && m.IsSaveTemporary == false && m.IsDelete == false && m.IsWaste == true).OrderByDescending(m => m.ReceiveDate).AsQueryable();
                        return mailAlls;
                    }

                case "receive1":
                case "receive2":
                case "childBox":
                default://받은메일
                    var mails = _db.WebMail.Where(m => m.MailBoxID == selectBoxID && m.MailBoxID != spamBoxID && m.IsSaveTemporary == false && m.IsDelete == false && m.IsWaste == false && m.IsReceive).OrderByDescending(m => m.ReceiveDate).AsQueryable();
                    return mails;
            }


        }


        public AccountMail GetAccountMailByAccountID(int accountID)
        {
            var ac = _db.AccountMail.Where(m => m.AccountID == accountID).FirstOrDefault();
            return ac;

        }

        public bool CheckDuplicateMail(string messageID, int accountID)
        {
            bool chk = _db.WebMail.Where(m => m.MailID == messageID && m.WebMailBox.AccountID == accountID && m.IsReceive).Any();
            return chk;
        }

        public int GetReceiveMailBoxID(string sendEmail, int accountID)
        {
            var receiveID = _db.WebMailBox.Where(m => m.AccountID == accountID && m.Name == "받은메일함").Select(m => m.ID).FirstOrDefault();
            var wmbf = _db.WebMailBoxFilter.Where(m => m.MailAddress.Trim().ToLower() == sendEmail.Trim().ToLower()).FirstOrDefault();
            if (wmbf != null)
            {
                receiveID = wmbf.MailBoxID;
            }
            return receiveID;
        }

        public void AddWebMail(WebMail mail)
        {
            _db.WebMail.Add(mail);
            _db.SaveChanges();
        }

        public void AddWebMailWithFile(WebMail mail, long oriMailID, int accountID)
        {
            _db.WebMail.Add(mail);
            _db.SaveChanges();

            var oriMail = _db.WebMail.Find(oriMailID);
            if (oriMail != null)
            {
                string oriPath = "Mail_" + oriMailID;
                string newPath = "Mail_" + mail.ID;
                List<WebMailAttachment> reFiles = new List<WebMailAttachment>();
                var files = _db.WebMailAttachment.Where(m => m.MailID == oriMailID).OrderBy(m => m.ID).ToList();
                foreach (var file in files)
                {
                    file.MailID = mail.ID;
                    file.FilePath = file.FilePath.Replace(oriPath, newPath);
                    reFiles.Add(file);
                }
                _db.WebMailAttachment.AddRange(reFiles);
                _db.SaveChanges();
            }

        }

        public void AddWebMailAttachment(WebMailAttachment wa)
        {
            _db.WebMailAttachment.Add(wa);
            _db.SaveChanges();
        }

        public long GetFirstMailIDFromByMailBoxID(int boxID)
        {
            var id = _db.WebMail.Where(m => m.MailBoxID == boxID && m.IsSaveTemporary == false && m.IsDelete == false).OrderByDescending(m => m.SendDate).Select(m => m.ID).FirstOrDefault();
            return id;
        }

        public WebMail GetWebMailByCode(long mailID)
        {
            var mail = _db.WebMail.Find(mailID);
            return mail;
        }

        public void ChangeReadMail(long[] idKey)
        {
            for (long i = 0; i < idKey.Length; i++)
            {
                long id = idKey[i];
                var mail = _db.WebMail.Find(id);
                if (mail != null)
                {
                    if (mail.IsReceive)
                    {
                        mail.IsOpen = true;
                        _db.Entry(mail).State = EntityState.Modified;
                    }
                }
            }
            _db.SaveChanges();
        }

        public List<long> WeasteWebMail(long[] idKey, int accountID)
        {
            List<long> delIDs = new List<long>();
            int weasteBoxID = _db.WebMailBox.Where(m => m.AccountID == accountID && m.Name == "휴지통").Select(m => m.ID).FirstOrDefault();
            int spamBoxID = _db.WebMailBox.Where(m => m.AccountID == accountID && m.Name == "스팸메일함").Select(m => m.ID).FirstOrDefault();
            int tempBoxID = _db.WebMailBox.Where(m => m.AccountID == accountID && m.Name == "임시보관함").Select(m => m.ID).FirstOrDefault();
            for (long i = 0; i < idKey.Length; i++)
            {
                long id = idKey[i];
                var mail = _db.WebMail.Find(id);
                if (mail != null)
                {
                    if (mail.MailBoxID == weasteBoxID || mail.MailBoxID == spamBoxID || mail.MailBoxID == tempBoxID)
                    {
                        //이미 쓰레기통OR 스팸메일함//임시보관함에 있던 메일은 완전삭제처리
                        mail.IsDelete = true;
                        delIDs.Add(mail.ID);
                        var attachs = _db.WebMailAttachment.Where(m => m.MailID == mail.ID).ToList();
                        _db.WebMailAttachment.RemoveRange(attachs);
                    }
                    mail.MailBoxID = weasteBoxID;
                    mail.IsWaste = true;

                    _db.Entry(mail).State = EntityState.Modified;
                }
            }
            _db.SaveChanges();

            return delIDs;
        }

        public long WeasteOneWebMail(long mailID, int accountID)
        {
            long delID = 0;
            int weasteBoxID = _db.WebMailBox.Where(m => m.AccountID == accountID && m.Name == "휴지통").Select(m => m.ID).FirstOrDefault();
            int spamBoxID = _db.WebMailBox.Where(m => m.AccountID == accountID && m.Name == "스팸메일함").Select(m => m.ID).FirstOrDefault();
            int tempBoxID = _db.WebMailBox.Where(m => m.AccountID == accountID && m.Name == "임시보관함").Select(m => m.ID).FirstOrDefault();
            var mail = _db.WebMail.Find(mailID);
            if (mail != null)
            {
                if (mail.MailBoxID == weasteBoxID || mail.MailBoxID == spamBoxID || mail.MailBoxID == tempBoxID)
                {
                    //이미 쓰레기통OR 스팸메일함에 있던 메일은 완전삭제처리
                    mail.IsDelete = true;
                    delID = mail.ID;
                    var attachs = _db.WebMailAttachment.Where(m => m.MailID == mail.ID).ToList();
                    _db.WebMailAttachment.RemoveRange(attachs);
                }
                mail.MailBoxID = weasteBoxID;
                mail.IsWaste = true;

                _db.Entry(mail).State = EntityState.Modified;
                _db.SaveChanges();
            }

            return delID;
        }

        public List<long> DeleteWeasteBox(int accountID)
        {
            List<long> delIDs = new List<long>();
            int weasteBoxID = _db.WebMailBox.Where(m => m.AccountID == accountID && m.Name == "휴지통").Select(m => m.ID).FirstOrDefault();
            var mails = _db.WebMail.Where(m => m.MailBoxID == weasteBoxID && m.IsDelete == false && m.IsWaste).ToList();
            foreach (var mail in mails)
            {
                mail.IsDelete = true;
                delIDs.Add(mail.ID);
                _db.Entry(mail).State = EntityState.Modified;
                var attachs = _db.WebMailAttachment.Where(m => m.MailID == mail.ID).ToList();
                _db.WebMailAttachment.RemoveRange(attachs);
            }
            _db.SaveChanges();
            return delIDs;
        }

        public List<long> DeleteSpamBox(int accountID)
        {
            List<long> delIDs = new List<long>();
            int spamBoxID = _db.WebMailBox.Where(m => m.AccountID == accountID && m.Name == "스팸메일함").Select(m => m.ID).FirstOrDefault();
            var mails = _db.WebMail.Where(m => m.MailBoxID == spamBoxID && m.IsDelete == false && m.IsWaste == false).ToList();
            foreach (var mail in mails)
            {
                mail.IsDelete = true;
                mail.IsWaste = true;
                delIDs.Add(mail.ID);
                _db.Entry(mail).State = EntityState.Modified;
                var attachs = _db.WebMailAttachment.Where(m => m.MailID == mail.ID).ToList();
                _db.WebMailAttachment.RemoveRange(attachs);
            }
            _db.SaveChanges();
            return delIDs;
        }


        public void ChangeMailReadOrNot(long mailID, bool isRead)
        {
            var mail = _db.WebMail.Find(mailID);
            if (mail != null)
            {
                if (mail.IsReceive)
                {
                    mail.IsOpen = isRead;
                }
                else
                {
                    mail.IsOpen = true;
                }
                _db.Entry(mail).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public void ChangeMailImportanceOrNot(long mailID, int importance)
        {
            var mail = _db.WebMail.Find(mailID);
            if (mail != null)
            {
                mail.MailPriority = importance;
                _db.Entry(mail).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public void SpamWebMail(long[] idKey, int accountID)
        {
            int spamBoxID = _db.WebMailBox.Where(m => m.AccountID == accountID && m.Name == "스팸메일함").Select(m => m.ID).FirstOrDefault();
            for (long i = 0; i < idKey.Length; i++)
            {
                long id = idKey[i];
                var mail = _db.WebMail.Find(id);
                if (mail != null)
                {
                    if (mail.IsReceive)
                    {
                        mail.MailBoxID = spamBoxID;
                        mail.IsWaste = false;//휴지통에서 스팸메일함으로 가는 경우 다시 휴지통처리를 변경해야함.
                        string spamMail = mail.Sends;
                        _db.Entry(mail).State = EntityState.Modified;
                        bool chk = _db.WebMailBoxFilter.Where(m => m.MailAddress.ToLower() == spamMail.ToLower() && m.MailBoxID == spamBoxID).Any();
                        if (!chk)
                        {
                            WebMailBoxFilter wbf = new WebMailBoxFilter
                            {
                                MailBoxID = spamBoxID,
                                MailAddress = spamMail
                            };
                            _db.WebMailBoxFilter.Add(wbf);
                            _db.SaveChanges();
                        }
                    }
                }
            }
            _db.SaveChanges();
        }

        public void SpamMail(long mailID, int accountID)
        {
            int spamBoxID = _db.WebMailBox.Where(m => m.AccountID == accountID && m.Name == "스팸메일함").Select(m => m.ID).FirstOrDefault();
            var mail = _db.WebMail.Find(mailID);
            if (mail != null)
            {
                if (mail.IsReceive)
                {
                    mail.MailBoxID = spamBoxID;
                    mail.IsWaste = false;//휴지통에서 스팸메일함으로 가는 경우 다시 휴지통처리를 변경해야함.
                    string spamMail = mail.Sends;
                    _db.Entry(mail).State = EntityState.Modified;
                    bool chk = _db.WebMailBoxFilter.Where(m => m.MailAddress.ToLower() == spamMail.ToLower() && m.MailBoxID == spamBoxID).Any();
                    if (!chk)
                    {
                        WebMailBoxFilter wbf = new WebMailBoxFilter
                        {
                            MailBoxID = spamBoxID,
                            MailAddress = spamMail
                        };
                        _db.WebMailBoxFilter.Add(wbf);
                    }
                    _db.SaveChanges();
                }
            }
        }

        public bool CheckSpamMailBox(int? boxID, int accountID)
        {
            bool chk = false;
            if (boxID != null)
            {
                int spamBoxID = _db.WebMailBox.Where(m => m.AccountID == accountID && m.Name == "스팸메일함").Select(m => m.ID).FirstOrDefault();
                if (spamBoxID == (int)boxID)
                {
                    chk = true;
                }
            }
            return chk;
        }

        public bool CheckMoveMailBox(int? boxID, int accountID)
        {
            bool chk = false;
            if (boxID != null)
            {
                int tempBoxID = _db.WebMailBox.Where(m => m.AccountID == accountID && m.Name == "임시보관함").Select(m => m.ID).FirstOrDefault();
                int sendBoxID = _db.WebMailBox.Where(m => m.AccountID == accountID && m.Name == "보낸메일함").Select(m => m.ID).FirstOrDefault();
                if (sendBoxID == (int)boxID || tempBoxID == (int)boxID)
                {
                    chk = true;
                }
            }
            return chk;
        }

        public bool CheckWeasteMailBox(int? boxID, int accountID)
        {
            bool chk = false;
            if (boxID != null)
            {
                int weasteBoxID = _db.WebMailBox.Where(m => m.AccountID == accountID && m.Name == "휴지통").Select(m => m.ID).FirstOrDefault();
                if (weasteBoxID == (int)boxID)
                {
                    chk = true;
                }
            }
            return chk;
        }

        public void MoveSelectMail(long[] idKey, int boxID, int accountID)
        {
            //이동불가 : 임시보관함 // 보낸메일함
            //휴지통 => 받은메일함(사용자메일함) 또는 보낸메일함 IsWeaste = false
            //스팸 => 받은메일함(사용자메일함) 스팸메일주소 삭제처리
            int sendBoxID = _db.WebMailBox.Where(m => m.AccountID == accountID && m.Name == "보낸메일함").Select(m => m.ID).FirstOrDefault();
            for (long i = 0; i < idKey.Length; i++)
            {
                long id = idKey[i];
                var mail = _db.WebMail.Find(id);
                if (mail != null)
                {
                    if (sendBoxID == boxID && mail.IsReceive == false)
                    {
                        mail.MailBoxID = boxID;
                        mail.IsWaste = false;//받은메일함/사용자메일함/보낸메일함 만 가능함
                        _db.Entry(mail).State = EntityState.Modified;
                    }
                    else if (sendBoxID != boxID && mail.IsReceive)
                    {
                        int spamBoxID = _db.WebMailBox.Where(m => m.AccountID == accountID && m.Name == "스팸메일함").Select(m => m.ID).FirstOrDefault();
                        if (spamBoxID == mail.MailBoxID)
                        {
                            var wbfs = _db.WebMailBoxFilter.Where(m => m.MailBoxID == spamBoxID && m.MailAddress.ToLower() == mail.Sends.ToLower()).ToList();
                            _db.WebMailBoxFilter.RemoveRange(wbfs);
                        }
                        mail.MailBoxID = boxID;
                        mail.IsWaste = false;//받은메일함/사용자메일함/보낸메일함 만 가능함
                        _db.Entry(mail).State = EntityState.Modified;
                    }
                }
            }
            _db.SaveChanges();
        }

        public WebMailTag GetWebMailTagByCode(int tagID)
        {
            var tag = _db.WebMailTag.Find(tagID);
            return tag;
        }

        public WebMailBox GetWebMailBoxByCode(int boxID)
        {
            var box = _db.WebMailBox.Find(boxID);
            return box;
        }

        public List<WebMailTag> GetWebMailTagAll(int accountID)
        {
            var tags = _db.WebMailTag.Where(m => m.AccountID == accountID).OrderBy(m => m.Name).ToList();
            return tags;
        }

        public bool CheckDuplicateTag(string name, int accountID)
        {
            bool chk = false;
            chk = _db.WebMailTag.Where(m => m.AccountID == accountID && m.Name.ToLower() == name.ToLower()).Any();
            return chk;
        }

        public bool CheckDuplicateTag2(string name, int tagID, int accountID)
        {
            bool chk = false;
            chk = _db.WebMailTag.Where(m => m.AccountID == accountID && m.ID != tagID && m.Name.ToLower() == name.ToLower()).Any();
            return chk;
        }

        public void AddWebMailTag(WebMailTag tag, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.WebMailTag.Add(tag);
            _db.SaveChanges();
        }

        public void EditWebMailTag(WebMailTag tag, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.Entry(tag).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public void DeleteWebMailTag(int tagID, bool saveAudit, int auditAccountID)
        {
            var tag = _db.WebMailTag.Find(tagID);
            if (tag != null)
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                _db.WebMailTag.Remove(tag);
                _db.SaveChanges();
            }
        }

        public bool CheckDuplicateMailBox(string name, int boxID, int accountID)
        {
            bool chk = false;
            if (boxID == 0)
            {
                chk = _db.WebMailBox.Where(m => m.AccountID == accountID && m.Name.ToLower() == name.ToLower()).Any();
            }
            else
            {
                chk = _db.WebMailBox.Where(m => m.AccountID == accountID && m.ID != boxID && m.Name.ToLower() == name.ToLower()).Any();
            }
            return chk;
        }

        public void AddWebMailBox(WebMailBox box, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            int parentID = GetReceiveBoxIDByAccountID(box.AccountID);
            int orderNo = 1 + _db.WebMailBox.Where(m => m.ParentID == parentID).DefaultIfEmpty().Max(p => p == null ? 0 : p.OrderNo);
            box.OrderNo = orderNo;
            _db.WebMailBox.Add(box);
            _db.SaveChanges();
        }

        public void EditWebMailBox(WebMailBox box, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            if (!box.StateFlag)
            {
                int receiveID = GetReceiveBoxIDByAccountID(box.AccountID);
                var webMails = _db.WebMail.Where(m => m.MailBoxID == box.ID).ToList();
                foreach (var mail in webMails)
                {
                    mail.MailBoxID = receiveID;
                    _db.Entry(mail).State = EntityState.Modified;
                }
            }
            _db.Entry(box).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public void DeleteWebMailBox(int boxID, bool saveAudit, int auditAccountID)
        {
            var box = _db.WebMailBox.Find(boxID);
            int receiveID = GetReceiveBoxIDByAccountID(box.AccountID);
            if (box != null)
            {
                var webMails = _db.WebMail.Where(m => m.MailBoxID == box.ID).ToList();
                foreach (var mail in webMails)
                {
                    mail.MailBoxID = receiveID;
                    _db.Entry(mail).State = EntityState.Modified;
                }
                _db.SaveChanges();
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                _db.WebMailBox.Remove(box);
                _db.SaveChanges();
            }

            var boxes = _db.WebMailBox.Where(m => m.ParentID == receiveID).OrderBy(m => m.OrderNo).ToList();
            int i = 1;
            foreach (var item in boxes)
            {
                item.OrderNo = i;
                _db.Entry(item).State = EntityState.Modified;
                i = i + 1;
            }
            _db.SaveChanges();
        }

        public void ChangeMailTagOrNot(long mailID, int tagID, bool isTag)
        {
            if (isTag)
            {
                var tag = _db.WebMailTagMark.Where(m => m.MailID == mailID && m.TagID == tagID).FirstOrDefault();
                if (tag == null)
                {
                    WebMailTagMark wtm = new WebMailTagMark
                    {
                        MailID = mailID,
                        TagID = tagID
                    };
                    _db.WebMailTagMark.Add(wtm);
                    _db.SaveChanges();
                }
            }
            else
            {
                var tag = _db.WebMailTagMark.Where(m => m.MailID == mailID && m.TagID == tagID).FirstOrDefault();
                if (tag != null)
                {
                    _db.WebMailTagMark.Remove(tag);
                    _db.SaveChanges();
                }
            }
        }

        public List<WebMailAttachment> GetWebMailAttachmentsByMailCode(long mailID)
        {
            var files = _db.WebMailAttachment.Where(m => m.MailID == mailID).OrderBy(m => m.FileName).ToList();
            return files;
        }

        public List<string> GetWebMailAttachmentPathsByMailCode(long mailID)
        {
            var filePaths = _db.WebMailAttachment.Where(m => m.MailID == mailID).OrderBy(m => m.FileName).Select(m => m.FilePath).ToList();
            return filePaths;
        }

        public List<string> GetWebMailBigAttachmentPathByCode(long longID)
        {
            var filePaths = _db.WebMailAttachment.Where(m => m.ID == longID && m.IsBigData).OrderBy(m => m.FileName).Select(m => m.FilePath).ToList();
            return filePaths;
        }

        public WebMailAttachment GetWebMailAttachmentByCode(long fileID)
        {
            var file = _db.WebMailAttachment.Find(fileID);
            return file;
        }

        public int GetTempMailBoxID(int accountID)
        {
            var boxID = _db.WebMailBox.Where(m => m.AccountID == accountID && m.Name == "임시보관함").Select(m => m.ID).FirstOrDefault();
            return boxID;
        }

        public void AddWebMailSaveTemporary(WebMail mail, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.WebMail.Add(mail);
            _db.SaveChanges();
        }

        public long GetMyFirstSaveWebMailID(int accountID)
        {
            long firstID = 0;
            var boxID = _db.WebMailBox.Where(m => m.AccountID == accountID && m.Name == "임시보관함").Select(m => m.ID).FirstOrDefault();
            firstID = _db.WebMail.Where(m => m.MailBoxID == boxID && m.IsSaveTemporary).OrderBy(m => m.ID).Select(m => m.ID).FirstOrDefault();
            return firstID;
        }

        public List<WebMail> GetWebMailSaveTemp(int accountID)
        {
            var boxID = _db.WebMailBox.Where(m => m.AccountID == accountID && m.Name == "임시보관함").Select(m => m.ID).FirstOrDefault();
            var mails = _db.WebMail.Where(m => m.MailBoxID == boxID && m.IsSaveTemporary).OrderBy(m => m.ID).ToList();
            return mails;
        }

        public int GetSendMailBoxID(int accountID)
        {
            var boxID = _db.WebMailBox.Where(m => m.AccountID == accountID && m.Name == "보낸메일함").Select(m => m.ID).FirstOrDefault();
            return boxID;
        }

        public void EditWebMail(WebMail mail)
        {
            _db.Entry(mail).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public List<long> DeleteAllMailInMailBox(int boxID, int accountID)
        {
            List<long> delIDs = new List<long>();
            int weasteBoxID = _db.WebMailBox.Where(m => m.AccountID == accountID && m.Name == "휴지통").Select(m => m.ID).FirstOrDefault();
            int tempBoxID = _db.WebMailBox.Where(m => m.AccountID == accountID && m.Name == "임시보관함").Select(m => m.ID).FirstOrDefault();
            var mails = _db.WebMail.Where(m => m.MailBoxID == boxID && !m.IsSaveTemporary).ToList();

            foreach (var mail in mails)
            {
                if (mail.MailBoxID == tempBoxID)
                {
                    //이미 쓰레기통OR 스팸메일함//임시보관함에 있던 메일은 완전삭제처리
                    mail.IsDelete = true;
                    delIDs.Add(mail.ID);
                    var attachs = _db.WebMailAttachment.Where(m => m.MailID == mail.ID).ToList();
                    _db.WebMailAttachment.RemoveRange(attachs);
                }
                mail.MailBoxID = weasteBoxID;
                mail.IsWaste = true;
                _db.Entry(mail).State = EntityState.Modified;
            }
            _db.SaveChanges();

            return delIDs;
        }

        public void ChangeSortingWebMailBox(int currentID, int newOrderNo, int accountID, bool saveAudit)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = accountID;
            int parentID = _db.WebMailBox.Where(m => m.AccountID == accountID && m.Name == "받은메일함").Select(m => m.ID).FirstOrDefault();
            var sqs = _db.WebMailBox.Where(m => m.ParentID == parentID).OrderBy(m => m.OrderNo).ToList();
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

        public List<WebMailBoxFilter> GetWebMailBoxFilterByBoxCode(int boxID)
        {
            var filters = _db.WebMailBoxFilter.Where(m => m.MailBoxID == boxID).OrderBy(m => m.MailAddress).ToList();
            return filters;
        }

        public void AddWebMailBoxFilter(int boxID, string mailAddress, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            WebMailBoxFilter wbf = new WebMailBoxFilter
            {
                MailBoxID = boxID,
                MailAddress = mailAddress
            };
            _db.WebMailBoxFilter.Add(wbf);
            _db.SaveChanges();
        }

        public void EditWebMailBoxFilter(int filterID, string mailAddress, bool saveAudit, int auditAccountID)
        {
            var wbf = _db.WebMailBoxFilter.Find(filterID);
            if (wbf != null)
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                wbf.MailAddress = mailAddress;
                _db.Entry(wbf).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public void DeleteWebMailBoxFilter(int filterID, bool saveAudit, int auditAccountID)
        {
            var wbf = _db.WebMailBoxFilter.Find(filterID);
            if (wbf != null)
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                _db.WebMailBoxFilter.Remove(wbf);
                _db.SaveChanges();
            }

        }

        public void CreateEditMailAccountPassword(string mailPassword, int accountID, bool saveAudit)
        {
            var am = _db.AccountMail.Where(m => m.AccountID == accountID).FirstOrDefault();
            _db.SaveAudit = saveAudit;
            _db.AccountID = accountID;
            if (am == null)
            {
                AccountMail amc = new AccountMail
                {
                    AccountID = accountID,
                    Password = mailPassword,
                    LimitedCapacity = 2,
                    NotificationCapacity = 90
                };
                _db.AccountMail.Add(amc);
            }
            else
            {
                am.Password = mailPassword;
                _db.Entry(am).State = EntityState.Modified;
            }
            _db.SaveChanges();
        }


        public bool CheckAccountMail(int accountID)
        {
            var chk = _db.AccountMail.Where(m => m.AccountID == accountID && !string.IsNullOrEmpty(m.Password)).Any();
            return chk;
        }

        public void AddAccountMailSign(int accountMailID, string signContent, bool saveAudit, int auditAccountID)
        {
            AccountMailSign ams = new AccountMailSign
            {
                AccountMailID = accountMailID,
                SignContent = signContent
            };

            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.AccountMailSign.Add(ams);
            _db.SaveChanges();
        }

        public void EditAccountMailSign(int mailSignID, string signContent, bool saveAudit, int auditAccountID)
        {
            var ams = _db.AccountMailSign.Find(mailSignID);
            if (ams != null)
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                ams.SignContent = signContent;
                _db.Entry(ams).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public void EditAccountMailUseSign(int accountMailID, bool useSign, bool saveAudit, int auditAccountID)
        {
            var am = _db.AccountMail.Find(accountMailID);
            if (am != null)
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                am.IsSign = useSign;
                _db.Entry(am).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public void DeleteAccountMailSign(int mailSignID, bool saveAudit, int auditAccountID)
        {
            var ams = _db.AccountMailSign.Find(mailSignID);
            if (ams != null)
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                _db.AccountMailSign.Remove(ams);
                _db.SaveChanges();
            }
        }

        public void UseAccountMailSign(int mailSignID, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            var ams = _db.AccountMailSign.Find(mailSignID);
            var anothers = _db.AccountMailSign.Where(m => m.AccountMailID == ams.AccountMailID && m.ID != ams.ID && m.UseSign).ToList();
            foreach (var item in anothers)
            {
                item.UseSign = false;
                _db.Entry(item).State = EntityState.Modified;
            }
            ams.UseSign = true;
            _db.Entry(ams).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public void DeleteWebMailAttachment(WebMailAttachment file)
        {
            if (file != null)
            {
                _db.WebMailAttachment.Remove(file);
                _db.SaveChanges();
            }
        }

        public int GetCountNotReadWebMail(int accountID)
        {
            int count = _db.WebMail.Where(m => m.WebMailBox.AccountID == accountID && m.IsSaveTemporary == false && m.IsDelete == false && m.IsWaste == false && m.WebMailBox.WebMailBoxType.IsCustom && m.IsReceive && m.IsOpen == false).Count();
            return count;
        }

        public void DeleteWebMail(long mailID, bool saveAudit, int auditAccountID)
        {
            var mail = _db.WebMail.Find(mailID);
            if (mail != null)
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                _db.WebMail.Remove(mail);
                _db.SaveChanges();
            }
        }


    }
}
