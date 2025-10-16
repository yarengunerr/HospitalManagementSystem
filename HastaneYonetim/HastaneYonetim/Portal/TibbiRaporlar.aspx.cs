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

namespace HastaneYonetim.Portal
{
    public partial class TibbiRaporlar : System.Web.UI.Page
    {
        RaporApplication raporapp = new RaporApplication();
        GirisBilgileriApplication kullaniciapp = new GirisBilgileriApplication();
        public string script = "";
        public int ID;
        public int KullaniciTipiID;
        public int HastaDoktorId;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                KullaniciTipiID = kullaniciapp.UyeEmailGoreKullaniciTipiIDGetir(Page.User.Identity.Name);
                ID = kullaniciapp.UyeEmailGoreIDGetir(Page.User.Identity.Name);
                if (ID > 0)
                {
                    HastaDoktorId = kullaniciapp.UyeIdGoreHastaDoktorIDGetir(ID);
                }
                if (!Page.IsPostBack)
                {
                    if (HastaDoktorId > 0)
                        BindRapor();
                }
            }
            catch (Exception)
            {
            }
        }

        private void BindRapor()
        {
            DataTable dt = new DataTable();
            if (KullaniciTipiID == 1)
            {
                dt = raporapp.ListeDTDoktorGore(HastaDoktorId);
            }
            else if (KullaniciTipiID == 2)
            {
                dt = raporapp.ListeDTHastayaGore(HastaDoktorId);
            }
            grdListe.DataSource = dt;
            grdListe.DataKeyNames = new string[] { "RaporId" };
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
                script = "AlertMessage('Kayıtlı Rapor Bulunmamaktadır.', 'warning');";
            }
        }

        protected void btnVazgec_Click(object sender, EventArgs e)
        {
            Response.Redirect("TibbiRaporlar.aspx");
        }

        protected void btnSil_Click(object sender, EventArgs e)
        {
            TibbiRaporlarEngine value = new TibbiRaporlarEngine();
            LinkButton iBtn = sender as LinkButton;
            GridViewRow row = (GridViewRow)iBtn.NamingContainer;
            Label lblRaporID = (Label)grdListe.Rows[row.RowIndex].FindControl("lblRaporID");
            value.RaporId = Convert.ToInt32(lblRaporID.Text);
            int sonuc = raporapp.Sil(value);
            if (sonuc > 0)
            {
                script = "AlertMessage('Rapor Başarı ile Silindi.', 'success');";
                BindRapor();
            }
            else
            {
                script = "AlertMessage('Rapor Silinemedi.', 'error');";
            }
        }
    }
}