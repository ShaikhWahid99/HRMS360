using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller.Employee
{
    public partial class Attendance : System.Web.UI.Page
    {
       

        string cs = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            lblCurrentTime.Text = DateTime.Now.ToString("hh:mm:ss tt");
            lblCurrentDate.Text = DateTime.Now.ToString("dd MMM yyyy");

            int userId = GetUserId();

            if (userId == 0)
            {
                ShowError("User session expired. Please login again.");
                btnAttendance.Enabled = false;
                return;
            }

            if (!IsPostBack)
            {
                BindAttendance();
                BindAttendanceSummary();
                BindTodayReport();
            }
        }

        // Get logged-in employee ID from Session
        private int GetUserId()
        {
            int userId = 0;

            if (Session["UserId"] != null)
            {
                int.TryParse(Session["UserId"].ToString(), out userId);
            }

            return userId;
        }

        // Load employee attendance records
        private void BindAttendance()
        {
            int userId = GetUserId();

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                    SELECT
                        Date AS [Date],
                        CheckIn,
                        Status,
                        CheckOut,
                        BreakHours,
                        Late,
                        OvertimeHours,
                        ProductionHours
                    FROM Attendance
                    WHERE UserId = @UserId
                    ORDER BY Date DESC";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@UserId", userId);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                da.Fill(dt);

                rptAttendance.DataSource = dt;
                rptAttendance.DataBind();

                lblNoRecords.Visible = dt.Rows.Count == 0;
            }
        }

        // Check-In / Check-Out button
        protected void btnAttendance_Click(object sender, EventArgs e)
        {
            int userId = GetUserId();

            if (userId == 0)
            {
                ShowError("Please login again.");
                return;
            }

            DateTime now = DateTime.Now;
            DateTime today = DateTime.Today;

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                string checkQuery = @"
                    SELECT CheckIn, CheckOut
                    FROM Attendance
                    WHERE UserId = @UserId
                    AND Date = @Today";

                SqlCommand checkCmd = new SqlCommand(checkQuery, con);
                checkCmd.Parameters.AddWithValue("@UserId", userId);
                checkCmd.Parameters.AddWithValue("@Today", today);

                SqlDataReader dr = checkCmd.ExecuteReader();

                bool recordExists = false;
                bool alreadyCheckedOut = false;

                if (dr.Read())
                {
                    recordExists = true;
                    alreadyCheckedOut = dr["CheckOut"] != DBNull.Value;
                }

                dr.Close();

                if (!recordExists)
                {
                    // First click: Check-In

                    // Assumed office start time: 9:30 AM.
                    // Change this time according to your company policy.
                    DateTime officeStart = today.AddHours(9).AddMinutes(30);

                    int lateMinutes = 0;

                    if (now > officeStart)
                    {
                        lateMinutes = (int)(now - officeStart).TotalMinutes;
                    }

                    string insertQuery = @"
                        INSERT INTO Attendance
                        (UserId, Date, CheckIn, Status,
                         BreakHours, Late, OvertimeHours, ProductionHours)
                        VALUES
                        (@UserId, @Today, @CheckIn, 'Present',
                         0, @Late, 0, 0)";

                    SqlCommand cmd = new SqlCommand(insertQuery, con);

                    cmd.Parameters.AddWithValue("@UserId", userId);
                    cmd.Parameters.AddWithValue("@Today", today);
                    cmd.Parameters.AddWithValue("@CheckIn", now);
                    cmd.Parameters.AddWithValue("@Late", lateMinutes);

                    cmd.ExecuteNonQuery();

                    btnAttendance.Text = "Check-Out";
                    ShowError("Check-In successful.");
                }
                else if (!alreadyCheckedOut)
                {
                    // Second click: Check-Out

                    string updateQuery = @"
                        UPDATE Attendance
                        SET CheckOut = @CheckOut,
                            ProductionHours =
                                CASE
                                    WHEN DATEDIFF(MINUTE, CheckIn, @CheckOut) / 60.0
                                         - BreakHours < 0
                                    THEN 0
                                    ELSE DATEDIFF(MINUTE, CheckIn, @CheckOut) / 60.0
                                         - BreakHours
                                END,
                            OvertimeHours =
                                CASE
                                    WHEN DATEDIFF(MINUTE, CheckIn, @CheckOut) / 60.0
                                         - BreakHours > 8
                                    THEN DATEDIFF(MINUTE, CheckIn, @CheckOut) / 60.0
                                         - BreakHours - 8
                                    ELSE 0
                                END
                        WHERE UserId = @UserId
                        AND Date = @Today";

                    SqlCommand cmd = new SqlCommand(updateQuery, con);

                    cmd.Parameters.AddWithValue("@CheckOut", now);
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    cmd.Parameters.AddWithValue("@Today", today);

                    cmd.ExecuteNonQuery();

                    btnAttendance.Text = "Completed";
                    btnAttendance.Enabled = false;

                    ShowError("Check-Out successful.");
                }
                else
                {
                    ShowError("You have already checked out today.");
                }
            }

            BindAttendance();
            BindAttendanceSummary();
            BindTodayReport();
        }

        // Load attendance summary cards
        private void BindAttendanceSummary()
        {
            int userId = GetUserId();

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                    SELECT Date, CheckIn, CheckOut,
                           BreakHours, OvertimeHours, ProductionHours
                    FROM Attendance
                    WHERE UserId = @UserId
                    AND Date >= @StartDate
                    AND Date <= @EndDate";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@StartDate", DateTime.Today.AddDays(-30));
                cmd.Parameters.AddWithValue("@EndDate", DateTime.Today);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                decimal todayHours = 0;
                decimal weekHours = 0;
                decimal monthHours = 0;
                decimal monthOvertime = 0;
                decimal monthBreak = 0;
                decimal monthProductive = 0;

                DateTime today = DateTime.Today;

                // Monday of the current week
                DateTime weekStart = today.AddDays(
                    -(((int)today.DayOfWeek + 6) % 7));

                foreach (DataRow row in dt.Rows)
                {
                    DateTime attendanceDate =
                        Convert.ToDateTime(row["Date"]);

                    decimal productive =
                        Convert.ToDecimal(row["ProductionHours"]);

                    decimal breakHours =
                        Convert.ToDecimal(row["BreakHours"]);

                    decimal overtime =
                        Convert.ToDecimal(row["OvertimeHours"]);

                    decimal working = productive + breakHours;

                    if (attendanceDate.Date == today)
                    {
                        todayHours = working;
                    }

                    if (attendanceDate.Date >= weekStart &&
                        attendanceDate.Date <= today)
                    {
                        weekHours += working;
                    }

                    if (attendanceDate.Month == today.Month &&
                        attendanceDate.Year == today.Year)
                    {
                        monthHours += working;
                        monthProductive += productive;
                        monthBreak += breakHours;
                        monthOvertime += overtime;
                    }
                }

                lblTodayHours.Text = FormatHours(todayHours);
                lblWeekHours.Text = FormatHours(weekHours);
                lblMonthHours.Text = FormatHours(monthHours);
                lblOvertimeMonth.Text = FormatHours(monthOvertime);

                lblWorkingFormatted.Text = FormatHours(monthHours);
                lblProductiveFormatted.Text = FormatHours(monthProductive);
                lblBreakFormatted.Text = FormatHours(monthBreak);
                lblOvertimeFormatted.Text = FormatHours(monthOvertime);

                lblProduction.Text = FormatHours(todayHours);
            }

            BindTodayCheckIn();
        }

        // Display today's check-in and check-out button status
        private void BindTodayCheckIn()
        {
            int userId = GetUserId();

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                    SELECT CheckIn, CheckOut
                    FROM Attendance
                    WHERE UserId = @UserId
                    AND Date = @Today";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@Today", DateTime.Today);

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {

                    //lblCheckIn.Text =
                    //    Convert.ToDateTime(dr["CheckIn"]).ToString("hh:mm tt");

                    //if (dr["CheckOut"] == DBNull.Value)
                    //{
                    //    btnAttendance.Text = "Check-Out";
                    //    btnAttendance.Enabled = true;
                    //}
                    //else
                    //{
                    //    btnAttendance.Text = "Completed";
                    //    btnAttendance.Enabled = false;
                    //}
                    // Display Check-In time
                    if (dr["CheckIn"] != DBNull.Value)
                    {
                        if (dr["CheckIn"] is TimeSpan)
                        {
                            TimeSpan checkIn = (TimeSpan)dr["CheckIn"];
                            lblCheckIn.Text = DateTime.Today.Add(checkIn).ToString("hh:mm tt");
                        }
                        else
                        {
                            lblCheckIn.Text = Convert.ToDateTime(dr["CheckIn"])
                                                      .ToString("hh:mm tt");
                        }
                    }
                    else
                    {
                        lblCheckIn.Text = "Not Checked In";
                    }

                    // Check-Out button
                    if (dr["CheckOut"] == DBNull.Value)
                    {
                        btnAttendance.Text = "Check-Out";
                        btnAttendance.Enabled = true;
                    }
                    else
                    {
                        btnAttendance.Text = "Completed";
                        btnAttendance.Enabled = false;
                    }
                }
                else
                {
                    lblCheckIn.Text = "Not Checked In";
                    btnAttendance.Text = "Check-In";
                    btnAttendance.Enabled = true;
                }

                dr.Close();
            }
        }

        // Fill today's report modal
        private void BindTodayReport()
        {
            int userId = GetUserId();

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                    SELECT CheckIn, CheckOut, Status,
                           BreakHours, OvertimeHours, ProductionHours
                    FROM Attendance
                    WHERE UserId = @UserId
                    AND Date = @Today";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@Today", DateTime.Today);

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                lblReportDate.Text = DateTime.Today.ToString("dd MMM yyyy");

                /*
                if (dr.Read())
                {
                    lblReportCheckIn.Text =
                        Convert.ToDateTime(dr["CheckIn"]).ToString("hh:mm tt");

                    lblReportCheckOut = lblReportCheckOut;

                    lblReportStatus.Text = dr["Status"].ToString();

                    string checkOut = "Not Checked Out";

                    if (dr["CheckOut"] != DBNull.Value)
                    {
                        checkOut = Convert.ToDateTime(dr["CheckOut"])
                            .ToString("hh:mm tt");
                    }

                    lblReportCheckOut.Text = checkOut;

                    decimal productive =
                        Convert.ToDecimal(dr["ProductionHours"]);

                    decimal breakHours =
                        Convert.ToDecimal(dr["BreakHours"]);

                    decimal overtime =
                        Convert.ToDecimal(dr["OvertimeHours"]);

                    lblReportProductive.Text = FormatHours(productive);
                    lblReportBreak.Text = FormatHours(breakHours);
                    lblReportOvertime.Text = FormatHours(overtime);
                    lblReportWorking.Text =
                        FormatHours(productive + breakHours);
                }
                else
                {
                    lblReportCheckIn.Text = "-";
                    lblReportCheckOut.Text = "-";
                    lblReportStatus.Text = "No Attendance";
                    lblReportWorking.Text = "0h:0m";
                    lblReportProductive.Text = "0h:0m";
                    lblReportBreak.Text = "0h:0m";
                    lblReportOvertime.Text = "0h:0m";
                }
                */

                if (dr.Read())
                {
                    // Check-In time
                    if (dr["CheckIn"] != DBNull.Value)
                    {
                        if (dr["CheckIn"] is TimeSpan)
                        {
                            TimeSpan checkIn = (TimeSpan)dr["CheckIn"];
                            lblReportCheckIn.Text = DateTime.Today.Add(checkIn).ToString("hh:mm tt");
                        }
                        else
                        {
                            lblReportCheckIn.Text =
                                Convert.ToDateTime(dr["CheckIn"]).ToString("hh:mm tt");
                        }
                    }
                    else
                    {
                        lblReportCheckIn.Text = "-";
                    }

                    // Check-Out time
                    string checkOut = "Not Checked Out";

                    if (dr["CheckOut"] != DBNull.Value)
                    {
                        if (dr["CheckOut"] is TimeSpan)
                        {
                            TimeSpan checkOutTime = (TimeSpan)dr["CheckOut"];
                            checkOut = DateTime.Today.Add(checkOutTime).ToString("hh:mm tt");
                        }
                        else
                        {
                            checkOut = Convert.ToDateTime(dr["CheckOut"]).ToString("hh:mm tt");
                        }
                    }

                    lblReportCheckOut.Text = checkOut;

                    // Attendance status
                    lblReportStatus.Text = dr["Status"].ToString();

                    // Working hours
                    decimal productive = dr["ProductionHours"] == DBNull.Value
                        ? 0 : Convert.ToDecimal(dr["ProductionHours"]);

                    decimal breakHours = dr["BreakHours"] == DBNull.Value
                        ? 0 : Convert.ToDecimal(dr["BreakHours"]);

                    decimal overtime = dr["OvertimeHours"] == DBNull.Value
                        ? 0 : Convert.ToDecimal(dr["OvertimeHours"]);

                    lblReportProductive.Text = FormatHours(productive);
                    lblReportBreak.Text = FormatHours(breakHours);
                    lblReportOvertime.Text = FormatHours(overtime);

                    lblReportWorking.Text = FormatHours(productive + breakHours);
                }
                else
                {
                    lblReportCheckIn.Text = "-";
                    lblReportCheckOut.Text = "-";
                    lblReportStatus.Text = "No Attendance";

                    lblReportWorking.Text = "0h:0m";
                    lblReportProductive.Text = "0h:0m";
                    lblReportBreak.Text = "0h:0m";
                    lblReportOvertime.Text = "0h:0m";
                }

                dr.Close();
            }
        }

        // Convert decimal hours into hours and minutes
        private string FormatHours(decimal hours)
        {
            int totalMinutes = (int)Math.Round(hours * 60);

            int h = totalMinutes / 60;
            int m = totalMinutes % 60;

            return h + "h:" + m + "m";
        }

        // CSS class for attendance status
        public string GetStatusClass(object status)
        {
            string value = Convert.ToString(status).Trim().ToLower();

            if (value == "present")
                return "bg-success";

            if (value == "absent")
                return "bg-danger";

            if (value == "half day")
                return "bg-warning";

            return "bg-secondary";
        }

        // Display message
        private void ShowError(string message)
        {
            pnlError.Visible = true;
            lblError.Text = message;
        }
    }
}