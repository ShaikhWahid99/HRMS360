
using HRMS.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using HRMS.Interface;

namespace HRMS.Services
{
    public class ATrainerService: IATrainerService
    {
        private readonly string cs =
            ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;


        // GET TRAINER LIST

        public List<Trainer> GetTrainers(string search, string sort)
        {
            List<Trainer> list = new List<Trainer>();

            using (SqlConnection conn = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("sp_GetTrainers", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Search", SqlDbType.VarChar, 100).Value =
                    search ?? "";

                cmd.Parameters.Add("@Sort", SqlDbType.VarChar, 30).Value =
                    sort ?? "recentlyAdded";

                conn.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        Trainer t = new Trainer
                        {
                            TrainerId = Convert.ToInt32(dr["TrainerId"]),
                            FirstName = Convert.ToString(dr["FirstName"]),
                            LastName = Convert.ToString(dr["LastName"]),
                            Role = Convert.ToString(dr["Role"]),
                            Email = Convert.ToString(dr["Email"]),
                            Description = Convert.ToString(dr["Description"]),
                            Status = Convert.ToString(dr["Status"]),
                            Phone = Convert.ToString(dr["Phone"]),
                            ProfilePicture = Convert.ToString(dr["ProfilePicture"])
                        };

                        list.Add(t);
                    }
                }
            }

            return list;
        }


        // GET TRAINER BY ID

        public Trainer GetTrainerById(int id)
        {
            Trainer t = null;

            using (SqlConnection conn = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("sp_GetTrainerById", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@TrainerId", SqlDbType.Int).Value = id;

                conn.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        t = new Trainer
                        {
                            TrainerId = Convert.ToInt32(dr["TrainerId"]),
                            FirstName = Convert.ToString(dr["FirstName"]),
                            LastName = Convert.ToString(dr["LastName"]),
                            Role = Convert.ToString(dr["Role"]),
                            Email = Convert.ToString(dr["Email"]),
                            Description = Convert.ToString(dr["Description"]),
                            Status = Convert.ToString(dr["Status"]),
                            Phone = Convert.ToString(dr["Phone"]),
                            ProfilePicture = Convert.ToString(dr["ProfilePicture"])
                        };
                    }
                }
            }

            return t;
        }


        // INSERT TRAINER

        public int InsertTrainer(Trainer t)
        {
            using (SqlConnection conn = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("sp_InsertTrainer", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                AddTrainerParameters(cmd, t);

                conn.Open();

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }


        // UPDATE TRAINER

        public int UpdateTrainer(Trainer t)
        {
            using (SqlConnection conn = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("sp_UpdateTrainer", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@TrainerId", SqlDbType.Int).Value =
                    t.TrainerId;

                AddTrainerParameters(cmd, t);

                conn.Open();

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }


        // COMMON PARAMETERS

        private void AddTrainerParameters(SqlCommand cmd, Trainer t)
        {
            cmd.Parameters.Add("@FirstName", SqlDbType.VarChar, 100).Value =
                t.FirstName ?? "";

            cmd.Parameters.Add("@LastName", SqlDbType.VarChar, 100).Value =
                t.LastName ?? "";

            cmd.Parameters.Add("@Role", SqlDbType.VarChar, 50).Value =
                t.Role ?? "";

            cmd.Parameters.Add("@Email", SqlDbType.VarChar, 150).Value =
                t.Email ?? "";

            cmd.Parameters.Add("@Description", SqlDbType.VarChar, 500).Value =
                t.Description ?? "";

            cmd.Parameters.Add("@Status", SqlDbType.VarChar, 20).Value =
                t.Status ?? "";

            cmd.Parameters.Add("@Phone", SqlDbType.VarChar, 20).Value =
                t.Phone ?? "";

            cmd.Parameters.Add("@ProfilePicture", SqlDbType.VarChar, 255).Value =
                t.ProfilePicture ?? "";
        }


        // DELETE TRAINER

        public int DeleteTrainer(int id)
        {
            using (SqlConnection conn = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("sp_DeleteTrainer", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@TrainerId", SqlDbType.Int).Value = id;

                conn.Open();

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }
    }
}
