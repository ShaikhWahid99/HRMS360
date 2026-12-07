using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace HRMS.Controller
{
    public partial class EditPromotion : System.Web.UI.Page
    {
        string cs = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                int id = Convert.ToInt32(Request.QueryString["id"]);

                LoadPromotion(id);
            }
        }

        private void LoadPromotion(int id)
        {
            SqlConnection con = new SqlConnection(cs);

            SqlCommand cmd = new SqlCommand("SP_GetPromotionById", con);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PromotionId", id);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();

            da.Fill(dt);

            if (dt.Rows.Count > 0)
            {
                hfPromotionId.Value = id.ToString();

                ddlEditUser.SelectedValue = dt.Rows[0]["UserID"].ToString();

                ddlEditDesignationFrom.SelectedValue = dt.Rows[0]["DesignationFrom"].ToString();

                ddlEditDesignationTo.SelectedValue = dt.Rows[0]["DesignationTo"].ToString();

                txtEditPromotionDate.Text =
                    Convert.ToDateTime(dt.Rows[0]["Date"]).ToString("yyyy-MM-dd");
            }
        }
        protected void btnUpdatePromotion_Click(object sender, EventArgs e)
        {
            string cs = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;

            SqlConnection con = new SqlConnection(cs);

            SqlCommand cmd = new SqlCommand("SP_UpdatePromotion", con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@PromotionId", hfPromotionId.Value);
            cmd.Parameters.AddWithValue("@UserID", ddlEditUser.SelectedValue);
            cmd.Parameters.AddWithValue("@DesignationFrom", ddlEditDesignationFrom.SelectedValue);
            cmd.Parameters.AddWithValue("@DesignationTo", ddlEditDesignationTo.SelectedValue);
            cmd.Parameters.AddWithValue("@Date", txtEditPromotionDate.Text);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            Response.Write("<script>alert('Promotion Updated Successfully');</script>");
        }
    }
}