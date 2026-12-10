using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller.Admin
{
    public partial class TransactionHistoryA : System.Web.UI.Page
    {
        string cs = ConfigurationManager
        .ConnectionStrings["DBConn"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadFilters();
                //BindGrid();
            }
        }

        // 1. Fill the four dropdowns
        private void LoadFilters()
        {
            ddlMonth.Items.Add(new ListItem("Select Month", ""));
            for (int i = 1; i <= 12; i++)
            {
                ddlMonth.Items.Add(CultureInfo.InvariantCulture.DateTimeFormat.GetMonthName(i));
            }

            ddlYear.Items.Add(new ListItem("Select Year", ""));
            for (int y = DateTime.Now.Year; y >= DateTime.Now.Year - 10; y--)
            {
                ddlYear.Items.Add(y.ToString());
            }

            FillDropDown(ddlDepartment, "SELECT DepartmentId, Name FROM Departments", "DepartmentId", "Select Department");
            FillDropDown(ddlDesignation, "SELECT DesignationId, Name FROM Designations", "DesignationId", "Select Designation");
        }

        private void FillDropDown(DropDownList ddl, string sql, string idColumn, string firstText)
        {
            DataTable dt = new DataTable();
            new SqlDataAdapter(sql, cs).Fill(dt);

            ddl.DataSource = dt;
            ddl.DataTextField = "Name";
            ddl.DataValueField = idColumn;
            ddl.DataBind();
            ddl.Items.Insert(0, new ListItem(firstText, ""));
        }

        // 2. Get payslips using the selected filters (empty filter = show all)
        //private DataTable GetPayslips()
        //{
            //string sql = @"SELECT p.PayslipId, p.Month, p.Year, p.GeneratedOn,
            //                  u.UserId, u.FirstName + ' ' + u.LastName AS FullName,
            //                  u.Email, u.PhoneNumber, u.ProfilePicture,
            //                  d.Name AS Department, g.Name AS Designation
            //           FROM Payslips p
            //           INNER JOIN Users u ON u.UserId = p.UserId
            //           LEFT JOIN Departments d ON d.DepartmentId = u.DepartmentId
            //           LEFT JOIN Designations g ON g.DesignationId = u.DesignationId
            //           WHERE (@month = '' OR p.Month = @month)
            //             AND (@year = '' OR CAST(p.Year AS NVARCHAR(10)) = @year)
            //             AND (@dept = '' OR CAST(u.DepartmentId AS NVARCHAR(10)) = @dept)
            //             AND (@desig = '' OR CAST(u.DesignationId AS NVARCHAR(10)) = @desig)
            //           ORDER BY p.GeneratedOn DESC";

            //SqlDataAdapter da = new SqlDataAdapter(sql, cs);
            //da.SelectCommand.Parameters.AddWithValue("@month", ddlMonth.SelectedValue);
            //da.SelectCommand.Parameters.AddWithValue("@year", ddlYear.SelectedValue);
            //da.SelectCommand.Parameters.AddWithValue("@dept", ddlDepartment.SelectedValue);
            //da.SelectCommand.Parameters.AddWithValue("@desig", ddlDesignation.SelectedValue);

            //DataTable dt = new DataTable();
            //da.Fill(dt);
            //return dt;
        //}

        //private void BindGrid()
        //{
        //    payslipTable.DataSource = GetPayslips();
        //    payslipTable.DataBind();

        //    // DataTables needs a <thead>
        //    if (payslipTable.HeaderRow != null)
        //    {
        //        payslipTable.HeaderRow.TableSection = TableRowSection.TableHeader;
        //    }
        //}

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            //BindGrid();
        }

        // 3. Download and delete buttons
        protected void payslipTable_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DownloadSlip")
            {
                Download(Convert.ToInt32(e.CommandArgument));
            }
            else if (e.CommandName == "DeleteSlip")
            {
                using (SqlConnection con = new SqlConnection(cs))
                using (SqlCommand cmd = new SqlCommand("DELETE FROM Payslips WHERE PayslipId = @id", con))
                {
                    cmd.Parameters.AddWithValue("@id", Convert.ToInt32(e.CommandArgument));
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            //BindGrid();
        }

        private void Download(int payslipId)
        {
            string path;

            // The file path is read from the database, not taken from the URL
            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("SELECT PayslipPath FROM Payslips WHERE PayslipId = @id", con))
            {
                cmd.Parameters.AddWithValue("@id", payslipId);
                con.Open();
                path = Convert.ToString(cmd.ExecuteScalar());
            }

            string file = path == "" ? "" : Server.MapPath("~/" + path.TrimStart('~', '/', '\\'));

            if (!System.IO.File.Exists(file))
            {
                lblMessage.Text = "Payslip file not found.";
                return;
            }

            Response.Clear();
            Response.ContentType = "application/pdf";
            Response.AddHeader("Content-Disposition", "attachment; filename=\"" + System.IO.Path.GetFileName(file) + "\"");
            Response.TransmitFile(file);
            Response.End();
        }

        // 4. Export the filtered list as a CSV file (opens in Excel)
        protected void btnExport_Click(object sender, EventArgs e)
        {
            //DataTable dt = GetPayslips();
            //string[] columns = { "UserId", "FullName", "Email", "PhoneNumber", "Department", "GeneratedOn", "Month", "Year" };

            //StringBuilder csv = new StringBuilder();
            //csv.AppendLine(string.Join(",", columns));

            //foreach (DataRow row in dt.Rows)
            //{
            //    csv.AppendLine(string.Join(",", columns.Select(c => CsvValue(row[c]))));
            //}

            //Response.Clear();
            //Response.ContentType = "text/csv";
            //Response.ContentEncoding = Encoding.UTF8;
            //Response.AddHeader("Content-Disposition", "attachment; filename=Payslips.csv");
            //Response.Write(csv.ToString());
            //Response.End();
        }

        private static string CsvValue(object value)
        {
            string text = Convert.ToString(value);

            // Stops Excel from running a value as a formula
            if (text.Length > 0 && "=+-@".IndexOf(text[0]) >= 0)
            {
                text = "'" + text;
            }
            return "\"" + text.Replace("\"", "\"\"") + "\"";
        }
    }
}