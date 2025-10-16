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
    public partial class Hasta_Duzenle : System.Web.UI.Page
    {
        HastaApplication Hastaapp = new HastaApplication();
        GirisBilgileriApplication kullaniciapp =new GirisBilgileriApplication();
        public string script = "";
        public string gelenId { get { return Request.QueryString["Id"]; } }
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    BindHasta();
                }
            }
            catch (Exception)
            {
            }
        }


        private void BindHasta()
        {
            try
            {
                HastaEngine value = new HastaEngine();
                value.HastaID = Convert.ToInt32(gelenId);
                List<HastaEngine> gelenHasta = Hastaapp.SecilenGetir(value);
                if (gelenHasta != null && gelenHasta.Count > 0)
                {
                    txtAd.Text = gelenHasta[0].Ad.ToString();
                    txtSoyad.Text = gelenHasta[0].Soyad.ToString();
                    txtDogumTarihi.Text = gelenHasta[0].DogumTarihi.ToString("dd.MM.yyyy");
                    txtCinsiyet.Text = gelenHasta[0].Cinsiyet.ToString();
                    txtAdres.Text = gelenHasta[0].Adres.ToString();
                    txtTelefon.Text = gelenHasta[0].TelefonNo.ToString();
                }
                else
                {
                    Response.Redirect("Hastalar.aspx");
                }
            }
            catch (Exception)
            {
            }
        }

        protected void btnDuzenle_Click(object sender, EventArgs e)
        {
            HastaEngine value = new HastaEngine();
            if (!string.IsNullOrEmpty(txtAd.Text) && !string.IsNullOrEmpty(txtSoyad.Text) && !string.IsNullOrEmpty(txtDogumTarihi.Text) && !string.IsNullOrEmpty(txtCinsiyet.Text))
            {
                value.HastaID = Convert.ToInt32(gelenId);
                value.Ad = txtAd.Text.Trim();
                value.Soyad = txtSoyad.Text.Trim();
                value.DogumTarihi = Convert.ToDateTime(txtDogumTarihi.Text.Trim());
                value.Cinsiyet = txtCinsiyet.Text.Trim();
                value.TelefonNo = txtTelefon.Text.Trim();
                value.Adres = txtAdres.Text.Trim();
                int sonuc = Hastaapp.Duzenle(value);
                if (sonuc > 0)
                {
                    script = "AlertMessage('Hasta Başarı ile Düzenlendi.', 'success');";
                    

                    string kullaniciadi = txtAd.Text.ToLower() + "" + txtSoyad.Text.ToLower();
                    string sifre = "12345";
                    GirisBilgileriEngine kullanici = new GirisBilgileriEngine();
                    List<GirisBilgileriEngine> kullaniciVarmi = kullaniciapp.KullaniciVarmi(kullaniciadi);
                    if(kullaniciVarmi != null && kullaniciVarmi.Count > 0)
                    {
                        kullanici.KullaniciId = kullaniciVarmi[0].KullaniciId;
                        kullanici.KullaniciAdi = kullaniciadi;
                        kullanici.Sifre = sifre;
                        kullanici.KullaniciTipiId = 2;
                        kullanici.HastaDoktorId = Convert.ToInt32(gelenId); 
                        int kullanicisonuc = kullaniciapp.Duzenle(kullanici);
                        if (kullanicisonuc > 0)
                        {
                            script = "AlertMessage('Hasta Kullanıcı Bilgileri Başarı ile Düzenlendi.', 'success');";
                        }
                        else
                        {
                            script = "AlertMessage('Hasta Kullanıcı Bilgileri Düzenlenemedi.', 'error');";
                        }
                    }
                    else
                    {
                        kullanici.KullaniciAdi = kullaniciadi;
                        kullanici.Sifre = sifre;
                        kullanici.KullaniciTipiId = 2;
                        int kullanicisonuc = kullaniciapp.Ekle(kullanici);           
                        if (kullanicisonuc > 0)
                        {
                            script = "AlertMessage('Hasta Kullanıcı Bilgileri Kayıt Edildi.', 'success');";
                        }
                        else
                        {
                            script = "AlertMessage('Hasta Kullanıcı Bilgileri Kayıt Edilemedi.', 'error');";
                        }
                    }
                    BindHasta();
                }
                else
                {
                    script = "AlertMessage('Hasta Düzenlenemedi.', 'error');";
                }
            }
            else
            {
                script = "AlertMessage('Ad , soyad , cinsiyet ve doğum tarihi bilgilerini eksiksiz doldurunuz.', 'warning');";
            }
        }
    }
}    

