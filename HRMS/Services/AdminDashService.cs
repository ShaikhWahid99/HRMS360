using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using HRMS.Interface;
using HRMS.Models;

namespace HRMS.Services
{
    public class AdminDashService : IAdminDashService
    {
        // Total number of employees
        public int GetTotalEmployees()
        {
            string connStr = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            string sql = "exec sp_GetTotalEmployeeCount";
            SqlCommand cmd = new SqlCommand(sql, con);
            int total = Convert.ToInt32(cmd.ExecuteScalar());

            con.Close();
            return total;
        }

        // Last 5 employees added
        public List<DashEmployee> GetRecentEmployees()
        {
            List<DashEmployee> list = new List<DashEmployee>();
            string connStr = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            string sql = "exec sp_GetRecentEmployees";
            SqlCommand cmd = new SqlCommand(sql, con);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                DashEmployee emp = new DashEmployee();
                emp.Name = reader["FullName"].ToString();
                emp.Designation = reader["Designation"].ToString();
                emp.Department = reader["Department"].ToString();
                emp.ProfilePicture = reader["ProfilePicture"].ToString();
                list.Add(emp);
            }
            reader.Close();

            con.Close();
            return list;
        }

        // Employees whose birthday is today (0) or tomorrow (1)
        public List<DashEmployee> GetBirthdays(int daysAhead)
        {
            List<DashEmployee> list = new List<DashEmployee>();
            string connStr = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            string sql = "exec sp_GetBirthdays " + daysAhead;
            SqlCommand cmd = new SqlCommand(sql, con);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                DashEmployee emp = new DashEmployee();
                emp.Name = reader["FullName"].ToString();
                emp.Designation = reader["Designation"].ToString();
                emp.Department = reader["Department"].ToString();
                emp.ProfilePicture = reader["ProfilePicture"].ToString();
                list.Add(emp);
            }
            reader.Close();

            con.Close();
            return list;
        }

        // Number of employees in each department (counted live from [User])
        public List<DeptCount> GetEmployeesByDepartment()
        {
            List<DeptCount> list = new List<DeptCount>();
            string connStr = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            string sql = "exec sp_GetEmployeesByDepartment";
            SqlCommand cmd = new SqlCommand(sql, con);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                DeptCount item = new DeptCount();
                item.DepartmentName = reader["Name"].ToString();
                item.Count = Convert.ToInt32(reader["Total"]);
                list.Add(item);
            }
            reader.Close();

            con.Close();
            return list;
        }

        // All card numbers in one query
        public DashCounts GetCounts()
        {
            DashCounts c = new DashCounts();
            string connStr = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            string sql = "exec sp_GetDashCounts";
            SqlCommand cmd = new SqlCommand(sql, con);
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                c.PresentToday = Convert.ToInt32(reader["PresentToday"]);
                c.TotalAttendance = Convert.ToInt32(reader["TotalAttendance"]);
                c.LateToday = Convert.ToInt32(reader["LateToday"]);
                c.AbsentToday = Convert.ToInt32(reader["AbsentToday"]);
                c.TotalProjects = Convert.ToInt32(reader["TotalProjects"]);
                c.TotalTasks = Convert.ToInt32(reader["TotalTasks"]);
                c.CompletedTasks = Convert.ToInt32(reader["CompletedTasks"]);
                c.OngoingTasks = Convert.ToInt32(reader["OngoingTasks"]);
                c.OnHoldTasks = Convert.ToInt32(reader["OnHoldTasks"]);
                c.PendingTasks = Convert.ToInt32(reader["PendingTasks"]);
                c.PendingLeaves = Convert.ToInt32(reader["PendingLeaves"]);
                c.PayslipsThisMonth = Convert.ToInt32(reader["PayslipsThisMonth"]);
                c.AdminCount = Convert.ToInt32(reader["AdminCount"]);
                c.ManagerCount = Convert.ToInt32(reader["ManagerCount"]);
                c.EmployeeCount = Convert.ToInt32(reader["EmployeeCount"]);
            }
            reader.Close();

            con.Close();
            return c;
        }

        // Employee with the highest average RO percentage (null if no data)
        public TopPerformer GetTopPerformer()
        {
            TopPerformer top = null;
            string connStr = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            string sql = "exec sp_GetTopPerformer";
            SqlCommand cmd = new SqlCommand(sql, con);
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                top = new TopPerformer();
                top.Name = reader["FullName"].ToString();
                top.Designation = reader["Designation"].ToString();
                top.Percent = Convert.ToInt32(reader["Pct"]);
            }
            reader.Close();

            con.Close();
            return top;
        }

        // Latest 5 projects for the Projects card
        public List<DashProject> GetProjects()
        {
            List<DashProject> list = new List<DashProject>();
            string connStr = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            string sql = "exec sp_GetDashProjects";
            SqlCommand cmd = new SqlCommand(sql, con);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                DashProject p = new DashProject();
                p.Code = reader["Code"].ToString();
                p.ProjectName = reader["ProjectName"].ToString();
                p.Leader = reader["Leader"].ToString();
                p.CompletedTasks = Convert.ToInt32(reader["Done"]);
                p.TotalTasks = Convert.ToInt32(reader["Total"]);
                p.Percent = Convert.ToInt32(reader["Pct"]);
                p.Deadline = reader["Deadline"].ToString();
                p.Priority = reader["Priority"].ToString();
                list.Add(p);
            }
            reader.Close();

            con.Close();
            return list;
        }
    }
}