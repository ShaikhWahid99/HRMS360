using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using HRMS.Interface;
using HRMS.Models;

namespace HRMS.Services
{
    public class UserService : IUserService
    {
        // Get one employee with department and designation names
        public User GetUserById(int id)
        {
            User user = null;

            string connStr = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            string sql = "SELECT u.UserId, u.FirstName, u.LastName, u.Email, u.PhoneNumber, u.RoleId, " +
                         "u.DepartmentId, u.DesignationtId, u.DateOfJoining, u.DateOfBirth, u.Gender, " +
                         "u.Address, u.AboutEmployee, u.ProfilePicture, u.ReportingManager, u.Status, " +
                         "d.Name AS DepartmentName, g.Name AS DesignationName " +
                         "FROM [User] u " +
                         "LEFT JOIN Departments d ON u.DepartmentId = d.DepartmentId " +
                         "LEFT JOIN Designations g ON u.DesignationtId = g.DesignationId " +
                         "WHERE u.UserId = " + id;

            SqlCommand cmd = new SqlCommand(sql, con);
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                user = new User();
                user.UserId = Convert.ToInt32(reader["UserId"]);
                user.FirstName = reader["FirstName"].ToString();
                user.LastName = reader["LastName"].ToString();
                user.Email = reader["Email"].ToString();
                user.PhoneNumber = reader["PhoneNumber"].ToString();
                user.RoleId = Convert.ToInt32(reader["RoleId"]);

                // nullable columns
                if (reader["DepartmentId"] != DBNull.Value)
                    user.DepartmentId = Convert.ToInt32(reader["DepartmentId"]);
                if (reader["DesignationtId"] != DBNull.Value)
                    user.DesignationId = Convert.ToInt32(reader["DesignationtId"]);

                user.DateOfJoining = Convert.ToDateTime(reader["DateOfJoining"]);
                user.DateOfBirth = Convert.ToDateTime(reader["DateOfBirth"]);
                user.Gender = reader["Gender"].ToString();
                user.Address = reader["Address"].ToString();
                user.AboutEmployee = reader["AboutEmployee"].ToString();
                user.ProfilePicture = reader["ProfilePicture"].ToString();

                if (reader["ReportingManager"] != DBNull.Value)
                    user.ReportingManager = reader["ReportingManager"].ToString();
                if (reader["Status"] != DBNull.Value)
                    user.Status = reader["Status"].ToString();
                if (reader["DepartmentName"] != DBNull.Value)
                    user.DepartmentName = reader["DepartmentName"].ToString();
                if (reader["DesignationName"] != DBNull.Value)
                    user.DesignationName = reader["DesignationName"].ToString();
            }

            reader.Close();
            con.Close();
            return user;
        }

        // True if another employee already uses this email
        public bool EmailExists(string email, int excludeId)
        {
            string connStr = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            string sql = "SELECT COUNT(*) FROM [User] WHERE Email = '" + email.Replace("'", "''") +
                         "' AND UserId <> " + excludeId;

            SqlCommand cmd = new SqlCommand(sql, con);
            int count = Convert.ToInt32(cmd.ExecuteScalar());

            con.Close();
            return count > 0;
        }

        // Update the fields shown in the Edit Employee modal
        public void UpdateUser(User user)
        {
            string connStr = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            // nullable ints: write NULL when nothing is selected
            string deptValue = "NULL";
            if (user.DepartmentId.HasValue)
                deptValue = user.DepartmentId.Value.ToString();

            string desigValue = "NULL";
            if (user.DesignationId.HasValue)
                desigValue = user.DesignationId.Value.ToString();

            string modifiedBy = "";
            if (user.ModifiedBy != null)
                modifiedBy = user.ModifiedBy.Replace("'", "''");

            string sql = "UPDATE [User] SET " +
                         "FirstName = '" + user.FirstName.Replace("'", "''") + "', " +
                         "LastName = '" + user.LastName.Replace("'", "''") + "', " +
                         "Email = '" + user.Email.Replace("'", "''") + "', " +
                         "PhoneNumber = '" + user.PhoneNumber.Replace("'", "''") + "', " +
                         "DepartmentId = " + deptValue + ", " +
                         "DesignationtId = " + desigValue + ", " +
                         "DateOfJoining = '" + user.DateOfJoining.ToString("yyyy-MM-dd") + "', " +
                         "DateOfBirth = '" + user.DateOfBirth.ToString("yyyy-MM-dd") + "', " +
                         "Gender = '" + user.Gender.Replace("'", "''") + "', " +
                         "Address = '" + user.Address.Replace("'", "''") + "', " +
                         "AboutEmployee = '" + user.AboutEmployee.Replace("'", "''") + "', " +
                         "ModifiedBy = '" + modifiedBy + "', " +
                         "ModifiedAt = GETDATE() " +
                         "WHERE UserId = " + user.UserId;

            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.ExecuteNonQuery();

            con.Close();
        }

        // Departments for the dropdown
        public List<Department> GetDepartmentList()
        {
            List<Department> list = new List<Department>();

            string connStr = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            string sql = "SELECT DepartmentId, Name FROM Departments WHERE Status = 'Active' ORDER BY Name";
            SqlCommand cmd = new SqlCommand(sql, con);
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                Department d = new Department();
                d.DepartmentId = Convert.ToInt32(reader["DepartmentId"]);
                d.Name = reader["Name"].ToString();
                list.Add(d);
            }

            reader.Close();
            con.Close();
            return list;
        }

        // Designations for the dropdown
        public List<Designation> GetDesignationList()
        {
            List<Designation> list = new List<Designation>();

            string connStr = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            string sql = "SELECT DesignationId, Name FROM Designations WHERE status = 'Active' ORDER BY Name";
            SqlCommand cmd = new SqlCommand(sql, con);
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                Designation g = new Designation();
                g.DesignationId = Convert.ToInt32(reader["DesignationId"]);
                g.Name = reader["Name"].ToString();
                list.Add(g);
            }

            reader.Close();
            con.Close();
            return list;
        }

        // Find the UserId of the logged-in person from their email
        public int GetUserIdByEmail(string email)
        {
            int id = 0;

            string connStr = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            string sql = "SELECT UserId FROM [User] WHERE Email = '" + email.Replace("'", "''") + "'";
            SqlCommand cmd = new SqlCommand(sql, con);
            object result = cmd.ExecuteScalar();

            if (result != null)
                id = Convert.ToInt32(result);

            con.Close();
            return id;
        }
    }
}