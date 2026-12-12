using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller.Admin
{
    public partial class AddEmployeeSalaryA : System.Web.UI.Page
    {
        
        string conStr = ConfigurationManager
           .ConnectionStrings["DBConn"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindEmployees();
                BindEarnings();
                BindDeductions();
            }
        }

        // Load Employees
        private void BindEmployees()
        {
            //using (SqlConnection con = new SqlConnection(conStr))
            //{
            //    string query = "SELECT UserId, Name FROM Users";

            //    SqlDataAdapter da = new SqlDataAdapter(query, con);

            //    DataTable dt = new DataTable();
            //    da.Fill(dt);

            //    ddlEmployee.DataSource = dt;
            //    ddlEmployee.DataTextField = "Name";
            //    ddlEmployee.DataValueField = "UserId";
            //    ddlEmployee.DataBind();

            //    ddlEmployee.Items.Insert(0,
            //        new ListItem("-- Select Employee --", ""));
            //}
        }

        // Load Earnings
        private void BindEarnings()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                //string query = @"
                //    SELECT E.EarningsId,
                //           E.EarningsPercentage,
                //           T.EarningName
                //    FROM Earnings E
                //    INNER JOIN EarningType T
                //    ON E.EarningId = T.EarningId";

                //SqlDataAdapter da = new SqlDataAdapter(query, con);

                //DataTable dt = new DataTable();
                //da.Fill(dt);

                //rptEarnings.DataSource = dt;
                //rptEarnings.DataBind();
            }
        }

        // Load Deductions
        private void BindDeductions()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                //    string query = @"
                //        SELECT D.DeductionId,
                //               D.DeductionPercentage,
                //               T.DeductionsName
                //        FROM Deductions D
                //        INNER JOIN DeductionType T
                //        ON D.DeductionId = T.DeductionId";

                //    SqlDataAdapter da = new SqlDataAdapter(query, con);

                //    DataTable dt = new DataTable();
                //    da.Fill(dt);

                //    rptDeductions.DataSource = dt;
                //    rptDeductions.DataBind();
            }
        }

        // Assign percentage to earning textbox
        protected void rptEarnings_ItemDataBound(object sender,
            RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item ||
                e.Item.ItemType == ListItemType.AlternatingItem)
            {
                HiddenField hf = (HiddenField)e.Item.FindControl(
                    "hfEarningPercentage");

                TextBox txt = (TextBox)e.Item.FindControl(
                    "txtEarningAmount");

                txt.Attributes["data-percentage"] = hf.Value;
            }
        }

        // Assign percentage to deduction textbox
        protected void rptDeductions_ItemDataBound(object sender,
            RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item ||
                e.Item.ItemType == ListItemType.AlternatingItem)
            {
                HiddenField hf = (HiddenField)e.Item.FindControl(
                    "hfDeductionPercentage");

                TextBox txt = (TextBox)e.Item.FindControl(
                    "txtDeductionAmount");

                txt.Attributes["data-percentage"] = hf.Value;
            }
        }

        // Save Salary
        protected void btnSaveSalary_Click(object sender, EventArgs e)
        {
            if (ddlEmployee.SelectedValue == "" ||
                txtTotalSalary.Text == "")
            {
                lblMessage.Text = "Please select employee and enter salary.";
                return;
            }

            decimal totalSalary = Convert.ToDecimal(txtTotalSalary.Text);

            decimal totalEarnings = 0;
            decimal totalDeductions = 0;

            foreach (RepeaterItem item in rptEarnings.Items)
            {
                HiddenField hf = (HiddenField)item.FindControl(
                    "hfEarningPercentage");

                decimal percentage = Convert.ToDecimal(hf.Value);

                totalEarnings += totalSalary * percentage / 100;
            }

            foreach (RepeaterItem item in rptDeductions.Items)
            {
                HiddenField hf = (HiddenField)item.FindControl(
                    "hfDeductionPercentage");

                decimal percentage = Convert.ToDecimal(hf.Value);

                totalDeductions += totalSalary * percentage / 100;
            }

            decimal netSalary = totalSalary + totalEarnings - totalDeductions;

            lblMessage.Text = "Net Salary: " + netSalary.ToString("0.00");

            // Insert salary and its earning/deduction details
            // according to your actual database tables.
        }
        

       
    }
}