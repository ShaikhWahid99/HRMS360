
using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using HRMS.Models;
using HRMS.Services;

namespace HRMS.Controller.Manager
{
    public partial class TaskBoardForm : System.Web.UI.Page
    {
        TaskBoardService service = new TaskBoardService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadProjects();
            }
        }

        private void LoadProjects()
        {
            ddlProject.DataSource = service.GetProjects();
            ddlProject.DataTextField = "ProjectName";
            ddlProject.DataValueField = "ProjectID";
            ddlProject.DataBind();

            ddlProject.Items.Insert(0,
                new ListItem("-- Select Project --", ""));
        }

        protected void ddlProject_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlTask.Items.Clear();

            if (!string.IsNullOrEmpty(ddlProject.SelectedValue))
            {
                int projectId = Convert.ToInt32(ddlProject.SelectedValue);

                ddlTask.DataSource = service.GetTasksByProject(projectId);
                ddlTask.DataTextField = "Title";
                ddlTask.DataValueField = "TaskId";
                ddlTask.DataBind();
            }

            ddlTask.Items.Insert(0,
                new ListItem("-- Select Task --", ""));
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (ddlProject.SelectedValue == "" ||
                ddlTask.SelectedValue == "" ||
                txtPercentage.Text == "" ||
                txtDueDate.Text == "")
            {
                lblMessage.Text = "Please fill all fields.";
                return;
            }

            TaskBoards board = new TaskBoards
            {
                ProjectId = Convert.ToInt32(ddlProject.SelectedValue),
                TaskId = Convert.ToInt32(ddlTask.SelectedValue),
                Percentage = Convert.ToInt32(txtPercentage.Text),
                DueDate = Convert.ToDateTime(txtDueDate.Text)
            };

            service.InsertTaskBoard(board);

            Response.Redirect("TaskBoard.aspx");
        }
    }
}
