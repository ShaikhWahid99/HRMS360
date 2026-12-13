using System.Collections.Generic;
using System;
using System.Configuration;
using System.Data.SqlClient;
using HRMS.Interface;
using HRMS.Models;

namespace HRMS.Services
{
    public class EmpDashService : IEmpDashService
    {
        public EmpDashData GetDashboard(string email)
        {
            EmpDashData d = new EmpDashData();
            string connStr = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            // Step 1: profile of the logged-in user
            string sql1 = "exec sp_GetEmpProfile '" + email.Replace("'", "''") + "'";
            SqlCommand cmd1 = new SqlCommand(sql1, con);
            SqlDataReader reader1 = cmd1.ExecuteReader();
            if (reader1.Read())
            {
                d.UserId = Convert.ToInt32(reader1["UserId"]);
                d.FullName = reader1["FullName"].ToString();
                d.Designation = reader1["Designation"].ToString();
                d.Department = reader1["Department"].ToString();
                d.Phone = reader1["Phone"].ToString();
                d.Email = reader1["Email"].ToString();
                d.Manager = reader1["Manager"].ToString();
                d.Joined = reader1["Joined"].ToString();
                d.ProfilePicture = reader1["Pic"].ToString();
            }
            reader1.Close();

            // No such user: stop here
            if (d.UserId == 0)
            {
                con.Close();
                return d;
            }

            // Step 2: all the numbers in one result row
            string sql2 = "exec sp_GetEmpDashCounts " + d.UserId;
            SqlCommand cmd2 = new SqlCommand(sql2, con);
            SqlDataReader reader2 = cmd2.ExecuteReader();
            if (reader2.Read())
            {
                d.OnTimeDays = Convert.ToInt32(reader2["OnTimeDays"]);
                d.LateDays = Convert.ToInt32(reader2["LateDays"]);
                d.AbsentDays = Convert.ToInt32(reader2["AbsentDays"]);
                d.WorkedDays = Convert.ToInt32(reader2["WorkedDays"]);
                d.LeavesTaken = Convert.ToInt32(reader2["LeavesTaken"]);
                d.PendingLeaves = Convert.ToInt32(reader2["PendingLeaves"]);
                d.TodayHours = Convert.ToDecimal(reader2["TodayHours"]);
                d.WeekHours = Convert.ToDecimal(reader2["WeekHours"]);
                d.MonthHours = Convert.ToDecimal(reader2["MonthHours"]);
                d.OvertimeMonth = Convert.ToDecimal(reader2["OvertimeMonth"]);
                d.TodayProduction = Convert.ToDecimal(reader2["TodayProduction"]);
                d.TodayBreak = Convert.ToDecimal(reader2["TodayBreak"]);
                d.TodayOvertime = Convert.ToDecimal(reader2["TodayOvertime"]);
                d.PunchIn = reader2["PunchIn"].ToString();
                d.LatestLeaveDate = reader2["LatestLeaveDate"].ToString();
                d.LatestLeaveStatus = reader2["LatestLeaveStatus"].ToString();
                d.TotalLeaves = Convert.ToInt32(reader2["TotalLeaves"]);
                d.PerformancePct = Convert.ToInt32(reader2["PerformancePct"]);
                d.PunchState = Convert.ToInt32(reader2["PunchState"]);
            }
            reader2.Close();

            con.Close();
            return d;
        }

        // Projects this employee is a member of (latest 4)
        public List<DashProject> GetMyProjects(int userId)
        {
            List<DashProject> list = new List<DashProject>();
            string connStr = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            string sql = "exec sp_GetMyProjects " + userId;
            SqlCommand cmd = new SqlCommand(sql, con);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                DashProject p = new DashProject();
                p.ProjectName = reader["ProjectName"].ToString();
                p.Leader = reader["Leader"].ToString();
                p.CompletedTasks = Convert.ToInt32(reader["Done"]);
                p.TotalTasks = Convert.ToInt32(reader["Total"]);
                p.Percent = Convert.ToInt32(reader["Pct"]);
                p.Deadline = reader["Deadline"].ToString();
                list.Add(p);
            }
            reader.Close();

            con.Close();
            return list;
        }

