using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller.Employee

{
    public partial class ViewMyLeaveRequest : System.Web.UI.Page
    {
        /*
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        private void BindLeaveBalance()
        {
            // Get leave balance data from your service.

            // Example:
            // var data = LeaveService.GetEmployeeLeaveBalance();

            // rptLeaveBalance.DataSource = data;
            // rptLeaveBalance.DataBind();
        }


        // Bind My Leave Requests

        private void BindMyLeaveRequests()
        {
            // Get employee leave requests from your service.

            // Example:
            // var data = LeaveService.GetMyLeaveRequests();

            // gvMyLeaveRequests.DataSource = data;
            // gvMyLeaveRequests.DataBind();
        }


        // Display Leave Status

        protected string GetLeaveStatus(object status)
        {
            if (status == null || status == DBNull.Value)
            {
                return "Pending";
            }

            return status.ToString();
        }


        // Apply Status CSS

        protected string GetLeaveStatusClass(object status)
        {
            string value = GetLeaveStatus(status);

            if (value == "Approved")
            {
                return "badge bg-success";
            }
            else if (value == "Rejected")
            {
                return "badge bg-danger";
            }
            else
            {
                return "badge bg-warning";
            }
        }
        */


        string cs = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            //if (!IsPostBack)
            //{
            //    if (Session["UserId"] != null)
            //    {
            //        int userId = Convert.ToInt32(Session["UserId"]);

            //        BindLeaveBalance(userId);
            //        BindMyLeaveRequests(userId);
            //    }
            //    else
            //    {
            //        Response.Redirect("Login.aspx");
            //    }
            //}

            if (!IsPostBack)
            {
                if (Session["UserId"] != null)
                {
                    int userId = Convert.ToInt32(Session["UserId"]);

                    BindLeaveBalance(userId);
                    BindMyLeaveRequests(userId);
                }
                else
                {
                    Response.Write("UserId Session is NULL");
                }
            }
        }

        // Display Employee Leave Balance
        private void BindLeaveBalance(int userId)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                    SELECT 
                        M.LeaveType AS LeaveType,
                        L.TotalLeaves,
                        (L.TotalLeaves - L.UsedLeaves) AS RemainingLeaves
                    FROM LeaveBalances L
                    INNER JOIN MasterLeaveTypes M
                        ON L.LeaveTypeId = M.LeaveTypeId
                    WHERE L.UserId = @UserId";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    rptLeaveBalance.DataSource = dt;
                    rptLeaveBalance.DataBind();
                }
            }
        }

        // Display Logged-in Employee Leave Requests
        private void BindMyLeaveRequests(int userId)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                    SELECT
                        L.LeaveRequestId,
                        M.LeaveType AS LeaveType,
                        L.StartDate,
                        L.EndDate,
                        L.Reason,
                        L.NumberOfDays,
                        L.Status
                    FROM LeaveRequests L
                    INNER JOIN MasterLeaveTypes M
                        ON L.LeaveTypeId = M.LeaveTypeId
                    WHERE L.UserId = @UserId
                    ORDER BY L.LeaveRequestId DESC";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    gvMyLeaveRequests.DataSource = dt;
                    gvMyLeaveRequests.DataBind();
                }
            }
        }

        // Display Leave Status
        public string GetLeaveStatus(object status)
        {
            if (status == null || status == DBNull.Value)
                return "Pending";

            string value = status.ToString().Trim();

            if (value.Equals("1"))
                return "Approved";

            if (value.Equals("2"))
                return "Rejected";

            return value;
        }

        // Apply CSS According to Status
        public string GetLeaveStatusClass(object status)
        {
            string value = GetLeaveStatus(status).ToLower();

            if (value == "approved")
                return "badge bg-success";

            if (value == "rejected")
                return "badge bg-danger";

            return "badge bg-warning";
        }
    }
}