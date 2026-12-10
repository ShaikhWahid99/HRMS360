using System;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using HRMS.Interface;
using HRMS.Services;
using DesignationModel = HRMS.Models.Designation;

namespace HRMS.Controller.Admin
{
    public partial class Designation : System.Web.UI.Page
    {
        IDesignationService service = new DesignationService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindDesignations();
                BindDepartments();
            }
        }

        private void BindDesignations()
        {
            rptDesignation.DataSource = service.GetDesignations();
            rptDesignation.DataBind();
        }

        private void BindDepartments()
        {
            ddlAddDepartment.DataSource = service.GetDepartments();
            ddlAddDepartment.DataTextField = "Name";
            ddlAddDepartment.DataValueField = "DepartmentId";
            ddlAddDepartment.DataBind();

            ddlEditDepartment.DataSource = service.GetDepartments();
            ddlEditDepartment.DataTextField = "Name";
            ddlEditDepartment.DataValueField = "DepartmentId";
            ddlEditDepartment.DataBind();

            ddlAddDepartment.Items.Insert(0, new ListItem("Select Department", ""));
            ddlEditDepartment.Items.Insert(0, new ListItem("Select Department", ""));
        }

        private void ShowMessage(string message, bool success)
        {
            lblMessage.Visible = true;
            lblMessage.Text = message;

            lblMessage.CssClass = success
                ? "alert alert-success d-block"
                : "alert alert-danger d-block";
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAddName.Text))
            {
                ShowMessage("Please enter designation name.", false);
                return;
            }

            if (ddlAddDepartment.SelectedValue == "")
            {
                ShowMessage("Please select a department.", false);
                return;
            }

            if (ddlAddStatus.SelectedValue == "")
            {
                ShowMessage("Please select status.", false);
                return;
            }

            DesignationModel d = new DesignationModel();

            d.Name = txtAddName.Text.Trim();
            d.DepartmentId = Convert.ToInt32(ddlAddDepartment.SelectedValue);
            d.status = ddlAddStatus.SelectedValue;
            d.CreatedBy = Session["UserName"] == null
                ? null : Session["UserName"].ToString();

            try
            {
                service.AddDesignation(d);

                BindDesignations();

                txtAddName.Text = "";
                ddlAddDepartment.SelectedIndex = 0;
                ddlAddStatus.SelectedIndex = 0;

                ShowMessage("Designation added successfully.", true);
            }
            catch (Exception)
            {
                ShowMessage("Unable to add designation. Please try again.", false);
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEditName.Text))
            {
                ShowMessage("Please enter designation name.", false);
                return;
            }

            if (ddlEditDepartment.SelectedValue == "")
            {
                ShowMessage("Please select a department.", false);
                return;
            }

            if (ddlEditStatus.SelectedValue == "")
            {
                ShowMessage("Please select status.", false);
                return;
            }

            DesignationModel d = new DesignationModel();

            d.DesignationId = Convert.ToInt32(hfEditId.Value);
            d.Name = txtEditName.Text.Trim();
            d.DepartmentId = Convert.ToInt32(ddlEditDepartment.SelectedValue);
            d.status = ddlEditStatus.SelectedValue;
            d.ModifiedBy = Session["UserName"] == null
                ? null : Session["UserName"].ToString();

            try
            {
                service.UpdateDesignation(d);

                BindDesignations();

                ShowMessage("Designation updated successfully.", true);
            }
            catch (Exception)
            {
                ShowMessage("Unable to update designation. Please try again.", false);
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(hfDeleteId.Value);

            try
            {
                service.DeleteDesignation(id);

                BindDesignations();

                ShowMessage("Designation deleted successfully.", true);
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    ShowMessage(
                        "This designation is already being used and cannot be deleted.",
                        false
                    );
                }
                else
                {
                    ShowMessage("Unable to delete designation.", false);
                }
            }
        }
    }
}
