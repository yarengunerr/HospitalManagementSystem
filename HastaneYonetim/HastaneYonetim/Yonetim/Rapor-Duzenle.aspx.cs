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
    public partial class Rapor_Duzenle : System.Web.UI.Page
    {
        HastaApplication hastaapp = new HastaApplication();
        RaporApplication raporapp = new RaporApplication();
        ResimIslemleri resimIslemleri = new ResimIslemleri();
        public string script = "";
        public string gelenId { get { return Request.QueryString["Id"]; } }
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    HastaDoldur();
                    BindRapor();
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
        private void BindRapor()
        {
            try
            {
                TibbiRaporlarEngine value = new TibbiRaporlarEngine();
                value.RaporId = Convert.ToInt32(gelenId);
                List<TibbiRaporlarEngine> gelenRapor = raporapp.SecilenGetir(value);
                if (gelenRapor != null && gelenRapor.Count > 0)
                {
                    drpHasta.SelectedValue = gelenRapor[0].HastaId.ToString();
                    lblResim.Text = gelenRapor[0].RaporIcerigi;
                    ltrlResim.Text = "<a href=\"/Upload/Rapor/Buyuk/" + gelenRapor[0].RaporIcerigi + "\" data-toggle=\"lightbox\" data-gallery=\"gallery\" class=\"lightBoxImg\"><img src=\"/Upload/Rapor/Kucuk/" + gelenRapor[0].RaporIcerigi + "\" class=\"img-fluid rounded\" alt=\"Ürün\" /></a>";

                }
                else
                {
                    Response.Redirect("TibbiRaporlar.aspx");
                }
            }
            catch (Exception) { }
        }


        protected void btnDuzenle_Click(object sender, EventArgs e)
        {
            TibbiRaporlarEngine value = new TibbiRaporlarEngine();
            if (drpHasta.SelectedValue != "" && drpHasta.SelectedValue != null)
            {
                string rapor = lblResim.Text;
                if (uplResim.HasFile)
                {
                    if (resimIslemleri.ResimUzatiKontrolFile(uplResim))
                    {
                        rapor = resimIslemleri.resimyukleFile(uplResim, "~/Upload/Rapor/Buyuk/", "~/Upload/Rapor/Kucuk/", 1200, 400, 400);
                    }
                }
                value.HastaId = Convert.ToInt32(drpHasta.SelectedValue.ToString());
                value.RaporIcerigi = rapor;
                value.RaporId = Convert.ToInt32(gelenId);
                int sonuc = raporapp.Duzenle(value);
                if (sonuc > 0)
                {
                    script = "AlertMessage('Rapor Başarı ile Düzenlendi.', 'success');";
                    
                    BindRapor();
                }
                else
                {
                    script = "AlertMessage('Rapor Düzenlenemedi.', 'error');";
                }
            }
        }
    }
}
