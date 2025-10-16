using System;
using System.Collections.Generic;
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
    public partial class Randevu_Duzenle : System.Web.UI.Page
    {
        RandevuApplication Randevuapp = new RandevuApplication();
        HastaApplication hastaapp = new HastaApplication();
        DoktorlarApplication doktorapp = new DoktorlarApplication();
        RandevuApplication randevuapp = new RandevuApplication();
        public string script = "";
        public string gelenId { get { return Request.QueryString["Id"]; } }
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    BolumDoldur();
                    HastaDoldur();
                    BindRandevu();
                }
            }
            catch (Exception)
            {
            }
        }


        private void BindRandevu()
        {
            try
            {
                RandevuEngine value = new RandevuEngine();
                value.RandevuID = Convert.ToInt32(gelenId);
                List<RandevuEngine> gelenRandevu = Randevuapp.SecilenGetir(value);
                if (gelenRandevu != null && gelenRandevu.Count > 0)
                {
                    txtRandevuGun.Text = gelenRandevu[0].RandevuTarihi.ToString("dd-MM-yyyy");

                    drpHasta.SelectedValue = gelenRandevu[0].HastaId.ToString();
                    drpBolum.SelectedValue = gelenRandevu[0].UzmanlikAlani.ToString();

                    DoktorDoldur(drpBolum.SelectedValue);

                    drpDoktor.SelectedValue = gelenRandevu[0].DoktorId.ToString();
                }
                else
                {
                    Response.Redirect("Randevular.aspx");
                }
            }
            catch (Exception ex)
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

        protected void btnDuzenle_Click(object sender, EventArgs e)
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


                    value.RandevuID = Convert.ToInt32(gelenId);
                    value.RandevuTarihi = Convert.ToDateTime(txtRandevuGun.Text + " " + txtRandevuSaat.Text);
                    value.HastaId = Convert.ToInt32(drpHasta.SelectedValue);
                    value.DoktorId = Convert.ToInt32(drpDoktor.SelectedValue);
                    int sonuc = Randevuapp.Duzenle(value);
                    if (sonuc > 0)
                    {
                        script = "AlertMessage('Randevu Başarı ile Düzenlendi.', 'success');";
                        BindRandevu();
                    }
                    else
                    {
                        script = "AlertMessage('Randevu Düzenlenemedi.', 'error');";
                    }
                }
                else
                {
                    script = "AlertMessage('Randevu Tarihi ve Randevu Saati Bilgilerini Eksiksiz Doldurunuz.', 'warning');";
                }
            }

        }
    }
}