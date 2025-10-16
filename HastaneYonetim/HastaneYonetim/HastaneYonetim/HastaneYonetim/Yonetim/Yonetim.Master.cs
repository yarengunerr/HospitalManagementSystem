using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.Security;
using System.Web.UI.WebControls;
using Application;
using Engine;

namespace HastaneYonetim.Yonetim
{
    public partial class Yonetim : System.Web.UI.MasterPage
    {
        YoneticiApplication yoneticiapp = new YoneticiApplication();
        public string script = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                RolKontrol();
                GetirUrl();
            }
        }

        private void RolKontrol()
        {
            int Sayac = 0;
            if (Sayac < 1)
            {
                var authCookie = HttpContext.Current.Request.Cookies["login"];
                int ID = yoneticiapp.UyeEmailGoreIDGetir(Page.User.Identity.Name);
                if (ID > 0)
                {
                    if (Page.User.Identity.IsAuthenticated)
                    {
                        FormsIdentity id = (FormsIdentity)Page.User.Identity;
                        FormsAuthenticationTicket ticket = id.Ticket;
                        string kullaniciadi = Page.User.Identity.Name;
                        if (ticket.UserData == "Yonetici")
                        {
                            FormsAuthentication.SignOut();
                            FormsAuthenticationTicket bilet = new FormsAuthenticationTicket(1, kullaniciadi, DateTime.Now, DateTime.Now.AddDays(30), true, "Yonetici", FormsAuthentication.FormsCookiePath);
                            string KartiSifrele = FormsAuthentication.Encrypt(bilet);

                            HttpCookie co = new HttpCookie(FormsAuthentication.FormsCookieName, KartiSifrele);

                            HttpContext.Current.Response.Cookies.Add(co);
                        }
                        else
                        {
                            Sayac++;
                            Response.Redirect("~/Yonetim/login.aspx");
                        }
                    }
                }
                else if (authCookie != null && !string.IsNullOrEmpty(authCookie.Value))
                {
                    HttpCookie logincerez = Request.Cookies["login"];
                    YoneticiEngine value = new YoneticiEngine();
                    value.KullaniciAdi = logincerez.Values["kullanici"];
                    value.Sifre = logincerez.Values["sifre"];
                    int Sonuc = yoneticiapp.GirisYap(value);
                    ID = yoneticiapp.UyeEmailGoreIDGetir(value.KullaniciAdi);
                    if (Sonuc > 0)
                    {
                        DateTime bitisdate;
                        bitisdate = DateTime.Now.AddYears(1);
                        FormsAuthenticationTicket bilet;

                        bilet = new FormsAuthenticationTicket(1, value.KullaniciAdi, DateTime.Now, bitisdate, true, "Yonetici", FormsAuthentication.FormsCookiePath);

                        string KartiSifrele2 = FormsAuthentication.Encrypt(bilet);

                        HttpCookie coh = new HttpCookie(FormsAuthentication.FormsCookieName, KartiSifrele2);
                        coh.Expires.AddYears(1);
                        HttpContext.Current.Response.Cookies.Add(coh);

                        if (bilet.UserData != "Yonetici")
                        {
                            Sayac++;
                            Response.Redirect("~/Yonetim/login.aspx");
                        }
                    }
                    else
                    {
                        Sayac++;
                        Response.Redirect("~/Yonetim/login.aspx");
                    }
                }
                else
                {
                    Sayac++;
                    Response.Redirect("~/Yonetim/login.aspx");
                }

                YoneticiEngine deger = new YoneticiEngine();
                deger.YoneticiID = ID;
                List<YoneticiEngine> gelenUye = yoneticiapp.SecileniGetirList(deger);
                if (gelenUye != null && gelenUye.Count > 0)
                {
                    lblName.Text = gelenUye[0].Ad + " " + gelenUye[0].Soyad;
                    ltrlUserLink.Text = string.Format("<a class=\"d-block\" href=\"/Yonetim/Yonetici-Duzenle.aspx?Id={0}\">", gelenUye[0].YoneticiID);
                }
            }
        }

        private void GetirUrl()
        {
            string sayfa = Request.Url.AbsolutePath;
            sayfa = sayfa.Replace("/Yonetim/", "");
            sayfa = sayfa.Replace("/yonetim/", "");
            sayfa = sayfa.ToLower();
            string linkim = Request.RawUrl;
            string gerilink = "";
            if (sayfa.Contains("default.aspx") == false)
            {
                ltrlLink.Text = "<li class=\"breadcrumb-item\"><a href=\"Default.aspx\">Anasayfa</a></li>";
                sayfa = sayfa.Replace("-", " ");
                sayfa = sayfa.Replace(".aspx", "");
                if (sayfa.Contains("Duzenle") || sayfa.Contains("duzenle"))
                {
                    if (Request.UrlReferrer != null)
                    {
                        gerilink = Request.UrlReferrer.AbsolutePath;
                        gerilink = gerilink.Replace("/Yonetim/", "");
                        gerilink = gerilink.Replace("/yonetim/", "");

                        ltrlLink.Text += "<li class=\"breadcrumb-item\"><a href=\"" + gerilink + "\">" + gerilink.Replace(".aspx", "").Replace("-", " ") + "</a></li>";
                    }
                }
                ltrlLink.Text += "<li class=\"breadcrumb-item\"><a href=\"" + linkim + "\">" + sayfa + "</a></li>";
            }
        }
    }
}