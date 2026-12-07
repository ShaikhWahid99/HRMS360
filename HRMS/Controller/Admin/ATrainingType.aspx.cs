
using HRMS.Models;
using HRMS.Services;
using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class ATrainingType : System.Web.UI.Page
    {
        TrainingTypeService service = new TrainingTypeService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindTrainingType();
            }
        }

        // Display all training types
        private void BindTrainingType()
        {
            rptTrainingType.DataSource = service.GetTrainingTypes();
            rptTrainingType.DataBind();
        }

        // Add Training Type
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtType.Text))
            {
                ShowMessage("Please enter Training Type.");
                return;
            }

            TrainingType t = new TrainingType
            {
                TrainingTypeName = txtType.Text.Trim(),
                Description = txtDescription.Text.Trim(),
                Status = ddlStatus.SelectedValue
            };

            int result = service.InsertTrainingType(t);

            if (result > 0)
            {
                Response.Redirect("ATrainingType.aspx");
            }
            else
            {
                ShowMessage("Unable to add Training Type.");
            }
        }

        // Edit and Delete events
        protected void rptTrainingType_ItemCommand(
            object source, RepeaterCommandEventArgs e)
        {
            int id;

            if (!int.TryParse(e.CommandArgument.ToString(), out id))
            {
                ShowMessage("Invalid Training Type ID.");
                return;
            }

            if (e.CommandName == "EditTraining")
            {
                TrainingType t = service.GetTrainingTypeById(id);

                if (t != null)
                {
                    hfTrainingTypeId.Value = id.ToString();

                    txtEditType.Text = t.TrainingTypeName;
                    txtEditDescription.Text = t.Description;
                    ddlEditStatus.SelectedValue = t.Status;

                    ScriptManager.RegisterStartupScript(
                        this,
                        GetType(),
                        "EditModal",
                        "var m = new bootstrap.Modal(document.getElementById('edit_training')); m.show();",
                        true
                    );
                }
                else
                {
                    ShowMessage("Training Type not found.");
                }
            }
            else if (e.CommandName == "DeleteTraining")
            {
                int result = service.DeleteTrainingType(id);

                if (result > 0)
                {
                    BindTrainingType();
                }
                else
                {
                    ShowMessage("Unable to delete Training Type.");
                }
            }
        }

        // Update Training Type
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            int id;

            if (!int.TryParse(hfTrainingTypeId.Value, out id))
            {
                ShowMessage("Invalid Training Type ID.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEditType.Text))
            {
                ShowMessage("Please enter Training Type.");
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
                ShowMessage("Unable to update Training Type.");
            }
        }

        // Display message
        private void ShowMessage(string message)
        {
            string safeMessage = HttpUtility.JavaScriptStringEncode(message);

            ScriptManager.RegisterStartupScript(
                this,
                GetType(),
                Guid.NewGuid().ToString(),
                "alert('" + safeMessage + "');",
                true
            );
        }
    }
}
