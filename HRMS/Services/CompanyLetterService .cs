using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using HRMS.Interface;
using HRMS.Models;

namespace HRMS.Services
{
    public class CompanyLetterService : ICompanyLetterService
    {
        private readonly string cs = ConfigurationManager
            .ConnectionStrings["DBconn"]
            .ConnectionString;

        public List<CompanyLetterModel> GetLettersByEmail(string email, string search)
        {
            search = search ?? "";
            List<CompanyLetterModel> list = new List<CompanyLetterModel>();

            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("dbo.sp_GetCompanyLettersByEmail", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 256).Value = email;
                cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 200).Value = search;

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                        list.Add(Map(dr));
                }
            }

            return list;
        }

        public CompanyLetterModel GetLetterByIdAndEmail(int documentId, string email)
        {
            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("dbo.sp_GetCompanyLetterByIdAndEmail", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@DocumentId", SqlDbType.Int).Value = documentId;
                cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 256).Value = email;

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                        return Map(dr);
                }
            }

            return null;
        }

        private CompanyLetterModel Map(SqlDataReader dr)
        {
            return new CompanyLetterModel
            {
                Id = Convert.ToInt32(dr["id"]),
                FileName = dr["FileName"] == DBNull.Value ? "" : Convert.ToString(dr["FileName"]),
                FilePath = dr["FilePath"] == DBNull.Value ? "" : Convert.ToString(dr["FilePath"]),
                UserId = Convert.ToInt32(dr["UserId"])
            };
        }
    }
}