using HRMS.Interface;
using HRMS.Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services.Description;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller.Employee

{
    public partial class SelectPayslipMonth : System.Web.UI.Page
    {
        private IService sr = new ServiceS();

        private int userId;

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);

            string sessionKey = HelperService.SessionKey("Employee");

            //if (Session[sessionKey] == null)
            //{
            //    Response.Redirect("~/Controller/AuthController.aspx");
            //    return;
            //}

            ViewStateUserKey = Session.SessionID;

            Response.Cache.SetNoStore();

            string email = Convert.ToString(Session[sessionKey]);

            DataTable user = sr.GetUser(email, "Employee");

            //if (user.Rows.Count == 0)
            //{
            //    Response.Redirect("~/Controller/AuthController.aspx");
            //    return;
            //}

            //userId = Convert.ToInt32(user.Rows[0]["UserId"]);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                try
                {
                    LoadDropdowns();

                    BindPayslips();
                }
                catch (Exception ex)
                {
                    ShowError(ex);
                }
            }
        }

        private void LoadDropdowns()
        {
            HelperService.FillMonths(ddlMonth, true);

            HelperService.FillYears(ddlYear, true);

            ddlMonth.Items[0].Text = "Select Month";

            ddlYear.Items[0].Text = "Select Year";
        }

        private void BindPayslips()
        {
            int? month = HelperService.SelectedId(ddlMonth);

            int? year = HelperService.SelectedId(ddlYear);

            DataTable dt = sr.PayslipList(
                userId,
                month,
                year,
                null,
                null,
                ""
            );

            gvPayslips.DataSource = dt;

            gvPayslips.DataBind();

            gvPayslips.Visible = dt.Rows.Count > 0;

            pnlEmpty.Visible = dt.Rows.Count == 0;
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                lblMessage.Visible = false;

                BindPayslips();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void ShowError(Exception ex)
        {
            lblMessage.Text = Server.HtmlEncode(ex.Message);

            lblMessage.CssClass = "alert alert-danger d-block";

            lblMessage.Visible = true;

            gvPayslips.Visible = false;

            pnlEmpty.Visible = false;
        }
    }
}