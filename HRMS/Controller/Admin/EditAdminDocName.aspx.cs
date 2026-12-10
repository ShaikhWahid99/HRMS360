using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;



using System.Data;
using HRMS.Services;

namespace HRMS.Controller.Admin
{
    public partial class EditAdminDocName : System.Web.UI.Page
    {
        AdminDocNameService service = new AdminDocNameService();

        int documentId;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!int.TryParse(Request.QueryString["id"], out documentId))
            {
                Response.Redirect(
                    "~/Controller/Admin/AdminDocNameList.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadDocument();
            }
        }

        // Load existing document
        private void LoadDocument()
        {
            DataTable dt = service.GetDocumentById(documentId);

            if (dt.Rows.Count > 0)
            {
                txtDocName.Text = dt.Rows[0]["DocName"].ToString();
            }
            else
            {
                Response.Redirect(
                    "~/Controller/Admin/AdminDocNameList.aspx");
            }
        }

        // Update document
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            string docName = txtDocName.Text.Trim();

            if (docName == "")
            {
                lblMessage.Text = "Please enter Document Name.";
                lblMessage.ForeColor =
                    System.Drawing.Color.Red;
                return;
            }

            int result = service.UpdateDocument(
                documentId, docName);

            if (result > 0)
            {
                Response.Redirect(
                    "~/Controller/Admin/AdminDocNameList.aspx", false);

                Context.ApplicationInstance.CompleteRequest();
            }
            else
            {
                lblMessage.Text = "Document update failed.";
                lblMessage.ForeColor =
                    System.Drawing.Color.Red;
            }
        }
    }
}
