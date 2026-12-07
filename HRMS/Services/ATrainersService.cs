using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using HRMS.Models;

namespace HRMS.Services
{
    public class ATrainersService
    {
        string cs = ConfigurationManager
            .ConnectionStrings["dbcs"].ConnectionString;


        
        public DataTable GetAllTrainers(string search, string sortOrder)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                using (SqlCommand cmd = new SqlCommand("sp_GetAllTrainers", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Search", search);
                    cmd.Parameters.AddWithValue("@SortOrder", sortOrder);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    return dt;
                }
            }
        }


        // INSERT TRAINER
        public void InsertTrainer(Trainers t)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                using (SqlCommand cmd = new SqlCommand("sp_InsertTrainer", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@FirstName", t.FirstName);
                    cmd.Parameters.AddWithValue("@LastName", t.LastName);
                    cmd.Parameters.AddWithValue("@Role", t.Role);
                    cmd.Parameters.AddWithValue("@Email", t.Email);
                    cmd.Parameters.AddWithValue("@Description",
                        (object)t.Description ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Status", t.Status);
                    cmd.Parameters.AddWithValue("@Phone", t.Phone);
                    cmd.Parameters.AddWithValue("@ProfilePicture",
                        (object)t.ProfilePicture ?? DBNull.Value);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }


     
        public DataTable GetTrainerById(int id)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                using (SqlCommand cmd = new SqlCommand("sp_GetTrainerById", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@TrainerId", id);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    return dt;
                }
            }
        }

       public void UpdateTrainer(Trainers t)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                using (SqlCommand cmd = new SqlCommand("sp_UpdateTrainer", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@TrainerId", t.TrainerId);
                    cmd.Parameters.AddWithValue("@FirstName", t.FirstName);
                    cmd.Parameters.AddWithValue("@LastName", t.LastName);
                    cmd.Parameters.AddWithValue("@Role", t.Role);
                    cmd.Parameters.AddWithValue("@Email", t.Email);
                    cmd.Parameters.AddWithValue("@Description",
                        (object)t.Description ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Status", t.Status);
                    cmd.Parameters.AddWithValue("@Phone", t.Phone);
                    cmd.Parameters.AddWithValue("@ProfilePicture",
                        (object)t.ProfilePicture ?? DBNull.Value);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }


        // DELETE TRAINER
        public void DeleteTrainer(int id)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                using (SqlCommand cmd = new SqlCommand("sp_DeleteTrainer", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@TrainerId", id);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}