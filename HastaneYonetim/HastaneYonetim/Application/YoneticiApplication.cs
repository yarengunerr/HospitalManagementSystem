using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using Engine;
using NayaCore;

namespace Application
{
    public class YoneticiApplication
    {
        public int Ekle(YoneticiEngine value)
        {
            using (DAL dl = new DAL())
            {
                dl.AddParam("@Ad", value.Ad);
                dl.AddParam("@Soyad", value.Soyad);
                dl.AddParam("@Sifre", value.Sifre);
                dl.AddParam("@KullaniciAdi", value.KullaniciAdi);
                dl.TSQLType = CommandType.StoredProcedure;
                return dl.ENonQuery("sp_yonetici_ekle");
            }
        }
        public int Duzenle(YoneticiEngine value)
        {
            using (DAL dl = new DAL())
            {
                dl.AddParam("@YoneticiID", value.YoneticiID);
                dl.AddParam("@Ad", value.Ad);
                dl.AddParam("@Soyad", value.Soyad);
                dl.AddParam("@Sifre", value.Sifre);
                dl.AddParam("@KullaniciAdi", value.KullaniciAdi);
                dl.TSQLType = CommandType.StoredProcedure;
                return dl.ENonQuery("sp_yonetici_duzenle");
            }
        }
        public int Sil(YoneticiEngine value)
        {
            using (DAL dl = new DAL())
            {
                dl.AddParam("@YoneticiID", value.YoneticiID);
                dl.TSQLType = CommandType.StoredProcedure;
                return dl.ENonQuery("sp_yonetici_sil");
            }
        }
        public DataTable ListeDt()
        {
            using (DAL dl = new DAL())
            {
                dl.TSQLType = CommandType.StoredProcedure;
                DataTable dt = new DataTable();
                SqlDataAdapter adp = dl.GetAdapter("sp_yonetici_listesi");
                adp.Fill(dt); return dt;
            }
        }
        public List<YoneticiEngine> List()
        {
            using (DAL dl = new DAL())
            {
                dl.TSQLType = CommandType.StoredProcedure;
                YoneticiEngine uye;
                List<YoneticiEngine> gelenUye = new List<YoneticiEngine>();
                SqlDataReader rdr = dl.EReader("sp_yonetici_listesi");
                if (rdr.HasRows)
                {
                    while (rdr.Read())
                    {
                        uye = new YoneticiEngine();
                        uye.YoneticiID = Convert.ToInt32(rdr["YoneticiID"]);
                        uye.Ad = rdr["Ad"].ToString();
                        uye.Soyad = rdr["Soyad"].ToString();
                        uye.Sifre = rdr["Sifre"].ToString();
                        uye.KullaniciAdi = rdr["KullaniciAdi"].ToString();
                        gelenUye.Add(uye);
                    }
                }
                if (gelenUye != null && gelenUye.Count > 0)
                {
                    return gelenUye;
                }
                else
                    return null;
            }
        }
        public List<YoneticiEngine> SecileniGetirList(YoneticiEngine value)
        {
            using (DAL dl = new DAL())
            {
                dl.AddParam("@YoneticiID", value.YoneticiID);
                dl.TSQLType = CommandType.StoredProcedure;
                YoneticiEngine uye = new YoneticiEngine();
                List<YoneticiEngine> gelenUye = new List<YoneticiEngine>();
                SqlDataReader rdr = dl.EReader("sp_yonetici_secileni_getir");
                if (rdr.HasRows)
                {
                    rdr.Read();
                    uye.YoneticiID = Convert.ToInt32(rdr["YoneticiID"]);
                    uye.Ad = rdr["Ad"].ToString();
                    uye.Soyad = rdr["Soyad"].ToString();
                    uye.Sifre = rdr["Sifre"].ToString();
                    uye.KullaniciAdi = rdr["KullaniciAdi"].ToString();
                    gelenUye.Add(uye);
                }
                if (gelenUye != null && gelenUye.Count > 0)
                    return gelenUye;
                else
                    return null;
            }
        }
        public List<YoneticiEngine> IDSecileniGetirList(int YoneticiID)
        {
            using (DAL dl = new DAL())
            {
                dl.AddParam("@YoneticiID", YoneticiID);
                dl.TSQLType = CommandType.StoredProcedure;
                YoneticiEngine uye = new YoneticiEngine();
                List<YoneticiEngine> gelenUye = new List<YoneticiEngine>();
                SqlDataReader rdr = dl.EReader("sp_yonetici_secileni_getir");
                if (rdr.HasRows)
                {
                    rdr.Read();
                    uye.YoneticiID = Convert.ToInt32(rdr["YoneticiID"]);
                    uye.Ad = rdr["Ad"].ToString();
                    uye.Soyad = rdr["Soyad"].ToString();
                    uye.Sifre = rdr["Sifre"].ToString();
                    uye.KullaniciAdi = rdr["KullaniciAdi"].ToString();
                    gelenUye.Add(uye);
                }
                if (gelenUye != null && gelenUye.Count > 0)
                    return gelenUye;
                else
                    return null;
            }
        }
        public int GirisYap(YoneticiEngine value)
        {
            using (DAL dl = new DAL())
            {
                dl.AddParam("@KullaniciAdi", value.KullaniciAdi);
                dl.AddParam("@Sifre", value.Sifre);
                dl.TSQLType = CommandType.StoredProcedure;
                SqlDataReader rdr = dl.EReader("sp_yonetici_giris");
                if (rdr.HasRows)
                    return 1;
                else
                    return 0;
            }
        }
        public int UyeVarmi(YoneticiEngine value)
        {
            using (DAL dl = new DAL())
            {
                dl.TSQLType = CommandType.StoredProcedure;
                dl.AddParam("@KullaniciAdi", value.KullaniciAdi);
                SqlDataReader rdr = dl.EReader("sp_yonetici_kullanici_varmi");
                if (rdr.HasRows)
                    return 1;
                else
                    return 0;
            }
        }
        public int UyeBaskaVarmi(YoneticiEngine value)
        {
            using (DAL dl = new DAL())
            {
                dl.TSQLType = CommandType.StoredProcedure;
                dl.AddParam("@KullaniciAdi", value.KullaniciAdi);
                dl.AddParam("@YoneticiID", value.YoneticiID);
                SqlDataReader rdr = dl.EReader("sp_yonetici_kullanici_baska_varmi");
                if (rdr.HasRows)
                    return 1;
                else
                    return 0;
            }
        }
        public int UyeEmailGoreIDGetir(string KullaniciAdi)
        {
            using (DAL dl = new DAL())
            {
                dl.AddParam("@KullaniciAdi", KullaniciAdi);
                dl.TSQLType = CommandType.StoredProcedure;
                SqlDataReader rdr = dl.EReader("sp_yonetici_kullanici_varmi");
                if (rdr.HasRows)
                {
                    rdr.Read();
                    return Convert.ToInt32(rdr["YoneticiID"]);
                }
                else
                    return -1;
            }
        }
        public string YoneticiIDGoreAdGetir(string YoneticiID)
        {
            using (DAL dl = new DAL())
            {
                dl.AddParam("@YoneticiID", YoneticiID);
                dl.TSQLType = CommandType.StoredProcedure;
                SqlDataReader rdr = dl.EReader("sp_yonetici_secileni_getir");
                if (rdr.HasRows)
                {
                    rdr.Read();
                    return rdr["Ad"].ToString();
                }
                else
                    return null;
            }
        }
        public string YoneticiIDGoreSifreGetir(string YoneticiID)
        {
            using (DAL dl = new DAL())
            {
                dl.AddParam("@YoneticiID", YoneticiID);
                dl.TSQLType = CommandType.StoredProcedure;
                SqlDataReader rdr = dl.EReader("sp_yonetici_secileni_getir");
                if (rdr.HasRows)
                {
                    rdr.Read();
                    return rdr["Sifre"].ToString();
                }
                else
                    return null;
            }
        }
        public DataTable UyeAra(string Cumle)
        {
            using (DAL dl = new DAL())
            {
                DataTable dt = new DataTable();
                SqlDataAdapter adp = dl.GetAdapter(Cumle);
                adp.Fill(dt); return dt;
            }
        }
        public object UyeToplam()
        {
            using (DAL dl = new DAL())
            {
                dl.TSQLType = CommandType.StoredProcedure;
                return dl.EScaler("sp_yonetici_toplam");
            }
        }
    }
}
