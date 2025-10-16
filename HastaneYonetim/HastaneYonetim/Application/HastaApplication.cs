using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Engine;
using System.Data;
using System.Data.SqlClient;
using NayaCore;

public class HastaApplication
{
    public int Ekle(HastaEngine value)
    {
        using (DAL dl = new DAL())
        {
            dl.AddParam("@Ad", value.Ad);
            dl.AddParam("@Soyad", value.Soyad);
            dl.AddParam("@DogumTarihi", value.DogumTarihi);
            dl.AddParam("@Cinsiyet", value.Cinsiyet);
            dl.AddParam("@TelefonNo", value.TelefonNo);
            dl.AddParam("@Adres", value.Adres);
            dl.TSQLType = CommandType.StoredProcedure;
            return dl.ENonQuery("sp_hasta_ekle");
        }
    }
    public int Duzenle(HastaEngine value)
    {
        using (DAL dl = new DAL())
        {
            dl.AddParam("@HastaID", value.HastaID);
            dl.AddParam("@Ad", value.Ad);
            dl.AddParam("@Soyad", value.Soyad);
            dl.AddParam("@DogumTarihi", value.DogumTarihi);
            dl.AddParam("@Cinsiyet", value.Cinsiyet);
            dl.AddParam("@TelefonNo", value.TelefonNo);
            dl.AddParam("@Adres", value.Adres);
            dl.TSQLType = CommandType.StoredProcedure;
            return dl.ENonQuery("sp_hasta_duzenle");
        }
    }
    public int Sil(HastaEngine value)
    {
        using (DAL dl = new DAL())
        {
            dl.AddParam("@HastaID", value.HastaID);
            dl.TSQLType = CommandType.StoredProcedure;
            return dl.ENonQuery("sp_hasta_sil");
        }
    }
    public DataTable ListeDT()
   
    {
        using (DAL dl = new DAL())
        {
            dl.TSQLType = CommandType.StoredProcedure;
            DataTable dt = new DataTable();
            SqlDataAdapter adp = dl.GetAdapter("sp_Hasta_getir");
            adp.Fill(dt); return dt;
        }
    }
    public DataTable HastaListeleDoktoraGore(int DoktorId)

    {
        using (DAL dl = new DAL())
        {
            dl.TSQLType = CommandType.StoredProcedure;
            DataTable dt = new DataTable();
            SqlDataAdapter adp = dl.GetAdapter("sp_Hasta_getir_doktorgore");
            adp.SelectCommand.CommandType = CommandType.StoredProcedure;
            adp.SelectCommand.CommandTimeout = 10000;
            adp.SelectCommand.Parameters.AddWithValue("@DoktorId", DoktorId);
            adp.Fill(dt); return dt;
        }
    }
    public List<HastaEngine> SecilenGetir(HastaEngine value)
    {
        using (DAL dl = new DAL())
        {
            dl.AddParam("@HastaID", value.HastaID);
            dl.TSQLType = CommandType.StoredProcedure;
            HastaEngine Hasta = new HastaEngine();
            List<HastaEngine> gelenHasta = new List<HastaEngine>();
            SqlDataReader rdr = dl.EReader("sp_hasta_secilen");
            if (rdr.HasRows)
            {
                while (rdr.Read())
                {
                    Hasta.HastaID = Convert.ToInt32(rdr["HastaID"]);
                    Hasta.Ad = rdr["Ad"].ToString();
                    Hasta.Soyad = rdr["Soyad"].ToString();
                    Hasta.DogumTarihi = Convert.ToDateTime(rdr["DogumTarihi"]);
                    Hasta.Cinsiyet = rdr["Cinsiyet"].ToString();
                    Hasta.TelefonNo = rdr["TelefonNo"].ToString();
                    Hasta.Adres = rdr["Adres"].ToString();
                    gelenHasta.Add(Hasta);
                }
            }
            if (gelenHasta != null && gelenHasta.Count > 0)
                return gelenHasta;
            else
                return null;
        }
    }
    public List<HastaEngine> HastaGetirList()
    {
        using (DAL dl = new DAL())
        {
            dl.TSQLType = CommandType.StoredProcedure;
            HastaEngine Hasta ;
            List<HastaEngine> gelenHasta = new List<HastaEngine>();
            SqlDataReader rdr = dl.EReader("sp_Hasta_getir");
            if (rdr.HasRows)
            {
                while (rdr.Read())
                {
                    Hasta = new HastaEngine();
                    Hasta.HastaID = Convert.ToInt32(rdr["HastaID"]);
                    Hasta.Ad = rdr["Ad"].ToString();
                    Hasta.Soyad = rdr["Soyad"].ToString();
                    Hasta.DogumTarihi = Convert.ToDateTime(rdr["DogumTarihi"]);
                    Hasta.Cinsiyet = rdr["Cinsiyet"].ToString();
                    Hasta.TelefonNo = rdr["TelefonNo"].ToString();
                    Hasta.Adres = rdr["Adres"].ToString();
                    gelenHasta.Add(Hasta);
                }
            }
            if (gelenHasta != null && gelenHasta.Count > 0)
                return gelenHasta;
            else
                return null;
        }
    }
    public string lastRecordID()
    {
        using (DAL dl = new DAL())
        {
            dl.TSQLType = CommandType.StoredProcedure;
            SqlDataReader rdr = dl.EReader("sp_hasta_getir_son");
            if (rdr.HasRows)
            {
                rdr.Read();
                return rdr["HastaId"].ToString();
            }
            else
            {
                return null;
            }
        }
    }

}


