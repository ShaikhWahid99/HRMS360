using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller.Employee
{
    public partial class DepartmentLeaveDetailsE : System.Web.UI.Page
    {
        /*
        protected void Page_Load(object sender, EventArgs e)
        {

        }


        protected void rptDepartmentLeave_ItemCommand(
           object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "DeleteDepartmentLeave")
            {
                int id = Convert.ToInt32(e.CommandArgument);

                // Call your delete service method here.

                // BindDepartmentLeaves();
            }
        }

        protected void rptDepartmentLeave_ItemDataBound(
            object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item ||
                e.Item.ItemType == ListItemType.AlternatingItem)
            {
                Label lblStatus =
                    (Label)e.Item.FindControl("lblStatus");

                if (lblStatus != null)
                {
                    if (lblStatus.Text == "Active")
                    {
                        lblStatus.CssClass = "leave-status active";
                    }
                    else
                    {
                        lblStatus.CssClass = "leave-status inactive";
                    }
                }
            }
        }

        protected void btnUpdateLeave_Click(
            object sender, EventArgs e)
        {
            // Update functionality will go here.
        }
        */
        string cs = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindDepartmentLeaves();
            }
        }

        // Display Department Leave Details
        private void BindDepartmentLeaves()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                    SELECT
                        DL.DepartmentLeavesId,
                        D.Name AS DepartmentName,
                        M.LeaveType AS LeaveType,
                        DL.LeavesCount,
                        DL.Status
                    FROM DepartmentLeaves DL
                    INNER JOIN Departments D
                        ON DL.DepartmentId = D.DepartmentId
                    INNER JOIN MasterLeaveTypes M
                        ON DL.LeaveTypeId = M.LeaveTypeId
                    ORDER BY DL.DepartmentLeavesId DESC";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    rptDepartmentLeave.DataSource = dt;
                    rptDepartmentLeave.DataBind();
                }
            }
        }

        // Apply Status CSS
        protected void rptDepartmentLeave_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item ||
                e.Item.ItemType == ListItemType.AlternatingItem)
            {
                Label lbl = (Label)e.Item.FindControl("lblStatus");

                if (lbl != null)
                {
                    if (lbl.Text.Trim() == "Active")
                    {
                        lbl.CssClass = "leave-status active";
                    }
                    else
                    {
                        lbl.CssClass = "leave-status inactive";
                    }
                }
            }
        }

        // Delete Department Leave
        protected void rptDepartmentLeave_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "DeleteDepartmentLeave")
            {
                int id = Convert.ToInt32(e.CommandArgument);

                using (SqlConnection con = new SqlConnection(cs))
                {
                    string query = @"
                        DELETE FROM DepartmentLeaves
                        WHERE DepartmentLeavesId = @Id";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);

                        con.Open();
                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                        {
                            ShowMessage("Department leave deleted successfully.");
                        }
                        else
                        {
                            ShowMessage("Department leave record not found.");
                        }
                    }
                }

                BindDepartmentLeaves();
            }
        }

        // Update Department Leave
        protected void btnUpdateLeave_Click(object sender, EventArgs e)
        {
            int id;
            int leavesCount;

            if (!int.TryParse(hfEditDepartmentLeavesId.Value, out id))
            {
                ShowMessage("Invalid department leave ID.");
                return;
            }

            if (!int.TryParse(txtEditLeavesCount.Text, out leavesCount) ||
                leavesCount < 0)
            {
                ShowMessage("Please enter a valid number of leaves.");
                return;
            }

            string status = ddlEditStatus.SelectedValue;

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                    UPDATE DepartmentLeaves
                    SET LeavesCount = @LeavesCount,
                        Status = @Status
                    WHERE DepartmentLeavesId = @Id";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@LeavesCount", leavesCount);
                    cmd.Parameters.AddWithValue("@Status", status);
                    cmd.Parameters.AddWithValue("@Id", id);

                    con.Open();

                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        ShowMessage("Department leave updated successfully.");
                    }
                    else
                    {
                        ShowMessage("Department leave record not found.");
                    }
                }
            }

            BindDepartmentLeaves();
        }

        // Display Message
        private void ShowMessage(string message)
        {
            pnlMessage.Visible = true;
            lblMessage.Text = message;
        }
    }
}