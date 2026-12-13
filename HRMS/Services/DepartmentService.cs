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

            // empty text means "no filter" / "default sort"
            string safeStatus = (status ?? "").Replace("'", "''");
            string safeSort = (sortBy ?? "").Replace("'", "''");
            string sql = "exec sp_GetDepartments '" + safeStatus + "','" + safeSort + "'";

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
            string sql = "exec sp_DepartmentExists '" + safeName + "'," + excludeId;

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
            string safeStatus = (department.Status ?? "").Replace("'", "''");
            string safeCreatedBy = (department.CreatedBy ?? "").Replace("'", "''");
            string sql = "exec sp_AddDepartment '" + safeName + "','" + safeStatus + "','" + safeCreatedBy + "'";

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
            string safeStatus = (department.Status ?? "").Replace("'", "''");
            string safeModifiedBy = (department.ModifiedBy ?? "").Replace("'", "''");
            string sql = "exec sp_UpdateDepartment " + department.DepartmentId + ",'" + safeName + "','" + safeStatus + "','" + safeModifiedBy + "'";

            SqlConnection con = new SqlConnection(connStr);
            con.Open();
            SqlCommand cmd = new SqlCommand(sql, con);
            int rows = cmd.ExecuteNonQuery();
            con.Close();

            return rows;
        }

        public int DeleteDepartment(int departmentId)
        {
            string sql = "exec sp_DeleteDepartment " + departmentId;

            SqlConnection con = new SqlConnection(connStr);
            con.Open();
            SqlCommand cmd = new SqlCommand(sql, con);
            int rows = cmd.ExecuteNonQuery();
            con.Close();

            return rows;
        }
    }
}