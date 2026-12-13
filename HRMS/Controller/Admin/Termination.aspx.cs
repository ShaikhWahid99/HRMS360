
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class Termination : System.Web.UI.Page
    {
        string cs = ConfigurationManager
            .ConnectionStrings["DBConn"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadEmployees();
                LoadTerminations();
            }
        }

        // ADD TERMINATION
        protected void btnAddTermination_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "SP_AddTermination", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue(
                    "@UserID",
                    Convert.ToInt32(ddlEmployee.SelectedValue));

                cmd.Parameters.AddWithValue(
                    "@TerminationType",
                    ddlTerminationType.SelectedValue);

                cmd.Parameters.AddWithValue(
                    "@NoticeDate",
                    Convert.ToDateTime(txtNoticeDate.Text));

                cmd.Parameters.AddWithValue(
                    "@ResignDate",
                    Convert.ToDateTime(txtResignDate.Text));

                cmd.Parameters.AddWithValue(
                    "@Reason",
                    txtReason.Text);

                con.Open();

                cmd.ExecuteNonQuery();
            }

            LoadTerminations();

            ClientScript.RegisterStartupScript(
                this.GetType(),
                "AddSuccess",
                "alert('Termination added successfully!');",
                true);
        }


        // LOAD EMPLOYEES
        private void LoadEmployees()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "SP_GetEmployees", con);

                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter da = new SqlDataAdapter(cmd);

                DataTable dt = new DataTable();

                da.Fill(dt);

                ddlEmployee.Items.Clear();

                ddlEmployee.DataSource = dt;
                ddlEmployee.DataTextField = "EmployeeName";
                ddlEmployee.DataValueField = "UserId";
                ddlEmployee.DataBind();

                ddlEditEmployee.DataSource = dt;
                ddlEditEmployee.DataTextField = "EmployeeName";
                ddlEditEmployee.DataValueField = "UserId";
                ddlEditEmployee.DataBind();

                ddlEditEmployee.Items.Insert(
                    0,
                    new ListItem("Select Employee", ""));

                ddlEmployee.Items.Insert(
                    0,
                    new ListItem("Select Employee", ""));
            }
        }


        // LOAD TERMINATIONS
        private void LoadTerminations()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "SP_GetTerminations", con);

                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter da = new SqlDataAdapter(cmd);

                DataTable dt = new DataTable();

                da.Fill(dt);

                rptTerminations.DataSource = dt;

                rptTerminations.DataBind();
            }
        }


        // PROFILE PICTURE
        protected string GetProfilePicture(object imagePath)
        {
            if (imagePath == null ||
                imagePath == DBNull.Value ||
                string.IsNullOrWhiteSpace(imagePath.ToString()))
            {
                return ResolveUrl(
                    "~/Content/uploads/default.png");
            }

            return ResolveUrl(
                "~/" + imagePath.ToString());
        }


        // UPDATE TERMINATION
        protected void btnUpdateTermination_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(
                    "SP_UpdateTermination", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue(
                    "@TerminationId",
                    Convert.ToInt32(hfTerminationId.Value));

                cmd.Parameters.AddWithValue(
                    "@UserID",
                    Convert.ToInt32(ddlEditEmployee.SelectedValue));

                cmd.Parameters.AddWithValue(
                    "@TerminationType",
                    ddlEditTerminationType.SelectedValue);

                cmd.Parameters.AddWithValue(
                    "@NoticeDate",
                    Convert.ToDateTime(txtEditNoticeDate.Text));

                cmd.Parameters.AddWithValue(
                    "@ResignDate",
                    Convert.ToDateTime(txtEditResignDate.Text));

                cmd.Parameters.AddWithValue(
                    "@Reason",
                    txtEditReason.Text);

                con.Open();

                cmd.ExecuteNonQuery();
            }

            LoadTerminations();

            ClientScript.RegisterStartupScript(
                this.GetType(),
                "UpdateSuccess",
                "alert('Termination updated successfully!');" +
                "var modal = bootstrap.Modal.getInstance(" +
                "document.getElementById('editTerminationModal'));" +
                "if(modal){ modal.hide(); }",
                true);
        }


        // EDIT AND DELETE EVENTS
        protected void rptTerminations_ItemCommand(
            object source,
            RepeaterCommandEventArgs e)
        {
            // EDIT TERMINATION
            if (e.CommandName == "EditTermination")
            {
                int id = Convert.ToInt32(e.CommandArgument);

                using (SqlConnection con = new SqlConnection(cs))
                {
                    SqlCommand cmd = new SqlCommand(
                        "SP_GetTerminationById", con);

                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue(
                        "@TerminationId", id);

                    con.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        hfTerminationId.Value =
                            dr["TerminationId"].ToString();

                        ddlEditEmployee.SelectedValue =
                            dr["UserID"].ToString();

                        ddlEditTerminationType.SelectedValue =
                            dr["TerminationType"].ToString();

                        txtEditNoticeDate.Text =
                            Convert.ToDateTime(dr["NoticeDate"])
                            .ToString("yyyy-MM-dd");

                        txtEditResignDate.Text =
                            Convert.ToDateTime(dr["ResignDate"])
                            .ToString("yyyy-MM-dd");

                        txtEditReason.Text =
                            dr["Reason"].ToString();
                    }

                    dr.Close();
                }

                ClientScript.RegisterStartupScript(
                    this.GetType(),
                    "ShowEditModal",
                    "var modal = new bootstrap.Modal(" +
                    "document.getElementById('editTerminationModal'));" +
                    "modal.show();",
                    true);
            }


            // DELETE TERMINATION
            else if (e.CommandName == "DeleteTermination")
            {
                int id = Convert.ToInt32(e.CommandArgument);

                using (SqlConnection con = new SqlConnection(cs))
                {
                    SqlCommand cmd = new SqlCommand(
                        "SP_DeleteTermination", con);

                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue(
                        "@TerminationId", id);

                    con.Open();

                    cmd.ExecuteNonQuery();
                }

                LoadTerminations();

                ClientScript.RegisterStartupScript(
                    this.GetType(),
                    "DeleteSuccess",
                    "alert('Termination deleted successfully!');",
                    true);
            }
        }
    }
}
