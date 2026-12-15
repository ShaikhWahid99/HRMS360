using HRMS.Interface;
using HRMS.Services;
using System;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;

using System.Text;
using iTextSharp.text;
using iTextSharp.text.pdf;
using WebListItem = System.Web.UI.WebControls.ListItem;

using UserModel = HRMS.Models.User;

namespace HRMS.Controller.Admin
{
    public partial class EmpList : System.Web.UI.Page
    {
        IEmployeeService service = new EmployeeService();

        protected void rptEmployees_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "SelectDelete")
            {
                hfDeleteEmployeeId.Value = e.CommandArgument.ToString();

                ClientScript.RegisterStartupScript(
                    GetType(),
                    "ShowDeleteModal",
                    "var modal = new bootstrap.Modal(document.getElementById('delete_modal')); modal.show();",
                    true
                );
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (ScriptManager.GetCurrent(Page) != null)
            {
                ScriptManager.GetCurrent(Page)
                    .RegisterPostBackControl(btnExportExcel);
            }

            if (!IsPostBack)
            {
                LoadDropdowns();
                BindEmployees();
                BindCounts();
            }
        }

        // Load dropdown data
        private void LoadDropdowns()
        {
            ddlAddRole.DataSource = service.GetRoles();
            ddlAddRole.DataTextField = "RoleName";
            ddlAddRole.DataValueField = "RoleId";
            ddlAddRole.DataBind();
            ddlAddRole.Items.Insert(0, new WebListItem("Select Role", ""));

            ddlAddDepartment.DataSource = service.GetDepartments();
            ddlAddDepartment.DataTextField = "Name";
            ddlAddDepartment.DataValueField = "DepartmentId";
            ddlAddDepartment.DataBind();
            ddlAddDepartment.Items.Insert(0, new WebListItem("Select Department", ""));

            ddlAddDesignation.DataSource = service.GetDesignations();
            ddlAddDesignation.DataTextField = "Name";
            ddlAddDesignation.DataValueField = "DesignationId";
            ddlAddDesignation.DataBind();
            ddlAddDesignation.Items.Insert(0, new WebListItem("Select Designation", ""));

            ddlAddManager.DataSource = service.GetManagers();
            ddlAddManager.DataTextField = "FirstName";
            ddlAddManager.DataValueField = "UserId";
            ddlAddManager.DataBind();
            ddlAddManager.Items.Insert(0, new WebListItem("Select Manager", ""));

            ddlEditRole.DataSource = service.GetRoles();
            ddlEditRole.DataTextField = "RoleName";
            ddlEditRole.DataValueField = "RoleId";
            ddlEditRole.DataBind();
            ddlEditRole.Items.Insert(0, new WebListItem("Select Role", ""));

            ddlEditDepartment.DataSource = service.GetDepartments();
            ddlEditDepartment.DataTextField = "Name";
            ddlEditDepartment.DataValueField = "DepartmentId";
            ddlEditDepartment.DataBind();
            ddlEditDepartment.Items.Insert(0, new WebListItem("Select Department", ""));

            ddlEditDesignation.DataSource = service.GetDesignations();
            ddlEditDesignation.DataTextField = "Name";
            ddlEditDesignation.DataValueField = "DesignationId";
            ddlEditDesignation.DataBind();
            ddlEditDesignation.Items.Insert(0, new WebListItem("Select Designation", ""));

            ddlEditManager.DataSource = service.GetManagers();
            ddlEditManager.DataTextField = "FirstName";
            ddlEditManager.DataValueField = "UserId";
            ddlEditManager.DataBind();
            ddlEditManager.Items.Insert(0, new WebListItem("Select Manager", ""));

            ddlDesignationFilter.DataSource = service.GetDesignations();
            ddlDesignationFilter.DataTextField = "Name";
            ddlDesignationFilter.DataValueField = "DesignationId";
            ddlDesignationFilter.DataBind();
            ddlDesignationFilter.Items.Insert(0, new WebListItem("All Designations", ""));
        }

