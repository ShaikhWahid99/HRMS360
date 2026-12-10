using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using HRMS.Interface;
using HRMS.Models;

namespace HRMS.Services
{
    public class DesignationService : IDesignationService
    {
        string connStr = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;

        public List<Designation> GetDesignations()
        {
            List<Designation> list = new List<Designation>();

            string sql = @"SELECT 
                            D.DesignationId,
                            D.DepartmentId,
                            D.Name,
                            ISNULL(D.NoOfEmployee, 0) AS NoOfEmployee,
                            D.status,
                            D.CreatedAt,
                            D.CreatedBy,
                            D.ModifiedBy,
                            D.ModifiedAt,
                            DP.Name AS DepartmentName
                           FROM Designations D
                           INNER JOIN Departments DP
                           ON D.DepartmentId = DP.DepartmentId
                           ORDER BY D.DesignationId";

            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            SqlCommand cmd = new SqlCommand(sql, con);
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                Designation d = new Designation();

                d.DesignationId = Convert.ToInt32(dr["DesignationId"]);
                d.DepartmentId = Convert.ToInt32(dr["DepartmentId"]);
                d.Name = dr["Name"].ToString();
                d.NoOfEmployee = Convert.ToInt32(dr["NoOfEmployee"]);
                d.status = dr["status"].ToString();

                d.CreatedAt = dr["CreatedAt"] == DBNull.Value
                    ? (DateTime?)null : Convert.ToDateTime(dr["CreatedAt"]);

                d.CreatedBy = dr["CreatedBy"] == DBNull.Value
                    ? null : dr["CreatedBy"].ToString();

                d.ModifiedBy = dr["ModifiedBy"] == DBNull.Value
                    ? null : dr["ModifiedBy"].ToString();

                d.ModifiedAt = dr["ModifiedAt"] == DBNull.Value
                    ? (DateTime?)null : Convert.ToDateTime(dr["ModifiedAt"]);

                d.DepartmentName = dr["DepartmentName"].ToString();

                list.Add(d);
            }

            dr.Close();
            con.Close();

            return list;
        }

        public List<Department> GetDepartments()
        {
            List<Department> list = new List<Department>();

            string sql = "SELECT DepartmentId, Name FROM Departments ORDER BY Name";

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

        public void AddDesignation(Designation designation)
        {
            string name = designation.Name.Replace("'", "''");
            string status = designation.status.Replace("'", "''");

            string createdBy = designation.CreatedBy == null
                ? "NULL"
                : "'" + designation.CreatedBy.Replace("'", "''") + "'";

            string sql = "INSERT INTO Designations " +
                         "(DepartmentId, Name, NoOfEmployee, status, CreatedAt, CreatedBy) " +
                         "VALUES (" + designation.DepartmentId + ", '" +
                         name + "', 0, '" + status + "', GETDATE(), " +
                         createdBy + ")";

            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.ExecuteNonQuery();

            con.Close();
        }

        public void UpdateDesignation(Designation designation)
        {
            string name = designation.Name.Replace("'", "''");
            string status = designation.status.Replace("'", "''");

            string modifiedBy = designation.ModifiedBy == null
                ? "NULL"
                : "'" + designation.ModifiedBy.Replace("'", "''") + "'";

            string sql = "UPDATE Designations SET " +
                         "DepartmentId = " + designation.DepartmentId + ", " +
                         "Name = '" + name + "', " +
                         "status = '" + status + "', " +
                         "ModifiedBy = " + modifiedBy + ", " +
                         "ModifiedAt = GETDATE() " +
                         "WHERE DesignationId = " + designation.DesignationId;

            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.ExecuteNonQuery();

            con.Close();
        }

        public void DeleteDesignation(int id)
        {
            string sql = "DELETE FROM Designations WHERE DesignationId = " + id;

            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.ExecuteNonQuery();

            con.Close();
        }
    }
}
