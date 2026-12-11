<%@ Page Title="Tickets"
    Language="C#"
    MasterPageFile="~/Controller/Admin.Master"
    AutoEventWireup="true"
    CodeBehind="AdminTickets.aspx.cs"
    Inherits="HRMS.Controller.Admin.AdminTickets" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <style>
        .ticket-item .card {
            border-radius: 8px;
        }

        .ticket-category {
            color: #2196f3;
            font-weight: 600;
        }

        .ticket-priority {
            padding: 6px 12px;
            border-radius: 5px;
            font-size: 12px;
        }

        .priority-High {
            background: #dc3545;
            color: white;
        }

        .priority-Medium {
            background: #ffc107;
            color: #212529;
        }

        .priority-Low {
            background: #198754;
            color: white;
        }

        .ticket-status {
            border: 1px solid #adb5bd;
            padding: 3px 8px;
            border-radius: 5px;
            font-size: 12px;
        }

        .ticket-summary {
            min-height: 150px;
        }

        .ticket-message {
            display: block;
            margin-bottom: 15px;
        }


        /* Ticket dashboard cards */
        .ticket-summary {
            min-height: 178px;
            height: 100%;
            border: 1px solid #e5e7eb;
            border-radius: 8px;
            box-shadow: 0 2px 5px rgba(0,0,0,0.04);
        }

            .ticket-summary .card-body {
                position: relative;
                padding: 20px;
                overflow: hidden;
            }

        .summary-icon {
            width: 55px;
            height: 55px;
            border-radius: 50%;
            display: flex;
            align-items: center;
            justify-content: center;
            border: 1px dashed currentColor;
            font-size: 24px;
            margin-bottom: 12px;
        }

        .summary-total {
            color: #f07835;
            background: #fff3e9;
        }

        .summary-progress {
            color: #e9ad18;
            background: #fff8df;
        }

        .summary-high {
            color: #dc3545;
            background: #ffeded;
        }

        .summary-low {
            color: #20b486;
            background: #e5f8f1;
        }

        .summary-title {
            color: #687078;
            font-size: 13px;
            margin-bottom: 2px;
        }

        .summary-count {
            font-size: 22px;
            font-weight: 700;
            color: #202b3c;
            margin: 0;
        }

        .summary-badge {
            position: absolute;
            top: 18px;
            right: 16px;
            background: #eeeeee;
            color: #343a40;
            font-size: 11px;
            padding: 4px 7px;
            border-radius: 4px;
        }

        .summary-chart {
            position: absolute;
            right: 15px;
            bottom: 20px;
            height: 85px;
            display: flex;
            align-items: flex-end;
            gap: 4px;
        }

            .summary-chart span {
                display: block;
                width: 6px;
                border: 1px solid currentColor;
                opacity: .8;
            }

        .chart-blue {
            color: #55aee5;
        }

        .chart-orange {
            color: #f5a64e;
        }

        .chart-pink {
            color: #e875a2;
        }

        .chart-green {
            color: #64c8bd;
        }

        .chart-blue span {
            background: #83c7ef;
        }

        .chart-orange span {
            background: #f8bd78;
        }

        .chart-pink span {
            background: #f39abb;
        }

        .chart-green span {
            background: #8ad9d0;
        }
    </style>


    <div class="container-fluid">

        <!-- Page Heading -->
        <div class="d-flex justify-content-between align-items-center flex-wrap mb-4">
            <div>
                <h2 class="mb-1">Tickets</h2>
                <nav>
                    <ol class="breadcrumb mb-0">
                        <li class="breadcrumb-item">Admin</li>
                        <li class="breadcrumb-item active">Tickets</li>
                    </ol>
                </nav>
            </div>

            <div class="d-flex align-items-center flex-wrap gap-2">

                <!-- List / Grid buttons -->
                <div class="border rounded p-1 bg-white">
                    <button type="button" id="listViewBtn"
                        class="btn btn-sm btn-outline-secondary">
                        <i class="ti ti-list"></i>
                    </button>

                    <button type="button" id="cardViewBtn"
                        class="btn btn-sm btn-primary">
                        <i class="ti ti-layout-grid"></i>
                    </button>
                </div>

        
                <!-- Export Dropdown -->
                <div class="dropdown">
                    <button type="button"
                        class="btn btn-white border dropdown-toggle"
                        data-bs-toggle="dropdown">
                        Export
   
                    </button>

                    <ul class="dropdown-menu dropdown-menu-end">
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


                <!-- Add Category -->
                <button type="button"
                    class="btn btn-primary"
                    data-bs-toggle="modal"
                    data-bs-target="#createCategoryModal">
                    <i class="ti ti-circle-plus me-1"></i>
                    Add Category
               
               
                </button>

                <!-- Add Ticket -->
                <button type="button"
                    class="btn btn-primary"
                    data-bs-toggle="modal"
                    data-bs-target="#createTicketModal">
                    <i class="ti ti-circle-plus me-1"></i>
                    Add New Ticket
               
               
                </button>

            </div>
        </div>

        <asp:Label ID="lblMessage" runat="server"
            CssClass="alert alert-info ticket-message"
            Visible="false">
        </asp:Label>

        <!-- Dashboard Cards -->

        <!-- Dashboard Cards -->
        <div class="row mb-4">

            <!-- Total Tickets -->
            <div class="col-xl-3 col-md-6 mb-3">
                <div class="card ticket-summary">
                    <div class="card-body">

                        <span class="summary-badge">Overview</span>

                        <div class="summary-icon summary-total">
                            <i class="ti ti-folder-open"></i>
                        </div>

                        <div class="summary-title">Total Tickets</div>

                        <h3 class="summary-count">
                            <asp:Label ID="lblTotalTickets" runat="server" Text="0" />
                        </h3>

                        <div class="summary-chart chart-blue">
                            <span style="height: 55%"></span>
                            <span style="height: 75%"></span>
                            <span style="height: 45%"></span>
                            <span style="height: 65%"></span>
                            <span style="height: 85%"></span>
                            <span style="height: 60%"></span>
                            <span style="height: 95%"></span>
                            <span style="height: 70%"></span>
                        </div>

                    </div>
                </div>
            </div>

            <!-- In Progress Tickets -->
            <div class="col-xl-3 col-md-6 mb-3">
                <div class="card ticket-summary">
                    <div class="card-body">

                        <span class="summary-badge">In Progress</span>

                        <div class="summary-icon summary-progress">
                            <i class="ti ti-folder"></i>
                        </div>

                        <div class="summary-title">In Progress Tickets</div>

                        <h3 class="summary-count">
                            <asp:Label ID="lblInProgressTickets" runat="server" Text="0" />
                        </h3>

                        <div class="summary-chart chart-orange">
                            <span style="height: 45%"></span>
                            <span style="height: 65%"></span>
                            <span style="height: 80%"></span>
                            <span style="height: 55%"></span>
                            <span style="height: 75%"></span>
                            <span style="height: 90%"></span>
                            <span style="height: 60%"></span>
                            <span style="height: 100%"></span>
                        </div>

                    </div>
                </div>
            </div>

            <!-- High Priority Tickets -->
            <div class="col-xl-3 col-md-6 mb-3">
                <div class="card ticket-summary">
                    <div class="card-body">

                        <span class="summary-badge">High Priority</span>

                        <div class="summary-icon summary-high">
                            <i class="ti ti-alert-circle"></i>
                        </div>

                        <div class="summary-title">High Priority Tickets</div>

                        <h3 class="summary-count">
                            <asp:Label ID="lblHighPriorityTickets" runat="server" Text="0" />
                        </h3>

                        <div class="summary-chart chart-pink">
                            <span style="height: 90%"></span>
                            <span style="height: 65%"></span>
                            <span style="height: 80%"></span>
                            <span style="height: 55%"></span>
                            <span style="height: 40%"></span>
                            <span style="height: 75%"></span>
                            <span style="height: 100%"></span>
                            <span style="height: 60%"></span>
                        </div>

                    </div>
                </div>
            </div>

            <!-- Low Priority Tickets -->
            <div class="col-xl-3 col-md-6 mb-3">
                <div class="card ticket-summary">
                    <div class="card-body">

                        <span class="summary-badge">Low Priority</span>

                        <div class="summary-icon summary-low">
                            <i class="ti ti-folder-check"></i>
                        </div>

                        <div class="summary-title">Low Priority Tickets</div>

                        <h3 class="summary-count">
                            <asp:Label ID="lblLowPriorityTickets" runat="server" Text="0" />
                        </h3>

                        <div class="summary-chart chart-green">
                            <span style="height: 65%"></span>
                            <span style="height: 85%"></span>
                            <span style="height: 55%"></span>
                            <span style="height: 95%"></span>
                            <span style="height: 70%"></span>
                            <span style="height: 100%"></span>
                            <span style="height: 80%"></span>
                            <span style="height: 60%"></span>
                        </div>

                    </div>
                </div>
            </div>

        </div>


        <!-- Ticket List and Filters -->
        <div class="card mb-4">
            <div class="card-body">
                <div class="d-flex justify-content-between align-items-center flex-wrap gap-3">

                    <h5 class="mb-0">Ticket List</h5>

                    <div class="d-flex align-items-center flex-wrap gap-3">

                        <div>
                            <label class="form-label mb-1">Priority:</label>
                            <select id="priorityFilter" class="form-select form-select-sm">
                                <option value="All">All</option>
                                <option value="High">High</option>
                                <option value="Medium">Medium</option>
                                <option value="Low">Low</option>
                            </select>
                        </div>

                        <div>
                            <label class="form-label mb-1">Status:</label>
                            <select id="statusFilter" class="form-select form-select-sm">
                                <option value="All">All</option>
                                <option value="Open">Open</option>
                                <option value="In Progress">In Progress</option>
                                <option value="Hold">Hold</option>
                                <option value="Pending">Pending</option>
                            </select>
                        </div>

                        <div>
                            <label class="form-label mb-1">Sort by:</label>
                            <select id="sortByDate" class="form-select form-select-sm">
                                <option value="Newest">Newest First</option>
                                <option value="Oldest">Oldest First</option>
                            </select>
                        </div>

                    </div>
                </div>
            </div>
        </div>

        <!-- Ticket Content -->
        <div class="row">

            <!-- Main Ticket List -->
            <div class="col-xl-9 col-md-8">

                <!-- List View -->
                <div id="listView">

                    <asp:Repeater ID="rptTicketList" runat="server">
                        <ItemTemplate>

                            <div class="card mb-3 ticket-item"
                                data-priority='<%# Eval("Priority") %>'
                                data-status='<%# Eval("Status") %>'
                                data-createdat='<%# Eval("CreatedAt", "{0:yyyy-MM-ddTHH:mm:ss}") %>'>

                                <div class="card-header d-flex justify-content-between align-items-center">
                                    <h5 class="ticket-category mb-0">
                                        <%#: Eval("EventCategory") %>
                                    </h5>

                                    <span class='ticket-priority priority-<%# Eval("Priority") %>'>
                                        <%#: Eval("Priority") %>
                                    </span>
                                </div>

                                <div class="card-body">

                                    <span class="badge bg-info rounded-pill mb-3">Ticket ID: <%#: Eval("TicketId") %>
                                    </span>

                                    <div class="d-flex align-items-center gap-2 flex-wrap">
                                        <h5 class="mb-0">
                                            <%#: Eval("TicketTitle") %>
                                        </h5>

                                        <span class="ticket-status">
                                            <%#: Eval("Status") %>
                                        </span>
                                    </div>

                                    <div class="d-flex justify-content-between flex-wrap mt-3">
                                        <p class="mb-1">
                                            Assigned to:
                                           
                                           

                                            <%#: Eval("AssignedToName") %>
                                        </p>

                                        <p class="mb-1">
                                            Assigned by:
                                           
                                           

                                            <%#: Eval("AssignedByName") %>
                                        </p>

                                        <p class="mb-1">
                                            <%# Eval("CreatedAt", "{0:dd-MMM-yyyy hh:mm tt}") %>
                                        </p>
                                    </div>

                                    <p class="text-muted mt-2 mb-0">
                                        <%#: Eval("TicketDescription") %>
                                    </p>

                                </div>
                            </div>

                        </ItemTemplate>
                    </asp:Repeater>

                </div>

                <!-- Grid View -->
                <div id="cardView" class="row d-none">

                    <asp:Repeater ID="rptTicketCards" runat="server">
                        <ItemTemplate>

                            <div class="col-xl-4 col-lg-6 mb-3 ticket-item"
                                data-priority='<%# Eval("Priority") %>'
                                data-status='<%# Eval("Status") %>'
                                data-createdat='<%# Eval("CreatedAt", "{0:yyyy-MM-ddTHH:mm:ss}") %>'>

                                <div class="card h-100">
                                    <div class="card-body">

                                        <h6 class="text-center">
                                            <%#: Eval("TicketTitle") %>
                                        </h6>

                                        <p class="text-center">
                                            <span class="badge bg-info">Ticket - <%#: Eval("TicketId") %>
                                            </span>
                                        </p>

                                        <hr />

                                        <div class="d-flex justify-content-between mb-3">
                                            <span>Category</span>
                                            <strong><%#: Eval("EventCategory") %></strong>
                                        </div>

                                        <div class="d-flex justify-content-between mb-3">
                                            <span>Status</span>
                                            <span class="badge bg-secondary">
                                                <%#: Eval("Status") %>
                                            </span>
                                        </div>

                                        <div class="d-flex justify-content-between">
                                            <span>Priority</span>
                                            <span class='ticket-priority priority-<%# Eval("Priority") %>'>
                                                <%#: Eval("Priority") %>
                                            </span>
                                        </div>

                                    </div>
                                </div>

                            </div>

                        </ItemTemplate>
                    </asp:Repeater>

                </div>

                <asp:Label ID="lblNoTickets" runat="server"
                    Text="No tickets found."
                    CssClass="text-muted"
                    Visible="false">
                </asp:Label>

            </div>

            <!-- Category Sidebar -->
            <div class="col-xl-3 col-md-4">

                <div class="card">
                    <div class="card-body p-0">

                        <h5 class="p-3 mb-0">Categories</h5>

                        <asp:Repeater ID="rptCategories" runat="server">
                            <ItemTemplate>

                                <div class="d-flex justify-content-between align-items-center border-top p-3">

                                    <span>
                                        <%#: Eval("CategoryName") %>
                                    </span>

                                    <span class="badge bg-dark rounded-circle">
                                        <%#: Eval("TicketCount") %>
                                    </span>

                                </div>

                            </ItemTemplate>
                        </asp:Repeater>

                    </div>
                </div>

            </div>

        </div>

    </div>

    <!-- Create Ticket Modal -->
    <div class="modal fade" id="createTicketModal" tabindex="-1">
        <div class="modal-dialog">
            <div class="modal-content">

                <div class="modal-header">
                    <h5 class="modal-title">Create Ticket</h5>
                    <button type="button" class="btn-close"
                        data-bs-dismiss="modal">
                    </button>
                </div>

                <div class="modal-body">

                    <div class="mb-3">
                        <label class="form-label">Ticket Title</label>
                        <asp:TextBox ID="txtTicketTitle" runat="server"
                            CssClass="form-control" MaxLength="200" />
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Event Category</label>
                        <asp:DropDownList ID="ddlEventCategory" runat="server"
                            CssClass="form-select">
                        </asp:DropDownList>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Subject</label>
                        <asp:TextBox ID="txtSubject" runat="server"
                            CssClass="form-control" MaxLength="200" />
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Assign To</label>
                        <asp:DropDownList ID="ddlAssignedTo" runat="server"
                            CssClass="form-select">
                        </asp:DropDownList>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Priority</label>
                        <asp:DropDownList ID="ddlPriority" runat="server"
                            CssClass="form-select">
                            <asp:ListItem Text="Low" Value="Low" />
                            <asp:ListItem Text="Medium" Value="Medium" />
                            <asp:ListItem Text="High" Value="High" />
                        </asp:DropDownList>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Status</label>
                        <asp:DropDownList ID="ddlStatus" runat="server"
                            CssClass="form-select">
                            <asp:ListItem Text="Open" Value="Open" />
                            <asp:ListItem Text="In Progress" Value="In Progress" />
                            <asp:ListItem Text="Hold" Value="Hold" />
                            <asp:ListItem Text="Closed" Value="Closed" />
                        </asp:DropDownList>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Description</label>
                        <asp:TextBox ID="txtDescription" runat="server"
                            CssClass="form-control"
                            TextMode="MultiLine" Rows="3" />
                    </div>

                </div>

                <div class="modal-footer">
                    <button type="button" class="btn btn-light"
                        data-bs-dismiss="modal">
                        Cancel
                   
                   
                    </button>

                    <asp:Button ID="btnCreateTicket" runat="server"
                        Text="Create"
                        CssClass="btn btn-primary"
                        OnClick="btnCreateTicket_Click"
                        CausesValidation="false" />
                </div>

            </div>
        </div>
    </div>

    <!-- Create Category Modal -->
    <div class="modal fade" id="createCategoryModal" tabindex="-1">
        <div class="modal-dialog">
            <div class="modal-content">

                <div class="modal-header">
                    <h5 class="modal-title">Create Category</h5>
                    <button type="button" class="btn-close"
                        data-bs-dismiss="modal">
                    </button>
                </div>

                <div class="modal-body">

                    <label class="form-label">Category Name</label>

                    <asp:TextBox ID="txtCategoryName" runat="server"
                        CssClass="form-control" MaxLength="200" />

                </div>

                <div class="modal-footer">

                    <button type="button" class="btn btn-light"
                        data-bs-dismiss="modal">
                        Cancel
                   
                   
                    </button>

                    <asp:Button ID="btnCreateCategory" runat="server"
                        Text="Create"
                        CssClass="btn btn-primary"
                        OnClick="btnCreateCategory_Click"
                        CausesValidation="false" />

                </div>

            </div>
        </div>
    </div>

    <!-- JavaScript: List / Grid and Filters -->
    <script type="text/javascript">
