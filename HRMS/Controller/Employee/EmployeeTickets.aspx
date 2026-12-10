
<%@ Page Title="Employee Tickets"
    Language="C#"
    MasterPageFile="~/Controller/User.master"
    AutoEventWireup="true"
    CodeBehind="EmployeeTickets.aspx.cs"
    Inherits="HRMS.Controller.Employee.EmployeeTickets" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    My Tickets
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<style>
    .dashboard-card {
        position: relative;
        background: #fff;
        border: 1px solid #e5e5e5;
        border-radius: 7px;
        padding: 20px;
        height: 155px;
        box-shadow: 0 2px 5px rgba(0,0,0,.05);
    }

    .dashboard-icon {
        width: 50px;
        height: 50px;
        border-radius: 50%;
        display: flex;
        align-items: center;
        justify-content: center;
        border: 1px dashed currentColor;
        font-size: 20px;
    }

    .dashboard-content {
        position: absolute;
        bottom: 18px;
        left: 20px;
    }

    .dashboard-content h6 {
        color: #666;
        font-size: 13px;
    }

    .dashboard-content h3 {
        font-size: 23px;
        font-weight: 600;
        margin: 0;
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

    .employee-ticket-card {
        border: 1px solid #e5e5e5;
        border-radius: 6px;
        margin-bottom: 22px;
        box-shadow: 0 1px 3px rgba(0,0,0,.06);
    }

    .employee-ticket-card .card-header {
        background: #fff;
        padding: 16px 20px;
    }

    .employee-ticket-card .card-body {
        padding: 20px;
    }

    .ticket-title {
        color: #3485dc;
        font-weight: 600;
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

    .history-item {
        background: #fafafa;
        border: 1px solid #eee;
        border-radius: 5px;
        padding: 12px;
        margin-bottom: 10px;
    }

    .attachment-item {
        background: #fafafa;
        border: 1px solid #eee;
        border-radius: 5px;
        padding: 12px;
        margin-bottom: 10px;
    }
</style>

<div class="container-fluid mt-4">

    <!-- PAGE HEADER -->
    <div class="d-flex justify-content-between align-items-center flex-wrap mb-4">

        <div>
            <h3 class="mb-1">My Tickets</h3>

            <nav aria-label="breadcrumb">
                <ol class="breadcrumb mb-0">
                    <li class="breadcrumb-item">
                        <i class="fa fa-home"></i>
                    </li>
                    <li class="breadcrumb-item">Employee</li>
                    <li class="breadcrumb-item active">Tickets</li>
                </ol>
            </nav>
        </div>

        <div class="d-flex align-items-center gap-2 flex-wrap ticket-toolbar">

            <asp:LinkButton ID="btnListView"
                runat="server"
                CssClass="btn btn-light border"
                OnClick="btnListView_Click"
                CausesValidation="false">
                <i class="fa fa-list"></i>
            </asp:LinkButton>

            <asp:LinkButton ID="btnCardView"
                runat="server"
                CssClass="btn orange-btn"
                OnClick="btnCardView_Click"
                CausesValidation="false">
                <i class="fa fa-th-large"></i>
            </asp:LinkButton>

            <asp:HyperLink ID="btnRaiseTicket"
                runat="server"
                NavigateUrl="~/Controller/Employee/EmployeeRaiseTickets.aspx"
                CssClass="btn orange-btn">
                <i class="fa fa-plus-circle"></i>
                Raise New Ticket
            </asp:HyperLink>

        </div>
    </div>

    <!-- DASHBOARD -->
    <div class="row mb-4">

        <div class="col-xl-3 col-md-6 mb-3">
            <div class="dashboard-card total-card">
                <div class="dashboard-icon">
                    <i class="fa fa-folder-open"></i>
                </div>
                <div class="dashboard-content">
                    <h6>Total Tickets</h6>
                    <h3>
                        <asp:Label ID="lblTotalTickets" runat="server" Text="0" />
                    </h3>
                </div>
            </div>
        </div>

        <div class="col-xl-3 col-md-6 mb-3">
            <div class="dashboard-card progress-card">
                <div class="dashboard-icon">
                    <i class="fa fa-spinner"></i>
                </div>
                <div class="dashboard-content">
                    <h6>In Progress</h6>
                    <h3>
                        <asp:Label ID="lblInProgressTickets" runat="server" Text="0" />
                    </h3>
                </div>
            </div>
        </div>

        <div class="col-xl-3 col-md-6 mb-3">
            <div class="dashboard-card high-card">
                <div class="dashboard-icon">
                    <i class="fa fa-exclamation-circle"></i>
                </div>
                <div class="dashboard-content">
                    <h6>High Priority</h6>
                    <h3>
                        <asp:Label ID="lblHighPriorityTickets" runat="server" Text="0" />
                    </h3>
                </div>
            </div>
        </div>

        <div class="col-xl-3 col-md-6 mb-3">
            <div class="dashboard-card low-card">
                <div class="dashboard-icon">
                    <i class="fa fa-check-circle"></i>
                </div>
                <div class="dashboard-content">
                    <h6>Low Priority</h6>
                    <h3>
                        <asp:Label ID="lblLowPriorityTickets" runat="server" Text="0" />
                    </h3>
                </div>
            </div>
        </div>

    </div>

    <!-- TICKET LIST HEADER -->
    <div class="card mb-4">
        <div class="card-body d-flex justify-content-between align-items-center">
            <h5 class="mb-0">Ticket List</h5>

            <asp:Label ID="lblMessage"
                runat="server"
                CssClass="fw-bold text-success">
            </asp:Label>
        </div>
    </div>

    <asp:Label ID="lblNoTickets"
        runat="server"
        Text="No tickets found."
        Visible="false"
        CssClass="text-muted">
    </asp:Label>

    <!-- CARD VIEW -->
    <asp:Panel ID="pnlCardView" runat="server">

        <asp:Repeater ID="rptEmployeeTickets"
            runat="server"
            OnItemCommand="rptEmployeeTickets_ItemCommand"
            OnItemDataBound="rptEmployeeTickets_ItemDataBound">

            <ItemTemplate>

                <div class="card employee-ticket-card">

                    <div class="card-header d-flex justify-content-between align-items-center">

                        <span class="ticket-title">
                            <%#: Eval("TicketNo") %> -
                            <%#: Eval("Subject") %>
                        </span>

                        <span class='<%# GetPriorityClass(Eval("Priority")) %>'>
                            <%#: Eval("Priority") %>
                        </span>

                    </div>

                    <div class="card-body">

                        <div class="mb-3">
                            <span class="ticket-id">
                                Ticket ID: <%#: Eval("TicketId") %>
                            </span>

                            <span class="ticket-status ms-2">
                                <%#: Eval("Status") %>
                            </span>
                        </div>

                        <div class="ticket-info mb-3">
                            <strong>Created:</strong>
                            <%# Eval("CreatedAt", "{0:dd-MM-yyyy hh:mm tt}") %>
                        </div>

                        <div class="ticket-description">
                            <strong>Description:</strong>
                            <%#: Eval("TicketDescription") %>
                        </div>

                        <!-- ASSIGNED EMPLOYEE ACTIONS -->
                        <asp:Panel ID="pnlAssignedWork" runat="server"
                            Visible='<%# Convert.ToBoolean(Eval("IsAssignedToMe")) %>'>

                            <hr />
                            <h6>Work on this ticket</h6>

                            <asp:Button ID="btnStart" runat="server"
                                Text="Start Work"
                                CssClass="btn orange-btn btn-sm mb-3"
                                CommandName="Start"
                                CommandArgument='<%# Eval("TicketId") %>'
                                Visible='<%# Convert.ToBoolean(Eval("CanStart")) %>' />

                            <asp:TextBox ID="txtComment" runat="server"
                                CssClass="form-control mb-2"
                                TextMode="MultiLine"
                                Rows="2"
                                placeholder="Enter your comment">
                            </asp:TextBox>

                            <asp:Button ID="btnComment" runat="server"
                                Text="Add Comment"
                                CssClass="btn btn-secondary btn-sm mb-3"
                                CommandName="Comment"
                                CommandArgument='<%# Eval("TicketId") %>' />

                            <asp:Panel ID="pnlResolve" runat="server"
                                Visible='<%# Convert.ToBoolean(Eval("CanResolve")) %>'>

                                <h6>Submit Solution</h6>

                                <asp:TextBox ID="txtSolution" runat="server"
                                    CssClass="form-control mb-2"
                                    TextMode="MultiLine"
                                    Rows="3"
                                    placeholder="Enter solution">
                                </asp:TextBox>

                                <asp:TextBox ID="txtResolutionNotes" runat="server"
                                    CssClass="form-control mb-2"
                                    TextMode="MultiLine"
                                    Rows="2"
                                    placeholder="Enter resolution notes">
                                </asp:TextBox>

                                <asp:Button ID="btnResolve" runat="server"
                                    Text="Mark as Resolved"
                                    CssClass="btn btn-success btn-sm"
                                    CommandName="Resolve"
                                    CommandArgument='<%# Eval("TicketId") %>' />

                            </asp:Panel>

                        </asp:Panel>

                        <!-- SENDER ACTIONS -->
                        <asp:Panel ID="pnlSender" runat="server"
                            Visible='<%# Convert.ToBoolean(Eval("CanConfirm")) %>'>

                            <hr />
                            <h6>Review Submitted Solution</h6>

                            <asp:Button ID="btnClose" runat="server"
                                Text="Accept and Close"
                                CssClass="btn btn-success btn-sm"
                                CommandName="Close"
                                CommandArgument='<%# Eval("TicketId") %>' />

                            <asp:Button ID="btnReopen" runat="server"
                                Text="Reopen Ticket"
                                CssClass="btn btn-warning btn-sm"
                                CommandName="Reopen"
                                CommandArgument='<%# Eval("TicketId") %>' />

                        </asp:Panel>

                        <!-- COMMENTS AND SOLUTION HISTORY -->
                        <hr />
                        <h6>Comments &amp; Solution History</h6>

                        <asp:Repeater ID="rptTicketHistory" runat="server">
                            <ItemTemplate>

                                <div class="history-item">

                                    <div class="d-flex justify-content-between flex-wrap">
                                        <strong>
                                            <%#: Eval("EmployeeName") %>
                                        </strong>

                                        <small class="text-muted">
                                            <%# Eval("EntryDate", "{0:dd-MMM-yyyy hh:mm tt}") %>
                                        </small>
                                    </div>

                                    <span class="badge bg-info mt-2">
                                        <%#: Eval("EntryType") %>
                                    </span>

                                    <p class="mt-2 mb-1">
                                        <%#: Eval("Message") %>
                                    </p>

                                    <asp:Panel ID="pnlHistoryNotes" runat="server"
                                        Visible='<%# Convert.ToString(Eval("EntryType")) == "Solution" %>'>

                                        <small class="text-muted">
                                            <strong>Notes:</strong>
                                            <%#: Eval("Notes") %>
                                        </small>

                                    </asp:Panel>

                                </div>

                            </ItemTemplate>
                        </asp:Repeater>

                        <asp:Label ID="lblNoHistory"
                            runat="server"
                            Text="No comments or solutions yet."
                            CssClass="text-muted"
                            Visible="false">
                        </asp:Label>

                        <!-- ATTACHMENTS -->
                        <hr />
                        <h6>Attachments</h6>

                        <asp:Repeater ID="rptTicketAttachments" runat="server">
                            <ItemTemplate>

                                <div class="attachment-item">

                                    <i class="fa fa-file-pdf text-danger"></i>

                                    <asp:HyperLink ID="lnkAttachment"
                                        runat="server"
                                        Text='<%# Eval("FileName") %>'
                                        NavigateUrl='<%# ResolveUrl(Convert.ToString(Eval("FilePath"))) %>'
                                        Target="_blank">
                                    </asp:HyperLink>

                                    <br />

                                    <small class="text-muted">
                                        Uploaded by <%#: Eval("UploadedByName") %>
                                    </small>

                                </div>

                            </ItemTemplate>
                        </asp:Repeater>

                        <asp:Label ID="lblNoAttachments"
                            runat="server"
                            Text="No attachments available."
                            CssClass="text-muted"
                            Visible="false">
                        </asp:Label>

                    </div>
                </div>

            </ItemTemplate>
        </asp:Repeater>

    </asp:Panel>

    <!-- LIST VIEW -->
    <asp:Panel ID="pnlListView" runat="server" Visible="false">

        <div class="card">
            <div class="card-body table-responsive">

                <table class="table table-bordered table-hover ticket-table">
                    <thead>
                        <tr>
                            <th>Ticket No</th>
                            <th>Subject</th>
                            <th>Priority</th>
                            <th>Status</th>
                            <th>Created Date</th>
                            <th>Action</th>
                        </tr>
                    </thead>

                    <tbody>
                        <asp:Repeater ID="rptEmployeeTicketList"
                            runat="server"
                            OnItemCommand="rptEmployeeTickets_ItemCommand">

                            <ItemTemplate>
                                <tr>
                                    <td><%#: Eval("TicketNo") %></td>
                                    <td><%#: Eval("Subject") %></td>
                                    <td><%#: Eval("Priority") %></td>
                                    <td><%#: Eval("Status") %></td>
                                    <td><%# Eval("CreatedAt", "{0:dd-MM-yyyy}") %></td>

                                    <td>
                                        <asp:Button ID="btnListStart" runat="server"
                                            Text="Start"
                                            CssClass="btn btn-primary btn-sm"
                                            CommandName="Start"
                                            CommandArgument='<%# Eval("TicketId") %>'
                                            Visible='<%# Convert.ToBoolean(Eval("CanStart")) %>' />

                                        <asp:Button ID="btnListClose" runat="server"
                                            Text="Close"
                                            CssClass="btn btn-success btn-sm"
                                            CommandName="Close"
                                            CommandArgument='<%# Eval("TicketId") %>'
                                            Visible='<%# Convert.ToBoolean(Eval("CanConfirm")) %>' />

                                        <asp:Button ID="btnListReopen" runat="server"
                                            Text="Reopen"
                                            CssClass="btn btn-warning btn-sm"
                                            CommandName="Reopen"
                                            CommandArgument='<%# Eval("TicketId") %>'
                                            Visible='<%# Convert.ToBoolean(Eval("CanConfirm")) %>' />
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
