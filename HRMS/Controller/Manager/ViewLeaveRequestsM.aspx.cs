using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller.Manager
{
    public partial class ViewLeaveRequestsM : System.Web.UI.Page
    {
        /*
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

        */

        string cs = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindLeaveTypes();
                BindLeaveRequests();
            }
        }

        // Load Leave Types
        private void BindLeaveTypes()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "SELECT LeaveTypeId, LeaveType FROM MasterLeaveTypes";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();

                    ddlLeaveType.DataSource = cmd.ExecuteReader();
                    ddlLeaveType.DataTextField = "LeaveType";
                    ddlLeaveType.DataValueField = "LeaveTypeId";
                    ddlLeaveType.DataBind();

                    ddlLeaveType.Items.Insert(0,
                        new ListItem("All Leave Types", ""));
                }
            }
        }

        // Load and Filter Leave Requests
        private void BindLeaveRequests()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
            SELECT
                LR.LeaveRequestId,
                LT.LeaveType,
                U.FirstName + ' ' + U.LastName AS EmployeeName,
                LR.ApprovedBy,
                LR.StartDate,
                LR.EndDate,
                LR.Reason,
                LR.NumberOfDays,
                LR.Status
            FROM LeaveRequests LR
            INNER JOIN MasterLeaveTypes LT
                ON LR.LeaveTypeId = LT.LeaveTypeId
            INNER JOIN [User] U
                ON LR.UserId = U.UserId
            WHERE 1 = 1";

                // Leave Type Filter
                int leaveTypeId;

                if (int.TryParse(ddlLeaveType.SelectedValue, out leaveTypeId))
                {
                    query += " AND LR.LeaveTypeId = @LeaveTypeId";
                }

                // Date Filter
                switch (ddlStartDateSortBy.SelectedValue)
                {
                    case "last7days":
                        query += @" AND LR.StartDate >=
                    DATEADD(DAY, -6, CAST(GETDATE() AS DATE))
                    AND LR.StartDate < DATEADD(DAY, 1, CAST(GETDATE() AS DATE))";
                        break;

                    case "lastMonth":
                        query += @" AND LR.StartDate >=
                    DATEADD(MONTH, DATEDIFF(MONTH, 0, GETDATE()) - 1, 0)
                    AND LR.StartDate <
                    DATEADD(MONTH, DATEDIFF(MONTH, 0, GETDATE()), 0)";
                        break;

                    case "today":
                        query += @" AND LR.StartDate >= CAST(GETDATE() AS DATE)
                    AND LR.StartDate < DATEADD(DAY, 1, CAST(GETDATE() AS DATE))";
                        break;

                    case "thisYear":
                        query += @" AND LR.StartDate >=
                    DATEFROMPARTS(YEAR(GETDATE()), 1, 1)
                    AND LR.StartDate <
                    DATEFROMPARTS(YEAR(GETDATE()) + 1, 1, 1)";
                        break;

                    case "yesterday":
                        query += @" AND LR.StartDate >=
                    DATEADD(DAY, -1, CAST(GETDATE() AS DATE))
                    AND LR.StartDate < CAST(GETDATE() AS DATE)";
                        break;
                }

                // Date Sorting
                if (ddlStartDate.SelectedValue == "ascending")
                {
                    query += " ORDER BY LR.StartDate ASC";
                }
                else if (ddlStartDate.SelectedValue == "descending")
                {
                    query += " ORDER BY LR.StartDate DESC";
                }
                else
                {
                    query += " ORDER BY LR.LeaveRequestId DESC";
                }

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    if (int.TryParse(ddlLeaveType.SelectedValue, out leaveTypeId))
                    {
                        cmd.Parameters.Add("@LeaveTypeId", SqlDbType.Int).Value = leaveTypeId;
                    }

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();

                        da.Fill(dt);

                        gvLeaveRequests.DataSource = dt;
                        gvLeaveRequests.DataBind();
                    }
                }
            }
        }
        // Leave Type Dropdown
        protected void ddlLeaveType_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindLeaveRequests();
        }

        // Date Filter Dropdown
        protected void ddlStartDateSortBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindLeaveRequests();
        }

        // Date Sorting Dropdown
        protected void ddlStartDate_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindLeaveRequests();
        }

        // Approve or Reject Leave
        protected void gvLeaveRequests_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ApproveLeave" ||
                e.CommandName == "RejectLeave")
            {
                int leaveRequestId = Convert.ToInt32(e.CommandArgument);

                string status = e.CommandName == "ApproveLeave"
                    ? "Approved"
                    : "Rejected";

                if (Session["UserId"] == null)
                {
                    ShowMessage("Manager session not found.");
                    return;
                }

                int managerId = Convert.ToInt32(Session["UserId"]);

                using (SqlConnection con = new SqlConnection(cs))
                {
                    string query = @"
                        UPDATE LeaveRequests
                        SET Status = @Status,
                            ApprovedBy = @ApprovedBy
                            
                        WHERE LeaveRequestId = @LeaveRequestId
                        AND Status = 'Pending'";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Status", status);
                        cmd.Parameters.AddWithValue("@ApprovedBy", managerId);
                        cmd.Parameters.AddWithValue("@LeaveRequestId", leaveRequestId);

                        con.Open();

                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                        {
                            ShowMessage("Leave request " + status.ToLower() + " successfully.");
                        }
                        else
                        {
                            ShowMessage("This leave request has already been processed.");
                        }
                    }
                }

                BindLeaveRequests();
            }
        }

        // Display Message
        private void ShowMessage(string message)
        {
            ScriptManager.RegisterStartupScript(
                this,
                GetType(),
                "message",
                "alert('" + message.Replace("'", "\\'") + "');",
                true
            );
        }
    }
}