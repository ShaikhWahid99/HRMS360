using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web;

using Microsoft.Owin;
using Microsoft.Owin.Security;

namespace HRMS.Controller
{
    public partial class AuthController : System.Web.UI.Page
    {
       
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string Email = txtEmail.Text.Replace("'", "''");
            string Pass = txtPassword.Text.Replace("'", "''");

            string connStr = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            string q = $"exec sp_Login '{Email}','{Pass}'";
            SqlCommand cmd = new SqlCommand(q, con);
            SqlDataReader r = cmd.ExecuteReader();

            string role = "";
            if (r.Read() && r["Status"].ToString() == "Active")
            {
                role = r["RoleName"].ToString();
                Session["UserName"] = r["Email"].ToString();
            }
            con.Close();

            if (role == "Admin")
                Response.Redirect("Admin/AdminDash.aspx");
            else if (role == "Employee")
                Response.Redirect("Employee/EmployeeDash.aspx");
            else if (role == "Manager")
                Response.Redirect("Manager/ManagerDash.aspx");
            else
                Response.Write("<script>alert('Invalid details')</script>");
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