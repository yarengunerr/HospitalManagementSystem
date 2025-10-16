using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using Application;
using Engine;
using Extra;

namespace OzenPres.Yonetim
{
    public partial class Yoneticiler : System.Web.UI.Page
    {
        YoneticiApplication yoneticiapp = new YoneticiApplication();
        public string script = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!Page.IsPostBack)
                {
                    BindYoneticiler();
                }
            }
            catch (Exception)
            {

            }
        }

        protected void btnHepsiniSec_Click(object sender, EventArgs e)
        {
            foreach (GridViewRow item in grdListe.Rows)
            {
                CheckBox chk = item.FindControl("chkSecilen") as CheckBox;
                if (chk.Checked == false)
                    chk.Checked = true;
            }
        }

        private void BindYoneticiler()
        {
            DataTable dt = yoneticiapp.ListeDt();
            grdListe.DataSource = dt;
            grdListe.DataKeyNames = new string[] { "YoneticiID" };
            grdListe.DataBind();
            if (grdListe.Rows.Count > 0)
            {
                grdListe.UseAccessibleHeader = true;
                grdListe.HeaderRow.TableSection = TableRowSection.TableHeader;
                btnHepsiniSil.Visible = true;
                btnHepsiniSec.Visible = true;
                btnVazgec.Visible = true;
            }
            else
            {
                btnHepsiniSil.Visible = false;
                btnHepsiniSec.Visible = false;
                btnVazgec.Visible = false;
                grdListe.DataSource = null;
                grdListe.DataBind();
                script = "AlertMessage('Kayıtlı Yönetici Bulunmamaktadır.', 'warning');";
            }
        }

        protected void btnVazgec_Click(object sender, EventArgs e)
        {
            Response.Redirect("Yoneticiler.aspx");
        }

        protected void btnSil_Click(object sender, EventArgs e)
        {
            int userCount = (int)yoneticiapp.UyeToplam();
            if (userCount > 1)
            {
                YoneticiEngine value = new YoneticiEngine();
                LinkButton lnkBtn = sender as LinkButton;
                GridViewRow row = (GridViewRow)lnkBtn.NamingContainer;
                Label lblYoneticiID = (Label)grdListe.Rows[row.RowIndex].FindControl("lblYoneticiID");
                value.YoneticiID = Convert.ToInt32(lblYoneticiID.Text);
                int result = yoneticiapp.Sil(value);
                if (result > 0)
                {
                    script = "AlertMessage('Yönetici Başarı ile Silindi.', 'success');";
                    BindYoneticiler();
                }
                else
                    script = "AlertMessage('Yönetici Silinemedi.', 'error');";
            }
            else
                script = "AlertMessage('En Az 1 Kullanıcı Kayıtlı Olamalıdır.', 'warning');";
        }

        protected void btnHepsiniSil_Click(object sender, EventArgs e)
        {
            int counter = 0;
            Boolean kontrol = false;

            foreach (GridViewRow item in grdListe.Rows)
            {
                CheckBox chk = item.FindControl("chkSecilen") as CheckBox;
                if (chk.Checked == false)
                    kontrol = true;
            }

            if (kontrol)
            {
                foreach (GridViewRow item in grdListe.Rows)
                {
                    CheckBox chk = item.FindControl("chkSecilen") as CheckBox;
                    Label lblYoneticiID = item.FindControl("lblYoneticiID") as Label;
                    if (chk.Checked)
                    {
                        YoneticiEngine value = new YoneticiEngine();
                        value.YoneticiID = Convert.ToInt32(lblYoneticiID.Text);
                        int result = yoneticiapp.Sil(value);
                        if (result > 0)
                            counter++;
                    }
                }
                if (counter > 0)
                {
                    script = "AlertMessage('Seçilen Yönetici Başarı ile Silindi.', 'success')";
                    BindYoneticiler();
                }
                else if (counter > 1)
                {
                    script = "AlertMessage('Seçilen Yöneticiler Başarı ile Silindi.', 'success')";
                    BindYoneticiler();
                }
                else
                    script = "AlertMessage('Seçilen Yöneticiler Silinemedi.', 'error')";
            }
            else
                script = "AlertMessage('Bütün Kullanıcıları Silemezsiniz. Sildikten Sonra En Az 1 Kullanıcı Kalmalıdır.', 'warning');";
        }
    }
}