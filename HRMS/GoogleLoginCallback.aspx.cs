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
            ClaimsPrincipal user = Context.GetOwinContext().Authentication.User;
            Claim emailClaim = null;
            if (user != null)
            {
                emailClaim = user.FindFirst(ClaimTypes.Email);
            }

            if (emailClaim == null)
            {
                Response.Redirect("~/Controller/AuthController.aspx");
                return;
            }
            string email = emailClaim.Value;
            string role = "";
            string connStr = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT u.UserId, u.Email, u.Status, r.RoleName FROM [User] u " +
                "JOIN Role r ON u.RoleId = r.RoleId WHERE u.Email = @Email", con))
            {
                cmd.Parameters.AddWithValue("@Email", email);
                con.Open();

                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (r.Read() && r["Status"].ToString() == "Active")
                    {
                        role = r["RoleName"].ToString();

                        Session["UserId"] = r["UserId"].ToString();
                        Session["UserName"] = r["Email"].ToString();
                        Session["myEmail"] = r["Email"].ToString();
                        Session["Role"] = role;
                        Session["RoleName"] = role;
                    }
                }
            }

            if (role == "Admin")
                Response.Redirect("~/Controller/Admin/AdminDash.aspx");
            else if (role == "Employee")
                Response.Redirect("~/Controller/Employee/EmployeeDash.aspx");
            else if (role == "Manager")
                Response.Redirect("~/Controller/Manager/ManagerDash.aspx");
            else
                Response.Write("<script>alert('No active HRMS account for this Google email'); window.location='Controller/AuthController.aspx';</script>");
        }
    }
}