using HRMS.Models;
using HRMS.Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller.Admin
{
    public partial class EmployeeDocNameList : System.Web.UI.Page
    {
        EmployeeDocNameService service = new EmployeeDocNameService();

        private DataTable GetFilteredData()
        {
            DataTable dt = service.GetEmployeeDocNames();

            string search = txtSearch.Text.Trim();

            if (search != "")
            {
                DataRow[] rows = dt.Select(
                    "Convert(Id, 'System.String') LIKE '%" +
                    search.Replace("'", "''") +
                    "%' OR DocName LIKE '%" +
                    search.Replace("'", "''") + "%'");

                DataTable filtered = dt.Clone();

                foreach (DataRow row in rows)
                {
                    filtered.ImportRow(row);
                }

                return filtered;
            }

            return dt;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindEmployeeDocName();
            }
        }

        // Display documents
        private void BindEmployeeDocName()
        {
            gvEmployeeDocName.PageSize =
                Convert.ToInt32(ddlPageSize.SelectedValue);

            DataTable dt = GetFilteredData();

            gvEmployeeDocName.DataSource = dt;
            gvEmployeeDocName.DataBind();

            lblTotal.Text = "Total Entries: " + dt.Rows.Count;
        }

        // Search
        protected void txtSearch_TextChanged(object sender, EventArgs e)
        {
            gvEmployeeDocName.PageIndex = 0;
            BindEmployeeDocName();
        }

        // Page size
        protected void ddlPageSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvEmployeeDocName.PageIndex = 0;
            BindEmployeeDocName();
        }

        // Pagination
        protected void gvEmployeeDocName_PageIndexChanging(
            object sender, GridViewPageEventArgs e)
        {
            gvEmployeeDocName.PageIndex = e.NewPageIndex;
            BindEmployeeDocName();
        }

        // Delete
        protected void gvEmployeeDocName_RowCommand(
            object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DeleteDocument")
            {
                int id;

                if (int.TryParse(e.CommandArgument.ToString(), out id))
                {
                    int result = service.DeleteEmployeeDocName(id);

                    if (result > 0)
                    {
                        BindEmployeeDocName();
                    }
                }
            }
        }
    }
}
