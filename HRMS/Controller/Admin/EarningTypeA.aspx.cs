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
    public partial class EarningTypeA : System.Web.UI.Page
    {
        string cs = ConfigurationManager
          .ConnectionStrings["DBConn"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindGrid();
            }
        }

        private void BindGrid()
        {
            using (SqlConnection con = new SqlConnection(cs))
            using (SqlDataAdapter da = new SqlDataAdapter(
                "SELECT EarntypeId, EarningName FROM EarningType ORDER BY EarntypeId", con))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvEarningType.DataSource = dt;
                gvEarningType.DataBind();

                // Renders <thead> so the Bootstrap header style applies
                if (gvEarningType.HeaderRow != null)
                {
                    gvEarningType.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtEarningName.Text.Trim();
            if (name.Length == 0)
            {
                ShowMessage("Please enter an earning type name.", "danger");
            }
            else
            {
                Execute("INSERT INTO EarningType (EarningName) VALUES (@name)",
                    new SqlParameter("@name", name));
                txtEarningName.Text = "";
                ShowMessage("Earning type added.", "success");
            }
            BindGrid();
        }

        protected void gvEarningType_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "EditType")
            {
                int id = Convert.ToInt32(e.CommandArgument);

                using (SqlConnection con = new SqlConnection(cs))
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT EarningName FROM EarningType WHERE EarntypeId = @id", con))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    con.Open();
                    txtEditEarningName.Text = Convert.ToString(cmd.ExecuteScalar());
                }

                hfEarntypeId.Value = id.ToString();

                // Open the edit modal after the page (and Bootstrap) has loaded
                ClientScript.RegisterStartupScript(GetType(), "openEdit",
                    "window.addEventListener('load', function () {" +
                    " bootstrap.Modal.getOrCreateInstance(document.getElementById('editearningtype')).show(); });",
                    true);
            }
            else if (e.CommandName == "DeleteType")
            {
                try
                {
                    Execute("DELETE FROM EarningType WHERE EarntypeId = @id",
                        new SqlParameter("@id", Convert.ToInt32(e.CommandArgument)));
                    ShowMessage("Earning type deleted.", "success");
                }
                catch (SqlException ex)
                {
                    if (ex.Number != 547) throw;   // 547 = foreign key conflict
                    ShowMessage("This earning type is in use and cannot be deleted.", "danger");
                }
            }
            BindGrid();
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            string name = txtEditEarningName.Text.Trim();
            if (name.Length == 0)
            {
                ShowMessage("Please enter an earning type name.", "danger");
            }
            else
            {
                Execute("UPDATE EarningType SET EarningName = @name WHERE EarntypeId = @id",
                    new SqlParameter("@name", name),
                    new SqlParameter("@id", Convert.ToInt32(hfEarntypeId.Value)));
                ShowMessage("Earning type updated.", "success");
            }
            BindGrid();
        }

        private void Execute(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddRange(parameters);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private void ShowMessage(string text, string type)
        {
            lblMessage.Text = text;
            lblMessage.CssClass = "alert alert-" + type + " d-block";
        }
    }
}