using System;
using System.Collections.Generic;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using HRMS.Interface;
using HRMS.Models;
using HRMS.Services;

namespace HRMS.Controller.Employee
{
    public partial class CompanyLetter : Page
    {
        private readonly ICompanyLetterService _service = new CompanyLetterService();

        // Same session keys as EmployeeFileUpload page
        private string CurrentEmail
        {
            get
            {
                return Session["myEmail"] == null
                    ? null
                    : Convert.ToString(Session["myEmail"]);
            }
        }

        private string SortField
        {
            get { return ViewState["SortField"] as string ?? "Id"; }
            set { ViewState["SortField"] = value; }
        }

        private bool SortAscending
        {
            get { return ViewState["SortAsc"] == null ? false : (bool)ViewState["SortAsc"]; }
            set { ViewState["SortAsc"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["myEmail"] == null || Session["UserId"] == null)
            {
                Response.Redirect("AuthController.aspx");
                return;
            }

            string action = Request.QueryString["action"];
            if (!string.IsNullOrEmpty(action))
            {
                int id;
                if (int.TryParse(Request.QueryString["id"], out id))
                    ServeFile(id, action == "view");
                return;
            }

            if (!IsPostBack)
                BindGrid();
        }

        private void BindGrid()
        {
            gvLetters.PageSize = int.Parse(ddlPageSize.SelectedValue);

            List<CompanyLetterModel> letters =
                _service.GetLettersByEmail(CurrentEmail, txtSearch.Text.Trim());

            letters.Sort(CompareLetters);

            gvLetters.DataSource = letters;
            gvLetters.DataBind();

            int total = letters.Count;
            if (total == 0)
            {
                lblInfo.Text = "Showing 0 to 0 of 0 entries";
                return;
            }

            int start = gvLetters.PageIndex * gvLetters.PageSize + 1;
            int end = Math.Min(start + gvLetters.PageSize - 1, total);
            lblInfo.Text = string.Format("Showing {0} to {1} of {2} entries", start, end, total);
        }

        private int CompareLetters(CompanyLetterModel a, CompanyLetterModel b)
        {
            int result;

            switch (SortField)
            {
                case "FileName":
                    result = string.Compare(a.FileName, b.FileName, StringComparison.OrdinalIgnoreCase);
                    break;
                case "AttachmentName":
                    result = string.Compare(a.AttachmentName, b.AttachmentName, StringComparison.OrdinalIgnoreCase);
                    break;
                default:
                    result = a.Id.CompareTo(b.Id);
                    break;
            }

            return SortAscending ? result : -result;
        }

        protected void gvLetters_Sorting(object sender, GridViewSortEventArgs e)
        {
            if (SortField == e.SortExpression)
                SortAscending = !SortAscending;
            else
            {
                SortField = e.SortExpression;
                SortAscending = true;
            }

            gvLetters.PageIndex = 0;
            BindGrid();
        }

        // Adds the ▲ / ▼ arrow style on the sorted column header
        protected void gvLetters_RowCreated(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.Header)
                return;

            for (int i = 0; i < gvLetters.Columns.Count; i++)
            {
                if (gvLetters.Columns[i].SortExpression == SortField)
                    e.Row.Cells[i].CssClass = SortAscending ? "sorted-asc" : "sorted-desc";
            }
        }

        protected void gvLetters_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvLetters.PageIndex = e.NewPageIndex;
            BindGrid();
        }

        protected void ddlPageSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvLetters.PageIndex = 0;
            BindGrid();
        }

        protected void txtSearch_TextChanged(object sender, EventArgs e)
        {
            gvLetters.PageIndex = 0;
            BindGrid();
        }

        // ---------- View / Download (owner only) ----------
        private void ServeFile(int documentId, bool inline)
        {
            CompanyLetterModel letter = _service.GetLetterByIdAndEmail(documentId, CurrentEmail);

            if (letter == null)
            {
                Response.StatusCode = 404;
                Response.End();
                return;
            }

            string physicalPath = ResolvePhysicalPath(letter.FilePath);

            if (!File.Exists(physicalPath))
            {
                Response.StatusCode = 404;
                Response.Write("File not found on server.");
                Response.End();
                return;
            }

            string fileName = Path.GetFileName(physicalPath);

            Response.Clear();
            Response.ContentType = GetContentType(Path.GetExtension(fileName));
            Response.AddHeader("Content-Disposition",
                (inline ? "inline" : "attachment") + "; filename=\"" + fileName + "\"");
            Response.TransmitFile(physicalPath);
            Response.Flush();
            HttpContext.Current.ApplicationInstance.CompleteRequest();
        }

        private string ResolvePhysicalPath(string storedPath)
        {
            if (string.IsNullOrWhiteSpace(storedPath))
                return string.Empty;

            if (Path.IsPathRooted(storedPath) && !storedPath.StartsWith("/") && !storedPath.StartsWith("\\"))
                return storedPath;

            string virtualPath = storedPath.StartsWith("~") ? storedPath :
                                 "~/" + storedPath.TrimStart('/', '\\').Replace("\\", "/");
            return Server.MapPath(virtualPath);
        }

        private string GetContentType(string ext)
        {
            switch ((ext ?? "").ToLower())
            {
                case ".pdf": return "application/pdf";
                case ".doc": return "application/msword";
                case ".docx": return "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                case ".png": return "image/png";
                case ".jpg":
                case ".jpeg": return "image/jpeg";
                case ".txt": return "text/plain";
                default: return "application/octet-stream";
            }
        }
    }
}
