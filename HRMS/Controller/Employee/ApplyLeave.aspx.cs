using HRMS.Interface;
using HRMS.Services;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services.Description;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller.Employee
{
    public partial class ApplyLeave : System.Web.UI.Page
    {


        private IService sr;
        private int userId;

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);

           

            ViewStateUserKey = Session.SessionID;
            Response.Cache.SetNoStore();

            sr = new ServiceS();

            string email = Session["myEmail"].ToString();

            DataTable user = sr.GetUser(email, "Employee");

          

            userId = Convert.ToInt32(user.Rows[0]["UserId"]);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                try
                {
                    LoadLeaveBalances();
                    LoadLeaveTypes();
                }
                catch (Exception ex)
                {
                    ShowError(ex.Message);
                }
            }
        }

        private void LoadLeaveBalances()
        {
            DataTable dt = sr.MyLeaveBalances(userId);

            rptBalances.DataSource = dt;
            rptBalances.DataBind();
        }

        private void LoadLeaveTypes()
        {
            DataTable dt = sr.MyLeaveTypes(userId);

            HelperService.FillList(
                ddlApplyType,
                dt,
                "LeaveTypeId",
                "LeaveType",
                "Select Leave Type"
            );
        }

        protected void btnApply_Click(object sender, EventArgs e)
        {
            try
            {
                lblMessage.Visible = false;

                if (ddlApplyType.SelectedValue == "")
                {
                    ShowError("Please select a leave type.");
                    return;
                }

                DateTime? startDate =
                    HelperService.DateValue(txtApplyStart);

                DateTime? endDate =
                    HelperService.DateValue(txtApplyEnd);

                if (!startDate.HasValue || !endDate.HasValue)
                {
                    ShowError("Please select start date and end date.");
                    return;
                }

                if (endDate.Value < startDate.Value)
                {
                    ShowError("End date cannot be earlier than start date.");
                    return;
                }
                if (startDate.Value <DateTime.Today)
                {
                    ShowError("Please enter a valide date.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtReason.Text))
                {
                    ShowError("Please enter a reason.");
                    return;
                }
               

                int leaveTypeId =
                    Convert.ToInt32(ddlApplyType.SelectedValue);

                DataTable result = sr.ApplyLeave(
                    userId,
                    leaveTypeId,
                    startDate,
                    endDate,
                    txtReason.Text.Trim()
                );

                ShowSuccess(HelperService.Message(result));

                txtApplyStart.Text = "";
                txtApplyEnd.Text = "";
                txtReason.Text = "";

                LoadLeaveBalances();
                LoadLeaveTypes();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void ShowSuccess(string message)
        {
            lblMessage.Text = Server.HtmlEncode(message);
            lblMessage.CssClass = "alert alert-success d-block";
            lblMessage.Visible = true;
        }

        private void ShowError(string message)
        {
            lblMessage.Text = Server.HtmlEncode(message);
            lblMessage.CssClass = "alert alert-danger d-block";
            lblMessage.Visible = true;
        }
    }
}