
<%@ Page Title="Task Board" Language="C#" MasterPageFile="~/Controller/Manager.master" AutoEventWireup="true" CodeBehind="TaskBoard.aspx.cs" Inherits="HRMS.Controller.Manager.TaskBoard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
<style>
    .board-card {
        background: #fff;
        border: 1px solid #eee;
        border-radius: 10px;
        padding: 18px;
        margin-bottom: 15px;
        min-height: 200px;
        overflow: hidden;
    }

    .task-card {
        background: #f8f9fa;
        border: 1px solid #e5e5e5;
        border-radius: 8px;
        padding: 14px;
        margin-bottom: 12px;
        width: 100%;
        box-sizing: border-box;
        overflow: hidden;
    }

    .progress { height: 7px; }
    .progress-bar { background-color: #FF6B00; }

    .status-heading {
        font-weight: 600;
        margin-bottom: 15px;
    }

    .priority-filters .btn { margin-right: 5px; }

    .member-list {
        display: flex !important;
        align-items: center;
        gap: 6px;
        flex-wrap: wrap;
        margin-top: 12px;
        padding-left: 2px;
    }

    .member-list img {
        display: block !important;
        width: 32px !important;
        height: 32px !important;
        min-width: 32px !important;
        max-width: 32px !important;
        min-height: 32px !important;
        max-height: 32px !important;
        object-fit: cover !important;
        border-radius: 50% !important;
        flex: 0 0 32px !important;
    }

    .member-initial {
        width: 32px !important;
        height: 32px !important;
        min-width: 32px !important;
        border-radius: 50%;
        background: #FF6B00;
        color: white;
        display: inline-flex;
        align-items: center;
        justify-content: center;
        font-size: 12px;
        font-weight: bold;
        flex: 0 0 32px;
    }
</style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="container-fluid">

        <div class="d-flex flex-wrap justify-content-between align-items-center gap-3 mb-4">
            <div>
                <h3 class="mb-1">Task Board</h3>
                <p class="text-muted mb-0">Manage and track your project tasks</p>
            </div>

            <div class="d-flex align-items-center gap-2">

                <a href="TaskBoardForm.aspx" class="btn text-white"
                   style="background-color:#FF6B00; border-color:#FF6B00;">
                    <i class="fa fa-plus"></i> Add New Board
                </a>

                <div class="dropdown">
                    <button class="btn text-white dropdown-toggle"
                        type="button" data-bs-toggle="dropdown"
                        style="background-color:#FF6B00; border-color:#FF6B00;">
                        <i class="fa fa-download me-1"></i> Export
                    </button>

                    <ul class="dropdown-menu">
                        <li>
                            <asp:LinkButton ID="btnExportPDF" runat="server"
                                CssClass="dropdown-item"
                                OnClick="btnExportPDF_Click"
                                CausesValidation="false">
                                <i class="fa fa-file-pdf me-2 text-danger"></i>
                                Export PDF
                            </asp:LinkButton>
                        </li>

                        <li>
                            <asp:LinkButton ID="btnExportExcel" runat="server"
                                CssClass="dropdown-item"
                                OnClick="btnExportExcel_Click"
                                CausesValidation="false">
                                <i class="fa fa-file-excel me-2 text-success"></i>
                                Export Excel
                            </asp:LinkButton>
                        </li>
                    </ul>
                </div>

            </div>

            <asp:DropDownList ID="ddlProject" runat="server"
                CssClass="form-select" Style="width:220px;"
                AutoPostBack="true"
                OnSelectedIndexChanged="ddlProject_SelectedIndexChanged">
            </asp:DropDownList>
        </div>

        <div class="row g-2 mb-4">
            <div class="col-md-5">
                <asp:TextBox ID="txtSearch" runat="server"
                    CssClass="form-control"
                    placeholder="Search task or project..."
                    AutoPostBack="true"
                    OnTextChanged="txtSearch_TextChanged">
                </asp:TextBox>
            </div>

            <div class="col-md-3">
                <asp:DropDownList ID="ddlStatus" runat="server"
                    CssClass="form-select"
                    AutoPostBack="true"
                    OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged">
                    <asp:ListItem Value="All">All Statuses</asp:ListItem>
                    <asp:ListItem Value="Pending">Pending</asp:ListItem>
                    <asp:ListItem Value="Inprogress">In Progress</asp:ListItem>
                    <asp:ListItem Value="Onhold">On Hold</asp:ListItem>
                    <asp:ListItem Value="Completed">Completed</asp:ListItem>
                </asp:DropDownList>
            </div>
        </div>

        <div class="priority-filters mb-4">
            <asp:LinkButton ID="lnkAll" runat="server" Text="All"
                CommandArgument="All" CssClass="btn btn-sm"
                OnClick="PriorityFilter_Click" />

            <asp:LinkButton ID="lnkHigh" runat="server" Text="High"
                CommandArgument="High" CssClass="btn btn-sm"
                OnClick="PriorityFilter_Click" />

            <asp:LinkButton ID="lnkMedium" runat="server" Text="Medium"
                CommandArgument="Medium" CssClass="btn btn-sm"
                OnClick="PriorityFilter_Click" />

            <asp:LinkButton ID="lnkLow" runat="server" Text="Low"
                CommandArgument="Low" CssClass="btn btn-sm"
                OnClick="PriorityFilter_Click" />
        </div>

        <div class="row">

            <!-- Pending -->
            <div class="col-md-3">
                <div class="board-card">
                    <h5 class="status-heading">Pending</h5>

                    <asp:Repeater ID="rptPending" runat="server">
                        <ItemTemplate>
                            <div class="task-card">
                                <strong><%# Eval("Title") %></strong>
                                <p class="text-muted mt-2"><%# Eval("ProjectName") %></p>
                                <span class="badge bg-warning text-dark"><%# Eval("Priority") %></span>

                                <div class="progress mt-3">
                                    <div class="progress-bar" style='<%# "width:" + Eval("Percentage") + "%" %>'></div>
                                </div>

                                <small><%# Eval("Percentage") %>% completed</small>

                                <p class="mt-2 mb-0">
                                    <small>Due: <%# Convert.ToDateTime(Eval("DueDate")).ToString("dd MMM yyyy") %></small>
                                </p>

                                <div class="member-list">
                                    <asp:Repeater ID="rptMembers" runat="server" DataSource='<%# Eval("Members") %>'>
                                        <ItemTemplate>
                                            <%# string.IsNullOrEmpty(Eval("ProfilePicture").ToString()) ?
                                                "<span class='member-initial' title='" + Eval("FullName") + "'>" + Eval("FullName").ToString().Substring(0,1).ToUpper() + "</span>" :
                                                "<img title='" + Eval("FullName") + "' src='" + ResolveUrl("~/" + Eval("ProfilePicture").ToString().TrimStart('~', '/')) + "' width='32' height='32' style='width:32px;height:32px;max-width:32px;max-height:32px;object-fit:cover;border-radius:50%;' />" %>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>

            <!-- In Progress -->
            <div class="col-md-3">
                <div class="board-card">
                    <h5 class="status-heading">In Progress</h5>

                    <asp:Repeater ID="rptInprogress" runat="server">
                        <ItemTemplate>
                            <div class="task-card">
                                <strong><%# Eval("Title") %></strong>
                                <p class="text-muted mt-2"><%# Eval("ProjectName") %></p>
                                <span class="badge bg-info text-dark"><%# Eval("Priority") %></span>

                                <div class="progress mt-3">
                                    <div class="progress-bar" style='<%# "width:" + Eval("Percentage") + "%" %>'></div>
                                </div>

                                <small><%# Eval("Percentage") %>% completed</small>

                                <p class="mt-2 mb-0">
                                    <small>Due: <%# Convert.ToDateTime(Eval("DueDate")).ToString("dd MMM yyyy") %></small>
                                </p>

                                <div class="member-list">
                                    <asp:Repeater ID="rptMembers" runat="server" DataSource='<%# Eval("Members") %>'>
                                        <ItemTemplate>
                                            <%# string.IsNullOrEmpty(Eval("ProfilePicture").ToString()) ?
                                                "<span class='member-initial' title='" + Eval("FullName") + "'>" + Eval("FullName").ToString().Substring(0,1).ToUpper() + "</span>" :
                                                "<img title='" + Eval("FullName") + "' src='" + ResolveUrl("~/" + Eval("ProfilePicture").ToString().TrimStart('~', '/')) + "' width='32' height='32' style='width:32px;height:32px;max-width:32px;max-height:32px;object-fit:cover;border-radius:50%;' />" %>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>

            <!-- On Hold -->
            <div class="col-md-3">
                <div class="board-card">
                    <h5 class="status-heading">On Hold</h5>

                    <asp:Repeater ID="rptOnhold" runat="server">
                        <ItemTemplate>
                            <div class="task-card">
                                <strong><%# Eval("Title") %></strong>
                                <p class="text-muted mt-2"><%# Eval("ProjectName") %></p>
                                <span class="badge bg-secondary"><%# Eval("Priority") %></span>

                                <div class="progress mt-3">
                                    <div class="progress-bar" style='<%# "width:" + Eval("Percentage") + "%" %>'></div>
                                </div>

                                <small><%# Eval("Percentage") %>% completed</small>

                                <p class="mt-2 mb-0">
                                    <small>Due: <%# Convert.ToDateTime(Eval("DueDate")).ToString("dd MMM yyyy") %></small>
                                </p>

                                <div class="member-list">
                                    <asp:Repeater ID="rptMembers" runat="server" DataSource='<%# Eval("Members") %>'>
                                        <ItemTemplate>
                                            <%# string.IsNullOrEmpty(Eval("ProfilePicture").ToString()) ?
                                                "<span class='member-initial' title='" + Eval("FullName") + "'>" + Eval("FullName").ToString().Substring(0,1).ToUpper() + "</span>" :
                                                "<img title='" + Eval("FullName") + "' src='" + ResolveUrl("~/" + Eval("ProfilePicture").ToString().TrimStart('~', '/')) + "' width='32' height='32' style='width:32px;height:32px;max-width:32px;max-height:32px;object-fit:cover;border-radius:50%;' />" %>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>

            <!-- Completed -->
            <div class="col-md-3">
                <div class="board-card">
                    <h5 class="status-heading">Completed</h5>

                    <asp:Repeater ID="rptCompleted" runat="server">
                        <ItemTemplate>
                            <div class="task-card">
                                <strong><%# Eval("Title") %></strong>
                                <p class="text-muted mt-2"><%# Eval("ProjectName") %></p>
                                <span class="badge bg-success"><%# Eval("Priority") %></span>

                                <div class="progress mt-3">
                                    <div class="progress-bar" style='<%# "width:" + Eval("Percentage") + "%" %>'></div>
                                </div>

                                <small><%# Eval("Percentage") %>% completed</small>

                                <p class="mt-2 mb-0">
                                    <small>Due: <%# Convert.ToDateTime(Eval("DueDate")).ToString("dd MMM yyyy") %></small>
                                </p>

                                <div class="member-list">
                                    <asp:Repeater ID="rptMembers" runat="server" DataSource='<%# Eval("Members") %>'>
                                        <ItemTemplate>
                                            <%# string.IsNullOrEmpty(Eval("ProfilePicture").ToString()) ?
                                                "<span class='member-initial' title='" + Eval("FullName") + "'>" + Eval("FullName").ToString().Substring(0,1).ToUpper() + "</span>" :
                                                "<img title='" + Eval("FullName") + "' src='" + ResolveUrl("~/" + Eval("ProfilePicture").ToString().TrimStart('~', '/')) + "' width='32' height='32' style='width:32px;height:32px;max-width:32px;max-height:32px;object-fit:cover;border-radius:50%;' />" %>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>

        </div>
    </div>

</asp:Content>
