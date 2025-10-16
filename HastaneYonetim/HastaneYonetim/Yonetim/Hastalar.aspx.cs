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
    public partial class Hastalar : System.Web.UI.Page
    {
        HastaApplication Hastaapp = new HastaApplication();
        public string script = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!Page.IsPostBack)
                {
                    BindHasta();
                }
            }
            catch (Exception)
            {
            }
        }

        private void BindHasta()
        {
            DataTable dt = Hastaapp.ListeDT();
            grdListe.DataSource = dt;
            grdListe.DataKeyNames = new string[] { "HastaID" };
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
            Response.Redirect("Hastalar.aspx");
        }

        protected void btnSil_Click(object sender, EventArgs e)
        {
            HastaEngine value = new HastaEngine();
            LinkButton iBtn = sender as LinkButton;
            GridViewRow row = (GridViewRow)iBtn.NamingContainer;
            Label lblHastaID = (Label)grdListe.Rows[row.RowIndex].FindControl("lblHastaID");
            value.HastaID = Convert.ToInt32(lblHastaID.Text);
            int sonuc = Hastaapp.Sil(value);
            if (sonuc > 0)
            {
                script = "AlertMessage('Hasta Başarı ile Silindi.', 'success');";
                BindHasta();
            }
            else
            {
                script = "AlertMessage('Hasta Silinemedi.', 'error');";
            }
        }
    }
}