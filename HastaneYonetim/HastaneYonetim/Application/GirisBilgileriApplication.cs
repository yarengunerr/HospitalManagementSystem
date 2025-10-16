using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Engine;
using System.Data;
using System.Data.SqlClient;
using NayaCore;

public class GirisBilgileriApplication
{
    public int Ekle(GirisBilgileriEngine value)
    {
        using (DAL dl = new DAL())
        {
            dl.AddParam("@KullaniciAdi", value.KullaniciAdi);
            dl.AddParam("@Sifre", value.Sifre);
            dl.AddParam("@KullaniciTipiId", value.KullaniciTipiId);
            dl.AddParam("@HastaDoktorId", value.HastaDoktorId);
            dl.TSQLType = CommandType.StoredProcedure;
            return dl.ENonQuery("sp_kullanici_ekle");
        }
    }
    public int Duzenle(GirisBilgileriEngine value)
    {
        using (DAL dl = new DAL())
        {
            dl.AddParam("@KullaniciId", value.KullaniciId);
            dl.AddParam("@KullaniciAdi", value.KullaniciAdi);
            dl.AddParam("@Sifre", value.Sifre);
            dl.AddParam("@KullaniciTipiId", value.KullaniciTipiId);
            dl.AddParam("@HastaDoktorId", value.HastaDoktorId);
            dl.TSQLType = CommandType.StoredProcedure;
            return dl.ENonQuery("sp_kullanici_duzenle");
        }
    }
    public int PortalDuzenle(GirisBilgileriEngine value)
    {
        using (DAL dl = new DAL())
        {
            dl.AddParam("@KullaniciId", value.KullaniciId);
            dl.AddParam("@KullaniciAdi", value.KullaniciAdi);
            dl.AddParam("@Sifre", value.Sifre);
            dl.TSQLType = CommandType.StoredProcedure;
            return dl.ENonQuery("sp_portal_kullanici_duzenle");
        }
    }
    public int Sil(GirisBilgileriEngine value)
    {
        using (DAL dl = new DAL())
        {
            dl.AddParam("@KullaniciId", value.KullaniciId);
            dl.TSQLType = CommandType.StoredProcedure;
            return dl.ENonQuery("sp_kullanici_sil");
        }
    }
    public DataTable ListeDT()
   
