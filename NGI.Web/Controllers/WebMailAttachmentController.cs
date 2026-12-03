using ICSharpCode.SharpZipLib.Zip;
using NGI.Core.WebInterfaces;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NGI.Web.Controllers
{
    public class WebMailAttachmentController : Controller
    {
        private readonly IWebMail _mailDB;
        public WebMailAttachmentController(IWebMail mailDB)
        {
            _mailDB = mailDB;
        }

        [AllowAnonymous]
        public FileResult DownloadZipFile(long longID)
        {
            var toDay = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string fpath = Server.MapPath("~/UploadResource/" + toDay);
            bool exists_SubFolder = Directory.Exists(fpath);
            if (!exists_SubFolder)
            {
                Directory.CreateDirectory(fpath);
            }

            var fileName = string.Format("{0}_Files.zip", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
            var tempOutPutPath = Server.MapPath(Url.Content("/UploadResource/" + toDay + "/")) + fileName;

            using (ZipOutputStream s = new ZipOutputStream(System.IO.File.Create(tempOutPutPath)))
            {
                s.SetLevel(9); // 0-9, 9 being the highest compression  

                byte[] buffer = new byte[4096];

                List<string> filePaths = new List<string>();
                filePaths = _mailDB.GetWebMailBigAttachmentPathByCode(longID);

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

            bool delFolder = Directory.Exists(fpath);
            if (delFolder)
            {
                Directory.Delete(fpath);
            }

            if (finalResult == null || !finalResult.Any())
                throw new Exception(String.Format("No Files found with Image"));

            return File(finalResult, "application/zip", fileName);



        }
    }
}