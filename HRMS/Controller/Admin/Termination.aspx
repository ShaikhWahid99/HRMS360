
<%@ Page Title="Termination"
    Language="C#"
    MasterPageFile="~/Controller/Admin.Master"
    AutoEventWireup="true"
    CodeBehind="Termination.aspx.cs"
    Inherits="HRMS.Controller.Termination" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="head"
    runat="server">
</asp:Content>

<asp:Content ID="Content2"
    ContentPlaceHolderID="ContentPlaceHolder1"
    runat="server">

    <!-- PAGE HEADER -->

    <div class="d-md-flex d-block align-items-center justify-content-between page-breadcrumb mb-3">

        <div class="my-auto mb-2">

            <h2 class="mb-1">Termination</h2>

            <nav>
                <ol class="breadcrumb mb-0">

                    <li class="breadcrumb-item">
                        <a href="#">
                            <i class="ti ti-smart-home"></i>
                        </a>
                    </li>

                    <li class="breadcrumb-item">Performance</li>

                    <li class="breadcrumb-item active">
                        Termination
                    </li>

                </ol>
            </nav>

        </div>


        <div class="d-flex align-items-center">

            <button type="button"
                class="btn btn-primary d-flex align-items-center"
                data-bs-toggle="modal"
                data-bs-target="#addTerminationModal">

                <i class="ti ti-circle-plus me-2"></i>
                Add Termination

            </button>

        </div>

    </div>


    <!-- TERMINATION LIST -->

    <div class="card">

        <div class="card-header d-flex align-items-center justify-content-between flex-wrap">

            <h5>Termination List</h5>

            <div class="d-flex align-items-center flex-wrap">


                <!-- SORT BY -->

                <div class="dropdown me-2">

                    <a href="#"
                        class="dropdown-toggle btn btn-white fs-12"
                        data-bs-toggle="dropdown">

                        <span class="fs-12 me-1">Sort By:</span>

                        <span id="terminationSortLabel">
                            Descending
                        </span>

                    </a>

                    <ul class="dropdown-menu dropdown-menu-end p-3">

                        <li>
                            <a href="#"
                                class="dropdown-item"
                                data-termination-sort="asc">

                                Ascending

                            </a>
                        </li>

                        <li>
                            <a href="#"
                                class="dropdown-item"
                                data-termination-sort="desc">

                                Descending

                            </a>
                        </li>

                    </ul>

                </div>


                <!-- DATE FILTER -->

                <div class="dropdown">

                    <select id="dateFilter"
                        class="form-select">

                        <option value="all">All Records</option>

                        <option value="today">Today</option>

                        <option value="tomorrow">Tomorrow</option>

                        <option value="last7days">Last 7 Days</option>

                        <option value="lastmonth">Last Month</option>

                    </select>

                </div>

            </div>

        </div>


        <!-- TABLE -->

        <div class="card-body">

            <div class="table-responsive">

                <table class="table"
                    id="terminationTable">

                    <thead>

                        <tr>

                            <th>Employee Name</th>

                            <th>Termination Type</th>

                            <th>Notice Date</th>

                            <th>Resign Date</th>

                            <th>Reason</th>

                            <th>Action</th>

                        </tr>

                    </thead>


                    <tbody id="terminationTableBody">

                        <asp:Repeater ID="rptTerminations"
                            runat="server"
                            OnItemCommand="rptTerminations_ItemCommand">

                            <ItemTemplate>

                                <tr>

                                    <!-- EMPLOYEE NAME -->

                                    <td>

                                        <div class="d-flex align-items-center">

                                            <img src='<%# GetProfilePicture(Eval("ProfilePicture")) %>'
                                                style="width:40px;
                                                       height:40px;
                                                       border-radius:50%;
                                                       object-fit:cover;"
                                                class="me-2" />

                                            <%#: Eval("EmployeeName") %>

                                        </div>

                                    </td>


                                    <!-- TERMINATION TYPE -->

                                    <td>
                                        <%#: Eval("TerminationType") %>
                                    </td>


                                    <!-- NOTICE DATE -->

                                    <td data-order='<%# Eval("NoticeDate", "{0:yyyy-MM-dd}") %>'>

                                        <%# Eval("NoticeDate", "{0:dd-MM-yyyy}") %>

                                    </td>


                                    <!-- RESIGN DATE -->

                                    <td data-order='<%# Eval("ResignDate", "{0:yyyy-MM-dd}") %>'>

                                        <%# Eval("ResignDate", "{0:dd-MM-yyyy}") %>

                                    </td>


                                    <!-- REASON -->

                                    <td>
                                        <%#: Eval("Reason") %>
                                    </td>


                                    <!-- ACTION -->

                                    <td>

                                        <!-- EDIT -->

                                        <asp:LinkButton ID="btnEditTermination"
                                            runat="server"
                                            CommandName="EditTermination"
                                            CommandArgument='<%# Eval("TerminationId") %>'
                                            CausesValidation="false"
                                            CssClass="me-2"
                                            Style="color:#333;"
                                            ToolTip="Edit">

                                            <i class="ti ti-edit"></i>

                                        </asp:LinkButton>


                                        <!-- DELETE -->

                                        <asp:LinkButton ID="btnDeleteTermination"
                                            runat="server"
                                            CommandName="DeleteTermination"
                                            CommandArgument='<%# Eval("TerminationId") %>'
                                            CausesValidation="false"
                                            CssClass="text-dark"
                                            ToolTip="Delete"
                                            OnClientClick="return confirm('Are you sure you want to delete this termination?');">

                                            <i class="ti ti-trash"></i>

                                        </asp:LinkButton>

                                    </td>

                                </tr>

                            </ItemTemplate>

                        </asp:Repeater>

                    </tbody>

                </table>

            </div>

        </div>

    </div>


    <!-- ADD TERMINATION MODAL -->

    <div class="modal fade"
        id="addTerminationModal"
        tabindex="-1"
        aria-hidden="true">

        <div class="modal-dialog modal-lg">

            <div class="modal-content">

                <div class="modal-header">

                    <h5 class="modal-title">
                        Add Termination
                    </h5>

                    <button type="button"
                        class="btn-close"
                        data-bs-dismiss="modal">
                    </button>

                </div>


                <div class="modal-body">

                    <div id="addTerminationPartial">


                        <!-- EMPLOYEE -->

                        <div class="mb-3">

                            <label class="form-label">
                                Employee
                            </label>

                            <asp:DropDownList ID="ddlEmployee"
                                runat="server"
                                CssClass="form-select">

                                <asp:ListItem Value="">
                                    Select Employee
                                </asp:ListItem>

                            </asp:DropDownList>

                        </div>


                        <!-- TERMINATION TYPE -->

                        <div class="mb-3">

                            <label class="form-label">
                                Termination Type
                            </label>

                            <asp:DropDownList ID="ddlTerminationType"
                                runat="server"
                                CssClass="form-select">

                                <asp:ListItem Value="">
                                    Select Termination Type
                                </asp:ListItem>

                                <asp:ListItem Value="Retirement">
                                    Retirement
                                </asp:ListItem>

                                <asp:ListItem Value="Lack of Skills">
                                    Lack of Skills
                                </asp:ListItem>

                                <asp:ListItem Value="Insubordination">
                                    Insubordination
                                </asp:ListItem>

                            </asp:DropDownList>

                        </div>


                        <!-- NOTICE DATE -->

                        <div class="mb-3">

                            <label class="form-label">
                                Notice Date
                            </label>

                            <asp:TextBox ID="txtNoticeDate"
                                runat="server"
                                TextMode="Date"
                                CssClass="form-control" />

                        </div>


                        <!-- RESIGN DATE -->

                        <div class="mb-3">

                            <label class="form-label">
                                Resign Date
                            </label>

                            <asp:TextBox ID="txtResignDate"
                                runat="server"
                                TextMode="Date"
                                CssClass="form-control" />

                        </div>


                        <!-- REASON -->

                        <div class="mb-3">

                            <label class="form-label">
                                Reason
                            </label>

                            <asp:TextBox ID="txtReason"
                                runat="server"
                                TextMode="MultiLine"
                                MaxLength="500"
                                CssClass="form-control" />

                        </div>


                        <!-- SUBMIT -->

                        <asp:Button ID="btnAddTermination"
                            runat="server"
                            Text="Submit"
                            CssClass="btn btn-primary"
                            OnClick="btnAddTermination_Click" />

                    </div>

                </div>

            </div>

        </div>

    </div>


    <!-- EDIT TERMINATION MODAL -->

    <div class="modal fade"
        id="editTerminationModal"
        tabindex="-1"
        aria-hidden="true">

        <div class="modal-dialog modal-lg">

            <div class="modal-content">

                <div class="modal-header">

                    <h5 class="modal-title">
                        Edit Termination
                    </h5>

                    <button type="button"
                        class="btn-close"
                        data-bs-dismiss="modal">
                    </button>

                </div>


                <div class="modal-body">

                    <div id="editTerminationPartial">

                        <asp:HiddenField ID="hfTerminationId"
                            runat="server" />


                        <!-- EMPLOYEE -->

                        <div class="mb-3">

                            <label class="form-label">
                                Employee
                            </label>

                            <asp:DropDownList ID="ddlEditEmployee"
                                runat="server"
                                CssClass="form-select">
                            </asp:DropDownList>

                        </div>


                        <!-- TERMINATION TYPE -->

                        <div class="mb-3">

                            <label class="form-label">
                                Termination Type
                            </label>

                            <asp:DropDownList ID="ddlEditTerminationType"
                                runat="server"
                                CssClass="form-select">

                                <asp:ListItem Value="">
                                    Select Termination Type
                                </asp:ListItem>

                                <asp:ListItem Value="Retirement">
                                    Retirement
                                </asp:ListItem>

                                <asp:ListItem Value="Lack of Skills">
                                    Lack of Skills
                                </asp:ListItem>

                                <asp:ListItem Value="Insubordination">
                                    Insubordination
                                </asp:ListItem>

                            </asp:DropDownList>

                        </div>


                        <!-- NOTICE DATE -->

                        <div class="mb-3">

                            <label class="form-label">
                                Notice Date
                            </label>

                            <asp:TextBox ID="txtEditNoticeDate"
                                runat="server"
                                TextMode="Date"
                                CssClass="form-control" />

                        </div>


                        <!-- RESIGN DATE -->

                        <div class="mb-3">

                            <label class="form-label">
                                Resign Date
                            </label>

                            <asp:TextBox ID="txtEditResignDate"
                                runat="server"
                                TextMode="Date"
                                CssClass="form-control" />

                        </div>


                        <!-- REASON -->

                        <div class="mb-3">

                            <label class="form-label">
                                Reason
                            </label>

                            <asp:TextBox ID="txtEditReason"
                                runat="server"
                                TextMode="MultiLine"
                                MaxLength="500"
                                CssClass="form-control" />

                        </div>


                        <!-- UPDATE -->

                        <asp:Button ID="btnUpdateTermination"
                            runat="server"
                            Text="Update"
                            CssClass="btn btn-primary"
                            OnClick="btnUpdateTermination_Click" />

                    </div>

                </div>

            </div>

        </div>

    </div>


    <!-- DATATABLE SORTING AND DATE FILTER -->

    <script type="text/javascript">

