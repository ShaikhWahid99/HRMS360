
using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace HRMS.Controller
{
    public partial class AddPromotion : System.Web.UI.Page
    {
        string cs = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadEmployees();
                LoadDesignations();
            }
        }

        void LoadEmployees()
        {
            SqlConnection con = new SqlConnection(cs);
            SqlCommand cmd = new SqlCommand("SP_GetPromotionEmployees", con);
            cmd.CommandType = CommandType.StoredProcedure;

            con.Open();
            ddlUser.DataSource = cmd.ExecuteReader();
            ddlUser.DataTextField = "FullName";
            ddlUser.DataValueField = "UserId";
            ddlUser.DataBind();
            con.Close();

            ddlUser.Items.Insert(0, "Select Employee");
        }

        void LoadDesignations()
        {
            SqlConnection con = new SqlConnection(cs);
            SqlCommand cmd = new SqlCommand("SP_GetDesignations", con);
            cmd.CommandType = CommandType.StoredProcedure;

            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            ddlDesignationFrom.DataSource = dr;
            ddlDesignationFrom.DataTextField = "Name";
            ddlDesignationFrom.DataValueField = "Name";
            ddlDesignationFrom.DataBind();

            dr.Close();

            dr = cmd.ExecuteReader();

            ddlDesignationTo.DataSource = dr;
            ddlDesignationTo.DataTextField = "Name";
            ddlDesignationTo.DataValueField = "Name";
            ddlDesignationTo.DataBind();

            dr.Close();
            dr = cmd.ExecuteReader();

            ddlDesignationFrom.Items.Insert(0, "Select Designation");
            ddlDesignationTo.Items.Insert(0, "Select Designation");
        }

        protected void btnSavePromotion_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString);

            SqlCommand cmd = new SqlCommand("SP_AddPromotion", con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@UserID", ddlUser.SelectedValue);
            cmd.Parameters.AddWithValue("@DesignationFrom", ddlDesignationFrom.SelectedValue);
            cmd.Parameters.AddWithValue("@DesignationTo", ddlDesignationTo.SelectedValue);
            cmd.Parameters.AddWithValue("@Date", txtPromotionDate.Text);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            Response.Write("<script>alert('Promotion Added Successfully');</script>");
        }
    }
}
