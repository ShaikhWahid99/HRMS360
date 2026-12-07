using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class ViewMyLeaveRequest : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        private void BindLeaveBalance()
        {
            // Get leave balance data from your service.

            // Example:
            // var data = LeaveService.GetEmployeeLeaveBalance();

            // rptLeaveBalance.DataSource = data;
            // rptLeaveBalance.DataBind();
        }


        // Bind My Leave Requests

        private void BindMyLeaveRequests()
        {
            // Get employee leave requests from your service.

            // Example:
            // var data = LeaveService.GetMyLeaveRequests();

            // gvMyLeaveRequests.DataSource = data;
            // gvMyLeaveRequests.DataBind();
        }


        // Display Leave Status

        protected string GetLeaveStatus(object status)
        {
            if (status == null || status == DBNull.Value)
            {
                return "Pending";
            }

            return status.ToString();
        }


        // Apply Status CSS

        protected string GetLeaveStatusClass(object status)
        {
            string value = GetLeaveStatus(status);

            if (value == "Approved")
            {
                return "badge bg-success";
            }
            else if (value == "Rejected")
            {
                return "badge bg-danger";
            }
            else
            {
                return "badge bg-warning";
            }
        }
    }
}