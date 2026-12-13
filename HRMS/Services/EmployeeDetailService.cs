using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using HRMS.Interface;
using HRMS.Models;

namespace HRMS.Services
{
    public class EmployeeDetailService : IEmployeeDetailService
    {
        // ---------- BANK ----------

        // All bank rows of one employee, newest first
        public List<BankDetail> GetBankList(int userId)
        {
            List<BankDetail> list = new List<BankDetail>();

            string connStr = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            string sql = "exec sp_GetBankList " + userId;
            SqlCommand cmd = new SqlCommand(sql, con);
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                BankDetail b = new BankDetail();
                b.BankDetailId = Convert.ToInt32(reader["BankDetailId"]);
                b.BankName = reader["BankName"].ToString();
                b.AccountNumber = reader["AccountNumber"].ToString();
                b.IFSCCode = reader["IFSCCode"].ToString();
                b.BranchName = reader["BranchName"].ToString();
                b.UserId = Convert.ToInt32(reader["UserId"]);
                list.Add(b);
            }

            reader.Close();
            con.Close();
            return list;
        }

        public void AddBank(BankDetail bank)
        {
            string connStr = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            string sql = "exec sp_AddBank '" +
                         bank.BankName.Replace("'", "''") + "','" +
                         bank.AccountNumber.Replace("'", "''") + "','" +
                         bank.IFSCCode.Replace("'", "''") + "','" +
                         bank.BranchName.Replace("'", "''") + "'," +
                         bank.UserId;

            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.ExecuteNonQuery();

            con.Close();
        }

        // Only updates the row if it belongs to this user
        public void UpdateBank(BankDetail bank)
        {
            string connStr = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            string sql = "exec sp_UpdateBank " +
                         bank.BankDetailId + "," +
                         bank.UserId + ",'" +
                         bank.BankName.Replace("'", "''") + "','" +
                         bank.AccountNumber.Replace("'", "''") + "','" +
                         bank.IFSCCode.Replace("'", "''") + "','" +
                         bank.BranchName.Replace("'", "''") + "'";

            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.ExecuteNonQuery();

            con.Close();
        }

        // ---------- FAMILY ----------

        public List<FamilyDetail> GetFamily(int userId)
        {
            List<FamilyDetail> list = new List<FamilyDetail>();

            string connStr = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            string sql = "exec sp_GetFamily " + userId;
            SqlCommand cmd = new SqlCommand(sql, con);
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                FamilyDetail f = new FamilyDetail();
                f.FamilyDetailId = Convert.ToInt32(reader["FamilyDetailId"]);
                f.Name = reader["Name"].ToString();
                f.Relation = reader["Relation"].ToString();
                f.DateOfBirth = Convert.ToDateTime(reader["DateOfBirth"]);
                f.phone = reader["phone"].ToString();
                f.UserId = Convert.ToInt32(reader["UserId"]);
                list.Add(f);
            }

