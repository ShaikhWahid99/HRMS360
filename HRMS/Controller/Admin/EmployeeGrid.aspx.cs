using HRMS.Interface;
using HRMS.Services;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using UserModel = HRMS.Models.User;
using WebListItem = System.Web.UI.WebControls.ListItem;

namespace HRMS.Controller.Admin
{
    public partial class EmployeeGrid : System.Web.UI.Page
    {
        IEmployeeService service = new EmployeeService();

        protected void Page_Load(object sender, EventArgs e)
        {
            // Export button must do a full postback (needed for file download)
            if (ScriptManager.GetCurrent(Page) != null)
            {
                ScriptManager.GetCurrent(Page).RegisterPostBackControl(btnExportExcel);
                ScriptManager.GetCurrent(Page).RegisterPostBackControl(btnExportPDF);
                ScriptManager.GetCurrent(Page).RegisterPostBackControl(btnSave);
            }

            // Load data only the first time the page opens
            if (!IsPostBack)
            {
                LoadDropdowns();
                BindEmployees();
                BindCounts();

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
            ddlRole.Items.Insert(0, new WebListItem("-- Select Role --", "")
);

            ddlDepartment.DataSource = service.GetDepartments();
            ddlDepartment.DataTextField = "Name";
            ddlDepartment.DataValueField = "DepartmentId";
            ddlDepartment.DataBind();
            ddlDepartment.Items.Insert(0, new WebListItem("-- Select Department --", "")
);

            ddlDesignation.DataSource = service.GetDesignations();
            ddlDesignation.DataTextField = "Name";
            ddlDesignation.DataValueField = "DesignationId";
            ddlDesignation.DataBind();
            ddlDesignation.Items.Insert(0, new WebListItem("-- Select Designation --", "")
);

            ddlManager.DataSource = service.GetManagers();
            ddlManager.DataTextField = "FirstName";
            ddlManager.DataValueField = "UserId";
            ddlManager.DataBind();
            ddlManager.Items.Insert(0, new WebListItem("-- Select Manager --", ""));

            // Designation filter list
            rptDesignations.DataSource = service.GetDesignations();
            rptDesignations.DataBind();
        }

        private void BindEmployees()
        {
            // Designation filter (0 = all designations)
            int designationId = 0;
            if (ViewState["DesignationId"] != null)
            {
                designationId = Convert.ToInt32(ViewState["DesignationId"]);
            }

            // Sort filter ("" = no sorting, "Last7Days", "Ascending")
            string sortBy = "";
            if (ViewState["SortBy"] != null)
            {
                sortBy = ViewState["SortBy"].ToString();
            }

            rptEmployees.DataSource = service.GetEmployees(null, null, designationId, "", sortBy);
            rptEmployees.DataBind();
        }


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


        // Export employees as Excel-compatible CSV
        protected void btnExportExcel_Click(object sender, EventArgs e)
        {
            var employees = service.GetEmployees(null, null, 0, "", "");

            StringBuilder csv = new StringBuilder();

            csv.AppendLine("Employee ID,Name,Email,Phone,Designation,Joining Date,Status");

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

        // Handle commas and quotation marks in CSV
        private string CsvValue(string value)
        {
            if (value == null)
            {
                value = "";
            }

            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }


        // Export employees as PDF
        protected void btnExportPDF_Click(object sender, EventArgs e)
        {
            var employees = service.GetEmployees(null, null, 0, "", "");

            using (MemoryStream ms = new MemoryStream())
            {
                Document document = new Document(
                    PageSize.A4.Rotate(),
                    20, 20, 20, 20
                );

                PdfWriter.GetInstance(document, ms);

                document.Open();

                // PDF heading
                Paragraph heading = new Paragraph(
                    "Employee List",
                    FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18)
                );

                heading.Alignment = Element.ALIGN_CENTER;
                document.Add(heading);

                document.Add(new Paragraph(
                    "Generated on: " + DateTime.Now.ToString("dd-MM-yyyy")
                ));

                document.Add(new Paragraph(" "));

                // Create table with seven columns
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

                // Add table headings
                foreach (string header in headers)
                {
                    PdfPCell cell = new PdfPCell(
                        new Phrase(
                            header,
                            FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10)
                        )
                    );

                    cell.BackgroundColor = BaseColor.LIGHT_GRAY;
                    cell.Padding = 5;

                    table.AddCell(cell);
                }

                // Add employee records
                foreach (UserModel u in employees)
                {
                    table.AddCell(u.UserId.ToString());
                    table.AddCell(u.FirstName + " " + u.LastName);
                    table.AddCell(u.Email ?? "");
                    table.AddCell(u.PhoneNumber ?? "");
                    table.AddCell(u.DesignationName ?? "");
                    table.AddCell(u.DateOfJoining.ToString("dd-MM-yyyy"));
                    table.AddCell(u.Status ?? "");
                }

                document.Add(table);

                document.Close();

                byte[] pdfBytes = ms.ToArray();

                Response.Clear();
                Response.ClearHeaders();

                Response.Buffer = true;
                Response.ContentType = "application/pdf";

                Response.AddHeader(
                    "Content-Disposition",
                    "attachment;filename=Employees.pdf"
                );

                Response.BinaryWrite(pdfBytes);

                Response.Flush();
                Response.End();
            }
        }

        // Designation filter: one designation picked
        protected void rptDesignations_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            ViewState["DesignationId"] = e.CommandArgument.ToString();
            lblDesignationFilter.Text = ((LinkButton)e.CommandSource).Text.Trim();
            BindEmployees();
        }

        // Designation filter: show all
        protected void btnDesignationAll_Click(object sender, EventArgs e)
        {
            ViewState["DesignationId"] = null;
            lblDesignationFilter.Text = "Designation";
            BindEmployees();
        }

        // Sort filter
        protected void btnSort_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            ViewState["SortBy"] = btn.CommandArgument;
            lblSortFilter.Text = btn.Text.Trim();
            BindEmployees();
        }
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