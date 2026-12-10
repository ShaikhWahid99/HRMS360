
using HRMS.Models;
using HRMS.Services;
using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class ProjectList : System.Web.UI.Page
    {
        ProjectService projectService = new ProjectService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindTeamMembers();
                BindProjects();
            }
        }

        private void BindTeamMembers()
        {
            cblTeamMembers.DataSource = projectService.GetTeamMembers();
            cblTeamMembers.DataBind();
        }

        private void BindProjects()
        {
            var projects = projectService.GetProjects();

            gvProjects.DataSource = projects;
            gvProjects.DataBind();

            rptProjects.DataSource = projects;
            rptProjects.DataBind();
        }

        protected void btnAddProject_Click(object sender, EventArgs e)
        {
            ClearFields();

            lblModalTitle.Text = "Add Project";
            btnSaveProject.Text = "Save Project";

            ScriptManager.RegisterStartupScript(
                this, GetType(), "ShowModal",
                "bootstrap.Modal.getOrCreateInstance(document.getElementById('addProjectModal')).show();",
                true);
        }

        protected void btnSaveProject_Click(object sender, EventArgs e)
        {
            Projects project = new Projects();

            project.ProjectName = txtProjectName.Text;
            project.Description = txtDescription.Text;
            project.Leader = txtLeader.Text;

            List<string> selectedMembers = new List<string>();

            foreach (ListItem item in cblTeamMembers.Items)
            {
                if (item.Selected)
                    selectedMembers.Add(item.Text);
            }

            project.Team = string.Join(", ", selectedMembers);

            if (txtDeadline.Text != "")
                project.Deadline = DateTime.Parse(txtDeadline.Text);

            project.Priority = ddlPriority.SelectedValue;
            project.Status = ddlStatus.SelectedValue;

            project.CompletedTasks = int.Parse(txtCompletedTasks.Text);
            project.TotalTasks = int.Parse(txtTotalTasks.Text);

            if (hfProjectID.Value != "")
            {
                project.ProjectID = int.Parse(hfProjectID.Value);
                projectService.UpdateProject(project);
            }
            else
            {
                projectService.InsertProject(project);
            }

            ClearFields();
            BindProjects();
        }

        protected void gvProjects_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int projectID = int.Parse(e.CommandArgument.ToString());

            if (e.CommandName == "EditProject")
            {
                var projects = projectService.GetProjects();

                foreach (Projects project in projects)
                {
                    if (project.ProjectID == projectID)
                    {
                        hfProjectID.Value = project.ProjectID.ToString();

                        txtProjectName.Text = project.ProjectName;
                        txtDescription.Text = project.Description;
                        txtLeader.Text = project.Leader;

                        foreach (ListItem item in cblTeamMembers.Items)
                        {
                            item.Selected = false;

                            string[] savedMembers = (project.Team ?? "").Split(',');

                            foreach (string member in savedMembers)
                            {
                                if (item.Text.Trim().Equals(member.Trim(),
                                    StringComparison.OrdinalIgnoreCase))
                                {
                                    item.Selected = true;
                                }
                            }
                        }

                        txtDeadline.Text = project.Deadline.HasValue
                            ? project.Deadline.Value.ToString("yyyy-MM-dd")
                            : "";

                        ddlPriority.SelectedValue = project.Priority;
                        ddlStatus.SelectedValue = project.Status;

                        txtCompletedTasks.Text = project.CompletedTasks.ToString();
                        txtTotalTasks.Text = project.TotalTasks.ToString();

                        lblModalTitle.Text = "Edit Project";
                        btnSaveProject.Text = "Update Project";

                        ScriptManager.RegisterStartupScript(
                            this, GetType(), "ShowEditModal",
                            "bootstrap.Modal.getOrCreateInstance(document.getElementById('addProjectModal')).show();",
                            true);

                        break;
                    }
                }
            }
            else if (e.CommandName == "DeleteProject")
            {
                projectService.DeleteProject(projectID);
                BindProjects();
            }
        }

        protected void txtSearch_TextChanged(object sender, EventArgs e)
        {
            BindFilteredProjects();
        }

        protected void ddlFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindFilteredProjects();
        }

        private void BindFilteredProjects()
        {
            var projects = projectService.GetProjects();

            string search = txtSearch.Text.ToLower();
            string priority = ddlFilterPriority.SelectedValue;
            string status = ddlFilterStatus.SelectedValue;

            var filteredProjects = projects.FindAll(p =>
                (
                    (p.ProjectName ?? "").ToLower().Contains(search) ||
                    (p.Leader ?? "").ToLower().Contains(search) ||
                    (p.Team ?? "").ToLower().Contains(search) ||
                    (p.Status ?? "").ToLower().Contains(search) ||
                    (p.Priority ?? "").ToLower().Contains(search)
                ) &&
                (priority == "" || p.Priority == priority) &&
                (status == "" || p.Status == status)
            );

            gvProjects.DataSource = filteredProjects;
            gvProjects.DataBind();

            rptProjects.DataSource = filteredProjects;
            rptProjects.DataBind();
        }

        private void ClearFields()
        {
            hfProjectID.Value = "";

            txtProjectName.Text = "";
            txtDescription.Text = "";
            txtLeader.Text = "";
            txtDeadline.Text = "";

            foreach (ListItem item in cblTeamMembers.Items)
                item.Selected = false;

            ddlPriority.SelectedIndex = 0;
            ddlStatus.SelectedIndex = 0;

            txtCompletedTasks.Text = "0";
            txtTotalTasks.Text = "0";
        }
    }
}
