
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class Resignation : System.Web.UI.Page
    {
        string cs = ConfigurationManager
            .ConnectionStrings["DBConn"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadEmployees();
                LoadResignations();
            }
        }

        // =========================================
        // LOAD RESIGNATION RECORDS
        // =========================================

        private void LoadResignations()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                using (SqlCommand cmd = new SqlCommand(
                    "SP_GetResignations", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter da = new SqlDataAdapter(cmd);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    rptResignations.DataSource = dt;
                    rptResignations.DataBind();
                }
            }
        }

        // =========================================
        // LOAD EMPLOYEES INTO EDIT DROPDOWN
        // =========================================

        private void LoadEmployees()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
                    SELECT
                        UserId,
                        FirstName + ' ' + LastName AS EmployeeName
                    FROM [User]
                    WHERE RoleId = 10
                       OR UserId IN
                          (SELECT UserID FROM Resignation)
                    ORDER BY FirstName";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    SqlDataAdapter da = new SqlDataAdapter(cmd);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    ddlEditUser.DataSource = dt;
                    ddlEditUser.DataTextField = "EmployeeName";
                    ddlEditUser.DataValueField = "UserId";
                    ddlEditUser.DataBind();

                    ddlEditUser.Items.Insert(
                        0,
                        new ListItem("Select Employee", "")
                    );
                }
            }
        }

        // =========================================
        // EDIT AND DELETE RESIGNATION
        // =========================================

        protected void rptResignations_ItemCommand(
            object source, RepeaterCommandEventArgs e)
        {
            int resignationId =
                Convert.ToInt32(e.CommandArgument);

            // EDIT RESIGNATION
            if (e.CommandName == "EditResignation")
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    using (SqlCommand cmd = new SqlCommand(
                        "SP_GetResignations", con))
                    {
                        cmd.CommandType =
                            CommandType.StoredProcedure;

                        SqlDataAdapter da =
                            new SqlDataAdapter(cmd);

                        DataTable dt = new DataTable();

                        da.Fill(dt);

                        DataRow[] rows = dt.Select(
                            "ResignationId = " + resignationId
                        );

                        if (rows.Length > 0)
                        {
                            DataRow row = rows[0];

                            // Rebind employees before selecting
                            LoadEmployees();

                            hfEditResignationId.Value =
                                row["ResignationId"].ToString();

                            hfEditDepartmentId.Value =
                                row["DepartmentId"].ToString();

                            // Select employee safely
                            string userId =
                                row["UserID"].ToString();

                            ListItem selectedEmployee =
                                ddlEditUser.Items.FindByValue(userId);

                            // Add employee if missing from dropdown
                            if (selectedEmployee == null)
                            {
                                string employeeName = userId;

                                if (dt.Columns.Contains("EmployeeName"))
                                {
                                    employeeName =
                                        row["EmployeeName"].ToString();
                                }

                                ddlEditUser.Items.Add(
                                    new ListItem(employeeName, userId)
                                );
                            }

                            ddlEditUser.SelectedValue = userId;

                            txtEditNoticeDate.Text =
                                Convert.ToDateTime(row["NoticeDate"])
                                .ToString("yyyy-MM-dd");

                            txtEditResignDate.Text =
                                Convert.ToDateTime(row["ResignDate"])
                                .ToString("yyyy-MM-dd");

                            txtEditReason.Text =
                                row["Reason"].ToString();

                            // Show Edit Modal
                            ScriptManager.RegisterStartupScript(
                                this,
                                this.GetType(),
                                "OpenEditModal",
                                "var modal = new bootstrap.Modal(" +
                                "document.getElementById(" +
                                "'editResignationModal')); modal.show();",
                                true
                            );
                        }
                    }
                }
            }

            // DELETE RESIGNATION
            else if (e.CommandName == "DeleteResignation")
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    using (SqlCommand cmd = new SqlCommand(
                        "SP_DeleteResignation", con))
                    {
                        cmd.CommandType =
                            CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue(
                            "@ResignationId",
                            resignationId
                        );

                        con.Open();

                        cmd.ExecuteNonQuery();
                    }
                }

                LoadResignations();

                ScriptManager.RegisterStartupScript(
                    this,
                    this.GetType(),
                    "DeleteSuccess",
                    "alert('Resignation deleted successfully!');",
                    true
                );
            }
        }

        // =========================================
        // UPDATE RESIGNATION
        // =========================================

        protected void btnSaveResignationChanges_Click(
            object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(ddlEditUser.SelectedValue))
            {
                ScriptManager.RegisterStartupScript(
                    this,
                    this.GetType(),
                    "alert",
                    "alert('Please select an employee');",
                    true
                );

                return;
            }

            using (SqlConnection con = new SqlConnection(cs))
            {
                using (SqlCommand cmd = new SqlCommand(
                    "SP_UpdateResignation", con))
                {
                    cmd.CommandType =
                        CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue(
                        "@ResignationId",
                        Convert.ToInt32(hfEditResignationId.Value)
                    );

                    cmd.Parameters.AddWithValue(
                        "@UserID",
                        Convert.ToInt32(ddlEditUser.SelectedValue)
                    );

                    cmd.Parameters.AddWithValue(
                        "@DepartmentId",
                        Convert.ToInt32(hfEditDepartmentId.Value)
                    );

                    cmd.Parameters.AddWithValue(
                        "@NoticeDate",
                        Convert.ToDateTime(txtEditNoticeDate.Text)
                    );

                    cmd.Parameters.AddWithValue(
                        "@ResignDate",
                        Convert.ToDateTime(txtEditResignDate.Text)
                    );

                    cmd.Parameters.AddWithValue(
                        "@Reason",
                        txtEditReason.Text
                    );

                    con.Open();

                    cmd.ExecuteNonQuery();
                }
            }

            LoadResignations();

            ScriptManager.RegisterStartupScript(
                this,
                this.GetType(),
                "UpdateSuccess",
                "alert('Resignation updated successfully!');" +
                "var modal = bootstrap.Modal.getInstance(" +
                "document.getElementById('editResignationModal'));" +
                "if(modal){ modal.hide(); }",
                true
            );
        }

        // =========================================
        // PROFILE PICTURE
        // =========================================

        protected string GetProfilePicture(object imagePath)
        {
            if (imagePath == null ||
                imagePath == DBNull.Value ||
                string.IsNullOrWhiteSpace(imagePath.ToString()))
            {
                return ResolveUrl("~/Content/uploads/default.png");
            }

            return ResolveUrl("~/" + imagePath.ToString());
        }
    }
}
