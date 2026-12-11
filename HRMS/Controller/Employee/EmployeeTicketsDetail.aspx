<%@ Page Title="Employee Ticket Details"
    Language="C#"
    MasterPageFile="~/Controller/User.master"
    AutoEventWireup="true"
    CodeBehind="EmployeeTicketsDetail.aspx.cs"
    Inherits="HRMS.Controller.Employee.EmployeeTicketsDetail" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    Ticket Details
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <style>
        .detail-card {
            background: white;
            border: 1px solid #e5e5e5;
            border-radius: 7px;
            margin-bottom: 22px;
            box-shadow: 0 2px 5px rgba(0,0,0,.05);
        }

            .detail-card .card-header {
                background: white;
                padding: 16px 20px;
            }

            .detail-card .card-body {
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

        .ticket-status {
            border: 1px solid #e84d91;
            color: #e84d91;
            border-radius: 4px;
            padding: 3px 8px;
            font-size: 12px;
        }

        .detail-label {
            color: #777;
            font-size: 13px;
            margin-bottom: 4px;
        }

        .detail-value {
            font-weight: 600;
            color: #333;
            margin-bottom: 15px;
        }

        .history-item,
        .attachment-item {
            background: #fafafa;
            border: 1px solid #eee;
            border-radius: 5px;
            padding: 12px;
            margin-bottom: 10px;
        }

        .ticket-description {
            color: #666;
            border-top: 1px solid #eee;
            padding-top: 15px;
        }

        .ticket-table th {
            background: #f8f9fa;
            white-space: nowrap;
        }

        .ticket-table td {
            vertical-align: middle;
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
    </style>

    <div class="container-fluid mt-4">

        <!-- PAGE HEADER AND BUTTONS -->
        <div class="d-flex justify-content-between align-items-center flex-wrap mb-4">

            <div>
                <h3>Ticket Details</h3>

                <nav aria-label="breadcrumb">
                    <ol class="breadcrumb mb-0">
                        <li class="breadcrumb-item">
                            <i class="fa fa-home"></i>
                        </li>
                        <li class="breadcrumb-item">Employee</li>
                        <li class="breadcrumb-item active">Ticket Details
                    </li>
                    </ol>
                </nav>
            </div>

            <div class="d-flex align-items-center gap-2">

                <!-- LIST VIEW -->
                <asp:LinkButton ID="btnListView"
                    runat="server"
                    CssClass="btn btn-light border"
                    OnClick="btnListView_Click"
                    CausesValidation="false">
                <i class="fa fa-list"></i>
            </asp:LinkButton>

                <!-- CARD VIEW -->
                <asp:LinkButton ID="btnCardView"
                    runat="server"
                    CssClass="btn orange-btn"
                    OnClick="btnCardView_Click"
                    CausesValidation="false">
                <i class="fa fa-th-large"></i>
            </asp:LinkButton>

                <!-- EXPORT DROPDOWN -->
                <div class="dropdown">

                    <button class="btn btn-light border dropdown-toggle"
                        type="button"
                        data-bs-toggle="dropdown"
                        aria-expanded="false">

                        <i class="fa fa-file-export"></i>
                        Export

               
                    </button>

                    <ul class="dropdown-menu dropdown-menu-end">

                        <li>
                            <asp:LinkButton ID="btnExportExcel"
                                runat="server"
                                CssClass="dropdown-item"
                                OnClick="btnExportExcel_Click"
                                CausesValidation="false">
                            <i class="fa fa-file-excel text-success"></i>
                            Export Excel
                        </asp:LinkButton>
                        </li>

                        <li>
                            <asp:LinkButton ID="btnExportPdf"
                                runat="server"
                                CssClass="dropdown-item"
                                OnClick="btnExportPdf_Click"
                                OnClientClick="return openTicketPrintWindow();"
                                CausesValidation="false">

    <i class="fa fa-file-pdf text-danger"></i>
    Export PDF

</asp:LinkButton>
                        </li>

                    </ul>
                </div>

            </div>
        </div>

        <asp:Label ID="lblMessage"
            runat="server"
            CssClass="text-danger fw-bold d-block mb-3">
    </asp:Label>

        <asp:Label ID="lblNoTickets"
            runat="server"
            Text="No ticket details found."
            CssClass="text-muted d-block"
            Visible="false">
    </asp:Label>

        <!-- CARD VIEW -->
        <asp:Panel ID="pnlCardView" runat="server">

            <asp:Repeater ID="rptTicketDetails"
                runat="server"
                OnItemDataBound="rptTicketDetails_ItemDataBound">

                <ItemTemplate>

                    <div class="detail-card">

                        <div class="card-header d-flex justify-content-between align-items-center flex-wrap">

                            <strong class="ticket-title">
                                <%#: Eval("TicketNo") %> -
                           
                                <%#: Eval("Subject") %>
                        </strong>

                            <span class="ticket-status">
                                <%#: Eval("Status") %>
                        </span>

                        </div>

                        <div class="card-body">

                            <div class="mb-3">
                                <span class="ticket-id">Ticket ID: <%#: Eval("TicketId") %>
                            </span>
                            </div>

                            <div class="row">

                                <div class="col-md-4">
                                    <div class="detail-label">Priority</div>
                                    <div class="detail-value">
                                        <%#: Eval("Priority") %>
                                    </div>
                                </div>

                                <div class="col-md-4">
                                    <div class="detail-label">Raised By (User ID)</div>
                                    <div class="detail-value">
                                        <%#: Eval("RaisedBy") %>
                                    </div>
                                </div>

                                <div class="col-md-4">
                                    <div class="detail-label">Assigned To (User ID)</div>
                                    <div class="detail-value">
                                        <%# Eval("AssignedTo") == DBNull.Value
                                        ? "Not Assigned"
                                        : Eval("AssignedTo") %>
                                    </div>
                                </div>

                                <div class="col-md-4">
                                    <div class="detail-label">Created Date</div>
                                    <div class="detail-value">
                                        <%# Eval("CreatedAt", "{0:dd-MMM-yyyy hh:mm tt}") %>
                                    </div>
                                </div>

                                <div class="col-md-4">
                                    <div class="detail-label">Assigned Date</div>
                                    <div class="detail-value">
                                        <%# Eval("AssignedDate") == DBNull.Value
                                        ? "Not Assigned"
                                        : Eval("AssignedDate", "{0:dd-MMM-yyyy hh:mm tt}") %>
                                    </div>
                                </div>

                                <div class="col-md-4">
                                    <div class="detail-label">Started Date</div>
                                    <div class="detail-value">
                                        <%# Eval("StartedDate") == DBNull.Value
                                        ? "Not Started"
                                        : Eval("StartedDate", "{0:dd-MMM-yyyy hh:mm tt}") %>
                                    </div>
                                </div>

                                <div class="col-md-4">
                                    <div class="detail-label">Resolved Date</div>
                                    <div class="detail-value">
                                        <%# Eval("ResolvedDate") == DBNull.Value
                                        ? "Not Resolved"
                                        : Eval("ResolvedDate", "{0:dd-MMM-yyyy hh:mm tt}") %>
                                    </div>
                                </div>

                                <div class="col-md-4">
                                    <div class="detail-label">Closed Date</div>
                                    <div class="detail-value">
                                        <%# Eval("ClosedDate") == DBNull.Value
                                        ? "Not Closed"
                                        : Eval("ClosedDate", "{0:dd-MMM-yyyy hh:mm tt}") %>
                                    </div>
                                </div>

                            </div>

                            <!-- DESCRIPTION -->
                            <div class="ticket-description">
                                <strong>Description:</strong>
                                <p class="mb-0 mt-2">
                                    <%#: Eval("TicketDescription") %>
                                </p>
                            </div>

                            <!-- COMMENTS AND SOLUTIONS -->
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

                                        <asp:Panel ID="pnlNotes" runat="server"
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

                                        <small class="text-muted">Uploaded by <%#: Eval("UploadedByName") %>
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

                    <asp:GridView ID="gvTicketDetails"
                        runat="server"
                        AutoGenerateColumns="false"
                        CssClass="table table-bordered table-hover ticket-table"
                        GridLines="None"
                        EmptyDataText="No tickets found.">

                        <Columns>

                            <asp:BoundField DataField="TicketNo"
                                HeaderText="Ticket No" />

                            <asp:BoundField DataField="Subject"
                                HeaderText="Subject" />

                            <asp:BoundField DataField="Priority"
                                HeaderText="Priority" />

                            <asp:BoundField DataField="Status"
                                HeaderText="Status" />

                            <asp:BoundField DataField="RaisedBy"
                                HeaderText="Raised By" />

                            <asp:BoundField DataField="AssignedTo"
                                HeaderText="Assigned To"
                                NullDisplayText="Not Assigned" />

                            <asp:BoundField DataField="CreatedAt"
                                HeaderText="Created Date"
                                DataFormatString="{0:dd-MMM-yyyy hh:mm tt}" />

                            <asp:BoundField DataField="AssignedDate"
                                HeaderText="Assigned Date"
                                DataFormatString="{0:dd-MMM-yyyy hh:mm tt}"
                                NullDisplayText="-" />

                        </Columns>

                    </asp:GridView>

                </div>
            </div>

        </asp:Panel>

    </div>

<script type="text/javascript">
function openTicketPrintWindow() {

    var printWindow = window.open(
        '',
        'TicketPrintWindow',
        'width=1000,height=700'
    );

    if (!printWindow) {
        alert('Please allow pop-ups for this website.');
        return false;
    }

    document.forms[0].target = 'TicketPrintWindow';

    return true;
}
</script>

</asp:Content>
