
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller.Manager
{
    public partial class ManagerTickets : System.Web.UI.Page
    {
        string conString = ConfigurationManager
            .ConnectionStrings["DBConn"].ConnectionString;

        // Temporary Manager ID for testing
        int managerId = 35;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDashboard();
                LoadPendingTickets();
            }
        }

        // =========================================
        // LOAD DASHBOARD
        // =========================================

        private void LoadDashboard()
        {
            using (SqlConnection con = new SqlConnection(conString))
            {
                using (SqlCommand cmd = new SqlCommand(
                    "SP_GetManagerTicketDashboard", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@ManagerId", SqlDbType.Int).Value =
                        managerId;

                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            lblTotalTickets.Text =
                                Convert.ToInt32(dr["TotalTickets"]).ToString();

                            lblInProgressTickets.Text =
                                Convert.ToInt32(
                                    dr["InProgress"] == DBNull.Value
                                    ? 0 : dr["InProgress"]).ToString();

                            lblHighPriorityTickets.Text =
                                Convert.ToInt32(
                                    dr["HighPriority"] == DBNull.Value
                                    ? 0 : dr["HighPriority"]).ToString();

                            lblLowPriorityTickets.Text =
                                Convert.ToInt32(
                                    dr["LowPriority"] == DBNull.Value
                                    ? 0 : dr["LowPriority"]).ToString();
                        }
                    }
                }
            }
        }

        // =========================================
        // LOAD PENDING TICKETS
        // =========================================

        private void LoadPendingTickets()
        {
            using (SqlConnection con = new SqlConnection(conString))
            {
                using (SqlCommand cmd = new SqlCommand(
                    "SP_GetPendingTickets", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Pass logged-in manager ID
                    cmd.Parameters.Add("@ManagerId", SqlDbType.Int).Value =
                        managerId;

                    SqlDataAdapter da = new SqlDataAdapter(cmd);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    // Card View
                    rptManagerTickets.DataSource = dt;
                    rptManagerTickets.DataBind();

                    // List View
                    rptManagerTicketList.DataSource = dt;
                    rptManagerTicketList.DataBind();

                    // No Tickets Message
                    lblNoTickets.Visible = dt.Rows.Count == 0;

                    // Pending Ticket Count
                    lblPendingCount.Text =
                        "Pending Tickets: " + dt.Rows.Count;
                }
            }
        }

        // =========================================
        // LOAD EMPLOYEES
        // =========================================

        private void BindEmployees(DropDownList ddl)
        {
            using (SqlConnection con = new SqlConnection(conString))
            {
                string query = @"
                    SELECT
                        UserId,
                        FirstName + ' ' + LastName AS EmployeeName
                    FROM [User]
                    WHERE RoleId = 10
                      AND Status = 'Active'
                    ORDER BY FirstName";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        ddl.DataSource = dr;
                        ddl.DataTextField = "EmployeeName";
                        ddl.DataValueField = "UserId";
                        ddl.DataBind();
                    }
                }
            }

            ddl.Items.Insert(
                0,
                new ListItem("-- Select Employee --", ""));
        }

        // =========================================
        // COMMON ASSIGNMENT CONTROL METHOD
        // =========================================

        private void BindAssignmentControls(RepeaterItem item)
        {
            DataRowView row = item.DataItem as DataRowView;

            int assignedTo = 0;

            if (row != null &&
                row.Row.Table.Columns.Contains("AssignedTo") &&
                row["AssignedTo"] != DBNull.Value)
            {
                assignedTo = Convert.ToInt32(row["AssignedTo"]);
            }

            // Allow assignment when:
            // 1. Ticket is not assigned to anyone.
            // 2. Ticket is assigned directly to this manager by Admin.

            bool canAssign =
                assignedTo == 0 || assignedTo == managerId;

            DropDownList ddl =
                (DropDownList)item.FindControl("ddlAssignEmployee");

            TextBox txtComment =
                (TextBox)item.FindControl("txtAssignmentComment");

            Button btn =
                (Button)item.FindControl("btnAssignTicket");

            if (ddl != null)
            {
                ddl.Visible = canAssign;

                if (canAssign)
                {
                    BindEmployees(ddl);
                }
            }

            if (txtComment != null)
            {
                txtComment.Visible = canAssign;
            }

            if (btn != null)
            {
                btn.Visible = canAssign;
            }
        }

        // =========================================
        // CARD VIEW DROPDOWN
        // =========================================

        protected void rptManagerTickets_ItemDataBound(
            object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item ||
                e.Item.ItemType == ListItemType.AlternatingItem)
            {
                BindAssignmentControls(e.Item);
            }
        }

        // =========================================
        // LIST VIEW DROPDOWN
        // =========================================

        protected void rptManagerTicketList_ItemDataBound(
            object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item ||
                e.Item.ItemType == ListItemType.AlternatingItem)
            {
                BindAssignmentControls(e.Item);
            }
        }

        // =========================================
        // ASSIGN TICKET
        // =========================================

        protected void btnAssignTicket_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            RepeaterItem item =
                (RepeaterItem)btn.NamingContainer;

            HiddenField hfTicketId =
                (HiddenField)item.FindControl("hfTicketId");

            DropDownList ddl =
                (DropDownList)item.FindControl("ddlAssignEmployee");

            TextBox txtComment =
                (TextBox)item.FindControl("txtAssignmentComment");

            // Check employee selection
            if (ddl == null || ddl.SelectedValue == "")
            {
                ClientScript.RegisterStartupScript(
                    this.GetType(),
                    "alert",
                    "alert('Please select an employee.');",
                    true);

                return;
            }

            if (hfTicketId == null ||
                string.IsNullOrWhiteSpace(hfTicketId.Value))
            {
                ClientScript.RegisterStartupScript(
                    this.GetType(),
                    "ticketAlert",
                    "alert('Ticket ID not found.');",
                    true);

                return;
            }

            int ticketId = Convert.ToInt32(hfTicketId.Value);

            int employeeId = Convert.ToInt32(ddl.SelectedValue);

            string message = "";

            // Assign ticket
            using (SqlConnection con = new SqlConnection(conString))
            {
                using (SqlCommand cmd = new SqlCommand(
                    "SP_AssignTicket", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@TicketId", SqlDbType.Int).Value =
                        ticketId;

                    cmd.Parameters.Add("@AssignedTo", SqlDbType.Int).Value =
                        employeeId;

                    cmd.Parameters.Add("@AssignedBy", SqlDbType.Int).Value =
                        managerId;

                    con.Open();

                    message = Convert.ToString(cmd.ExecuteScalar());
                }
            }

            // If assignment is successful
            if (message == "Ticket assigned successfully")
            {
                // Save assignment comment if entered
                if (txtComment != null &&
                    !string.IsNullOrWhiteSpace(txtComment.Text))
                {
                    using (SqlConnection con =
                        new SqlConnection(conString))
                    {
                        using (SqlCommand cmd = new SqlCommand(
                            "SP_AddTicketComment", con))
                        {
                            cmd.CommandType =
                                CommandType.StoredProcedure;

                            cmd.Parameters.Add(
                                "@TicketId", SqlDbType.Int).Value =
                                ticketId;

                            cmd.Parameters.Add(
                                "@ReplyMessage", SqlDbType.NVarChar).Value =
                                txtComment.Text.Trim();

                            cmd.Parameters.Add(
                                "@RepliedBy", SqlDbType.Int).Value =
                                managerId;

                            con.Open();

                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                // Refresh ticket list and dashboard
                LoadPendingTickets();

                LoadDashboard();
            }

            ClientScript.RegisterStartupScript(
                this.GetType(),
                "assignAlert",
                "alert('" +
                HttpUtility.JavaScriptStringEncode(message) +
                "');",
                true);
        }

        // =========================================
        // LIST VIEW
        // =========================================

        protected void btnListView_Click(object sender, EventArgs e)
        {
            pnlCardView.Visible = false;
            pnlListView.Visible = true;
        }

        // =========================================
        // CARD VIEW
        // =========================================

        protected void btnCardView_Click(object sender, EventArgs e)
        {
            pnlCardView.Visible = true;
            pnlListView.Visible = false;
        }

        // =========================================
        // PRIORITY BADGE
        // =========================================

        public string GetPriorityClass(object priority)
        {
            string value = Convert.ToString(priority);

            if (value.Equals(
                "High", StringComparison.OrdinalIgnoreCase))
            {
                return "ticket-priority priority-high";
            }
            else if (value.Equals(
                "Medium", StringComparison.OrdinalIgnoreCase))
            {
                return "ticket-priority priority-medium";
            }
            else
            {
                return "ticket-priority priority-low";
            }
        }

        // =========================================
        // GET MANAGER TICKETS FOR EXPORT
        // =========================================

        private DataTable GetTicketExportData()
        {
            using (SqlConnection con = new SqlConnection(conString))
            {
                using (SqlCommand cmd = new SqlCommand(
                    "SP_GetManagerTickets", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@ManagerId", SqlDbType.Int).Value =
                        managerId;

                    SqlDataAdapter da = new SqlDataAdapter(cmd);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    return dt;
                }
            }
        }

        // =========================================
        // CSV VALUE FORMATTING
        // =========================================

        private string CsvValue(object value)
        {
            string text = value == DBNull.Value
                ? ""
                : Convert.ToString(value);

            return "\"" + text.Replace("\"", "\"\"") + "\"";
        }

        // =========================================
        // EXPORT EXCEL (CSV)
        // =========================================

        protected void lnkExportExcel_Click(object sender, EventArgs e)
        {
            DataTable dt = GetTicketExportData();

            StringBuilder csv = new StringBuilder();

            csv.AppendLine(
                "Ticket ID,Ticket Title,Category,Subject,Assigned By,Assigned To,Priority,Status,Description,Comments Count,Created Date");

            foreach (DataRow row in dt.Rows)
            {
                csv.Append(CsvValue(row["TicketId"]) + ",");
                csv.Append(CsvValue(row["TicketTitle"]) + ",");
                csv.Append(CsvValue(row["EventCategory"]) + ",");
                csv.Append(CsvValue(row["Subject"]) + ",");
                csv.Append(CsvValue(row["AssignedByName"]) + ",");
                csv.Append(CsvValue(row["AssignedToName"]) + ",");
                csv.Append(CsvValue(row["Priority"]) + ",");
                csv.Append(CsvValue(row["Status"]) + ",");
                csv.Append(CsvValue(row["TicketDescription"]) + ",");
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
                "attachment;filename=ManagerTicketDetails.csv");

            Response.ContentEncoding = Encoding.UTF8;

            Response.Write("\uFEFF" + csv.ToString());

            Response.Flush();

            Response.End();
        }

        // =========================================
        // EXPORT PDF (PRINT AND SAVE AS PDF)
        // =========================================

        protected void lnkExportPdf_Click(object sender, EventArgs e)
        {
            DataTable dt = GetTicketExportData();

            StringBuilder html = new StringBuilder();

            html.Append("<html>");
            html.Append("<head>");
            html.Append("<title>Manager Ticket Details</title>");

            html.Append(@"
                <style>
                    body {
                        font-family: Arial;
                        padding: 20px;
                    }

                    h2 {
                        text-align: center;
                        margin-bottom: 20px;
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

            html.Append("<h2>Manager Ticket Details Report</h2>");

            html.Append("<table>");

            html.Append("<tr>");
            html.Append("<th>Ticket ID</th>");
            html.Append("<th>Title</th>");
            html.Append("<th>Category</th>");
            html.Append("<th>Subject</th>");
            html.Append("<th>Assigned By</th>");
            html.Append("<th>Assigned To</th>");
            html.Append("<th>Priority</th>");
            html.Append("<th>Status</th>");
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
                    HttpUtility.HtmlEncode(row["AssignedByName"].ToString()) +
                    "</td>");

                html.Append("<td>" +
                    HttpUtility.HtmlEncode(row["AssignedToName"].ToString()) +
                    "</td>");

                html.Append("<td>" +
                    HttpUtility.HtmlEncode(row["Priority"].ToString()) +
                    "</td>");

                html.Append("<td>" +
                    HttpUtility.HtmlEncode(row["Status"].ToString()) +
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
    }
}
