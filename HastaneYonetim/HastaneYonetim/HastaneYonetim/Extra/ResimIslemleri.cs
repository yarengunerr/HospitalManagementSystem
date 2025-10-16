using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Drawing;
using System.Linq;
using System.Text;
using System.IO;
using System.Web;
using System.Web.UI.WebControls;
using AjaxControlToolkit;

namespace Extra
{
    public class ResimIslemleri
    {
        public bool HasImage(string resim)
        {
            if (resim != null && resim != "" && resim != "logo.png" && resim != "resim-yok.png" && resim != "logo.jpg" && resim != "resim-yok.jpg")
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public bool ResimUzatiKontrol(AsyncFileUpload flResim)
        {
            bool durum = false;
            string filename = System.IO.Path.GetFileName(flResim.FileName);
            string ext = System.IO.Path.GetExtension(filename).ToUpper();
            if (ext == ".JPG" || ext == ".JPEG" || ext == ".GIF" || ext == ".PNG")
            {
                durum = true;
            }
            else
                durum = false;
            return durum;
        }
        public bool ResimUzatiKontrolFile(FileUpload flResim)
        {
            bool durum = false;
            string filename = System.IO.Path.GetFileName(flResim.FileName);
            string ext = System.IO.Path.GetExtension(filename).ToUpper();
            if (ext == ".JPG" || ext == ".JPEG" || ext == ".GIF" || ext == ".PNG")
            {
                durum = true;
            }
            else
                durum = false;
            return durum;
        }
        public bool DosyaUzatiKontrolFileUpload(FileUpload flDosya)
        {
            bool durum = false;
            string filename = System.IO.Path.GetFileName(flDosya.FileName);
            string ext = System.IO.Path.GetExtension(filename).ToUpper();
            if (ext == ".DOC" || ext == ".DOCX" || ext == ".XLS" || ext == ".XLSX" || ext == ".PDF" || ext == ".JPG" || ext == ".JPEG" || ext == ".PNG")
            {
                durum = true;
            }
            else
                durum = false;
            return durum;
        }
        public bool DosyaUzatiKontrol(AsyncFileUpload flDosya)
        {
            bool durum = false;
            string filename = System.IO.Path.GetFileName(flDosya.FileName);
            string ext = System.IO.Path.GetExtension(filename).ToUpper();
            if (ext == ".DOC" || ext == ".DOCX" || ext == ".XLS" || ext == ".XLSX" || ext == ".PDF" || ext == ".JPG" || ext == ".JPEG" || ext == ".PNG")
            {
                durum = true;
            }
            else
                durum = false;
            return durum;
        }
        public string DokumanYukleFile(string dokumanadi, string source, string destination)
        {
            File.Copy(HttpContext.Current.Server.MapPath(source + dokumanadi), HttpContext.Current.Server.MapPath(destination + dokumanadi), true);
            return dokumanadi;
        }
        public string DokumanYukle(AsyncFileUpload FLDokuman, string dokumanyol)
        {
            string docUzanti = Path.GetExtension(FLDokuman.FileName).ToLower();
            string dokumanadi = Path.GetFileNameWithoutExtension(FLDokuman.FileName).Replace(" ", "-");
            dokumanadi = dokumanadi.Replace("Ü", "U"); dokumanadi = dokumanadi.Replace("ü", "u");
            dokumanadi = dokumanadi.Replace("ı", "i"); dokumanadi = dokumanadi.Replace("İ", "I");
            dokumanadi = dokumanadi.Replace("ö", "o"); dokumanadi = dokumanadi.Replace("Ö", "O");
            dokumanadi = dokumanadi.Replace("Ş", "S"); dokumanadi = dokumanadi.Replace("ş", "s");
            dokumanadi = dokumanadi.Replace("Ç", "C"); dokumanadi = dokumanadi.Replace("ç", "c");
            dokumanadi = dokumanadi.Replace("Ğ", "G");
            dokumanadi = DateTime.Now.Day + DateTime.Now.Month + DateTime.Now.Year + "-" + dokumanadi + "-" + DateTime.Now.Hour + DateTime.Now.Minute + DateTime.Now.Second;
            //string password = Guid.NewGuid().ToString();
            string extensionDokuman = dokumanadi + docUzanti;
            FLDokuman.SaveAs(HttpContext.Current.Server.MapPath(dokumanyol + extensionDokuman));
            return extensionDokuman;
        }
        public string DokumanYukleFileUpload(FileUpload FLDokuman, string dokumanyol)
        {
            string docUzanti = Path.GetExtension(FLDokuman.FileName).ToLower();
            string dokumanadi = Path.GetFileNameWithoutExtension(FLDokuman.FileName).Replace(" ", "-");
            dokumanadi = dokumanadi.Replace("Ü", "U"); dokumanadi = dokumanadi.Replace("ü", "u");
            dokumanadi = dokumanadi.Replace("ı", "i"); dokumanadi = dokumanadi.Replace("İ", "I");
            dokumanadi = dokumanadi.Replace("ö", "o"); dokumanadi = dokumanadi.Replace("Ö", "O");
            dokumanadi = dokumanadi.Replace("Ş", "S"); dokumanadi = dokumanadi.Replace("ş", "s");
            dokumanadi = dokumanadi.Replace("Ç", "C"); dokumanadi = dokumanadi.Replace("ç", "c");
            dokumanadi = dokumanadi.Replace("Ğ", "G");
            dokumanadi = DateTime.Now.Day + DateTime.Now.Month + DateTime.Now.Year + "-" + dokumanadi + "-" + DateTime.Now.Hour + DateTime.Now.Minute + DateTime.Now.Second;
            //string password = Guid.NewGuid().ToString();
            string extensionDokuman = dokumanadi + docUzanti;
            FLDokuman.SaveAs(HttpContext.Current.Server.MapPath(dokumanyol + extensionDokuman));
            return extensionDokuman;
        }
        public string DokumanYukleFileUploadEn(FileUpload FLDokuman, string dokumanyol)
        {
            string docUzanti = Path.GetExtension(FLDokuman.FileName).ToLower();
            string dokumanadi = Path.GetFileNameWithoutExtension(FLDokuman.FileName).Replace(" ", "-");
            dokumanadi = dokumanadi.Replace("Ü", "U"); dokumanadi = dokumanadi.Replace("ü", "u");
            dokumanadi = dokumanadi.Replace("ı", "i"); dokumanadi = dokumanadi.Replace("İ", "I");
            dokumanadi = dokumanadi.Replace("ö", "o"); dokumanadi = dokumanadi.Replace("Ö", "O");
            dokumanadi = dokumanadi.Replace("Ş", "S"); dokumanadi = dokumanadi.Replace("ş", "s");
            dokumanadi = dokumanadi.Replace("Ç", "C"); dokumanadi = dokumanadi.Replace("ç", "c");
            dokumanadi = dokumanadi.Replace("Ğ", "G");
            dokumanadi = DateTime.Now.Day + DateTime.Now.Month + DateTime.Now.Year + "-" + dokumanadi + "-en-" + DateTime.Now.Hour + DateTime.Now.Minute + DateTime.Now.Second;
            //string password = Guid.NewGuid().ToString();
            string extensionDokuman = dokumanadi + docUzanti;
            FLDokuman.SaveAs(HttpContext.Current.Server.MapPath(dokumanyol + extensionDokuman));
            return extensionDokuman;
        }
        public string KucukResimYukle(string ResimAd, string resimyol, string kucukresimyol, int KucukResminGenislik, int KucukResimYukseklik)
        {
            Bitmap myBitmap = new Bitmap(HttpContext.Current.Server.MapPath(resimyol + ResimAd));
            if (myBitmap.Width > KucukResminGenislik)
            {
                int newImageHeight = (int)(myBitmap.Height * ((float)KucukResminGenislik / (float)myBitmap.Width));
                Bitmap resizedImage = new Bitmap(KucukResminGenislik, newImageHeight);
                Graphics gr = Graphics.FromImage(resizedImage);
                gr.InterpolationMode = InterpolationMode.HighQualityBilinear;
                gr.DrawImage(myBitmap, 0, 0, KucukResminGenislik, newImageHeight);
                // Save the resized image:
                resizedImage.Save(HttpContext.Current.Server.MapPath(kucukresimyol + ResimAd));
            }
            else
            {
                // Save the source image (no resizing necessary):
                myBitmap.Save(HttpContext.Current.Server.MapPath(kucukresimyol + ResimAd));
            }
            return ResimAd;
        }
        public string ResimYukleFolder(string ResimAd, string resimyol, string buyukresimyol, string kucukresimyol, int KucukResminGenislik, int KucukResimYukseklik)
        {
            Bitmap myBitmap = new Bitmap(HttpContext.Current.Server.MapPath(resimyol + ResimAd));
            myBitmap.Save(HttpContext.Current.Server.MapPath(buyukresimyol + ResimAd));
            if (myBitmap.Width > KucukResminGenislik)
            {
                int newImageHeight = (int)(myBitmap.Height * ((float)KucukResminGenislik / (float)myBitmap.Width));
                Bitmap resizedImage = new Bitmap(KucukResminGenislik, newImageHeight);
                Graphics gr = Graphics.FromImage(resizedImage);
                gr.InterpolationMode = InterpolationMode.HighQualityBilinear;
                gr.DrawImage(myBitmap, 0, 0, KucukResminGenislik, newImageHeight);
                // Save the resized image:
                //resizedImage.Save(HttpContext.Current.Server.MapPath(buyukresimyol + ResimAd));
                resizedImage.Save(HttpContext.Current.Server.MapPath(kucukresimyol + ResimAd));
            }
            else
            {
                // Save the source image (no resizing necessary):
                myBitmap.Save(HttpContext.Current.Server.MapPath(kucukresimyol + ResimAd));
                //myBitmap.Save(HttpContext.Current.Server.MapPath(buyukresimyol + ResimAd));
            }
            return ResimAd;
        }
        public string resimyukleTek(AsyncFileUpload FUResim, string resimyol, string kucukresimyol, int KucukResminGenislik, int KucukResimYukseklik)
        {
            string resimad = FUResim.FileName.Replace(" ", "-").Replace(".jpg", "").Replace(".JPG", "").Replace(".png", "").Replace(".PNG", "");
            resimad = resimad.Replace("Ü", "U"); resimad = resimad.Replace("ü", "u");
            resimad = resimad.Replace("ı", "i"); resimad = resimad.Replace("İ", "I");
            resimad = resimad.Replace("ö", "o"); resimad = resimad.Replace("Ö", "O");
            resimad = resimad.Replace("Ş", "S"); resimad = resimad.Replace("ş", "s");
            resimad = resimad.Replace("Ç", "C"); resimad = resimad.Replace("ç", "c"); resimad = resimad.Replace("Ğ", "G");
            resimad = DateTime.Now.Day + DateTime.Now.Month + DateTime.Now.Year + "-" + resimad + "-" + DateTime.Now.Hour + DateTime.Now.Minute + DateTime.Now.Second;
            //string password = Guid.NewGuid().ToString();
            string extensionResim = string.Format("{0}.jpg", resimad);
            string fileNameResim = FUResim.FileName;
            FUResim.SaveAs(HttpContext.Current.Server.MapPath(resimyol + extensionResim));
            Bitmap myBitmapBuyuk = new Bitmap(HttpContext.Current.Server.MapPath(resimyol + extensionResim));
            Bitmap myBitmap = new Bitmap(HttpContext.Current.Server.MapPath(resimyol + extensionResim));
            decimal ResimYukseklik3 = myBitmap.Height;
            decimal ResimUzunluk3 = myBitmap.Width;
            if (myBitmap.Width > KucukResminGenislik)
            {
                int newImageHeight = (int)(myBitmap.Height * ((float)KucukResminGenislik / (float)myBitmap.Width));
                Bitmap resizedImage = new Bitmap(KucukResminGenislik, newImageHeight);
                Graphics gr = Graphics.FromImage(resizedImage);
                gr.InterpolationMode = InterpolationMode.HighQualityBilinear;
                gr.DrawImage(myBitmap, 0, 0, KucukResminGenislik, newImageHeight);
                // Save the resized image:
                resizedImage.Save(HttpContext.Current.Server.MapPath(kucukresimyol + extensionResim));
            }
            else
            {
                // Save the source image (no resizing necessary):
                myBitmap.Save(HttpContext.Current.Server.MapPath(kucukresimyol + extensionResim));
            }
            myBitmapBuyuk.Dispose();
            myBitmap.Dispose();
            return extensionResim;
        }
        public string resimyukleFile(FileUpload FUResim, string resimyol, string kucukresimyol, int KucukResminGenislik, int KucukResimYukseklik)
        {
            string resimad = FUResim.FileName.Replace(" ", "-").Replace(".jpg", "").Replace(".JPG", "").Replace(".PNG", "").Replace(".png", "");
            resimad = resimad.ToLower();
            resimad = resimad.Replace("Ü", "U"); resimad = resimad.Replace("ü", "u");
            resimad = resimad.Replace("ı", "i"); resimad = resimad.Replace("İ", "I");
            resimad = resimad.Replace("ö", "o"); resimad = resimad.Replace("Ö", "O");
            resimad = resimad.Replace("Ş", "S"); resimad = resimad.Replace("ş", "s");
            resimad = resimad.Replace("Ç", "C"); resimad = resimad.Replace("ç", "c");
            resimad = resimad.Replace("Ğ", "G"); resimad = resimad.Replace("ğ", "g");
            resimad = resimad.Replace("(", ""); resimad = resimad.Replace(")", "");
            resimad = resimad.Replace(",", ""); resimad = resimad.Replace("'", "");
            resimad = DateTime.Now.Day + DateTime.Now.Month + DateTime.Now.Year + "-" + resimad + "-" + DateTime.Now.Hour + DateTime.Now.Minute + DateTime.Now.Second;
            string extensionResim = string.Format("{0}.jpg", resimad);
            string fileNameResim = FUResim.FileName;
            FUResim.SaveAs(HttpContext.Current.Server.MapPath(resimyol + extensionResim));
            Bitmap myBitmap = new Bitmap(HttpContext.Current.Server.MapPath(resimyol + extensionResim));
            decimal ResimYukseklik3 = myBitmap.Height;
            decimal ResimUzunluk3 = myBitmap.Width;
            if (myBitmap.Width > KucukResminGenislik)
            {
                int newImageHeight = (int)(myBitmap.Height * ((float)KucukResminGenislik / (float)myBitmap.Width));
                Bitmap resizedImage = new Bitmap(KucukResminGenislik, newImageHeight);
                Graphics gr = Graphics.FromImage(resizedImage);
                gr.InterpolationMode = InterpolationMode.HighQualityBicubic;
                gr.DrawImage(myBitmap, 0, 0, KucukResminGenislik, newImageHeight);
                // Save the resized image:
                resizedImage.Save(HttpContext.Current.Server.MapPath(kucukresimyol + extensionResim));
            }
            else
            {
                // Save the source image (no resizing necessary):
                myBitmap.Save(HttpContext.Current.Server.MapPath(kucukresimyol + extensionResim));
            }
            //Bitmap resim_150 = new Bitmap(myBitmap, olacak_gen, olacak_yuk);
            //resim_150.Save(HttpContext.Current.Server.MapPath(kucukresimyol + extensionResim));
            //resim_150.Dispose();
            //myBitmap.Dispose();
            return extensionResim;
        }
        public string resimyukleFileEn(FileUpload FUResim, string resimyol, string kucukresimyol, int KucukResminGenislik, int KucukResimYukseklik)
        {
            string resimad = FUResim.FileName.Replace(" ", "-").Replace(".jpg", "").Replace(".JPG", "").Replace(".PNG", "").Replace(".png", "");
            resimad = resimad.ToLower();
            resimad = resimad.Replace("Ü", "U"); resimad = resimad.Replace("ü", "u");
            resimad = resimad.Replace("ı", "i"); resimad = resimad.Replace("İ", "I");
            resimad = resimad.Replace("ö", "o"); resimad = resimad.Replace("Ö", "O");
            resimad = resimad.Replace("Ş", "S"); resimad = resimad.Replace("ş", "s");
            resimad = resimad.Replace("Ç", "C"); resimad = resimad.Replace("ç", "c");
            resimad = resimad.Replace("Ğ", "G"); resimad = resimad.Replace("ğ", "g");
            resimad = resimad.Replace("(", ""); resimad = resimad.Replace(")", "");
            resimad = resimad.Replace(",", ""); resimad = resimad.Replace("'", "");
            resimad = DateTime.Now.Day + DateTime.Now.Month + DateTime.Now.Year + "-" + resimad + "-en-" + DateTime.Now.Hour + DateTime.Now.Minute + DateTime.Now.Second;
            string extensionResim = string.Format("{0}.jpg", resimad);
            string fileNameResim = FUResim.FileName;
            FUResim.SaveAs(HttpContext.Current.Server.MapPath(resimyol + extensionResim));
            Bitmap myBitmap = new Bitmap(HttpContext.Current.Server.MapPath(resimyol + extensionResim));
            decimal ResimYukseklik3 = myBitmap.Height;
            decimal ResimUzunluk3 = myBitmap.Width;
            if (myBitmap.Width > KucukResminGenislik)
            {
                int newImageHeight = (int)(myBitmap.Height * ((float)KucukResminGenislik / (float)myBitmap.Width));
                Bitmap resizedImage = new Bitmap(KucukResminGenislik, newImageHeight);
                Graphics gr = Graphics.FromImage(resizedImage);
                gr.InterpolationMode = InterpolationMode.HighQualityBicubic;
                gr.DrawImage(myBitmap, 0, 0, KucukResminGenislik, newImageHeight);
                // Save the resized image:
                resizedImage.Save(HttpContext.Current.Server.MapPath(kucukresimyol + extensionResim));
            }
            else
            {
                // Save the source image (no resizing necessary):
                myBitmap.Save(HttpContext.Current.Server.MapPath(kucukresimyol + extensionResim));
            }
            //Bitmap resim_150 = new Bitmap(myBitmap, olacak_gen, olacak_yuk);
            //resim_150.Save(HttpContext.Current.Server.MapPath(kucukresimyol + extensionResim));
            //resim_150.Dispose();
            //myBitmap.Dispose();
            return extensionResim;
        }
        public string resimyukleFile(FileUpload FUResim, string resimyol, string kucukresimyol, int bigimage, int KucukResminGenislik, int
       KucukResimYukseklik)
        {
            using (var image = System.Drawing.Image.FromStream(FUResim.PostedFile.InputStream))
            {
                string resimad = RewriteReplace.ImageWords(FUResim.FileName);
                resimad = DateTime.Now.Day + DateTime.Now.Month + DateTime.Now.Year + "-" + resimad + "-" + DateTime.Now.Hour + DateTime.Now.Minute + DateTime.Now.Second;
                string fileNameResim = FUResim.FileName;
                string fileExtension = Path.GetExtension(fileNameResim);
                string getfileName = resimad + fileExtension;

                var newWidth = image.Width;
                var newHeight = image.Height;
                if (image.Width > bigimage)
                {
                    newWidth = bigimage;
                    newHeight = (int)(image.Height * ((float)bigimage / (float)image.Width));
                }
                string pathToSave = resimyol + getfileName;
                string smallpath = kucukresimyol + getfileName;
                var myBitmap = new Bitmap(image, newWidth, newHeight);

                var graf = Graphics.FromImage(myBitmap);
                graf.CompositingQuality = CompositingQuality.HighQuality;
                graf.SmoothingMode = SmoothingMode.HighQuality;
                graf.InterpolationMode = InterpolationMode.HighQualityBicubic;
                var imageRectangle = new Rectangle(0, 0, newWidth, newHeight);
                graf.DrawImage(image, imageRectangle);
                graf.Dispose();
                MemoryStream m = new MemoryStream();
                if (fileExtension == ".png")
                {
                    myBitmap.Save(m, System.Drawing.Imaging.ImageFormat.Png);
                }
                else if (fileExtension == ".gif")
                {
                    myBitmap.Save(m, System.Drawing.Imaging.ImageFormat.Gif);
                }
                else
                {
                    myBitmap.Save(m, System.Drawing.Imaging.ImageFormat.Jpeg);
                }

                byte[] convertedToBytes = m.ToArray();
                System.IO.File.WriteAllBytes(HttpContext.Current.Server.MapPath(pathToSave), convertedToBytes);

                decimal ResimYukseklik3 = myBitmap.Height;
                decimal ResimUzunluk3 = myBitmap.Width;

                if (myBitmap.Width > KucukResminGenislik)
                {
                    int newImageHeight = (int)(myBitmap.Height * ((float)KucukResminGenislik / (float)myBitmap.Width));
                    Bitmap resizedImage = new Bitmap(KucukResminGenislik, newImageHeight);
                    Graphics gr = Graphics.FromImage(resizedImage);
                    gr.CompositingQuality = CompositingQuality.HighQuality;
                    gr.SmoothingMode = SmoothingMode.HighQuality;
                    gr.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    gr.DrawImage(myBitmap, 0, 0, KucukResminGenislik, newImageHeight);
                    gr.Dispose();
                    // Save the resized image:
                    MemoryStream msmall = new MemoryStream();
                    if (fileExtension == ".png")
                    {
                        resizedImage.Save(msmall, System.Drawing.Imaging.ImageFormat.Png);
                    }
                    else if (fileExtension == ".gif")
                    {
                        resizedImage.Save(msmall, System.Drawing.Imaging.ImageFormat.Gif);
                    }
                    else
                    {
                        resizedImage.Save(msmall, System.Drawing.Imaging.ImageFormat.Jpeg);
                    }
                    byte[] convertedToBytessmall = msmall.ToArray();
                    System.IO.File.WriteAllBytes(HttpContext.Current.Server.MapPath(smallpath), convertedToBytessmall);
                }
                else
                {
                    // Save the source image (no resizing necessary):
                    MemoryStream msmall = new MemoryStream();
                    if (fileExtension == ".png")
                    {
                        myBitmap.Save(msmall, System.Drawing.Imaging.ImageFormat.Png);
                    }
                    else if (fileExtension == ".gif")
                    {
                        myBitmap.Save(msmall, System.Drawing.Imaging.ImageFormat.Gif);
                    }
                    else
                    {
                        myBitmap.Save(msmall, System.Drawing.Imaging.ImageFormat.Jpeg);
                    }
                    byte[] convertedToBytessmall = msmall.ToArray();
                    System.IO.File.WriteAllBytes(HttpContext.Current.Server.MapPath(smallpath), convertedToBytessmall);
                }
                return getfileName;
            }
        }
        public void resimsil(string resimadi, string resimyol, string kucukresimyol)
        {
            try
            {
                //Resim daha önceden elle silindiyse hata vermemesi için var olup olmadığını kontrol ettik.
                if (File.Exists(HttpContext.Current.Server.MapPath(resimyol + resimadi)))
                {
                    string dosya = HttpContext.Current.Server.MapPath(resimyol + resimadi);
                    File.Delete(dosya);
                }
                //Resim daha önceden elle silindiyse hata vermemesi için var olup olmadığını kontrol ettik.
                if (File.Exists(HttpContext.Current.Server.MapPath(kucukresimyol + resimadi)))
                {
                    string dosyakucuk = HttpContext.Current.Server.MapPath(kucukresimyol + resimadi);
                    File.Delete(dosyakucuk);
                }
            }
            catch (Exception) { }
        }
        public void ClearTempImg()
        {
            try
            {
                string dirFullPath = HttpContext.Current.Server.MapPath("~/Upload/TempImg/");
                string[] images = System.IO.Directory.GetFiles(dirFullPath);

                string ImgName;
                foreach (string s in images)
                {
                    string[] deger = s.Split('\\');
                    ImgName = deger[deger.Length - 1];

                    if (!string.IsNullOrEmpty(ImgName))
                    {
                        //str_image = fileName + numFiles.ToString() + fileExtension;
                        string pathToSave = HttpContext.Current.Server.MapPath("~/Upload/TempImg/") + ImgName;
                        //FileInfo myfileinf = new FileInfo(pathToSave);
                        //myfileinf.Delete();
                        System.GC.Collect();
                        System.GC.WaitForPendingFinalizers();
                        File.Delete(pathToSave);
                    }
                }
            }
            catch (Exception ex)
            {
                string asdasd = ex.Message;
            }
        }
        public void ClearTempFile()
        {
            try
            {
                string dirFullPathDoc = HttpContext.Current.Server.MapPath("~/Upload/TempDoc/");
                string[] files = System.IO.Directory.GetFiles(dirFullPathDoc);
                string FileName;
                foreach (string s in files)
                {
                    string[] deger = s.Split('\\');
                    FileName = deger[deger.Length - 1];

                    if (!string.IsNullOrEmpty(FileName))
                    {
                        //str_image = fileName + numFiles.ToString() + fileExtension;
                        string pathToSave = HttpContext.Current.Server.MapPath("~/Upload/TempDoc/") + FileName;
                        System.GC.Collect();
                        System.GC.WaitForPendingFinalizers();
                        File.Delete(pathToSave);
                    }
                }
            }
            catch (Exception ex)
            {
                string asdasd = ex.Message;
            }
        }
        public void dokumansil(string dokumanadi, string dokumanyol)
        {
            try
            {
                //Resim daha önceden elle silindiyse hata vermemesi için var olup olmadığını kontrol ettik.
                if (File.Exists(HttpContext.Current.Server.MapPath(dokumanyol + dokumanadi)))
                {
                    File.Delete(HttpContext.Current.Server.MapPath(dokumanyol + dokumanadi));
                }
            }
            catch (Exception) { }
        }
        public void resimsilfull(string resimadi)
        {
            try
            {
                string resimyolu = resimadi.Replace(HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority), "~");
                //Resim daha önceden elle silindiyse hata vermemesi için var olup olmadığını kontrol ettik.
                if (File.Exists(resimyolu))
                {
                    //string dosya = HttpContext.Current.Server.MapPath(resimyolu);
                    File.Delete(resimyolu);
                }
                resimyolu = resimyolu.Replace("/Buyuk/", "/Kucuk/");
                //Resim daha önceden elle silindiyse hata vermemesi için var olup olmadığını kontrol ettik.
                if (File.Exists(resimyolu))
                {
                    //string dosyakucuk = HttpContext.Current.Server.MapPath(resimyolu);
                    File.Delete(resimyolu);
                }
            }
            catch (Exception) { }
        }
    }
}
