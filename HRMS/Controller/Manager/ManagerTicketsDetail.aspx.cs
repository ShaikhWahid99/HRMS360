
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace HRMS.Controller.Manager
{
    public partial class ManagerTicketDetails : System.Web.UI.Page
    {
        string conString = ConfigurationManager
            .ConnectionStrings["DBConn"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadAllTickets();
            }
        }

        private void LoadAllTickets()
        {
            using (SqlConnection con = new SqlConnection(conString))
            {
                using (SqlCommand cmd = new SqlCommand(
                    "SP_GetAllManagerTickets", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter da = new SqlDataAdapter(cmd);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    gvTicketDetails.DataSource = dt;
                    gvTicketDetails.DataBind();

                    lblTotalTickets.Text =
                        "Total Tickets: " + dt.Rows.Count;

                    lblNoTickets.Visible = dt.Rows.Count == 0;
                }
            }
        }
    }
}
