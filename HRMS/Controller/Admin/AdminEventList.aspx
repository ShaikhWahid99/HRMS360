
<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/Admin.Master"
    AutoEventWireup="true"
    CodeBehind="AdminEventList.aspx.cs"
    Inherits="HRMS.Controller.AdminEventList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

<style>
    .event-page {
        padding: 25px;
        background: #f8f9fa;
        min-height: 85vh;
    }

    .page-heading {
        display: flex;
        justify-content: space-between;
        align-items: center;
        margin-bottom: 30px;
    }

    .page-heading h2 {
        color: #26364a;
        font-weight: 600;
    }

    .add-event-btn {
        background: #f36b21;
        color: white;
        border: none;
        padding: 13px 25px;
        border-radius: 7px;
        font-size: 16px;
        font-weight: 600;
        cursor: pointer;
    }

    .add-event-btn:hover,
    .save-btn:hover {
        background: #df5914;
        color: white;
    }

    .event-card {
        background: white;
        border: 1px solid #ddd;
        border-radius: 7px;
        box-shadow: 0 2px 5px rgba(0,0,0,.06);
    }

    .event-card-header {
        padding: 20px 25px;
        border-bottom: 1px solid #ddd;
        font-size: 20px;
        font-weight: 600;
        color: #26364a;
    }

    .event-card-body {
        padding: 25px;
    }

    /* Search and entries */

    .table-controls {
        display: flex;
        justify-content: space-between;
        align-items: center;
        margin-bottom: 18px;
        flex-wrap: wrap;
        gap: 15px;
        color: #68717b;
    }

    .table-controls select,
    .table-controls input {
        height: 40px;
        border: 1px solid #ccc;
        border-radius: 5px;
        padding: 6px 12px;
        background: white;
    }

    .table-controls input {
        width: 210px;
    }

    /* GridView */

    .event-table {
        width: 100%;
        border-collapse: collapse;
    }

    .event-table th {
        background: #e5e6ea;
        color: #26364a;
        padding: 15px;
        text-align: left;
        border-bottom: 1px solid #ccc;
    }

    .event-table td {
        padding: 13px 15px;
        border-bottom: 1px solid #ddd;
        color: #68717b;
    }

    .event-table tr:hover {
        background: #f8f9fa;
    }

    .status-active {
        background: #04c46a;
        color: white;
        padding: 5px 12px;
        border-radius: 5px;
        display: inline-block;
    }

    .status-inactive {
        background: #dc3545;
        color: white;
        padding: 5px 12px;
        border-radius: 5px;
        display: inline-block;
    }

    /* Action buttons */

    .action-btn {
        border: none;
        background: transparent;
        cursor: pointer;
        font-size: 18px;
        margin-right: 12px;
        text-decoration: none;
    }

    .edit-btn {
        color: #26364a;
    }

    .delete-btn {
        color: #26364a;
    }

    /* Footer */

    .table-footer {
        display: flex;
        justify-content: space-between;
        align-items: center;
        margin-top: 20px;
        flex-wrap: wrap;
        gap: 12px;
        color: #68717b;
    }

    .pagination-btn {
        padding: 9px 15px;
        border: 1px solid #ddd;
        background: white;
        color: #26364a;
        cursor: pointer;
        border-radius: 4px;
        margin-left: 4px;
    }

    .pagination-btn:hover {
        background: #f36b21;
        color: white;
    }

    .pagination-current {
        display: inline-block;
        padding: 9px 14px;
        background: #e9f2ff;
        color: #0d6efd;
        border: 1px solid #b6d4fe;
        border-radius: 4px;
    }

    /* Popup */

    .popup-overlay {
        position: fixed;
        top: 0;
        left: 0;
        width: 100%;
        height: 100%;
        background: rgba(0,0,0,.48);
        z-index: 99999;
        display: flex;
        justify-content: center;
        align-items: flex-start;
        padding: 42px 15px;
        overflow-y: auto;
    }

    .popup-box {
        width: 625px;
        max-width: 100%;
        background: white;
        border-radius: 7px;
        box-shadow: 0 5px 20px rgba(0,0,0,.2);
    }

    .popup-header {
        padding: 22px 20px;
        border-bottom: 1px solid #ddd;
        display: flex;
        justify-content: space-between;
        align-items: center;
    }

    .popup-header h3 {
        font-size: 25px;
        font-weight: 600;
        color: #26364a;
        margin: 0;
    }

    .close-btn {
        background: transparent;
        border: none;
        font-size: 30px;
        cursor: pointer;
        color: black;
    }

    .popup-body {
        padding: 22px 21px;
    }

    .form-label-custom {
        display: block;
        font-size: 16px;
        font-weight: 600;
        color: #26364a;
        margin-bottom: 10px;
    }

    .form-control-custom {
        width: 100%;
        height: 47px;
        border: 1px solid #ddd;
        border-radius: 6px;
        padding: 10px 12px;
        margin-bottom: 22px;
        font-size: 16px;
        background: white;
    }

    .save-btn {
        background: #f36b21;
        color: white;
        border: none;
        padding: 12px 18px;
        border-radius: 6px;
        font-size: 16px;
        font-weight: 600;
        cursor: pointer;
    }

    .cancel-btn {
        background: #6c757d;
        color: white;
        border: none;
        padding: 12px 18px;
        border-radius: 6px;
        margin-left: 8px;
        cursor: pointer;
    }

    @media(max-width:768px) {
        .page-heading {
            flex-wrap: wrap;
            gap: 15px;
        }

        .table-controls,
        .table-footer {
            flex-direction: column;
            align-items: flex-start;
        }

        .event-card-body {
            overflow-x: auto;
        }
    }
