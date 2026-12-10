
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller.Employee
{
    public partial class EmployeeTicketsDetail : System.Web.UI.Page
    {
        string conStr = ConfigurationManager
            .ConnectionStrings["DBConn"].ConnectionString;

        // Temporary Employee ID for testing
        int EmployeeId = 38;

        private DataTable historyTable;
        private DataTable attachmentTable;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadTicketDetails();
            }
        }

        // GET EMPLOYEE TICKET DATA
        private DataTable GetTicketData()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                SqlCommand cmd = new SqlCommand(
                    "SP_GetEmployeeTickets", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue(
                    "@EmployeeId", EmployeeId);

                SqlDataAdapter da = new SqlDataAdapter(cmd);

                DataTable dt = new DataTable();

                da.Fill(dt);

                return dt;
            }
        }

        // LOAD TICKET DETAILS
        private void LoadTicketDetails()
        {
            try
            {
                DataTable dt = GetTicketData();

                LoadTicketHistory();
                LoadTicketAttachments();

                rptTicketDetails.DataSource = dt;
                rptTicketDetails.DataBind();

                gvTicketDetails.DataSource = dt;
                gvTicketDetails.DataBind();

                lblNoTickets.Visible = dt.Rows.Count == 0;
            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
            }
        }

        // LOAD COMMENTS AND SOLUTIONS
        private void LoadTicketHistory()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                SqlCommand cmd = new SqlCommand(
                    "SP_GetEmployeeTicketHistory", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue(
                    "@EmployeeId", EmployeeId);

                SqlDataAdapter da = new SqlDataAdapter(cmd);

                historyTable = new DataTable();

                da.Fill(historyTable);
            }
        }

        // LOAD ATTACHMENTS
        private void LoadTicketAttachments()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                SqlCommand cmd = new SqlCommand(
                    "SP_GetEmployeeTicketAttachments", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue(
                    "@EmployeeId", EmployeeId);

                SqlDataAdapter da = new SqlDataAdapter(cmd);

                attachmentTable = new DataTable();

                da.Fill(attachmentTable);
            }
        }

        // BIND HISTORY AND ATTACHMENTS
        protected void rptTicketDetails_ItemDataBound(
            object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item ||
                e.Item.ItemType == ListItemType.AlternatingItem)
            {
                int ticketId = Convert.ToInt32(
                    DataBinder.Eval(
                        e.Item.DataItem, "TicketId"));

                // HISTORY
                Repeater rptHistory =
                    (Repeater)e.Item.FindControl(
                        "rptTicketHistory");

                Label lblNoHistory =
                    (Label)e.Item.FindControl(
                        "lblNoHistory");

                if (rptHistory != null && historyTable != null)
                {
                    DataView historyView =
                        new DataView(historyTable);

                    historyView.RowFilter =
                        "TicketId = " + ticketId;

                    rptHistory.DataSource = historyView;
                    rptHistory.DataBind();

                    if (lblNoHistory != null)
                    {
                        lblNoHistory.Visible =
                            historyView.Count == 0;
                    }
                }

                // ATTACHMENTS
                Repeater rptAttachments =
                    (Repeater)e.Item.FindControl(
                        "rptTicketAttachments");

                Label lblNoAttachments =
                    (Label)e.Item.FindControl(
                        "lblNoAttachments");

                if (rptAttachments != null &&
                    attachmentTable != null)
                {
                    DataView attachmentView =
                        new DataView(attachmentTable);

                    attachmentView.RowFilter =
                        "TicketId = " + ticketId;

                    rptAttachments.DataSource =
                        attachmentView;

                    rptAttachments.DataBind();

                    if (lblNoAttachments != null)
                    {
                        lblNoAttachments.Visible =
                            attachmentView.Count == 0;
                    }
                }
            }
        }

        // CARD VIEW
        protected void btnCardView_Click(
            object sender, EventArgs e)
        {
            pnlCardView.Visible = true;
            pnlListView.Visible = false;

            LoadTicketDetails();
        }

        // LIST VIEW
        protected void btnListView_Click(
            object sender, EventArgs e)
        {
            pnlCardView.Visible = false;
            pnlListView.Visible = true;

            LoadTicketDetails();
        }

        // EXPORT EXCEL
        protected void btnExportExcel_Click(
            object sender, EventArgs e)
        {
            try
            {
                DataTable dt = GetTicketData();

                StringBuilder csv = new StringBuilder();

                csv.AppendLine(
                    "Ticket No,Subject,Description,Priority,Status,Raised By,Assigned To,Created Date,Assigned Date,Started Date,Resolved Date,Closed Date");

                foreach (DataRow row in dt.Rows)
                {
                    csv.AppendLine(
                        CsvValue(row["TicketNo"]) + "," +
                        CsvValue(row["Subject"]) + "," +
                        CsvValue(row["TicketDescription"]) + "," +
                        CsvValue(row["Priority"]) + "," +
                        CsvValue(row["Status"]) + "," +
                        CsvValue(row["RaisedBy"]) + "," +
                        CsvValue(row["AssignedTo"]) + "," +
                        CsvValue(row["CreatedAt"]) + "," +
                        CsvValue(row["AssignedDate"]) + "," +
                        CsvValue(row["StartedDate"]) + "," +
                        CsvValue(row["ResolvedDate"]) + "," +
                        CsvValue(row["ClosedDate"]));
                }

                Response.Clear();
                Response.Buffer = true;
                Response.ContentEncoding = Encoding.UTF8;
                Response.ContentType = "text/csv";

                Response.AddHeader(
                    "Content-Disposition",
                    "attachment;filename=EmployeeTicketDetails.csv");

                Response.BinaryWrite(
                    Encoding.UTF8.GetPreamble());

                Response.Write(csv.ToString());

                Response.End();
            }
            catch (System.Threading.ThreadAbortException)
            {
                // Expected after Response.End()
            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
            }
        }

        // FORMAT CSV VALUES
        private string CsvValue(object value)
        {
            string result = "";

            if (value != null && value != DBNull.Value)
            {
                if (value is DateTime)
                {
                    result = Convert.ToDateTime(value)
                        .ToString("dd-MMM-yyyy hh:mm tt");
                }
                else
                {
                    result = Convert.ToString(value);
                }
            }

            result = result.Replace("\"", "\"\"");

            return "\"" + result + "\"";
        }

        // EXPORT PDF
        protected void btnExportPdf_Click(
            object sender, EventArgs e)
        {
            try
            {
                DataTable dt = GetTicketData();

                StringBuilder html = new StringBuilder();

                html.Append("<!DOCTYPE html>");
                html.Append("<html>");
                html.Append("<head>");
                html.Append("<meta charset='UTF-8'>");
                html.Append("<title>Employee Ticket Details</title>");

                html.Append(@"
                <style>
                    @page {
                        size: A4 landscape;
                        margin: 12mm;
                    }

                    body {
                        font-family: Arial, sans-serif;
                        color: #333;
                        padding: 10px;
                    }

                    h2 {
                        text-align: center;
                        margin-bottom: 10px;
                    }

                    .date {
                        text-align: right;
                        margin-bottom: 20px;
                        font-size: 12px;
                    }

                    table {
                        width: 100%;
                        border-collapse: collapse;
                        table-layout: fixed;
                    }

                    th, td {
                        border: 1px solid #999;
                        padding: 8px;
                        font-size: 10px;
                        text-align: left;
                        overflow-wrap: anywhere;
                    }

                    th {
                        background-color: #eeeeee;
                    }

                    thead {
                        display: table-header-group;
                    }

                    tr {
                        page-break-inside: avoid;
                    }
                </style>");

                html.Append("</head>");
                html.Append("<body>");

                html.Append("<h2>Employee Ticket Details</h2>");

                html.Append("<div class='date'>Generated Date: ");
                html.Append(
                    DateTime.Now.ToString("dd-MMM-yyyy hh:mm tt"));
                html.Append("</div>");

                // TABLE HEADER
                html.Append("<table>");
                html.Append("<thead><tr>");

                html.Append("<th>Ticket No</th>");
                html.Append("<th>Subject</th>");
                html.Append("<th>Description</th>");
                html.Append("<th>Priority</th>");
                html.Append("<th>Status</th>");
                html.Append("<th>Created Date</th>");
                html.Append("<th>Assigned Date</th>");

                html.Append("</tr></thead>");
                html.Append("<tbody>");

                // TABLE DATA
                foreach (DataRow row in dt.Rows)
                {
                    html.Append("<tr>");

                    html.Append("<td>" +
                        HttpUtility.HtmlEncode(
                            Convert.ToString(row["TicketNo"])) +
                        "</td>");

                    html.Append("<td>" +
                        HttpUtility.HtmlEncode(
                            Convert.ToString(row["Subject"])) +
                        "</td>");

                    html.Append("<td>" +
                        HttpUtility.HtmlEncode(
                            Convert.ToString(row["TicketDescription"])) +
                        "</td>");

                    html.Append("<td>" +
                        HttpUtility.HtmlEncode(
                            Convert.ToString(row["Priority"])) +
                        "</td>");

                    html.Append("<td>" +
                        HttpUtility.HtmlEncode(
                            Convert.ToString(row["Status"])) +
                        "</td>");

                    html.Append("<td>" +
                        HttpUtility.HtmlEncode(
                            FormatDate(row["CreatedAt"])) +
                        "</td>");

                    html.Append("<td>" +
                        HttpUtility.HtmlEncode(
                            FormatDate(row["AssignedDate"])) +
                        "</td>");

                    html.Append("</tr>");
                }

                html.Append("</tbody>");
                html.Append("</table>");

                // RESET ORIGINAL PAGE FORM TARGET
                html.Append(@"
                <script>
                    window.onload = function () {

                        if (window.opener &&
                            !window.opener.closed) {

                            var forms =
                                window.opener.document.forms;

                            for (var i = 0; i < forms.length; i++) {
                                forms[i].removeAttribute('target');
                            }
                        }

                        window.focus();

                        setTimeout(function () {
                            window.print();
                        }, 500);
                    };
                </script>");

                html.Append("</body>");
                html.Append("</html>");

                // SEND HTML TO THE PRINT WINDOW
                Response.Clear();
                Response.Buffer = true;
                Response.ContentType = "text/html";
                Response.ContentEncoding = Encoding.UTF8;

                Response.Write(html.ToString());
                Response.End();
            }
            catch (System.Threading.ThreadAbortException)
            {
                // Expected after Response.End()
            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
            }
        }

        // FORMAT DATE
        private string FormatDate(object value)
        {
            if (value == null || value == DBNull.Value)
            {
                return "-";
            }

            return Convert.ToDateTime(value)
                .ToString("dd-MMM-yyyy hh:mm tt");
        }
    }
}
