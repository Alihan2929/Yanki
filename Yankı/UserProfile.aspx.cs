using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;

namespace Yankı
{
    public partial class UserProfile : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("GirisYap.aspx");
                return;
            }

            if (!IsPostBack)
            {
                Listele();
            }
        }

        void Listele()
        {
            // ?u= verilmediyse kullanıcının kendi profili gösterilir
            string kullaniciAdi = Request.QueryString["u"];
            bool kendisi = string.IsNullOrEmpty(kullaniciAdi);

            SqlBaglanti.BaglantiKontrol();
            SqlCommand komut = new SqlCommand("SELECT u.ProfileImage, u.Username, u.Bio, (SELECT COUNT(*) FROM Followers_db WHERE Following_ID = u.id AND Status = 1) AS TakipciSayisi, (SELECT COUNT(*) FROM Followers_db WHERE Follower_ID = u.id AND Status = 1) AS TakipEdilen FROM Users_db u WHERE " + (kendisi ? "u.id = @pid" : "u.Username = @padi"), SqlBaglanti.baglan);

            if (kendisi)
                komut.Parameters.AddWithValue("@pid", Convert.ToInt32(Session["id"]));
            else
                komut.Parameters.AddWithValue("@padi", kullaniciAdi);

            SqlDataReader dr = komut.ExecuteReader();
            DataList2.DataSource = dr;
            DataList2.DataBind();
            dr.Close();
            SqlBaglanti.baglan.Close();

            lblBulunamadi.Visible = DataList2.Items.Count == 0;
        }
    }
}
