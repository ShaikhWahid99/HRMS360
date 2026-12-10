using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller.Manager
{
    public partial class DepartmentLeaveDetailsM : System.Web.UI.Page
    {
        /*
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindDepartmentLeaves();
            }
        }

        private void BindDepartmentLeaves()
        {
            // Your database binding code
        }

        protected void gvDepartmentLeaves_RowCommand(
            object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DeleteLeave")
            {
                int leaveTypeId = Convert.ToInt32(e.CommandArgument);

                // Call your delete service method here

                BindDepartmentLeaves();
            }
        }
        */

        string conStr = ConfigurationManager
           .ConnectionStrings["DBConn"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindDepartmentLeaves();
            }
        }

        // 1. Display Department Leave Details
        private void BindDepartmentLeaves()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = @"
                    SELECT
                        dl.DepartmentLeavesId,
                        d.Name,
                        ml.LeaveType,
                        dl.LeavesCount,
                        dl.Status
                    FROM DepartmentLeaves dl
                    INNER JOIN Departments d
                        ON dl.DepartmentId = d.DepartmentId
                    INNER JOIN MasterLeaveTypes ml
                        ON dl.LeaveTypeId = ml.LeaveTypeId
                    ORDER BY d.Name";

                SqlDataAdapter da = new SqlDataAdapter(query, con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                gvDepartmentLeaves.DataSource = dt;
                gvDepartmentLeaves.DataBind();
            }
        }

        // 2. GridView Row Command
        protected void gvDepartmentLeaves_RowCommand(
            object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DeleteLeave")
            {
                int id = Convert.ToInt32(e.CommandArgument);

                DeleteDepartmentLeave(id);
            }
        }

        // 3. Delete Department Leave
        private void DeleteDepartmentLeave(int id)
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = @"
                    DELETE FROM DepartmentLeaves
                    WHERE DepartmentLeavesId = @Id";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Id", id);

                con.Open();

                int result = cmd.ExecuteNonQuery();

                if (result > 0)
                {
                    lblMessage.Text =
                        "Department leave deleted successfully.";

                    lblMessage.CssClass = "text-success";
                }
                else
                {
                    lblMessage.Text =
                        "Department leave record not found.";

                    lblMessage.CssClass = "text-danger";
                }

                BindDepartmentLeaves();
            }
        }
    }
}