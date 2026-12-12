using System;
using System.Data.SqlClient;
using System.Text;
using System.Web;
using HRMS.Interface;
using HRMS.Services;
using RoleModel = HRMS.Models.Role;

namespace HRMS.Controller.Admin
{
    public partial class Role : System.Web.UI.Page
    {
        IRoleService service = new RoleService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindRoles();
            }
        }

        private void BindRoles()
        {
            rptRole.DataSource = service.GetRoles(
                ddlStatusFilter.SelectedValue,
                ddlSortBy.SelectedValue
            );

            rptRole.DataBind();
        }

        private void ShowMessage(string message, bool success)
        {
            lblMessage.Visible = true;
            lblMessage.Text = message;

            lblMessage.CssClass = success
                ? "alert alert-success d-block"
                : "alert alert-danger d-block";
        }

       
        protected void ddlStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindRoles();
        }

        protected void ddlSortBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindRoles();
        }

    
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAddRoleName.Text))
            {
                ShowMessage("Please enter role name.", false);
                return;
            }

            if (ddlAddStatus.SelectedValue == "")
            {
                ShowMessage("Please select status.", false);
                return;
            }

            RoleModel r = new RoleModel();

            r.RoleName = txtAddRoleName.Text.Trim();
            r.Status = ddlAddStatus.SelectedValue;

            r.CreatedBy = Session["UserName"] == null
                ? null : Session["UserName"].ToString();

            try
            {
                service.AddRole(r);

                BindRoles();

                txtAddRoleName.Text = "";
                ddlAddStatus.SelectedIndex = 0;

                ShowMessage("Role added successfully.", true);
            }
            catch (Exception)
            {
                ShowMessage("Unable to add role. Please try again.", false);
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEditRoleName.Text))
            {
                ShowMessage("Please enter role name.", false);
                return;
            }

            if (ddlEditStatus.SelectedValue == "")
            {
                ShowMessage("Please select status.", false);
                return;
            }

            if (string.IsNullOrWhiteSpace(hfEditId.Value))
            {
                ShowMessage("Invalid role selected.", false);
                return;
            }

            RoleModel r = new RoleModel();

            r.RoleId = Convert.ToInt32(hfEditId.Value);
            r.RoleName = txtEditRoleName.Text.Trim();
            r.Status = ddlEditStatus.SelectedValue;

            r.ModifiedBy = Session["UserName"] == null
                ? null : Session["UserName"].ToString();

            try
            {
                service.UpdateRole(r);

                BindRoles();

                ShowMessage("Role updated successfully.", true);
            }
            catch (Exception)
            {
                ShowMessage("Unable to update role. Please try again.", false);
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(hfDeleteId.Value))
            {
                ShowMessage("Invalid role selected.", false);
                return;
            }

            int id = Convert.ToInt32(hfDeleteId.Value);

            try
            {
                service.DeleteRole(id);

                BindRoles();

                ShowMessage("Role deleted successfully.", true);
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    ShowMessage(
                        "This role is assigned to users and cannot be deleted.",
                        false
                    );
                }
                else
                {
                    ShowMessage("Unable to delete role.", false);
                }
            }
        }

        protected void btnExportExcel_Click(object sender, EventArgs e)
        {
            var roles = service.GetRoles(
                ddlStatusFilter.SelectedValue,
                ddlSortBy.SelectedValue
            );

            StringBuilder csv = new StringBuilder();

            csv.AppendLine("Id,Role Name,Status,CreatedBy,ModifiedBy");

            foreach (RoleModel r in roles)
            {
                csv.AppendLine(
                    CsvValue(r.RoleId.ToString()) + "," +
                    CsvValue(r.RoleName) + "," +
                    CsvValue(r.Status) + "," +
                    CsvValue(r.CreatedBy) + "," +
                    CsvValue(r.ModifiedBy)
                );
            }
            Response.Clear();
            Response.ClearHeaders();

            Response.Buffer = true;
            Response.ContentType = "text/csv";
            Response.ContentEncoding = Encoding.UTF8;
            Response.Charset = "utf-8";

            Response.AddHeader(
                "Content-Disposition",
                "attachment;filename=Roles.csv"
            );

            Response.Write("\uFEFF");
            Response.Write(csv.ToString());

            Response.Flush();
            Response.End();
        }

        private string CsvValue(string value)
        {
            if (value == null)
            {
                value = "";
            }

            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }
    }
}
