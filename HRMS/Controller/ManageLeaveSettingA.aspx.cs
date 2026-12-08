using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class ManageLeaveSettingA : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void chkStatus_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox chk = (CheckBox)sender;

            RepeaterItem item = (RepeaterItem)chk.NamingContainer;

            HiddenField hf = (HiddenField)item.FindControl("hfLeaveTypeId");

            int leaveTypeId = Convert.ToInt32(hf.Value);

            string status = chk.Checked ? "Active" : "Inactive";

            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString))
            {
                string query = "UPDATE LeaveType SET Status = @Status WHERE LeaveTypeId = @Id";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Status", status);
                cmd.Parameters.AddWithValue("@Id", leaveTypeId);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            lblSuccess.Text = "Leave type status updated successfully!";
            lblSuccess.Visible = true;

            BindLeaveSettings();
        }
        void BindLeaveSettings()
        {
            SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString);

            string query = "SELECT * FROM LeaveType";

            SqlDataAdapter da = new SqlDataAdapter(query, con);

            DataTable dt = new DataTable();

            da.Fill(dt);

            rptLeaveSettings.DataSource = dt;
            rptLeaveSettings.DataBind();
        }
    }
}