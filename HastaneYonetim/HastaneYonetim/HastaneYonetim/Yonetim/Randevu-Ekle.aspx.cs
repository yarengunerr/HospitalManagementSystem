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
    public partial class Randevu_Ekle : System.Web.UI.Page
    {
        RandevuApplication randevuapp = new RandevuApplication();
        RaporApplication raporapp = new RaporApplication();
        ResimIslemleri resimIslemleri = new ResimIslemleri();
        HastaApplication hastaapp = new HastaApplication();
        DoktorlarApplication doktorapp = new DoktorlarApplication();
        public string script = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    divDoktor.Visible = false;
                    BolumDoldur();
                    HastaDoldur();
                }
            }
            catch (Exception)
            {
            }
        }
        private void HastaDoldur()
        {
            drpHasta.Items.Clear();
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
        private void BolumDoldur()
        {
            drpBolum.Items.Clear();
            List<DoktorlarEngine> gelenBolumler = doktorapp.UzmanlikGetirList();

            if (gelenBolumler != null && gelenBolumler.Count > 0)
            {
                foreach (DoktorlarEngine item in gelenBolumler)
                {
                    drpBolum.Items.Add(new ListItem(item.UzmanlikAlani, item.UzmanlikAlani));
                }
                drpBolum.Items.Insert(0, new ListItem("Bölüm Seçiniz", "0"));
            }
        }
        private void DoktorDoldur(string Bolum)
        {
            drpDoktor.Items.Clear();
            List<DoktorlarEngine> gelenDoktorlar = doktorapp.UzmanlikGoreDoktorGetirList(Bolum);

            if (gelenDoktorlar != null && gelenDoktorlar.Count > 0)
            {
                foreach (DoktorlarEngine item in gelenDoktorlar)
                {
                    drpDoktor.Items.Add(new ListItem(item.Ad + " " + item.Soyad, item.DoktorId.ToString()));
                }
                drpDoktor.Items.Insert(0, new ListItem("Doktor Seçiniz", "0"));
            }
        }
        protected void btnEkle_Click(object sender, EventArgs e)
        {
            RandevuEngine value = new RandevuEngine();

            value.RandevuTarihi = Convert.ToDateTime(txtRandevuGun.Text + " " + txtRandevuSaat.Text);
            value.DoktorId = Convert.ToInt32(drpDoktor.SelectedValue.ToString());
            int randevuVarmi = randevuapp.RandevuVarmi(value);

            if (randevuVarmi > 0)
            {
                script = "AlertMessage('Doktorun aynı tarihte bir randevusu bulunmaktadır.', 'error');";
            }
            else
            {
                if (drpHasta.SelectedValue != "" && drpHasta.SelectedValue != null && drpBolum.SelectedValue != "" && drpBolum.SelectedValue != null && drpDoktor.SelectedValue != "" && drpDoktor.SelectedValue != null && !string.IsNullOrEmpty(txtRandevuGun.Text) && !string.IsNullOrEmpty(txtRandevuSaat.Text))
                {
                    value.HastaId = Convert.ToInt32(drpHasta.SelectedValue.ToString());
                    value.DoktorId = Convert.ToInt32(drpDoktor.SelectedValue.ToString());
                    value.RandevuTarihi = Convert.ToDateTime(txtRandevuGun.Text+" "+txtRandevuSaat.Text);

                    int sonuc = randevuapp.Ekle(value);
                    if (sonuc > 0)
                    {
                        script = "AlertMessage('Randevu Başarı ile Kayıt Edildi.', 'success');";
                        drpHasta.SelectedIndex = -1;
                        drpDoktor.SelectedIndex = -1;
                        drpBolum.SelectedIndex = -1;
                        txtRandevuGun.Text = "";
                        txtRandevuSaat.Text = "";
                    }
                    else
                    {
                        script = "AlertMessage('Randevu Kayıt Edilemedi.', 'error');";
                    }
                }
                else
                {
                    script = "AlertMessage('Tüm bilgileri eksiksiz doldurunuz.', 'warning');";
                }
            }
        }

        protected void drpBolum_SelectedIndexChanged(object sender, EventArgs e)
        {
            DoktorDoldur(drpBolum.SelectedValue);
            divDoktor.Visible = true;
        }
    }
}
