using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller.Manager
{
    public partial class AdminTimesheetM : System.Web.UI.Page
    {
        /*
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {
                pnlBulkActions.Visible = !User.IsInRole("HR");

                BindTimesheets();
            }
        }

        // Bind Timesheet Records

        private void BindTimesheets()
        {
            // Call your existing Timesheet Service method here.

            // Example:
            // var data = TimesheetService.GetAllTimesheets();

            // gvTimesheet.DataSource = data;
            // gvTimesheet.DataBind();

            // PopulateProjectFilter(data);
        }


        // Get Employee Name

        protected string GetEmployeeName(object firstName, object lastName)
        {
            string first = firstName == null || firstName == DBNull.Value
                ? "N/A" : firstName.ToString();

            string last = lastName == null || lastName == DBNull.Value
                ? "" : lastName.ToString();

            return first + " " + last;
        }


        // Get Profile Picture

        protected string GetProfilePicture(object picture)
        {
            if (picture == null || picture == DBNull.Value ||
                string.IsNullOrWhiteSpace(picture.ToString()))
            {
                return ResolveUrl("~/assets/img/users/default.jpg");
            }

            string fileName = picture.ToString().Replace("\\", "/");

            fileName = Path.GetFileName(fileName);

            return ResolveUrl("~/Content/uploads/" + fileName);
        }


        // Get Status Badge Class

        protected string GetStatusClass(object status)
        {
            string value = status == null || status == DBNull.Value
                ? "" : status.ToString();

            if (value == "Approved")
            {
                return "badge badge-success d-inline-flex align-items-center";
            }
            else if (value == "Rejected")
            {
                return "badge badge-danger d-inline-flex align-items-center";
            }
            else
            {
                return "badge badge-warning d-inline-flex align-items-center";
            }
        }


        // Approve Selected Timesheets

        protected void btnBulkApprove_Click(object sender, EventArgs e)
        {
            List<int> selectedIds = GetSelectedTimesheetIds();

            if (selectedIds.Count == 0)
            {
                return;
            }

            // Call your existing service method here.
            // Example:
            // TimesheetService.BulkApprove(selectedIds);

            BindTimesheets();
        }


        // Reject Selected Timesheets

        protected void btnBulkReject_Click(object sender, EventArgs e)
        {
            List<int> selectedIds = GetSelectedTimesheetIds();

            if (selectedIds.Count == 0)
            {
                return;
            }

            // Call your existing service method here.
            // Example:
            // TimesheetService.BulkReject(selectedIds);

            BindTimesheets();
        }


        // Get Selected Timesheet IDs

        private List<int> GetSelectedTimesheetIds()
        {
            List<int> selectedIds = new List<int>();

            for (int i = 0; i < gvTimesheet.Rows.Count; i++)
            {
                GridViewRow row = gvTimesheet.Rows[i];

                CheckBox chk = row.FindControl("chkSelect") as CheckBox;

                if (chk != null && chk.Checked)
                {
                    int id = Convert.ToInt32(
                        gvTimesheet.DataKeys[i].Value);

                    selectedIds.Add(id);
                }
            }

            return selectedIds;
        }
        */

        string conStr = ConfigurationManager
           .ConnectionStrings["DBConn"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindProjects();
                BindTimesheets();
            }
        }

        // 1. Display all timesheets
        private void BindTimesheets()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = @"
                    SELECT
                        t.TimesheetId,
                        t.UserId,
                        t.Date,
                        t.WorkHours,
                        CASE
                            WHEN t.Status = 'Pending'
                            THEN 'Pending Approval'
                            ELSE t.Status
                        END AS Status,
                        u.FirstName,
                        u.LastName,
                        u.ProfilePicture,
                        p.ProjectName
                    FROM Timesheets t
                    INNER JOIN [User] u
                        ON t.UserId = u.UserId
                    LEFT JOIN AllProjects p
                        ON t.ProjectId = p.ProjectId
                    ORDER BY t.Date DESC";

                SqlDataAdapter da = new SqlDataAdapter(query, con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                gvTimesheet.DataSource = dt;
                gvTimesheet.DataBind();
            }
        }

        // 2. Load projects in dropdown
        private void BindProjects()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = @"
                    SELECT ProjectId, ProjectName
                    FROM AllProjects
                    ORDER BY ProjectName";

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();

                ddlProjectFilter.DataSource = cmd.ExecuteReader();

                ddlProjectFilter.DataTextField = "ProjectName";
                ddlProjectFilter.DataValueField = "ProjectId";

                ddlProjectFilter.DataBind();

                ddlProjectFilter.Items.Insert(
                    0, new ListItem("Projects", ""));
            }
        }

        // 3. Get employee name
        protected string GetEmployeeName(object firstName, object lastName)
        {
            string first = firstName == DBNull.Value
                ? "" : Convert.ToString(firstName);

            string last = lastName == DBNull.Value
                ? "" : Convert.ToString(lastName);

            return (first + " " + last).Trim();
        }

        // 4. Get profile picture
        protected string GetProfilePicture(object picture)
        {
            if (picture == null || picture == DBNull.Value ||
                string.IsNullOrWhiteSpace(Convert.ToString(picture)))
            {
                return ResolveUrl("~/Profiles/default.png");
            }

            string path = Convert.ToString(picture);

            if (path.StartsWith("http", StringComparison.OrdinalIgnoreCase)
                || path.StartsWith("~/"))
            {
                return path.StartsWith("~/")
                    ? ResolveUrl(path) : path;
            }

            return ResolveUrl("~/Profiles/" + path);
        }

        // 5. Display status color
        protected string GetStatusClass(object status)
        {
            string value = Convert.ToString(status);

            if (value == "Approved")
            {
                return "badge badge-success";
            }
            else if (value == "Rejected")
            {
                return "badge badge-danger";
            }
            else
            {
                return "badge badge-warning";
            }
        }

        // 6. Get selected timesheet IDs
        private List<int> GetSelectedTimesheetIds()
        {
            List<int> ids = new List<int>();

            foreach (GridViewRow row in gvTimesheet.Rows)
            {
                CheckBox chk = row.FindControl("chkSelect") as CheckBox;

                if (chk != null && chk.Checked)
                {
                    int id = Convert.ToInt32(
                        gvTimesheet.DataKeys[row.RowIndex].Value);

                    ids.Add(id);
                }
            }

            return ids;
        }

        // 7. Approve selected timesheets
        protected void btnBulkApprove_Click(object sender, EventArgs e)
        {
            UpdateSelectedTimesheets("Approved");
        }

        // 8. Reject selected timesheets
        protected void btnBulkReject_Click(object sender, EventArgs e)
        {
            UpdateSelectedTimesheets("Rejected");
        }

        // 9. Common approve/reject method
        private void UpdateSelectedTimesheets(string status)
        {
            List<int> ids = GetSelectedTimesheetIds();

            if (ids.Count == 0)
            {
                ShowMessage("Please select at least one timesheet.");
                return;
            }

            if (Session["UserId"] == null)
            {
                ShowMessage("Manager session expired. Please login again.");
                return;
            }

            int managerId = Convert.ToInt32(Session["UserId"]);

            using (SqlConnection con = new SqlConnection(conStr))
            {
                con.Open();

                SqlTransaction transaction = con.BeginTransaction();

                try
                {
                    foreach (int id in ids)
                    {
                        string query = @"
                            UPDATE Timesheets
                            SET Status = @Status,
                                ApprovedBy = @ManagerId,
                               
                            WHERE TimesheetId = @TimesheetId
                            AND Status IN ('Pending', 'Pending Approval')";

                        using (SqlCommand cmd = new SqlCommand(
                            query, con, transaction))
                        {
                            cmd.Parameters.AddWithValue(
                                "@Status", status);

                            cmd.Parameters.AddWithValue(
                                "@ManagerId", managerId);

                            cmd.Parameters.AddWithValue(
                                "@TimesheetId", id);

                            cmd.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();

                    BindTimesheets();

                    ShowMessage(
                        "Selected timesheets " + status + " successfully.");
                }
                catch (Exception ex)
                {
                    transaction.Rollback();

                    ShowMessage("Error: " + ex.Message);
                }
            }
        }

        // 10. Show message
        private void ShowMessage(string message)
        {
            string safeMessage =
                HttpUtility.JavaScriptStringEncode(message);

            ClientScript.RegisterStartupScript(
                this.GetType(),
                "msg",
                "alert('" + safeMessage + "');",
                true);
        }

    }
}