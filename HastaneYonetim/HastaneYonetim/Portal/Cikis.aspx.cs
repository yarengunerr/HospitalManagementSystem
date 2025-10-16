using System;
using System.Web;
using System.Web.UI;
using System.Web.Security;


namespace HastaneYonetim.Portal
{
    public partial class Cikis : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Page.User.Identity.IsAuthenticated)
                {
                    FormsAuthentication.SignOut();
                    if (HttpContext.Current.Request.Cookies["login"] != null)
                    {
                        HttpCookie logincerez = Request.Cookies["login"];
                        logincerez.Values.Add("kullanici", null);
                        logincerez.Values.Add("sifre", null);
                        logincerez.Expires = DateTime.Now.AddYears(-30);
                        HttpContext.Current.Response.SetCookie(logincerez);
                    }
                    Response.Redirect("Default.aspx");
                }
                else
                    Response.Redirect("Default.aspx");
            }
            catch (Exception)
            {
                
            }
        }
    }
}