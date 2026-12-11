
using System;
using System.Data;
using System.Web.UI.WebControls;
using HRMS.Models;
using HRMS.Services;

namespace HRMS.Controller.Admin
{
    public partial class AddTraining : System.Web.UI.Page
    {
        TrainingService service = new TrainingService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindTrainer();
                BindTrainingType();
                BindEmployee();

                if (Request.QueryString["id"] != null)
                {
                    int id;

                    if (int.TryParse(Request.QueryString["id"], out id))
                    {
                        LoadTraining(id);

                        lblHeading.Text = "Update Training";
                        btnSubmit.Text = "Update";
                    }
                    else
                    {
                        Response.Redirect("ATrainingList.aspx");
                    }
                }
            }
        }

        // Bind Trainer dropdown
        private void BindTrainer()
        {
            ddlTrainer.DataSource = service.GetTrainer();
            ddlTrainer.DataTextField = "TrainerName";
            ddlTrainer.DataValueField = "TrainerId";
            ddlTrainer.DataBind();

            ddlTrainer.Items.Insert(0,
                new ListItem("-- Select Trainer --", "0"));
        }

        // Bind Training Type dropdown
        private void BindTrainingType()
        {
            ddlTrainingType.DataSource = service.GetTrainingType();
            ddlTrainingType.DataTextField = "TrainingTypeName";
            ddlTrainingType.DataValueField = "TrainingTypeId";
            ddlTrainingType.DataBind();

            ddlTrainingType.Items.Insert(0,
                new ListItem("-- Select Training Type --", "0"));
        }

        // Bind Employee dropdown
        private void BindEmployee()
        {
            ddlEmployee.DataSource = service.GetEmployee();
            ddlEmployee.DataTextField = "EmployeeName";
            ddlEmployee.DataValueField = "UserId";
            ddlEmployee.DataBind();

            ddlEmployee.Items.Insert(0,
                new ListItem("-- Select Employee --", "0"));
        }

        // Load existing training for update
        private void LoadTraining(int id)
        {
            DataTable dt = service.GetTrainingById(id);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];

                SetDropdownValue(ddlTrainer,
                    dr["TrainerId"].ToString());

                SetDropdownValue(ddlTrainingType,
                    dr["TrainingTypeId"].ToString());

                SetDropdownValue(ddlEmployee,
                    dr["UserId"].ToString());

                txtTrainingCost.Text =
                    dr["TrainingCost"].ToString();

                txtDescription.Text =
                    dr["Description"] == DBNull.Value
                    ? ""
                    : dr["Description"].ToString();

                SetDropdownValue(ddlStatus,
                    dr["Status"].ToString());

                txtStartDate.Text =
                    Convert.ToDateTime(dr["StartDate"])
                    .ToString("yyyy-MM-dd");

                txtEndDate.Text =
                    Convert.ToDateTime(dr["EndDate"])
                    .ToString("yyyy-MM-dd");
            }
            else
            {
                Response.Redirect("ATrainingList.aspx");
            }
        }

        // Safely select dropdown value
        private void SetDropdownValue(
            DropDownList ddl, string value)
        {
            ListItem item = ddl.Items.FindByValue(value);

            if (item != null)
            {
                ddl.SelectedValue = value;
            }
        }

        // Submit / Update Training
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";

            int trainerId;
            int trainingTypeId;
            int userId;

            decimal cost;

            DateTime startDate;
            DateTime endDate;

            // Trainer validation
            if (!int.TryParse(
                ddlTrainer.SelectedValue, out trainerId) ||
                trainerId <= 0)
            {
                lblMessage.Text = "Please select Trainer.";
                return;
            }

            // Training Type validation
            if (!int.TryParse(
                ddlTrainingType.SelectedValue, out trainingTypeId) ||
                trainingTypeId <= 0)
            {
                lblMessage.Text = "Please select Training Type.";
                return;
            }

            // Employee validation
            if (!int.TryParse(
                ddlEmployee.SelectedValue, out userId) ||
                userId <= 0)
            {
                lblMessage.Text = "Please select Employee.";
                return;
            }

            // Cost validation
            if (!decimal.TryParse(txtTrainingCost.Text, out cost)
                || cost < 0)
            {
                lblMessage.Text = "Please enter valid Training Cost.";
                return;
            }

            // Start Date validation
            if (!DateTime.TryParse(
                txtStartDate.Text, out startDate))
            {
                lblMessage.Text = "Please select Start Date.";
                return;
            }

            // End Date validation
            if (!DateTime.TryParse(
                txtEndDate.Text, out endDate))
            {
                lblMessage.Text = "Please select End Date.";
                return;
            }

            // Date validation
            if (endDate < startDate)
            {
                lblMessage.Text =
                    "End Date cannot be before Start Date.";
                return;
            }

            // Create Training Model
            Training t = new Training();

            t.TrainerId = trainerId;
            t.TrainingTypeId = trainingTypeId;
            t.UserId = userId;
            t.TrainingCost = cost;
            t.Description = txtDescription.Text.Trim();
            t.Status = ddlStatus.SelectedValue;
            t.StartDate = startDate;
            t.EndDate = endDate;

            // Current user
            string currentUser = "admin";

            if (Session["UserName"] != null)
            {
                currentUser = Session["UserName"].ToString();
            }

            int result = 0;

            // Update existing training
            if (Request.QueryString["id"] != null)
            {
                int id;

                if (!int.TryParse(
                    Request.QueryString["id"], out id))
                {
                    lblMessage.Text = "Invalid Training ID.";
                    return;
                }

                t.TrainingId = id;
                t.ModifiedBy = currentUser;

                result = service.UpdateTraining(t);
            }
            else
            {
                // Insert new training
                t.CreatedBy = currentUser;

                result = service.InsertTraining(t);
            }

            // Result
            if (result > 0)
            {
                Response.Redirect("~/Controller/Admin/ATrainingList.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            else
            {
                lblMessage.Text = "Training operation failed.";
            }
        }
    }
}
