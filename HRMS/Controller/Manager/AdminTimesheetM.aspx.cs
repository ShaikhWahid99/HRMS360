using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller.Manager
{
    public partial class AdminTimesheetM : System.Web.UI.Page
    {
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
    
}
}