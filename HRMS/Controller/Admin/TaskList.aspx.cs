
using HRMS.Interface;
using HRMS.Models;
using HRMS.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class TaskList : System.Web.UI.Page
    {
        ITaskService taskService = new TaskService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindTasks();
            }
        }

        // Display all tasks
        private void BindTasks()
        {
            List<Tasks> tasks = taskService.GetTasks();

            // Priority filter
            if (ddlPriority.SelectedValue != "All")
            {
                tasks = tasks.Where(t =>
                    t.Priority == ddlPriority.SelectedValue).ToList();
            }

            // Deadline filter
            if (!string.IsNullOrEmpty(txtDueDate.Text))
            {
                DateTime selectedDate;

                if (DateTime.TryParse(txtDueDate.Text, out selectedDate))
                {
                    tasks = tasks.Where(t =>
                        t.Deadline.Date == selectedDate.Date).ToList();
                }
            }

            gvTasks.DataSource = tasks;
            gvTasks.DataBind();
        }

        // Add Task button
        protected void btnAddTask_Click(object sender, EventArgs e)
        {
            Response.Redirect("TaskForm.aspx");
        }

        // Priority and date filters
        protected void FilterTasks(object sender, EventArgs e)
        {
            BindTasks();
        }

        // Edit and Delete buttons
        protected void gvTasks_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int taskId;

            if (!int.TryParse(e.CommandArgument.ToString(), out taskId))
                return;

            if (e.CommandName == "EditTask")
            {
                Response.Redirect("TaskForm.aspx?TaskId=" + taskId);
            }
            else if (e.CommandName == "DeleteTask")
            {
                taskService.DeleteTask(taskId);

                BindTasks();
            }
        }
    }
}
