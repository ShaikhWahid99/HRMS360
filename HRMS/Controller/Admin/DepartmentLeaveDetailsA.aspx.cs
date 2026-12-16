using HRMS.Interface;
using HRMS.Models;
using HRMS.Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services.Description;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller.Admin
{
    public partial class DepartmentLeaveDetailsA : System.Web.UI.Page
    {
        private IService sr;
        private int userId;
        private string employeeName;
        private string email;

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            string role = "Admin";
            string sessionKey = HelperService.SessionKey(role);
          
            ViewStateUserKey = Session.SessionID;
            Response.Cache.SetNoStore();
            email = Convert.ToString(Session["myEmail"]);
            sr = new ServiceS();
            DataTable user = sr.GetUser(email, role);
           
            userId = Convert.ToInt32(user.Rows[0]["UserId"]);
            employeeName = Convert.ToString(user.Rows[0]["EmployeeName"]);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                try
                {
                    Initialize();
                    BindData();
                }
                catch (Exception ex)
                {
                    ShowError(ex);
                }
            }
        }

        private void Initialize()
        {
            HelperService.FillList(ddlDepartment, sr.GetDepartments(), "DepartmentId", "Name", "All departments");
        }
        private void BindData()
        {
            HelperService.BindGrid(gvLeaves, GetRecords(), ViewState);
        }
        private void ShowMessage(string message)
        {
            lblMessage.Text = Server.HtmlEncode(message);
            lblMessage.CssClass = "alert alert-success d-block";
            lblMessage.Visible = true;
        }
        private void ShowError(Exception ex)
        {
            lblMessage.Text = Server.HtmlEncode(ex.Message);
            lblMessage.CssClass = "alert alert-danger d-block";
            lblMessage.Visible = true;
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                ShowMessage(HelperService.Message(sr.UpdateDepartmentLeave(Convert.ToInt32(hfId.Value), null, HelperService.WholeNumber(txtCount), ddlStatus.SelectedValue)));
                pnlEdit.Visible = false;
                BindData();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                pnlEdit.Visible = false;
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void gvLeaves_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "Page" || e.CommandName == "Sort") return;
                int id;
                if (!int.TryParse(Convert.ToString(e.CommandArgument), out id)) return;
                if (e.CommandName == "DeleteRecord")
                {
                    ShowMessage(HelperService.Message(sr.DeleteDepartmentLeave(id, null)));
                    pnlEdit.Visible = false;
                    BindData();
                }
                else if (e.CommandName == "EditRecord")
                {
                    foreach (DataRow record in GetRecords().Rows)
                    {
                        if (Convert.ToInt32(record["DepartmentLeavesId"]) == id)
                        {
                            hfId.Value = id.ToString();
                            txtCount.Text = Convert.ToString(record["LeavesCount"]);
                            HelperService.SelectValue(ddlStatus, record["Status"]);
                            pnlEdit.Visible = true;
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                gvLeaves.PageIndex = 0;
                BindData();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            try
            {
                txtSearch.Text = "";
                ddlDepartment.SelectedIndex = 0;
                gvLeaves.PageIndex = 0;
                BindData();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                HelperService.ExportCsv(Response, GetRecords(), "Department_Leaves");
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void Grid_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                GridView grid = (GridView)sender;
                grid.PageIndex = e.NewPageIndex;
                BindData();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void Grid_Sorting(object sender, GridViewSortEventArgs e)
        {
            try
            {
                HelperService.SortGrid((GridView)sender, e, ViewState);
                BindData();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }
        private DataTable GetRecords()
        {
            return sr.DepartmentLeaves(HelperService.SelectedId(ddlDepartment), null, txtSearch.Text.Trim());
        }


        protected void ddlSizegvLeaves_Changed(object sender, EventArgs e)
        {
            try
            {
                gvLeaves.PageSize = Convert.ToInt32(ddlSizegvLeaves.SelectedValue);
                gvLeaves.PageIndex = 0;
                BindData();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                HelperService.PrintTable(Response, GetRecords(), "Department Leaves");
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }
    }
}