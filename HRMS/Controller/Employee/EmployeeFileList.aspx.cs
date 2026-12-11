using System;
using System.Data;
using HRMS.Services;

namespace HRMS.Controller.Employee
{
    public partial class EmployeeFileList : System.Web.UI.Page
    {
        EFileUploadService service = new EFileUploadService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindFiles();
            }
        }

        private void BindFiles()
        {
            try
            {
                int userId = 0;

                if (Session["UserId"] != null)
                {
                    userId = Convert.ToInt32(Session["UserId"]);
                }
                else
                {
                    string email = Convert.ToString(
                        Session["Email"] ?? Session["myEmail"]);

                    if (!string.IsNullOrEmpty(email))
                    {
                        userId = service.GetUserIdByEmail(email);
                    }
                }

                if (userId > 0)
                {
                    DataTable dt = service.GetFilesByUserId(userId);

                    gvFiles.DataSource = dt;
                    gvFiles.DataBind();
                }
                else
                {
                    gvFiles.DataSource = null;
                    gvFiles.DataBind();

                    lblMessage.Text = "Please login again.";
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error: " + ex.Message;
            }
        }
    }
}