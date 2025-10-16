using System;
using System.Web;
using System.Web.UI;
using System.Web.Security;
using Application;
using Engine;
using Extra;


namespace OzenPres.Yonetim
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnGiris_Click(object sender, EventArgs e)
        {
            if (username.Text == string.Empty || password.Text == string.Empty)
            {
                lblSonuc.Text = "Lütfen kullanıcı adı ve şifre giriniz";
            }
            else
            {
                YoneticiEngine value = new YoneticiEngine();
                YoneticiApplication yoneticiapp = new YoneticiApplication();

                TFCrypto crypto = new TFCrypto();
                String encPass = crypto.Encrypt(password.Text);
                value.KullaniciAdi = username.Text;
                value.Sifre = encPass;

                int Sonuc = yoneticiapp.GirisYap(value);
                if (Sonuc > 0)
                {
                    FormsAuthenticationTicket bilet;
                    bilet = new FormsAuthenticationTicket(1, value.KullaniciAdi, DateTime.Now, DateTime.Now.AddDays(30), true, "Yonetici", FormsAuthentication.FormsCookiePath);
                    string KartiSifrele = FormsAuthentication.Encrypt(bilet);

                    HttpCookie co = new HttpCookie(FormsAuthentication.FormsCookieName, KartiSifrele);
                    HttpContext.Current.Response.Cookies.Add(co);

                    HttpCookie cerez = new HttpCookie("login");
                    cerez.Values.Add("kullanici", value.KullaniciAdi);
                    cerez.Values.Add("sifre", encPass);
                    cerez.Expires = DateTime.Now.AddYears(1);
                    HttpContext.Current.Response.Cookies.Add(cerez);

                    int ID = yoneticiapp.UyeEmailGoreIDGetir(Page.User.Identity.Name);

                    if (!string.IsNullOrEmpty(HttpContext.Current.Request.QueryString["ReturnUrl"]))
                    {
                        HttpContext.Current.Response.Redirect(HttpContext.Current.Request.QueryString["returnUrl"]);
                    }
                    else
                        HttpContext.Current.Response.Redirect("Default.aspx");
                }
                else
                    lblSonuc.Text = "Hatalı kullanıcı adı veya parola.";
            }
        }
    }
}