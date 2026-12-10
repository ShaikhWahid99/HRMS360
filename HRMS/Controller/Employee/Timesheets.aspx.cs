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
    public partial class Timesheets : System.Web.UI.Page
    {
        /*
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnSendApproval_Click(object sender, EventArgs e)
        {

        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {

        }
        */


        string cs = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ViewState["Period"] = "All";

                BindProjects();
                BindTimesheets();
            }
        }

        // Get logged-in employee ID
        private int GetUserId()
        {
            int userId = 0;

            if (Session["UserId"] != null)
            {
                int.TryParse(Session["UserId"].ToString(), out userId);
            }

            return userId;
        }

        // Load projects in dropdown
        private void BindProjects()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "SELECT ProjectId, ProjectName FROM AllProjects ORDER BY ProjectName";

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();

                ddlProject.DataSource = cmd.ExecuteReader();
                ddlProject.DataTextField = "ProjectName";
                ddlProject.DataValueField = "ProjectId";
                ddlProject.DataBind();

                ddlProject.Items.Insert(0,
                    new ListItem("Select a AllProject", ""));
            }
        }

        // Load employee timesheets
        private void BindTimesheets()
        {
            int userId = GetUserId();

            if (userId == 0)
            {
                ShowMessage("Please login again.");
                return;
            }

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                    SELECT
                        T.TimesheetId,
                        U.FirstName AS EmployeeName,
                        P.ProjectName,
                        T.[Date] AS [Date],
                        T.WorkHours,
                        T.Status
                    FROM Timesheets T
                    INNER JOIN AllProjects P
                        ON T.ProjectId = P.ProjectId INNER JOIN [User] U ON T.UserId = U.UserId
                    WHERE T.UserId = @UserId";

                // Search by project name
                if (!string.IsNullOrWhiteSpace(inp.Text))
                {
                    query += " AND P.ProjectName LIKE @Search";
                }

                // Weekly / Monthly filter
                string period = Convert.ToString(ViewState["Period"]);

                if (period == "Weekly")
                {
                    DateTime today = DateTime.Today;

                    DateTime weekStart = today.AddDays(
                        -(((int)today.DayOfWeek + 6) % 7));

                    query += " AND T.[Date] >= @StartDate AND T.[Date] <= @EndDate";
                }
                else if (period == "Monthly")
                {
                    DateTime today = DateTime.Today;

                    DateTime monthStart =
                        new DateTime(today.Year, today.Month, 1);

                    query += " AND T.[Date] >= @StartDate AND T.[Date] <= @EndDate";
                }

                // Sorting
                if (opt.SelectedValue == "asc")
                {
                    query += " ORDER BY T.[Date] ASC";
                }
                else
                {
                    query += " ORDER BY T.[Date] DESC";
                }

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@UserId", userId);

                if (!string.IsNullOrWhiteSpace(inp.Text))
                {
                    cmd.Parameters.AddWithValue(
                        "@Search", "%" + inp.Text.Trim() + "%");
                }

                if (period == "Weekly")
                {
                    DateTime today = DateTime.Today;

                    DateTime weekStart = today.AddDays(
                        -(((int)today.DayOfWeek + 6) % 7));

                    cmd.Parameters.AddWithValue("@StartDate", weekStart);
                    cmd.Parameters.AddWithValue("@EndDate", today);
                }
                else if (period == "Monthly")
                {
                    DateTime today = DateTime.Today;

                    DateTime monthStart =
                        new DateTime(today.Year, today.Month, 1);

                    cmd.Parameters.AddWithValue("@StartDate", monthStart);
                    cmd.Parameters.AddWithValue("@EndDate", today);
                }

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                da.Fill(dt);

                gvTimesheet.DataSource = dt;
                gvTimesheet.DataBind();
            }

            UpdateApprovalButton();
        }

        // Add new timesheet
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            int userId = GetUserId();

            if (userId == 0)
            {
                ShowMessage("Please login again.");
                return;
            }

            if (ddlProject.SelectedValue == "")
            {
                ShowMessage("Please select a project.");
                return;
            }

            DateTime workDate;
            decimal hours;

            if (!DateTime.TryParse(txtDate.Text, out workDate))
            {
                ShowMessage("Please select a valid date.");
                return;
            }

            //if (workDate.Date < DateTime.Today)
            //{
            //    ShowMessage("Future dates are not allowed.");
            //    return;
            //}

            if (!decimal.TryParse(txtHours.Text, out hours) ||
                hours <= 0 || hours > 24)
            {
                ShowMessage("Please enter valid working hours (maximum 24).");
                return;
            }

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                    INSERT INTO Timesheets
                    (UserId, ProjectId, [Date], WorkHours,
                     Status, CreatedBy, CreatedAt)
                    VALUES
                    (@UserId, @ProjectId, @Date, @WorkHours,
                     'Draft', @CreatedBy, GETDATE())";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue(
                    "@ProjectId", Convert.ToInt32(ddlProject.SelectedValue));
                cmd.Parameters.AddWithValue("@Date", workDate.Date);
                cmd.Parameters.AddWithValue("@WorkHours", hours);
                cmd.Parameters.AddWithValue("@CreatedBy", userId);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            txtDate.Text = "";
            txtHours.Text = "";
            ddlProject.SelectedIndex = 0;

            ShowMessage("Timesheet added successfully.");

            BindTimesheets();
        }

        // Send selected timesheets for approval
        protected void btnSendApproval_Click(object sender, EventArgs e)
        {
            int userId = GetUserId();

            if (userId == 0)
            {
                ShowMessage("Please login again.");
                return;
            }

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                SqlTransaction trans = con.BeginTransaction();

                try
                {
                    int count = 0;

                    foreach (GridViewRow row in gvTimesheet.Rows)
                    {
                        CheckBox chk =
                            (CheckBox)row.FindControl("chkSelect");

                        if (chk != null && chk.Checked)
                        {
                            int id = Convert.ToInt32(
                                gvTimesheet.DataKeys[row.RowIndex].Value);

                            string query = @"
                                UPDATE Timesheets
                                SET Status = 'Pending'
                                WHERE TimesheetId = @Id
                                AND UserId = @UserId
                                AND Status = 'Draft'";

                            SqlCommand cmd = new SqlCommand(
                                query, con, trans);

                            cmd.Parameters.AddWithValue("@Id", id);
                            cmd.Parameters.AddWithValue("@UserId", userId);

                            count += cmd.ExecuteNonQuery();
                        }
                    }

                    trans.Commit();

                    if (count > 0)
                    {
                        ShowMessage(count +
                            " timesheet(s) sent for approval.");
                    }
                    else
                    {
                        ShowMessage(
                            "No selected Draft timesheets were available for approval.");
                    }
                }
                catch
                {
                    trans.Rollback();
                    ShowMessage("Unable to send timesheets for approval.");
                }
            }

            BindTimesheets();
        }

        // Select all rows
        protected void selectAll_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox selectAll = (CheckBox)sender;

            foreach (GridViewRow row in gvTimesheet.Rows)
            {
                CheckBox chk =
                    (CheckBox)row.FindControl("chkSelect");

                if (chk != null)
                {
                    chk.Checked = selectAll.Checked;
                }
            }

            UpdateApprovalButton();
        }

        // Select individual row
        protected void chkSelect_CheckedChanged(object sender, EventArgs e)
        {
            UpdateApprovalButton();
        }

        // Enable / Disable approval button
        private void UpdateApprovalButton()
        {
            bool selected = false;

            foreach (GridViewRow row in gvTimesheet.Rows)
            {
                CheckBox chk =
                    (CheckBox)row.FindControl("chkSelect");

                if (chk != null && chk.Checked)
                {
                    selected = true;
                    break;
                }
            }

            btnSendApproval.Enabled = selected;
        }

        // GridView row binding
        protected void gvTimesheet_RowDataBound(
            object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string status =
                    Convert.ToString(DataBinder.Eval(e.Row.DataItem, "Status"));

                if (status == "Pending")
                {
                    e.Row.Cells[5].ForeColor =
                        System.Drawing.Color.Orange;
                }
                else if (status == "Approved")
                {
                    e.Row.Cells[5].ForeColor =
                        System.Drawing.Color.Green;
                }
                else if (status == "Rejected")
                {
                    e.Row.Cells[5].ForeColor =
                        System.Drawing.Color.Red;
                }
            }
        }

        // Search
        protected void inp_TextChanged(object sender, EventArgs e)
        {
            BindTimesheets();
        }

        // Sort
        protected void opt_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindTimesheets();
        }

        // All records
        protected void allBtn_Click(object sender, EventArgs e)
        {
            ViewState["Period"] = "All";
            BindTimesheets();
        }

        // Weekly records
        protected void weeklyBtn_Click(object sender, EventArgs e)
        {
            ViewState["Period"] = "Weekly";
            BindTimesheets();
        }

        // Monthly records
        protected void monthlyBtn_Click(object sender, EventArgs e)
        {
            ViewState["Period"] = "Monthly";
            BindTimesheets();
        }

        // Display message
        private void ShowMessage(string message)
        {
            string safeMessage = message.Replace("'", "\\'");

            ClientScript.RegisterStartupScript(
                this.GetType(),
                Guid.NewGuid().ToString(),
                "alert('" + safeMessage + "');",
                true);
        }
    }
}