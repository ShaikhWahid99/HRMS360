using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI.WebControls;
using HRMS.Interface;
using HRMS.Models;
using HRMS.Services;

namespace HRMS.Controller.Employee
{
    public partial class EmployeeDash : System.Web.UI.Page
    {
        IEmpDashService service = new EmpDashService();

        // Used by the circle progress in the Attendance card
        protected int TodayPct = 0;

        // Data for the leaves donut: On time, Late, Absent
        protected string LeaveDonutJson = "[0,0,0]";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDashboard();
            }
        }

        private void LoadDashboard()
        {
            string email = Convert.ToString(Session["UserName"]);
            EmpDashData d = service.GetDashboard(email);

            // Not logged in (or user not found): go to login
            if (d.UserId == 0)
            {
                Response.Redirect("~/Controller/AuthController.aspx");
                return;
            }
            ViewState["UserId"] = d.UserId;

            // Banner: latest leave request
            if (d.LatestLeaveDate == "")
            {
                pnlBanner.Visible = false;
            }
            else
            {
                pnlBanner.Visible = true;
                lblBanner.Text = "Your leave request starting " + d.LatestLeaveDate + " is " + d.LatestLeaveStatus + ".";
            }

            // Profile card
            if (d.ProfilePicture == "")
            {
                imgProfile.Src = ResolveUrl("~/Controller/assets/img/users/user-01.jpg");
            }
            else
            {
                imgProfile.Src = ResolveUrl("~/" + d.ProfilePicture);
            }
            lblName.Text = d.FullName;
            lblDesignation.Text = d.Designation;
            lblDepartment.Text = d.Department;
            lblPhone.Text = d.Phone;
            lblEmail.Text = d.Email;
            lblManager.Text = d.Manager;
            lblJoined.Text = d.Joined;

            // Leave Details (left card)
            lblOnTime.Text = d.OnTimeDays.ToString();
            lblLate.Text = d.LateDays.ToString();
            lblAbsent.Text = d.AbsentDays.ToString();
            LeaveDonutJson = "[" + d.OnTimeDays + "," + d.LateDays + "," + d.AbsentDays + "]";

            // Leave Details (right card)
            lblTotalLeaves.Text = d.TotalLeaves.ToString();
            lblTaken.Text = d.LeavesTaken.ToString();
            lblRequest.Text = d.PendingLeaves.ToString();
            lblAbsent2.Text = d.AbsentDays.ToString();
            lblWorked.Text = d.WorkedDays.ToString();

            // Attendance card
            lblNow.Text = DateTime.Now.ToString("hh:mm tt, dd MMM yyyy");
            lblTotalHours.Text = d.TodayHours.ToString("0.0") + " h";
            lblProduction.Text = d.TodayProduction.ToString("0.0");
            lblPunchIn.Text = d.PunchIn;

            // Punch button: 0 = not punched in, 1 = punched in, 2 = done for today
            ViewState["PunchState"] = d.PunchState;
            // Button by state: 0 = Punch In, 1 = Lunch In, 2 = Lunch Out, 3 = Punch Out, 4 = done
            btnPunch.Enabled = true;
            if (d.PunchState == 0)
            {
                btnPunch.Text = "Punch In";
                btnPunch.CssClass = "btn btn-primary w-100";
            }
            else if (d.PunchState == 1)
            {
                btnPunch.Text = "Lunch In";
                btnPunch.CssClass = "btn btn-warning w-100";
            }
            else if (d.PunchState == 2)
            {
                btnPunch.Text = "Lunch Out";
                btnPunch.CssClass = "btn btn-info w-100";
            }
            else if (d.PunchState == 3)
            {
                btnPunch.Text = "Punch Out";
                btnPunch.CssClass = "btn btn-danger w-100";
            }
            else
            {
                btnPunch.Text = "Done for today";
                btnPunch.CssClass = "btn btn-secondary w-100";
                btnPunch.Enabled = false;
            }

            TodayPct = (int)(d.TodayHours * 100 / 9);
            if (TodayPct > 100)
            {
                TodayPct = 100;
            }

            // Hour cards
            lblToday.Text = d.TodayHours.ToString("0.0");
            lblWeek.Text = d.WeekHours.ToString("0.0");
            lblMonth.Text = d.MonthHours.ToString("0.0");
            lblOvertime.Text = d.OvertimeMonth.ToString("0.0");

            // Working hours card (today)
            lblWork.Text = d.TodayHours.ToString("0.0") + " h";
            lblProductive.Text = d.TodayProduction.ToString("0.0") + " h";
            lblBreak.Text = d.TodayBreak.ToString("0.0") + " h";
            lblOT.Text = d.TodayOvertime.ToString("0.0") + " h";

            // Performance
            lblPerformance.Text = d.PerformancePct.ToString();

            // Projects card
            List<DashProject> projects = service.GetMyProjects(d.UserId);
            rptMyProjects.DataSource = projects;
            rptMyProjects.DataBind();
            lblNoProjects.Visible = (projects.Count == 0);

            // Tasks card
            List<DashTask> tasks = service.GetMyTasks(d.UserId);
            rptMyTasks.DataSource = tasks;
            rptMyTasks.DataBind();
            lblNoTasks.Visible = (tasks.Count == 0);

            // Team birthday card
            List<DashEmployee> birthdays = service.GetTeamBirthdays(d.UserId);
            rptTeamBirthday.DataSource = birthdays;
            rptTeamBirthday.DataBind();
            lblNoBirthday.Visible = (birthdays.Count == 0);

            // Team members card
            rptTeam.DataSource = service.GetTeamMembers(d.UserId);
            rptTeam.DataBind();

            // Leave type dropdown in the Apply Leave modal
            ddlLeaveType.Items.Clear();
            ddlLeaveType.Items.Add(new ListItem("Select", ""));
            List<LeaveTypeItem> types = service.GetLeaveTypes();
            foreach (LeaveTypeItem t in types)
            {
                ddlLeaveType.Items.Add(new ListItem(t.Name, t.Id.ToString()));
            }
        }

        // Apply Leave modal: Apply button
        protected void btnApplyLeave_Click(object sender, EventArgs e)
        {
            int userId = Convert.ToInt32(ViewState["UserId"]);

            if (ddlLeaveType.SelectedValue == "")
            {
                ShowMessage("Please select a leave type.", false);
                return;
            }

            DateTime fromDate;
            DateTime toDate;
            bool okFrom = DateTime.TryParseExact(txtFrom.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out fromDate);
            bool okTo = DateTime.TryParseExact(txtTo.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out toDate);
            if (!okFrom || !okTo)
            {
                ShowMessage("Please choose both From and To dates.", false);
                return;
            }
            if (toDate < fromDate)
            {
                ShowMessage("The To date cannot be before the From date.", false);
                return;
            }
            if (txtReason.Text.Trim() == "")
            {
                ShowMessage("Please enter a reason.", false);
                return;
            }

            int leaveTypeId = Convert.ToInt32(ddlLeaveType.SelectedValue);
            int days = (toDate - fromDate).Days + 1;

            // Check the balance (-1 means no balance row, so no limit)
            int remaining = service.GetRemainingLeaves(userId, leaveTypeId);
            if (remaining >= 0 && days > remaining)
            {
                ShowMessage("You only have " + remaining + " day(s) left for this leave type.", false);
                return;
            }

            service.AddLeave(userId, leaveTypeId, fromDate, toDate, days, txtReason.Text.Trim());

            txtFrom.Text = "";
            txtTo.Text = "";
            txtReason.Text = "";
            ShowMessage("Leave request submitted for " + days + " day(s).", true);
            LoadDashboard();
        }

        // Punch In / Punch Out button
        // One button: Punch In -> Lunch In -> Lunch Out -> Punch Out
        protected void btnPunch_Click(object sender, EventArgs e)
        {
            int userId = Convert.ToInt32(ViewState["UserId"]);
            int state = Convert.ToInt32(ViewState["PunchState"]);
            string time = DateTime.Now.ToString("hh:mm tt");

            if (state == 0)
            {
                service.PunchIn(userId);
                ShowMessage("Punched in at " + time + ".", true);
            }
            else if (state == 1)
            {
                service.LunchIn(userId);
                ShowMessage("Lunch started at " + time + ".", true);
            }
            else if (state == 2)
            {
                service.LunchOut(userId);
                ShowMessage("Lunch ended at " + time + ".", true);
            }
            else if (state == 3)
            {
                service.PunchOut(userId);
                ShowMessage("Punched out at " + time + ".", true);
            }
            LoadDashboard();
        }

        private void ShowMessage(string text, bool success)
        {
            lblMessage.Text = text;
            lblMessage.CssClass = success ? "alert alert-success d-block" : "alert alert-danger d-block";
            lblMessage.Visible = true;
        }
    }
}