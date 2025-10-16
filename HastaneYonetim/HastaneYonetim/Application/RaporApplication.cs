using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Engine;
using System.Data;
using System.Data.SqlClient;
using NayaCore;

public class RaporApplication
{
    public int Ekle(TibbiRaporlarEngine value)
    {
        using (DAL dl = new DAL())
        {
            dl.AddParam("@HastaId", value.HastaId);
            dl.AddParam("@RaporIcerigi", value.RaporIcerigi);
            dl.TSQLType = CommandType.StoredProcedure;
            return dl.ENonQuery("sp_rapor_ekle");
        }
    }
    public int Duzenle(TibbiRaporlarEngine value)
    {
        using (DAL dl = new DAL())
        {
            dl.AddParam("@RaporId", value.RaporId);
            dl.AddParam("@HastaId", value.HastaId);
            dl.AddParam("@RaporIcerigi", value.RaporIcerigi);
            dl.TSQLType = CommandType.StoredProcedure;
            return dl.ENonQuery("sp_rapor_duzenle");
        }
    }
    public int Sil(TibbiRaporlarEngine value)
    {
        using (DAL dl = new DAL())
        {
            dl.AddParam("@RaporId", value.RaporId);
            dl.TSQLType = CommandType.StoredProcedure;
            return dl.ENonQuery("sp_rapor_sil");
        }
    }
    public DataTable ListeDT()
   
    {
        using (DAL dl = new DAL())
        {
            dl.TSQLType = CommandType.StoredProcedure;
            DataTable dt = new DataTable();
            SqlDataAdapter adp = dl.GetAdapter("sp_rapor_getir");
            adp.Fill(dt); return dt;
        }
    }
    public DataTable ListeDTHastayaGore(int HastaId)
   
    {
        using (DAL dl = new DAL())
        {
            dl.TSQLType = CommandType.StoredProcedure;
            DataTable dt = new DataTable();
            SqlDataAdapter adp = dl.GetAdapter("sp_rapor_getir_hastagore");
            adp.SelectCommand.CommandType = CommandType.StoredProcedure;
            adp.SelectCommand.CommandTimeout = 10000;
            adp.SelectCommand.Parameters.AddWithValue("@HastaId", HastaId);
            adp.Fill(dt); return dt;
        }
    }
    public DataTable ListeDTDoktorGore(int DoktorId)
   
    {
        using (DAL dl = new DAL())
        {
            dl.TSQLType = CommandType.StoredProcedure;
            DataTable dt = new DataTable();
            SqlDataAdapter adp = dl.GetAdapter("sp_rapor_getir_doktorgore");
            adp.SelectCommand.CommandType = CommandType.StoredProcedure;
            adp.SelectCommand.CommandTimeout = 10000;
            adp.SelectCommand.Parameters.AddWithValue("@DoktorId", DoktorId);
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
    public List<TibbiRaporlarEngine> SecilenGetir(TibbiRaporlarEngine value)
    {
        using (DAL dl = new DAL())
        {
            dl.AddParam("@RaporId", value.RaporId);
            dl.TSQLType = CommandType.StoredProcedure;
            TibbiRaporlarEngine rapor = new TibbiRaporlarEngine();
            List<TibbiRaporlarEngine> gelenRapor = new List<TibbiRaporlarEngine>();
            SqlDataReader rdr = dl.EReader("sp_rapor_secilen");
            if (rdr.HasRows)
            {
                while (rdr.Read())
                {
                    rapor.RaporId = Convert.ToInt32(rdr["RaporId"]);
                    rapor.HastaId = Convert.ToInt32(rdr["HastaId"]);
                    rapor.RaporIcerigi = rdr["RaporIcerigi"].ToString();
                    gelenRapor.Add(rapor);
                }
            }
            if (gelenRapor != null && gelenRapor.Count > 0)
                return gelenRapor;
            else
                return null;
        }
    }


}


