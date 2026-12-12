using System;
using System.Data.SqlClient;
using System.Text;
using System.Web.UI.WebControls;
using HRMS.Interface;
using HRMS.Services;
using DeptModel = HRMS.Models.Department;

namespace HRMS.Controller.Admin
{
    public partial class Department : System.Web.UI.Page
    {
        private readonly IDepartmentService _service = new DepartmentService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindDepartments();
            }
        }

        // ---------- Helpers ----------
        private string CurrentStatus
        {
            get { return ViewState["Status"] as string ?? "All"; }
            set { ViewState["Status"] = value; }
        }

        private string CurrentSort
        {
            get { return ViewState["Sort"] as string ?? "All"; }
            set { ViewState["Sort"] = value; }
        }

        private string CurrentUser()
        {
            // Replace with the logged-in user once login is built
            return Session["UserName"] as string ?? "admin";
        }

        private void BindDepartments()
        {
            rptDepartments.DataSource = _service.GetDepartments(CurrentStatus, CurrentSort);
            rptDepartments.DataBind();
        }

        private void ShowMessage(string message, bool isSuccess)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = isSuccess ? "alert alert-success d-block" : "alert alert-danger d-block";
            lblMessage.Visible = true;
        }

        // ---------- Add ----------
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtAddName.Text.Trim();
            string status = ddlAddStatus.SelectedValue;

            if (string.IsNullOrWhiteSpace(name))
            {
                ShowMessage("Please enter the department name.", false);
                return;
            }
            if (status != "Active" && status != "Inactive")
            {
                ShowMessage("Please select a status.", false);
                return;
            }
            if (_service.DepartmentExists(name, 0))
            {
                ShowMessage("A department with this name already exists.", false);
                return;
            }

            _service.AddDepartment(new DeptModel
            {
                Name = name,
                Status = status,
                CreatedBy = CurrentUser()
            });

            txtAddName.Text = string.Empty;
            ddlAddStatus.SelectedIndex = 0;
            BindDepartments();
            ShowMessage("Department added successfully.", true);
        }

        // ---------- Edit ----------
        protected void btnSave_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(hfEditId.Value, out id))
            {
                ShowMessage("Could not find the department to update.", false);
                return;
            }

            string name = txtEditName.Text.Trim();
            string status = ddlEditStatus.SelectedValue;

            if (string.IsNullOrWhiteSpace(name))
            {
                ShowMessage("Please enter the department name.", false);
                return;
            }
            if (status != "Active" && status != "Inactive")
            {
                ShowMessage("Please select a status.", false);
                return;
            }
            if (_service.DepartmentExists(name, id))
            {
                ShowMessage("A department with this name already exists.", false);
                return;
            }

            _service.UpdateDepartment(new DeptModel
            {
                DepartmentId = id,
                Name = name,
                Status = status,
                ModifiedBy = CurrentUser()
            });

            BindDepartments();
            ShowMessage("Department updated successfully.", true);
        }

        // ---------- Delete ----------
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(hfDeleteId.Value, out id))
            {
                ShowMessage("Could not find the department to delete.", false);
                return;
            }

            try
            {
                _service.DeleteDepartment(id);
                BindDepartments();
                ShowMessage("Department deleted successfully.", true);
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547) // foreign key conflict
                {
                    ShowMessage("This department is in use (for example by designations or employees), so it cannot be deleted. Mark it Inactive instead.", false);
                }
                else
                {
                    throw;
                }
            }
        }

        // ---------- Filter & Sort ----------
        protected void Status_Click(object sender, EventArgs e)
        {
            LinkButton lb = (LinkButton)sender;
            CurrentStatus = lb.CommandArgument;
            lblStatusText.Text = CurrentStatus == "All" ? "Status" : "Status : " + CurrentStatus;
            BindDepartments();
        }

        protected void Sort_Click(object sender, EventArgs e)
        {
            LinkButton lb = (LinkButton)sender;
            CurrentSort = lb.CommandArgument;
            lblSortText.Text = CurrentSort == "All" ? "Sort By" : "Sort By : " + lb.Text;
            BindDepartments();
        }

        // ---------- Export ----------
        protected void lbExportExcel_Click(object sender, EventArgs e)
        {
            var list = _service.GetDepartments(CurrentStatus, CurrentSort);

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Department Id,Department,No Of Employees,Status,Created At,Created By,Modified At,Modified By");
            foreach (var d in list)
            {
                sb.AppendLine(string.Join(",",
                    d.DepartmentId,
                    Csv(d.Name),
                    d.NoOfEmployee,
                    Csv(d.Status),
                    Csv(d.CreatedAt.HasValue ? d.CreatedAt.Value.ToString("yyyy-MM-dd HH:mm") : ""),
                    Csv(d.CreatedBy),
                    Csv(d.ModifiedAt.HasValue ? d.ModifiedAt.Value.ToString("yyyy-MM-dd HH:mm") : ""),
                    Csv(d.ModifiedBy)));
            }

            Response.Clear();
            Response.ContentType = "text/csv";
            Response.AddHeader("Content-Disposition", "attachment; filename=Departments.csv");
            Response.Write(sb.ToString());
            Response.Flush();
            Response.End();
        }

        private static string Csv(string value)
        {
            if (value == null) return "";
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }


        // Export departments as PDF
        protected void lbExportPDF_Click(object sender, EventArgs e)
        {
            var list = _service.GetDepartments(CurrentStatus, CurrentSort);

            using (System.IO.MemoryStream ms = new System.IO.MemoryStream())
            {
                iTextSharp.text.Document document =
                    new iTextSharp.text.Document(
                        iTextSharp.text.PageSize.A4.Rotate(),
                        20, 20, 20, 20
                    );

                iTextSharp.text.pdf.PdfWriter.GetInstance(document, ms);

                document.Open();

                // PDF heading
                iTextSharp.text.Paragraph heading =
                    new iTextSharp.text.Paragraph(
                        "Department List",
                        iTextSharp.text.FontFactory.GetFont(
                            iTextSharp.text.FontFactory.HELVETICA_BOLD, 18
                        )
                    );

                heading.Alignment =
                    iTextSharp.text.Element.ALIGN_CENTER;

                document.Add(heading);

                document.Add(new iTextSharp.text.Paragraph(
                    "Generated on: " + DateTime.Now.ToString("dd-MM-yyyy")
                ));

                document.Add(new iTextSharp.text.Paragraph(" "));

                // Create table
                iTextSharp.text.pdf.PdfPTable table =
                    new iTextSharp.text.pdf.PdfPTable(8);

                table.WidthPercentage = 100;

                string[] headers =
                {
            "ID",
            "Department",
            "Employees",
            "Status",
            "Created At",
            "Created By",
            "Modified At",
            "Modified By"
        };

                // Add headings
                foreach (string header in headers)
                {
                    iTextSharp.text.pdf.PdfPCell cell =
                        new iTextSharp.text.pdf.PdfPCell(
                            new iTextSharp.text.Phrase(
                                header,
                                iTextSharp.text.FontFactory.GetFont(
                                    iTextSharp.text.FontFactory.HELVETICA_BOLD, 9
                                )
                            )
                        );

                    cell.BackgroundColor =
                        iTextSharp.text.BaseColor.LIGHT_GRAY;

                    cell.Padding = 5;

                    table.AddCell(cell);
                }

                // Add department records
                foreach (var d in list)
                {
                    table.AddCell(d.DepartmentId.ToString());
                    table.AddCell(d.Name ?? "-");
                    table.AddCell(d.NoOfEmployee.ToString());
                    table.AddCell(d.Status ?? "-");

                    table.AddCell(
                        d.CreatedAt.HasValue
                        ? d.CreatedAt.Value.ToString("dd-MM-yyyy")
                        : "-"
                    );

                    table.AddCell(d.CreatedBy ?? "-");

                    table.AddCell(
                        d.ModifiedAt.HasValue
                        ? d.ModifiedAt.Value.ToString("dd-MM-yyyy")
                        : "-"
                    );

                    table.AddCell(d.ModifiedBy ?? "-");
                }

                document.Add(table);

                document.Close();

                byte[] pdfBytes = ms.ToArray();

                Response.Clear();

                Response.ContentType = "application/pdf";

                Response.AddHeader(
                    "Content-Disposition",
                    "attachment;filename=Departments.pdf"
                );

                Response.BinaryWrite(pdfBytes);

                Context.ApplicationInstance.CompleteRequest();
            }
        }
    }
}