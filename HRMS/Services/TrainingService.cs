
using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using HRMS.Models;
using HRMS.Interface;


namespace HRMS.Services
{
    public class TrainingService : ITrainingService
    {
        SqlConnection con = new SqlConnection(
             ConfigurationManager.ConnectionStrings["DBconn"].ConnectionString
         );


        // Get all training
        public DataTable GetAllTraining()
        {
           
            using (SqlCommand cmd = new SqlCommand("sp_GetAllTraining", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                da.Fill(dt);

                return dt;
            }
        }

        // Get trainer dropdown
        public DataTable GetTrainer()
        {
            
            using (SqlCommand cmd = new SqlCommand("sp_GetTrainerDropdown", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                da.Fill(dt);

                return dt;
            }
        }

        // Get training type dropdown
        public DataTable GetTrainingType()
        {

            using (SqlCommand cmd = new SqlCommand("sp_GetTrainingTypeDropdown", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                da.Fill(dt);

                return dt;
            }
        }

        // Get employee dropdown
        public DataTable GetEmployee()
        {
           
            using (SqlCommand cmd = new SqlCommand("sp_GetEmployeeDropdown", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                da.Fill(dt);

                return dt;
            }
        }

        // Insert training
        public int InsertTraining(Training t)
        {
            
            using (SqlCommand cmd = new SqlCommand("sp_InsertTraining", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@TrainerId", SqlDbType.Int).Value = t.TrainerId;
                cmd.Parameters.Add("@TrainingTypeId", SqlDbType.Int).Value = t.TrainingTypeId;
                cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = t.UserId;

                cmd.Parameters.Add("@TrainingCost", SqlDbType.Decimal).Value = t.TrainingCost;
                cmd.Parameters["@TrainingCost"].Precision = 18;
                cmd.Parameters["@TrainingCost"].Scale = 2;

                cmd.Parameters.Add("@Description", SqlDbType.NVarChar, -1).Value = t.Description;
                cmd.Parameters.Add("@Status", SqlDbType.NVarChar, -1).Value = t.Status;

                cmd.Parameters.Add("@StartDate", SqlDbType.DateTime2).Value = t.StartDate;
                cmd.Parameters.Add("@EndDate", SqlDbType.DateTime2).Value = t.EndDate;

                cmd.Parameters.Add("@CreatedBy", SqlDbType.NVarChar, 255).Value = t.CreatedBy;

                con.Open();

                return cmd.ExecuteNonQuery();
            }
        }

        // Get training by ID
        public DataTable GetTrainingById(int id)
        {
           
            using (SqlCommand cmd = new SqlCommand("sp_GetTrainingById", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@TrainingId", SqlDbType.Int).Value = id;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                da.Fill(dt);

                return dt;
            }
        }

        // Update training
        public int UpdateTraining(Training t)
        {
            
            using (SqlCommand cmd = new SqlCommand("sp_UpdateTraining", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@TrainingId", SqlDbType.Int).Value = t.TrainingId;
                cmd.Parameters.Add("@TrainerId", SqlDbType.Int).Value = t.TrainerId;
                cmd.Parameters.Add("@TrainingTypeId", SqlDbType.Int).Value = t.TrainingTypeId;
                cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = t.UserId;

                cmd.Parameters.Add("@TrainingCost", SqlDbType.Decimal).Value = t.TrainingCost;
                cmd.Parameters["@TrainingCost"].Precision = 18;
                cmd.Parameters["@TrainingCost"].Scale = 2;

                cmd.Parameters.Add("@Description", SqlDbType.NVarChar, -1).Value = t.Description;
                cmd.Parameters.Add("@Status", SqlDbType.NVarChar, -1).Value = t.Status;

                cmd.Parameters.Add("@StartDate", SqlDbType.DateTime2).Value = t.StartDate;
                cmd.Parameters.Add("@EndDate", SqlDbType.DateTime2).Value = t.EndDate;

                cmd.Parameters.Add("@ModifiedBy", SqlDbType.NVarChar, 255).Value = t.ModifiedBy;

                con.Open();

                return cmd.ExecuteNonQuery();
            }
        }

        // Delete training
        public int DeleteTraining(int id)
        {
           
            using (SqlCommand cmd = new SqlCommand("sp_DeleteTraining", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@TrainingId", SqlDbType.Int).Value = id;

                con.Open();

                return cmd.ExecuteNonQuery();
            }
        }
    }
}
