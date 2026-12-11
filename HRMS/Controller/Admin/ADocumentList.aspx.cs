
using System;
using System.Data;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using HRMS.Services;

namespace HRMS.Controller.Admin
{
    public partial class ADocumentList : System.Web.UI.Page
    {
        FileUploadService service = new FileUploadService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                gvDocuments.PageSize =
                    Convert.ToInt32(ddlPageSize.SelectedValue);

                BindDocuments();
            }
        }


        private void BindDocuments()
        {
            DataTable dt =
                service.GetAllFileUploads(txtSearch.Text.Trim());

            gvDocuments.DataSource = dt;
            gvDocuments.DataBind();
        }
        protected void txtSearch_TextChanged(object sender, EventArgs e)
        {
            gvDocuments.PageIndex = 0;
            BindDocuments();
        }


        protected void ddlPageSize_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            gvDocuments.PageSize =
                Convert.ToInt32(ddlPageSize.SelectedValue);

            gvDocuments.PageIndex = 0;

            BindDocuments();
        }


        protected void gvDocuments_PageIndexChanging(
            object sender, GridViewPageEventArgs e)
        {
            gvDocuments.PageIndex = e.NewPageIndex;

            BindDocuments();
        }


        protected void gvDocuments_RowCommand(
            object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandArgument == null)
                    return;

                int documentId =
                    Convert.ToInt32(e.CommandArgument);

                if (e.CommandName == "VIEW")
                {
                    ViewDocument(documentId);
                }
                else if (e.CommandName == "DOWNLOAD")
                {
                    DownloadDocument(documentId);
                }
                else if (e.CommandName == "DELETEFILE")
                {
                    DeleteDocument(documentId);
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error: " + ex.Message;
                lblMessage.ForeColor =
                    System.Drawing.Color.Red;
            }
        }


        private DataRow GetDocument(int documentId)
        {
            DataTable dt = service.GetFileById(documentId);

            if (dt.Rows.Count > 0)
            {
                return dt.Rows[0];
            }

            return null;
        }


        private void ViewDocument(int documentId)
        {
            DataRow row = GetDocument(documentId);

            if (row == null)
            {
                ShowMessage("Document not found!",
                    System.Drawing.Color.Red);
                return;
            }

            string filePath = row["FilePath"].ToString();

            string fullPath = GetSafeFilePath(filePath);

            if (!File.Exists(fullPath))
            {
                ShowMessage("File does not exist!",
                    System.Drawing.Color.Red);
                return;
            }

            string extension =
                Path.GetExtension(fullPath).ToLower();

            string contentType = GetContentType(extension);

            string fileName =
                Path.GetFileName(fullPath);

            Response.Clear();

            Response.ContentType = contentType;

            Response.AddHeader(
                "Content-Disposition",
                "inline; filename=\"" + fileName + "\"");

            Response.TransmitFile(fullPath);

            Response.Flush();

            HttpContext.Current.ApplicationInstance
                .CompleteRequest();
        }


        private void DownloadDocument(int documentId)
        {
            DataRow row = GetDocument(documentId);

            if (row == null)
            {
                ShowMessage("Document not found!",
                    System.Drawing.Color.Red);
                return;
            }

            string filePath = row["FilePath"].ToString();

            string fullPath = GetSafeFilePath(filePath);

            if (!File.Exists(fullPath))
            {
                ShowMessage("File does not exist!",
                    System.Drawing.Color.Red);
                return;
            }

            string fileName =
                Path.GetFileName(fullPath);

            string contentType =
                GetContentType(Path.GetExtension(fullPath).ToLower());

            Response.Clear();

            Response.ContentType = contentType;

            Response.AddHeader(
                "Content-Disposition",
                "attachment; filename=\"" + fileName + "\"");

            Response.TransmitFile(fullPath);

            Response.Flush();

            HttpContext.Current.ApplicationInstance
                .CompleteRequest();
        }


        private void DeleteDocument(int documentId)
        {
            string filePath = "";

            bool result =
                service.DeleteFileUpload(documentId, out filePath);

            if (result)
            {
                // Delete physical file from UploadedFiles folder
                if (!string.IsNullOrEmpty(filePath))
                {
                    string fullPath = GetSafeFilePath(filePath);

                    if (File.Exists(fullPath))
                    {
                        File.Delete(fullPath);
                    }
                }

                ShowMessage(
                    "Document Deleted Successfully!",
                    System.Drawing.Color.Green);

                BindDocuments();
            }
            else
            {
                ShowMessage(
                    "Document Delete Failed!",
                    System.Drawing.Color.Red);
            }
        }


        private string GetSafeFilePath(string filePath)
        {
            string uploadFolder =
                Server.MapPath("~/UploadedFiles/");

            string fullPath =
                Server.MapPath(filePath);

            string root = Path.GetFullPath(uploadFolder);
            string file = Path.GetFullPath(fullPath);

            if (!file.StartsWith(
                root, StringComparison.OrdinalIgnoreCase))
            {
                throw new Exception("Invalid file path.");
            }

            return file;
        }


        private string GetContentType(string extension)
        {
            switch (extension)
            {
                case ".pdf":
                    return "application/pdf";

                case ".jpg":
                case ".jpeg":
                    return "image/jpeg";

                case ".png":
                    return "image/png";

                case ".txt":
                    return "text/plain";

                case ".doc":
                    return "application/msword";

                case ".docx":
                    return "application/vnd.openxmlformats-officedocument.wordprocessingml.document";

                case ".xls":
                    return "application/vnd.ms-excel";

                case ".xlsx":
                    return "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

                case ".ppt":
                    return "application/vnd.ms-powerpoint";

                case ".pptx":
                    return "application/vnd.openxmlformats-officedocument.presentationml.presentation";

                default:
                    return "application/octet-stream";
            }
        }

        private void ShowMessage(
            string message,
            System.Drawing.Color color)
        {
            lblMessage.Text = message;
            lblMessage.ForeColor = color;
        }
    }
}
