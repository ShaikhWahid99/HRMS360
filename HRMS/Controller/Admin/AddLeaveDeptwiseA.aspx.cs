using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller.Admin
{
    public partial class AddLeaveDeptwiseA : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(
           ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString);

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindDepartments();
                BindLeaveTypes();
            }
        }

        // Load Departments
        void BindDepartments()
        {
            /*
            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT DeptId, DeptName FROM Dept WHERE Status = 1", con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            ddlDepartment.DataSource = dt;
            ddlDepartment.DataTextField = "DeptName";
            ddlDepartment.DataValueField = "DeptId";
            ddlDepartment.DataBind();
            */
        }

        // Load Leave Types
        void BindLeaveTypes()
        {
            /*
            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT LeaveTypeId, LeaveTypeName FROM LeaveType WHERE Status = 1", con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            ddlLeaveType.DataSource = dt;
            ddlLeaveType.DataTextField = "LeaveTypeName";
            ddlLeaveType.DataValueField = "LeaveTypeId";
            ddlLeaveType.DataBind();
            */
        }

        // Allocate Leave
        protected void btnAllocate_Click(object sender, EventArgs e)
        {
            /*
            int departmentId = Convert.ToInt32(ddlDepartment.SelectedValue);
            int leaveTypeId = Convert.ToInt32(ddlLeaveType.SelectedValue);
            int leavesCount = Convert.ToInt32(txtLeavesCount.Text);

            string query = @"INSERT INTO DepartmentLeave
                             (DepartmentId, LeaveTypeId, LeavesCount)
                             VALUES (@DepartmentId, @LeaveTypeId, @LeavesCount)";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@DepartmentId", departmentId);
            cmd.Parameters.AddWithValue("@LeaveTypeId", leaveTypeId);
            cmd.Parameters.AddWithValue("@LeavesCount", leavesCount);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            lblSuccess.Text = "Leave allocated successfully!";
            lblSuccess.Visible = true;

            txtLeavesCount.Text = "";
            ddlDepartment.SelectedIndex = 0;
            ddlLeaveType.SelectedIndex = 0;
            */
        }

    }
}