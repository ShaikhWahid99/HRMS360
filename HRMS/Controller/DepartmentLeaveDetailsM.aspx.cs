using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class DepartmentLeaveDetailsM : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
           
        }

        protected void rptDepartmentLeave_ItemCommand(
             object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "DeleteDepartmentLeave")
            {
                int id = Convert.ToInt32(e.CommandArgument);

                // Call your delete service method here.

                // BindDepartmentLeaves();
            }
        }

        protected void rptDepartmentLeave_ItemDataBound(
            object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item ||
                e.Item.ItemType == ListItemType.AlternatingItem)
            {
                Label lblStatus =
                    (Label)e.Item.FindControl("lblStatus");

                if (lblStatus != null)
                {
                    if (lblStatus.Text == "Active")
                    {
                        lblStatus.CssClass = "leave-status active";
                    }
                    else
                    {
                        lblStatus.CssClass = "leave-status inactive";
                    }
                }
            }
        }

        protected void btnUpdateLeave_Click(
            object sender, EventArgs e)
        {
            // Update functionality will go here.
        }
    }
}