using HRMS.Interface;
using HRMS.Services;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services.Description;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller.Manager
{
    public partial class ViewLeaveRequestsM : System.Web.UI.Page
    {
        private IService sr;
        private int userId;
        private string employeeName;
        private string email;

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            string role = "Manager";
            //string sessionKey = HelperService.SessionKey(role);
           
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
            HelperService.FillList(ddlType, sr.GetLeaveTypes(), "LeaveTypeId", "LeaveType", "All leave types");
        }
        private void BindData()
        {
            HelperService.BindGrid(gvRequests, GetRecords(), ViewState);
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
        protected void gvRequests_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "Page" || e.CommandName == "Sort") return;
                int id;
                if (!int.TryParse(Convert.ToString(e.CommandArgument), out id)) return;
                if (e.CommandName == "ApproveRecord")
                    ShowMessage(HelperService.Message(sr.ReviewLeave(userId, id, "Approved")));
                else if (e.CommandName == "RejectRecord")
                    ShowMessage(HelperService.Message(sr.ReviewLeave(userId, id, "Rejected")));
                BindData();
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
                gvRequests.PageIndex = 0;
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
                txtSearch.Text = txtStart.Text = txtEnd.Text = "";
                ddlStatus.SelectedIndex = ddlType.SelectedIndex = 0;
                gvRequests.PageIndex = 0;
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
                HelperService.ExportCsv(Response, GetRecords(), "Leave_Requests");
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
            HelperService.CheckDateRange(txtStart, txtEnd);
            return sr.LeaveRequests(userId, "Manager", HelperService.SelectedId(ddlType), ddlStatus.SelectedValue, txtSearch.Text.Trim(), HelperService.DateValue(txtStart), HelperService.DateValue(txtEnd));
        }


        protected void ddlSizegvRequests_Changed(object sender, EventArgs e)
        {
            try
            {
                gvRequests.PageSize = Convert.ToInt32(ddlSizegvRequests.SelectedValue);
                gvRequests.PageIndex = 0;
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
                HelperService.PrintTable(Response, GetRecords(), "Leave Requests");
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }


    }
}