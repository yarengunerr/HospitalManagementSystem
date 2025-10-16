using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.IO;
using Extra;

namespace HastaneYonetim.Yonetim
{
    public class FileUploader : IHttpHandler
    {
        ResimIslemleri resimislemleri = new ResimIslemleri();
        public void ProcessRequest(HttpContext context)
        {
            resimislemleri.ClearTempFile();
            context.Response.ContentType = "text/plain";
            string dirFullPath = HttpContext.Current.Server.MapPath("~/Upload/TempDoc/");
            string[] files;
            int numFiles;
            files = System.IO.Directory.GetFiles(dirFullPath);
            numFiles = files.Length;
            numFiles = numFiles + 1;
            string str_image = "";
            foreach (string s in context.Request.Files)
            {
                HttpPostedFile file = context.Request.Files[s];
                string fileName = file.FileName;
                string fileExtension = file.ContentType;
                if (!string.IsNullOrEmpty(fileName))
                {
                    fileExtension = Path.GetExtension(fileName);
                    fileName = Path.GetFileNameWithoutExtension(fileName);
                    fileName = fileName.Replace("Ü", "U"); fileName = fileName.Replace("ü", "u");
                    fileName = fileName.Replace("ı", "i"); fileName = fileName.Replace("İ", "I");
                    fileName = fileName.Replace("ö", "o"); fileName = fileName.Replace("Ö", "O");
                    fileName = fileName.Replace("Ş", "S"); fileName = fileName.Replace("ş", "s");
                    fileName = fileName.Replace("Ç", "C"); fileName = fileName.Replace("ç", "c");
                    fileName = fileName.Replace("Ğ", "G"); fileName = fileName.Replace("ğ", "g");
                    fileName = DateTime.Now.Day + DateTime.Now.Month + DateTime.Now.Year + "-" + fileName + "-" + DateTime.Now.Hour + DateTime.Now.Minute + DateTime.Now.Second;
                    str_image = fileName + fileExtension;
                    string pathToSave = HttpContext.Current.Server.MapPath("~/Upload/TempDoc/") + str_image;
                    file.SaveAs(pathToSave);
                }
            }
            context.Response.Write(str_image);
        }
        public bool IsReusable
        {
            get { return false; }
        }
    }
}