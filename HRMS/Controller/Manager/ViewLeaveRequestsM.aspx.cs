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
    public partial class ViewLeaveRequestsM : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void gvLeaveRequests_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Approve" || e.CommandName == "Reject")
            {
                int leaveRequestId = Convert.ToInt32(e.CommandArgument);

                string status = e.CommandName == "Approve"
                    ? "Approved"
                    : "Rejected";

                using (SqlConnection con = new SqlConnection(
                    ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString))
                {
                    string query = @"UPDATE LeaveRequests
                             SET Status = @Status
                             WHERE LeaveRequestId = @LeaveRequestId";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Status", status);
                        cmd.Parameters.AddWithValue("@LeaveRequestId", leaveRequestId);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                BindLeaveRequests();
            }
        }
        private void BindLeaveRequests()
        {
            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString))
            {
                string query = @"SELECT LeaveRequestId, LeaveType, StartDate,
                         EndDate, Reason, NumberOfDays, Status
                         FROM LeaveRequests";

                using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    gvLeaveRequests.DataSource = dt;
                    gvLeaveRequests.DataBind();
                }
            }
        }
        protected void gvLeaveRequests_PageIndexChanging(
    object sender, GridViewPageEventArgs e)
        {
            gvLeaveRequests.PageIndex = e.NewPageIndex;

            BindLeaveRequests();
        }
    }
}