        // Bind employee list
        private void BindEmployees()
        {
            DateTime? startDate = null;
            DateTime? endDate = null;

            if (!string.IsNullOrWhiteSpace(txtDateFilter.Text))
            {
                string[] dates = txtDateFilter.Text.Split('-');

                if (dates.Length == 2)
                {
                    DateTime start;
                    DateTime end;

                    if (DateTime.TryParse(dates[0].Trim(), out start) &&
                        DateTime.TryParse(dates[1].Trim(), out end))
                    {
                        startDate = start;
                        endDate = end;
                    }
                }
            }

            int designationId = 0;

            if (ddlDesignationFilter.SelectedValue != "")
            {
                designationId = Convert.ToInt32(
                    ddlDesignationFilter.SelectedValue
                );
            }

         

            rptEmployees.DataSource = service.GetEmployees(
                startDate,
                endDate,
                designationId,
                ddlStatusFilter.SelectedValue,
                ddlSortBy.SelectedValue
            );

            rptEmployees.DataBind();
        }

        // Bind employee statistics
        private void BindCounts()
        {
            lblTotalEmployees.Text =
                service.GetTotalEmployeeCount().ToString();

            lblActiveEmployees.Text =
                service.GetActiveEmployeeCount().ToString();

            lblInactiveEmployees.Text =
                service.GetInactiveEmployeeCount().ToString();

            lblNewJoiners.Text =
                service.GetNewJoinerCount().ToString();
        }

        // Show message
        private void ShowMessage(string message, bool success)
        {
            lblMessage.Visible = true;
            lblMessage.Text = message;

            lblMessage.CssClass = success
                ? "alert alert-success d-block"
                : "alert alert-danger d-block";
        }

        // Show message inside Add Employee modal
        private void ShowAddMessage(string message, bool success)
        {
            lblAddMessage.Visible = true;
            lblAddMessage.Text = message;

            lblAddMessage.CssClass = success
                ? "alert alert-success d-block mb-3"
                : "alert alert-danger d-block mb-3";

            ClientScript.RegisterStartupScript(
                GetType(),
                "ShowAddEmployeeModal",
                "var modal = new bootstrap.Modal(document.getElementById('add_employee')); modal.show();",
                true
            );
        }

