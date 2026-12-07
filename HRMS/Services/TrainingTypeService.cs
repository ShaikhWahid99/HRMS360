
using HRMS.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace HRMS.Services
{
    public class TrainingTypeService
    {
        string cs = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;

        // GET ALL TRAINING TYPES
        public List<TrainingType> GetTrainingTypes()
        {
            List<TrainingType> list = new List<TrainingType>();

            string q = "EXEC sp_GetTrainingTypes";

            SqlCommand cmd = new SqlCommand(q, conn);

            conn.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                TrainingType t = new TrainingType();

                t.TrainingTypeId = Convert.ToInt32(dr["TrainingTypeId"]);
                t.TrainingTypeName = dr["TrainingTypeName"].ToString();
                t.Description = dr["Description"].ToString();
                t.Status = dr["Status"].ToString();

                list.Add(t);
            }

            dr.Close();
            conn.Close();

            return list;
        }


        // GET TRAINING TYPE BY ID
        public TrainingType GetTrainingTypeById(int id)
        {
            TrainingType t = null;

            string q = "EXEC sp_GetTrainingTypeById " + id;

            SqlCommand cmd = new SqlCommand(q, conn);

            conn.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                t = new TrainingType();

                t.TrainingTypeId = Convert.ToInt32(dr["TrainingTypeId"]);
                t.TrainingTypeName = dr["TrainingTypeName"].ToString();
                t.Description = dr["Description"].ToString();
                t.Status = dr["Status"].ToString();
            }

            dr.Close();
            conn.Close();

            return t;
        }


        // INSERT TRAINING TYPE
        public string InsertTrainingType(TrainingType t)
        {
            string q = "EXEC sp_InsertTrainingType '" +
                t.TrainingTypeName + "','" +
                t.Description + "','" +
                t.Status + "'";

            SqlCommand cmd = new SqlCommand(q, conn);

            conn.Open();

            int i = cmd.ExecuteNonQuery();

            conn.Close();

            if (i > 0)
            {
                return "1";
            }
            else
            {
                return "0";
            }
        }


        // UPDATE TRAINING TYPE
        public string UpdateTrainingType(TrainingType t)
        {
            string q = "EXEC sp_UpdateTrainingType " +
                t.TrainingTypeId + ",'" +
                t.TrainingTypeName + "','" +
                t.Description + "','" +
                t.Status + "'";

            SqlCommand cmd = new SqlCommand(q, conn);

            conn.Open();

            int i = cmd.ExecuteNonQuery();

            conn.Close();

            if (i > 0)
            {
                return "1";
            }
            else
            {
                return "0";
            }
        }


        // DELETE TRAINING TYPE
        public string DeleteTrainingType(int id)
        {
            string q = "EXEC sp_DeleteTrainingType " + id;

            SqlCommand cmd = new SqlCommand(q, conn);

            conn.Open();

            int i = cmd.ExecuteNonQuery();

            conn.Close();

            if (i > 0)
            {
                return "1";
            }
            else
            {
                return "0";
            }
        }
    }
}
