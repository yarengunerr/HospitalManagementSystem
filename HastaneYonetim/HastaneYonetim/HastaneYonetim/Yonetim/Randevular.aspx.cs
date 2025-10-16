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
    public partial class Randevular : System.Web.UI.Page
    {
        HastaApplication Hastaapp = new HastaApplication();
        RandevuApplication randevuapp = new RandevuApplication();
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
            DataTable dt = randevuapp.RandevulariListele();
            grdListe.DataSource = dt;
            grdListe.DataKeyNames = new string[] { "RandevuId" };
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
                script = "AlertMessage('Kayıtlı Randevu Bulunmamaktadır.', 'warning');";
            }
        }

        protected void btnVazgec_Click(object sender, EventArgs e)
        {
            Response.Redirect("Randevular.aspx");
        }

        protected void btnSil_Click(object sender, EventArgs e)
        {
            RandevuEngine value = new RandevuEngine();
            LinkButton iBtn = sender as LinkButton;
            GridViewRow row = (GridViewRow)iBtn.NamingContainer;
            Label lblRandevuID = (Label)grdListe.Rows[row.RowIndex].FindControl("lblRandevuID");
            value.RandevuID = Convert.ToInt32(lblRandevuID.Text);
            int sonuc = randevuapp.Sil(value);
            if (sonuc > 0)
            {
                script = "AlertMessage('Randevu Başarı ile Silindi.', 'success');";
                BindHasta();
            }
            else
            {
                script = "AlertMessage('Randevu Silinemedi.', 'error');";
            }
        }
    }
}