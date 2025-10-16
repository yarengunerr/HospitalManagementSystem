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
    public partial class Yonetici_Ekle : System.Web.UI.Page
    {
        TFCrypto crypto = new TFCrypto();
        YoneticiApplication yoneticiapp = new YoneticiApplication();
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
            try
            {
                YoneticiEngine value = new YoneticiEngine();

                value.KullaniciAdi = txtUsername.Text.Trim();
                int UyeVarmi = yoneticiapp.UyeVarmi(value);
                if (UyeVarmi < 1)
                {
                    String encPass = crypto.Encrypt(txtPassword.Text);
                    YoneticiEngine yonetici = new YoneticiEngine();
                    yonetici.KullaniciAdi = txtUsername.Text.Trim();
                    yonetici.Ad = txtName.Text;
                    yonetici.Soyad = txtSurname.Text;
                    yonetici.Sifre = encPass;
                    yonetici.KayitTarihi = DateTime.Now;
                    int result = yoneticiapp.Ekle(yonetici);
                    if (result > 0)
                    {
                        script = "AlertMessage('Yönetici Başarı ile Eklendi.', 'success');";
                        txtName.Text = string.Empty; txtSurname.Text = string.Empty;
                        txtUsername.Text = string.Empty; txtPassword.Text = string.Empty;
                    }
                    else
                    {
                        script = "AlertMessage('Yönetici Eklenemedi.', 'error');";
                    }
                }
                else
                {
                    script = "AlertMessage('Kullanıcı adı başka bir kullanıcı tarafından kullanılmaktadır.', 'warning');";
                }
            }
            catch (Exception)
            {
                script = "AlertMessage('Yönetici Kayıt Edilemedi.', 'error');";
            }
        }
    }
}