using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller.Admin
{
    public partial class GeneratePayslipsForAllUserByDateA : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadUsers();
                LoadMonths();
                txtYear.Text = DateTime.Now.Year.ToString();
            }
        }

        private void LoadUsers()
        {
            string cs = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT UserId, FirstName + ' ' + LastName AS FullName FROM Users ORDER BY FirstName", cs);

            //DataTable dt = new DataTable();
            //da.Fill(dt);

            //ddlUser.DataSource = dt;
            //ddlUser.DataTextField = "FullName";
            //ddlUser.DataValueField = "UserId";
            //ddlUser.DataBind();
            //ddlUser.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Select Employee --", ""));
        }

        private void LoadMonths()
        {
            ddlMonth.Items.Add(new System.Web.UI.WebControls.ListItem("-- Select Month --", ""));

            for (int i = 1; i <= 12; i++)
            {
                ddlMonth.Items.Add(CultureInfo.InvariantCulture.DateTimeFormat.GetMonthName(i));
            }
        }

        protected void btnGenerate_Click(object sender, EventArgs e)
        {
            int year;

            if (ddlUser.SelectedValue == "" || ddlMonth.SelectedValue == "" ||
                !int.TryParse(txtYear.Text, out year) || year < 2000 || year > 2100)
            {
                lblMessage.Text = "Please select an employee, a month and a year from 2000 to 2100.";
                return;
            }

            // TODO: add your payslip generation code here using
            // ddlUser.SelectedValue, ddlMonth.SelectedValue and year
            lblMessage.Text = "Inputs are valid, but payslip generation is not added yet.";
        }
    }
}