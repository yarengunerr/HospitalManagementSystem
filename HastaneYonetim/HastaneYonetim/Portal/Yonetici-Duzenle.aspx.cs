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

namespace OzenPres.Portal
{
    public partial class Yonetici_Duzenle : System.Web.UI.Page
    {
        TFCrypto crypto = new TFCrypto();
        YoneticiApplication yoneticiapp = new YoneticiApplication();
        public string script = "";
        public string gelenId { get { return Request.QueryString["Id"]; } }
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!Page.IsPostBack)
                {
                    if (gelenId != null)
                    {
                        BindUyeler();
                    }
                    else
                        Response.Redirect("Yoneticiler.aspx");
                }
            }
            catch (Exception)
            {
                
            }
        }

        private void BindUyeler()
        {
            try
            {
                YoneticiEngine value = new YoneticiEngine();
                value.YoneticiID = Convert.ToInt32(gelenId);
                List<YoneticiEngine> gelenYonetici = yoneticiapp.SecileniGetirList(value);
                if (gelenYonetici != null && gelenYonetici.Count > 0)
                {
                    lblPassword.Text = gelenYonetici[0].Sifre;
                    TFCrypto crypto = new TFCrypto();
                    String decPass = crypto.Decrypt(gelenYonetici[0].Sifre);
                    txtPassword2.Text = decPass;
                    txtUsername.Text = gelenYonetici[0].KullaniciAdi;
                    txtName.Text = gelenYonetici[0].Ad;
                    txtSurname.Text = gelenYonetici[0].Soyad;
                }
                else
                    Response.Redirect("Yoneticiler.aspx");
            }
            catch (Exception)
            {
               
            }
        }

        protected void btnDuzenle_Click(object sender, EventArgs e)
        {
            try
            {
                YoneticiEngine value = new YoneticiEngine();
                string gecerliSifre = lblPassword.Text;
                TFCrypto crypto = new TFCrypto();
                String encPass = crypto.Encrypt(txtPassword2.Text);
                if (txtPassword2.Text != string.Empty)
                {
                    gecerliSifre = encPass;
                }
                else
                    gecerliSifre = lblPassword.Text;
                value.YoneticiID = Convert.ToInt32(gelenId);
                value.KullaniciAdi = txtUsername.Text.Trim();
                value.Ad = txtName.Text.Trim();
                value.Soyad = txtSurname.Text.Trim();
                value.Sifre = gecerliSifre;
                int result = yoneticiapp.Duzenle(value);
                if (result > 0)
                {
                    script = "AlertMessage('Yönetici Başarı ile Düzenlendi.', 'success');";
                }
                else
                    script = "AlertMessage('Yönetici Düzenlenemedi.', 'error');";
            }
            catch (Exception)
            {
                script = "AlertMessage('Yönetici Düzenlenemedi.', 'error');";
            }
        }
    }
}