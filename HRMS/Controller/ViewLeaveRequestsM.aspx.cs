using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class ViewLeaveRequestsM : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }


        protected void rptLeaveRequests_ItemCommand(
   object source, RepeaterCommandEventArgs e)
        {
            int leaveId = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "ApproveLeave")
            {
                // Approve leave functionality
            }
            else if (e.CommandName == "RejectLeave")
            {
                // Reject leave functionality
            }
        }
        protected void rptLeaveRequests_ItemDataBound(
    object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item ||
                e.Item.ItemType == ListItemType.AlternatingItem)
            {
                Label lblStatus =
                    (Label)e.Item.FindControl("lblStatus");

                if (lblStatus != null)
                {
                    string status = lblStatus.Text.Trim().ToLower();

                    if (status == "approved")
                        lblStatus.CssClass = "leave-status approved";

                    else if (status == "rejected")
                        lblStatus.CssClass = "leave-status rejected";

                    else
                        lblStatus.CssClass = "leave-status pending";
                }
            }
        }
    }
}