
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

        // DISPLAY TRAINING TYPES

        private void BindTrainingType()
        {
            string search = txtSearch.Text.Trim();
            string sort = ddlSort.SelectedValue;

            rptTrainingType.DataSource =
                service.GetTrainingTypes(search, sort);

            rptTrainingType.DataBind();
        }


        // SEARCH TRAINING TYPE

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindTrainingType();
        }


        // SORT TRAINING TYPES

        protected void ddlSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindTrainingType();
        }


        // ADD TRAINING TYPE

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


        // DELETE TRAINING TYPE

        protected void rptTrainingType_ItemCommand(
            object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "DeleteTraining")
            {
                int id;

                if (!int.TryParse(
                    Convert.ToString(e.CommandArgument), out id))
                {
                    ShowMessage("Invalid Training Type ID.");
                    return;
                }

                int result = service.DeleteTrainingType(id);

                if (result > 0)
                {
                    BindTrainingType();
                    ShowMessage("Training Type deleted successfully.");
                }
                else
                {
                    ShowMessage("Unable to delete Training Type.");
                }
            }
        }


        // SHOW MESSAGE

        private void ShowMessage(string message)
        {
            string safeMessage =
                HttpUtility.JavaScriptStringEncode(message);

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
