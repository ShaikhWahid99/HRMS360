
using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using HRMS.Interface;

namespace HRMS.Services

{
    public class AdminDocNameService :IAdminDocNameService
    {
        SqlConnection con = new SqlConnection(
            ConfigurationManager.ConnectionStrings["DBconn"].ConnectionString
        );

        // Insert Document
        public int InsertDocument(string docName)
        {
            SqlCommand cmd = new SqlCommand(
                "sp_InsertAdminDocName", con);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@DocName", SqlDbType.NVarChar).Value = docName;

            con.Open();
            int result = cmd.ExecuteNonQuery();
            con.Close();

            return result;
        }

        // Display All Documents
        public DataTable GetAllDocuments()
        {
            SqlCommand cmd = new SqlCommand(
                "sp_GetAdminDocNames", con);

            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();

            da.Fill(dt);

            return dt;
        }

        // Get Document By ID
        public DataTable GetDocumentById(int id)
        {
            SqlCommand cmd = new SqlCommand(
                "sp_GetAdminDocNameById", con);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();

            da.Fill(dt);

            return dt;
        }

        // Update Document
        public int UpdateDocument(int id, string docName)
        {
            SqlCommand cmd = new SqlCommand(
                "sp_UpdateAdminDocName", con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            cmd.Parameters.Add("@DocName", SqlDbType.NVarChar).Value = docName;

            con.Open();
            int result = cmd.ExecuteNonQuery();
            con.Close();

            return result;
        }

        // Delete Document
        public int DeleteDocument(int id)
        {
            SqlCommand cmd = new SqlCommand(
                "sp_DeleteAdminDocName", con);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            con.Open();
            int result = cmd.ExecuteNonQuery();
            con.Close();

            return result;
        }
    }
}
