
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using HRMS.Interface;

namespace HRMS.Services
{
    public class AEventService: IAEventService
    {
        string cs = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
        SqlConnection conn = new SqlConnection(
           ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString
       );


        // FETCH ALL EVENTS
        public DataTable GetAllEvents()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("sp_GetAllEvents", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }

            return dt;
        }

        // FETCH EVENT TYPES
        public DataTable GetEventTypes()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("sp_GetEventTypes", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }

            return dt;
        }

        // INSERT NEW EVENT
        public string AddEvent(string title, DateTime date, int eventTypeId)
        {
            using (SqlConnection conn = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("sp_AddEvent", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Title", title);
                cmd.Parameters.AddWithValue("@Date", date);
                cmd.Parameters.AddWithValue("@EventTypeId", eventTypeId);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            return "Event Added Successfully";
        }

       
        public DataTable GetEventById(int id)
        {
            DataTable dt = new DataTable();

            string query = @"SELECT Id, Title, [Date], EventTypeId
                             FROM Events WHERE Id = @Id";

            using (SqlConnection conn = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Id", id);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }

            return dt;
        }

        // UPDATE EVENT
        public string UpdateEvent(int id, string title, DateTime date, int eventTypeId)
        {
            string query = @"UPDATE Events
                             SET Title = @Title,
                                 [Date] = @Date,
                                 EventTypeId = @EventTypeId
                             WHERE Id = @Id";

            using (SqlConnection conn = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@Title", title);
                cmd.Parameters.AddWithValue("@Date", date);
                cmd.Parameters.AddWithValue("@EventTypeId", eventTypeId);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            return "Event Updated Successfully";
        }

        // DELETE EVENT
        public string DeleteEvent(int id)
        {
            string query = "DELETE FROM Events WHERE Id = @Id";

            using (SqlConnection conn = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            return "Event Deleted Successfully";
        }

        public DataTable GetEventType()
        {
            SqlCommand cmd = new SqlCommand("sp_GetEventTypes", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataTable dt = new DataTable();

            da.Fill(dt);

            return dt;
        }

        // INSERT EVENT TYPE

        public void AddEventType(string name, string color)
        {
            SqlCommand cmd = new SqlCommand("sp_AddEventType", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Name", name);
            cmd.Parameters.AddWithValue("@Color", color);

            conn.Open();

            cmd.ExecuteNonQuery();

            conn.Close();
        }

        // DELETE EVENT TYPE

        public void DeleteEventType(int id)
        {
            SqlCommand cmd = new SqlCommand("sp_DeleteEventType", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Id", id);

            conn.Open();

            cmd.ExecuteNonQuery();

            conn.Close();
        }
    }
}