        // Tasks assigned to this employee (latest 6)
        public List<DashTask> GetMyTasks(int userId)
        {
            List<DashTask> list = new List<DashTask>();
            string connStr = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            string sql = "exec sp_GetMyTasks " + userId;
            SqlCommand cmd = new SqlCommand(sql, con);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                DashTask t = new DashTask();
                t.Title = reader["Title"].ToString();
                t.Status = reader["Status"].ToString();
                t.Deadline = reader["Deadline"].ToString();
                list.Add(t);
            }
            reader.Close();

            con.Close();
            return list;
        }

        // Other people in the same department (6)
        public List<DashEmployee> GetTeamMembers(int userId)
        {
            List<DashEmployee> list = new List<DashEmployee>();
            string connStr = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            string sql = "exec sp_GetTeamMembers " + userId;
            SqlCommand cmd = new SqlCommand(sql, con);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                DashEmployee emp = new DashEmployee();
                emp.Name = reader["FullName"].ToString();
                emp.Designation = reader["Designation"].ToString();
                emp.Phone = reader["Phone"].ToString();
                emp.Email = reader["Email"].ToString();
                emp.ProfilePicture = reader["Pic"].ToString();
                list.Add(emp);
            }
            reader.Close();

            con.Close();
            return list;
        }

        // People in the same department whose birthday is today
        public List<DashEmployee> GetTeamBirthdays(int userId)
        {
            List<DashEmployee> list = new List<DashEmployee>();
            string connStr = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            string sql = "exec sp_GetTeamBirthdays " + userId;
            SqlCommand cmd = new SqlCommand(sql, con);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                DashEmployee emp = new DashEmployee();
                emp.Name = reader["FullName"].ToString();
                emp.Designation = reader["Designation"].ToString();
                emp.ProfilePicture = reader["Pic"].ToString();
                list.Add(emp);
            }
            reader.Close();

            con.Close();
            return list;
        }

        // Options for the Leave Type dropdown
        public List<LeaveTypeItem> GetLeaveTypes()
        {
            List<LeaveTypeItem> list = new List<LeaveTypeItem>();
            string connStr = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            string sql = "exec sp_GetLeaveTypes";
            SqlCommand cmd = new SqlCommand(sql, con);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                LeaveTypeItem item = new LeaveTypeItem();
                item.Id = Convert.ToInt32(reader["LeaveTypeId"]);
                item.Name = reader["LeaveType"].ToString();
                list.Add(item);
            }
            reader.Close();

            con.Close();
            return list;
        }

        // Days left for this leave type. Returns -1 when there is no balance row (no limit)
        public int GetRemainingLeaves(int userId, int leaveTypeId)
        {
            string connStr = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            string sql = "exec sp_GetRemainingLeaves " + userId + "," + leaveTypeId;
            SqlCommand cmd = new SqlCommand(sql, con);
            object result = cmd.ExecuteScalar();

            int remaining = -1;
            if (result != null && result != DBNull.Value)
            {
                remaining = Convert.ToInt32(result);
            }

            con.Close();
            return remaining;
        }

        // Save a new leave request as Pending
        public void AddLeave(int userId, int leaveTypeId, DateTime fromDate, DateTime toDate, int days, string reason)
        {
            string connStr = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            string sql = "exec sp_AddLeave " + userId + "," + leaveTypeId + ",'" +
                         fromDate.ToString("yyyy-MM-dd") + "','" + toDate.ToString("yyyy-MM-dd") + "'," +
                         days + ",'" + reason.Replace("'", "''") + "'";
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.ExecuteNonQuery();

            con.Close();
        }

        // Punch In: create today's row (or fill in an existing Absent row)
        public void PunchIn(int userId)
        {
            string connStr = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            string sql = "exec sp_PunchIn " + userId;
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.ExecuteNonQuery();

            con.Close();
        }

        // Punch Out: set CheckOut and work out the hours
        public void PunchOut(int userId)
        {
            string connStr = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            string sql = "exec sp_PunchOut " + userId;
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.ExecuteNonQuery();

            con.Close();
        }

        // Lunch In: lunch starts
        public void LunchIn(int userId)
        {
            string connStr = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            string sql = "exec sp_LunchIn " + userId;
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.ExecuteNonQuery();

            con.Close();
        }

        // Lunch Out: lunch ends, and BreakHours = length of lunch
        public void LunchOut(int userId)
        {
            string connStr = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            string sql = "exec sp_LunchOut " + userId;
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.ExecuteNonQuery();

            con.Close();
        }
    }
}