
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace HRMS.Services
{
    public class Events
    {
        SqlConnection con = new SqlConnection(
            ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString
        );

        // Get All Events
        public DataTable GetAllEvents()
        {
            SqlCommand cmd = new SqlCommand("sp_GetAllEvents", con);
            cmd.CommandType = CommandType.StoredProcedure;

            DataTable dt = new DataTable();

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);

            return dt;
        }

        // Add Event
        public int AddEvent(string title, DateTime date)
        {
            SqlCommand cmd = new SqlCommand("sp_AddEvent", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@Title", SqlDbType.VarChar, 100).Value = title;
            cmd.Parameters.Add("@Date", SqlDbType.Date).Value = date.Date;

            con.Open();

            int result = cmd.ExecuteNonQuery();

            con.Close();

            return result;
        }
    }
}
