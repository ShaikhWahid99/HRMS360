using HRMS.Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS.Controller.Employee
{
    public partial class EMEvent : System.Web.UI.Page
    {
        AEventService service = new AEventService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ViewState["CurrentMonth"] =
                    new DateTime(
                        DateTime.Today.Year,
                        DateTime.Today.Month,
                        1);

                BindEventTypes();
                BindAll();
            }
        }

        // CURRENT MONTH
        private DateTime CurrentMonth
        {
            get
            {
                if (ViewState["CurrentMonth"] == null)
                {
                    return new DateTime(
                        DateTime.Today.Year,
                        DateTime.Today.Month,
                        1);
                }

                return (DateTime)ViewState["CurrentMonth"];
            }

            set
            {
                ViewState["CurrentMonth"] = value;
            }
        }

        // LOAD EXISTING EVENT TYPES
        private void BindEventTypes()
        {
            DataTable dt = service.GetEventTypes();

            ddlEventType.DataSource = dt;
            ddlEventType.DataTextField = "Name";
            ddlEventType.DataValueField = "Id";
            ddlEventType.DataBind();

            ddlEventType.Items.Insert(
                0,
                new ListItem("Select Event Type", "0"));
        }

        // BIND CALENDAR AND UPCOMING EVENTS
        private void BindAll()
        {
            BindCalendar();
            BindUpcomingEvents();
        }

        // CALENDAR
        private void BindCalendar()
        {
            DataTable dt = service.GetAllEvents();

            lblMonth.Text = CurrentMonth.ToString("MMMM yyyy");

            StringBuilder html = new StringBuilder();

            html.Append("<table class='calendar-table'>");
            html.Append("<thead><tr>");

            string[] days =
            {
                "Sun", "Mon", "Tue", "Wed",
                "Thu", "Fri", "Sat"
            };

            foreach (string day in days)
            {
                html.Append("<th>" + day + "</th>");
            }

            html.Append("</tr></thead><tbody>");

            DateTime firstDay = CurrentMonth;

            int startDay = (int)firstDay.DayOfWeek;

            DateTime startDate =
                firstDay.AddDays(-startDay);

            // DISPLAY 6 WEEKS
            for (int week = 0; week < 6; week++)
            {
                html.Append("<tr>");

                for (int day = 0; day < 7; day++)
                {
                    DateTime currentDate =
                        startDate.AddDays((week * 7) + day);

                    string cellClass = "";

                    if (currentDate.Month != CurrentMonth.Month)
                    {
                        cellClass = "other-month";
                    }

                    if (currentDate.Date == DateTime.Today)
                    {
                        cellClass += " today-cell";
                    }

                    html.Append("<td class='" + cellClass + "'>");

                    html.Append("<div class='day-number'>");
                    html.Append(currentDate.Day);
                    html.Append("</div>");

                    // DISPLAY EVENTS
                    foreach (DataRow row in dt.Rows)
                    {
                        DateTime eventDate =
                            Convert.ToDateTime(row["Date"]);

                        if (eventDate.Date == currentDate.Date)
                        {
                            string title =
                                HttpUtility.HtmlEncode(
                                    Convert.ToString(row["Title"]));

                            string color =
                                Convert.ToString(row["Color"]);

                            if (!Regex.IsMatch(
                                color,
                                @"^#[0-9a-fA-F]{6}$"))
                            {
                                color = "#6f42c1";
                            }

                            html.Append(
                                "<div class='event-item' style='background-color:"
                                + color + ";'>"
                                + title +
                                "</div>");
                        }
                    }

                    html.Append("</td>");
                }

                html.Append("</tr>");
            }

            html.Append("</tbody></table>");

            litCalendar.Text = html.ToString();
        }

        // UPCOMING EVENTS
        private void BindUpcomingEvents()
        {
            DataTable dt = service.GetAllEvents();

            DataView dv = dt.DefaultView;

            dv.RowFilter =
                "[Date] >= #" +
                DateTime.Today.ToString("MM/dd/yyyy") +
                "#";

            dv.Sort = "[Date] ASC";

            StringBuilder html = new StringBuilder();

            int count = 0;

            foreach (DataRowView row in dv)
            {
                if (count == 10)
                {
                    break;
                }

                string title =
                    HttpUtility.HtmlEncode(
                        Convert.ToString(row["Title"]));

                string date =
                    Convert.ToDateTime(row["Date"])
                    .ToString("dd MMM yyyy");

                string color =
                    Convert.ToString(row["Color"]);

                if (!Regex.IsMatch(
                    color,
                    @"^#[0-9a-fA-F]{6}$"))
                {
                    color = "#6f42c1";
                }

                html.Append(
                    "<div class='event-card' style='border-left:4px solid "
                    + color + ";'>");

                html.Append("<h5>" + title + "</h5>");

                html.Append(
                    "<div class='event-date'>"
                    + date +
                    "</div>");

                html.Append("</div>");

                count++;
            }

            if (count == 0)
            {
                html.Append(
                    "<p class='text-center text-muted p-4'>No upcoming events</p>");
            }

            litUpcomingEvents.Text = html.ToString();
        }

        // PREVIOUS MONTH
        protected void btnPrevious_Click(object sender, EventArgs e)
        {
            CurrentMonth = CurrentMonth.AddMonths(-1);

            BindCalendar();
        }

        // NEXT MONTH
        protected void btnNext_Click(object sender, EventArgs e)
        {
            CurrentMonth = CurrentMonth.AddMonths(1);

            BindCalendar();
        }

        // TODAY
        protected void btnToday_Click(object sender, EventArgs e)
        {
            CurrentMonth = new DateTime(
                DateTime.Today.Year,
                DateTime.Today.Month,
                1);

            BindCalendar();
        }

        // OPEN ADD EVENT FORM
        protected void btnAddEvent_Click(object sender, EventArgs e)
        {
            txtTitle.Text = "";
            txtDate.Text = "";
            lblMessage.Text = "";

            // LOAD EXISTING EVENT TYPES
            BindEventTypes();

            pnlAddEvent.Visible = true;
        }

        // CLOSE ADD EVENT FORM
        protected void btnClose_Click(object sender, EventArgs e)
        {
            pnlAddEvent.Visible = false;
        }

        // SAVE EVENT
        protected void btnSaveEvent_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                ShowError("Please enter event title.");
                return;
            }

            DateTime eventDate;

            if (!DateTime.TryParseExact(
                txtDate.Text,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out eventDate))
            {
                ShowError("Please select valid event date.");
                return;
            }

            if (ddlEventType.SelectedValue == "0")
            {
                ShowError("Please select Event Type.");
                return;
            }

            try
            {
                int eventTypeId =
                    Convert.ToInt32(
                        ddlEventType.SelectedValue);

                // INSERT EVENT WITH SELECTED EVENT TYPE
                service.AddEvent(
                    txtTitle.Text.Trim(),
                    eventDate,
                    eventTypeId);

                pnlAddEvent.Visible = false;

                // SHOW EVENT MONTH
                CurrentMonth = new DateTime(
                    eventDate.Year,
                    eventDate.Month,
                    1);

                BindAll();

                ClientScript.RegisterStartupScript(
                    this.GetType(),
                    "success",
                    "alert('Event Added Successfully!');",
                    true);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        // DISPLAY ERROR
        private void ShowError(string message)
        {
            lblMessage.Text = message;

            lblMessage.CssClass =
                "text-danger d-block mb-3";

            pnlAddEvent.Visible = true;
        }
    }
}
