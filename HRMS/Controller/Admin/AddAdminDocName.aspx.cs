using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;



using HRMS.Services;

namespace HRMS.Controller.Admin
{
    public partial class AddAdminDocName : System.Web.UI.Page
    {
        AdminDocNameService service = new AdminDocNameService();

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";

            string docName = txtDocName.Text.Trim();

            if (docName == "")
            {
                lblMessage.Text = "Please enter Document Name.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            int result = service.InsertDocument(docName);

            if (result > 0)
            {
                Response.Redirect(
                    "~/Controller/Admin/AdminDocNameList.aspx", false);

                Context.ApplicationInstance.CompleteRequest();
            }
            else
            {
                lblMessage.Text = "Document could not be added.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }
    }
}
