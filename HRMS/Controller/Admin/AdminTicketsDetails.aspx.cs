
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web;
using System.Web.UI;

namespace HRMS.Controller.Admin
{
    public partial class AdminTicketsDetails : System.Web.UI.Page
    {
        string conString = ConfigurationManager
            .ConnectionStrings["DBConn"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadAllTickets();

                int ticketId;

                if (int.TryParse(Request.QueryString["TicketId"], out ticketId))
                {
                    LoadSelectedTicket(ticketId);
                }
            }
        }

        // Load All Tickets
        private void LoadAllTickets()
        {
            using (SqlConnection con = new SqlConnection(conString))
            {
                using (SqlCommand cmd = new SqlCommand(
                    "SP_GetTicketDetailsList", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter da = new SqlDataAdapter(cmd);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    rptTicketDetails.DataSource = dt;
                    rptTicketDetails.DataBind();
                }
            }
        }

        // Load Selected Ticket
        private void LoadSelectedTicket(int ticketId)
        {
            using (SqlConnection con = new SqlConnection(conString))
            {
                using (SqlCommand cmd = new SqlCommand(
                    "SP_GetTicketDetails", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@TicketId", SqlDbType.Int).Value =
                        ticketId;

                    SqlDataAdapter da = new SqlDataAdapter(cmd);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        DataRow row = dt.Rows[0];

                        pnlReply.Visible = true;

                        lblReplyTicketId.Text =
                            row["TicketId"].ToString();

                        lblReplyTicketTitle.Text =
                            Server.HtmlEncode(row["TicketTitle"].ToString());

                        lblReplySubject.Text =
                            Server.HtmlEncode(row["Subject"].ToString());

                        LoadTicketReplies(ticketId);
                    }
                    else
                    {
                        pnlReply.Visible = false;
                        ShowMessage("Ticket not found.", false);
                    }
                }
            }
        }

        // Load Ticket Replies
        private void LoadTicketReplies(int ticketId)
        {
            using (SqlConnection con = new SqlConnection(conString))
            {
                using (SqlCommand cmd = new SqlCommand(
                    "SP_GetTicketReplies", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@TicketId", SqlDbType.Int).Value =
                        ticketId;

                    SqlDataAdapter da = new SqlDataAdapter(cmd);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    rptReplies.DataSource = dt;
                    rptReplies.DataBind();

                    lblNoReplies.Visible = dt.Rows.Count == 0;
                }
            }
        }

        // Post New Reply
        protected void btnPostReply_Click(object sender, EventArgs e)
        {
            int ticketId;

            if (!int.TryParse(Request.QueryString["TicketId"], out ticketId))
            {
                ShowMessage("Invalid Ticket ID.", false);
                return;
            }

            string replyMessage = txtReply.Text.Trim();

            if (string.IsNullOrEmpty(replyMessage))
            {
                ShowMessage("Please enter your reply.", false);
                return;
            }

            using (SqlConnection con = new SqlConnection(conString))
            {
                using (SqlCommand cmd = new SqlCommand(
                    "SP_AddTicketReply", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@TicketId", SqlDbType.Int).Value =
                        ticketId;

                    cmd.Parameters.Add("@ReplyMessage", SqlDbType.NVarChar, -1).Value =
                        replyMessage;

                    // Temporary Admin value for testing
                    cmd.Parameters.Add("@RepliedBy", SqlDbType.NVarChar, 100).Value =
                        "admin";

                    con.Open();

                    cmd.ExecuteNonQuery();
                }
            }

            txtReply.Text = "";

            LoadAllTickets();
            LoadSelectedTicket(ticketId);

            ShowMessage("Reply posted successfully!", true);
        }

        // Get Ticket Data For Export
        private DataTable GetTicketExportData()
        {
            using (SqlConnection con = new SqlConnection(conString))
            {
                using (SqlCommand cmd = new SqlCommand(
                    "SP_GetTicketDetailsList", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter da = new SqlDataAdapter(cmd);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    return dt;
                }
            }
        }

        // CSV Value Formatting
        private string CsvValue(object value)
        {
            string text = value == DBNull.Value
                ? ""
                : Convert.ToString(value);

            return "\"" + text.Replace("\"", "\"\"") + "\"";
        }

        // Export Excel
        protected void lnkExportExcel_Click(object sender, EventArgs e)
        {
            DataTable dt = GetTicketExportData();

            StringBuilder csv = new StringBuilder();

            csv.AppendLine(
                "Ticket ID,Ticket Title,Category,Subject,Priority,Status,Description,Assigned By,Assigned To,Comments Count,Created Date");

            foreach (DataRow row in dt.Rows)
            {
                csv.Append(CsvValue(row["TicketId"]) + ",");
                csv.Append(CsvValue(row["TicketTitle"]) + ",");
                csv.Append(CsvValue(row["EventCategory"]) + ",");
                csv.Append(CsvValue(row["Subject"]) + ",");
                csv.Append(CsvValue(row["Priority"]) + ",");
                csv.Append(CsvValue(row["Status"]) + ",");
                csv.Append(CsvValue(row["TicketDescription"]) + ",");
                csv.Append(CsvValue(row["AssignedByName"]) + ",");
                csv.Append(CsvValue(row["AssignedToName"]) + ",");
                csv.Append(CsvValue(row["CommentsCount"]) + ",");
                csv.Append(CsvValue(
                    Convert.ToDateTime(row["CreatedAt"])
                    .ToString("dd-MM-yyyy HH:mm:ss")));

                csv.AppendLine();
            }

            Response.Clear();
            Response.Buffer = true;

            Response.ContentType = "text/csv";

            Response.AddHeader(
                "Content-Disposition",
                "attachment;filename=TicketDetails.csv");

            Response.ContentEncoding = Encoding.UTF8;

            Response.Write("\uFEFF" + csv.ToString());

            Response.Flush();

            Response.End();
        }

        // Export PDF (Print / Save as PDF)
        protected void lnkExportPdf_Click(object sender, EventArgs e)
        {
            DataTable dt = GetTicketExportData();

            StringBuilder html = new StringBuilder();

            html.Append("<html>");
            html.Append("<head>");
            html.Append("<title>Ticket Details</title>");

            html.Append(@"
                <style>
                    body {
                        font-family: Arial;
                        padding: 20px;
                    }

                    h2 {
                        text-align: center;
                    }

                    table {
                        width: 100%;
                        border-collapse: collapse;
                    }

                    th, td {
                        border: 1px solid #ccc;
                        padding: 8px;
                        text-align: left;
                        font-size: 12px;
                    }

                    th {
                        background: #eeeeee;
                    }

                    @media print {
                        body {
                            padding: 0;
                        }
                    }
                </style>
            ");

            html.Append("</head>");
            html.Append("<body>");

            html.Append("<h2>Ticket Details Report</h2>");

            html.Append("<table>");

            html.Append("<tr>");
            html.Append("<th>Ticket ID</th>");
            html.Append("<th>Title</th>");
            html.Append("<th>Category</th>");
            html.Append("<th>Subject</th>");
            html.Append("<th>Priority</th>");
            html.Append("<th>Status</th>");
            html.Append("<th>Assigned To</th>");
            html.Append("<th>Comments</th>");
            html.Append("<th>Created Date</th>");
            html.Append("</tr>");

            foreach (DataRow row in dt.Rows)
            {
                html.Append("<tr>");

                html.Append("<td>" +
                    HttpUtility.HtmlEncode(row["TicketId"].ToString()) +
                    "</td>");

                html.Append("<td>" +
                    HttpUtility.HtmlEncode(row["TicketTitle"].ToString()) +
                    "</td>");

                html.Append("<td>" +
                    HttpUtility.HtmlEncode(row["EventCategory"].ToString()) +
                    "</td>");

                html.Append("<td>" +
                    HttpUtility.HtmlEncode(row["Subject"].ToString()) +
                    "</td>");

                html.Append("<td>" +
                    HttpUtility.HtmlEncode(row["Priority"].ToString()) +
                    "</td>");

                html.Append("<td>" +
                    HttpUtility.HtmlEncode(row["Status"].ToString()) +
                    "</td>");

                html.Append("<td>" +
                    HttpUtility.HtmlEncode(row["AssignedToName"].ToString()) +
                    "</td>");

                html.Append("<td>" +
                    HttpUtility.HtmlEncode(row["CommentsCount"].ToString()) +
                    "</td>");

                html.Append("<td>" +
                    Convert.ToDateTime(row["CreatedAt"])
                    .ToString("dd-MM-yyyy HH:mm") +
                    "</td>");

                html.Append("</tr>");
            }

            html.Append("</table>");

            html.Append(@"
                <script>
                    window.onload = function () {
                        window.print();
                    };
                </script>
            ");

            html.Append("</body>");
            html.Append("</html>");

            Response.Clear();
            Response.Buffer = true;

            Response.ContentType = "text/html";

            Response.Write(html.ToString());

            Response.Flush();

            Response.End();
        }

        // Display Message
        private void ShowMessage(string message, bool success)
        {
            lblMessage.Text = Server.HtmlEncode(message);

            lblMessage.Visible = true;

            lblMessage.CssClass = success
                ? "alert alert-success d-block"
                : "alert alert-danger d-block";
        }
    }
}
