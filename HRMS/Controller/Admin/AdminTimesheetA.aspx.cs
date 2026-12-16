using HRMS.Interface;
using HRMS.Models;
using HRMS.Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Services.Description;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller.Admin
{
    public partial class AdminTimesheetA : System.Web.UI.Page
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
            HelperService.FillList(ddlProject, sr.GetProjects(), "ProjectId", "ProjectName", "All projects");
        }
        private void BindData()
        {
            HelperService.BindGrid(gvTimesheets, GetRecords(), ViewState);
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
        protected void btnApprove_Click(object sender, EventArgs e)
        {
            try
            {
                ShowMessage(HelperService.Message(sr.ReviewTimesheets(userId, "Admin", HelperService.SelectedIds(gvTimesheets), "Approved")));
                BindData();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void btnReject_Click(object sender, EventArgs e)
        {
            try
            {
                ShowMessage(HelperService.Message(sr.ReviewTimesheets(userId, "Admin", HelperService.SelectedIds(gvTimesheets), "Rejected")));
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
                gvTimesheets.PageIndex = 0;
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
                ddlStatus.SelectedIndex = ddlProject.SelectedIndex = ddlPeriod.SelectedIndex = 0;
                gvTimesheets.PageIndex = 0;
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
                HelperService.ExportCsv(Response, GetRecords(), "Timesheets");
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
            return sr.GetTimesheets(userId, "Admin", txtSearch.Text.Trim(), ddlStatus.SelectedValue, HelperService.SelectedId(ddlProject), ddlPeriod.SelectedValue);
        }


        protected void ddlSizegvTimesheets_Changed(object sender, EventArgs e)
        {
            try
            {
                gvTimesheets.PageSize = Convert.ToInt32(ddlSizegvTimesheets.SelectedValue);
                gvTimesheets.PageIndex = 0;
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
                HelperService.PrintTable(Response, GetRecords(), "Timesheets");
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }
//new added for profile 16/12/26
        //protected string GetProfileUrl(object imagePath)
        //{
        //    string path = Convert.ToString(imagePath);

        //    if (string.IsNullOrWhiteSpace(path))
        //    {
        //        return ResolveUrl("~/UploadPic_S/678a9e03-d4e0-4573-9ae6-2f642d6a29cf.png");
        //    }

        //    return ResolveUrl(path);
        //}
    }
}