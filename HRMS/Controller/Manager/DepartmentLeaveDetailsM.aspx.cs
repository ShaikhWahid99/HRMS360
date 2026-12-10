using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller.Manager
{
    public partial class DepartmentLeaveDetailsM : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindDepartmentLeaves();
            }
        }

        private void BindDepartmentLeaves()
        {
            // Your database binding code
        }

        protected void gvDepartmentLeaves_RowCommand(
            object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DeleteLeave")
            {
                int leaveTypeId = Convert.ToInt32(e.CommandArgument);

                // Call your delete service method here

                BindDepartmentLeaves();
            }
        }
    }
}