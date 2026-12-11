
using ClosedXML.Excel;
using HRMS.Models;
using HRMS.Services;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using WebListItem = System.Web.UI.WebControls.ListItem;

namespace HRMS.Controller.Manager
{
    public partial class TaskBoard : System.Web.UI.Page
    {
        TaskBoardService service = new TaskBoardService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ViewState["SelectedPriority"] = "All";
                LoadProjects();
                UpdatePriorityButtonStyles();
                LoadTaskBoards();
            }
        }

        private void LoadProjects()
        {
            List<Projects> projects = service.GetProjects();

            ddlProject.DataSource = projects;
            ddlProject.DataTextField = "ProjectName";
            ddlProject.DataValueField = "ProjectID";
            ddlProject.DataBind();

            ddlProject.Items.Insert(0,
                new WebListItem("-- All Projects --", ""));
        }

        private List<TaskBoards> GetFilteredTaskBoards()
        {
            List<TaskBoards> boards = service.GetTaskBoards();

            if (!string.IsNullOrEmpty(ddlProject.SelectedValue))
            {
                int projectId = Convert.ToInt32(ddlProject.SelectedValue);
                boards = boards.FindAll(x => x.ProjectId == projectId);
            }

            string selectedPriority =
                ViewState["SelectedPriority"] as string ?? "All";

            if (selectedPriority != "All")
            {
                boards = boards.FindAll(x =>
                    string.Equals((x.Priority ?? "").Trim(),
                    selectedPriority, StringComparison.OrdinalIgnoreCase));
            }

            string search = (txtSearch.Text ?? "").Trim();

            if (!string.IsNullOrEmpty(search))
            {
                boards = boards.FindAll(x =>
                    (x.Title ?? "").IndexOf(search,
                    StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.ProjectName ?? "").IndexOf(search,
                    StringComparison.OrdinalIgnoreCase) >= 0);
            }

            string selectedStatus = ddlStatus.SelectedValue;

            if (selectedStatus != "All")
            {
                boards = boards.FindAll(x =>
                    string.Equals((x.Status ?? "").Trim(),
                    selectedStatus, StringComparison.OrdinalIgnoreCase));
            }

            return boards;
        }

        private void LoadTaskBoards()
        {
            List<TaskBoards> boards = GetFilteredTaskBoards();

            rptPending.DataSource = boards.FindAll(x =>
                string.Equals((x.Status ?? "").Trim(), "Pending",
                StringComparison.OrdinalIgnoreCase));
            rptPending.DataBind();

            rptInprogress.DataSource = boards.FindAll(x =>
                string.Equals((x.Status ?? "").Trim(), "Inprogress",
                StringComparison.OrdinalIgnoreCase));
            rptInprogress.DataBind();

            rptOnhold.DataSource = boards.FindAll(x =>
                string.Equals((x.Status ?? "").Trim(), "Onhold",
                StringComparison.OrdinalIgnoreCase));
            rptOnhold.DataBind();

            rptCompleted.DataSource = boards.FindAll(x =>
                string.Equals((x.Status ?? "").Trim(), "Completed",
                StringComparison.OrdinalIgnoreCase));
            rptCompleted.DataBind();
        }

        protected void ddlProject_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadTaskBoards();
        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadTaskBoards();
        }

        protected void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadTaskBoards();
        }

        protected void PriorityFilter_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            ViewState["SelectedPriority"] = btn.CommandArgument;

            UpdatePriorityButtonStyles();
            LoadTaskBoards();
        }

        private void UpdatePriorityButtonStyles()
        {
            string selected =
                ViewState["SelectedPriority"] as string ?? "All";

            SetPriorityButtonStyle(lnkAll, selected == "All");
            SetPriorityButtonStyle(lnkHigh, selected == "High");
            SetPriorityButtonStyle(lnkMedium, selected == "Medium");
            SetPriorityButtonStyle(lnkLow, selected == "Low");
        }

        private void SetPriorityButtonStyle(LinkButton button, bool isSelected)
        {
            if (isSelected)
            {
                button.CssClass = "btn btn-sm text-white";
                button.Style["background-color"] = "#FF6B00";
                button.Style["border-color"] = "#FF6B00";
            }
            else
            {
                button.CssClass = "btn btn-sm btn-outline-secondary";
            }
        }

        // PDF Export
        protected void btnExportPDF_Click(object sender, EventArgs e)
        {
            List<TaskBoards> boards = GetFilteredTaskBoards();

            using (MemoryStream memoryStream = new MemoryStream())
            {
                Document document = new Document(
                    PageSize.A4.Rotate(), 20, 20, 25, 25);

                PdfWriter.GetInstance(document, memoryStream);
                document.Open();

                Font titleFont = FontFactory.GetFont(
                    FontFactory.HELVETICA_BOLD, 18, BaseColor.BLACK);

                Font headerFont = FontFactory.GetFont(
                    FontFactory.HELVETICA_BOLD, 9, BaseColor.WHITE);

                Font bodyFont = FontFactory.GetFont(
                    FontFactory.HELVETICA, 9, BaseColor.BLACK);

                Paragraph title = new Paragraph(
                    "Manager Task Board Report", titleFont);

                title.Alignment = Element.ALIGN_CENTER;
                title.SpacingAfter = 15;
                document.Add(title);

                PdfPTable table = new PdfPTable(6);
                table.WidthPercentage = 100;

                string[] headers =
                {
                    "Task Title", "Project", "Priority",
                    "Status", "Progress", "Due Date"
                };

                foreach (string header in headers)
                {
                    PdfPCell cell = new PdfPCell(new Phrase(header, headerFont));
                    cell.BackgroundColor = new BaseColor(255, 107, 0);
                    cell.Padding = 7;
                    table.AddCell(cell);
                }

                foreach (TaskBoards task in boards)
                {
                    table.AddCell(new Phrase(task.Title ?? "", bodyFont));
                    table.AddCell(new Phrase(task.ProjectName ?? "", bodyFont));
                    table.AddCell(new Phrase(task.Priority ?? "", bodyFont));
                    table.AddCell(new Phrase(task.Status ?? "", bodyFont));
                    table.AddCell(new Phrase(
                        Convert.ToString(task.Percentage) + "%", bodyFont));
                    table.AddCell(new Phrase(
                        Convert.ToDateTime(task.DueDate).ToString("dd-MM-yyyy"),
                        bodyFont));
                }

                if (boards.Count == 0)
                {
                    PdfPCell emptyCell = new PdfPCell(
                        new Phrase("No task records found.", bodyFont));

                    emptyCell.Colspan = 6;
                    emptyCell.HorizontalAlignment = Element.ALIGN_CENTER;
                    emptyCell.Padding = 10;
                    table.AddCell(emptyCell);
                }

                document.Add(table);
                document.Close();

                Response.Clear();
                Response.Buffer = true;
                Response.ContentType = "application/pdf";

                Response.AddHeader("Content-Disposition",
                    "attachment;filename=ManagerTaskBoard.pdf");

                Response.BinaryWrite(memoryStream.ToArray());
                Response.Flush();

                HttpContext.Current.ApplicationInstance.CompleteRequest();
            }
        }

        // Excel Export
        protected void btnExportExcel_Click(object sender, EventArgs e)
        {
            List<TaskBoards> boards = GetFilteredTaskBoards();

            using (XLWorkbook workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Task Board");

                string[] headers =
                {
                    "Task Title", "Project", "Priority",
                    "Status", "Progress", "Due Date"
                };

                for (int i = 0; i < headers.Length; i++)
                {
                    worksheet.Cell(1, i + 1).Value = headers[i];
                }

                var headerRange = worksheet.Range(1, 1, 1, headers.Length);
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Font.FontColor = XLColor.White;
                headerRange.Style.Fill.BackgroundColor =
                    XLColor.FromHtml("#FF6B00");

                int row = 2;

                foreach (TaskBoards task in boards)
                {
                    worksheet.Cell(row, 1).Value = task.Title ?? "";
                    worksheet.Cell(row, 2).Value = task.ProjectName ?? "";
                    worksheet.Cell(row, 3).Value = task.Priority ?? "";
                    worksheet.Cell(row, 4).Value = task.Status ?? "";
                    worksheet.Cell(row, 5).Value = task.Percentage;
                    worksheet.Cell(row, 6).Value =
                        Convert.ToDateTime(task.DueDate);

                    worksheet.Cell(row, 6).Style.DateFormat.Format =
                        "dd-MM-yyyy";

                    row++;
                }

                worksheet.Columns().AdjustToContents();

                using (MemoryStream memoryStream = new MemoryStream())
                {
                    workbook.SaveAs(memoryStream);

                    Response.Clear();
                    Response.Buffer = true;

                    Response.ContentType =
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

                    Response.AddHeader("Content-Disposition",
                        "attachment;filename=ManagerTaskBoard.xlsx");

                    Response.BinaryWrite(memoryStream.ToArray());
                    Response.Flush();

                    HttpContext.Current.ApplicationInstance.CompleteRequest();
                }
            }
        }
    }
}
