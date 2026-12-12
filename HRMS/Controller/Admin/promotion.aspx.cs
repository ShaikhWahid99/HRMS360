
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class promotion : System.Web.UI.Page
    {
        string cs = ConfigurationManager
            .ConnectionStrings["DBConn"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadPromotions();
            }
        }

        // DISPLAY PROMOTION LIST
        private void LoadPromotions()
        {
            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("SP_GetPromotions", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter da = new SqlDataAdapter(cmd);

                DataTable dt = new DataTable();

                da.Fill(dt);

                string data = "";

                foreach (DataRow row in dt.Rows)
                {
                    data += "<tr>";

                    // PROFILE PICTURE
                    string imagePath = "";

                    if (row["ProfilePicture"] != DBNull.Value &&
                        !string.IsNullOrWhiteSpace(
                            row["ProfilePicture"].ToString()))
                    {
                        imagePath = ResolveUrl(
                            "~/" + row["ProfilePicture"].ToString());
                    }
                    else
                    {
                        imagePath = ResolveUrl(
                            "~/Content/uploads/default.png");
                    }

                    data += "<td>";

                    data += "<img src='" +
                        HttpUtility.HtmlAttributeEncode(imagePath) + "' " +
                        "style='width:40px !important; " +
                        "height:40px !important; " +
                        "min-width:40px; max-width:40px; " +
                        "min-height:40px; max-height:40px; " +
                        "object-fit:cover; " +
                        "border-radius:50%; " +
                        "display:inline-block; " +
                        "vertical-align:middle; " +
                        "margin-right:10px;' />";

                    data += HttpUtility.HtmlEncode(
                        row["EmployeeName"].ToString()) + "</td>";

                    // DESIGNATION FROM
                    data += "<td>" +
                        HttpUtility.HtmlEncode(
                            row["DesignationFrom"].ToString()) +
                        "</td>";

                    // DESIGNATION TO
                    data += "<td>" +
                        HttpUtility.HtmlEncode(
                            row["DesignationTo"].ToString()) +
                        "</td>";

                    // PROMOTION DATE
                    DateTime promotionDate =
                        Convert.ToDateTime(row["PromotionDate"]);

                    data += "<td>" +
                        promotionDate.ToString("yyyy-MM-dd") +
                        "</td>";

                    // PROMOTION ID
                    int id = Convert.ToInt32(row["PromotionId"]);

                    data += "<td>";

                    // EDIT ICON
                    data += "<a href='#' onclick='openEditPromotion(" +
                        id + "); return false;' title='Edit'>";

                    data += "<i class='ti ti-edit'></i>";

                    data += "</a> ";

                    // DELETE ICON
                    data += "<a href='#' onclick='deletePromotion(" +
                        id + "); return false;' title='Delete'>";

                    data += "<i class='ti ti-trash'></i>";

                    data += "</a>";

                    data += "</td>";

                    data += "</tr>";
                }

                // DISPLAY DATA IN HTML TABLE
                string script =
                    "document.getElementById('table').innerHTML = \"" +
                    HttpUtility.JavaScriptStringEncode(data) + "\";";

                ClientScript.RegisterStartupScript(
                    this.GetType(),
                    "loadData",
                    script,
                    true
                );
            }
        }

        // EDIT PROMOTION
        protected void btnLoadPromotion_Click(
            object sender, EventArgs e)
        {
            int id = Convert.ToInt32(
                hfSelectedPromotionId.Value);

            LoadEditDropdowns();

            LoadPromotionDetails(id);

            LoadPromotions();

            ClientScript.RegisterStartupScript(
                this.GetType(),
                "showEditModal",
                "var modal = new bootstrap.Modal(" +
                "document.getElementById('editPromotionModal'));" +
                "modal.show();",
                true
            );
        }

        // LOAD EMPLOYEE AND DESIGNATION DROPDOWNS
        private void LoadEditDropdowns()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                // LOAD EMPLOYEES
                SqlDataAdapter da = new SqlDataAdapter(
                    "SP_GetPromotionEmployees", con);

                da.SelectCommand.CommandType =
                    CommandType.StoredProcedure;

                DataTable dt = new DataTable();

                da.Fill(dt);

                ddlEditUser.DataSource = dt;

                ddlEditUser.DataTextField = "FullName";

                ddlEditUser.DataValueField = "UserId";

                ddlEditUser.DataBind();

                ddlEditUser.Items.Insert(
                    0,
                    new ListItem("Select Employee", "")
                );

                // LOAD DESIGNATIONS
                SqlCommand cmd = new SqlCommand(
                    "SP_GetDesignations", con);

                cmd.CommandType = CommandType.StoredProcedure;

                da = new SqlDataAdapter(cmd);

                dt = new DataTable();

                da.Fill(dt);

                ddlEditDesignationFrom.DataSource = dt;

                ddlEditDesignationFrom.DataTextField = "Name";

                ddlEditDesignationFrom.DataValueField = "Name";

                ddlEditDesignationFrom.DataBind();

                ddlEditDesignationTo.DataSource = dt;

                ddlEditDesignationTo.DataTextField = "Name";

                ddlEditDesignationTo.DataValueField = "Name";

                ddlEditDesignationTo.DataBind();

                ddlEditDesignationFrom.Items.Insert(
                    0,
                    new ListItem("Select Designation", "")
                );

                ddlEditDesignationTo.Items.Insert(
                    0,
                    new ListItem("Select Designation", "")
                );
            }
        }

        // LOAD SELECTED PROMOTION DETAILS
        private void LoadPromotionDetails(int id)
        {
            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand(
                "SP_GetPromotionById", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@PromotionId", id);

                SqlDataAdapter da = new SqlDataAdapter(cmd);

                DataTable dt = new DataTable();

                da.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];

                    hfEditPromotionId.Value = id.ToString();

                    ddlEditUser.SelectedValue =
                        row["UserID"].ToString();

                    ddlEditDesignationFrom.SelectedValue =
                        row["DesignationFrom"].ToString();

                    ddlEditDesignationTo.SelectedValue =
                        row["DesignationTo"].ToString();

                    txtEditPromotionDate.Text =
                        Convert.ToDateTime(row["Date"])
                        .ToString("yyyy-MM-dd");
                }
            }
        }

        // UPDATE PROMOTION
        protected void btnUpdatePromotion_Click(
            object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand(
                "SP_UpdatePromotion", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue(
                    "@PromotionId",
                    hfEditPromotionId.Value);

                cmd.Parameters.AddWithValue(
                    "@UserID",
                    ddlEditUser.SelectedValue);

                cmd.Parameters.AddWithValue(
                    "@DesignationFrom",
                    ddlEditDesignationFrom.SelectedValue);

                cmd.Parameters.AddWithValue(
                    "@DesignationTo",
                    ddlEditDesignationTo.SelectedValue);

                cmd.Parameters.AddWithValue(
                    "@Date",
                    DateTime.Parse(txtEditPromotionDate.Text));

                con.Open();

                cmd.ExecuteNonQuery();
            }

            Response.Redirect("promotion.aspx");
        }

        // DELETE PROMOTION
        protected void btnDeletePromotion_Click(
            object sender, EventArgs e)
        {
            int id = Convert.ToInt32(
                hfDeletePromotionId.Value);

            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand(
                "SP_DeletePromotion", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue(
                    "@PromotionId", id);

                con.Open();

                cmd.ExecuteNonQuery();
            }

            LoadPromotions();
        }
    }
}