            reader.Close();
            con.Close();
            return list;
        }

        public void AddFamily(FamilyDetail family)
        {
            string connStr = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            string sql = "exec sp_AddFamily '" +
                         family.Name.Replace("'", "''") + "','" +
                         family.Relation.Replace("'", "''") + "','" +
                         family.DateOfBirth.ToString("yyyy-MM-dd") + "','" +
                         family.phone.Replace("'", "''") + "'," +
                         family.UserId;

            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.ExecuteNonQuery();

            con.Close();
        }


        public void UpdateFamily(FamilyDetail family)
        {
            string connStr = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            string sql = "exec sp_UpdateFamily " +
                         family.FamilyDetailId + "," +
                         family.UserId + ",'" +
                         family.Name.Replace("'", "''") + "','" +
                         family.Relation.Replace("'", "''") + "','" +
                         family.DateOfBirth.ToString("yyyy-MM-dd") + "','" +
                         family.phone.Replace("'", "''") + "'";

            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.ExecuteNonQuery();

            con.Close();
        }

        // ---------- EDUCATION ----------

        public List<EducationDetail> GetEducation(int userId)
        {
            List<EducationDetail> list = new List<EducationDetail>();

            string connStr = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            string sql = "exec sp_GetEducation " + userId;
            SqlCommand cmd = new SqlCommand(sql, con);
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                EducationDetail ed = new EducationDetail();
                ed.EducationDetailsId = Convert.ToInt32(reader["EducationDetailsId"]);
                ed.EducationType = reader["EducationType"].ToString();
                ed.UniversityName = reader["UniversityName"].ToString();
                ed.UserId = Convert.ToInt32(reader["UserId"]);

                // nullable dates
                if (reader["startdate"] != DBNull.Value)
                    ed.startdate = Convert.ToDateTime(reader["startdate"]);
                if (reader["enddate"] != DBNull.Value)
                    ed.enddate = Convert.ToDateTime(reader["enddate"]);

                list.Add(ed);
            }

            reader.Close();
            con.Close();
            return list;
        }

        public void AddEducation(EducationDetail education)
        {
            string connStr = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            // nullable dates: write NULL when empty
            string startValue = "NULL";
            if (education.startdate.HasValue)
                startValue = "'" + education.startdate.Value.ToString("yyyy-MM-dd") + "'";

            string endValue = "NULL";
            if (education.enddate.HasValue)
                endValue = "'" + education.enddate.Value.ToString("yyyy-MM-dd") + "'";

            string sql = "exec sp_AddEducation '" +
                         education.EducationType.Replace("'", "''") + "','" +
                         education.UniversityName.Replace("'", "''") + "'," +
                         education.UserId + "," +
                         startValue + "," +
                         endValue;

            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.ExecuteNonQuery();

            con.Close();
        }


        public void UpdateEducation(EducationDetail education)
        {
            string connStr = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            // nullable dates: write NULL when empty
            string startValue = "NULL";
            if (education.startdate.HasValue)
                startValue = "'" + education.startdate.Value.ToString("yyyy-MM-dd") + "'";

            string endValue = "NULL";
            if (education.enddate.HasValue)
                endValue = "'" + education.enddate.Value.ToString("yyyy-MM-dd") + "'";

            string sql = "exec sp_UpdateEducation " +
                         education.EducationDetailsId + "," +
                         education.UserId + ",'" +
                         education.EducationType.Replace("'", "''") + "','" +
                         education.UniversityName.Replace("'", "''") + "'," +
                         startValue + "," +
                         endValue;

            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.ExecuteNonQuery();

            con.Close();
        }

        // ---------- EXPERIENCE ----------

        public List<ExperienceDetail> GetExperience(int userId)
        {
            List<ExperienceDetail> list = new List<ExperienceDetail>();

            string connStr = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            string sql = "exec sp_GetExperience " + userId;
            SqlCommand cmd = new SqlCommand(sql, con);
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                ExperienceDetail ex = new ExperienceDetail();
                ex.ExperienceId = Convert.ToInt32(reader["ExperienceId"]);
                ex.DesignationName = reader["DesignationName"].ToString();
                ex.FromDate = Convert.ToDateTime(reader["FromDate"]);
                ex.ToDate = Convert.ToDateTime(reader["ToDate"]);
                ex.UserId = Convert.ToInt32(reader["UserId"]);

                // CompanyName can be NULL
                if (reader["CompanyName"] != DBNull.Value)
                    ex.CompanyName = reader["CompanyName"].ToString();

                list.Add(ex);
            }

            reader.Close();
            con.Close();
            return list;
        }

        public void AddExperience(ExperienceDetail experience)
        {
            string connStr = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            string sql = "exec sp_AddExperience '" +
                         experience.DesignationName.Replace("'", "''") + "','" +
                         experience.FromDate.ToString("yyyy-MM-dd") + "','" +
                         experience.ToDate.ToString("yyyy-MM-dd") + "'," +
                         experience.UserId + ",'" +
                         experience.CompanyName.Replace("'", "''") + "'";

            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.ExecuteNonQuery();

            con.Close();
        }

        public void UpdateExperience(ExperienceDetail experience)
        {
            string connStr = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            string sql = "exec sp_UpdateExperience " +
                         experience.ExperienceId + "," +
                         experience.UserId + ",'" +
                         experience.DesignationName.Replace("'", "''") + "','" +
                         experience.CompanyName.Replace("'", "''") + "','" +
                         experience.FromDate.ToString("yyyy-MM-dd") + "','" +
                         experience.ToDate.ToString("yyyy-MM-dd") + "'";

            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.ExecuteNonQuery();

            con.Close();
        }
    }
}