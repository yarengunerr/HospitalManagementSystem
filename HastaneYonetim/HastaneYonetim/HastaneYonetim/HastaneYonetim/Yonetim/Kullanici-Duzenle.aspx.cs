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
    public partial class Kullanici_Duzenle : System.Web.UI.Page
    {
        GirisBilgileriApplication  kullaniciapp = new GirisBilgileriApplication();
        public string script = "";
        public string gelenId { get { return Request.QueryString["Id"]; } }
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    Bindkullanici();
                }
            }
            catch (Exception)
            {
            }
        }


        private void Bindkullanici()
        {
            try
            {
                GirisBilgileriEngine  value = new GirisBilgileriEngine ();
                value.KullaniciId = Convert.ToInt32(gelenId);
                List<GirisBilgileriEngine > gelenkullanici = kullaniciapp.SecilenGetir(value);
                if (gelenkullanici != null && gelenkullanici.Count > 0)
                {
                    txtKullaniciAdı.Text = gelenkullanici[0].KullaniciAdi.ToString();
                    txtSifre.Text = gelenkullanici[0].Sifre.ToString();
                }
                else
                {
                    Response.Redirect("Kullanicilar.aspx");
                }
            }
            catch (Exception)
            {
            }
        }

        protected void btnDuzenle_Click(object sender, EventArgs e)
        {
            GirisBilgileriEngine  value = new GirisBilgileriEngine ();
            if (!string.IsNullOrEmpty(txtKullaniciAdı.Text) && !string.IsNullOrEmpty(txtSifre.Text))
            {
                value.KullaniciId = Convert.ToInt32(gelenId);
                value.KullaniciAdi = txtKullaniciAdı.Text.Trim();
                value.Sifre = txtSifre.Text.Trim();
                int sonuc = kullaniciapp.Duzenle(value);
                if (sonuc > 0)
                {
                    script = "AlertMessage('Kullanıcı Başarı ile Düzenlendi.', 'success');";
                    Bindkullanici();
                }
                else
                {
                    script = "AlertMessage('Kullanıcı Düzenlenemedi.', 'error');";
                }
            }
            else
            {
                script = "AlertMessage('Kullanıcı Adı ve şifre bilgilerini eksiksiz doldurunuz.', 'warning');";
            }
        }
    }
}