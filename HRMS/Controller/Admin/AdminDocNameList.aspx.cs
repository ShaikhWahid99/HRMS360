using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using HRMS.Services;

namespace HRMS.Controller.Admin
{
    public partial class AdminDocNameList : System.Web.UI.Page
    {
        AdminDocNameService service = new AdminDocNameService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindDocuments();
            }
        }

        // Display all documents
        private void BindDocuments()
        {
            gvDocuments.DataSource = service.GetAllDocuments();
            gvDocuments.DataBind();
        }

        // Edit and Delete
        protected void gvDocuments_RowCommand(
            object sender,
            System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            int id;

            if (!int.TryParse(e.CommandArgument.ToString(), out id))
            {
                return;
            }

            if (e.CommandName == "EditDocument")
            {
                Response.Redirect(
                    "~/Controller/Admin/EditAdminDocName.aspx?id=" + id);
            }

            if (e.CommandName == "DeleteDocument")
            {
                int result = service.DeleteDocument(id);

                if (result > 0)
                {
                    lblMessage.Text = "Document deleted successfully.";
                    lblMessage.ForeColor =
                        System.Drawing.Color.Green;
                }
                else
                {
                    lblMessage.Text = "Document could not be deleted.";
                    lblMessage.ForeColor =
                        System.Drawing.Color.Red;
                }

                BindDocuments();
            }
        }
    }
}
