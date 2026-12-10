using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using HRMS.Interface;
using HRMS.Models;

namespace HRMS.Services
{
    public class RoleService : IRoleService
    {
        string connStr = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;

        // Get roles with status filter and sorting
        public List<Role> GetRoles(string status, string sortBy)
        {
            List<Role> list = new List<Role>();

            string sql = @"SELECT RoleId, RoleName, Status,
                           CreatedAt, CreatedBy, ModifiedBy, ModifiedAt
                           FROM [Role] WHERE 1=1 ";

            // Status filter
            if (status == "Active")
            {
                sql += " AND Status = 'Active' ";
            }
            else if (status == "Inactive")
            {
                sql += " AND Status = 'Inactive' ";
            }

            // Date filters
            if (sortBy == "LastMonth")
            {
                sql += @" AND CreatedAt >= DATEADD(MONTH, -1,
                           DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))
                           AND CreatedAt < DATEFROMPARTS(YEAR(GETDATE()),
                           MONTH(GETDATE()), 1) ";
            }
            else if (sortBy == "Last7Days")
            {
                sql += " AND CreatedAt >= DATEADD(DAY, -7, GETDATE()) ";
            }

            // Sorting
            if (sortBy == "Ascending")
            {
                sql += " ORDER BY RoleName ASC ";
            }
            else if (sortBy == "Descending")
            {
                sql += " ORDER BY RoleName DESC ";
            }
            else
            {
                sql += " ORDER BY CreatedAt DESC, RoleId DESC ";
            }

            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            SqlCommand cmd = new SqlCommand(sql, con);
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                Role r = new Role();

                r.RoleId = Convert.ToInt32(dr["RoleId"]);
                r.RoleName = dr["RoleName"].ToString();
                r.Status = dr["Status"].ToString();

                r.CreatedAt = dr["CreatedAt"] == DBNull.Value
                    ? (DateTime?)null : Convert.ToDateTime(dr["CreatedAt"]);

                r.CreatedBy = dr["CreatedBy"] == DBNull.Value
                    ? null : dr["CreatedBy"].ToString();

                r.ModifiedBy = dr["ModifiedBy"] == DBNull.Value
                    ? null : dr["ModifiedBy"].ToString();

                r.ModifiedAt = dr["ModifiedAt"] == DBNull.Value
                    ? (DateTime?)null : Convert.ToDateTime(dr["ModifiedAt"]);

                list.Add(r);
            }

            dr.Close();
            con.Close();

            return list;
        }

        // Add role
        public void AddRole(Role role)
        {
            string roleName = role.RoleName.Replace("'", "''");
            string status = role.Status.Replace("'", "''");

            string createdBy = role.CreatedBy == null
                ? "NULL"
                : "'" + role.CreatedBy.Replace("'", "''") + "'";

            string sql = "INSERT INTO [Role] " +
                         "(RoleName, Status, CreatedAt, CreatedBy) " +
                         "VALUES ('" + roleName + "', '" + status +
                         "', GETDATE(), " + createdBy + ")";

            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.ExecuteNonQuery();

            con.Close();
        }

        // Update role
        public void UpdateRole(Role role)
        {
            string roleName = role.RoleName.Replace("'", "''");
            string status = role.Status.Replace("'", "''");

            string modifiedBy = role.ModifiedBy == null
                ? "NULL"
                : "'" + role.ModifiedBy.Replace("'", "''") + "'";

            string sql = "UPDATE [Role] SET " +
                         "RoleName = '" + roleName + "', " +
                         "Status = '" + status + "', " +
                         "ModifiedBy = " + modifiedBy + ", " +
                         "ModifiedAt = GETDATE() " +
                         "WHERE RoleId = " + role.RoleId;

            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.ExecuteNonQuery();

            con.Close();
        }

        // Delete role
        public void DeleteRole(int id)
        {
            string sql = "DELETE FROM [Role] WHERE RoleId = " + id;

            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.ExecuteNonQuery();

            con.Close();
        }
    }
}
