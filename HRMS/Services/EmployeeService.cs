using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using HRMS.Interface;
using HRMS.Models;

namespace HRMS.Services
{
    public class EmployeeService : IEmployeeService
    {
        string connStr = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;

        // Get employees with filters and sorting
        public List<User> GetEmployees(
            DateTime? startDate,
            DateTime? endDate,
            int designationId,
            string status,
            string sortBy)
        {
            List<User> list = new List<User>();

            // dates: NULL when empty, otherwise 'yyyy-MM-dd'
            string startValue = "NULL";
            if (startDate.HasValue)
                startValue = "'" + startDate.Value.ToString("yyyy-MM-dd") + "'";

            string endValue = "NULL";
            if (endDate.HasValue)
                endValue = "'" + endDate.Value.ToString("yyyy-MM-dd") + "'";

            string safeStatus = (status ?? "").Replace("'", "''");
            string safeSort = (sortBy ?? "").Replace("'", "''");

            string sql = "exec sp_GetEmployeesw " + startValue + "," + endValue + "," +
                         designationId + ",'" + safeStatus + "','" + safeSort + "'";

            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            SqlCommand cmd = new SqlCommand(sql, con);
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                User u = new User();

                u.UserId = Convert.ToInt32(dr["UserId"]);
                u.FirstName = dr["FirstName"].ToString();
                u.LastName = dr["LastName"].ToString();
                u.Email = dr["Email"].ToString();
                u.PhoneNumber = dr["PhoneNumber"].ToString();

                u.RoleId = Convert.ToInt32(dr["RoleId"]);

                u.DepartmentId = dr["DepartmentId"] == DBNull.Value
                    ? (int?)null : Convert.ToInt32(dr["DepartmentId"]);

                u.DesignationId = dr["DesignationtId"] == DBNull.Value
                    ? (int?)null : Convert.ToInt32(dr["DesignationtId"]);

                u.DateOfJoining = Convert.ToDateTime(dr["DateOfJoining"]);
                u.DateOfBirth = Convert.ToDateTime(dr["DateOfBirth"]);

                u.Gender = dr["Gender"].ToString();
                u.Address = dr["Address"].ToString();
                u.AboutEmployee = dr["AboutEmployee"].ToString();
                u.ProfilePicture = dr["ProfilePicture"].ToString();

                u.ReportingManager = dr["ReportingManager"] == DBNull.Value
                    ? null : dr["ReportingManager"].ToString();

                u.Status = dr["Status"] == DBNull.Value
                    ? "" : dr["Status"].ToString();

                u.CreatedAt = dr["CreatedAt"] == DBNull.Value
                    ? DateTime.MinValue : Convert.ToDateTime(dr["CreatedAt"]);

                u.CreatedBy = dr["CreatedBy"] == DBNull.Value
                    ? null : dr["CreatedBy"].ToString();

                u.ModifiedBy = dr["ModifiedBy"] == DBNull.Value
                    ? null : dr["ModifiedBy"].ToString();

                u.ModifiedAt = dr["ModifiedAt"] == DBNull.Value
                    ? DateTime.MinValue : Convert.ToDateTime(dr["ModifiedAt"]);

                u.RoleName = dr["RoleName"].ToString();
                u.DepartmentName = dr["DepartmentName"].ToString();
                u.DesignationName = dr["DesignationName"].ToString();

                list.Add(u);
            }

            dr.Close();
            con.Close();

            return list;
        }

        // Get active roles
        public List<Role> GetRoles()
        {
            List<Role> list = new List<Role>();

            string sql = "exec sp_GetActiveRoleList";

            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            SqlCommand cmd = new SqlCommand(sql, con);
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                Role r = new Role();

                r.RoleId = Convert.ToInt32(dr["RoleId"]);
                r.RoleName = dr["RoleName"].ToString();

                list.Add(r);
            }

            dr.Close();
            con.Close();

