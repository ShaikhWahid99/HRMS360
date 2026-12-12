using System;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using HRMS.Interface;
using HRMS.Services;

using System.Text;
using System.IO;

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


        // Export designations as CSV
        protected void btnExportExcel_Click(object sender, EventArgs e)
        {
            var list = service.GetDesignations();

            StringBuilder csv = new StringBuilder();

            csv.AppendLine(
                "Designation ID,Designation Name,Department Name,No Of Employees,Status,Created By,Modified By"
            );

            foreach (var d in list)
            {
                csv.AppendLine(
                    CsvValue(d.DesignationId.ToString()) + "," +
                    CsvValue(d.Name) + "," +
                    CsvValue(d.DepartmentName) + "," +
                    CsvValue(d.NoOfEmployee.ToString()) + "," +
                    CsvValue(d.status) + "," +
                    CsvValue(d.CreatedBy) + "," +
                    CsvValue(d.ModifiedBy)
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
                "attachment;filename=Designations.csv"
            );

            Response.Write("\uFEFF");
            Response.Write(csv.ToString());

            Response.Flush();

            // Stop ASP.NET from rendering the remaining page HTML.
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


        // Export designations as PDF
        protected void btnExportPDF_Click(object sender, EventArgs e)
        {
            var list = service.GetDesignations();

            using (MemoryStream ms = new MemoryStream())
            {
                iTextSharp.text.Document document =
                    new iTextSharp.text.Document(
                        iTextSharp.text.PageSize.A4.Rotate(),
                        20, 20, 20, 20
                    );

                iTextSharp.text.pdf.PdfWriter.GetInstance(
                    document, ms
                );

                document.Open();

                // Heading
                iTextSharp.text.Paragraph heading =
                    new iTextSharp.text.Paragraph(
                        "Designation List",
                        iTextSharp.text.FontFactory.GetFont(
                            iTextSharp.text.FontFactory.HELVETICA_BOLD,
                            18
                        )
                    );

                heading.Alignment =
                    iTextSharp.text.Element.ALIGN_CENTER;

                document.Add(heading);

                document.Add(
                    new iTextSharp.text.Paragraph(
                        "Generated on: " +
                        DateTime.Now.ToString("dd-MM-yyyy")
                    )
                );

                document.Add(
                    new iTextSharp.text.Paragraph(" ")
                );

                // Create PDF table
                iTextSharp.text.pdf.PdfPTable table =
                    new iTextSharp.text.pdf.PdfPTable(7);

                table.WidthPercentage = 100;

                string[] headers =
                {
            "ID",
            "Designation",
            "Department",
            "Employees",
            "Status",
            "Created By",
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
                                    iTextSharp.text.FontFactory.HELVETICA_BOLD,
                                    9
                                )
                            )
                        );

                    cell.BackgroundColor =
                        iTextSharp.text.BaseColor.LIGHT_GRAY;

                    cell.Padding = 5;

                    table.AddCell(cell);
                }

                // Add designation records
                foreach (var d in list)
                {
                    table.AddCell(d.DesignationId.ToString());
                    table.AddCell(d.Name ?? "-");
                    table.AddCell(d.DepartmentName ?? "-");
                    table.AddCell(d.NoOfEmployee.ToString());
                    table.AddCell(d.status ?? "-");
                    table.AddCell(d.CreatedBy ?? "-");
                    table.AddCell(d.ModifiedBy ?? "-");
                }

                document.Add(table);

                document.Close();

                byte[] pdfBytes = ms.ToArray();

                Response.Clear();

                Response.ContentType = "application/pdf";

                Response.AddHeader(
                    "Content-Disposition",
                    "attachment;filename=Designations.pdf"
                );

                Response.BinaryWrite(pdfBytes);

                Context.ApplicationInstance.CompleteRequest();
            }
        }
    }
}
