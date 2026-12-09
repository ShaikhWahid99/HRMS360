using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using HRMS.Interface;
using HRMS.Models;

namespace HRMS.Services
{
    public class DepartmentService : IDepartmentService
    {
        string connStr = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;

        public List<Department> GetDepartments(string status, string sortBy)
        {
            List<Department> departments = new List<Department>();

            string sql = "SELECT DepartmentId, Name, NoOfEmployee, Status, CreatedAt, CreatedBy, ModifiedBy, ModifiedAt FROM Departments WHERE 1=1";

            if (status == "Active" || status == "Inactive")
                sql += " AND Status = '" + status + "'";

            if (sortBy == "Last7Days")
                sql += " AND CreatedAt >= DATEADD(DAY, -7, GETDATE())";
            else if (sortBy == "LastMonth")
                sql += " AND CreatedAt >= DATEADD(MONTH, -1, GETDATE())";

            if (sortBy == "Ascending")
                sql += " ORDER BY Name ASC";
            else if (sortBy == "Descending")
                sql += " ORDER BY Name DESC";
            else if (sortBy == "RecentlyAdded")
                sql += " ORDER BY CreatedAt DESC";
            else
                sql += " ORDER BY DepartmentId DESC";

            SqlConnection con = new SqlConnection(connStr);
            con.Open();
            SqlCommand cmd = new SqlCommand(sql, con);
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                Department d = new Department();
                d.DepartmentId = Convert.ToInt32(dr["DepartmentId"]);
                d.Name = dr["Name"].ToString();
                d.NoOfEmployee = dr["NoOfEmployee"] == DBNull.Value ? 0 : Convert.ToInt32(dr["NoOfEmployee"]);
                d.Status = dr["Status"].ToString();
                d.CreatedAt = dr["CreatedAt"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["CreatedAt"]);
                d.CreatedBy = dr["CreatedBy"] == DBNull.Value ? null : dr["CreatedBy"].ToString();
                d.ModifiedBy = dr["ModifiedBy"] == DBNull.Value ? null : dr["ModifiedBy"].ToString();
                d.ModifiedAt = dr["ModifiedAt"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["ModifiedAt"]);
                departments.Add(d);
            }

            con.Close();
            return departments;
        }

        public bool DepartmentExists(string name, int excludeId)
        {
            string safeName = name.Replace("'", "''");
            string sql = "SELECT COUNT(*) FROM Departments WHERE Name = '" + safeName + "' AND DepartmentId <> " + excludeId;

            SqlConnection con = new SqlConnection(connStr);
            con.Open();
            SqlCommand cmd = new SqlCommand(sql, con);
            int count = (int)cmd.ExecuteScalar();
            con.Close();

            return count > 0;
        }

        public int AddDepartment(Department department)
        {
            string safeName = department.Name.Replace("'", "''");
            string sql = "INSERT INTO Departments (Name, Status, CreatedAt, CreatedBy) VALUES ('"
                         + safeName + "', '" + department.Status + "', GETDATE(), '" + department.CreatedBy + "')";

            SqlConnection con = new SqlConnection(connStr);
            con.Open();
            SqlCommand cmd = new SqlCommand(sql, con);
            int rows = cmd.ExecuteNonQuery();
            con.Close();

            return rows;
        }

        public int UpdateDepartment(Department department)
        {
            string safeName = department.Name.Replace("'", "''");
            string sql = "UPDATE Departments SET Name = '" + safeName + "', Status = '" + department.Status
                         + "', ModifiedBy = '" + department.ModifiedBy + "', ModifiedAt = GETDATE() WHERE DepartmentId = " + department.DepartmentId;

            SqlConnection con = new SqlConnection(connStr);
            con.Open();
            SqlCommand cmd = new SqlCommand(sql, con);
            int rows = cmd.ExecuteNonQuery();
            con.Close();

            return rows;
        }

        public int DeleteDepartment(int departmentId)
        {
            string sql = "DELETE FROM Departments WHERE DepartmentId = " + departmentId;

            SqlConnection con = new SqlConnection(connStr);
            con.Open();
            SqlCommand cmd = new SqlCommand(sql, con);
            int rows = cmd.ExecuteNonQuery();
            con.Close();

            return rows;
        }
    }
}