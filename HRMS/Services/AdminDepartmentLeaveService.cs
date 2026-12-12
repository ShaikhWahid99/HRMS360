using HRMS.Interface;
using HRMS.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace HRMS.Services
{
    public class AdminDepartmentLeaveService : IAdminDepartmentLeaveService
    {
        string cs = ConfigurationManager
            .ConnectionStrings["DBConn"].ConnectionString;

        // 1. Get All Department Leave Allocations
        public List<AdminDepartmentLeaveModel> GetAllDepartmentLeaveDetails()
        {
            List<AdminDepartmentLeaveModel> list = new List<AdminDepartmentLeaveModel>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_Leave_GetAllDepartmentLeaveDetails", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        AdminDepartmentLeaveModel obj = new AdminDepartmentLeaveModel();
                        obj.DepartmentLeavesId = Convert.ToInt32(dr["DepartmentLeavesId"]);
                        obj.DepartmentId = Convert.ToInt32(dr["DepartmentId"]);
                        obj.DepartmentName = dr["DepartmentName"].ToString();
                        obj.LeaveTypeId = Convert.ToInt32(dr["LeaveTypeId"]);
                        obj.LeaveType = dr["LeaveType"].ToString();
                        obj.LeavesCount = Convert.ToInt32(dr["LeavesCount"]);
                        obj.Status = dr["Status"] == DBNull.Value
                            ? "Active"
                            : dr["Status"].ToString();

                        list.Add(obj);
                    }
                }
            }

            return list;
        }

        // 2. Delete Department Leave Allocation
        public string DeleteDepartmentLeave(int departmentLeavesId)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_Leave_DeleteDepartmentLeave", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@DepartmentLeavesId", departmentLeavesId);

                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        return dr["Message"].ToString();
                    }
                }
            }

            return "Department Leave Deleted Successfully";
        }
    }
}