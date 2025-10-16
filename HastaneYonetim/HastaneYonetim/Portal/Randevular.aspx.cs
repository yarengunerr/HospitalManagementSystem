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
    public partial class Randevular : System.Web.UI.Page
    {
        HastaApplication Hastaapp = new HastaApplication();
        RandevuApplication randevuapp = new RandevuApplication();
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
                        BindHasta();
                }
            }
            catch (Exception)
            {
            }
        }

        private void BindHasta()
        {
            DataTable dt = new DataTable();
            if (KullaniciTipiID == 1)
            {
                dt = randevuapp.RandevulariListeleDoktoraGore(HastaDoktorId);
            }
            else if (KullaniciTipiID == 2)
            {
                dt = randevuapp.RandevulariListeleHastaGore(HastaDoktorId);
            }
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