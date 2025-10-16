using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Engine;
using System.Data;
using System.Data.SqlClient;
using NayaCore;

public class RandevuApplication
{
    public int Ekle(RandevuEngine value)
    {
        using (DAL dl = new DAL())
        {
            dl.AddParam("@RandevuTarihi", value.RandevuTarihi);
            dl.AddParam("@HastaId", value.HastaId);
            dl.AddParam("@DoktorId", value.DoktorId);
            dl.TSQLType = CommandType.StoredProcedure;
            return dl.ENonQuery("sp_randevu_ekle");
        }
    }
    public int Duzenle(RandevuEngine value)
    {
        using (DAL dl = new DAL())
        {
            dl.AddParam("@RandevuId", value.RandevuID);
            dl.AddParam("@RandevuTarihi", value.RandevuTarihi);
            dl.AddParam("@HastaId", value.HastaId);
            dl.AddParam("@DoktorId", value.DoktorId);
            dl.TSQLType = CommandType.StoredProcedure;
            return dl.ENonQuery("sp_randevu_duzenle");
        }
    }
    public int Sil(RandevuEngine value)
    {
        using (DAL dl = new DAL())
        {
            dl.AddParam("@RandevuId", value.RandevuID);
            dl.TSQLType = CommandType.StoredProcedure;
            return dl.ENonQuery("sp_randevu_sil");
        }
    }
    public DataTable ListeDT()

    {
        using (DAL dl = new DAL())
        {
            dl.TSQLType = CommandType.StoredProcedure;
            DataTable dt = new DataTable();
            SqlDataAdapter adp = dl.GetAdapter("sp_randevu_getir");
            adp.Fill(dt); return dt;
        }
    }
    public DataTable RandevulariListele()

    {
        using (DAL dl = new DAL())
        {
            dl.TSQLType = CommandType.StoredProcedure;
            DataTable dt = new DataTable();
            SqlDataAdapter adp = dl.GetAdapter("sp_randevulari_getir");
            adp.Fill(dt); return dt;
        }
    }
    public DataTable RandevulariListeleDoktoraGore(int DoktorId)

    {
        using (DAL dl = new DAL())
        {
            dl.TSQLType = CommandType.StoredProcedure;
            DataTable dt = new DataTable();
            SqlDataAdapter adp = dl.GetAdapter("sp_randevulari_getir_doktorgore");
            adp.SelectCommand.CommandType = CommandType.StoredProcedure;
            adp.SelectCommand.CommandTimeout = 10000;
            adp.SelectCommand.Parameters.AddWithValue("@DoktorId", DoktorId);
            adp.Fill(dt); return dt;
        }
    }
    public DataTable RandevulariListeleHastaGore(int HastaId)

    {
        using (DAL dl = new DAL())
        {
            dl.TSQLType = CommandType.StoredProcedure;
            DataTable dt = new DataTable();
            SqlDataAdapter adp = dl.GetAdapter("sp_randevulari_getir_hastagore");
            adp.SelectCommand.CommandType = CommandType.StoredProcedure;
            adp.SelectCommand.CommandTimeout = 10000;
            adp.SelectCommand.Parameters.AddWithValue("@HastaId", HastaId);
            adp.Fill(dt); return dt;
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
    public List<RandevuEngine> SecilenGetir(RandevuEngine value)
    {
        using (DAL dl = new DAL())
        {
            dl.AddParam("@RandevuId", value.RandevuID);
            dl.TSQLType = CommandType.StoredProcedure;
            RandevuEngine Randevu = new RandevuEngine();
            List<RandevuEngine> gelenRandevu = new List<RandevuEngine>();
            SqlDataReader rdr = dl.EReader("sp_randevu_secilen");
            if (rdr.HasRows)
            {
                while (rdr.Read())
                {
                    Randevu.RandevuID = Convert.ToInt32(rdr["RandevuId"]);
                    Randevu.RandevuTarihi = Convert.ToDateTime(rdr["RandevuTarihi"]);
                    Randevu.HastaId = Convert.ToInt32(rdr["HastaId"]);
                    Randevu.DoktorId = Convert.ToInt32(rdr["DoktorId"]);
                    Randevu.UzmanlikAlani = rdr["UzmanlikAlani"].ToString();
                    gelenRandevu.Add(Randevu);
                }
            }
            if (gelenRandevu != null && gelenRandevu.Count > 0)
                return gelenRandevu;
            else
                return null;
        }
    }
    public List<RandevuEngine> RandevuGetirList()
    {
        using (DAL dl = new DAL())
        {
            dl.TSQLType = CommandType.StoredProcedure;
            RandevuEngine Randevu;
            List<RandevuEngine> gelenRandevu = new List<RandevuEngine>();
            SqlDataReader rdr = dl.EReader("sp_Hasta_getir");
            if (rdr.HasRows)
            {
                while (rdr.Read())
                {
                    Randevu = new RandevuEngine();
                    Randevu.RandevuID = Convert.ToInt32(rdr["RandevuId"]);
                    Randevu.RandevuTarihi = Convert.ToDateTime(rdr["RandevuTarihi"]);
                    Randevu.HastaId = Convert.ToInt32(rdr["HastaId"]);
                    Randevu.DoktorId = Convert.ToInt32(rdr["DoktorId"]);
                    gelenRandevu.Add(Randevu);
                }
            }
            if (gelenRandevu != null && gelenRandevu.Count > 0)
                return gelenRandevu;
            else
                return null;
        }
    }
    public int RandevuVarmi(RandevuEngine value)
    {
        using (DAL dl = new DAL())
        {
            dl.TSQLType = CommandType.StoredProcedure;
            dl.AddParam("@RandevuTarihi", value.RandevuTarihi);
            dl.AddParam("@DoktorId", value.DoktorId);
            SqlDataReader rdr = dl.EReader("sp_randevu_kontrol");
            if (rdr.HasRows)
                return 1;
            else
                return 0;
        }
    }

}


