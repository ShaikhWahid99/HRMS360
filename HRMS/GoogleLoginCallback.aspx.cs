
using Microsoft.Owin;
using Microsoft.Owin.Security;
using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Security.Claims;
using System.Web;

namespace HRMS
{
    public partial class GoogleLoginCallback : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Check Google authentication
            if (!Request.IsAuthenticated)
            {
                Response.Redirect("~/Controller/AuthController.aspx");
                return;
            }

            ClaimsPrincipal user = Context.User as ClaimsPrincipal;

            string email = user?.FindFirst(ClaimTypes.Email)?.Value;

            if (string.IsNullOrEmpty(email))
            {
                DenyAccess();
                return;
            }

            string connStr =
                ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = @"
                    SELECT
                        u.UserId,
                        u.Email,
                        u.Status AS UserStatus,
                        r.RoleName,
                        r.Status AS RoleStatus
                    FROM dbo.[User] u
                    INNER JOIN dbo.Role r
                        ON u.RoleId = r.RoleId
                    WHERE u.Email = @Email";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Email", email);

                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            DenyAccess();
                            return;
                        }

                        string userStatus =
                            reader["UserStatus"].ToString();

                        string roleStatus =
                            reader["RoleStatus"].ToString();

                        string roleName =
                            reader["RoleName"].ToString();

                        // Check account status
                        if (!userStatus.Equals(
                            "Active",
                            StringComparison.OrdinalIgnoreCase))
                        {
                            DenyAccess();
                            return;
                        }

                        // Check role status
                        if (!roleStatus.Equals(
                            "Active",
                            StringComparison.OrdinalIgnoreCase))
                        {
                            DenyAccess();
                            return;
                        }

                        // Redirect according to role
                        if (roleName.Equals(
                            "Admin",
                            StringComparison.OrdinalIgnoreCase))
                        {
                            Response.Redirect("~/Controller/Admin/AdminDash.aspx");
                        }
                        else if (roleName.Equals(
                            "Manager",
                            StringComparison.OrdinalIgnoreCase))
                        {
                            Response.Redirect("~/Controller/Manager/ManagerDash.aspx");
                        }
                        else if (roleName.Equals(
                            "Employee",
                            StringComparison.OrdinalIgnoreCase))
                        {
                            Response.Redirect("~/Controller/Employee/EmployeeDash.aspx");
                        }
                        else
                        {
                            DenyAccess();
                        }
                    }
                }
            }
        }

        private void DenyAccess()
        {
            Context.GetOwinContext()
                   .Authentication
                   .SignOut("ApplicationCookie");

            Response.Redirect("~/Controller/AuthController.aspx?error=unauthorized");
        }
    }
}
