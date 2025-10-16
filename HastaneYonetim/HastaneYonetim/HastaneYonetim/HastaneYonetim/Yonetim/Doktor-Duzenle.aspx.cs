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
    public partial class Doktor_Duzenle : System.Web.UI.Page
    {
        DoktorlarApplication Doktorapp = new DoktorlarApplication();
        GirisBilgileriApplication kullaniciapp = new GirisBilgileriApplication();
        public string script = "";
        public string gelenId { get { return Request.QueryString["Id"]; } }
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    BindDoktor();
                }
            }
            catch (Exception)
            {
            }
        }


        private void BindDoktor()
        {
            try
            {
                DoktorlarEngine value = new DoktorlarEngine();
                value.DoktorId = Convert.ToInt32(gelenId);
                List<DoktorlarEngine> gelenDoktor = Doktorapp.SecilenGetir(value);
                if (gelenDoktor != null && gelenDoktor.Count > 0)
                {
                    txtDoktorAd.Text = gelenDoktor[0].Ad.ToString();
                    txtDoktorSoyad.Text = gelenDoktor[0].Soyad.ToString();
                    txtUzmanlik.Text = gelenDoktor[0].UzmanlikAlani.ToString();
                    txtHastane.Text = gelenDoktor[0].CalistigiHastane.ToString();
                }
                else
                {
                    Response.Redirect("Doktorlar.aspx");
                }
            }
            catch (Exception)
            {
            }
        }

        protected void btnDuzenle_Click(object sender, EventArgs e)
        {
            DoktorlarEngine value = new DoktorlarEngine();
            if (!string.IsNullOrEmpty(txtDoktorAd.Text) && !string.IsNullOrEmpty(txtDoktorSoyad.Text) && !string.IsNullOrEmpty(txtUzmanlik.Text) && !string.IsNullOrEmpty(txtHastane.Text))
            {
                value.DoktorId = Convert.ToInt32(gelenId);
                value.Ad = txtDoktorAd.Text.Trim();
                value.Soyad = txtDoktorSoyad.Text.Trim();
                value.UzmanlikAlani = txtUzmanlik.Text.Trim();
                value.CalistigiHastane = txtHastane.Text.Trim();
                int sonuc = Doktorapp.Duzenle(value);
                if (sonuc > 0)
                {
                    script = "AlertMessage('Doktor Başarı ile Düzenlendi.', 'success');";
                    BindDoktor();

                    string kullaniciadi = txtDoktorAd.Text.ToLower() + "" + txtDoktorSoyad.Text.ToLower();
                    string sifre = "12345";
                    GirisBilgileriEngine kullanici = new GirisBilgileriEngine();
                    List<GirisBilgileriEngine> kullaniciVarmi = kullaniciapp.KullaniciVarmi(kullaniciadi);
                    if (kullaniciVarmi != null && kullaniciVarmi.Count > 0)
                    {
                        kullanici.KullaniciId = kullaniciVarmi[0].KullaniciId;
                        kullanici.KullaniciAdi = kullaniciadi;
                        kullanici.Sifre = sifre;
                        kullanici.KullaniciTipiId = 1;
                        kullanici.HastaDoktorId = Convert.ToInt32(gelenId);
                        int kullanicisonuc = kullaniciapp.Duzenle(kullanici);
                        if (kullanicisonuc > 0)
                        {
                            script = "AlertMessage('Doktor Kullanıcı Bilgileri Başarı ile Düzenlendi.', 'success');";
                        }
                        else
                        {
                            script = "AlertMessage('Doktor Kullanıcı Bilgileri Düzenlenemedi.', 'error');";
                        }
                    }
                    else
                    {
                        kullanici.KullaniciAdi = kullaniciadi;
                        kullanici.Sifre = sifre;
                        kullanici.KullaniciTipiId = 1;
                        int kullanicisonuc = kullaniciapp.Ekle(kullanici);
                        if (kullanicisonuc > 0)
                        {
                            script = "AlertMessage('Doktor Kullanıcı Bilgileri Kayıt Edildi.', 'success');";
                        }
                        else
                        {
                            script = "AlertMessage('Doktor Kullanıcı Bilgileri Kayıt Edilemedi.', 'error');";
                        }
                    }
                    BindDoktor();
                }
                else
                {
                    script = "AlertMessage('Doktor Düzenlenemedi.', 'error');";
                }
            }
            else
            {
                script = "AlertMessage('Ad , soyad , uzmanlık ve hastane bilgilerini eksiksiz doldurunuz.', 'warning');";
            }
        }
    }
}