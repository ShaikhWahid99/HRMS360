using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using HRMS.Models;

namespace HRMS.Services
{
    public class FileUploadService
    {
        string cs = ConfigurationManager
            .ConnectionStrings["DBconn"]
            .ConnectionString;

       
        public int GetUserIdByEmail(string email)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "SELECT UserId FROM Users WHERE Email = @Email";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 256).Value = email;

                    con.Open();

                    object result = cmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        return Convert.ToInt32(result);
                    }

                    return 0;
                }
            }
        }


        public bool SaveFileUpload(FileUploadModel model)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"INSERT INTO FileUploads
                                 (FileName, FilePath, UserId)
                                 VALUES
                                 (@FileName, @FilePath, @UserId)";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@FileName",
                        SqlDbType.NVarChar, -1).Value = model.FileName;

                    cmd.Parameters.Add("@FilePath",
                        SqlDbType.NVarChar, -1).Value = model.FilePath;

                    cmd.Parameters.Add("@UserId",
                        SqlDbType.Int).Value = model.UserId;

                    con.Open();

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }


        public DataTable GetAllUsers()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"SELECT UserId, Email
                         FROM dbo.[User]
                         ORDER BY Email";

                using (SqlCommand cmd = new SqlCommand(query, con))
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }
    }
}
