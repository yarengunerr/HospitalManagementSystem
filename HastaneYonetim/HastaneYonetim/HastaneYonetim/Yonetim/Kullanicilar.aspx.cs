using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Application;
using Engine;
using Extra;


//Bind yerine ne gelecek
//kullanıcı mı olacak kullanıcıapp mi



namespace HastaneYonetim.Yonetim
{
    public partial class Kullanicilar : System.Web.UI.Page
    {
        GirisBilgileriApplication kullanici = new GirisBilgileriApplication();
        public string script = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!Page.IsPostBack)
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
            DataTable dt = kullanici.ListeDT();
            grdListe.DataSource = dt;
            grdListe.DataKeyNames = new string[] { "KullaniciId" };
            grdListe.DataBind();
            if (grdListe.Rows.Count > 0)
            {
                grdListe.UseAccessibleHeader = true;
                grdListe.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            else
            {
                grdListe.DataSource = null;
                grdListe.DataBind();
                script = "AlertMessage('Kayıtlı Kullanıcı Bulunmamaktadır.', 'warning');";
            }
        }

        protected void btnVazgec_Click(object sender, EventArgs e)
        {
            Response.Redirect("Kullanicilar.aspx");
        }

        protected void btnSil_Click(object sender, EventArgs e)
        {
            GirisBilgileriEngine value = new GirisBilgileriEngine();
            LinkButton iBtn = sender as LinkButton;
            GridViewRow row = (GridViewRow)iBtn.NamingContainer;
            Label lblKullaniciId = (Label)grdListe.Rows[row.RowIndex].FindControl("lblKullaniciId");
            value.KullaniciId = Convert.ToInt32(lblKullaniciId.Text);
            int sonuc = kullanici.Sil(value);
            if (sonuc > 0)
            {
                script = "AlertMessage('Kullanıcı Başarı ile Silindi.', 'success');";
                BindDoktor();
            }
            else
            {
                script = "AlertMessage('Kullanıcı Silinemedi.', 'error');";
            }
        }
    }
}