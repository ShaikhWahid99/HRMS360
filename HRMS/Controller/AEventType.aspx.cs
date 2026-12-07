
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using HRMS.Services;

namespace HRMS.Controller
{
    public partial class AEventType : System.Web.UI.Page
    {
        AEventService service = new AEventService();

        // PAGE LOAD

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadEventTypes();
            }
        }

        // FETCH EVENT TYPES

        private void LoadEventTypes()
        {
            DataTable dt = service.GetEventTypes();

            gvEventTypes.DataSource = dt;
            gvEventTypes.DataBind();
        }

        // ADD EVENT TYPE

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtEventTypeName.Text.Trim();

                string color = Request.Form["txtColor"];

                service.AddEventType(name, color);

                lblMessage.Text = "Event Type Added Successfully!";
                lblMessage.ForeColor = System.Drawing.Color.Green;

                txtEventTypeName.Text = "";

                LoadEventTypes();
            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }

        // DELETE EVENT TYPE

        protected void gvEventTypes_RowDeleting(
            object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(
                    gvEventTypes.DataKeys[e.RowIndex].Value);

                service.DeleteEventType(id);

                lblMessage.Text = "Event Type Deleted Successfully!";
                lblMessage.ForeColor = System.Drawing.Color.Green;

                LoadEventTypes();
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Unable to delete this Event Type. It may be used in Events.";

                lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }
    }
}
