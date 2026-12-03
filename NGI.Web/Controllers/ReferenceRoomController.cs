using ICSharpCode.SharpZipLib.Zip;
using NGI.Common.Enums;
using NGI.Common.Resources;
using NGI.Core.Models;
using NGI.Core.WebInterfaces;
using NGI.Web.Filters;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NGI.Web.Controllers
{
    [LoginCheck]
    public class ReferenceRoomController : BaseController
    {
        private readonly IServiceAuth _authDB;
        private readonly IShareFile _shareDB;

        public ReferenceRoomController(IServiceAuth authDB, IShareFile shareDB)
        {
            _authDB = authDB;
            _shareDB = shareDB;
        }

        private List<bool> CheckAuth(string viewName)
        {
            string controllerName = ControllerContext.RouteData.Values["controller"].ToString();
            string actionName = viewName;
            var menuAuth = _authDB.GetAuthsOfMenu(controllerName, actionName, _accountID);
            return menuAuth;
        }

        [DynamicAjaxOnly]
        [CheckAuth]
        public ActionResult Index()
        {
            ViewBag.MenuAuth = CheckAuth("Index");
            return View();
        }

        [AjaxOnly]
        public ActionResult FolderPath(int folderID)
        {
            var folder = _shareDB.GetShareFolderByCode(folderID);
            if (folder != null)
            {
                if (folder.ParentID != 0)
                {
                    string[] folders = folder.DirectLine.Split('/');
                    List<int> folderIDs = new List<int>();
                    for (int i = 0; i < folders.Count(); i++)
                    {
                        int id = Convert.ToInt32(folders[i].Replace("p", ""));
                        folderIDs.Add(id);
                    }
                    ViewBag.Folders = _shareDB.GetShareFoldersByCodes(folderIDs);
                }
            }
            return View(folder);
        }

        [AjaxOnly]
        public ActionResult FolderTree(int folderID)
        {
            var folders = _shareDB.GetShareFoldersByParentCode(folderID);
            var folderIDs = folders.Select(m => m.ID).ToList();
            var childCheckFolder = _shareDB.GetChildCheckFolder(folderIDs);
            ViewBag.ChildCheckFolder = childCheckFolder;

            return View(folders);
        }

        [AjaxOnly]
        public ActionResult FileList(int folderID, string searchStr, string sort)
        {
            if (Request.Cookies["_fileViewType"]?.Value == "1")
            {
                //Grid
                return RedirectToAction("FileGrid", "ReferenceRoom", new { folderID, searchStr, sort });
            }

            //자식 폴더 및 파일들
            var folders = _shareDB.GetShareFoldersByParentCode(folderID);
            if (!string.IsNullOrEmpty(searchStr))
            {
                folders = folders.Where(m => m.Name.Contains(searchStr)).ToList();
            }

            switch (sort)
            {
                case "name":
                    folders = folders.OrderBy(m => m.Name).ToList();
                    break;
                case "name_desc":
                    folders = folders.OrderByDescending(m => m.Name).ToList();
                    break;
                case "regDate":
                    folders = folders.OrderBy(m => m.RegDate).ToList();
                    break;
                case "regDate_desc":
                    folders = folders.OrderByDescending(m => m.RegDate).ToList();
                    break;
                default:
                    folders = folders.OrderBy(m => m.Name).ToList();
                    break;
            }

            var files = _shareDB.GetFilesByFolderCode(folderID);
            if (!string.IsNullOrEmpty(searchStr))
            {
                files = files.Where(m => m.FileName.Contains(searchStr)).ToList();
            }

            switch (sort)
            {
                case "name":
                    files = files.OrderBy(m => m.FileName).ToList();
                    break;
                case "name_desc":
                    files = files.OrderByDescending(m => m.FileName).ToList();
                    break;
                case "regDate":
                    files = files.OrderBy(m => m.RegDate).ToList();
                    break;
                case "regDate_desc":
                    files = files.OrderByDescending(m => m.RegDate).ToList();
                    break;
                default:
                    files = files.OrderBy(m => m.FileName).ToList();
                    break;
            }

            ViewBag.Sort = sort;

            ViewBag.Files = files;
            ViewBag.SearchStr = searchStr;
            return View(folders);
        }

        [AjaxOnly]
        public ActionResult FileGrid(int folderID, string searchStr, string sort)
        {
            var folders = _shareDB.GetShareFoldersByParentCode(folderID);
            var files = _shareDB.GetFilesByFolderCode(folderID);
            if (!string.IsNullOrEmpty(searchStr))
            {
                folders = folders.Where(m => m.Name.Contains(searchStr)).ToList();
            }

            switch (sort)
            {
                case "name":
                    folders = folders.OrderBy(m => m.Name).ToList();
                    break;
                case "name_desc":
                    folders = folders.OrderByDescending(m => m.Name).ToList();
                    break;
                case "regDate":
                    folders = folders.OrderBy(m => m.RegDate).ToList();
                    break;
                case "regDate_desc":
                    folders = folders.OrderByDescending(m => m.RegDate).ToList();
                    break;
                default:
                    folders = folders.OrderBy(m => m.Name).ToList();
                    break;
            }

            if (!string.IsNullOrEmpty(searchStr))
            {
                files = files.Where(m => m.FileName.Contains(searchStr)).ToList();
            }

            switch (sort)
            {
                case "name":
                    files = files.OrderBy(m => m.FileName).ToList();
                    break;
                case "name_desc":
                    files = files.OrderByDescending(m => m.FileName).ToList();
                    break;
                case "regDate":
                    files = files.OrderBy(m => m.RegDate).ToList();
                    break;
                case "regDate_desc":
                    files = files.OrderByDescending(m => m.RegDate).ToList();
                    break;
                default:
                    files = files.OrderBy(m => m.FileName).ToList();
                    break;
            }

            ViewBag.Sort = sort;

            ViewBag.Files = files;
            ViewBag.SearchStr = searchStr;
            return View(folders);
        }

        [AjaxOnly]
        public ActionResult FileUpload(int folderID)
        {
            var folder = _shareDB.GetShareFolderByCode(folderID);
            ViewBag.FolderName = folder.Name;
            return View();
        }

        [AjaxOnly]
        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.생성, DirectObject = (int)ServiceDirectObject.자료실)]
        public void FileUpload(IEnumerable<HttpPostedFileBase> postFile, int folderId)
        {
            var folder = _shareDB.GetShareFolderByCode(folderId);
            var toDay = DateTime.Now;
            string folderPath = Server.MapPath("~" + folder.FolderPath);
            bool existFolder = Directory.Exists(folderPath);
            if (!existFolder)
            {
                Directory.CreateDirectory(folderPath);
            }

            List<ShareFile> files = new List<ShareFile>();
            foreach (var file in postFile)
            {
                string fileName = Path.GetFileName(file.FileName);

                bool chkExist = true;
                string newFileName = Path.GetFileNameWithoutExtension(file.FileName);
                newFileName = newFileName.Replace(".", "_");
                newFileName = Server.UrlDecode(newFileName);

                string filExt = Path.GetExtension(file.FileName);
                fileName = newFileName + filExt;
                string filePath = Server.MapPath("~" + folder.FolderPath + "/" + fileName);

                int i = 0;
                //동일명 파일이름 재구성
                while (chkExist)
                {
                    bool existFile = System.IO.File.Exists(filePath);//변경된 파일경로로 다시 존재하는지 체크
                    if (!existFile)
                    {
                        file.SaveAs(filePath);
                        chkExist = false;
                    }
                    else
                    {
                        i = i + 1;
                        //파일명에 _i를 더함
                        fileName = newFileName + "_" + i + filExt;
                        filePath = Server.MapPath("~" + folder.FolderPath + "/" + fileName);
                    }
                }

                ShareFile sfile = new ShareFile
                {
                    FolderID = folderId,
                    AccountID = _accountID,
                    FileName = fileName,
                    FilePath = folder.FolderPath + "/" + fileName,
                    FileSize = file.ContentLength,
                    RegDate = toDay
                };
                files.Add(sfile);
            }

            _shareDB.AddShareFiles(files, true, _accountID);


        }

        [AjaxOnly]
        public ActionResult CreateFolder(int parentID)
        {
            ShareFolder folder = new ShareFolder
            {
                ParentID = parentID,
                DirectLine = ""
            };

            if (parentID == 0)
            {
                folder.FolderPath = "/UploadResource/ReferenceRoom";
                ViewBag.ParentName = _Language.Get("최상위");
            }
            else
            {
                var parent = _shareDB.GetShareFolderByCode(parentID);
                folder.FolderPath = parent.FolderPath;
                folder.DirectLine = parent.DirectLine;
                ViewBag.ParentName = parent.Name;
            }

            return View(folder);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.생성, DirectObject = (int)ServiceDirectObject.자료실)]
        public ActionResult CreateFolder(ShareFolder folder)
        {
            folder.RegDate = DateTime.Now;
            if (folder.ParentID == 0)
            {
                folder.DirectLine = "";
            }

            if (ModelState.IsValid)
            {
                //물리적 경로 생성
                folder.FolderPath = folder.FolderPath + "/" + folder.Name;
                string folderPath = Server.MapPath("~" + folder.FolderPath);
                bool existFolder = Directory.Exists(folderPath);
                if (!existFolder)
                {
                    Directory.CreateDirectory(folderPath);

                    _shareDB.AddShareFolder(folder, true, _accountID);
                    if (folder.ParentID == 0)
                    {
                        folder.DirectLine = "p" + folder.ID;
                    }
                    else
                    {
                        folder.DirectLine = folder.DirectLine + "/p" + folder.ID;
                    }

                    _shareDB.EditShareFolder(folder, false, _accountID);
                    string s = "afterCreateEditFolder('" + folder.ID + "','" + folder.ParentID + "');";
                    return JavaScript(s);
                }
                else
                {
                    ModelState.AddModelError("Name", _Language.Get("이미 존재하는 폴더명입니다"));
                }
            }

            if (folder.ParentID == 0)
            {
                ViewBag.ParentName = _Language.Get("최상위");
            }
            else
            {
                var parent = _shareDB.GetShareFolderByCode(folder.ParentID);
                ViewBag.ParentName = parent.Name;
            }

            return View(folder);
        }

        [AjaxOnly]
        public ActionResult MemoryGageChartView(int folderID)
        {
            long maxStorage = 107374182400;//100GB
            long useStorage = 0;
            if (folderID == 0)
            {
                DirectoryInfo dir = new DirectoryInfo(Server.MapPath("~/UploadResource/ReferenceRoom"));
                useStorage = dir.EnumerateFiles("*.*", SearchOption.AllDirectories).Sum(fi => fi.Length);
            }
            else
            {
                var folder = _shareDB.GetShareFolderByCode(folderID);
                DirectoryInfo dir = new DirectoryInfo(Server.MapPath("~" + folder.FolderPath));
                useStorage = dir.EnumerateFiles("*.*", SearchOption.AllDirectories).Sum(fi => fi.Length);
            }
            ViewBag.MaxStorage = maxStorage;
            ViewBag.UseStorage = useStorage;
            return View();
        }

        [HttpPost]
        [AuditTrail(AuditLevel = 2, Act = (int)ServiceAct.삭제, DirectObject = (int)ServiceDirectObject.자료실)]
        public string DeleteFolderFile(int[] folderIDs, int[] fileIDs)
        {
            string result = "fail";
            //DB와 물리적경로 모두 삭제
            try
            {
                if (folderIDs != null)
                {
                    List<int> delFolderIDs = new List<int>();
                    foreach (var folderID in folderIDs)
                    {
                        var folder = _shareDB.GetShareFolderByCode(folderID);
                        if (folder != null)
                        {
                            string folderPath = folder.FolderPath;
                            folderPath = Server.MapPath("~" + folderPath);
                            bool existFolder = Directory.Exists(folderPath);
                            if (existFolder)
                            {
                                Directory.Delete(folderPath, true);//하위폴더 및 파일도 삭제
                                delFolderIDs.Add(folder.ID);
                            }
                        }
                    }

                    if (delFolderIDs.Count() > 0)
                    {
                        _shareDB.DeleteShareFolders(delFolderIDs, true, _accountID);
                    }
                }

                if (fileIDs != null)
                {
                    List<int> delFileIDs = new List<int>();
                    foreach (var fileID in fileIDs)
                    {
                        var file = _shareDB.GetShareFileByCode(fileID);
                        if (file != null)
                        {
                            string filePath = file.FilePath;
                            filePath = Server.MapPath("~" + filePath);
                            bool existFile = System.IO.File.Exists(filePath);
                            if (existFile)
                            {
                                System.IO.File.Delete(filePath);
                                delFileIDs.Add(file.ID);
                            }
                        }
                    }

                    if (delFileIDs.Count() > 0)
                    {
                        _shareDB.DeleteShareFiles(delFileIDs, true, _accountID);
                    }
                }

                result = "success";
            }
            catch
            {
                result = "fail";
            }
            return result;
        }

        [AjaxOnly]
        [HttpPost]
        public string FileChangeViewType(string listView)
        {
            string result = "success";
            try
            {
                HttpCookie cookie = Request.Cookies["_fileViewType"];
                if (cookie != null)
                {
                    Response.Cookies.Remove("_fileViewType");
                    cookie.Expires = DateTime.Now.AddDays(-10);
                    cookie.Value = null;
                    Response.SetCookie(cookie);

                    HttpCookie newCookie = new HttpCookie("_fileViewType")
                    {
                        Value = listView,
                        Expires = DateTime.Now.AddDays(10)
                    };
                    Response.SetCookie(newCookie);
                }
                else
                {
                    cookie = new HttpCookie("_fileViewType")
                    {
                        Value = listView,
                        Expires = DateTime.Now.AddDays(15)
                    };
                    Response.Cookies.Add(cookie);
                }
            }
            catch
            {
                result = "fail";
            }
            return result;
        }

        [HttpPost]
        public FileResult DownloadZipFiles(string attachIDs)
        {
            var fileName = string.Format("{0}_Files.zip", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
            var tempOutPutPath = Server.MapPath(Url.Content("/UploadResource/ReferenceRoomTemp/")) + fileName;

            using (ZipOutputStream s = new ZipOutputStream(System.IO.File.Create(tempOutPutPath)))
            {
                s.SetLevel(9); // 0-9, 9 being the highest compression  

                byte[] buffer = new byte[4096];

                List<int> attachIDLists = new List<int>();
                if (!string.IsNullOrEmpty(attachIDs))
                {
                    List<string> listofIDs = attachIDs.Split(',').ToList();
                    attachIDLists = listofIDs.Select(m => int.Parse(m)).ToList();
                }

                var filePaths = _shareDB.GetFilePathsByFileCodes(attachIDLists);
                List<string> files = new List<string>();

                foreach (var item in filePaths)
                {
                    files.Add(Server.MapPath(item));
                }

                for (int i = 0; i < files.Count; i++)
                {
                    ZipEntry entry = new ZipEntry(Path.GetFileName(files[i]))
                    {
                        DateTime = DateTime.Now,
                        IsUnicodeText = true
                    };
                    s.PutNextEntry(entry);

                    using (FileStream fs = System.IO.File.OpenRead(files[i]))
                    {
                        int sourceBytes;
                        do
                        {
                            sourceBytes = fs.Read(buffer, 0, buffer.Length);
                            s.Write(buffer, 0, sourceBytes);
                        } while (sourceBytes > 0);
                    }
                }
                s.Finish();
                s.Flush();
                s.Close();

            }

            byte[] finalResult = System.IO.File.ReadAllBytes(tempOutPutPath);
            if (System.IO.File.Exists(tempOutPutPath))
                System.IO.File.Delete(tempOutPutPath);

            if (finalResult == null || !finalResult.Any())
                throw new Exception(String.Format("No Files found with Image"));

            return File(finalResult, "application/zip", fileName);
        }
        [HttpPost]
        public FileResult Download(int fileID)
        {
            var file = _shareDB.GetShareFileByCode(fileID);
            string filePath = file.FilePath;
            string fileName = file.FileName;

            var tempOutPutPath = Server.MapPath(Url.Content(filePath));
            byte[] finalResult = System.IO.File.ReadAllBytes(tempOutPutPath);

            if (finalResult == null || !finalResult.Any())
                throw new Exception(String.Format("No Files found with Image"));

            return File(finalResult, "application/plain", fileName);
        }

        [AjaxOnly]
        public ActionResult Clear()
        {
            return View();
        }

    }
}