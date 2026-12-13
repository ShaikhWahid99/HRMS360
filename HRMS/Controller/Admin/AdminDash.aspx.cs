using System;
using System.Collections.Generic;
using System.Web.Script.Serialization;
using HRMS.Interface;
using HRMS.Models;
using HRMS.Services;

namespace HRMS.Controller
{
    public partial class AdminHome : System.Web.UI.Page
    {
        IAdminDashService service = new AdminDashService();

        // These values are written into the page's chart script (see AdminDash.aspx)
        protected string DeptLabelsJson = "[]";
        protected string DeptValuesJson = "[]";
        protected string AttendanceJson = "[0,0,0]";
        protected string TaskJson = "[0,0,0,0]";

        // Widths of the Employee Status colour bar
        protected int AdminPct = 0;
        protected int ManagerPct = 0;
        protected int EmployeePct = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDashboard();
            }
        }

        private void LoadDashboard()
        {
            int totalEmployees = service.GetTotalEmployees();
            DashCounts c = service.GetCounts();

            // Welcome line
            lblPendingLeaves.Text = c.PendingLeaves.ToString();

            // Top widgets
            lblAttendanceWidget.Text = c.PresentToday + "/" + totalEmployees;
            lblProjectsWidget.Text = c.TotalProjects.ToString();
            lblTasksWidget.Text = c.CompletedTasks + "/" + c.TotalTasks;
            lblPayslips.Text = c.PayslipsThisMonth.ToString();

            // Employee Status card: counts per role
            lblTotalEmployees.Text = totalEmployees.ToString();
            AdminPct = Percent(c.AdminCount, totalEmployees);
            ManagerPct = Percent(c.ManagerCount, totalEmployees);
            EmployeePct = Percent(c.EmployeeCount, totalEmployees);
            lblAdminCount.Text = c.AdminCount.ToString();
            lblManagerCount.Text = c.ManagerCount.ToString();
            lblEmployeeCount.Text = c.EmployeeCount.ToString();
            lblAdminPct.Text = AdminPct + "%";
            lblManagerPct.Text = ManagerPct + "%";
            lblEmployeePct.Text = EmployeePct + "%";

            TopPerformer top = service.GetTopPerformer();
            if (top == null)
            {
                pnlTopPerformer.Visible = false;
            }
            else
            {
                lblTopName.Text = top.Name;
                lblTopDesignation.Text = top.Designation;
                lblTopPct.Text = top.Percent.ToString();
            }

            // Attendance Overview card
            lblAttTotal.Text = c.TotalAttendance.ToString();
            lblPresentPct.Text = Percent(c.PresentToday, c.TotalAttendance) + "%";
            lblLatePct.Text = Percent(c.LateToday, c.TotalAttendance) + "%";
            lblAbsentPct.Text = Percent(c.AbsentToday, c.TotalAttendance) + "%";
            lblAbsentCount.Text = c.AbsentToday.ToString();

            // Tasks Statistics card
            lblTaskCenter.Text = c.CompletedTasks + "/" + c.TotalTasks;
            lblOngoingPct.Text = Percent(c.OngoingTasks, c.TotalTasks) + "%";
            lblOnHoldPct.Text = Percent(c.OnHoldTasks, c.TotalTasks) + "%";
            lblPendingPct.Text = Percent(c.PendingTasks, c.TotalTasks) + "%";
            lblCompletedPct.Text = Percent(c.CompletedTasks, c.TotalTasks) + "%";

            // Projects card
            rptProjects.DataSource = service.GetProjects();
            rptProjects.DataBind();

            // Employees card
            rptEmployees.DataSource = service.GetRecentEmployees();
            rptEmployees.DataBind();

            // Birthdays: today
            List<DashEmployee> today = service.GetBirthdays(0);
            rptBirthToday.DataSource = today;
            rptBirthToday.DataBind();
            lblNoToday.Visible = (today.Count == 0);

            // Birthdays: tomorrow
            List<DashEmployee> tomorrow = service.GetBirthdays(1);
            rptBirthTomorrow.DataSource = tomorrow;
            rptBirthTomorrow.DataBind();
            lblNoTomorrow.Visible = (tomorrow.Count == 0);

            // Employees By Department chart data
            List<DeptCount> depts = service.GetEmployeesByDepartment();
            List<string> deptNames = new List<string>();
            List<int> deptTotals = new List<int>();
            foreach (DeptCount d in depts)
            {
                deptNames.Add(d.DepartmentName);
                deptTotals.Add(d.Count);
            }
            JavaScriptSerializer js = new JavaScriptSerializer();
            DeptLabelsJson = js.Serialize(deptNames);
            DeptValuesJson = js.Serialize(deptTotals);
            lblDeptNote.Text = totalEmployees + " employees across " + depts.Count + " departments";

            // Chart data for the two donuts: Late, Present, Absent / In Progress, On Hold, Completed, Pending
            AttendanceJson = "[" + c.LateToday + "," + c.PresentToday + "," + c.AbsentToday + "]";
            TaskJson = "[" + c.OngoingTasks + "," + c.OnHoldTasks + "," + c.CompletedTasks + "," + c.PendingTasks + "]";
        }

        // part * 100 / total, and 0 when total is 0 (avoids divide by zero)
        private int Percent(int part, int total)
        {
            if (total == 0)
            {
                return 0;
            }
            return part * 100 / total;
        }
    }
}