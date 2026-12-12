using HRMS.Interface;
using HRMS.Models;
using HRMS.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller.Admin
{
    public partial class AddLeaveTypeA : System.Web.UI.Page
    {
        /*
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
        */
        IAdminLeaveTypeService leaveTypeService = new AdminLeaveTypeService();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindLeaveTypes();
            }
        }

        private void ShowMessage(string message)
        {
            lblMessage.Text = message;
            pnlMessage.Visible = !string.IsNullOrWhiteSpace(message);
        }

        private void BindLeaveTypes()
        {
            List<AdminLeaveTypeModel> list = leaveTypeService.GetLeaveTypes();
            rptLeaveTypes.DataSource = list;
            rptLeaveTypes.DataBind();
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            string leaveTypeName = txtLeaveType.Text.Trim();

            if (string.IsNullOrWhiteSpace(leaveTypeName))
            {
                ShowMessage("Please enter Leave Type.");
                return;
            }

            string msg = leaveTypeService.AddLeaveType(leaveTypeName, "Active");
            txtLeaveType.Text = string.Empty;

            BindLeaveTypes();
            ShowMessage(msg);
        }

        protected void rptLeaveTypes_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "DeleteLeaveType")
            {
                int leaveTypeId = Convert.ToInt32(e.CommandArgument);
                string msg = leaveTypeService.DeleteLeaveType(leaveTypeId);

                BindLeaveTypes();
                ShowMessage(msg);
            }
        }
    }
}