
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Collections.Generic;

namespace HRMS.Controller.Employee
{
    public partial class EmployeeRaiseTickets : System.Web.UI.Page
    {
        string conStr = ConfigurationManager
            .ConnectionStrings["DBConn"].ConnectionString;

        // Temporary Employee ID for testing
        int EmployeeId = 38;

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnSubmitTicket_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            lblMessage.CssClass = "d-block mb-3 fw-bold text-danger";

            // Validate subject
            if (string.IsNullOrWhiteSpace(txtSubject.Text))
            {
                lblMessage.Text = "Please enter the subject.";
                return;
            }

            // Validate description
            if (string.IsNullOrWhiteSpace(txtDescription.Text))
            {
                lblMessage.Text = "Please enter the description.";
                return;
            }

            // Validate priority
            if (ddlPriority.SelectedValue == "")
            {
                lblMessage.Text = "Please select priority.";
                return;
            }

            // Validate attachment
            string originalFileName = "";
            string extension = "";
            string savedFilePath = "";

            if (fuAttachment.HasFile)
            {
                originalFileName = Path.GetFileName(
                    fuAttachment.FileName);

                extension = Path.GetExtension(
                    originalFileName).ToLower();

                List<string> allowedExtensions = new List<string>
                {
                    ".pdf", ".doc", ".docx",
                    ".jpg", ".jpeg", ".png", ".txt"
                };

                if (!allowedExtensions.Contains(extension))
                {
                    lblMessage.Text = "Invalid file type.";
                    return;
                }

                if (fuAttachment.PostedFile.ContentLength > 5 * 1024 * 1024)
                {
                    lblMessage.Text = "File size must not exceed 5 MB.";
                    return;
                }
            }

            try
            {
                int ticketId;

                // INSERT TICKET
                using (SqlConnection con = new SqlConnection(conStr))
                {
                    SqlCommand cmd = new SqlCommand(
                        "SP_RaiseTicket", con);

                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add(
                        "@Subject", SqlDbType.NVarChar, 200
                    ).Value = txtSubject.Text.Trim();

                    cmd.Parameters.Add(
                        "@Description", SqlDbType.NVarChar
                    ).Value = txtDescription.Text.Trim();

                    cmd.Parameters.Add(
                        "@Priority", SqlDbType.NVarChar, 20
                    ).Value = ddlPriority.SelectedValue;

                    cmd.Parameters.Add(
                        "@RaisedBy", SqlDbType.Int
                    ).Value = EmployeeId;

                    con.Open();

                    ticketId = Convert.ToInt32(
                        cmd.ExecuteScalar());
                }

                // SAVE ATTACHMENT IF SELECTED
                if (fuAttachment.HasFile)
                {
                    string folderPath = Server.MapPath(
                        "~/TicketUploads/");

                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }

                    string savedFileName =
                        Guid.NewGuid().ToString("N") + extension;

                    savedFilePath =
                        Path.Combine(folderPath, savedFileName);

                    string databaseFilePath =
                        "~/TicketUploads/" + savedFileName;

                    // Save physical file
                    fuAttachment.SaveAs(savedFilePath);

                    // Save attachment details in database
                    using (SqlConnection con = new SqlConnection(conStr))
                    {
                        string query = @"
                            INSERT INTO TicketAttachment
                            (
                                TicketId,
                                FileName,
                                FilePath,
                                UploadedBy
                            )
                            VALUES
                            (
                                @TicketId,
                                @FileName,
                                @FilePath,
                                @UploadedBy
                            )";

                        SqlCommand cmd = new SqlCommand(query, con);

                        cmd.Parameters.AddWithValue(
                            "@TicketId", ticketId);

                        cmd.Parameters.AddWithValue(
                            "@FileName", originalFileName);

                        cmd.Parameters.AddWithValue(
                            "@FilePath", databaseFilePath);

                        cmd.Parameters.AddWithValue(
                            "@UploadedBy", EmployeeId);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                // SUCCESS MESSAGE
                lblMessage.CssClass =
                    "d-block mb-3 fw-bold text-success";

                lblMessage.Text =
                    "Ticket TKT-" + ticketId +
                    " submitted successfully!";

                // CLEAR FORM
                txtSubject.Text = "";
                txtDescription.Text = "";
                ddlPriority.SelectedIndex = 0;
            }
            catch (Exception)
            {
                // Remove uploaded file if saving its DB record failed
                if (!string.IsNullOrEmpty(savedFilePath) &&
                    File.Exists(savedFilePath))
                {
                    File.Delete(savedFilePath);
                }

                lblMessage.Text =
                    "Something went wrong while submitting the ticket. Please try again.";
            }
        }
    }
}
