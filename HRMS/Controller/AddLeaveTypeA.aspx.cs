using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class AddLeaveTypeA : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnShowForm_Click(object sender, EventArgs e)
        {

        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {

        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {

        }
        public string GetStatusBadge(object status)
        {
            string value = Convert.ToString(status);

            if (value == "Active")
            {
                return "<span class='badge bg-success'>Active</span>";
            }
            else if (value == "Inactive")
            {
                return "<span class='badge bg-danger'>Inactive</span>";
            }
            else
            {
                return "<span class='badge bg-secondary'>" +
                       Server.HtmlEncode(value) +
                       "</span>";
            }
        }
        protected void rptLeaveTypes_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            //if (e.CommandName == "DeleteLeave")
            //{
            //    int id = Convert.ToInt32(e.CommandArgument);

            //    SqlConnection con = new SqlConnection(cs);

            //    string query = "DELETE FROM LeaveType WHERE LeaveTypeId = " + id;

            //    SqlCommand cmd = new SqlCommand(query, con);

            //    con.Open();
            //    cmd.ExecuteNonQuery();
            //    con.Close();

            //    BindLeaveTypes();

            //    lblMessage.Text = "Leave Type Deleted Successfully";
            //    pnlMessage.Visible = true;
            //}
        }
    }
}