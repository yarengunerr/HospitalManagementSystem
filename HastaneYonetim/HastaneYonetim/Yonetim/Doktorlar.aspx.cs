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

namespace HastaneYonetim.Yonetim
{
    public partial class Doktorlar : System.Web.UI.Page
    {
        DoktorlarApplication Doktorapp = new DoktorlarApplication();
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
            DataTable dt = Doktorapp.ListeDT();
            grdListe.DataSource = dt;
            grdListe.DataKeyNames = new string[] { "DoktorId" };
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
                script = "AlertMessage('Kayıtlı Hasta Bulunmamaktadır.', 'warning');";
            }
        }

        protected void btnVazgec_Click(object sender, EventArgs e)
        {
            Response.Redirect("Doktorlar.aspx");
        }

        protected void btnSil_Click(object sender, EventArgs e)
        {
            DoktorlarEngine value = new DoktorlarEngine();
            LinkButton iBtn = sender as LinkButton;
            GridViewRow row = (GridViewRow)iBtn.NamingContainer;
            Label lblDoktorId = (Label)grdListe.Rows[row.RowIndex].FindControl("lblDoktorID");
            value.DoktorId = Convert.ToInt32(lblDoktorId.Text);
            int sonuc = Doktorapp.Sil(value);
            if (sonuc > 0)
            {
                script = "AlertMessage('Doktor Başarı ile Silindi.', 'success');";
                BindDoktor();
            }
            else
            {
                script = "AlertMessage('Doktor Silinemedi.', 'error');";
            }
        }
    }
}