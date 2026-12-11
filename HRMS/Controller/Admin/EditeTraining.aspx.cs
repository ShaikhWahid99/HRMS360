
using HRMS.Models;
using HRMS.Services;
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller.Admin
{
    public partial class EditeTraining : System.Web.UI.Page
    {
        TrainingService service = new TrainingService();

        int trainingId;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!int.TryParse(Request.QueryString["id"], out trainingId))
            {
                Response.Redirect("ATrainingList.aspx");
                return;
            }

            if (!IsPostBack)
            {
                BindDropdowns();
                LoadTraining();
            }
        }

        
        private void BindDropdowns()
        {
            ddlTrainer.DataSource = service.GetTrainer();
            ddlTrainer.DataTextField = "TrainerName";
            ddlTrainer.DataValueField = "TrainerId";
            ddlTrainer.DataBind();

            ddlTrainingType.DataSource = service.GetTrainingType();
            ddlTrainingType.DataTextField = "TrainingTypeName";
            ddlTrainingType.DataValueField = "TrainingTypeId";
            ddlTrainingType.DataBind();

            ddlEmployee.DataSource = service.GetEmployee();
            ddlEmployee.DataTextField = "EmployeeName";
            ddlEmployee.DataValueField = "UserId";
            ddlEmployee.DataBind();
        }

       
        private void LoadTraining()
        {
            DataTable dt = service.GetTrainingById(trainingId);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];

                ddlTrainer.SelectedValue =
                    dr["TrainerId"].ToString();

                ddlTrainingType.SelectedValue =
                    dr["TrainingTypeId"].ToString();

                ddlEmployee.SelectedValue =
                    dr["UserId"].ToString();

                txtTrainingCost.Text =
                    dr["TrainingCost"].ToString();

                txtDescription.Text =
                    dr["Description"].ToString();

                ddlStatus.SelectedValue =
                    dr["Status"].ToString();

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

        // Save updated training

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                Training t = new Training();

                t.TrainingId = trainingId;
                t.TrainerId = Convert.ToInt32(ddlTrainer.SelectedValue);
                t.TrainingTypeId = Convert.ToInt32(ddlTrainingType.SelectedValue);
                t.UserId = Convert.ToInt32(ddlEmployee.SelectedValue);

                t.TrainingCost = Convert.ToDecimal(txtTrainingCost.Text);
                t.Description = txtDescription.Text;
                t.Status = ddlStatus.SelectedValue;

                t.StartDate = Convert.ToDateTime(txtStartDate.Text);
                t.EndDate = Convert.ToDateTime(txtEndDate.Text);

                t.ModifiedBy = "Admin";

                int result = service.UpdateTraining(t);

                if (result > 0)
                {
                    Response.Redirect("ATrainingList.aspx");
                }
                else
                {
                    lblMessage.Text = "Training update failed!";
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
            }
        }

    }
}

