
<%@ Page Title="Manager Tickets"
    Language="C#"
    MasterPageFile="~/Controller/Manager.Master"
    AutoEventWireup="true"
    CodeBehind="ManagerTickets.aspx.cs"
    Inherits="HRMS.Controller.Manager.ManagerTickets" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="ContentPlaceHolder1"
    runat="server">

<style>
    .dashboard-card {
        position: relative;
        background: #fff;
        border: 1px solid #e5e5e5;
        border-radius: 7px;
        padding: 20px;
        height: 178px;
        box-shadow: 0 2px 5px rgba(0,0,0,.05);
        overflow: hidden;
    }

    .dashboard-icon {
        width: 55px;
        height: 55px;
        border-radius: 50%;
        display: flex;
        align-items: center;
        justify-content: center;
        border: 1px dashed currentColor;
        font-size: 20px;
    }

    .dashboard-trend {
        position: absolute;
        top: 20px;
        right: 18px;
        background: #eee;
        padding: 3px 8px;
        font-size: 11px;
        color: #333;
        border-radius: 3px;
    }

    .dashboard-content {
        position: absolute;
        bottom: 22px;
        left: 20px;
        z-index: 2;
    }

    .dashboard-content h6 {
        color: #666;
        font-size: 13px;
        margin-bottom: 5px;
        max-width: 105px;
    }

    .dashboard-content h3 {
        font-size: 22px;
        font-weight: 600;
        margin: 0;
    }

    .dashboard-chart {
        position: absolute;
        right: 15px;
        bottom: 20px;
        height: 100px;
        display: flex;
        align-items: flex-end;
        gap: 3px;
    }

    .dashboard-chart span {
        display: block;
        width: 6px;
        height: var(--bar-height);
        background: var(--bar-color);
        opacity: .8;
    }

    .total-card .dashboard-icon {
        color: #e5a16e;
        background: #fff5ed;
    }

    .progress-card .dashboard-icon {
        color: #e9c52b;
        background: #fff9df;
    }

    .high-card .dashboard-icon {
        color: #e35c7d;
        background: #fff0f3;
    }

    .low-card .dashboard-icon {
        color: #5cc3b5;
        background: #e5faf5;
    }

    .orange-btn {
        background: #f36b21;
        color: white;
        border: none;
    }

    .orange-btn:hover {
        background: #dc5c18;
        color: white;
    }

    .ticket-toolbar .btn {
        white-space: nowrap;
    }

    .manager-ticket-card {
        border: 1px solid #e5e5e5;
        border-radius: 6px;
        margin-bottom: 25px;
        box-shadow: 0 1px 3px rgba(0,0,0,.06);
    }

    .manager-ticket-card .card-header {
        background: #fff;
        padding: 16px 20px;
    }

    .manager-ticket-card .card-body {
        padding: 20px;
    }

    .ticket-title {
        color: #3485dc;
        font-weight: 600;
        text-decoration: none;
    }

    .ticket-id {
        background: #2589ed;
        color: white;
        padding: 4px 12px;
        border-radius: 15px;
        font-size: 12px;
    }

    .ticket-priority {
        padding: 5px 10px;
        border-radius: 5px;
        font-size: 12px;
        font-weight: 600;
    }

    .priority-high {
        background: #f8d7da;
        color: #dc3545;
    }

    .priority-medium {
        background: #fff3cd;
        color: #856404;
    }

    .priority-low {
        background: #d1e7dd;
        color: #198754;
    }

    .ticket-status {
        border: 1px solid #e84d91;
        color: #e84d91;
        border-radius: 4px;
        padding: 3px 8px;
        font-size: 12px;
    }

    .ticket-info {
        color: #777;
        font-size: 14px;
    }

    .ticket-description {
        border-top: 1px solid #ddd;
        padding-top: 15px;
        margin-top: 12px;
        color: #777;
    }

    .ticket-table th {
        white-space: nowrap;
        background: #f8f9fa;
    }

    .ticket-table td {
        vertical-align: middle;
    }
</style>

