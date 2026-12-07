using HRMS.Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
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
                DataTable dt = service.GetTrainingTypes();

                rptTrainingType.DataSource = dt;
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

                int result = service.InsertTrainingType(
                    txtType.Text.Trim(),
                    txtDescription.Text.Trim(),
                    ddlStatus.SelectedValue
                );

                if (result > 0)
                {
                    Response.Redirect("TrainingType.aspx");
                }
                else
                {
                    ShowMessage("Unable to add Training Type.");
                }
            }

            // Edit and Delete events
            protected void rptTrainingType_ItemCommand(object source, RepeaterCommandEventArgs e)
            {
                int id;

                if (!int.TryParse(e.CommandArgument.ToString(), out id))
                {
                    ShowMessage("Invalid Training Type ID.");
                    return;
                }

                if (e.CommandName == "EditTraining")
                {
                    DataTable dt = service.GetTrainingTypeById(id);

                    if (dt.Rows.Count > 0)
                    {
                        hfTrainingTypeId.Value = id.ToString();

                        txtEditType.Text = dt.Rows[0]["TrainingTypeName"].ToString();
                        txtEditDescription.Text = dt.Rows[0]["Description"].ToString();
                        ddlEditStatus.SelectedValue = dt.Rows[0]["Status"].ToString();

                        ScriptManager.RegisterStartupScript(
                            this, GetType(), "EditModal",
                            "var m = new bootstrap.Modal(document.getElementById('edit_training')); m.show();",
                            true
                        );
                    }
                }
                else if (e.CommandName == "DeleteTraining")
                {
                    int result = service.DeleteTrainingType(id);

                    if (result > 0)
                    {
                        Response.Redirect("TrainingType.aspx");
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

                int result = service.UpdateTrainingType(
                    id,
                    txtEditType.Text.Trim(),
                    txtEditDescription.Text.Trim(),
                    ddlEditStatus.SelectedValue
                );

                if (result > 0)
                {
                    Response.Redirect("TrainingType.aspx");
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

