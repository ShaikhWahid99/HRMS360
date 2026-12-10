using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller.Admin

{
    public partial class AdminAttendanceListA : System.Web.UI.Page
    {
        //string cs = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;

        //protected void Page_Load(object sender, EventArgs e)
        //{
        //    if (!IsPostBack)
        //    {
        //        BindDepartments();
        //        BindSummary();
        //        BindAttendance();
        //    }
        //}

        //// Bind Department Dropdown
        //void BindDepartments()
        //{
        //    using (SqlConnection con = new SqlConnection(cs))
        //    {
        //        string query = "SELECT DepartmentId, Name FROM Department";

        //        SqlDataAdapter da = new SqlDataAdapter(query, con);
        //        DataTable dt = new DataTable();
        //        da.Fill(dt);

        //        ddlDepartment.DataSource = dt;
        //        ddlDepartment.DataTextField = "Name";
        //        ddlDepartment.DataValueField = "Name";
        //        ddlDepartment.DataBind();

        //        ddlDepartment.Items.Insert(0,
        //            new ListItem("All Departments", ""));
        //    }
        //}

        //// Bind Attendance GridView
        //void BindAttendance()
        //{
        //    using (SqlConnection con = new SqlConnection(cs))
        //    {
        //        string query = @"
        //            SELECT
        //                A.AttendanceId,
        //                A.Date AS AttendanceDate,
        //                A.Status,
        //                A.CheckIn,
        //                A.CheckOut,
        //                A.BreakHours,
        //                A.Late,
        //                A.ProductionHours,

        //                ISNULL(U.FirstName + ' ' + U.LastName, 'N/A') AS FullName,

        //                ISNULL(D.Name, 'No Department') AS DepartmentName,

        //                CASE
        //                    WHEN U.ProfilePicture IS NULL OR U.ProfilePicture = ''
        //                    THEN '/images/default-profile.png'
        //                    ELSE '/' + U.ProfilePicture
        //                END AS ProfilePicture

        //            FROM Attendance A

        //            LEFT JOIN Users U ON A.UserId = U.UserId

        //            LEFT JOIN Department D ON U.DepartmentId = D.DepartmentId

        //            ORDER BY A.Date DESC";

        //        SqlDataAdapter da = new SqlDataAdapter(query, con);

        //        DataTable dt = new DataTable();
        //        da.Fill(dt);

        //        gvAttendance.DataSource = dt;
        //        gvAttendance.DataBind();
        //    }
        //}

        //// Attendance Summary
        //void BindSummary()
        //{
        //    using (SqlConnection con = new SqlConnection(cs))
        //    {
        //        con.Open();

        //        // Total Employees
        //        string q1 = "SELECT COUNT(*) FROM Users";

        //        SqlCommand cmd = new SqlCommand(q1, con);
        //        lblTotalEmployees.Text = cmd.ExecuteScalar().ToString();

        //        // Today's Attendance
        //        string query = @"
        //            SELECT
        //                SUM(CASE WHEN Status = 'Present' THEN 1 ELSE 0 END) AS PresentCount,

        //                SUM(CASE WHEN Late > 0 THEN 1 ELSE 0 END) AS LateCount,

        //                SUM(CASE WHEN Status = 'Uninformed' THEN 1 ELSE 0 END) AS UninformedCount,

        //                SUM(CASE WHEN Status = 'Permission' THEN 1 ELSE 0 END) AS PermissionCount,

        //                SUM(CASE WHEN Status = 'Absent' THEN 1 ELSE 0 END) AS AbsentCount

        //            FROM Attendance
        //            WHERE CAST([Date] AS DATE) = CAST(GETDATE() AS DATE)";

        //        cmd = new SqlCommand(query, con);

        //        SqlDataReader dr = cmd.ExecuteReader();

        //        if (dr.Read())
        //        {
        //            lblPresent.Text = dr["PresentCount"] == DBNull.Value ? "0" : dr["PresentCount"].ToString();

        //            lblLateLogin.Text = dr["LateCount"] == DBNull.Value ? "0" : dr["LateCount"].ToString();

        //            lblUninformed.Text = dr["UninformedCount"] == DBNull.Value ? "0" : dr["UninformedCount"].ToString();

        //            lblPermission.Text = dr["PermissionCount"] == DBNull.Value ? "0" : dr["PermissionCount"].ToString();

        //            lblAbsent.Text = dr["AbsentCount"] == DBNull.Value ? "0" : dr["AbsentCount"].ToString();
        //        }

        //        dr.Close();

        //        // Absent Employees
        //        string absentQuery = @"
        //            SELECT TOP 5
        //                CASE
        //                    WHEN U.ProfilePicture IS NULL OR U.ProfilePicture = ''
        //                    THEN '/images/default-profile.png'
        //                    ELSE '/' + U.ProfilePicture
        //                END AS ProfilePicture
        //            FROM Attendance A
        //            LEFT JOIN Users U ON A.UserId = U.UserId
        //            WHERE CAST(A.Date AS DATE) = CAST(GETDATE() AS DATE)
        //            AND A.Status = 'Absent'";

        //        SqlDataAdapter da = new SqlDataAdapter(absentQuery, con);

        //        DataTable dt = new DataTable();
        //        da.Fill(dt);

        //        rptAbsentEmployees.DataSource = dt;
        //        rptAbsentEmployees.DataBind();

        //        int absentCount = Convert.ToInt32(lblAbsent.Text);

        //        if (absentCount > 5)
        //        {
        //            lblMoreAbsent.Text = "+" + (absentCount - 5);
        //        }
        //        else
        //        {
        //            lblMoreAbsent.Text = "";
        //        }
        //    }
        //}

        //// GridView Row Data Bound
        //protected void gvAttendance_RowDataBound(object sender, GridViewRowEventArgs e)
        //{
        //    if (e.Row.RowType == DataControlRowType.DataRow)
        //    {
        //        // Status Badge
        //        Label lblStatus = (Label)e.Row.FindControl("lblStatus");

        //        if (lblStatus != null)
        //        {
        //            string status = lblStatus.Text;

        //            if (status == "Present")
        //            {
        //                lblStatus.CssClass = "badge bg-success";
        //            }
        //            else if (status == "Absent")
        //            {
        //                lblStatus.CssClass = "badge bg-danger";
        //            }
        //            else if (status == "Half Day")
        //            {
        //                lblStatus.CssClass = "badge bg-warning text-dark";
        //            }
        //            else
        //            {
        //                lblStatus.CssClass = "badge bg-secondary";
        //            }
        //        }

        //        // Production Hours Badge
        //        Label lblProduction = (Label)e.Row.FindControl("lblProduction");

        //        if (lblProduction != null)
        //        {
        //            TimeSpan hours;

        //            if (TimeSpan.TryParse(lblProduction.Text, out hours))
        //            {
        //                if (hours.TotalHours < 4)
        //                {
        //                    lblProduction.CssClass = "badge bg-danger";
        //                }
        //                else
        //                {
        //                    lblProduction.CssClass = "badge bg-success";
        //                }
        //            }
        //        }
        //    }
        //}
    }
}