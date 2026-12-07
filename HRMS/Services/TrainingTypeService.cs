
using HRMS.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace HRMS.Services
{
    public class TrainingTypeService
    {
        private readonly string cs =
            ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;

        // GET ALL TRAINING TYPES
        public List<TrainingType> GetTrainingTypes()
        {
            List<TrainingType> list = new List<TrainingType>();

            using (SqlConnection conn = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("sp_GetTrainingTypes", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        TrainingType t = new TrainingType();

                        t.TrainingTypeId = Convert.ToInt32(dr["TrainingTypeId"]);
                        t.TrainingTypeName = dr["TrainingTypeName"].ToString();
                        t.Description = dr["Description"].ToString();
                        t.Status = dr["Status"].ToString();

                        list.Add(t);
                    }
                }
            }

            return list;
        }

        // GET TRAINING TYPE BY ID
        public TrainingType GetTrainingTypeById(int id)
        {
            TrainingType t = null;

            using (SqlConnection conn = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("sp_GetTrainingTypeById", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TrainingTypeId", id);

                conn.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        t = new TrainingType();

                        t.TrainingTypeId = Convert.ToInt32(dr["TrainingTypeId"]);
                        t.TrainingTypeName = dr["TrainingTypeName"].ToString();
                        t.Description = dr["Description"].ToString();
                        t.Status = dr["Status"].ToString();
                    }
                }
            }

            return t;
        }

        // INSERT TRAINING TYPE
        public int InsertTrainingType(TrainingType t)
        {
            using (SqlConnection conn = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("sp_InsertTrainingType", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@TrainingTypeName", t.TrainingTypeName);
                cmd.Parameters.AddWithValue("@Description", t.Description ?? "");
                cmd.Parameters.AddWithValue("@Status", t.Status);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        // UPDATE TRAINING TYPE
        public int UpdateTrainingType(TrainingType t)
        {
            using (SqlConnection conn = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("sp_UpdateTrainingType", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@TrainingTypeId", t.TrainingTypeId);
                cmd.Parameters.AddWithValue("@TrainingTypeName", t.TrainingTypeName);
                cmd.Parameters.AddWithValue("@Description", t.Description ?? "");
                cmd.Parameters.AddWithValue("@Status", t.Status);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        // DELETE TRAINING TYPE
        public int DeleteTrainingType(int id)
        {
            using (SqlConnection conn = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("sp_DeleteTrainingType", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TrainingTypeId", id);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}