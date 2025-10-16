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
    public partial class Hasta_Ekle : System.Web.UI.Page
    {
        HastaApplication Hastaapp = new HastaApplication();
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

            HastaEngine value = new HastaEngine();
            // txtAd.Text!="" && txtAd.Text != null == !string.IsNullOrEmpty(txtAd.Text)
            if (!string.IsNullOrEmpty(txtAd.Text) && !string.IsNullOrEmpty(txtSoyad.Text) && !string.IsNullOrEmpty(txtDogumTarihi.Text) && !string.IsNullOrEmpty(txtCinsiyet.Text))
            {
                value.Ad = txtAd.Text.Trim();
                value.Soyad = txtSoyad.Text.Trim();
                value.DogumTarihi = Convert.ToDateTime(txtDogumTarihi.Text.Trim());
                value.Cinsiyet = txtCinsiyet.Text.Trim();
                value.TelefonNo = txtTelefon.Text.Trim();
                value.Adres = txtAdres.Text.Trim();
                int sonuc = Hastaapp.Ekle(value);
                if (sonuc > 0)
                {
                    script = "AlertMessage('Hasta Başarı ile Kayıt Edildi.', 'success');";


                    string hastsid = Hastaapp.lastRecordID();

                    string kullaniciadi = txtAd.Text.ToLower() + "" + txtSoyad.Text.ToLower();
                    string sifre = "12345";


                    GirisBilgileriEngine kullanici = new GirisBilgileriEngine();

                    kullanici.KullaniciAdi = kullaniciadi;
                    kullanici.Sifre = sifre;
                    kullanici.KullaniciTipiId = 2;
                    kullanici.HastaDoktorId = Convert.ToInt32(hastsid);
                    int kullanicisonuc = kullaniciapp.Ekle(kullanici);
                    if (kullanicisonuc > 0)
                    {
                        script = "AlertMessage('Hasta Kullanıcı Bilgileri Kayıt Edildi.', 'success');";
                    }
                    else
                    {
                        script = "AlertMessage('Hasta Kullanıcı Bilgileri Kayıt Edilemedi.', 'error');";
                    }

                    txtAd.Text = "";
                    txtSoyad.Text = "";
                    txtDogumTarihi.Text = "";
                    txtCinsiyet.Text = "";
                    txtTelefon.Text = "";
                    txtAdres.Text = "";
                    
                }
                else
                {
                    script = "AlertMessage('Hasta Kayıt Edilemedi.', 'error');";
                }
            }
            else
            {
                script = "AlertMessage('Ad , soyad , cinsiyet ve doğum tarihi bilgilerini eksiksiz doldurunuz.', 'warning');";
            }
        }
    }
}
