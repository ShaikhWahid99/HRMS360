
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class AddResignation : System.Web.UI.Page
    {
        string cs = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadEmployees();
            }
        }

        private void LoadEmployees()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                using (SqlCommand cmd = new SqlCommand("SP_GetEmployees", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    ddlUser.DataSource = dt;
                    ddlUser.DataTextField = "EmployeeName";
                    ddlUser.DataValueField = "UserId";
                    ddlUser.DataBind();

                    ddlUser.Items.Insert(0,
                        new ListItem("Select Employee", ""));
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(ddlUser.SelectedValue))
            {
                lblMessage.Text = "Please select an employee.";
                return;
            }

            using (SqlConnection con = new SqlConnection(cs))
            {
                using (SqlCommand cmd = new SqlCommand("SP_AddResignation", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@UserID",
                        Convert.ToInt32(ddlUser.SelectedValue));

                    cmd.Parameters.AddWithValue("@NoticeDate",
                        Convert.ToDateTime(txtNoticeDate.Text));

                    cmd.Parameters.AddWithValue("@ResignDate",
                        Convert.ToDateTime(txtResignDate.Text));

                    cmd.Parameters.AddWithValue("@Reason",
                        txtReason.Text);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            lblMessage.Text = "Resignation added successfully!";
        }
    }
}
