using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Engine;
using System.Data;
using System.Data.SqlClient;
using NayaCore;

public class DoktorlarApplication
{
    public int Ekle(DoktorlarEngine value)
    {
        using (DAL dl = new DAL())
        {
            dl.AddParam("@Ad", value.Ad);
            dl.AddParam("@Soyad", value.Soyad);
            dl.AddParam("@UzmanlikAlani", value.UzmanlikAlani);
            dl.AddParam("@CalistigiHastane", value.CalistigiHastane);
            dl.TSQLType = CommandType.StoredProcedure;
            return dl.ENonQuery("sp_doktor_ekle");
        }
    }
    public int Duzenle(DoktorlarEngine value)
    {
        using (DAL dl = new DAL())
        {
            dl.AddParam("@DoktorID", value.DoktorId);
            dl.AddParam("@Ad", value.Ad);
            dl.AddParam("@Soyad", value.Soyad);
            dl.AddParam("@UzmanlikAlani", value.UzmanlikAlani);
            dl.AddParam("@CalistigiHastane", value.CalistigiHastane);
            dl.TSQLType = CommandType.StoredProcedure;
            return dl.ENonQuery("sp_doktor_duzenle");
        }
    }
    public int Sil(DoktorlarEngine value)
    {
        using (DAL dl = new DAL())
        {
            dl.AddParam("@DoktorID", value.DoktorId);
            dl.TSQLType = CommandType.StoredProcedure;
            return dl.ENonQuery("sp_doktor_sil");
        }
    }
    public DataTable ListeDT()

    {
        using (DAL dl = new DAL())
        {
            dl.TSQLType = CommandType.StoredProcedure;
            DataTable dt = new DataTable();
            SqlDataAdapter adp = dl.GetAdapter("sp_doktor_getir");
            adp.Fill(dt); return dt;
        }
    }
    public List<DoktorlarEngine> UzmanlikGetirList()
    {
        using (DAL dl = new DAL())
        {
            dl.TSQLType = CommandType.StoredProcedure;
            DoktorlarEngine doktor;
            List<DoktorlarEngine> gelenDoktor = new List<DoktorlarEngine>();
            SqlDataReader rdr = dl.EReader("sp_uzmanlik_getir");
            if (rdr.HasRows)
            {
                while (rdr.Read())
                {
                    doktor = new DoktorlarEngine();
                    doktor.UzmanlikAlani = rdr["UzmanlikAlani"].ToString();
                    gelenDoktor.Add(doktor);
                }
            }
            if (gelenDoktor != null && gelenDoktor.Count > 0)
                return gelenDoktor;
            else
                return null;
        }
    }
    public List<DoktorlarEngine> UzmanlikGoreDoktorGetirList(string UzmanlikAlani)
    {
        using (DAL dl = new DAL())
        {
            dl.AddParam("@UzmanlikAlani", UzmanlikAlani);
            dl.TSQLType = CommandType.StoredProcedure;
            DoktorlarEngine doktor;
            List<DoktorlarEngine> gelenDoktor = new List<DoktorlarEngine>();
            SqlDataReader rdr = dl.EReader("sp_uzmanlik_gore_getir");
            if (rdr.HasRows)
            {
                while (rdr.Read())
                {
                    doktor = new DoktorlarEngine();
                    doktor.Ad = rdr["Ad"].ToString();
                    doktor.Soyad = rdr["Soyad"].ToString();
                    doktor.DoktorId = Convert.ToInt32(rdr["DoktorId"]);
                    gelenDoktor.Add(doktor);
                }
            }
            if (gelenDoktor != null && gelenDoktor.Count > 0)
                return gelenDoktor;
            else
                return null;
        }
    }
    //public DataTable AktifListeDt(string LanguageKey)
    //{
    //    using (DAL dl = new DAL())
    //    {
    //        dl.TSQLType = CommandType.StoredProcedure;
    //        DataTable dt = new DataTable();
    //        SqlDataAdapter adp = dl.GetAdapter("sp_Hasta_aktif_getir");
    //        adp.SelectCommand.CommandType = CommandType.StoredProcedure;
    //        adp.SelectCommand.CommandTimeout = 10000;
    //        adp.SelectCommand.Parameters.AddWithValue("@LanguageKey", LanguageKey);
    //        adp.Fill(dt); return dt;
    //    }
    //}
    public List<DoktorlarEngine> SecilenGetir(DoktorlarEngine value)
    {
        using (DAL dl = new DAL())
        {
            dl.AddParam("@DoktorID", value.DoktorId);
            dl.TSQLType = CommandType.StoredProcedure;
            DoktorlarEngine Doktor = new DoktorlarEngine();
            List<DoktorlarEngine> gelenDoktor = new List<DoktorlarEngine>();
            SqlDataReader rdr = dl.EReader("sp_doktor_secilen");
            if (rdr.HasRows)
            {
                while (rdr.Read())
                {
                    Doktor.DoktorId = Convert.ToInt32(rdr["DoktorID"]);
                    Doktor.Ad = rdr["Ad"].ToString();
                    Doktor.Soyad = rdr["Soyad"].ToString();
                    Doktor.UzmanlikAlani = rdr["UzmanlikAlani"].ToString();
                    Doktor.CalistigiHastane = rdr["CalistigiHastane"].ToString();
                    gelenDoktor.Add(Doktor);
                }
            }
            if (gelenDoktor != null && gelenDoktor.Count > 0)
                return gelenDoktor;
            else
                return null;
        }
    }
    public string lastRecordID()
    {
        using (DAL dl = new DAL())
        {
            dl.TSQLType = CommandType.StoredProcedure;
            SqlDataReader rdr = dl.EReader("sp_doktor_getir_son");
            if (rdr.HasRows)
            {
                rdr.Read();
                return rdr["DoktorId"].ToString();
            }
            else
            {
                return null;
            }
        }
    }
}


