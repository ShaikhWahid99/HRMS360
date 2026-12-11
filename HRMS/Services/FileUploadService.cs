
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using HRMS.Models;
using HRMS.Interface;



namespace HRMS.Services
{
    public class FileUploadService: IFileUploadService
    {
        string cs = ConfigurationManager
            .ConnectionStrings["DBconn"]
            .ConnectionString;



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



        public DataTable GetAllFileUploads(string search)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                    SELECT id,
                           FileName,
                           FilePath,
                           UserId
                    FROM FileUploads
                    WHERE
                        (@Search = ''
                        OR FileName LIKE @Pattern
                        OR CAST(id AS VARCHAR(20)) LIKE @Pattern
                        OR CAST(UserId AS VARCHAR(20)) LIKE @Pattern)
                    ORDER BY id DESC";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@Search",
                        SqlDbType.NVarChar, 200).Value = search;

                    cmd.Parameters.Add("@Pattern",
                        SqlDbType.NVarChar, 210).Value =
                        "%" + search + "%";

                    using (SqlDataAdapter da =
                        new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();

                        da.Fill(dt);

                        return dt;
                    }
                }
            }
        }



        public DataTable GetFileById(int documentId)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                    SELECT id,
                           FileName,
                           FilePath,
                           UserId
                    FROM FileUploads
                    WHERE id = @DocumentId";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@DocumentId",
                        SqlDbType.Int).Value = documentId;

                    using (SqlDataAdapter da =
                        new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();

                        da.Fill(dt);

                        return dt;
                    }
                }
            }
        }



        public bool DeleteFileUpload(
            int documentId,
            out string filePath)
        {
            filePath = "";

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                using (SqlTransaction tran = con.BeginTransaction())
                {
                    try
                    {
                        string selectQuery = @"
                            SELECT FilePath
                            FROM FileUploads
                            WHERE id = @DocumentId";

                        using (SqlCommand cmd = new SqlCommand(
                            selectQuery, con, tran))
                        {
                            cmd.Parameters.Add("@DocumentId",
                                SqlDbType.Int).Value = documentId;

                            object result = cmd.ExecuteScalar();

                            if (result == null ||
                                result == DBNull.Value)
                            {
                                tran.Rollback();
                                return false;
                            }

                            filePath = Convert.ToString(result);
                        }

                        string deleteQuery = @"
                            DELETE FROM FileUploads
                            WHERE id = @DocumentId";

                        using (SqlCommand cmd = new SqlCommand(
                            deleteQuery, con, tran))
                        {
                            cmd.Parameters.Add("@DocumentId",
                                SqlDbType.Int).Value = documentId;

                            int rows = cmd.ExecuteNonQuery();

                            if (rows > 0)
                            {
                                tran.Commit();
                                return true;
                            }

                            tran.Rollback();
                            filePath = "";
                            return false;
                        }
                    }
                    catch
                    {
                        tran.Rollback();
                        filePath = "";
                        throw;
                    }
                }
            }
        }



        public int GetUserIdByEmail(string email)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query =
                    "SELECT UserId FROM Users WHERE Email = @Email";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@Email",
                        SqlDbType.NVarChar, 256).Value = email;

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
    }
}
