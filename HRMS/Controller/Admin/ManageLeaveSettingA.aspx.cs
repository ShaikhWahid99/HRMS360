using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller.Admin
{
    public partial class ManageLeaveSettingA : System.Web.UI.Page
    {
        string cs = ConfigurationManager
          .ConnectionStrings["DBConn"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindLeaveTypes();
            }
        }

        // Show all leave types
        private void BindLeaveTypes()
        {
            //SqlDataAdapter da = new SqlDataAdapter("SELECT LeaveTypeId, LeaveType, Status FROM LeaveTypes", cs);
            //DataTable dt = new DataTable();
            //da.Fill(dt);

            //rptLeave.DataSource = dt;
            //rptLeave.DataBind();
        }

        // Add the Bootstrap switch style to each checkbox
        protected void rptLeave_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            CheckBox chk = (CheckBox)e.Item.FindControl("chkStatus");
            if (chk != null)
            {
                chk.InputAttributes["class"] = "form-check-input";
            }
        }

        // Runs when a switch is turned on or off
        protected void chkStatus_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox chk = (CheckBox)sender;
            HiddenField hfId = (HiddenField)chk.NamingContainer.FindControl("hfId");
            string status = chk.Checked ? "Active" : "Inactive";

            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("UPDATE LeaveTypes SET Status = @status WHERE LeaveTypeId = @id", con))
            {
                cmd.Parameters.AddWithValue("@status", status);
                cmd.Parameters.AddWithValue("@id", Convert.ToInt32(hfId.Value));
                con.Open();
                int rows = cmd.ExecuteNonQuery();

                lblMessage.Text = rows > 0 ? "Leave status updated." : "Leave type not found.";
                lblMessage.CssClass = rows > 0 ? "alert alert-success d-block" : "alert alert-danger d-block";
            }
        }
    }
}