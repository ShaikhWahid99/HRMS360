using HRMS.Interface;
using HRMS.Models;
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

namespace HRMS.Controller.Admin
{
    public partial class ManageLeaveSettingA : System.Web.UI.Page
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

        }
        private void BindData()
        {
            HelperService.BindGrid(gvTypes, sr.GetLeaveTypes(), ViewState);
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
                ShowMessage(HelperService.Message(sr.SaveLeaveType(Convert.ToInt32(hfId.Value), txtName.Text.Trim(), ddlStatus.SelectedValue)));
                ClearForm();
                BindData();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                ClearForm();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        protected void gvTypes_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "Page" || e.CommandName == "Sort") return;
                int id;
                if (!int.TryParse(Convert.ToString(e.CommandArgument), out id)) return;
                DataTable data = sr.GetLeaveTypes();
                foreach (DataRow record in data.Rows)
                {
                    if (Convert.ToInt32(record["LeaveTypeId"]) != id) continue;
                    if (e.CommandName == "EditRecord")
                    {
                        hfId.Value = id.ToString();
                        txtName.Text = Convert.ToString(record["LeaveType"]);
                        HelperService.SelectValue(ddlStatus, record["Status"]);
                    }
                    else if (e.CommandName == "Toggle")
                    {
                        string status = Convert.ToString(record["Status"]) == "Active" ? "Inactive" : "Active";
                        ShowMessage(HelperService.Message(sr.SaveLeaveType(id, Convert.ToString(record["LeaveType"]), status)));
                        BindData();
                    }
                    else if (e.CommandName == "DeleteRecord")
                    {
                        ShowMessage(HelperService.Message(sr.DeleteLeaveType(id)));
                        ClearForm();
                        BindData();
                    }
                    break;
                }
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
                HelperService.ExportCsv(Response, sr.GetLeaveTypes(), "Leave_Types");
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
        private void ClearForm()
        {
            hfId.Value = "0";
            txtName.Text = "";
            ddlStatus.SelectedIndex = 0;
        }


        protected void ddlSizegvTypes_Changed(object sender, EventArgs e)
        {
            try
            {
                gvTypes.PageSize = Convert.ToInt32(ddlSizegvTypes.SelectedValue);
                gvTypes.PageIndex = 0;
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
                HelperService.PrintTable(Response, sr.GetLeaveTypes(), "Leave Types");
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }
    }
}