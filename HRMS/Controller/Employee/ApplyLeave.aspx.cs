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
    public partial class ApplyLeave : System.Web.UI.Page
    {
        /*
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnApply_Click(object sender, EventArgs e)
        {

        }

        protected void btnBack_Click(object sender, EventArgs e)
        {

        }
        */

        string cs = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["UserId"] != null)
                {
                    int userId = Convert.ToInt32(Session["UserId"]);

                    BindLeaveTypes();
                    BindLeaveBalance(userId);
                }
                else
                {
                    pnlError.Visible = true;
                    lblError.Text = "Please login first. Employee session is not available.";
                }
            }
        }

        // Load Leave Types in Dropdown
        private void BindLeaveTypes()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "SELECT LeaveTypeId, LeaveType FROM MasterLeaveTypes";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    ddlLeaveType.DataSource = dt;
                    ddlLeaveType.DataTextField = "LeaveType";
                    ddlLeaveType.DataValueField = "LeaveTypeId";
                    ddlLeaveType.DataBind();

                    ddlLeaveType.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select Leave Type", ""));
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

        // Apply Leave Button
        protected void btnApply_Click(object sender, EventArgs e)
        {
            pnlSuccess.Visible = false;
            pnlError.Visible = false;

            if (Session["UserId"] == null)
            {
                ShowError("Your login session has expired. Please login again.");
                return;
            }

            int userId = Convert.ToInt32(Session["UserId"]);

            // Check Leave Type
            if (ddlLeaveType.SelectedValue == "")
            {
                ShowError("Please select leave type.");
                return;
            }

            // Check Dates
            DateTime startDate;
            DateTime endDate;

            if (!DateTime.TryParse(txtStartDate.Text, out startDate) ||
                !DateTime.TryParse(txtEndDate.Text, out endDate))
            {
                ShowError("Please select valid start and end dates.");
                return;
            }

            if (startDate.Date > endDate.Date)
            {
                ShowError("End date cannot be earlier than start date.");
                return;
            }

            // Calculate Leave Days (inclusive calendar days)
            int numberOfDays = (endDate.Date - startDate.Date).Days + 1;

            // Check Reason
            string reason = txtReason.Text.Trim();

            if (reason == "")
            {
                ShowError("Please enter reason for leave.");
                return;
            }

            int leaveTypeId = Convert.ToInt32(ddlLeaveType.SelectedValue);

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                // Check Available Leave Balance
                string balanceQuery = @"
                    SELECT TotalLeaves - UsedLeaves
                    FROM LeaveBalances
                    WHERE UserId = @UserId
                    AND LeaveTypeId = @LeaveTypeId";

                using (SqlCommand balanceCmd = new SqlCommand(balanceQuery, con))
                {
                    balanceCmd.Parameters.AddWithValue("@UserId", userId);
                    balanceCmd.Parameters.AddWithValue("@LeaveTypeId", leaveTypeId);

                    object result = balanceCmd.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                    {
                        ShowError("Leave balance not found for selected leave type.");
                        return;
                    }

                    int remainingLeaves = Convert.ToInt32(result);

                    if (numberOfDays > remainingLeaves)
                    {
                        ShowError("You do not have sufficient leave balance.");
                        return;
                    }
                }

                // Save Leave Request
                string insertQuery = @"
                    INSERT INTO LeaveRequests
                    (
                        UserId,
                        LeaveTypeId,
                        StartDate,
                        EndDate,
                        NumberOfDays,
                        Reason,
                        Status
                    )
                    VALUES
                    (
                        @UserId,
                        @LeaveTypeId,
                        @StartDate,
                        @EndDate,
                        @NumberOfDays,
                        @Reason,
                        @Status
                    )";

                using (SqlCommand cmd = new SqlCommand(insertQuery, con))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    cmd.Parameters.AddWithValue("@LeaveTypeId", leaveTypeId);
                    cmd.Parameters.AddWithValue("@StartDate", startDate);
                    cmd.Parameters.AddWithValue("@EndDate", endDate);
                    cmd.Parameters.AddWithValue("@NumberOfDays", numberOfDays);
                    cmd.Parameters.AddWithValue("@Reason", reason);
                    cmd.Parameters.AddWithValue("@Status", "Pending");

                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        pnlSuccess.Visible = true;
                        lblSuccess.Text = "Leave applied successfully!";

                        // Clear Form
                        ddlLeaveType.SelectedIndex = 0;
                        txtStartDate.Text = "";
                        txtEndDate.Text = "";
                        txtReason.Text = "";
                    }
                    else
                    {
                        ShowError("Leave application failed. Please try again.");
                    }
                }
            }
        }

        // Display Error Message
        private void ShowError(string message)
        {
            pnlError.Visible = true;
            lblError.Text = message;
        }
    }
}