using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using Application;
using Engine;
using Extra;

namespace HastaneYonetim.Yonetim
{
    public partial class Rapor_Ekle : System.Web.UI.Page
    {
        HastaApplication hastaapp = new HastaApplication();
        RaporApplication raporapp = new RaporApplication();
        ResimIslemleri resimIslemleri = new ResimIslemleri();
        public string script = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    HastaDoldur();
                }
            }
            catch (Exception)
            {
            }
        }
        private void HastaDoldur()
        {
            List<HastaEngine> gelenHastalar = hastaapp.HastaGetirList();

            if (gelenHastalar != null && gelenHastalar.Count > 0)
            {
                foreach (HastaEngine item in gelenHastalar)
                {
                    drpHasta.Items.Add(new ListItem(item.Ad + " " + item.Soyad, item.HastaID.ToString()));
                }
                drpHasta.Items.Insert(0, new ListItem("Hasta Seçiniz", "0"));
            }
        }
        protected void btnEkle_Click(object sender, EventArgs e)
        {

            TibbiRaporlarEngine value = new TibbiRaporlarEngine();
            if (drpHasta.SelectedValue != "" && drpHasta.SelectedValue != null && uplResim.HasFile)
            {
                string rapor = "";
                if (uplResim.HasFile)
                {
                    if (resimIslemleri.ResimUzatiKontrolFile(uplResim))
                    {
                        rapor = resimIslemleri.resimyukleFile(uplResim, "~/Upload/Rapor/Buyuk/", "~/Upload/Rapor/Kucuk/", 1200, 400, 400);
                    }
                }
                value.HastaId = Convert.ToInt32(drpHasta.SelectedValue.ToString());
                value.RaporIcerigi = rapor;
                int sonuc = raporapp.Ekle(value);
                if (sonuc > 0)
                {
                    script = "AlertMessage('Rapor Başarı ile Kayıt Edildi.', 'success');";
                    drpHasta.SelectedIndex = -1;
                }
                else
                {
                    script = "AlertMessage('Rapor Kayıt Edilemedi.', 'error');";
                }
            }
            else
            {
                script = "AlertMessage('Hasta seçin ve rapor yükleyin.', 'warning');";
            }
        }
    }
}
