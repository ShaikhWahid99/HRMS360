
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web;
using System.Web.UI.WebControls;

namespace HRMS.Controller.Admin
{
    public partial class AdminTickets : System.Web.UI.Page
    {
        string conString =
            ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadPageData();
            }
        }

        // Load all page data
        private void LoadPageData()
        {
            LoadDashboard();
            LoadDropdowns();
            LoadTickets();
            LoadCategories();
        }


        // Dashboard counts
        private void LoadDashboard()
        {
            using (SqlConnection con = new SqlConnection(conString))
            {
                using (SqlCommand cmd = new SqlCommand("SP_GetTicketDashboard", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    con.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        lblTotalTickets.Text = Convert.ToInt32(dr["TotalTickets"]).ToString();

                        lblInProgressTickets.Text = Convert.ToInt32(
                            dr["InProgress"] == DBNull.Value ? 0 : dr["InProgress"]
                        ).ToString();

                        lblHighPriorityTickets.Text = Convert.ToInt32(
                            dr["HighPriority"] == DBNull.Value ? 0 : dr["HighPriority"]
                        ).ToString();

                        lblLowPriorityTickets.Text = Convert.ToInt32(
                            dr["LowPriority"] == DBNull.Value ? 0 : dr["LowPriority"]
                        ).ToString();
                    }
                }
            }
        }

        // Load category and employee dropdowns


        private void LoadDropdowns()
        {
            using (SqlConnection con = new SqlConnection(conString))
            {
                // 1. Load Categories
                SqlCommand categoryCmd = new SqlCommand(
                    "SP_GetCategories", con);

                categoryCmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter categoryDa = new SqlDataAdapter(categoryCmd);

                DataTable categoryDt = new DataTable();

                categoryDa.Fill(categoryDt);

                ddlEventCategory.Items.Clear();

                ddlEventCategory.DataSource = categoryDt;
                ddlEventCategory.DataTextField = "CategoryName";
                ddlEventCategory.DataValueField = "CategoryName";
                ddlEventCategory.DataBind();

                ddlEventCategory.Items.Insert(
                    0,
                    new ListItem("-- Select Category --", "")
                );


                // 2. Load Employees
                string userQuery = @"
            SELECT
                UserId,
                FirstName + ' ' + LastName AS FullName
            FROM [User]
            ORDER BY FirstName";

                SqlDataAdapter userDa = new SqlDataAdapter(
                    userQuery, con);

                DataTable userDt = new DataTable();

                userDa.Fill(userDt);

                ddlAssignedTo.Items.Clear();

                ddlAssignedTo.DataSource = userDt;
                ddlAssignedTo.DataTextField = "FullName";
                ddlAssignedTo.DataValueField = "UserId";
                ddlAssignedTo.DataBind();

                ddlAssignedTo.Items.Insert(
                    0,
                    new ListItem("-- Select User --", "")
                );
            }
        }



        // Display all tickets

        private void LoadTickets()
        {
            using (SqlConnection con = new SqlConnection(conString))
            {
                using (SqlCommand cmd = new SqlCommand("SP_GetTickets", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        rptTicketList.DataSource = dt;
                        rptTicketList.DataBind();

                        rptTicketCards.DataSource = dt;
                        rptTicketCards.DataBind();

                        lblNoTickets.Visible = dt.Rows.Count == 0;
                    }
                }
            }
        }


        // Display categories and their ticket counts

        private void LoadCategories()
        {
            using (SqlConnection con = new SqlConnection(conString))
            {
                using (SqlCommand cmd = new SqlCommand("SP_GetCategories", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        rptCategories.DataSource = dt;
                        rptCategories.DataBind();
                    }
                }
            }
        }


        protected void lnkExportExcel_Click(object sender, EventArgs e)
        {
            DataTable dt = GetTicketExportData();

            StringBuilder csv = new StringBuilder();

            // Excel column headings
            csv.AppendLine("Ticket ID,Ticket Title,Category,Subject,Assigned By,Assigned To,Priority,Status,Description,Created Date");

            foreach (DataRow row in dt.Rows)
            {
                csv.AppendLine(
                    CsvValue(row["TicketId"]) + "," +
                    CsvValue(row["TicketTitle"]) + "," +
                    CsvValue(row["EventCategory"]) + "," +
                    CsvValue(row["Subject"]) + "," +
                    CsvValue(row["AssignedByName"]) + "," +
                    CsvValue(row["AssignedToName"]) + "," +
                    CsvValue(row["Priority"]) + "," +
                    CsvValue(row["Status"]) + "," +
                    CsvValue(row["TicketDescription"]) + "," +
                    CsvValue(Convert.ToDateTime(row["CreatedAt"]).ToString("dd-MM-yyyy HH:mm:ss"))
                );
            }

            Response.Clear();
            Response.Buffer = true;
            Response.ContentType = "text/csv";
            Response.AddHeader(
                "Content-Disposition",
                "attachment;filename=Tickets.csv");

            Response.ContentEncoding = Encoding.UTF8;
            Response.BinaryWrite(Encoding.UTF8.GetPreamble());
            Response.Write(csv.ToString());
            Response.Flush();
            Response.End();
        }

        private string CsvValue(object value)
        {
            string text = value == DBNull.Value
                ? ""
                : Convert.ToString(value);

            return "\"" + text.Replace("\"", "\"\"") + "\"";
        }


        protected void lnkExportPdf_Click(object sender, EventArgs e)
        {
            DataTable dt = GetTicketExportData();

            StringBuilder html = new StringBuilder();

            html.Append(@"
        <html>
        <head>
            <title>Tickets Report</title>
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
                    font-size: 11px;
                }

                th, td {
                    border: 1px solid #999;
                    padding: 7px;
                    text-align: left;
                }

                th {
                    background-color: #eeeeee;
                }

                @media print {
                    body { padding: 0; }
                }
            </style>
        </head>
        <body>
            <h2>HRMS - Tickets Report</h2>
            <table>
                <tr>
                    <th>ID</th>
                    <th>Title</th>
                    <th>Category</th>
                    <th>Subject</th>
                    <th>Assigned By</th>
                    <th>Assigned To</th>
                    <th>Priority</th>
                    <th>Status</th>
                    <th>Description</th>
                    <th>Created Date</th>
                </tr>");

            foreach (DataRow row in dt.Rows)
            {
                html.Append("<tr>");

                string[] columns = {
            "TicketId",
            "TicketTitle",
            "EventCategory",
            "Subject",
            "AssignedByName",
            "AssignedToName",
            "Priority",
            "Status",
            "TicketDescription",
            "CreatedAt"
        };

                foreach (string column in columns)
                {
                    string value = row[column] == DBNull.Value
                        ? ""
                        : Convert.ToString(row[column]);

                    html.Append("<td>");
                    html.Append(HttpUtility.HtmlEncode(value));
                    html.Append("</td>");
                }

                html.Append("</tr>");
            }

            html.Append(@"
            </table>
            <script>
                window.onload = function() {
                    window.print();
                };
            </script>
        </body>
        </html>");

            Response.Clear();
            Response.Buffer = true;
            Response.ContentType = "text/html";

            Response.Write(html.ToString());
            Response.Flush();

            Response.End();
        }


        private DataTable GetTicketExportData()
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(conString))
            {
                using (SqlCommand cmd =
                    new SqlCommand("SP_GetTickets", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            return dt;
        }



        // Get Admin UserId (Temporary for testing)
        private int GetLoggedInUserId()
        {
            return 1;
        }

        // Create new ticket
        protected void btnCreateTicket_Click(object sender, EventArgs e)
        {
            lblMessage.Visible = false;

            if (string.IsNullOrWhiteSpace(txtTicketTitle.Text) ||
                string.IsNullOrWhiteSpace(ddlEventCategory.SelectedValue) ||
                string.IsNullOrWhiteSpace(txtSubject.Text) ||
                string.IsNullOrWhiteSpace(ddlAssignedTo.SelectedValue))
            {
                ShowMessage(
                    "Please fill all required fields.",
                    "alert alert-danger");
                return;
            }

            int assignedBy = GetLoggedInUserId();

            int assignedTo =
                Convert.ToInt32(ddlAssignedTo.SelectedValue);


            using (SqlConnection con = new SqlConnection(conString))
            {
                using (SqlCommand cmd = new SqlCommand("SP_AddTicket", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@TicketTitle", SqlDbType.NVarChar, 200).Value =
                        txtTicketTitle.Text.Trim();

                    cmd.Parameters.Add("@EventCategory", SqlDbType.NVarChar, -1).Value =
                        ddlEventCategory.SelectedValue;

                    cmd.Parameters.Add("@Subject", SqlDbType.NVarChar, 200).Value =
                        txtSubject.Text.Trim();

                    cmd.Parameters.Add("@AssignedBy", SqlDbType.Int).Value =
                        assignedBy;

                    cmd.Parameters.Add("@AssignedTo", SqlDbType.Int).Value =
                        assignedTo;

                    cmd.Parameters.Add("@TicketDescription", SqlDbType.NVarChar, -1).Value =
                        string.IsNullOrWhiteSpace(txtDescription.Text)
                            ? (object)DBNull.Value
                            : txtDescription.Text.Trim();

                    cmd.Parameters.Add("@Priority", SqlDbType.NVarChar, 50).Value =
                        ddlPriority.SelectedValue;

                    cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 50).Value =
                        ddlStatus.SelectedValue;

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }


            txtTicketTitle.Text = "";
            txtSubject.Text = "";
            txtDescription.Text = "";

            LoadPageData();

            ShowMessage(
                "Ticket created successfully!",
                "alert alert-success");

            ClientScript.RegisterStartupScript(
                this.GetType(),
                "HideTicketModal",
                "bootstrap.Modal.getOrCreateInstance(document.getElementById('createTicketModal')).hide();",
                true);
        }

        // Create category

        protected void btnCreateCategory_Click(object sender, EventArgs e)
        {
            lblMessage.Visible = false;

            string categoryName = txtCategoryName.Text.Trim();

            if (string.IsNullOrEmpty(categoryName))
            {
                ShowMessage("Please enter category name.", "alert alert-danger");
                return;
            }

            using (SqlConnection con = new SqlConnection(conString))
            {
                using (SqlCommand cmd = new SqlCommand("SP_AddCategory", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@CategoryName", SqlDbType.NVarChar, 200).Value =
                        categoryName;

                    con.Open();

                    string result = Convert.ToString(cmd.ExecuteScalar());

                    if (result == "Exists")
                    {
                        ShowMessage(
                            "This category already exists.",
                            "alert alert-danger");
                        return;
                    }
                }
            }

            txtCategoryName.Text = "";

            LoadDropdowns();
            LoadCategories();

            ShowMessage(
                "Category created successfully!",
                "alert alert-success");

            ClientScript.RegisterStartupScript(
                this.GetType(),
                "HideCategoryModal",
                "bootstrap.Modal.getOrCreateInstance(document.getElementById('createCategoryModal')).hide();",
                true);
        }


        // Display messages
        private void ShowMessage(string message, string cssClass)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = cssClass;
            lblMessage.Visible = true;
        }


    }
}
