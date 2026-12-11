
<%@ Page Title="Ticket Details"
    Language="C#"
    MasterPageFile="~/Controller/Admin.Master"
    AutoEventWireup="true"
    CodeBehind="AdminTicketsDetails.aspx.cs"
    Inherits="HRMS.Controller.Admin.AdminTicketsDetails" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="ContentPlaceHolder1"
    runat="server">

    <style>
        .ticket-card {
            border: 1px solid #e5e5e5;
            border-radius: 5px;
            margin-bottom: 45px;
            box-shadow: 0 1px 3px rgba(0,0,0,0.08);
        }

        .ticket-card .card-header {
            background: #fff;
            padding: 16px 20px;
        }

        .ticket-card .card-body {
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
            padding: 4px 10px;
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

        .ticket-priority {
            background: #ffc107;
            color: #333;
            padding: 5px 10px;
            border-radius: 5px;
            font-size: 12px;
        }

        .ticket-info {
            color: #777;
            font-size: 14px;
        }

        .reply-btn {
            background: #f36b21;
            color: white;
            border: none;
            padding: 9px 17px;
            border-radius: 5px;
            text-decoration: none;
        }

        .reply-btn:hover {
            background: #dc5c18;
            color: white;
        }

        .ticket-description {
            border-top: 1px solid #ddd;
            padding-top: 15px;
            margin-top: 10px;
            color: #777;
        }
    </style>

    <div class="container-fluid mt-4">

        <!-- Page Header -->
        <div class="d-flex justify-content-between align-items-center mb-4">

            <h3>Ticket Details</h3>

            <div class="d-flex gap-2">

                <!-- Export Dropdown -->
                <div class="dropdown">

                    <button class="btn btn-outline-dark dropdown-toggle"
                        type="button"
                        data-bs-toggle="dropdown">

                        <i class="fa fa-file-export"></i> Export

                    </button>

                    <ul class="dropdown-menu">

                        <li>
                            <asp:LinkButton ID="lnkExportPdf"
                                runat="server"
                                CssClass="dropdown-item"
                                OnClick="lnkExportPdf_Click">
                                Export as PDF
                            </asp:LinkButton>
                        </li>

                        <li>
                            <asp:LinkButton ID="lnkExportExcel"
                                runat="server"
                                CssClass="dropdown-item"
                                OnClick="lnkExportExcel_Click">
                                Export as Excel
                            </asp:LinkButton>
                        </li>

                    </ul>

                </div>

                <!-- Add Ticket -->
                <asp:HyperLink ID="lnkAddTicket"
                    runat="server"
                    NavigateUrl="~/Controller/Admin/AdminTickets.aspx"
                    CssClass="btn"
                    Style="background:#f36b21;color:white;border:none;">

                    <i class="fa fa-plus"></i> Add Ticket

                </asp:HyperLink>

            </div>

        </div>

        <asp:Label ID="lblMessage"
            runat="server"
            Visible="false"
            CssClass="d-block mb-3">
        </asp:Label>

        <!-- All Ticket Cards -->
        <asp:Repeater ID="rptTicketDetails" runat="server">

            <ItemTemplate>

                <div class="card ticket-card">

                    <div class="card-header d-flex justify-content-between align-items-center">

                        <a class="ticket-title" href="javascript:void(0);">
                            <%#: Eval("TicketTitle") %>
                        </a>

                        <span class="ticket-priority">
                            ● <%#: Eval("Priority") %>
                        </span>

                    </div>

                    <div class="card-body">

                        <div class="mb-2">
                            <span class="ticket-id">
                                Tic - <%#: Eval("TicketId") %>
                            </span>
                        </div>

                        <div class="mb-2">

                            <strong>
                                <%#: Eval("Subject") %>
                            </strong>

                            <span class="ticket-status">
                                ● <%#: Eval("Status") %>
                            </span>

                        </div>

                        <div class="d-flex justify-content-between align-items-center flex-wrap mt-3">

                            <div class="ticket-info">

                                Assigned to
                                <strong style="color:#333;">
                                    <%#: Eval("AssignedToName") %>
                                </strong>

                                &nbsp;&nbsp;

                                <i class="fa fa-calendar"></i>

                                Created
                                <%# Eval("CreatedAt", "{0:dd-MM-yyyy hh:mm tt}") %>

                                &nbsp;&nbsp;

                                <i class="fa fa-comments"></i>

                                <strong style="color:#333;">
                                    Comments (<%#: Eval("CommentsCount") %>)
                                </strong>

                            </div>

                            <a class="reply-btn"
                               href='<%# ResolveUrl("~/Controller/Admin/AdminTicketsDetails.aspx?TicketId=" + Eval("TicketId")) %>'>

                                <i class="fa fa-reply"></i>
                                Post a Reply

                            </a>

                        </div>

                        <div class="ticket-description">
                            <%#: Eval("TicketDescription") %>
                        </div>

                    </div>

                </div>

            </ItemTemplate>

        </asp:Repeater>

        <!-- Selected Ticket Reply Section -->
        <asp:Panel ID="pnlReply" runat="server" Visible="false">

            <div class="card mb-4">

                <div class="card-header">
                    <h5 class="mb-0">
                        Post a Reply -
                        <asp:Label ID="lblReplyTicketTitle" runat="server"></asp:Label>
                    </h5>
                </div>

                <div class="card-body">

                    <p>
                        <strong>Ticket ID:</strong>
                        <asp:Label ID="lblReplyTicketId" runat="server"></asp:Label>
                    </p>

                    <p>
                        <strong>Subject:</strong>
                        <asp:Label ID="lblReplySubject" runat="server"></asp:Label>
                    </p>

                    <hr />

                    <h5>Comments</h5>

                    <asp:Label ID="lblNoReplies"
                        runat="server"
                        Text="No comments available."
                        Visible="false"
                        CssClass="text-muted">
                    </asp:Label>

                    <asp:Repeater ID="rptReplies" runat="server">

                        <ItemTemplate>

                            <div class="border rounded p-3 mb-3">

                                <strong>
                                    <%#: Eval("RepliedByName") %>
                                </strong>

                                <p class="mt-2 mb-1">
                                    <%#: Eval("ReplyMessage") %>
                                </p>

                                <small class="text-muted">
                                    <%# Eval("RepliedAt", "{0:dd-MM-yyyy hh:mm tt}") %>
                                </small>

                            </div>

                        </ItemTemplate>

                    </asp:Repeater>

                    <hr />

                    <h5>Write a Reply</h5>

                    <asp:TextBox ID="txtReply"
                        runat="server"
                        TextMode="MultiLine"
                        Rows="4"
                        CssClass="form-control mb-3"
                        placeholder="Write your reply...">
                    </asp:TextBox>

                    <asp:Button ID="btnPostReply"
                        runat="server"
                        Text="Post a Reply"
                        CssClass="btn btn-warning"
                        Style="background:#f36b21;color:white;border:none;"
                        OnClick="btnPostReply_Click" />

                </div>

            </div>

        </asp:Panel>

    </div>

</asp:Content>
