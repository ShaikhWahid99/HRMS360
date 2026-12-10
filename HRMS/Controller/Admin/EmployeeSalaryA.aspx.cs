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

    public partial class EmployeeSalaryA : System.Web.UI.Page
    {
        string cs = ConfigurationManager
          .ConnectionStrings["DBConn"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindGrid();
            }
        }

        private void BindGrid()
        {
            string sql = @"SELECT s.SalaryId, s.TotalSalary, u.UserId, u.FirstName, u.LastName,
                              u.Email, u.PhoneNumber, u.DateOfJoining, u.ProfilePicture
                       FROM EmployeeSalaries s
                       INNER JOIN Users u ON u.UserId = s.UserId
                       WHERE 1 = 1";

            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = con;

                // Date range filter on joining date
                string range = txtDateRange.Text.Trim();
                if (range.Length > 0)
                {
                    string[] parts = range.Split('-');
                    DateTime from, to;
                    if (parts.Length == 2 && TryParseDate(parts[0], out from) && TryParseDate(parts[1], out to))
                    {
                        sql += " AND u.DateOfJoining >= @from AND u.DateOfJoining < @to";
                        cmd.Parameters.AddWithValue("@from", from);
                        cmd.Parameters.AddWithValue("@to", to.AddDays(1));
                    }
                    else
                    {
                        ShowMessage("Enter the date range as dd/mm/yyyy - dd/mm/yyyy.", "danger");
                    }
                }

                // Only fixed text is added to the SQL, never user input
                string orderBy = " ORDER BY s.SalaryId DESC";
                switch (ddlSortBy.SelectedValue)
                {
                    case "Ascending":
                        orderBy = " ORDER BY u.FirstName, u.LastName";
                        break;
                    case "Descending":
                        orderBy = " ORDER BY u.FirstName DESC, u.LastName DESC";
                        break;
                    case "Last Month":
                        sql += " AND u.DateOfJoining >= DATEADD(MONTH, -1, CAST(GETDATE() AS DATE))";
                        break;
                    case "Last 7 Days":
                        sql += " AND u.DateOfJoining >= DATEADD(DAY, -7, CAST(GETDATE() AS DATE))";
                        break;
                }

                cmd.CommandText = sql + orderBy;

                //DataTable dt = new DataTable();
                //using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                //{
                //    da.Fill(dt);
                //}

                //gvSalaries.DataSource = dt;
                //gvSalaries.DataBind();

                if (gvSalaries.HeaderRow != null)
                {
                    gvSalaries.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
            }
        }

        private static bool TryParseDate(string text, out DateTime date)
        {
            return DateTime.TryParseExact(text.Trim(), "d/M/yyyy",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out date);
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            BindGrid();
        }

        protected void gvSalaries_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int salaryId = Convert.ToInt32(gvSalaries.DataKeys[e.RowIndex].Values["SalaryId"]);

            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("DELETE FROM EmployeeSalaries WHERE SalaryId = @id", con))
            {
                cmd.Parameters.AddWithValue("@id", salaryId);
                con.Open();
                cmd.ExecuteNonQuery();
            }

            ShowMessage("Salary record deleted.", "success");
            BindGrid();
        }

        protected void btnGenerate_Click(object sender, EventArgs e)
        {
            List<int> userIds = new List<int>();

            foreach (GridViewRow row in gvSalaries.Rows)
            {
                CheckBox chk = (CheckBox)row.FindControl("chkSelect");
                if (chk.Checked)
                {
                    userIds.Add(Convert.ToInt32(gvSalaries.DataKeys[row.RowIndex].Values["UserId"]));
                }
            }

            if (userIds.Count == 0)
            {
                ShowMessage("Select at least one employee.", "danger");
                return;
            }

            // TODO: add your PDF generation here for each id in userIds.
            // No payslips are generated yet.
            ShowMessage("Selected employee IDs: " + string.Join(", ", userIds) +
                        ". Payslip generation is not added yet.", "warning");
        }

        private void ShowMessage(string text, string type)
        {
            lblMessage.Text = text;
            lblMessage.CssClass = "alert alert-" + type + " d-block";
        }
    }
}