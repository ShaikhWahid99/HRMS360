using System;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Web.UI.WebControls;
using HRMS.Interface;
using HRMS.Services;
using UserModel = HRMS.Models.User;

namespace HRMS.Controller.Admin
{
    public partial class EmployeeGrid : System.Web.UI.Page
    {
        IEmployeeService service = new EmployeeService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDropdowns();
                BindEmployees();

                if (Request.QueryString["msg"] == "added")
                {
                    ShowMessage("Employee added successfully.", true);
                }
            }
        }

        private void LoadDropdowns()
        {
            ddlRole.DataSource = service.GetRoles();
            ddlRole.DataTextField = "RoleName";
            ddlRole.DataValueField = "RoleId";
            ddlRole.DataBind();
            ddlRole.Items.Insert(0, new ListItem("-- Select Role --", ""));

            ddlDepartment.DataSource = service.GetDepartments();
            ddlDepartment.DataTextField = "Name";
            ddlDepartment.DataValueField = "DepartmentId";
            ddlDepartment.DataBind();
            ddlDepartment.Items.Insert(0, new ListItem("-- Select Department --", ""));

            ddlDesignation.DataSource = service.GetDesignations();
            ddlDesignation.DataTextField = "Name";
            ddlDesignation.DataValueField = "DesignationId";
            ddlDesignation.DataBind();
            ddlDesignation.Items.Insert(0, new ListItem("-- Select Designation --", ""));

            ddlManager.DataSource = service.GetManagers();
            ddlManager.DataTextField = "FirstName";
            ddlManager.DataValueField = "UserId";
            ddlManager.DataBind();
            ddlManager.Items.Insert(0, new ListItem("-- Select Manager --", ""));
        }

        private void BindEmployees()
        {
            rptEmployees.DataSource = service.GetEmployees(null, null, 0, "", "");
            rptEmployees.DataBind();
        }

        private void ShowMessage(string message, bool isSuccess)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = isSuccess ? "alert alert-success d-block" : "alert alert-danger d-block";
            lblMessage.Visible = true;
        }

        // ---------- Add employee ----------
        protected void btnSave_Click(object sender, EventArgs e)
        {
            // 1. Required fields
            if (txtFirstName.Text.Trim() == "" || txtEmail.Text.Trim() == "" || txtPassword.Text == "" ||
                txtPhone.Text.Trim() == "" || txtAddress.Text.Trim() == "" || txtAbout.Text.Trim() == "")
            {
                ShowAddError("Please fill all the fields marked with *.");
                return;
            }

            if (ddlRole.SelectedValue == "")
            {
                ShowAddError("Please select a role.");
                return;
            }

            // 2. Dates
            string[] formats = { "dd/MM/yyyy", "dd-MM-yyyy" };
            DateTime joiningDate;
            DateTime birthDate;
            if (!DateTime.TryParseExact(txtJoiningDate.Text.Trim(), formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out joiningDate) ||
                !DateTime.TryParseExact(txtBirthDate.Text.Trim(), formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out birthDate))
            {
                ShowAddError("Please enter valid joining and birth dates.");
                return;
            }

            // 3. Email must be new
            if (service.EmailExists(txtEmail.Text.Trim(), 0))
            {
                ShowAddError("This email address already exists.");
                return;
            }

            // 4. Profile image (optional)
            string imagePath = "";
            if (fuProfileImage.HasFile)
            {
                string extension = Path.GetExtension(fuProfileImage.FileName).ToLower();
                if (extension != ".jpg" && extension != ".jpeg" && extension != ".png")
                {
                    ShowAddError("Only JPG, JPEG and PNG images are allowed.");
                    return;
                }
                if (fuProfileImage.PostedFile.ContentLength > 4 * 1024 * 1024)
                {
                    ShowAddError("Image size must be below 4 MB.");
                    return;
                }

                string fileName = Guid.NewGuid().ToString("N") + extension;
                string folderPath = Server.MapPath("~/Content/uploads/");
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }
                fuProfileImage.SaveAs(Path.Combine(folderPath, fileName));
                imagePath = "Content/uploads/" + fileName;
            }

            // 5. Fill the model and save
            UserModel u = new UserModel();
            u.FirstName = txtFirstName.Text.Trim();
            u.LastName = txtLastName.Text.Trim();
            u.Email = txtEmail.Text.Trim();
            u.PasswordHash = txtPassword.Text;
            u.PhoneNumber = txtPhone.Text.Trim();
            u.RoleId = Convert.ToInt32(ddlRole.SelectedValue);

            if (ddlDepartment.SelectedValue != "")
                u.DepartmentId = Convert.ToInt32(ddlDepartment.SelectedValue);
            if (ddlDesignation.SelectedValue != "")
                u.DesignationId = Convert.ToInt32(ddlDesignation.SelectedValue);

            u.DateOfJoining = joiningDate;
            u.DateOfBirth = birthDate;
            u.Gender = ddlGender.SelectedValue;
            u.Address = txtAddress.Text.Trim();
            u.AboutEmployee = txtAbout.Text.Trim();
            u.ProfilePicture = imagePath;
            u.ReportingManager = ddlManager.SelectedValue == "" ? null : ddlManager.SelectedItem.Text;
            u.Status = ddlStatus.SelectedValue == "" ? "Active" : ddlStatus.SelectedValue;
            u.CreatedBy = Session["UserName"] == null ? null : Session["UserName"].ToString();

            try
            {
                service.AddEmployee(u);
                Response.Redirect("EmployeeGrid.aspx?msg=added", false);
                Context.ApplicationInstance.CompleteRequest();
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (SqlException ex)
            {
                ShowAddError("Database error while adding employee: " + ex.Message);
            }
        }

        // ---------- Delete employee ----------
        //protected void btnDelete_Click(object sender, EventArgs e)
        //{
        //    if (hfDeleteId.Value == "")
        //    {
        //        ShowMessage("Invalid employee selected.", false);
        //        return;
        //    }

        //    try
        //    {
        //        service.DeleteEmployee(Convert.ToInt32(hfDeleteId.Value));
        //        BindEmployees();
        //        ShowMessage("Employee deleted successfully.", true);
        //    }
        //    catch (SqlException ex)
        //    {
        //        if (ex.Number == 547)
        //        {
        //            ShowMessage("This employee is referenced by other records (attendance, leave, etc.), so it cannot be deleted. Mark the employee Inactive instead.", false);
        //        }
        //        else
        //        {
        //            ShowMessage("Unable to delete employee.", false);
        //        }
        //    }
        //}

        private void ShowAddError(string message)
        {
            lblAddMessage.Text = message;
            lblAddMessage.Visible = true;

            ClientScript.RegisterStartupScript(GetType(), "ReopenAddModal",
                "window.addEventListener('load', function () { new bootstrap.Modal(document.getElementById('add_employee')).show(); });",
                true);
        }
    }
}