// @ts-nocheck

window.addEventListener('load', function () {

    var jq = window.jQuery;

    if (!jq || !jq.fn || !jq.fn.DataTable) {

        console.error("DataTables is not loaded.");

        return;

    }


    // INITIALIZE DATATABLE

    var table;

    if (jq.fn.DataTable.isDataTable('#terminationTable')) {

        table = jq('#terminationTable').DataTable();

    }
    else {

        table = jq('#terminationTable').DataTable({

            paging: true,

            searching: true,

            ordering: true,

            lengthChange: true,

            pageLength: 10,

            order: [[3, 'desc']],

            language: {
                lengthMenu: "Show _MENU_ entries"
            }

        });

    }


    // SORT BY RESIGN DATE

    document.addEventListener('click', function (e) {

        var target = e.target;

        if (!target) return;

        var sortItem = target.closest(
            '[data-termination-sort]'
        );

        if (!sortItem) return;

        e.preventDefault();

        var direction = sortItem.getAttribute(
            'data-termination-sort'
        );

        document.getElementById(
            'terminationSortLabel'
        ).textContent = sortItem.textContent.trim();

        // Column 3 = Resign Date

        table.order([3, direction]).draw();

    });


    // DATE FILTER

    var selectedFilter = 'all';


    // DATE PARSER: dd-MM-yyyy

    function parseTerminationDate(value) {

        if (!value) return null;

        var parts = value.trim().split('-');

        if (parts.length !== 3) return null;

        var day = parseInt(parts[0], 10);

        var month = parseInt(parts[1], 10) - 1;

        var year = parseInt(parts[2], 10);

        var date = new Date(year, month, day);

        date.setHours(0, 0, 0, 0);

        return date;

    }


    // REGISTER CUSTOM FILTER

    if (!window.terminationDateFilterRegistered) {

        jq.fn.dataTable.ext.search.push(

            function (settings, data, dataIndex) {

                if (settings.nTable.id !== 'terminationTable') {
                    return true;
                }

                if (selectedFilter === 'all') {
                    return true;
                }

                // Column 3 = Resign Date

                var resignationDate =
                    parseTerminationDate(data[3]);

                if (!resignationDate) {
                    return false;
                }

                var today = new Date();

                today.setHours(0, 0, 0, 0);


                // TODAY

                if (selectedFilter === 'today') {

                    return resignationDate.getTime() ===
                        today.getTime();

                }


                // TOMORROW

                if (selectedFilter === 'tomorrow') {

                    var tomorrow = new Date(today);

                    tomorrow.setDate(
                        today.getDate() + 1
                    );

                    return resignationDate.getTime() ===
                        tomorrow.getTime();

                }


                // LAST 7 DAYS

                if (selectedFilter === 'last7days') {

                    var startDate = new Date(today);

                    startDate.setDate(
                        today.getDate() - 6
                    );

                    return resignationDate >= startDate &&
                        resignationDate <= today;

                }


                // LAST MONTH

                if (selectedFilter === 'lastmonth') {

                    var firstDayThisMonth = new Date(
                        today.getFullYear(),
                        today.getMonth(),
                        1
                    );

                    var firstDayLastMonth = new Date(
                        today.getFullYear(),
                        today.getMonth() - 1,
                        1
                    );

                    return resignationDate >= firstDayLastMonth &&
                        resignationDate < firstDayThisMonth;

                }

                return true;

            }

        );

        window.terminationDateFilterRegistered = true;

    }


    // FILTER DROPDOWN CHANGE

    jq('#dateFilter').on('change', function () {

        selectedFilter = jq(this).val();

        table.draw();

    });

});

</script>

</asp:Content>
