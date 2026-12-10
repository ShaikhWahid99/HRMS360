
using HRMS.Models;
using HRMS.Services;
using System;

namespace HRMS.Controller.Admin
{
    public partial class EditeTrainerType : System.Web.UI.Page
    {
        TrainingTypeService service = new TrainingTypeService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                int id;

                if (int.TryParse(Request.QueryString["id"], out id))
                {
                    LoadTrainingType(id);
                }
                else
                {
                    Response.Redirect("ATrainingType.aspx");
                }
            }
        }

        // LOAD TRAINING TYPE
        private void LoadTrainingType(int id)
        {
            TrainingType t = service.GetTrainingTypeById(id);

            if (t != null)
            {
                hfTrainingTypeId.Value = t.TrainingTypeId.ToString();

                txtEditType.Text = t.TrainingTypeName;

                txtEditDescription.Text = t.Description;

                ddlEditStatus.SelectedValue = t.Status;
            }
            else
            {
                Response.Redirect("ATrainingType.aspx");
            }
        }

        // UPDATE TRAINING TYPE
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            int id;

            if (!int.TryParse(hfTrainingTypeId.Value, out id))
            {
                lblMsg.Text = "Invalid Training Type ID.";
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEditType.Text))
            {
                lblMsg.Text = "Please enter Training Type.";
                return;
            }

            TrainingType t = new TrainingType
            {
                TrainingTypeId = id,
                TrainingTypeName = txtEditType.Text.Trim(),
                Description = txtEditDescription.Text.Trim(),
                Status = ddlEditStatus.SelectedValue
            };

            int result = service.UpdateTrainingType(t);

            if (result > 0)
            {
                Response.Redirect("ATrainingType.aspx");
            }
            else
            {
                lblMsg.Text = "Unable to update Training Type.";
            }
        }

        // CANCEL
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("ATrainingType.aspx");
        }
    }
}
