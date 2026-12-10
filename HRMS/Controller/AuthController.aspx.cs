
using Microsoft.Owin;
using Microsoft.Owin.Security;
using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web;

namespace HRMS.Controller
{
    public partial class AuthController : System.Web.UI.Page
    {
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;

            string connStr = ConfigurationManager
                .ConnectionStrings["DBConn"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();

                // Validate login credentials
                string query = "EXEC sp_Login @p1, @p2";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@p1", email);
                    cmd.Parameters.AddWithValue("@p2", password);

                    string role = "";

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read() &&
                            reader["Status"].ToString() == "Active")
                        {
                            role = reader["RoleName"].ToString();
                        }
                    }

                    if (string.IsNullOrEmpty(role))
                    {
                        Response.Write(
                            "<script>alert('Invalid details')</script>");
                        return;
                    }

                    // Retrieve UserId
                    string userQuery =
                        "SELECT UserId FROM [User] WHERE Email = @Email";

                    object userId;

                    using (SqlCommand userCmd =
                        new SqlCommand(userQuery, con))
                    {
                        userCmd.Parameters.AddWithValue("@Email", email);
                        userId = userCmd.ExecuteScalar();
                    }

                    if (userId == null || userId == DBNull.Value)
                    {
                        Response.Write(
                            "<script>alert('UserId not found')</script>");
                        return;
                    }

                    // Store session details
                    Session["UserId"] = userId.ToString();
                    Session["UserName"] = email;
                    Session["myEmail"] = email;
                    Session["RoleName"] = role;

                    // Role-based redirection
                    if (role == "Admin")
                    {
                        Response.Redirect("Admin/AdminDash.aspx", false);
                    }
                    else if (role == "Employee")
                    {
                        Response.Redirect("Employee/EmployeeDash.aspx", false);
                    }
                    else if (role == "Manager")
                    {
                        Response.Redirect("Manager/ManagerDash.aspx", false);
                    }
                    else
                    {
                        Response.Write(
                            "<script>alert('Invalid role')</script>");
                        return;
                    }

                    Context.ApplicationInstance.CompleteRequest();
                }
            }
        }

        protected void btnGoogleLogin_Click(object sender, EventArgs e)
        {
            var properties = new AuthenticationProperties
            {
                RedirectUri = ResolveUrl("~/GoogleLoginCallback.aspx")
            };

            Context.GetOwinContext()
                   .Authentication
                   .Challenge(properties, "Google");

            Response.StatusCode = 401;

            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
