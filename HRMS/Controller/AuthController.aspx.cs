using Microsoft.Owin;
using Microsoft.Owin.Security;
using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Web;

namespace HRMS.Controller
{
    public partial class AuthController : System.Web.UI.Page
    {
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;
            string safeEmail = email.Replace("'", "''");

            string connStr = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
            SqlConnection con = new SqlConnection(connStr);
            con.Open();

            // 1. Find the user by email only
            string sql = "SELECT u.UserId, u.PasswordHash, u.Status, r.RoleName " +
                         "FROM [User] u JOIN Role r ON u.RoleId = r.RoleId " +
                         "WHERE u.Email = '" + safeEmail + "'";
            SqlCommand cmd = new SqlCommand(sql, con);
            SqlDataReader reader = cmd.ExecuteReader();

            string userId = "";
            string stored = "";
            string status = "";
            string role = "";
            bool found = false;

            if (reader.Read())
            {
                found = true;
                userId = reader["UserId"].ToString();
                stored = reader["PasswordHash"] == DBNull.Value ? "" : reader["PasswordHash"].ToString();
                status = reader["Status"].ToString();
                role = reader["RoleName"].ToString();
            }
            reader.Close();

            // 2. Check password
            bool passwordOk = false;
            bool needsUpgrade = false;

            if (found && stored != "")
            {
                if (stored.StartsWith("PBKDF2$"))
                {
                    // already hashed
                    passwordOk = VerifyPassword(password, stored);
                }
                else
                {
                    // old plain text password
                    passwordOk = (password == stored);
                    needsUpgrade = passwordOk;
                }
            }

            if (!passwordOk || status != "Active")
            {
                con.Close();
                Response.Write("<script>alert('Invalid details')</script>");
                return;
            }

            // 3. Replace plain text with hash
            if (needsUpgrade)
            {
                string newHash = HashPassword(password);
                string updateSql = "UPDATE [User] SET PasswordHash = '" + newHash + "' WHERE UserId = " + userId;
                SqlCommand updateCmd = new SqlCommand(updateSql, con);
                updateCmd.ExecuteNonQuery();
            }
            con.Close();

            // 4. Session + redirect
            Session["UserId"] = userId;
            Session["UserName"] = email;
            Session["myEmail"] = email;
            Session["Role"] = role;
            Session["RoleName"] = role;

            if (role == "Admin")
                Response.Redirect("Admin/AdminDash.aspx", false);
            else if (role == "Employee")
                Response.Redirect("Employee/EmployeeDash.aspx", false);
            else if (role == "Manager")
                Response.Redirect("Manager/ManagerDash.aspx", false);
            else
            {
                Response.Write("<script>alert('Invalid role')</script>");
                return;
            }

            Context.ApplicationInstance.CompleteRequest();
        }

        // Makes: PBKDF2$10000$salt$hash
        private string HashPassword(string password)
        {
            byte[] salt = new byte[16];
            RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider();
            rng.GetBytes(salt);

            Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(password, salt, 10000);
            byte[] hash = pbkdf2.GetBytes(32);

            return "PBKDF2$10000$" + Convert.ToBase64String(salt) + "$" + Convert.ToBase64String(hash);
        }

        // Hashes the typed password with the saved salt and compares
        private bool VerifyPassword(string password, string stored)
        {
            string[] parts = stored.Split('$');
            if (parts.Length != 4) return false;

            int iterations = int.Parse(parts[1]);
            byte[] salt = Convert.FromBase64String(parts[2]);

            Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations);
            string newHash = Convert.ToBase64String(pbkdf2.GetBytes(32));

            return newHash == parts[3];
        }

        protected void btnGoogleLogin_Click(object sender, EventArgs e)
        {
            var properties = new AuthenticationProperties
            {
                RedirectUri = ResolveUrl("~/GoogleLoginCallback.aspx")
            };

            Context.GetOwinContext().Authentication.Challenge(properties, "Google");
            Response.StatusCode = 401;
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}