</style>

</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<div class="event-page">

    <!-- PAGE HEADING -->

    <div class="page-heading">

        <div>
            <h2>Holidays</h2>
            <span>⌂ &nbsp; / &nbsp; Event &nbsp; / &nbsp; Holidays List</span>
        </div>

        <asp:Button ID="btnAddHoliday"
            runat="server"
            Text="⊕ Add Holiday"
            CssClass="add-event-btn"
            CausesValidation="false"
            OnClick="btnAddHoliday_Click" />

    </div>


    <!-- EVENT CARD -->

    <div class="event-card">

        <div class="event-card-header">
            Holidays Details
        </div>

        <div class="event-card-body">

            <!-- SHOW ENTRIES AND SEARCH -->

            <div class="table-controls">

                <div>
                    Show

                    <asp:DropDownList ID="ddlEntries"
                        runat="server"
                        AutoPostBack="true"
                        OnSelectedIndexChanged="ddlEntries_SelectedIndexChanged">

                        <asp:ListItem Text="5" Value="5" Selected="True" />
                        <asp:ListItem Text="10" Value="10" />
                        <asp:ListItem Text="25" Value="25" />
                        <asp:ListItem Text="50" Value="50" />

                    </asp:DropDownList>

                    entries
                </div>

                <div>
                    Search:

                    <asp:TextBox ID="txtSearch"
                        runat="server"
                        placeholder="Search holidays..."
                        AutoPostBack="true"
                        OnTextChanged="txtSearch_TextChanged">
                    </asp:TextBox>

                </div>

            </div>


            <!-- GRIDVIEW -->

            <div class="table-responsive">

                <asp:GridView ID="gvEvents"
                    runat="server"
                    AutoGenerateColumns="False"
                    DataKeyNames="Id"
                    CssClass="event-table"
                    GridLines="None"
                    Width="100%"
                    AllowPaging="True"
                    PageSize="5"
                    OnPageIndexChanging="gvEvents_PageIndexChanging"
                    OnRowCommand="gvEvents_RowCommand">

                    <Columns>

                        <asp:BoundField
                            DataField="Id"
                            HeaderText="ID" />

                        <asp:BoundField
                            DataField="Title"
                            HeaderText="Title" />

                        <asp:TemplateField HeaderText="Status">

                            <ItemTemplate>

                                <span class='<%# Convert.ToString(Eval("Status")).ToLower() == "active" ? "status-active" : "status-inactive" %>'>
                                    <%# Eval("Status") %>
                                </span>

                            </ItemTemplate>

                        </asp:TemplateField>

                        <asp:BoundField
                            DataField="Date"
                            HeaderText="Date"
                            DataFormatString="{0:yyyy-MM-dd}" />

                        <asp:TemplateField HeaderText="Action">

                            <ItemTemplate>

                                <asp:LinkButton ID="btnEdit"
                                    runat="server"
                                    CssClass="action-btn edit-btn"
                                    CommandName="EditEvent"
                                    CommandArgument='<%# Eval("Id") %>'
                                    CausesValidation="false"
                                    ToolTip="Edit">

                                    <i class="fa fa-pencil"></i>

                                </asp:LinkButton>

                                <asp:LinkButton ID="btnDelete"
                                    runat="server"
                                    CssClass="action-btn delete-btn"
                                    CommandName="DeleteEvent"
                                    CommandArgument='<%# Eval("Id") %>'
                                    CausesValidation="false"
                                    ToolTip="Delete"
                                    OnClientClick="return confirm('Are you sure you want to delete this event?');">

                                    <i class="fa fa-trash"></i>

                                </asp:LinkButton>

                            </ItemTemplate>

                        </asp:TemplateField>

                    </Columns>

                    <PagerSettings Visible="False" />

                </asp:GridView>

            </div>


            <!-- FOOTER -->

            <div class="table-footer">

                <asp:Label ID="lblRecordCount"
                    runat="server">
                </asp:Label>

                <div>

                    <asp:Button ID="btnPrevious"
                        runat="server"
                        Text="Previous"
                        CssClass="pagination-btn"
                        CausesValidation="false"
                        OnClick="btnPrevious_Click" />

                    <asp:Label ID="lblPageNumber"
                        runat="server"
                        CssClass="pagination-current">
                    </asp:Label>

                    <asp:Button ID="btnNext"
                        runat="server"
                        Text="Next"
                        CssClass="pagination-btn"
                        CausesValidation="false"
                        OnClick="btnNext_Click" />

                </div>

            </div>

        </div>

    </div>

