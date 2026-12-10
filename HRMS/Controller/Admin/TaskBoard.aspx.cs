
using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using HRMS.Models;
using HRMS.Services;

namespace HRMS.Controller.Admin
{
    public partial class TaskBoard : System.Web.UI.Page
    {
        TaskBoardService service = new TaskBoardService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ViewState["SelectedPriority"] = "All";

                LoadProjects();
                UpdatePriorityButtonStyles();
                LoadTaskBoards();
            }
        }

        private void LoadProjects()
        {
            List<Projects> projects = service.GetProjects();

            ddlProject.DataSource = projects;
            ddlProject.DataTextField = "ProjectName";
            ddlProject.DataValueField = "ProjectID";
            ddlProject.DataBind();

            ddlProject.Items.Insert(0, new ListItem("-- All Projects --", ""));
        }

        private void LoadTaskBoards()
        {
            List<TaskBoards> boards = service.GetTaskBoards();

            // Project Filter
            if (!string.IsNullOrEmpty(ddlProject.SelectedValue))
            {
                int projectId = Convert.ToInt32(ddlProject.SelectedValue);
                boards = boards.FindAll(x => x.ProjectId == projectId);
            }

            // Priority Filter
            string selectedPriority =
                ViewState["SelectedPriority"] as string ?? "All";

            if (selectedPriority != "All")
            {
                boards = boards.FindAll(x =>
                    string.Equals(
                        (x.Priority ?? "").Trim(),
                        selectedPriority,
                        StringComparison.OrdinalIgnoreCase));
            }

            // Search Filter
            string search = (txtSearch.Text ?? "").Trim();

            if (!string.IsNullOrEmpty(search))
            {
                boards = boards.FindAll(x =>
                    (x.Title ?? "").IndexOf(search,
                        StringComparison.OrdinalIgnoreCase) >= 0
                    ||
                    (x.ProjectName ?? "").IndexOf(search,
                        StringComparison.OrdinalIgnoreCase) >= 0);
            }

            // Status Filter
            string selectedStatus = ddlStatus.SelectedValue;

            if (selectedStatus != "All")
            {
                boards = boards.FindAll(x =>
                    string.Equals(
                        (x.Status ?? "").Trim(),
                        selectedStatus,
                        StringComparison.OrdinalIgnoreCase));
            }

            // Bind Pending
            rptPending.DataSource = boards.FindAll(x =>
                string.Equals((x.Status ?? "").Trim(), "Pending",
                StringComparison.OrdinalIgnoreCase));
            rptPending.DataBind();

            // Bind In Progress
            rptInprogress.DataSource = boards.FindAll(x =>
                string.Equals((x.Status ?? "").Trim(), "Inprogress",
                StringComparison.OrdinalIgnoreCase));
            rptInprogress.DataBind();

            // Bind On Hold
            rptOnhold.DataSource = boards.FindAll(x =>
                string.Equals((x.Status ?? "").Trim(), "Onhold",
                StringComparison.OrdinalIgnoreCase));
            rptOnhold.DataBind();

            // Bind Completed
            rptCompleted.DataSource = boards.FindAll(x =>
                string.Equals((x.Status ?? "").Trim(), "Completed",
                StringComparison.OrdinalIgnoreCase));
            rptCompleted.DataBind();
        }

        protected void ddlProject_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadTaskBoards();
        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadTaskBoards();
        }

        protected void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadTaskBoards();
        }

        protected void PriorityFilter_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;

            ViewState["SelectedPriority"] = btn.CommandArgument;

            UpdatePriorityButtonStyles();
            LoadTaskBoards();
        }

        private void UpdatePriorityButtonStyles()
        {
            string selected =
                ViewState["SelectedPriority"] as string ?? "All";

            SetPriorityButtonStyle(lnkAll, selected == "All");
            SetPriorityButtonStyle(lnkHigh, selected == "High");
            SetPriorityButtonStyle(lnkMedium, selected == "Medium");
            SetPriorityButtonStyle(lnkLow, selected == "Low");
        }

        private void SetPriorityButtonStyle(LinkButton button, bool isSelected)
        {
            if (isSelected)
            {
                button.CssClass = "btn btn-sm text-white";
                button.Style["background-color"] = "#FF6B00";
                button.Style["border-color"] = "#FF6B00";
            }
            else
            {
                button.CssClass = "btn btn-sm btn-outline-secondary";
            }
        }
    }
}
