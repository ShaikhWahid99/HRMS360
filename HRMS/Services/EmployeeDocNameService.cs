
using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using HRMS.Models;
using HRMS.Interface;

namespace HRMS.Services
{
    public class EmployeeDocNameService: IEmployeeDocNameService
    {
        string cs = ConfigurationManager.ConnectionStrings["DBconn"].ConnectionString;

        // Insert
        public int InsertEmployeeDocName(EmployeeDocName doc)
        {
            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("sp_InsertEmployeeDocName", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@DocName", SqlDbType.NVarChar, 200).Value = doc.DocName;

                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        // Display All
        public DataTable GetEmployeeDocNames()
        {
            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("sp_GetEmployeeDocNames", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                DataTable dt = new DataTable();

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }

                return dt;
            }
        }

        // Get By ID
        public DataTable GetEmployeeDocNameById(int id)
        {
            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("sp_GetEmployeeDocNameById", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

                DataTable dt = new DataTable();

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }

                return dt;
            }
        }

        // Update
        public int UpdateEmployeeDocName(EmployeeDocName doc)
        {
            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("sp_UpdateEmployeeDocName", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = doc.Id;
                cmd.Parameters.Add("@DocName", SqlDbType.NVarChar, 200).Value = doc.DocName;

                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        // Delete
        public int DeleteEmployeeDocName(int id)
        {
            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("sp_DeleteEmployeeDocName", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}
