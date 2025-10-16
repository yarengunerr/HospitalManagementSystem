using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.Security;
using System.Web.UI.WebControls;
using Application;
using Engine;

namespace HastaneYonetim.Portal
{
    public partial class Portal : System.Web.UI.MasterPage
    {
        GirisBilgileriApplication kullaniciapp = new GirisBilgileriApplication();
        public string script = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                randevular.Visible = false;
                hastalar.Visible = false;
                raporlar.Visible = false;
                doktorlar.Visible = false;
                yoneticiler.Visible = false;

                RolKontrol();
                GetirUrl();
            }
        }
        private void RolKontrol()
        {
            int Sayac = 0;
            if (Sayac < 1)
            {
                var authCookie = HttpContext.Current.Request.Cookies["kullanicilogin"];
                int ID = kullaniciapp.UyeEmailGoreIDGetir(Page.User.Identity.Name);
                if (ID > 0)
                {
                    if (Page.User.Identity.IsAuthenticated)
                    {
                        FormsIdentity id = (FormsIdentity)Page.User.Identity;
                        FormsAuthenticationTicket ticket = id.Ticket;
                        string kullaniciadi = Page.User.Identity.Name;
                        if (ticket.UserData == "Kullanici")
                        {
                            FormsAuthentication.SignOut();
                            FormsAuthenticationTicket bilet = new FormsAuthenticationTicket(1, kullaniciadi, DateTime.Now, DateTime.Now.AddDays(30), true, "Kullanici", FormsAuthentication.FormsCookiePath);
                            string KartiSifrele = FormsAuthentication.Encrypt(bilet);

                            HttpCookie co = new HttpCookie(FormsAuthentication.FormsCookieName, KartiSifrele);

                            HttpContext.Current.Response.Cookies.Add(co);
                        }
                        else
                        {
                            Sayac++;
                            Response.Redirect("~/Portal/login.aspx");
                        }
                    }
                }
                else if (authCookie != null && !string.IsNullOrEmpty(authCookie.Value))
                {
                    HttpCookie logincerez = Request.Cookies["kullanicilogin"];
                    GirisBilgileriEngine value = new GirisBilgileriEngine();
                    value.KullaniciAdi = logincerez.Values["portalkullanici"];
                    value.Sifre = logincerez.Values["portalsifre"];
                    int Sonuc = kullaniciapp.GirisYap(value);
                    ID = kullaniciapp.UyeEmailGoreIDGetir(value.KullaniciAdi);
                    if (Sonuc > 0)
                    {
                        DateTime bitisdate;
                        bitisdate = DateTime.Now.AddYears(1);
                        FormsAuthenticationTicket bilet;

                        bilet = new FormsAuthenticationTicket(1, value.KullaniciAdi, DateTime.Now, bitisdate, true, "Kullanici", FormsAuthentication.FormsCookiePath);

                        string KartiSifrele2 = FormsAuthentication.Encrypt(bilet);

                        HttpCookie coh = new HttpCookie(FormsAuthentication.FormsCookieName, KartiSifrele2);
                        coh.Expires.AddYears(1);
                        HttpContext.Current.Response.Cookies.Add(coh);

                        if (bilet.UserData != "Kullanici")
                        {
                            Sayac++;
                            Response.Redirect("~/Portal/login.aspx");
                        }
                    }
                    else
                    {
                        Sayac++;
                        Response.Redirect("~/Portal/login.aspx");
                    }
                }
                else
                {
                    Sayac++;
                    Response.Redirect("~/Portal/login.aspx");
                }

                GirisBilgileriEngine deger = new GirisBilgileriEngine();
                deger.KullaniciId = ID;
                List<GirisBilgileriEngine> gelenUye = kullaniciapp.SecileniGetirList(deger);
                if (gelenUye != null && gelenUye.Count > 0)
                {
                   
                    ltrlUserLink.Text = string.Format("<a class=\"d-block\" href=\"/Portal/Kullanici-Duzenle.aspx?Id={0}\">", gelenUye[0].KullaniciId);

                    if (gelenUye[0].KullaniciTipiId == 2)
                    {
                        randevular.Visible = true;
                        raporlar.Visible = true;
                        lblName.Text = "Sayın " + gelenUye[0].KullaniciAdi;
                    }
                    else if(gelenUye[0].KullaniciTipiId == 1) 
                    {
                        randevular.Visible = true;
                        hastalar.Visible = true;
                        raporlar.Visible = true;
                        lblName.Text = "Sayın Dr. " + gelenUye[0].KullaniciAdi;
                    }
                    else
                    {
                        Response.Redirect("~/Portal/login.aspx");
                    }
                }
            }
        }

        private void GetirUrl()
        {
            string sayfa = Request.Url.AbsolutePath;
            sayfa = sayfa.Replace("/Portal/", "");
            sayfa = sayfa.Replace("/Portal/", "");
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
                        gerilink = gerilink.Replace("/Portal/", "");
                        gerilink = gerilink.Replace("/Portal/", "");

                        ltrlLink.Text += "<li class=\"breadcrumb-item\"><a href=\"" + gerilink + "\">" + gerilink.Replace(".aspx", "").Replace("-", " ") + "</a></li>";
                    }
                }
                ltrlLink.Text += "<li class=\"breadcrumb-item\"><a href=\"" + linkim + "\">" + sayfa + "</a></li>";
            }
        }
    }
}