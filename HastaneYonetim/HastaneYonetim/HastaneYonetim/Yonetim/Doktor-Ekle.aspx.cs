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
    public partial class Doktor_Ekle : System.Web.UI.Page
    {
        DoktorlarApplication doktorapp = new DoktorlarApplication();
        GirisBilgileriApplication kullaniciapp = new GirisBilgileriApplication();
        public string script = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                }
            }
            catch (Exception)
            {
            }
        }

        protected void btnEkle_Click(object sender, EventArgs e)
        {

            DoktorlarEngine value = new DoktorlarEngine();
            // txtAd.Text!="" && txtAd.Text != null == !string.IsNullOrEmpty(txtAd.Text)
            if (!string.IsNullOrEmpty(txtDoktorAd.Text) && !string.IsNullOrEmpty(txtDoktorSoyad.Text) && !string.IsNullOrEmpty(txtUzmanlik.Text) && !string.IsNullOrEmpty(txtHastane.Text))
            {
                value.Ad = txtDoktorAd.Text.Trim();
                value.Soyad = txtDoktorSoyad.Text.Trim();
                value.CalistigiHastane = txtHastane.Text.Trim();
                value.UzmanlikAlani = txtUzmanlik.Text.Trim();
                int sonuc = doktorapp.Ekle(value);
                if (sonuc > 0)
                {
                    script = "AlertMessage('Doktor Başarı ile Kayıt Edildi.', 'success');";

                    string doktorid = doktorapp.lastRecordID();

                    string kullaniciadi = txtDoktorAd.Text.ToLower() + "" + txtDoktorSoyad.Text.ToLower();
                    string sifre = "12345";


                    GirisBilgileriEngine kullanici = new GirisBilgileriEngine();

                    kullanici.KullaniciAdi=kullaniciadi;
                    kullanici.Sifre=sifre;
                    kullanici.KullaniciTipiId = 1;
                    kullanici.HastaDoktorId = Convert.ToInt32(doktorid);
                    int kullanicisonuc = kullaniciapp.Ekle(kullanici);
                    if (kullanicisonuc > 0)
                    {
                        script = "AlertMessage('Doktor Kullanıcı Bilgileri Kayıt Edildi.', 'success');";
                    }
                    else
                    {
                        script = "AlertMessage('Doktor Kullanıcı Bilgileri Kayıt Edilemedi.', 'error');";
                    }

                    txtDoktorAd.Text = "";
                    txtDoktorSoyad.Text = "";
                    txtUzmanlik.Text = "";
                    txtHastane.Text = "";
                }
                else
                {
                    script = "AlertMessage('Doktor Kayıt Edilemedi.', 'error');";
                }
            }
            else
            {
                script = "AlertMessage('Ad , soyad , cinsiyet ve doğum tarihi bilgilerini eksiksiz doldurunuz.', 'warning');";
            }
        }
    }
}
