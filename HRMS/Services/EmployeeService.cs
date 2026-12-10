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

            string sql = @"SELECT
                           U.UserId,
                           U.FirstName,
                           U.LastName,
                           U.Email,
                           U.PhoneNumber,
                           U.RoleId,
                           U.DepartmentId,
                           U.DesignationtId,
                           U.DateOfJoining,
                           U.DateOfBirth,
                           U.Gender,
                           U.Address,
                           U.AboutEmployee,
                           U.ProfilePicture,
                           U.ReportingManager,
                           U.Status,
                           U.CreatedAt,
                           U.CreatedBy,
                           U.ModifiedBy,
                           U.ModifiedAt,
                           R.RoleName,
                           D.Name AS DepartmentName,
                           DS.Name AS DesignationName
                           FROM [User] U
                           LEFT JOIN [Role] R ON U.RoleId = R.RoleId
                           LEFT JOIN Departments D ON U.DepartmentId = D.DepartmentId
                           LEFT JOIN Designations DS ON U.DesignationtId = DS.DesignationId
                           WHERE 1=1 ";

            if (startDate.HasValue)
            {
                sql += " AND U.DateOfJoining >= '" +
                    startDate.Value.ToString("yyyy-MM-dd") + "' ";
            }

            if (endDate.HasValue)
            {
                sql += " AND U.DateOfJoining < '" +
                    endDate.Value.AddDays(1).ToString("yyyy-MM-dd") + "' ";
            }

            if (designationId > 0)
            {
                sql += " AND U.DesignationtId = " + designationId;
            }

            if (status == "Active" || status == "Inactive")
            {
                sql += " AND U.Status = '" + status + "' ";
            }

            if (sortBy == "Ascending")
            {
                sql += " ORDER BY U.FirstName ASC ";
            }
            else if (sortBy == "Descending")
            {
                sql += " ORDER BY U.FirstName DESC ";
            }
            else if (sortBy == "Last7Days")
            {
                sql += " AND U.CreatedAt >= DATEADD(DAY, -7, GETDATE()) ";
                sql += " ORDER BY U.CreatedAt DESC ";
            }
            else if (sortBy == "LastMonth")
            {
                sql += @" AND U.CreatedAt >= DATEADD(MONTH, -1, GETDATE())
                          ORDER BY U.CreatedAt DESC ";
            }
            else
            {
                sql += " ORDER BY U.UserId DESC ";
            }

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

            string sql = "SELECT RoleId, RoleName FROM [Role] " +
                         "WHERE Status = 'Active' ORDER BY RoleName";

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

            string sql = "SELECT DepartmentId, Name FROM Departments " +
                         "WHERE Status = 'Active' ORDER BY Name";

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

            string sql = "SELECT DesignationId, Name FROM Designations " +
                         "WHERE status = 'Active' ORDER BY Name";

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

            string sql = @"SELECT U.UserId, U.FirstName, U.LastName
                           FROM [User] U
                           INNER JOIN [Role] R ON U.RoleId = R.RoleId
                           WHERE R.RoleName = 'Manager'
                           AND U.Status = 'Active'
                           ORDER BY U.FirstName";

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

            string sql = "SELECT COUNT(*) FROM [User] " +
                         "WHERE Email = '" + safeEmail + "' " +
                         "AND UserId <> " + excludeUserId;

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

            string sql = "INSERT INTO [User] " +
                         "(FirstName, LastName, Email, PasswordHash, PhoneNumber, " +
                         "RoleId, DepartmentId, DesignationtId, DateOfJoining, " +
                         "DateOfBirth, Gender, Address, AboutEmployee, ProfilePicture, " +
                         "ReportingManager, CreatedAt, CreatedBy, Status) VALUES (" +
                         "'" + firstName + "', '" + lastName + "', '" + email + "', '" +
                         password + "', '" + phone + "', " + employee.RoleId + ", " +
                         departmentId + ", " + designationId + ", '" + joiningDate +
                         "', '" + birthDate + "', '" + gender + "', '" + address +
                         "', '" + about + "', '" + image + "', " + manager +
                         ", GETDATE(), " + createdBy + ", '" + status + "')";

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

            string sql = "UPDATE [User] SET " +
                         "FirstName = '" + firstName + "', " +
                         "LastName = '" + lastName + "', " +
                         "Email = '" + email + "', " +
                         "PhoneNumber = '" + phone + "', " +
                         "RoleId = " + employee.RoleId + ", " +
                         "DepartmentId = " + departmentId + ", " +
                         "DesignationtId = " + designationId + ", " +
                         "DateOfJoining = '" + employee.DateOfJoining.ToString("yyyy-MM-dd") + "', " +
                         "DateOfBirth = '" + employee.DateOfBirth.ToString("yyyy-MM-dd") + "', " +
                         "Gender = '" + gender + "', " +
                         "Address = '" + address + "', " +
                         "AboutEmployee = '" + about + "', " +
                         "ProfilePicture = '" + image + "', " +
                         "ReportingManager = " + manager + ", " +
                         "Status = '" + status + "', " +
                         "ModifiedBy = " + modifiedBy + ", " +
                         "ModifiedAt = GETDATE() " +
                         "WHERE UserId = " + employee.UserId;

            // Update password only when a new password is supplied
            if (!string.IsNullOrWhiteSpace(employee.PasswordHash))
            {
                string password = employee.PasswordHash.Replace("'", "''");

                sql = sql.Replace(
                    "ModifiedAt = GETDATE()",
                    "PasswordHash = '" + password + "', ModifiedAt = GETDATE()"
                );
            }

            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.ExecuteNonQuery();

            con.Close();
        }

        // Delete employee
        public void DeleteEmployee(int userId)
        {
            string sql = "DELETE FROM [User] WHERE UserId = " + userId;

            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.ExecuteNonQuery();

            con.Close();
        }

        // Total employees
        public int GetTotalEmployeeCount()
        {
            string sql = "SELECT COUNT(*) FROM [User]";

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
            string sql = "SELECT COUNT(*) FROM [User] WHERE Status = 'Active'";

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
            string sql = "SELECT COUNT(*) FROM [User] WHERE Status = 'Inactive'";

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
            string sql = @"SELECT COUNT(*) FROM [User]
                           WHERE DateOfJoining >=
                           DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1)
                           AND DateOfJoining < DATEADD(MONTH, 1,
                           DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))";

            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            SqlCommand cmd = new SqlCommand(sql, con);

            int count = Convert.ToInt32(cmd.ExecuteScalar());

            con.Close();

            return count;
        }
    }
}
