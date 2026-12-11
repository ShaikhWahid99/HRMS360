
using System;
using System.Data;
using System.IO;
using System.Text;
using System.Web;
using HRMS.Services;

namespace HRMS.Controller.Employee
{
    public partial class EmployeeFileUpload : System.Web.UI.Page
    {
        EFileUploadService service = new EFileUploadService();

        protected void Page_Load(object sender, EventArgs e)
        {
            // Multiple file upload support
            Page.Form.Enctype = "multipart/form-data";

            if (Session["myEmail"] == null || Session["UserId"] == null)
            {
                Response.Redirect("~/Controller/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                // Display logged-in employee email
                txtEmail.Text = Session["myEmail"].ToString();

               
            }
        }

        // Get logged-in employee files
        //private void BindFiles()
        //{
        //    int userId = Convert.ToInt32(Session["UserId"]);

        //    DataTable dt = service.GetFilesByUserId(userId);

        //    gvFiles.DataSource = dt;
        //    gvFiles.DataBind();
        //}

        // Save uploaded files
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // Get logged-in employee UserId
                int userId = Convert.ToInt32(Session["UserId"]);

                // Get document titles
                string[] titles =
                    Request.Form.GetValues("documentTitles[]");

                // Get uploaded files
                HttpFileCollection files = Request.Files;

                // Upload folder path
                string folderPath =
                    Server.MapPath("~/UploadedFiles/Employee/");

                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                string[] allowedExtensions =
                {
                    ".pdf", ".doc", ".docx",
                    ".xls", ".xlsx",
                    ".jpg", ".jpeg", ".png", ".txt"
                };

                bool isUploaded = false;

                StringBuilder message = new StringBuilder();

                for (int i = 0; i < files.Count; i++)
                {
                    HttpPostedFile file = files[i];

                    // Skip empty files
                    if (file == null || file.ContentLength == 0)
                    {
                        continue;
                    }

                    // Maximum file size 10 MB
                    if (file.ContentLength > 10 * 1024 * 1024)
                    {
                        message.Append("File size exceeds 10 MB. ");
                        continue;
                    }

                    // Original file name
                    string originalName =
                        Path.GetFileName(file.FileName);

                    string extension =
                        Path.GetExtension(originalName).ToLower();

                    // Check file extension
                    if (Array.IndexOf(
                        allowedExtensions, extension) == -1)
                    {
                        message.Append(
                            originalName + " - Invalid file type. ");

                        continue;
                    }

                    // Get document title
                    string documentTitle = originalName;

                    if (titles != null && i < titles.Length)
                    {
                        if (!string.IsNullOrWhiteSpace(titles[i]))
                        {
                            documentTitle = titles[i].Trim();
                        }
                    }

                    // Generate unique file name
                    string newFileName =
                        Guid.NewGuid().ToString("N") + extension;

                    // Physical file path
                    string savePath =
                        Path.Combine(folderPath, newFileName);

                    // Relative path for database
                    string relativePath =
                        "UploadedFiles/Employee/" + newFileName;

                    // Save file in folder
                    file.SaveAs(savePath);

                    // Save details in database
                    service.InsertFileUpload(
                        documentTitle,
                        relativePath,
                        userId
                    );

                    isUploaded = true;
                }

                if (isUploaded)
                {
                    lblMessage.Text =
                        "Files uploaded successfully!";

                    lblMessage.ForeColor =
                        System.Drawing.Color.Green;
                }
                else
                {
                    lblMessage.Text =
                        "Please choose at least one valid file.";

                    lblMessage.ForeColor =
                        System.Drawing.Color.Red;
                }

                if (message.Length > 0)
                {
                    lblMessage.Text += " " + message.ToString();
                }

                // Refresh uploaded files
              
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error: " + ex.Message;

                lblMessage.ForeColor =
                    System.Drawing.Color.Red;
            }
        }
    }
}
