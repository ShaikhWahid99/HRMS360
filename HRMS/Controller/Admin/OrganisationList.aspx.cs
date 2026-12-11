using System;
using System.Data.SqlClient;
using System.IO;
using System.Web.UI.WebControls;
using HRMS.Interface;
using HRMS.Services;
using OrgModel = HRMS.Models.Organization;

namespace HRMS.Controller.Admin
{
    public partial class OrganisationList : System.Web.UI.Page
    {
        private readonly IOrganizationService orgService = new OrganizationService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ShowListPanel();
                BindGrid();
            }
        }

        private void BindGrid()
        {
            rptOrganizations.DataSource = orgService.GetAllOrganizations();
            rptOrganizations.DataBind();
        }

        private void ShowMessage(string message, bool isSuccess)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = isSuccess ? "alert alert-success d-block" : "alert alert-danger d-block";
            lblMessage.Visible = true;
        }

        private void ShowListPanel()
        {
            pnlList.Visible = true;
            pnlAdd.Visible = false;
            pnlEdit.Visible = false;
        }

        private void ShowAddPanel()
        {
            ClearAddForm();
            pnlList.Visible = false;
            pnlAdd.Visible = true;
            pnlEdit.Visible = false;
        }

        private void ShowEditPanel(int id)
        {
            OrgModel org = orgService.GetOrganizationById(id);
            if (org == null)
            {
                ShowMessage("Organization not found.", false);
                return;
            }

            hfEditId.Value = org.OrganizationId.ToString();
            txtEditName.Text = org.OrganizationName;
            txtEditEmail.Text = org.OrganizationEmail;
            txtEditPhone.Text = org.OrganizationPhone;
            txtEditAddress.Text = org.OrganizationAddress;
            txtEditDescription.Text = org.OrganizationDescription;
            hfCurrentLogo.Value = org.OrganizationLogo ?? "";

            if (!string.IsNullOrWhiteSpace(org.OrganizationLogo))
            {
                imgEditLogo.ImageUrl = ResolveUrl(org.OrganizationLogo);
                imgEditLogo.Visible = true;
            }
            else
            {
                imgEditLogo.Visible = false;
            }

            pnlList.Visible = false;
            pnlAdd.Visible = false;
            pnlEdit.Visible = true;
        }

        private void ClearAddForm()
        {
            txtAddName.Text = "";
            txtAddEmail.Text = "";
            txtAddPhone.Text = "";
            txtAddAddress.Text = "";
            txtAddDescription.Text = "";
        }

        private string SaveLogoFile(FileUpload uploader, string existingPath)
        {
            if (uploader != null && uploader.HasFile)
            {
                string ext = Path.GetExtension(uploader.FileName).ToLower();
                if (ext != ".png" && ext != ".jpg" && ext != ".jpeg")
                {
                    throw new InvalidOperationException("Only PNG, JPG, and JPEG files are allowed for the logo.");
                }

                string folderPath = Server.MapPath("~/Content/uploads/");
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                string fileName = Guid.NewGuid().ToString("N") + ext;
                string fullPath = Path.Combine(folderPath, fileName);
                uploader.SaveAs(fullPath);
                return "~/Content/uploads/" + fileName;
            }

            return existingPath;
        }

        protected void btnShowAdd_Click(object sender, EventArgs e)
        {
            lblMessage.Visible = false;
            ShowAddPanel();
        }

        protected void btnAddSave_Click(object sender, EventArgs e)
        {
            string name = txtAddName.Text.Trim();
            string email = txtAddEmail.Text.Trim();
            string phone = txtAddPhone.Text.Trim();
            string address = txtAddAddress.Text.Trim();
            string description = txtAddDescription.Text.Trim();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(phone) ||
                string.IsNullOrEmpty(address) || string.IsNullOrEmpty(description))
            {
                ShowMessage("Please fill in all required organization fields.", false);
                return;
            }

            try
            {
                string logoPath = SaveLogoFile(fuAddLogo, "");

                OrgModel org = new OrgModel();
                org.OrganizationName = name;
                org.OrganizationEmail = email;
                org.OrganizationPhone = phone;
                org.OrganizationAddress = address;
                org.OrganizationDescription = description;
                org.OrganizationLogo = logoPath;

                if (orgService.AddOrganization(org))
                {
                    ShowListPanel();
                    BindGrid();
                    ShowMessage("Organization added successfully.", true);
                }
                else
                {
                    ShowMessage("Could not add organization.", false);
                }
            }
            catch (InvalidOperationException ex)
            {
                ShowMessage(ex.Message, false);
            }
            catch (SqlException ex)
            {
                ShowMessage("Database error while adding organization: " + ex.Message, false);
            }
        }

        protected void btnCancelToList_Click(object sender, EventArgs e)
        {
            lblMessage.Visible = false;
            ShowListPanel();
            BindGrid();
        }

        protected void rptOrganizations_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditOrg")
            {
                lblMessage.Visible = false;
                ShowEditPanel(id);
            }
            else if (e.CommandName == "DeleteOrg")
            {
                try
                {
                    if (orgService.DeleteOrganization(id))
                    {
                        BindGrid();
                        ShowMessage("Organization deleted successfully.", true);
                    }
                    else
                    {
                        ShowMessage("Organization could not be deleted.", false);
                    }
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 547)
                    {
                        ShowMessage("Cannot delete this organization because it is referenced by other records.", false);
                    }
                    else
                    {
                        ShowMessage("Database error while deleting organization: " + ex.Message, false);
                    }
                }
            }
        }

        protected void btnEditSave_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(hfEditId.Value);
            string name = txtEditName.Text.Trim();
            string email = txtEditEmail.Text.Trim();
            string phone = txtEditPhone.Text.Trim();
            string address = txtEditAddress.Text.Trim();
            string description = txtEditDescription.Text.Trim();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(phone))
            {
                ShowMessage("Organization Name, Email, and Contact are required.", false);
                return;
            }

            try
            {
                string logoPath = SaveLogoFile(fuEditLogo, hfCurrentLogo.Value);

                OrgModel org = new OrgModel();
                org.OrganizationId = id;
                org.OrganizationName = name;
                org.OrganizationEmail = email;
                org.OrganizationPhone = phone;
                org.OrganizationAddress = address;
                org.OrganizationDescription = description;
                org.OrganizationLogo = logoPath;

                if (orgService.UpdateOrganization(org))
                {
                    ShowListPanel();
                    BindGrid();
                    ShowMessage("Organization updated successfully.", true);
                }
                else
                {
                    ShowMessage("Could not update organization.", false);
                }
            }
            catch (InvalidOperationException ex)
            {
                ShowMessage(ex.Message, false);
            }
            catch (SqlException ex)
            {
                ShowMessage("Database error while updating organization: " + ex.Message, false);
            }
        }
    }
}