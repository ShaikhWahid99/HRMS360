
using HRMS.Services;
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class ATrainingList : System.Web.UI.Page
    {
        TrainingService service = new TrainingService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindTraining();
            }
        }

        // Display all training records
        private void BindTraining()
        {
            DataTable dt = service.GetAllTraining();

            DataView dv = dt.DefaultView;

            // Search
            string search = txtSearch.Text.Trim();

            if (search != "")
            {
                search = search.Replace("'", "''");

                dv.RowFilter =
                    "Convert(TrainingId, 'System.String') LIKE '%" + search + "%'" +
                    " OR TrainerName LIKE '%" + search + "%'" +
                    " OR TrainingTypeName LIKE '%" + search + "%'" +
                    " OR EmployeeName LIKE '%" + search + "%'" +
                    " OR Description LIKE '%" + search + "%'" +
                    " OR Status LIKE '%" + search + "%'";
            }

            // Sorting
            string sort = ddlSort.SelectedValue;

            if (sort == "ASC" || sort == "DESC")
            {
                dv.Sort = "TrainingId " + sort;
            }

            // Page size
            gvTraining.PageSize =
                Convert.ToInt32(ddlPageSize.SelectedValue);

            // Bind GridView
            gvTraining.DataSource = dv;
            gvTraining.DataBind();

            // Total records
            lblTotal.Text = "Showing " + dv.Count +
                " training entries.";
        }

        // Search training
        protected void txtSearch_TextChanged(object sender, EventArgs e)
        {
            gvTraining.PageIndex = 0;

            BindTraining();
        }

        // Sort ascending / descending
        protected void ddlSort_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            gvTraining.PageIndex = 0;

            BindTraining();
        }

        // Change page size
        protected void ddlPageSize_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            gvTraining.PageIndex = 0;

            BindTraining();
        }

        // GridView pagination
        protected void gvTraining_PageIndexChanging(
            object sender, GridViewPageEventArgs e)
        {
            gvTraining.PageIndex = e.NewPageIndex;

            BindTraining();
        }

        // Edit and Delete commands
        protected void gvTraining_RowCommand(
            object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DeleteTraining")
            {
                int id;

                if (!int.TryParse(e.CommandArgument.ToString(), out id))
                {
                    return;
                }

                int result = service.DeleteTraining(id);

                if (result > 0)
                {
                    gvTraining.PageIndex = 0;

                    BindTraining();

                    ClientScript.RegisterStartupScript(
                        this.GetType(),
                        "success",
                        "alert('Training deleted successfully!');",
                        true
                    );
                }
                else
                {
                    ClientScript.RegisterStartupScript(
                        this.GetType(),
                        "error",
                        "alert('Training delete failed!');",
                        true
                    );
                }
            }
        }
    }
}