            return list;
        }

        // Get active departments
        public List<Department> GetDepartments()
        {
            List<Department> list = new List<Department>();

            string sql = "exec sp_GetActiveDepartmentList";

            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            SqlCommand cmd = new SqlCommand(sql, con);
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                Department d = new Department();

                d.DepartmentId = Convert.ToInt32(dr["DepartmentId"]);
                d.Name = dr["Name"].ToString();

                list.Add(d);
            }

            dr.Close();
            con.Close();

            return list;
        }

        // Get active designations
        public List<Designation> GetDesignations()
        {
            List<Designation> list = new List<Designation>();

            string sql = "exec sp_GetActiveDesignationList";

            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            SqlCommand cmd = new SqlCommand(sql, con);
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                Designation d = new Designation();

                d.DesignationId = Convert.ToInt32(dr["DesignationId"]);
                d.Name = dr["Name"].ToString();

                list.Add(d);
            }

            dr.Close();
            con.Close();

            return list;
        }

        // Get active managers
        public List<User> GetManagers()
        {
            List<User> list = new List<User>();

            string sql = "exec sp_GetManagers";

            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            SqlCommand cmd = new SqlCommand(sql, con);
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                User u = new User();

                u.UserId = Convert.ToInt32(dr["UserId"]);
                u.FirstName = dr["FirstName"].ToString();
                u.LastName = dr["LastName"].ToString();

                list.Add(u);
            }

            dr.Close();
            con.Close();

            return list;
        }

        // Check duplicate email
        public bool EmailExists(string email, int excludeUserId)
        {
            string safeEmail = email.Replace("'", "''");

            string sql = "exec sp_EmailExists '" + safeEmail + "'," + excludeUserId;

            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            SqlCommand cmd = new SqlCommand(sql, con);

            int count = Convert.ToInt32(cmd.ExecuteScalar());

            con.Close();

            return count > 0;
        }

        // Add employee
        public void AddEmployee(User employee)
        {
            string firstName = employee.FirstName.Replace("'", "''");
            string lastName = employee.LastName.Replace("'", "''");
            string email = employee.Email.Replace("'", "''");
            string password = employee.PasswordHash.Replace("'", "''");
            string phone = employee.PhoneNumber.Replace("'", "''");
            string gender = employee.Gender.Replace("'", "''");
            string address = employee.Address.Replace("'", "''");
            string about = employee.AboutEmployee.Replace("'", "''");
            string image = (employee.ProfilePicture ?? "").Replace("'", "''");
            string status = employee.Status.Replace("'", "''");

            string departmentId = employee.DepartmentId.HasValue
                ? employee.DepartmentId.Value.ToString() : "NULL";

            string designationId = employee.DesignationId.HasValue
                ? employee.DesignationId.Value.ToString() : "NULL";

            string manager = employee.ReportingManager == null
                ? "NULL"
                : "'" + employee.ReportingManager.Replace("'", "''") + "'";

            string createdBy = employee.CreatedBy == null
                ? "NULL"
                : "'" + employee.CreatedBy.Replace("'", "''") + "'";

            string joiningDate = employee.DateOfJoining.ToString("yyyy-MM-dd");
            string birthDate = employee.DateOfBirth.ToString("yyyy-MM-dd");

            string sql = "exec sp_AddEmployee " +
                         "'" + firstName + "','" + lastName + "','" + email + "','" +
                         password + "','" + phone + "'," + employee.RoleId + "," +
                         departmentId + "," + designationId + ",'" + joiningDate + "','" +
                         birthDate + "','" + gender + "','" + address + "','" +
                         about + "','" + image + "'," + manager + "," +
                         createdBy + ",'" + status + "'";

            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.ExecuteNonQuery();

            con.Close();
        }

        // Update employee
        public void UpdateEmployee(User employee)
        {
            string firstName = employee.FirstName.Replace("'", "''");
            string lastName = employee.LastName.Replace("'", "''");
            string email = employee.Email.Replace("'", "''");
            string phone = employee.PhoneNumber.Replace("'", "''");
            string gender = employee.Gender.Replace("'", "''");
            string address = employee.Address.Replace("'", "''");
            string about = employee.AboutEmployee.Replace("'", "''");
            string image = (employee.ProfilePicture ?? "").Replace("'", "''");
            string status = employee.Status.Replace("'", "''");

            string departmentId = employee.DepartmentId.HasValue
                ? employee.DepartmentId.Value.ToString() : "NULL";

            string designationId = employee.DesignationId.HasValue
                ? employee.DesignationId.Value.ToString() : "NULL";

            string manager = employee.ReportingManager == null
                ? "NULL"
                : "'" + employee.ReportingManager.Replace("'", "''") + "'";

            string modifiedBy = employee.ModifiedBy == null
                ? "NULL"
                : "'" + employee.ModifiedBy.Replace("'", "''") + "'";

            // Password: NULL when empty, so the old password stays
            string password = "NULL";
            if (!string.IsNullOrWhiteSpace(employee.PasswordHash))
                password = "'" + employee.PasswordHash.Replace("'", "''") + "'";

            string sql = "exec sp_UpdateEmployee " + employee.UserId + "," +
                         "'" + firstName + "','" + lastName + "','" + email + "'," +
                         password + ",'" + phone + "'," + employee.RoleId + "," +
                         departmentId + "," + designationId + ",'" +
                         employee.DateOfJoining.ToString("yyyy-MM-dd") + "','" +
                         employee.DateOfBirth.ToString("yyyy-MM-dd") + "','" +
                         gender + "','" + address + "','" + about + "','" +
                         image + "'," + manager + ",'" + status + "'," + modifiedBy;

            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.ExecuteNonQuery();

            con.Close();
        }

        // Delete employee
        public void DeleteEmployee(int userId)
        {
            string sql = "exec sp_DeleteEmployee " + userId;

            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.ExecuteNonQuery();

            con.Close();
        }

        // Total employees
        public int GetTotalEmployeeCount()
        {
            string sql = "exec sp_GetTotalEmployeeCount";

            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            SqlCommand cmd = new SqlCommand(sql, con);

            int count = Convert.ToInt32(cmd.ExecuteScalar());

            con.Close();

            return count;
        }

        // Active employees
        public int GetActiveEmployeeCount()
        {
            string sql = "exec sp_GetActiveEmployeeCount";

            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            SqlCommand cmd = new SqlCommand(sql, con);

            int count = Convert.ToInt32(cmd.ExecuteScalar());

            con.Close();

            return count;
        }

        // Inactive employees
        public int GetInactiveEmployeeCount()
        {
            string sql = "exec sp_GetInactiveEmployeeCount";

            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            SqlCommand cmd = new SqlCommand(sql, con);

            int count = Convert.ToInt32(cmd.ExecuteScalar());

            con.Close();

            return count;
        }

        // Employees who joined during the current month
        public int GetNewJoinerCount()
        {
            string sql = "exec sp_GetNewJoinerCount";

            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            SqlCommand cmd = new SqlCommand(sql, con);

            int count = Convert.ToInt32(cmd.ExecuteScalar());

            con.Close();

            return count;
        }
    }
}