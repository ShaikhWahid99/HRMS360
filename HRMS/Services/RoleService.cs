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

            // empty text means "no filter" / "default sort"
            string safeStatus = (status ?? "").Replace("'", "''");
            string safeSort = (sortBy ?? "").Replace("'", "''");
            string sql = "exec sp_GetRoles '" + safeStatus + "','" + safeSort + "'";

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

            // NULL without quotes, or the text inside quotes
            string createdBy = role.CreatedBy == null
                ? "NULL"
                : "'" + role.CreatedBy.Replace("'", "''") + "'";

            string sql = "exec sp_AddRole '" + roleName + "','" + status + "'," + createdBy;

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

            string sql = "exec sp_UpdateRole " + role.RoleId + ",'" + roleName + "','" + status + "'," + modifiedBy;

            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.ExecuteNonQuery();

            con.Close();
        }

        // Delete role
        public void DeleteRole(int id)
        {
            string sql = "exec sp_DeleteRole " + id;

            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.ExecuteNonQuery();

            con.Close();
        }
    }
}