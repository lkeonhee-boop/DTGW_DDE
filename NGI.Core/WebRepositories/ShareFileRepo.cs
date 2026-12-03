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
    public class ShareFileRepo : IShareFile
    {
        protected GroupwareEntities _db;
        public ShareFileRepo(GroupwareEntities db) { _db = db; }
   
        public ShareFolder GetShareFolderByCode(int folderID)
        {
            var folder = _db.ShareFolder.Find(folderID);
            return folder;
        }

        public List<ShareFolder> GetShareFoldersByCodes(List<int> folderIDs)
        {
            var folders = _db.ShareFolder.Where(m => folderIDs.Contains(m.ID)).OrderBy(m => m.Name).ToList();
            return folders;
        }

        public List<ShareFolder> GetShareFoldersByParentCode(int folderID)
        {
            var folders = _db.ShareFolder.Where(m => m.ParentID == folderID).OrderBy(m => m.Name).ToList();
            return folders;
        }

        public List<bool> GetChildCheckFolder(List<int> folderIDs)
        {
            List<bool> chkList = new List<bool>();
            foreach (var id in folderIDs)
            {
                var chk = _db.ShareFolder.Where(m => m.ParentID == id).Any();
                chkList.Add(chk);
            }
            return chkList;
        }

        public List<ShareFile> GetFilesByFolderCode(int folderID)
        {
            var files = _db.ShareFile.Where(m => m.FolderID == folderID).OrderBy(m => m.FileName).ToList();
            return files;
        }

        public void AddShareFolder(ShareFolder folder, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.ShareFolder.Add(folder);
            _db.SaveChanges();
        }

        public void EditShareFolder(ShareFolder folder, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.Entry(folder).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public ShareFile GetShareFileByCode(int fileID)
        {
            var file = _db.ShareFile.Find(fileID);
            return file;
        }

        public List<string> GetFilePathsByFileCodes(List<int> attachIDs)
        {
            var filePaths = _db.ShareFile.Where(m => attachIDs.Contains(m.ID)).Select(m => m.FilePath).ToList();
            return filePaths;
        }

        public void DeleteShareFolders(List<int> delFolderIDs, bool saveAudit, int auditAccountID)
        {
            var folders = _db.ShareFolder.Where(m => delFolderIDs.Contains(m.ID)).ToList();
            foreach (var folder in folders)
            {
                if (folder != null)
                {
                    var dl = folder.DirectLine;
                    var childFolders = _db.ShareFolder.Where(m => m.DirectLine.Contains(dl)).ToList();
                    if (childFolders.Count() > 0)
                    {
                        _db.SaveAudit = saveAudit;
                        _db.AccountID = auditAccountID;
                        _db.ShareFolder.RemoveRange(childFolders);
                        _db.SaveChanges();
                    }
                }
            }

            folders = _db.ShareFolder.Where(m => delFolderIDs.Contains(m.ID)).ToList();
            if (folders.Count() > 0)
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                _db.ShareFolder.RemoveRange(folders);
                _db.SaveChanges();
            }
        }

        public void DeleteShareFiles(List<int> delFileIDs, bool saveAudit, int auditAccountID)
        {
            var files = _db.ShareFile.Where(m => delFileIDs.Contains(m.ID)).ToList();
            if (files.Count() > 0)
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                _db.ShareFile.RemoveRange(files);
                _db.SaveChanges();
            }
        }

        public void AddShareFiles(List<ShareFile> files, bool saveAudit, int auditAccountID)
        {
            if (files.Count() > 0)
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                _db.ShareFile.AddRange(files);
                _db.SaveChanges();
            }
        }

        public List<ShareFile> GetShareFilesByCodes(List<int> fileIDs)
        {
            var files = _db.ShareFile.Where(m => fileIDs.Contains(m.ID)).OrderBy(m => m.FileName).ToList();
            return files;
        }

    }
}
