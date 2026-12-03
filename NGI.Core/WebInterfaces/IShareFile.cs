using NGI.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.WebInterfaces
{
    public interface IShareFile
    {
        
        ShareFolder GetShareFolderByCode(int folderID);
        List<ShareFolder> GetShareFoldersByCodes(List<int> folderIDs);
        List<ShareFolder> GetShareFoldersByParentCode(int folderID);
        List<bool> GetChildCheckFolder(List<int> folderIDs);
        List<ShareFile> GetFilesByFolderCode(int folderID);
        void AddShareFolder(ShareFolder folder, bool saveAudit, int auditAccountID);
        void EditShareFolder(ShareFolder folder, bool saveAudit, int auditAccountID);
        ShareFile GetShareFileByCode(int fileID);
        List<string> GetFilePathsByFileCodes(List<int> attachIDs);
        void DeleteShareFolders(List<int> delFolderIDs, bool saveAudit, int auditAccountID);
        void DeleteShareFiles(List<int> delFileIDs, bool saveAudit, int auditAccountID);
        void AddShareFiles(List<ShareFile> files, bool saveAudit, int auditAccountID);
        List<ShareFile> GetShareFilesByCodes(List<int> fileIDs);
    }
}