<div class="container-fluid mt-4">

    <!-- PAGE HEADER -->
    <div class="d-flex justify-content-between align-items-center flex-wrap mb-4">

        <div>
            <h3 class="mb-1">Pending Tickets</h3>

            <nav aria-label="breadcrumb">
                <ol class="breadcrumb mb-0">
                    <li class="breadcrumb-item">
                        <i class="fa fa-home"></i>
                    </li>
                    <li class="breadcrumb-item">Manager</li>
                    <li class="breadcrumb-item active">Pending Tickets</li>
                </ol>
            </nav>
        </div>

        <div class="d-flex align-items-center gap-2 flex-wrap ticket-toolbar">

            <asp:Label ID="lblPendingCount"
                runat="server"
                CssClass="badge bg-warning text-dark p-2"
                Text="Pending Tickets: 0" />

            <!-- LIST VIEW -->
            <asp:LinkButton ID="btnListView"
                runat="server"
                CssClass="btn btn-light border"
                OnClick="btnListView_Click"
                CausesValidation="false"
                ToolTip="List View">
                <i class="fa fa-list"></i>
            </asp:LinkButton>

            <!-- CARD VIEW -->
            <asp:LinkButton ID="btnCardView"
                runat="server"
                CssClass="btn orange-btn"
                OnClick="btnCardView_Click"
                CausesValidation="false"
                ToolTip="Card View">
                <i class="fa fa-th-large"></i>
            </asp:LinkButton>

            <!-- EXPORT -->
            <div class="dropdown">
                <button class="btn btn-light border dropdown-toggle"
                    type="button"
                    data-bs-toggle="dropdown">
                    <i class="fa fa-file-export"></i> Export
                </button>

                <ul class="dropdown-menu">
                    <li>
                        <asp:LinkButton ID="lnkExportPdf"
                            runat="server"
                            CssClass="dropdown-item"
                            OnClick="lnkExportPdf_Click"
                            CausesValidation="false">
                            Export as PDF
                        </asp:LinkButton>
                    </li>

                    <li>
                        <asp:LinkButton ID="lnkExportExcel"
                            runat="server"
                            CssClass="dropdown-item"
                            OnClick="lnkExportExcel_Click"
                            CausesValidation="false">
                            Export as Excel
                        </asp:LinkButton>
                    </li>
                </ul>
            </div>

        </div>
    </div>

    <!-- DASHBOARD CARDS -->
    <div class="row mb-4">

        <div class="col-xl-3 col-md-6 mb-3">
            <div class="dashboard-card total-card">
                <div class="dashboard-icon">
                    <i class="fa fa-folder-open"></i>
                </div>

                <span class="dashboard-trend">⌁ +19.01%</span>

                <div class="dashboard-content">
                    <h6>Total Tickets</h6>
                    <h3>
                        <asp:Label ID="lblTotalTickets"
                            runat="server" Text="0" />
                    </h3>
                </div>

                <div class="dashboard-chart" style="--bar-color:#55a9e4;">
                    <span style="--bar-height:70px"></span>
                    <span style="--bar-height:45px"></span>
                    <span style="--bar-height:60px"></span>
                    <span style="--bar-height:85px"></span>
                    <span style="--bar-height:55px"></span>
                    <span style="--bar-height:100px"></span>
                    <span style="--bar-height:75px"></span>
                    <span style="--bar-height:90px"></span>
                </div>
            </div>
        </div>

        <div class="col-xl-3 col-md-6 mb-3">
            <div class="dashboard-card progress-card">
                <div class="dashboard-icon">
                    <i class="fa fa-folder"></i>
                </div>

                <span class="dashboard-trend">⌁ +12.5%</span>

                <div class="dashboard-content">
                    <h6>In Progress Tickets</h6>
                    <h3>
                        <asp:Label ID="lblInProgressTickets"
                            runat="server" Text="0" />
                    </h3>
                </div>

                <div class="dashboard-chart" style="--bar-color:#f5a64e;">
                    <span style="--bar-height:60px"></span>
                    <span style="--bar-height:75px"></span>
                    <span style="--bar-height:45px"></span>
                    <span style="--bar-height:85px"></span>
                    <span style="--bar-height:65px"></span>
                    <span style="--bar-height:95px"></span>
                    <span style="--bar-height:55px"></span>
                    <span style="--bar-height:75px"></span>
                </div>
            </div>
        </div>

        <div class="col-xl-3 col-md-6 mb-3">
            <div class="dashboard-card high-card">
                <div class="dashboard-icon">
                    <i class="fa fa-exclamation-circle"></i>
                </div>

                <span class="dashboard-trend">⌁ +25.3%</span>

                <div class="dashboard-content">
                    <h6>High Priority Tickets</h6>
                    <h3>
                        <asp:Label ID="lblHighPriorityTickets"
                            runat="server" Text="0" />
                    </h3>
                </div>

                <div class="dashboard-chart" style="--bar-color:#e76c91;">
                    <span style="--bar-height:90px"></span>
                    <span style="--bar-height:65px"></span>
                    <span style="--bar-height:80px"></span>
                    <span style="--bar-height:50px"></span>
                    <span style="--bar-height:70px"></span>
                    <span style="--bar-height:100px"></span>
                    <span style="--bar-height:60px"></span>
                    <span style="--bar-height:85px"></span>
                </div>
            </div>
        </div>

        <div class="col-xl-3 col-md-6 mb-3">
            <div class="dashboard-card low-card">
                <div class="dashboard-icon">
                    <i class="fa fa-folder-open"></i>
                </div>

                <span class="dashboard-trend">⌁ +8.9%</span>

                <div class="dashboard-content">
                    <h6>Low Priority Tickets</h6>
                    <h3>
                        <asp:Label ID="lblLowPriorityTickets"
                            runat="server" Text="0" />
                    </h3>
                </div>

                <div class="dashboard-chart" style="--bar-color:#63c7c0;">
                    <span style="--bar-height:65px"></span>
                    <span style="--bar-height:85px"></span>
                    <span style="--bar-height:55px"></span>
                    <span style="--bar-height:100px"></span>
                    <span style="--bar-height:75px"></span>
                    <span style="--bar-height:90px"></span>
                    <span style="--bar-height:60px"></span>
                    <span style="--bar-height:80px"></span>
                </div>
            </div>
        </div>

    </div>

    <!-- TICKET LIST HEADING -->
    <div class="card mb-4">
        <div class="card-body">
            <h5 class="mb-0">Tickets Waiting for Assignment</h5>
            <small class="text-muted">
                Select an employee and assign the pending ticket.
            </small>
        </div>
    </div>

    <asp:Label ID="lblNoTickets"
        runat="server"
        Text="No pending tickets available."
        Visible="false"
        CssClass="text-muted d-block mb-3">
    </asp:Label>

    <!-- CARD VIEW -->
    <asp:Panel ID="pnlCardView" runat="server">

        <asp:Repeater ID="rptManagerTickets"
            runat="server"
            OnItemDataBound="rptManagerTickets_ItemDataBound">

            <ItemTemplate>

                <div class="card manager-ticket-card">

                    <div class="card-header d-flex justify-content-between align-items-center">

                        <strong class="ticket-title">
                            <%#: Eval("Subject") %>
                        </strong>

                        <span class='<%# GetPriorityClass(Eval("Priority")) %>'>
                            <%#: Eval("Priority") %>
                        </span>

                    </div>

                    <div class="card-body">

                        <div class="mb-3">
                            <span class="ticket-id">
                                Ticket No: <%#: Eval("TicketNo") %>
                            </span>
                        </div>

                        <p>
                            <strong>Raised By:</strong>
                            <%#: Eval("RaisedByName") %>
                        </p>

                        <p>
                            <strong>Description:</strong>
                            <%#: Eval("TicketDescription") %>
                        </p>

                        <p class="ticket-info">
                            <strong>Created Date:</strong>
                            <%# Eval("CreatedAt", "{0:dd-MM-yyyy hh:mm tt}") %>
                        </p>

                        <hr />

                        <asp:HiddenField ID="hfTicketId"
                            runat="server"
                            Value='<%# Eval("TicketId") %>' />

                        <label class="form-label">
                            Assign To Employee
                        </label>

                        <asp:DropDownList ID="ddlAssignEmployee"
                            runat="server"
                            CssClass="form-select mb-3">
                        </asp:DropDownList>

                        <label class="form-label">
                            Assignment Comment
                        </label>

                        <asp:TextBox ID="txtAssignmentComment"
                            runat="server"
                            CssClass="form-control mb-3"
                            TextMode="MultiLine"
                            Rows="2"
                            placeholder="Enter assignment comment">
                        </asp:TextBox>

                        <asp:Button ID="btnAssignTicket"
                            runat="server"
                            Text="Assign Ticket"
                            CssClass="btn orange-btn"
                            OnClick="btnAssignTicket_Click"
                            CausesValidation="false" />

                    </div>
                </div>

            </ItemTemplate>

        </asp:Repeater>

    </asp:Panel>

    <!-- LIST VIEW -->
    <asp:Panel ID="pnlListView"
        runat="server"
        Visible="false">

        <div class="card">
            <div class="card-body table-responsive">

                <table class="table table-bordered table-hover ticket-table">

                    <thead>
                        <tr>
                            <th>Ticket No</th>
                            <th>Raised By</th>
                            <th>Subject</th>
                            <th>Priority</th>
                            <th>Created Date</th>
                            <th>Assign Employee</th>
                        </tr>
                    </thead>

                    <tbody>

                        <asp:Repeater ID="rptManagerTicketList"
                            runat="server"
                            OnItemDataBound="rptManagerTicketList_ItemDataBound">

                            <ItemTemplate>

                                <tr>

                                    <td>
                                        <%#: Eval("TicketNo") %>
                                    </td>

                                    <td>
                                        <%#: Eval("RaisedByName") %>
                                    </td>

                                    <td>
                                        <%#: Eval("Subject") %>
                                    </td>

                                    <td>
                                        <span class='<%# GetPriorityClass(Eval("Priority")) %>'>
                                            <%#: Eval("Priority") %>
                                        </span>
                                    </td>

                                    <td>
                                        <%# Eval("CreatedAt", "{0:dd-MM-yyyy}") %>
                                    </td>

                                    <td style="min-width:230px;">

                                        <asp:HiddenField ID="hfTicketId"
                                            runat="server"
                                            Value='<%# Eval("TicketId") %>' />

                                        <asp:DropDownList ID="ddlAssignEmployee"
                                            runat="server"
                                            CssClass="form-select mb-2">
                                        </asp:DropDownList>

                                        <asp:TextBox ID="txtAssignmentComment"
                                            runat="server"
                                            CssClass="form-control mb-2"
                                            placeholder="Assignment comment">
                                        </asp:TextBox>

                                        <asp:Button ID="btnAssignTicket"
                                            runat="server"
                                            Text="Assign"
                                            CssClass="btn orange-btn btn-sm"
                                            OnClick="btnAssignTicket_Click"
                                            CausesValidation="false" />

                                    </td>

                                </tr>

                            </ItemTemplate>

                        </asp:Repeater>

                    </tbody>

                </table>

            </div>
        </div>

    </asp:Panel>

</div>

</asp:Content>