        // Status filter
        protected void ddlStatusFilter_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            BindEmployees();
        }

        // Designation filter
        protected void ddlDesignationFilter_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            BindEmployees();
        }

        // Sort filter
        protected void ddlSortBy_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            BindEmployees();
        }

        // Date filter
        protected void btnDateFilter_Click(object sender, EventArgs e)
        {
            BindEmployees();
        }

        // Add employee
        protected void btnAddEmployee_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                string.IsNullOrWhiteSpace(txtPhone.Text) ||
                string.IsNullOrWhiteSpace(txtAddress.Text) ||
                string.IsNullOrWhiteSpace(txtAbout.Text))
            {
                ShowAddMessage("Please fill all required fields.", false);
                return;
            }

            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                ShowAddMessage("Passwords do not match.", false);
                return;
            }

            if (ddlAddRole.SelectedValue == "" ||
                ddlAddDepartment.SelectedValue == "" ||
                ddlAddDesignation.SelectedValue == "" ||
                ddlAddGender.SelectedValue == "")
            {
                ShowAddMessage("Please select all required dropdown values.", false);
                return;
            }

            if (service.EmailExists(txtEmail.Text.Trim(), 0))
            {
                ShowAddMessage("This email address already exists.", false);
                return;
            }

            string imagePath = "";

            // Upload employee image
            if (fuProfileImage.HasFile)
            {
                string extension = Path.GetExtension(
                    fuProfileImage.FileName
                ).ToLower();

                if (extension != ".jpg" &&
                    extension != ".jpeg" &&
                    extension != ".png")
                {
                    ShowAddMessage("Only JPG, JPEG and PNG images are allowed.", false);
                    return;
                }

                if (fuProfileImage.PostedFile.ContentLength > 4 * 1024 * 1024)
                {
                    ShowAddMessage("Image size must be below 4 MB.", false);
                    return;
                }

                string fileName = Guid.NewGuid().ToString() + extension;

                string folderPath = Server.MapPath("~/Content/uploads/");

                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                fuProfileImage.SaveAs(
                    Path.Combine(folderPath, fileName)
                );

                imagePath = "Content/uploads/" + fileName;
            }

            UserModel u = new UserModel();

            u.FirstName = txtFirstName.Text.Trim();
            u.LastName = txtLastName.Text.Trim();
            u.Email = txtEmail.Text.Trim();

            // Compatible with the current sp_Login comparison
            u.PasswordHash = txtPassword.Text;

            u.PhoneNumber = txtPhone.Text.Trim();
            u.RoleId = Convert.ToInt32(ddlAddRole.SelectedValue);
            u.DepartmentId = Convert.ToInt32(ddlAddDepartment.SelectedValue);
            u.DesignationId = Convert.ToInt32(ddlAddDesignation.SelectedValue);

            DateTime joiningDate;
            DateTime birthDate;

            if (!DateTime.TryParseExact(
                    txtJoiningDate.Text.Trim(),
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out joiningDate) ||
                !DateTime.TryParseExact(
                    txtBirthDate.Text.Trim(),
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out birthDate))
            {
                ShowAddMessage("Please enter valid joining and birth dates.", false);
                return;
            }

            if (birthDate.Date >= DateTime.Today)
            {
                ShowAddMessage("Birth date must be earlier than today.", false);
                return;
            }

            if (joiningDate.Date > DateTime.Today)
            {
                ShowAddMessage("Joining date cannot be in the future.", false);
                return;
            }
            u.DateOfJoining = joiningDate;
            u.DateOfBirth = birthDate;

            u.Gender = ddlAddGender.SelectedValue;
            u.Address = txtAddress.Text.Trim();
            u.AboutEmployee = txtAbout.Text.Trim();
            u.ProfilePicture = imagePath;

            u.ReportingManager = ddlAddManager.SelectedValue == ""
                ? null : ddlAddManager.SelectedItem.Text;

            u.Status = ddlAddStatus.SelectedValue == "" ? "Active" : ddlAddStatus.SelectedValue;

            u.CreatedBy = Session["UserName"] == null
                ? null : Session["UserName"].ToString();

            try
            {
                service.AddEmployee(u);

                BindEmployees();
                BindCounts();

                ShowMessage("Employee added successfully.", true);

                ClearAddForm();
            }
            catch (SqlException ex)
            {
                ShowAddMessage("Database error while adding employee: " +
                    ex.Message, false);
            }
            catch (Exception ex)
            {
                ShowAddMessage("Error while adding employee: " +
                    ex.Message, false);
            }
        }

        // Clear add form
        private void ClearAddForm()
        {
            txtFirstName.Text = "";
            txtLastName.Text = "";
            txtEmail.Text = "";
            txtPassword.Text = "";
            txtConfirmPassword.Text = "";
            txtPhone.Text = "";
            txtJoiningDate.Text = "";
            txtBirthDate.Text = "";
            txtAddress.Text = "";
            txtAbout.Text = "";

            ddlAddRole.SelectedIndex = 0;
            ddlAddDepartment.SelectedIndex = 0;
            ddlAddDesignation.SelectedIndex = 0;
            ddlAddManager.SelectedIndex = 0;
            ddlAddGender.SelectedIndex = 0;
            ddlAddStatus.SelectedIndex = 0;
        }

        // Delete employee
        protected void btnDeleteEmployee_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(hfDeleteEmployeeId.Value))
            {
                ShowMessage("Invalid employee selected.", false);
                return;
            }

            try
            {
                int id = Convert.ToInt32(hfDeleteEmployeeId.Value);

                service.DeleteEmployee(id);

                BindEmployees();
                BindCounts();

                ShowMessage("Employee deleted successfully.", true);
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    ShowMessage(
                        "This employee is referenced by other records and cannot be deleted.",
                        false
                    );
                }
                else
                {
                    ShowMessage("Unable to delete employee.", false);
                }
            }
        }

        // Export employee list as Excel-compatible CSV
        protected void btnExportExcel_Click(object sender, EventArgs e)
        {
            DateTime? startDate = null;
            DateTime? endDate = null;

            if (!string.IsNullOrWhiteSpace(txtDateFilter.Text))
            {
                string[] dates = txtDateFilter.Text.Split('-');

                if (dates.Length == 2)
                {
                    DateTime start;
                    DateTime end;

                    if (DateTime.TryParse(dates[0].Trim(), out start) &&
                        DateTime.TryParse(dates[1].Trim(), out end))
                    {
                        startDate = start;
                        endDate = end;
                    }
                }
            }

            int designationId = 0;

            if (ddlDesignationFilter.SelectedValue != "")
            {
                designationId = Convert.ToInt32(
                    ddlDesignationFilter.SelectedValue
                );
            }

            var employees = service.GetEmployees(
                startDate,
                endDate,
                designationId,
                ddlStatusFilter.SelectedValue,
                ddlSortBy.SelectedValue
            );

            StringBuilder csv = new StringBuilder();

            csv.AppendLine(
                "Employee ID,Name,Email,Phone,Designation,Joining Date,Status"
            );

            foreach (UserModel u in employees)
            {
                csv.AppendLine(
                    CsvValue(u.UserId.ToString()) + "," +
                    CsvValue(u.FirstName + " " + u.LastName) + "," +
                    CsvValue(u.Email) + "," +
                    CsvValue(u.PhoneNumber) + "," +
                    CsvValue(u.DesignationName) + "," +
                    CsvValue(u.DateOfJoining.ToString("dd-MM-yyyy")) + "," +
                    CsvValue(u.Status)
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
                "attachment;filename=Employees.csv"
            );

            Response.Write("\uFEFF");
            Response.Write(csv.ToString());

            Response.Flush();
            Response.End();
        }

        // Format CSV values
        private string CsvValue(string value)
        {
            if (value == null)
            {
                value = "";
            }

            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        // Export employee list as PDF
        protected void btnExportPDF_Click(object sender, EventArgs e)
        {
            DateTime? startDate = null;
            DateTime? endDate = null;

            if (!string.IsNullOrWhiteSpace(txtDateFilter.Text))
            {
                string[] dates = txtDateFilter.Text.Split('-');

                if (dates.Length == 2)
                {
                    DateTime start;
                    DateTime end;

                    if (DateTime.TryParse(dates[0].Trim(), out start) &&
                        DateTime.TryParse(dates[1].Trim(), out end))
                    {
                        startDate = start;
                        endDate = end;
                    }
                }
            }

            int designationId = 0;

            if (ddlDesignationFilter.SelectedValue != "")
            {
                designationId = Convert.ToInt32(
                    ddlDesignationFilter.SelectedValue
                );
            }

            var employees = service.GetEmployees(
                startDate,
                endDate,
                designationId,
                ddlStatusFilter.SelectedValue,
                ddlSortBy.SelectedValue
            );

            using (MemoryStream ms = new MemoryStream())
            {
                Document document = new Document(
                    PageSize.A4.Rotate(),
                    20, 20, 20, 20
                );

                PdfWriter.GetInstance(document, ms);

                document.Open();

                // Heading
                Paragraph heading = new Paragraph(
                    "Employee List",
                    FontFactory.GetFont(
                        FontFactory.HELVETICA_BOLD, 18
                    )
                );

                heading.Alignment = Element.ALIGN_CENTER;

                document.Add(heading);

                document.Add(new Paragraph(
                    "Generated on: " +
                    DateTime.Now.ToString("dd-MM-yyyy")
                ));

                document.Add(new Paragraph(" "));

                // Employee table
                PdfPTable table = new PdfPTable(7);

                table.WidthPercentage = 100;

                string[] headers =
                {
            "Employee ID",
            "Name",
            "Email",
            "Phone",
            "Designation",
            "Joining Date",
            "Status"
        };

                // Table headings
                foreach (string header in headers)
                {
                    PdfPCell cell = new PdfPCell(
                        new Phrase(
                            header,
                            FontFactory.GetFont(
                                FontFactory.HELVETICA_BOLD, 10
                            )
                        )
                    );

                    cell.BackgroundColor = BaseColor.LIGHT_GRAY;
                    cell.Padding = 5;

                    table.AddCell(cell);
                }

                // Employee records
                foreach (UserModel u in employees)
                {
                    table.AddCell(u.UserId.ToString());

                    table.AddCell(
                        u.FirstName + " " + u.LastName
                    );

                    table.AddCell(u.Email ?? "");

                    table.AddCell(u.PhoneNumber ?? "");

                    table.AddCell(u.DesignationName ?? "");

                    table.AddCell(
                        u.DateOfJoining.ToString("dd-MM-yyyy")
                    );

                    table.AddCell(u.Status ?? "");
                }

                document.Add(table);

                document.Close();

                byte[] pdfBytes = ms.ToArray();

                Response.Clear();

                Response.ContentType = "application/pdf";

                Response.AddHeader(
                    "Content-Disposition",
                    "attachment;filename=Employees.pdf"
                );

                Response.BinaryWrite(pdfBytes);

                Context.ApplicationInstance.CompleteRequest();
            }
        }


        // Show message inside Edit Employee modal
        private void ShowEditMessage(string message)
        {
            lblEditMessage.Visible = true;
            lblEditMessage.Text = message;

            ClientScript.RegisterStartupScript(
                GetType(),
                "ShowEditEmployeeModal",
                "var modal = new bootstrap.Modal(document.getElementById('edit_employee')); modal.show();",
                true
            );
        }

        // Save edited employee
        protected void btnSaveEmployee_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(hfEditId.Value))
            {
                ShowMessage("Invalid employee selected.", false);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEditFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtEditLastName.Text) ||
                string.IsNullOrWhiteSpace(txtEditEmail.Text) ||
                string.IsNullOrWhiteSpace(txtEditPhone.Text) ||
                string.IsNullOrWhiteSpace(txtEditAddress.Text) ||
                string.IsNullOrWhiteSpace(txtEditAbout.Text))
            {
                ShowEditMessage("Please fill all required fields.");
                return;
            }

            if (ddlEditRole.SelectedValue == "" ||
                ddlEditDepartment.SelectedValue == "" ||
                ddlEditDesignation.SelectedValue == "" ||
                ddlEditGender.SelectedValue == "" ||
                ddlEditStatus.SelectedValue == "")
            {
                ShowEditMessage("Please select all required dropdown values.");
                return;
            }

            int id = Convert.ToInt32(hfEditId.Value);

            if (service.EmailExists(txtEditEmail.Text.Trim(), id))
            {
                ShowEditMessage("This email address already exists.");
                return;
            }

            DateTime joiningDate;
            DateTime birthDate;

            if (!DateTime.TryParseExact(txtEditJoiningDate.Text.Trim(), "yyyy-MM-dd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out joiningDate) ||
                !DateTime.TryParseExact(txtEditBirthDate.Text.Trim(), "yyyy-MM-dd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out birthDate))
            {
                ShowEditMessage("Please enter valid joining and birth dates.");
                return;
            }

            UserModel u = new UserModel();
            u.UserId = id;
            u.FirstName = txtEditFirstName.Text.Trim();
            u.LastName = txtEditLastName.Text.Trim();
            u.Email = txtEditEmail.Text.Trim();
            u.PhoneNumber = txtEditPhone.Text.Trim();
            u.RoleId = Convert.ToInt32(ddlEditRole.SelectedValue);
            u.DepartmentId = Convert.ToInt32(ddlEditDepartment.SelectedValue);
            u.DesignationId = Convert.ToInt32(ddlEditDesignation.SelectedValue);
            u.ReportingManager = ddlEditManager.SelectedValue == ""
                ? null : ddlEditManager.SelectedItem.Text;
            u.DateOfJoining = joiningDate;
            u.DateOfBirth = birthDate;
            u.Gender = ddlEditGender.SelectedValue;
            u.Address = txtEditAddress.Text.Trim();
            u.AboutEmployee = txtEditAbout.Text.Trim();
            u.Status = ddlEditStatus.SelectedValue;
            u.ModifiedBy = Session["UserName"] == null
                ? "" : Session["UserName"].ToString();

            try
            {
                service.UpdateEmployee(u);

                BindEmployees();
                BindCounts();

                ShowMessage("Employee updated successfully.", true);
            }
            catch (SqlException ex)
            {
                ShowEditMessage("Database error while updating employee: " + ex.Message);
            }
        }
    }
}
