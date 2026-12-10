using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


using System.Data;
using HRMS.Models;
using HRMS.Services;

namespace HRMS.Controller.Admin
{
    public partial class EditEmployeeDocName : System.Web.UI.Page
    {
        EmployeeDocNameService service = new EmployeeDocNameService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                int id;

                if (!int.TryParse(Request.QueryString["id"], out id))
                {
                    Response.Redirect("EmployeeDocNameList.aspx");
                    return;
                }

                LoadDocument(id);
            }
        }

        // Load existing document
        private void LoadDocument(int id)
        {
            DataTable dt = service.GetEmployeeDocNameById(id);

            if (dt.Rows.Count > 0)
            {
                txtDocName.Text = dt.Rows[0]["DocName"].ToString();
            }
            else
            {
                Response.Redirect("EmployeeDocNameList.aspx");
            }
        }

        // Update document
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";

            int id;

            if (!int.TryParse(Request.QueryString["id"], out id))
            {
                lblMessage.Text = "Invalid Document ID.";
                return;
            }

            if (txtDocName.Text.Trim() == "")
            {
                lblMessage.Text = "Please enter Document Name.";
                return;
            }

            EmployeeDocName doc = new EmployeeDocName();

            doc.Id = id;
            doc.DocName = txtDocName.Text.Trim();

            int result = service.UpdateEmployeeDocName(doc);

            if (result > 0)
            {
                Response.Redirect("EmployeeDocNameList.aspx");
            }
            else
            {
                lblMessage.Text = "Document update failed.";
            }
        }
    }
}
