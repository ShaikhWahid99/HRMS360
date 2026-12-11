
using System;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using HRMS.Models;
using HRMS.Services;

namespace HRMS.Controller.Admin

{
    public partial class AFileUpload : System.Web.UI.Page
    {
        FileUploadService service = new FileUploadService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindUsers();
            }
        }

       
        private void BindUsers()
        {
            ddlUser.DataSource = service.GetAllUsers();

            ddlUser.DataTextField = "Email";
            ddlUser.DataValueField = "UserId";

            ddlUser.DataBind();

            ddlUser.Items.Insert(0,
                new ListItem("-- Select User Email --", "0"));
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // Get selected User ID
                if (ddlUser.SelectedValue == "0")
                {
                    ShowMessage("Please select user email.",
                        System.Drawing.Color.Red);
                    return;
                }

                int userId = Convert.ToInt32(ddlUser.SelectedValue);

              
                string[] titles =
                    Request.Form.GetValues("documentTitle");

                if (titles == null)
                {
                    ShowMessage("Please add document.",
                        System.Drawing.Color.Red);
                    return;
                }

                // Upload Folder
                string folderPath =
                    Server.MapPath("~/UploadedFiles/");

                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                string[] allowedExtensions =
                {
                    ".pdf", ".doc", ".docx",
                    ".xls", ".xlsx", ".ppt",
                    ".pptx", ".txt", ".jpg", ".jpeg", ".png"
                };

                int titleIndex = 0;
                int savedCount = 0;
                int fileCount = 0;

               
                for (int i = 0; i < Request.Files.Count; i++)
                {
                    if (Request.Files.GetKey(i) != "documents")
                        continue;

                    HttpPostedFile file = Request.Files[i];

                    string documentTitle =
                        titleIndex < titles.Length
                        ? titles[titleIndex].Trim()
                        : "";

                    titleIndex++;

                    if (file == null ||
                        file.ContentLength == 0)
                        continue;

                    if (string.IsNullOrEmpty(documentTitle))
                    {
                        ShowMessage("Please enter document name.",
                            System.Drawing.Color.Red);
                        return;
                    }

                    string extension =
                        Path.GetExtension(file.FileName).ToLower();

                    if (Array.IndexOf(allowedExtensions, extension) < 0)
                    {
                        ShowMessage("Invalid file format!",
                            System.Drawing.Color.Red);
                        return;
                    }

                   
                    if (file.ContentLength > 10 * 1024 * 1024)
                    {
                        ShowMessage("File size must be below 10 MB.",
                            System.Drawing.Color.Red);
                        return;
                    }

                    fileCount++;
                }

                if (fileCount == 0)
                {
                    ShowMessage("Please select at least one file.",
                        System.Drawing.Color.Red);
                    return;
                }

            
                titleIndex = 0;

                for (int i = 0; i < Request.Files.Count; i++)
                {
                    if (Request.Files.GetKey(i) != "documents")
                        continue;

                    HttpPostedFile file = Request.Files[i];

                    string documentTitle =
                        titleIndex < titles.Length
                        ? titles[titleIndex].Trim()
                        : "";

                    titleIndex++;

                    if (file == null ||
                        file.ContentLength == 0)
                        continue;

                    string extension =
                        Path.GetExtension(file.FileName).ToLower();

                    string uniqueName =
                        Guid.NewGuid().ToString() + extension;

                    string fullPath =
                        Path.Combine(folderPath, uniqueName);

                    file.SaveAs(fullPath);

                    FileUploadModel model = new FileUploadModel();

                    model.UserId = userId;
                    model.FileName = documentTitle;
                    model.FilePath =
                        "~/UploadedFiles/" + uniqueName;

                    bool result = service.SaveFileUpload(model);

                    if (result)
                    {
                        savedCount++;
                    }
                    else
                    {
                        if (File.Exists(fullPath))
                        {
                            File.Delete(fullPath);
                        }
                    }
                }

                if (savedCount == fileCount)
                {
                    ShowMessage(
                        "File Upload Successfully!",
                        System.Drawing.Color.Green);

                    ddlUser.SelectedIndex = 0;
                }
                else if (savedCount > 0)
                {
                    ShowMessage(
                        "Some files uploaded successfully.",
                        System.Drawing.Color.DarkOrange);
                }
                else
                {
                    ShowMessage(
                        "File Upload Failed!",
                        System.Drawing.Color.Red);
                }
            }
            catch (Exception ex)
            {
                ShowMessage(
                    "Error: " + ex.Message,
                    System.Drawing.Color.Red);
            }
        }

        private void ShowMessage(string message,
            System.Drawing.Color color)
        {
            lblMessage.Text = message;
            lblMessage.ForeColor = color;
        }
    }
}
