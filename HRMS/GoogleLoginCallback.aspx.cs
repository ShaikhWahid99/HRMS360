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
            string email = emailClaim.Value.Replace("'", "''");

            string connStr = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            string q = $"SELECT u.Email, u.Status, r.RoleName FROM [User] u JOIN Role r ON u.RoleId = r.RoleId WHERE u.Email = '{email}'";
            SqlCommand cmd = new SqlCommand(q, con);
            SqlDataReader r = cmd.ExecuteReader();

            string role = "";
            if (r.Read() && r["Status"].ToString() == "Active")
            {
                role = r["RoleName"].ToString();
                Session["UserName"] = r["Email"].ToString();
                Session["Role"] = role;
            }
            con.Close();

            // 3. Redirect by role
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