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

namespace HRMS.Controller.Admin
{
    public partial class AddEmployeeSalaryA : System.Web.UI.Page
    {
        private IService sr;

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);

          

            ViewStateUserKey = Session.SessionID;

            Response.Cache.SetNoStore();

            sr = new ServiceS();

            DataTable user = sr.GetUser(
                Convert.ToString(Session["Admin"]),
                "Admin"
            );

          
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
            HelperService.FillList(
                ddlEmployee,
                sr.GetEmployees(),
                "UserId",
                "EmployeeName",
                "-- Select Employee --"
            );
        }

        private void BindData()
        {
            int employeeId;

            if (!int.TryParse(
                ddlEmployee.SelectedValue,
                out employeeId) || employeeId <= 0)
            {
                rptEarnings.DataSource = null;
                rptEarnings.DataBind();

                rptDeductions.DataSource = null;
                rptDeductions.DataBind();

                return;
            }

            DataTable data = sr.SalaryPreview(
                employeeId,
                100m
            );

            DataView earnings = new DataView(data);

            earnings.RowFilter = "ItemType = 'Earning'";

            rptEarnings.DataSource = earnings;
            rptEarnings.DataBind();

            DataView deductions = new DataView(data);

            deductions.RowFilter = "ItemType = 'Deduction'";

            rptDeductions.DataSource = deductions;
            rptDeductions.DataBind();
        }

        protected void btnPreview_Click(
            object sender, EventArgs e)
        {
            try
            {
                lblMessage.Visible = false;

                BindData();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void btnSave_Click(
            object sender, EventArgs e)
        {
            try
            {
                int employeeId;

                if (!int.TryParse(
                    ddlEmployee.SelectedValue,
                    out employeeId) || employeeId <= 0)
                {
                    lblMessage.Text = "Please select employee.";

                    lblMessage.CssClass =
                        "alert alert-danger d-block";

                    lblMessage.Visible = true;

                    return;
                }

                decimal salary;

                if (!decimal.TryParse(
                    txtSalary.Text,
                    out salary) || salary <= 0)
                {
                    lblMessage.Text =
                        "Please enter valid salary.";

                    lblMessage.CssClass =
                        "alert alert-danger d-block";

                    lblMessage.Visible = true;

                    return;
                }

                string message = HelperService.Message(
                    sr.SaveSalary(employeeId, salary)
                );

                BindData();

                ShowMessage(message);
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void ShowMessage(string message)
        {
            lblMessage.Text = Server.HtmlEncode(message);

            lblMessage.CssClass =
                "alert alert-success d-block";

            lblMessage.Visible = true;
        }

        private void ShowError(Exception ex)
        {
            lblMessage.Text = Server.HtmlEncode(ex.Message);

            lblMessage.CssClass =
                "alert alert-danger d-block";

            lblMessage.Visible = true;
        }
    }
}