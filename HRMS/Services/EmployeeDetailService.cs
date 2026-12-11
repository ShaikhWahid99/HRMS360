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

            string sql = "SELECT BankDetailId, BankName, AccountNumber, IFSCCode, BranchName, UserId " +
                         "FROM EmployeeBankDetails WHERE UserId = " + userId + " ORDER BY BankDetailId DESC";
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

            string sql = "INSERT INTO EmployeeBankDetails (BankName, AccountNumber, IFSCCode, BranchName, UserId) VALUES ('" +
                         bank.BankName.Replace("'", "''") + "', '" +
                         bank.AccountNumber.Replace("'", "''") + "', '" +
                         bank.IFSCCode.Replace("'", "''") + "', '" +
                         bank.BranchName.Replace("'", "''") + "', " +
                         bank.UserId + ")";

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

            string sql = "UPDATE EmployeeBankDetails SET " +
                         "BankName = '" + bank.BankName.Replace("'", "''") + "', " +
                         "AccountNumber = '" + bank.AccountNumber.Replace("'", "''") + "', " +
                         "IFSCCode = '" + bank.IFSCCode.Replace("'", "''") + "', " +
                         "BranchName = '" + bank.BranchName.Replace("'", "''") + "' " +
                         "WHERE BankDetailId = " + bank.BankDetailId + " AND UserId = " + bank.UserId;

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

            string sql = "SELECT FamilyDetailId, Name, Relation, DateOfBirth, phone, UserId " +
                         "FROM EmployeeFamilyDetails WHERE UserId = " + userId + " ORDER BY FamilyDetailId DESC";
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

            string sql = "INSERT INTO EmployeeFamilyDetails (Name, Relation, DateOfBirth, phone, UserId) VALUES ('" +
                         family.Name.Replace("'", "''") + "', '" +
                         family.Relation.Replace("'", "''") + "', '" +
                         family.DateOfBirth.ToString("yyyy-MM-dd") + "', '" +
                         family.phone.Replace("'", "''") + "', " +
                         family.UserId + ")";

            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.ExecuteNonQuery();

            con.Close();
        }


        public void UpdateFamily(FamilyDetail family)
        {
            string connStr = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            string sql = "UPDATE EmployeeFamilyDetails SET " +
                         "Name = '" + family.Name.Replace("'", "''") + "', " +
                         "Relation = '" + family.Relation.Replace("'", "''") + "', " +
                         "DateOfBirth = '" + family.DateOfBirth.ToString("yyyy-MM-dd") + "', " +
                         "phone = '" + family.phone.Replace("'", "''") + "' " +
                         "WHERE FamilyDetailId = " + family.FamilyDetailId + " AND UserId = " + family.UserId;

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

            string sql = "SELECT EducationDetailsId, EducationType, UniversityName, UserId, startdate, enddate " +
                         "FROM EducationDetails WHERE UserId = " + userId + " ORDER BY EducationDetailsId DESC";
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

            string sql = "INSERT INTO EducationDetails (EducationType, UniversityName, UserId, startdate, enddate) VALUES ('" +
                         education.EducationType.Replace("'", "''") + "', '" +
                         education.UniversityName.Replace("'", "''") + "', " +
                         education.UserId + ", " +
                         startValue + ", " +
                         endValue + ")";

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

            string sql = "UPDATE EducationDetails SET " +
                         "EducationType = '" + education.EducationType.Replace("'", "''") + "', " +
                         "UniversityName = '" + education.UniversityName.Replace("'", "''") + "', " +
                         "startdate = " + startValue + ", " +
                         "enddate = " + endValue + " " +
                         "WHERE EducationDetailsId = " + education.EducationDetailsId + " AND UserId = " + education.UserId;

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

            string sql = "SELECT ExperienceId, DesignationName, FromDate, ToDate, UserId, CompanyName " +
                         "FROM Experience WHERE UserId = " + userId + " ORDER BY ExperienceId DESC";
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

            string sql = "INSERT INTO Experience (DesignationName, FromDate, ToDate, UserId, CompanyName) VALUES ('" +
                         experience.DesignationName.Replace("'", "''") + "', '" +
                         experience.FromDate.ToString("yyyy-MM-dd") + "', '" +
                         experience.ToDate.ToString("yyyy-MM-dd") + "', " +
                         experience.UserId + ", '" +
                         experience.CompanyName.Replace("'", "''") + "')";

            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.ExecuteNonQuery();

            con.Close();
        }

        public void UpdateExperience(ExperienceDetail experience)
        {
            string connStr = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            string sql = "UPDATE Experience SET " +
                         "DesignationName = '" + experience.DesignationName.Replace("'", "''") + "', " +
                         "CompanyName = '" + experience.CompanyName.Replace("'", "''") + "', " +
                         "FromDate = '" + experience.FromDate.ToString("yyyy-MM-dd") + "', " +
                         "ToDate = '" + experience.ToDate.ToString("yyyy-MM-dd") + "' " +
                         "WHERE ExperienceId = " + experience.ExperienceId + " AND UserId = " + experience.UserId;

            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.ExecuteNonQuery();

            con.Close();
        }
    }
}