using Microsoft.Owin;
using Microsoft.Owin.Security;
using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;
using System.Web;

namespace HRMS.Controller
{
    public partial class AuthController : System.Web.UI.Page
    {
        
         SqlConnection con;
         protected void Page_Load(object sender, EventArgs e)
         {

             string connStr = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
             con = new SqlConnection(connStr);
             con.Open();
         }
        /*

         protected void btnLogin_Click(object sender, EventArgs e)
         {
             string Email = txtEmail.Text;
             string Pass = txtPassword.Text;
             string q = $"exec sp_Login '{Email}','{Pass}'";
             SqlCommand cmd = new SqlCommand(q, con);
             SqlDataReader r = cmd.ExecuteReader();
             if (r.HasRows)
             {
                 while (r.Read())
                 {
                     if (r["Email"].Equals(Email) && r["PasswordHash"].Equals(Pass) &&
                         r["RoleName"].Equals("Admin") && r["Status"].Equals("Active"))
                     {
                         Response.Redirect("Admin/AdminDash.aspx");
                     }
                     else if (r["Email"].Equals(Email) && r["PasswordHash"].Equals(Pass) &&
                         r["RoleName"].Equals("Employee") && r["Status"].Equals("Active"))
                     {
                         Response.Redirect("Employee/EmployeeDash.aspx");
                     }
                     else if (r["Email"].Equals(Email) && r["PasswordHash"].Equals(Pass) &&
                       r["RoleName"].Equals("Manager") && r["Status"].Equals("Active"))
                     {
                         Response.Redirect("Manager/ManagerDash.aspx");
                     }


                 }
             }
             else
             {
                 Response.Write("<script>alert('Invalid details')</script>");
             }
         }
         */

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string Email = txtEmail.Text;
            string Pass = txtPassword.Text;

            string q = $"exec sp_Login '{Email}','{Pass}'";
            SqlCommand cmd = new SqlCommand(q, con);
            SqlDataReader r = cmd.ExecuteReader();

            if (r.HasRows)
            {
                while (r.Read())
                {
                    if (r["Email"].Equals(Email) && r["PasswordHash"].Equals(Pass) &&
                        r["Status"].Equals("Active"))
                    {
                        string role = r["RoleName"].ToString();

                        // Close reader before executing another query
                        r.Close();

                        // Get UserId from User table
                        string userQuery = "SELECT UserId FROM [User] WHERE Email = @Email";

                        SqlCommand userCmd = new SqlCommand(userQuery, con);
                        userCmd.Parameters.AddWithValue("@Email", Email);

                        object userId = userCmd.ExecuteScalar();

                        if (userId != null && userId != DBNull.Value)
                        {
                            // Store Session
                            Session["UserId"] = userId.ToString();
                            Session["myEmail"] = Email;
                            Session["RoleName"] = role;

                            if (role == "Admin")
                            {
                                Response.Redirect("Admin/AdminDash.aspx");
                            }
                            else if (role == "Employee")
                            {
                                Response.Redirect("Employee/EmployeeDash.aspx");
                            }
                            else if (role == "Manager")
                            {
                                Response.Redirect("Manager/ManagerDash.aspx");
                            }
                        }
                        else
                        {
                            Response.Write("<script>alert('UserId not found')</script>");
                        }

                        userCmd.Dispose();
                        return;
                    }
                }

                r.Close();
                Response.Write("<script>alert('Invalid details')</script>");
            }
            else
            {
                Response.Write("<script>alert('Invalid details')</script>");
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