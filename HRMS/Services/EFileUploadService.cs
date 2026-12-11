
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using HRMS.Interface;

namespace HRMS.Services
{
    public class EFileUploadService : IEFileUploadService
    {
        SqlConnection con = new SqlConnection(
            ConfigurationManager.ConnectionStrings["DBconn"].ConnectionString
        );

        // Get UserId using email
        public int GetUserIdByEmail(string email)
        {
            using (SqlCommand cmd = new SqlCommand(
                "dbo.sp_GetUserIdByEmail", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Email", email);

                if (con.State == ConnectionState.Closed)
                    con.Open();

                object result = cmd.ExecuteScalar();

                con.Close();

                if (result == null || result == DBNull.Value)
                    return 0;

                return Convert.ToInt32(result);
            }
        }


        // Save uploaded file details
        public void InsertFileUpload(
            string fileName, string filePath, int userId)
        {
            using (SqlCommand cmd = new SqlCommand(
                "sp_InsertFileUpload", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@FileName", fileName);
                cmd.Parameters.AddWithValue("@FilePath", filePath);
                cmd.Parameters.AddWithValue("@UserId", userId);

                if (con.State == ConnectionState.Closed)
                    con.Open();

                cmd.ExecuteNonQuery();

                con.Close();
            }
        }


        // Fetch only logged-in employee files
        public DataTable GetFilesByUserId(int userId)
        {
            DataTable dt = new DataTable();

            using (SqlCommand cmd = new SqlCommand(
                "sp_GetFilesByUserId", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@UserId", userId);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }

            return dt;
        }
    }
}

