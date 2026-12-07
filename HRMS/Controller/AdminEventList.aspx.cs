
using HRMS.Services;
using System;
using System.Data;
using System.Web.UI.WebControls;

namespace HRMS.Controller
{
    public partial class AdminEventList : System.Web.UI.Page
    {
        AEventService service = new AEventService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadEventTypes();

                gvEvents.PageSize = 5;

                BindEvents();
            }
        }

        // DISPLAY EVENTS WITH SEARCH AND PAGINATION
        private void BindEvents()
        {
            DataTable dt = service.GetAllEvents();

            // SEARCH BY TITLE
            string search = txtSearch.Text.Trim();

            if (search != "")
            {
                DataView dv = dt.DefaultView;

                dv.RowFilter = "Convert(Title, 'System.String') LIKE '%"
                    + search.Replace("'", "''") + "%'";

                dt = dv.ToTable();
            }

            // SET PAGE SIZE
            gvEvents.PageSize = Convert.ToInt32(ddlEntries.SelectedValue);

            // CHECK PAGE INDEX
            int totalPages = (int)Math.Ceiling(
                (double)dt.Rows.Count / gvEvents.PageSize);

            if (totalPages == 0)
                gvEvents.PageIndex = 0;
            else if (gvEvents.PageIndex >= totalPages)
                gvEvents.PageIndex = totalPages - 1;

            // BIND GRIDVIEW
            gvEvents.DataSource = dt;
            gvEvents.DataBind();

            // FOOTER RECORD COUNT
            int totalRecords = dt.Rows.Count;

            int start = totalRecords == 0
                ? 0
                : (gvEvents.PageIndex * gvEvents.PageSize) + 1;

            int end = Math.Min(
                (gvEvents.PageIndex + 1) * gvEvents.PageSize,
                totalRecords);

            lblRecordCount.Text =
                "Showing " + start + " to " + end +
                " of " + totalRecords + " entries";

            // PAGE NUMBER
            lblPageNumber.Text =
                (totalPages == 0 ? 0 : gvEvents.PageIndex + 1)
                + " / " + totalPages;

            btnPrevious.Enabled = gvEvents.PageIndex > 0;

            btnNext.Enabled =
                totalPages > 0 &&
                gvEvents.PageIndex < totalPages - 1;
        }

        // LOAD EVENT TYPES
        private void LoadEventTypes()
        {
            DataTable dt = service.GetEventTypes();

            ddlEventType.DataSource = dt;
            ddlEventType.DataTextField = "Name";
            ddlEventType.DataValueField = "Id";
            ddlEventType.DataBind();

            ddlEventType.Items.Insert(
                0, new ListItem("Select Event Type", "")
            );
        }

        // OPEN ADD POPUP
        protected void btnAddHoliday_Click(object sender, EventArgs e)
        {
            ClearPopup();

            lblPopupTitle.Text = "Add New Event";
            btnSave.Text = "Add Event";

            pnlAddEvent.Visible = true;
        }

        // SAVE OR UPDATE EVENT
        protected void btnSave_Click(object sender, EventArgs e)
        {
            int typeId;

            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                lblMessage.Text = "Please enter Event Title";
                pnlAddEvent.Visible = true;
                return;
            }

            if (!int.TryParse(ddlEventType.SelectedValue, out typeId))
            {
                lblMessage.Text = "Please select Event Type";
                pnlAddEvent.Visible = true;
                return;
            }

            DateTime eventDate;

            if (!DateTime.TryParse(txtDate.Text, out eventDate))
            {
                lblMessage.Text = "Please select Event Date";
                pnlAddEvent.Visible = true;
                return;
            }

            string result;

            // UPDATE
            if (!string.IsNullOrEmpty(hfEventId.Value))
            {
                int id = Convert.ToInt32(hfEventId.Value);

                result = service.UpdateEvent(
                    id,
                    txtTitle.Text.Trim(),
                    eventDate,
                    typeId
                );
            }
            // INSERT
            else
            {
                result = service.AddEvent(
                    txtTitle.Text.Trim(),
                    eventDate,
                    typeId
                );
            }

            pnlAddEvent.Visible = false;

            ClearPopup();

            gvEvents.PageIndex = 0;

            BindEvents();
        }

        // EDIT AND DELETE
        protected void gvEvents_RowCommand(
            object sender, GridViewCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditEvent")
            {
                EditEvent(id);
            }
            else if (e.CommandName == "DeleteEvent")
            {
                service.DeleteEvent(id);

                BindEvents();
            }
        }

        // EDIT EVENT
        private void EditEvent(int id)
        {
            DataTable dt = service.GetEventById(id);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];

                hfEventId.Value = dr["Id"].ToString();

                txtTitle.Text = dr["Title"].ToString();

                txtDate.Text =
                    Convert.ToDateTime(dr["Date"])
                    .ToString("yyyy-MM-dd");

                LoadEventTypes();

                ddlEventType.SelectedValue =
                    dr["EventTypeId"].ToString();

                lblPopupTitle.Text = "Update Event";

                btnSave.Text = "Update Event";

                pnlAddEvent.Visible = true;
            }
        }

        // SEARCH
        protected void txtSearch_TextChanged(object sender, EventArgs e)
        {
            gvEvents.PageIndex = 0;

            BindEvents();
        }

        // CHANGE ENTRIES
        protected void ddlEntries_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            gvEvents.PageIndex = 0;

            BindEvents();
        }

        // GRIDVIEW PAGE CHANGE
        protected void gvEvents_PageIndexChanging(
            object sender, GridViewPageEventArgs e)
        {
            gvEvents.PageIndex = e.NewPageIndex;

            BindEvents();
        }

        // PREVIOUS
        protected void btnPrevious_Click(object sender, EventArgs e)
        {
            if (gvEvents.PageIndex > 0)
            {
                gvEvents.PageIndex--;
            }

            BindEvents();
        }

        // NEXT
        protected void btnNext_Click(object sender, EventArgs e)
        {
            gvEvents.PageIndex++;

            BindEvents();
        }

        // CLOSE POPUP
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            pnlAddEvent.Visible = false;

            ClearPopup();
        }

        // CLEAR POPUP
        private void ClearPopup()
        {
            hfEventId.Value = "";

            txtTitle.Text = "";

            txtDate.Text = "";

            if (ddlEventType.Items.Count > 0)
            {
                ddlEventType.SelectedIndex = 0;
            }

            lblMessage.Text = "";
        }
    }
}