    {
        using (DAL dl = new DAL())
        {
            dl.TSQLType = CommandType.StoredProcedure;
            DataTable dt = new DataTable();
            SqlDataAdapter adp = dl.GetAdapter("sp_kullanici_getir");
            adp.Fill(dt); return dt;
        }
    }
    public List<GirisBilgileriEngine> KullaniciVarmi(string KullaniciAdi)
    {
        using (DAL dl = new DAL())
        {
            dl.AddParam("@KullaniciAdi", KullaniciAdi);
            dl.TSQLType = CommandType.StoredProcedure;
            GirisBilgileriEngine Hasta = new GirisBilgileriEngine();
            List<GirisBilgileriEngine> gelenHasta = new List<GirisBilgileriEngine>();
            SqlDataReader rdr = dl.EReader("sp_kullanici_kontrolu");
            if (rdr.HasRows)
            {
                while (rdr.Read())
                {
                    Hasta.KullaniciId = Convert.ToInt32(rdr["KullaniciId"]);
                    Hasta.KullaniciAdi = rdr["KullaniciAdi"].ToString();
                    Hasta.Sifre = rdr["Sifre"].ToString();
                    Hasta.KullaniciTipiId = Convert.ToInt32(rdr["KullaniciTipiId"]);
                    gelenHasta.Add(Hasta);
                }
            }
            if (gelenHasta != null && gelenHasta.Count > 0)
                return gelenHasta;
            else
                return null;
        }
    }
    public int UyeEmailGoreIDGetir(string KullaniciAdi)
    {
        using (DAL dl = new DAL())
        {
            dl.AddParam("@KullaniciAdi", KullaniciAdi);
            dl.TSQLType = CommandType.StoredProcedure;
            SqlDataReader rdr = dl.EReader("sp_kullanici_varmi");
            if (rdr.HasRows)
            {
                rdr.Read();
                return Convert.ToInt32(rdr["KullaniciId"]);
            }
            else
                return -1;
        }
    }
    public int UyeEmailGoreKullaniciTipiIDGetir(string KullaniciAdi)
    {
        using (DAL dl = new DAL())
        {
            dl.AddParam("@KullaniciAdi", KullaniciAdi);
            dl.TSQLType = CommandType.StoredProcedure;
            SqlDataReader rdr = dl.EReader("sp_kullanici_varmi");
            if (rdr.HasRows)
            {
                rdr.Read();
                return Convert.ToInt32(rdr["KullaniciTipiId"]);
            }
            else
                return -1;
        }
    }
    public int UyeIdGoreHastaDoktorIDGetir(int KullaniciId)
    {
        using (DAL dl = new DAL())
        {
            dl.AddParam("@KullaniciId", KullaniciId);
            dl.TSQLType = CommandType.StoredProcedure;
            SqlDataReader rdr = dl.EReader("sp_kullanici_hastadoktorid_varmi");
            if (rdr.HasRows)
            {
                rdr.Read();
                return Convert.ToInt32(rdr["HastaDoktorId"]);
            }
            else
                return -1;
        }
    }
    //
    public List<GirisBilgileriEngine> SecilenGetir(GirisBilgileriEngine value)
    {
        using (DAL dl = new DAL())
        {
            dl.AddParam("@KullaniciId", value.KullaniciId);
            dl.TSQLType = CommandType.StoredProcedure;
            GirisBilgileriEngine Hasta = new GirisBilgileriEngine();
            List<GirisBilgileriEngine> gelenHasta = new List<GirisBilgileriEngine>();
            SqlDataReader rdr = dl.EReader("sp_kullanici_secilen");
            if (rdr.HasRows)
            {
                while (rdr.Read())
                {
                    Hasta.KullaniciId = Convert.ToInt32(rdr["KullaniciId"]);
                    Hasta.KullaniciAdi = rdr["KullaniciAdi"].ToString();
                    Hasta.Sifre = rdr["Sifre"].ToString();
                    Hasta.KullaniciTipiId = Convert.ToInt32(rdr["KullaniciTipiId"]);
                    gelenHasta.Add(Hasta);
                }
            }
            if (gelenHasta != null && gelenHasta.Count > 0)
                return gelenHasta;
            else
                return null;
        }
    }
    public List<GirisBilgileriEngine> SecileniGetirList(GirisBilgileriEngine value)
    {
        using (DAL dl = new DAL())
        {
            dl.AddParam("@KullaniciId", value.KullaniciId);
            dl.TSQLType = CommandType.StoredProcedure;
            GirisBilgileriEngine uye = new GirisBilgileriEngine();
            List<GirisBilgileriEngine> gelenUye = new List<GirisBilgileriEngine>();
            SqlDataReader rdr = dl.EReader("sp_kullanici_secileni_getir");
            if (rdr.HasRows)
            {
                rdr.Read();
                uye.KullaniciId = Convert.ToInt32(rdr["KullaniciId"]);
                uye.KullaniciTipiId = Convert.ToInt32(rdr["KullaniciTipiId"]);
                uye.KullaniciAdi = rdr["KullaniciAdi"].ToString();
                uye.Sifre = rdr["Sifre"].ToString();
                gelenUye.Add(uye);
            }
            if (gelenUye != null && gelenUye.Count > 0)
                return gelenUye;
            else
                return null;
        }
    }
    public int GirisYap(GirisBilgileriEngine value)
    {
        using (DAL dl = new DAL())
        {
            dl.AddParam("@KullaniciAdi", value.KullaniciAdi);
            dl.AddParam("@Sifre", value.Sifre);
            dl.TSQLType = CommandType.StoredProcedure;
            SqlDataReader rdr = dl.EReader("sp_kullanici_giris");
            if (rdr.HasRows)
                return 1;
            else
                return 0;
        }
    }
}