</div>


<!-- ADD / UPDATE EVENT POPUP -->

<asp:Panel ID="pnlAddEvent"
    runat="server"
    Visible="false"
    CssClass="popup-overlay">

    <div class="popup-box">

        <div class="popup-header">

            <h3>
                <asp:Label ID="lblPopupTitle"
                    runat="server"
                    Text="Add New Event">
                </asp:Label>
            </h3>

            <asp:Button ID="btnClose"
                runat="server"
                Text="×"
                CssClass="close-btn"
                CausesValidation="false"
                OnClick="btnCancel_Click" />

        </div>

        <div class="popup-body">

            <asp:HiddenField ID="hfEventId"
                runat="server" />

            <label class="form-label-custom">
                Event Title
            </label>

            <asp:TextBox ID="txtTitle"
                runat="server"
                CssClass="form-control-custom"
                placeholder="Enter Event Title">
            </asp:TextBox>


            <label class="form-label-custom">
                Event Date
            </label>

            <asp:TextBox ID="txtDate"
                runat="server"
                TextMode="Date"
                CssClass="form-control-custom">
            </asp:TextBox>


            <label class="form-label-custom">
                Event Type
            </label>

            <asp:DropDownList ID="ddlEventType"
                runat="server"
                CssClass="form-control-custom">
            </asp:DropDownList>


            <asp:Button ID="btnSave"
                runat="server"
                Text="Add Event"
                CssClass="save-btn"
                OnClick="btnSave_Click" />


            <asp:Button ID="btnCancel"
                runat="server"
                Text="Cancel"
                CssClass="cancel-btn"
                CausesValidation="false"
                OnClick="btnCancel_Click" />

            <br /><br />

            <asp:Label ID="lblMessage"
                runat="server">
            </asp:Label>

        </div>

    </div>

</asp:Panel>

</asp:Content>
