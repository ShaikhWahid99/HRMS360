

using HRMS.Models;
using HRMS.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ClosedXML.Excel;
using iTextSharp.text;
using iTextSharp.text.pdf;
using WebListItem = System.Web.UI.WebControls.ListItem;

namespace HRMS.Controller.Manager
{
    public partial class ProjectList : System.Web.UI.Page
    {
        ProjectService projectService = new ProjectService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindTeamMembers();
                BindProjects();
            }
        }

        private void BindTeamMembers()
        {
            cblTeamMembers.DataSource = projectService.GetTeamMembers();
            cblTeamMembers.DataBind();
        }

        // Gets projects matching the current search and filters
        private List<Projects> GetFilteredProjects()
        {
            List<Projects> projects = projectService.GetProjects();

            string search = (txtSearch.Text ?? "").Trim();
            string priority = ddlFilterPriority.SelectedValue;
            string status = ddlFilterStatus.SelectedValue;

            return projects.FindAll(p =>
                (
                    string.IsNullOrEmpty(search) ||
                    (p.ProjectName ?? "").IndexOf(search,
                        StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (p.Leader ?? "").IndexOf(search,
                        StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (p.Team ?? "").IndexOf(search,
                        StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (p.Status ?? "").IndexOf(search,
                        StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (p.Priority ?? "").IndexOf(search,
                        StringComparison.OrdinalIgnoreCase) >= 0
                ) &&
                (string.IsNullOrEmpty(priority) || p.Priority == priority) &&
                (string.IsNullOrEmpty(status) || p.Status == status)
            );
        }

        private void BindProjects()
        {
            List<Projects> projects = GetFilteredProjects();

            gvProjects.DataSource = projects;
            gvProjects.DataBind();

            rptProjects.DataSource = projects;
            rptProjects.DataBind();
        }

        protected void btnAddProject_Click(object sender, EventArgs e)
        {
            ClearFields();

            lblModalTitle.Text = "Add Project";
            btnSaveProject.Text = "Save Project";

            ScriptManager.RegisterStartupScript(
                this, GetType(), "ShowModal",
                "bootstrap.Modal.getOrCreateInstance(document.getElementById('addProjectModal')).show();",
                true);
        }

        protected void btnSaveProject_Click(object sender, EventArgs e)
        {
            Projects project = new Projects();

            project.ProjectName = txtProjectName.Text;
            project.Description = txtDescription.Text;
            project.Leader = txtLeader.Text;

            List<string> selectedMembers = new List<string>();

            foreach (WebListItem item in cblTeamMembers.Items)
            {
                if (item.Selected)
                    selectedMembers.Add(item.Text);
            }

            project.Team = string.Join(", ", selectedMembers);

            if (txtDeadline.Text != "")
                project.Deadline = DateTime.Parse(txtDeadline.Text);

            project.Priority = ddlPriority.SelectedValue;
            project.Status = ddlStatus.SelectedValue;

            project.CompletedTasks = int.Parse(txtCompletedTasks.Text);
            project.TotalTasks = int.Parse(txtTotalTasks.Text);

            if (hfProjectID.Value != "")
            {
                project.ProjectID = int.Parse(hfProjectID.Value);
                projectService.UpdateProject(project);
            }
            else
            {
                projectService.InsertProject(project);
            }

            ClearFields();
            BindProjects();
        }

        protected void gvProjects_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int projectID = int.Parse(e.CommandArgument.ToString());

            if (e.CommandName == "EditProject")
            {
                var projects = projectService.GetProjects();

                foreach (Projects project in projects)
                {
                    if (project.ProjectID == projectID)
                    {
                        hfProjectID.Value = project.ProjectID.ToString();

                        txtProjectName.Text = project.ProjectName;
                        txtDescription.Text = project.Description;
                        txtLeader.Text = project.Leader;

                        foreach (WebListItem item in cblTeamMembers.Items)
                        {
                            item.Selected = false;

                            string[] savedMembers = (project.Team ?? "").Split(',');

                            foreach (string member in savedMembers)
                            {
                                if (item.Text.Trim().Equals(
                                    member.Trim(),
                                    StringComparison.OrdinalIgnoreCase))
                                {
                                    item.Selected = true;
                                }
                            }
                        }

                        txtDeadline.Text = project.Deadline.HasValue
                            ? project.Deadline.Value.ToString("yyyy-MM-dd")
                            : "";

                        ddlPriority.SelectedValue = project.Priority;
                        ddlStatus.SelectedValue = project.Status;

                        txtCompletedTasks.Text = project.CompletedTasks.ToString();
                        txtTotalTasks.Text = project.TotalTasks.ToString();

                        lblModalTitle.Text = "Edit Project";
                        btnSaveProject.Text = "Update Project";

                        ScriptManager.RegisterStartupScript(
                            this, GetType(), "ShowEditModal",
                            "bootstrap.Modal.getOrCreateInstance(document.getElementById('addProjectModal')).show();",
                            true);

                        break;
                    }
                }
            }
            else if (e.CommandName == "DeleteProject")
            {
                projectService.DeleteProject(projectID);
                BindProjects();
            }
        }

        protected void txtSearch_TextChanged(object sender, EventArgs e)
        {
            BindProjects();
        }

        protected void ddlFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindProjects();
        }

        // PDF Export
        protected void btnExportPDF_Click(object sender, EventArgs e)
        {
            List<Projects> projects = GetFilteredProjects();

            using (MemoryStream stream = new MemoryStream())
            {
                Document document = new Document(PageSize.A4.Rotate(), 20, 20, 20, 20);
                PdfWriter.GetInstance(document, stream);

                document.Open();

                Font titleFont = FontFactory.GetFont(
                    FontFactory.HELVETICA_BOLD, 18);

                Font headerFont = FontFactory.GetFont(
                    FontFactory.HELVETICA_BOLD, 10, BaseColor.WHITE);

                Font cellFont = FontFactory.GetFont(
                    FontFactory.HELVETICA, 9, BaseColor.BLACK);

                Paragraph title = new Paragraph("Manager Project List", titleFont);
                title.Alignment = Element.ALIGN_CENTER;
                title.SpacingAfter = 15;
                document.Add(title);

                PdfPTable table = new PdfPTable(9);
                table.WidthPercentage = 100;

                string[] headers =
                {
                    "Project ID", "Project Name", "Description",
                    "Leader", "Team", "Deadline", "Priority",
                    "Status", "Tasks"
                };

                foreach (string header in headers)
                {
                    PdfPCell cell = new PdfPCell(new Phrase(header, headerFont));
                    cell.BackgroundColor = new BaseColor(255, 107, 0);
                    cell.Padding = 6;
                    table.AddCell(cell);
                }

                foreach (Projects p in projects)
                {
                    table.AddCell(new Phrase(p.ProjectID.ToString(), cellFont));
                    table.AddCell(new Phrase(p.ProjectName ?? "", cellFont));
                    table.AddCell(new Phrase(p.Description ?? "", cellFont));
                    table.AddCell(new Phrase(p.Leader ?? "", cellFont));
                    table.AddCell(new Phrase(p.Team ?? "", cellFont));

                    table.AddCell(new Phrase(
                        p.Deadline.HasValue
                            ? p.Deadline.Value.ToString("dd-MM-yyyy")
                            : "", cellFont));

                    table.AddCell(new Phrase(p.Priority ?? "", cellFont));
                    table.AddCell(new Phrase(p.Status ?? "", cellFont));

                    table.AddCell(new Phrase(
                        p.CompletedTasks + " / " + p.TotalTasks, cellFont));
                }

                document.Add(table);
                document.Close();

                byte[] bytes = stream.ToArray();

                Response.Clear();
                Response.ContentType = "application/pdf";
                Response.AddHeader(
                    "Content-Disposition",
                    "attachment;filename=ManagerProjectList.pdf");

                Response.BinaryWrite(bytes);
                Response.Flush();
                HttpContext.Current.ApplicationInstance.CompleteRequest();
            }
        }

        // Excel Export
        protected void btnExportExcel_Click(object sender, EventArgs e)
        {
            List<Projects> projects = GetFilteredProjects();

            using (XLWorkbook workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Projects");

                string[] headers =
                {
                    "Project ID", "Project Name", "Description",
                    "Leader", "Team", "Deadline", "Priority",
                    "Status", "Completed Tasks", "Total Tasks"
                };

                for (int i = 0; i < headers.Length; i++)
                {
                    worksheet.Cell(1, i + 1).Value = headers[i];
                }

                int row = 2;

                foreach (Projects p in projects)
                {
                    worksheet.Cell(row, 1).Value = p.ProjectID;
                    worksheet.Cell(row, 2).Value = p.ProjectName ?? "";
                    worksheet.Cell(row, 3).Value = p.Description ?? "";
                    worksheet.Cell(row, 4).Value = p.Leader ?? "";
                    worksheet.Cell(row, 5).Value = p.Team ?? "";

                    worksheet.Cell(row, 6).Value = p.Deadline.HasValue
                        ? p.Deadline.Value.ToString("dd-MM-yyyy")
                        : "";

                    worksheet.Cell(row, 7).Value = p.Priority ?? "";
                    worksheet.Cell(row, 8).Value = p.Status ?? "";
                    worksheet.Cell(row, 9).Value = p.CompletedTasks;
                    worksheet.Cell(row, 10).Value = p.TotalTasks;

                    row++;
                }

                var headerRange = worksheet.Range(1, 1, 1, headers.Length);
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Font.FontColor = XLColor.White;
                headerRange.Style.Fill.BackgroundColor =
                    XLColor.FromHtml("#FF6B00");

                worksheet.Columns().AdjustToContents();

                using (MemoryStream stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);

                    Response.Clear();
                    Response.ContentType =
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

                    Response.AddHeader(
                        "Content-Disposition",
                        "attachment;filename=ManagerProjectList.xlsx");

                    Response.BinaryWrite(stream.ToArray());
                    Response.Flush();
                    HttpContext.Current.ApplicationInstance.CompleteRequest();
                }
            }
        }

        private void ClearFields()
        {
            hfProjectID.Value = "";

            txtProjectName.Text = "";
            txtDescription.Text = "";
            txtLeader.Text = "";
            txtDeadline.Text = "";

            foreach (WebListItem item in cblTeamMembers.Items)
                item.Selected = false;

            ddlPriority.SelectedIndex = 0;
            ddlStatus.SelectedIndex = 0;

            txtCompletedTasks.Text = "0";
            txtTotalTasks.Text = "0";
        }
    }
}
