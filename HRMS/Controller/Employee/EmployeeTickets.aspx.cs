
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller.Employee
{
    public partial class EmployeeTickets : System.Web.UI.Page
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
                LoadEmployeeTickets();
            }
        }

        // LOAD EMPLOYEE TICKETS
        private void LoadEmployeeTickets()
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

                // Load history and attachments
                LoadTicketHistory();
                LoadTicketAttachments();

                // Bind card view
                rptEmployeeTickets.DataSource = dt;
                rptEmployeeTickets.DataBind();

                // Bind list view
                rptEmployeeTicketList.DataSource = dt;
                rptEmployeeTicketList.DataBind();

                lblNoTickets.Visible = dt.Rows.Count == 0;

                // Dashboard counts
                int total = dt.Rows.Count;
                int inProgress = 0;
                int high = 0;
                int low = 0;

                foreach (DataRow row in dt.Rows)
                {
                    if (row["Status"].ToString() == "In Progress")
                        inProgress++;

                    if (row["Priority"].ToString() == "High")
                        high++;

                    if (row["Priority"].ToString() == "Low")
                        low++;
                }

                lblTotalTickets.Text = total.ToString();
                lblInProgressTickets.Text = inProgress.ToString();
                lblHighPriorityTickets.Text = high.ToString();
                lblLowPriorityTickets.Text = low.ToString();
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

        // LOAD TICKET ATTACHMENTS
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

        // BIND HISTORY AND ATTACHMENTS TO EACH TICKET
        protected void rptEmployeeTickets_ItemDataBound(
            object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item ||
                e.Item.ItemType == ListItemType.AlternatingItem)
            {
                int ticketId = Convert.ToInt32(
                    DataBinder.Eval(
                        e.Item.DataItem, "TicketId"));

                // COMMENTS AND SOLUTION HISTORY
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

        // TICKET ACTIONS
        protected void rptEmployeeTickets_ItemCommand(
            object source, RepeaterCommandEventArgs e)
        {
            int ticketId = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "Start")
            {
                ExecuteProcedure(
                    "SP_StartTicket", ticketId, true);
            }

            else if (e.CommandName == "Comment")
            {
                TextBox txtComment =
                    (TextBox)e.Item.FindControl(
                        "txtComment");

                if (txtComment == null ||
                    string.IsNullOrWhiteSpace(txtComment.Text))
                {
                    lblMessage.Text =
                        "Please enter a comment.";

                    return;
                }

                using (SqlConnection con =
                    new SqlConnection(conStr))
                {
                    SqlCommand cmd = new SqlCommand(
                        "SP_AddTicketComment", con);

                    cmd.CommandType =
                        CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue(
                        "@TicketId", ticketId);

                    cmd.Parameters.AddWithValue(
                        "@ReplyMessage",
                        txtComment.Text.Trim());

                    cmd.Parameters.AddWithValue(
                        "@RepliedBy", EmployeeId);

                    con.Open();

                    lblMessage.Text =
                        Convert.ToString(cmd.ExecuteScalar());
                }
            }

            else if (e.CommandName == "Resolve")
            {
                TextBox txtSolution =
                    (TextBox)e.Item.FindControl(
                        "txtSolution");

                TextBox txtNotes =
                    (TextBox)e.Item.FindControl(
                        "txtResolutionNotes");

                if (txtSolution == null ||
                    string.IsNullOrWhiteSpace(txtSolution.Text))
                {
                    lblMessage.Text =
                        "Please enter the solution.";

                    return;
                }

                using (SqlConnection con =
                    new SqlConnection(conStr))
                {
                    SqlCommand cmd = new SqlCommand(
                        "SP_ResolveTicket", con);

                    cmd.CommandType =
                        CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue(
                        "@TicketId", ticketId);

                    cmd.Parameters.AddWithValue(
                        "@ResolvedBy", EmployeeId);

                    cmd.Parameters.AddWithValue(
                        "@Solution", txtSolution.Text.Trim());

                    cmd.Parameters.AddWithValue(
                        "@ResolutionNotes",
                        txtNotes.Text.Trim());

                    con.Open();

                    lblMessage.Text =
                        Convert.ToString(cmd.ExecuteScalar());
                }
            }

            else if (e.CommandName == "Close")
            {
                ExecuteSenderProcedure(
                    "SP_CloseTicket", ticketId);
            }

            else if (e.CommandName == "Reopen")
            {
                ExecuteSenderProcedure(
                    "SP_ReopenTicket", ticketId);
            }

            LoadEmployeeTickets();
        }

        // EXECUTE START WORK
        private void ExecuteProcedure(
            string procedureName,
            int ticketId,
            bool includeEmployeeId)
        {
            using (SqlConnection con =
                new SqlConnection(conStr))
            {
                SqlCommand cmd = new SqlCommand(
                    procedureName, con);

                cmd.CommandType =
                    CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue(
                    "@TicketId", ticketId);

                if (includeEmployeeId)
                {
                    cmd.Parameters.AddWithValue(
                        "@EmployeeId", EmployeeId);
                }

                con.Open();

                lblMessage.Text =
                    Convert.ToString(cmd.ExecuteScalar());
            }
        }

        // CLOSE OR REOPEN TICKET
        private void ExecuteSenderProcedure(
            string procedureName, int ticketId)
        {
            using (SqlConnection con =
                new SqlConnection(conStr))
            {
                SqlCommand cmd = new SqlCommand(
                    procedureName, con);

                cmd.CommandType =
                    CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue(
                    "@TicketId", ticketId);

                cmd.Parameters.AddWithValue(
                    "@RaisedBy", EmployeeId);

                con.Open();

                lblMessage.Text =
                    Convert.ToString(cmd.ExecuteScalar());
            }
        }

        // CARD VIEW
        protected void btnCardView_Click(
            object sender, EventArgs e)
        {
            pnlCardView.Visible = true;
            pnlListView.Visible = false;
        }

        // LIST VIEW
        protected void btnListView_Click(
            object sender, EventArgs e)
        {
            pnlCardView.Visible = false;
            pnlListView.Visible = true;
        }

        // PRIORITY COLORS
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
    }
}