// @ts-nocheck

document.addEventListener("DOMContentLoaded", function () {

    /** @type {HTMLElement} */
    var listView = document.getElementById("listView");

    /** @type {HTMLElement} */
    var cardView = document.getElementById("cardView");

    /** @type {HTMLElement} */
    var listButton = document.getElementById("listViewBtn");

    /** @type {HTMLElement} */
    var cardButton = document.getElementById("cardViewBtn");

    /** @type {HTMLSelectElement} */
    var priorityFilter = document.getElementById("priorityFilter");

    /** @type {HTMLSelectElement} */
    var statusFilter = document.getElementById("statusFilter");

    /** @type {HTMLSelectElement} */
    var sortByDate = document.getElementById("sortByDate");

    // List view
    listButton.addEventListener("click", function () {
        listView.classList.remove("d-none");
        cardView.classList.add("d-none");

        listButton.classList.add("btn-primary");
        cardButton.classList.remove("btn-primary");
    });

    // Grid view
    cardButton.addEventListener("click", function () {
        cardView.classList.remove("d-none");
        listView.classList.add("d-none");

        cardButton.classList.add("btn-primary");
        listButton.classList.remove("btn-primary");
    });

    // Filters and sorting
    function applyFilters() {

        var selectedPriority = priorityFilter.value;
        var selectedStatus = statusFilter.value;
        var sortOrder = sortByDate.value;

        var views = [listView, cardView];

        views.forEach(function (view) {

            var tickets = Array.from(
                view.querySelectorAll(".ticket-item")
            );

            tickets.forEach(function (ticket) {

                var priority = ticket.getAttribute("data-priority");
                var status = ticket.getAttribute("data-status");

                var priorityMatch =
                    selectedPriority === "All" ||
                    priority === selectedPriority;

                var statusMatch =
                    selectedStatus === "All" ||
                    status === selectedStatus;

                ticket.classList.toggle(
                    "d-none",
                    !(priorityMatch && statusMatch)
                );

            });

            tickets.sort(function (a, b) {

                var dateA = Date.parse(
                    a.getAttribute("data-createdat") || ""
                ) || 0;

                var dateB = Date.parse(
                    b.getAttribute("data-createdat") || ""
                ) || 0;

                return sortOrder === "Newest"
                    ? dateB - dateA
                    : dateA - dateB;
            });

            tickets.forEach(function (ticket) {
                view.appendChild(ticket);
            });

        });
    }

    priorityFilter.addEventListener("change", applyFilters);
    statusFilter.addEventListener("change", applyFilters);
    sortByDate.addEventListener("change", applyFilters);

    applyFilters();

});



</script>

</asp:Content>

