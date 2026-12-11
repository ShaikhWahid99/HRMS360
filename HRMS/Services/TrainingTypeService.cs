
using HRMS.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using HRMS.Interface;

namespace HRMS.Services
{
    public class TrainingTypeService: ITrainingTypeService
    {
        private readonly string cs =
            ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;


        // GET ALL, SEARCH AND SORT

        public List<TrainingType> GetTrainingTypes(string search, string sort)
        {
            List<TrainingType> list = new List<TrainingType>();

            using (SqlConnection conn = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("sp_GetTrainingTypes", conn))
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
                        TrainingType t = new TrainingType
                        {
                            TrainingTypeId = Convert.ToInt32(dr["TrainingTypeId"]),
                            TrainingTypeName = Convert.ToString(dr["TrainingTypeName"]),
                            Description = Convert.ToString(dr["Description"]),
                            Status = Convert.ToString(dr["Status"])
                        };

                        list.Add(t);
                    }
                }
            }

            return list;
        }


        // GET BY ID

        public TrainingType GetTrainingTypeById(int id)
        {
            TrainingType t = null;

            using (SqlConnection conn = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("sp_GetTrainingTypeById", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@TrainingTypeId", SqlDbType.Int).Value = id;

                conn.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        t = new TrainingType
                        {
                            TrainingTypeId = Convert.ToInt32(dr["TrainingTypeId"]),
                            TrainingTypeName = Convert.ToString(dr["TrainingTypeName"]),
                            Description = Convert.ToString(dr["Description"]),
                            Status = Convert.ToString(dr["Status"])
                        };
                    }
                }
            }

            return t;
        }


        // INSERT

        public int InsertTrainingType(TrainingType t)
        {
            using (SqlConnection conn = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("sp_InsertTrainingType", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@TrainingTypeName", SqlDbType.VarChar, 100).Value =
                    t.TrainingTypeName;

                cmd.Parameters.Add("@Description", SqlDbType.VarChar, 500).Value =
                    t.Description ?? "";

                cmd.Parameters.Add("@Status", SqlDbType.VarChar, 20).Value =
                    t.Status;

                conn.Open();

                return cmd.ExecuteNonQuery();
            }
        }


        // UPDATE

        public int UpdateTrainingType(TrainingType t)
        {
            using (SqlConnection conn = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("sp_UpdateTrainingType", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@TrainingTypeId", SqlDbType.Int).Value =
                    t.TrainingTypeId;

                cmd.Parameters.Add("@TrainingTypeName", SqlDbType.VarChar, 100).Value =
                    t.TrainingTypeName;

                cmd.Parameters.Add("@Description", SqlDbType.VarChar, 500).Value =
                    t.Description ?? "";

                cmd.Parameters.Add("@Status", SqlDbType.VarChar, 20).Value =
                    t.Status;

                conn.Open();

                return cmd.ExecuteNonQuery();
            }
        }


        // DELETE

        public int DeleteTrainingType(int id)
        {
            using (SqlConnection conn = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("sp_DeleteTrainingType", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@TrainingTypeId", SqlDbType.Int).Value = id;

                conn.Open();

                return cmd.ExecuteNonQuery();
            }
        }
    }
}
