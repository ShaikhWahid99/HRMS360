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
    public partial class AddEmployeeDocName : System.Web.UI.Page
    {
        EmployeeDocNameService service = new EmployeeDocNameService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["id"] != null)
                {
                    int id;

                    if (int.TryParse(Request.QueryString["id"], out id))
                    {
                        LoadDocument(id);

                        lblHeading.Text = "Edit Employee Document Name";
                        btnSubmit.Text = "Update";
                    }
                    else
                    {
                        Response.Redirect("EmployeeDocNameList.aspx");
                    }
                }
            }
        }

        // Load document for editing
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

        // Add / Update
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";

            if (txtDocName.Text.Trim() == "")
            {
                lblMessage.Text = "Please enter Document Name.";
                return;
            }

            EmployeeDocName doc = new EmployeeDocName();

            doc.DocName = txtDocName.Text.Trim();

            int result = 0;

            if (Request.QueryString["id"] != null)
            {
                int id;

                if (!int.TryParse(Request.QueryString["id"], out id))
                {
                    lblMessage.Text = "Invalid Document ID.";
                    return;
                }

                doc.Id = id;

                result = service.UpdateEmployeeDocName(doc);
            }
            else
            {
                result = service.InsertEmployeeDocName(doc);
            }

            if (result > 0)
            {
                Response.Redirect("EmployeeDocNameList.aspx");
            }
            else
            {
                lblMessage.Text = "Document operation failed.";
            }
        }
    }
}
