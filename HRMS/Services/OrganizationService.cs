using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using HRMS.Interface;
using HRMS.Models;

namespace HRMS.Services
{
    public class OrganizationService : IOrganizationService
    {
        private string GetConnectionString()
        {
            return ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
        }

        public List<Organization> GetAllOrganizations()
        {
            List<Organization> list = new List<Organization>();
            string sql = "SELECT OrganizationId, OrganizationName, OrganizationDescription, OrganizationAddress, OrganizationPhone, OrganizationEmail, OrganizationLogo FROM Organization ORDER BY OrganizationId DESC";

            SqlConnection con = new SqlConnection(GetConnectionString());
            con.Open();
            SqlCommand cmd = new SqlCommand(sql, con);
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                Organization org = new Organization();
                org.OrganizationId = Convert.ToInt32(reader["OrganizationId"]);
                org.OrganizationName = reader["OrganizationName"] == DBNull.Value ? null : reader["OrganizationName"].ToString();
                org.OrganizationDescription = reader["OrganizationDescription"] == DBNull.Value ? null : reader["OrganizationDescription"].ToString();
                org.OrganizationAddress = reader["OrganizationAddress"] == DBNull.Value ? null : reader["OrganizationAddress"].ToString();
                org.OrganizationPhone = reader["OrganizationPhone"] == DBNull.Value ? null : reader["OrganizationPhone"].ToString();
                org.OrganizationEmail = reader["OrganizationEmail"] == DBNull.Value ? null : reader["OrganizationEmail"].ToString();
                org.OrganizationLogo = reader["OrganizationLogo"] == DBNull.Value ? null : reader["OrganizationLogo"].ToString();
                list.Add(org);
            }

            reader.Close();
            con.Close();
            return list;
        }

        public Organization GetOrganizationById(int id)
        {
            Organization org = null;
            string sql = "SELECT OrganizationId, OrganizationName, OrganizationDescription, OrganizationAddress, OrganizationPhone, OrganizationEmail, OrganizationLogo FROM Organization WHERE OrganizationId = " + id;

            SqlConnection con = new SqlConnection(GetConnectionString());
            con.Open();
            SqlCommand cmd = new SqlCommand(sql, con);
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                org = new Organization();
                org.OrganizationId = Convert.ToInt32(reader["OrganizationId"]);
                org.OrganizationName = reader["OrganizationName"] == DBNull.Value ? null : reader["OrganizationName"].ToString();
                org.OrganizationDescription = reader["OrganizationDescription"] == DBNull.Value ? null : reader["OrganizationDescription"].ToString();
                org.OrganizationAddress = reader["OrganizationAddress"] == DBNull.Value ? null : reader["OrganizationAddress"].ToString();
                org.OrganizationPhone = reader["OrganizationPhone"] == DBNull.Value ? null : reader["OrganizationPhone"].ToString();
                org.OrganizationEmail = reader["OrganizationEmail"] == DBNull.Value ? null : reader["OrganizationEmail"].ToString();
                org.OrganizationLogo = reader["OrganizationLogo"] == DBNull.Value ? null : reader["OrganizationLogo"].ToString();
            }

            reader.Close();
            con.Close();
            return org;
        }

        public bool AddOrganization(Organization org)
        {
            string name = (org.OrganizationName ?? "").Replace("'", "''");
            string desc = (org.OrganizationDescription ?? "").Replace("'", "''");
            string addr = (org.OrganizationAddress ?? "").Replace("'", "''");
            string phone = (org.OrganizationPhone ?? "").Replace("'", "''");
            string email = (org.OrganizationEmail ?? "").Replace("'", "''");
            string logo = (org.OrganizationLogo ?? "").Replace("'", "''");

            string sql = "INSERT INTO Organization (OrganizationName, OrganizationDescription, OrganizationAddress, OrganizationPhone, OrganizationEmail, OrganizationLogo) " +
                         "VALUES ('" + name + "', '" + desc + "', '" + addr + "', '" + phone + "', '" + email + "', '" + logo + "')";

            SqlConnection con = new SqlConnection(GetConnectionString());
            con.Open();
            SqlCommand cmd = new SqlCommand(sql, con);
            int rows = cmd.ExecuteNonQuery();
            con.Close();

            return rows > 0;
        }

        public bool UpdateOrganization(Organization org)
        {
            string name = (org.OrganizationName ?? "").Replace("'", "''");
            string desc = (org.OrganizationDescription ?? "").Replace("'", "''");
            string addr = (org.OrganizationAddress ?? "").Replace("'", "''");
            string phone = (org.OrganizationPhone ?? "").Replace("'", "''");
            string email = (org.OrganizationEmail ?? "").Replace("'", "''");
            string logo = (org.OrganizationLogo ?? "").Replace("'", "''");

            string sql = "UPDATE Organization SET " +
                         "OrganizationName = '" + name + "', " +
                         "OrganizationDescription = '" + desc + "', " +
                         "OrganizationAddress = '" + addr + "', " +
                         "OrganizationPhone = '" + phone + "', " +
                         "OrganizationEmail = '" + email + "', " +
                         "OrganizationLogo = '" + logo + "' " +
                         "WHERE OrganizationId = " + org.OrganizationId;

            SqlConnection con = new SqlConnection(GetConnectionString());
            con.Open();
            SqlCommand cmd = new SqlCommand(sql, con);
            int rows = cmd.ExecuteNonQuery();
            con.Close();

            return rows > 0;
        }

        public bool DeleteOrganization(int id)
        {
            string sql = "DELETE FROM Organization WHERE OrganizationId = " + id;

            SqlConnection con = new SqlConnection(GetConnectionString());
            con.Open();
            SqlCommand cmd = new SqlCommand(sql, con);
            int rows = cmd.ExecuteNonQuery();
            con.Close();

            return rows > 0;
        }
    }
}