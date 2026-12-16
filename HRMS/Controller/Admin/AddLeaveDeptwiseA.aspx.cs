using HRMS.Interface;
using HRMS.Models;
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

namespace HRMS.Controller.Admin
{
    public partial class AddLeaveDeptwiseA : System.Web.UI.Page
    {
        private IService sr;
        private int userId;
        private string employeeName;
        private string email;

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            string role = "Admin";
            string sessionKey = HelperService.SessionKey(role);
          
            ViewStateUserKey = Session.SessionID;
            Response.Cache.SetNoStore();
            email = Convert.ToString(Session["myEmail"]);
            sr = new ServiceS();
            DataTable user = sr.GetUser(email, role);
           
            userId = Convert.ToInt32(user.Rows[0]["UserId"]);
            employeeName = Convert.ToString(user.Rows[0]["EmployeeName"]);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                try
                {
                    Initialize();
                    BindData();
                }
                catch (Exception ex)
                {
                    ShowError(ex);
                }
            }
        }

        private void Initialize()
        {
            HelperService.FillList(ddlDepartment, sr.GetDepartments(), "DepartmentId", "Name", "Select department");
            DataTable types = sr.GetLeaveTypes();
            DataView activeTypes = new DataView(types, "Status = 'Active'", "LeaveType", DataViewRowState.CurrentRows);
            HelperService.FillList(ddlLeaveType, activeTypes.ToTable(), "LeaveTypeId", "LeaveType", "Select leave type");
        }
        private void BindData()
        {

        }
        private void ShowMessage(string message)
        {
            lblMessage.Text = Server.HtmlEncode(message);
            lblMessage.CssClass = "alert alert-success d-block";
            lblMessage.Visible = true;
        }
        private void ShowError(Exception ex)
        {
            lblMessage.Text = Server.HtmlEncode(ex.Message);
            lblMessage.CssClass = "alert alert-danger d-block";
            lblMessage.Visible = true;
        }
        protected void btnAllocate_Click(object sender, EventArgs e)
        {
            try
            {
                ShowMessage(HelperService.Message(sr.AllocateLeave(HelperService.RequiredId(ddlDepartment), HelperService.RequiredId(ddlLeaveType), HelperService.WholeNumber(txtCount))));
                txtCount.Text = "";
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }


    }
}