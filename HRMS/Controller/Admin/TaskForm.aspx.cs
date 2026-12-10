
using HRMS.Interface;
using HRMS.Models;
using HRMS.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class TaskForm : System.Web.UI.Page
    {
        ITaskService taskService = new TaskService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindProjects();

                if (IsEditMode())
                {
                    LoadTask();
                }
            }
        }

        // Check whether this is Add or Edit
        private bool IsEditMode()
        {
            int taskId;
            return int.TryParse(Request.QueryString["TaskId"], out taskId);
        }

        // Load projects into dropdown
        private void BindProjects()
        {
            List<Projects> projects = taskService.GetProjects();

            ddlProject.DataSource = projects;
            ddlProject.DataTextField = "ProjectName";
            ddlProject.DataValueField = "ProjectID";
            ddlProject.DataBind();

            ddlProject.Items.Insert(
                0, new ListItem("-- Select Project --", "")
            );
        }

        // Load members based on selected project
        private void BindMembers(int projectId, List<int> selectedMembers = null)
        {
            cblMembers.Items.Clear();

            List<User> members = taskService.GetProjectMembers(projectId);

            foreach (User user in members)
            {
                ListItem item = new ListItem(
                    user.FirstName + " " + user.LastName,
                    user.UserId.ToString()
                );

                if (selectedMembers != null &&
                    selectedMembers.Contains(user.UserId))
                {
                    item.Selected = true;
                }

                cblMembers.Items.Add(item);
            }

            lblNoMembers.Visible = members.Count == 0;

            if (members.Count == 0)
            {
                lblNoMembers.Text = "No team members found for this project.";
            }
        }

        // Project dropdown changed
        protected void ddlProject_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(ddlProject.SelectedValue))
            {
                int projectId = Convert.ToInt32(ddlProject.SelectedValue);
                BindMembers(projectId);
            }
            else
            {
                cblMembers.Items.Clear();
                lblNoMembers.Visible = true;
                lblNoMembers.Text = "Select a project to load team members.";
            }
        }

        // Load existing task for editing
        private void LoadTask()
        {
            int taskId = Convert.ToInt32(Request.QueryString["TaskId"]);

            Tasks task = taskService.GetTaskById(taskId);

            if (task == null)
            {
                Response.Redirect("TaskList.aspx");
                return;
            }

            lblHeading.Text = "Edit Task";
            btnSave.Text = "Update Task";

            txtTitle.Text = task.Title;
            txtDescription.Text = task.Description;
            txtDeadline.Text = task.Deadline.ToString("yyyy-MM-dd");

            ddlStatus.SelectedValue = task.Status;
            ddlPriority.SelectedValue = task.Priority;

            if (ddlProject.Items.FindByValue(task.ProjectId.ToString()) != null)
            {
                ddlProject.SelectedValue = task.ProjectId.ToString();
            }

            List<int> assignedMembers =
                taskService.GetAssignedMembers(taskId);

            BindMembers(task.ProjectId, assignedMembers);

            ViewState["CurrentFilePath"] = task.FilePath;

            if (!string.IsNullOrEmpty(task.FilePath))
            {
                lblFile.Text = "Current File: " +
                    Path.GetFileName(task.FilePath);
            }
        }

        // Save or update task
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;

            if (string.IsNullOrEmpty(ddlProject.SelectedValue))
            {
                lblMessage.Text = "Please select a project.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            DateTime deadline;

            if (!DateTime.TryParse(txtDeadline.Text, out deadline))
            {
                lblMessage.Text = "Please select a valid deadline.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            try
            {
                string filePath = ViewState["CurrentFilePath"] == null
                    ? null
                    : ViewState["CurrentFilePath"].ToString();

                // Upload attachment if selected
                if (fuAttachment.HasFile)
                {
                    string folderPath = Server.MapPath(
                        "~/Content/uploads/Tasks/"
                    );

                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }

                    string extension =
                        Path.GetExtension(fuAttachment.FileName);

                    string fileName =
                        Guid.NewGuid().ToString() + extension;

                    fuAttachment.SaveAs(
                        Path.Combine(folderPath, fileName)
                    );

                    filePath = "~/Content/uploads/Tasks/" + fileName;
                }

                Tasks task = new Tasks();

                task.ProjectId =
                    Convert.ToInt32(ddlProject.SelectedValue);

                task.Title = txtTitle.Text.Trim();
                task.Description = txtDescription.Text.Trim();
                task.Status = ddlStatus.SelectedValue;
                task.Priority = ddlPriority.SelectedValue;
                task.Deadline = deadline;
                task.FilePath = filePath;

                int taskId;

                if (IsEditMode())
                {
                    taskId = Convert.ToInt32(
                        Request.QueryString["TaskId"]
                    );

                    task.TaskId = taskId;

                    taskService.UpdateTask(task);
                }
                else
                {
                    taskId = taskService.InsertTask(task);
                }

                // Save assigned team members
                List<int> selectedMembers = cblMembers.Items
                    .Cast<ListItem>()
                    .Where(item => item.Selected)
                    .Select(item => Convert.ToInt32(item.Value))
                    .ToList();

                taskService.SaveTaskMembers(taskId, selectedMembers);

                Response.Redirect("TaskList.aspx");
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error: " + ex.Message;
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }
    }
}
