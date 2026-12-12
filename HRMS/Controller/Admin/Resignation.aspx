
<%@ Page Title="Resignation" Language="C#"
    MasterPageFile="~/Controller/Admin.Master"
    AutoEventWireup="true"
    CodeBehind="resignation.aspx.cs"
    Inherits="HRMS.Controller.Resignation" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="head"
    runat="server">

    <style>
        #resignationTable td a {
            color: #333;
            font-size: 16px;
            cursor: pointer;
            text-decoration: none;
            margin: 0 8px;
        }

        #resignationTable td a:hover {
            color: #0d6efd;
        }

        #resignationTable td.actions-column {
            text-align: center;
            white-space: nowrap;
        }
    </style>

</asp:Content>


<asp:Content ID="Content2"
    ContentPlaceHolderID="ContentPlaceHolder1"
    runat="server">


    <!-- PAGE HEADING -->

    <div class="d-md-flex d-block align-items-center justify-content-between page-breadcrumb mb-3">

        <div class="my-auto mb-2">

            <h2 class="mb-1">Resignation</h2>

            <nav>
                <ol class="breadcrumb mb-0">

                    <li class="breadcrumb-item">
                        <a href="AdminHome.aspx">
                            <i class="ti ti-smart-home"></i>
                        </a>
                    </li>

                    <li class="breadcrumb-item">
                        Performance
                    </li>

                    <li class="breadcrumb-item active">
                        Resignation
                    </li>

                </ol>
            </nav>

        </div>


        <div class="d-flex my-xl-auto right-content align-items-center flex-wrap">

            <div class="mb-2">

                <a href="AddResignation.aspx"
                   class="btn btn-primary d-flex align-items-center">

                    <i class="ti ti-circle-plus me-2"></i>
                    Add Resignation

                </a>

            </div>

            <div class="head-icons ms-2">

                <a href="javascript:void(0);"
                   data-bs-toggle="tooltip"
                   title="Collapse"
                   id="collapse-header">

                    <i class="ti ti-chevrons-up"></i>

                </a>

            </div>

        </div>

    </div>


    <!-- RESIGNATION LIST -->

    <div class="card">

        <div class="card-header d-flex align-items-center justify-content-between flex-wrap">

            <h5>Resignation List</h5>


            <div class="d-flex align-items-center flex-wrap">


                <!-- SORT BY DROPDOWN -->

                <div class="dropdown me-2">

                    <a href="#"
                       class="dropdown-toggle btn btn-white fs-12"
                       data-bs-toggle="dropdown">

                        <span class="fs-12 me-1">
                            Sort By:
                        </span>

                        <span id="resignationSortLabel">
                            Descending
                        </span>

                    </a>


                    <ul class="dropdown-menu dropdown-menu-end p-3">

                        <li>
                            <a href="#"
                               class="dropdown-item"
                               data-resignation-sort="asc">

                                Ascending

                            </a>
                        </li>

                        <li>
                            <a href="#"
                               class="dropdown-item"
                               data-resignation-sort="desc">

                                Descending

                            </a>
                        </li>

                    </ul>

                </div>


                <!-- FILTER BY DATE DROPDOWN -->

                <div class="dropdown">

                    <a href="#"
                       class="dropdown-toggle btn btn-white fs-12"
                       data-bs-toggle="dropdown">

                        <span class="fs-12 me-1">
                            Filter By Date:
                        </span>

                        <span id="resignationDateLabel">
                            All
                        </span>

                    </a>


                    <ul class="dropdown-menu dropdown-menu-end p-3">

                        <li>
                            <a href="#"
                               class="dropdown-item"
                               data-resignation-filter="today">

                                Today

                            </a>
                        </li>

                        <li>
                            <a href="#"
                               class="dropdown-item"
                               data-resignation-filter="lastweek">

                                Last Week

                            </a>
                        </li>

                        <li>
                            <a href="#"
                               class="dropdown-item"
                               data-resignation-filter="lastmonth">

                                Last Month

                            </a>
                        </li>

                        <li>
                            <a href="#"
                               class="dropdown-item"
                               data-resignation-filter="lastyear">

                                Last Year

                            </a>
                        </li>

                        <li>
                            <a href="#"
                               class="dropdown-item"
                               data-resignation-filter="all">

                                All

                            </a>
                        </li>

                    </ul>

                </div>

            </div>

        </div>


        <!-- RESIGNATION TABLE -->

        <div class="card-body">

            <div class="table-responsive">

                <table class="table"
                       id="resignationTable">

                    <thead>

                        <tr>

                            <th>Resigning Employee</th>

                            <th>Department</th>

                            <th>Reason</th>

                            <th>Notice Date</th>

                            <th>Resignation Date</th>

                            <th class="text-center">
                                Actions
                            </th>

                        </tr>

                    </thead>


                    <tbody>

                        <asp:Repeater ID="rptResignations"
                            runat="server"
                            OnItemCommand="rptResignations_ItemCommand">

                            <ItemTemplate>

                                <tr>

                                    <!-- EMPLOYEE -->

                                    <td>

                                        <div style="display:flex; align-items:center; gap:10px;">

                                            <img src='<%# GetProfilePicture(Eval("ProfilePicture")) %>'
                                                 style="width:40px;
                                                        height:40px;
                                                        border-radius:50%;
                                                        object-fit:cover;
                                                        object-position:center;
                                                        display:block;" />

                                            <span>
                                                <%# Eval("EmployeeName") %>
                                            </span>

                                        </div>

                                    </td>


                                    <!-- DEPARTMENT -->

                                    <td>
                                        <%# Eval("DepartmentName") %>
                                    </td>


                                    <!-- REASON -->

                                    <td>
                                        <%# Eval("Reason") %>
                                    </td>


                                    <!-- NOTICE DATE -->

                                    <td>
                                        <%# Eval("NoticeDate", "{0:yyyy-MM-dd}") %>
                                    </td>


                                    <!-- RESIGNATION DATE -->

                                    <td>
                                        <%# Eval("ResignDate", "{0:yyyy-MM-dd}") %>
                                    </td>


                                    <!-- ACTIONS -->

                                    <td class="actions-column">

                                        <!-- EDIT -->

                                        <asp:LinkButton ID="btnEdit"
                                            runat="server"
                                            CommandName="EditResignation"
                                            CommandArgument='<%# Eval("ResignationId") %>'
                                            ToolTip="Edit">

                                            <i class="ti ti-edit"></i>

                                        </asp:LinkButton>


                                        <!-- DELETE -->

                                        <asp:LinkButton ID="btnDelete"
                                            runat="server"
                                            CommandName="DeleteResignation"
                                            CommandArgument='<%# Eval("ResignationId") %>'
                                            OnClientClick="return confirm('Are you sure you want to delete this resignation?');"
                                            ToolTip="Delete">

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


    <!-- EDIT RESIGNATION POPUP -->

    <div class="modal fade"
         id="editResignationModal"
         tabindex="-1"
         aria-labelledby="editResignationModalLabel"
         aria-hidden="true">

        <div class="modal-dialog">

            <div class="modal-content">


                <!-- MODAL HEADER -->

                <div class="modal-header">

                    <h5 class="modal-title"
                        id="editResignationModalLabel">

                        Edit Resignation

                    </h5>

                    <button type="button"
                        class="btn-close"
                        data-bs-dismiss="modal"
                        aria-label="Close">
                    </button>

                </div>


                <!-- MODAL BODY -->

                <div class="modal-body">

                    <asp:HiddenField ID="hfEditResignationId"
                        runat="server" />

                    <asp:HiddenField ID="hfEditDepartmentId"
                        runat="server" />


                    <!-- EMPLOYEE -->

                    <div class="form-group mb-3">

                        <label>Resigning Employee</label>

                        <asp:DropDownList ID="ddlEditUser"
                            runat="server"
                            CssClass="form-control">
                        </asp:DropDownList>

                    </div>


                    <!-- NOTICE DATE -->

                    <div class="form-group mb-3">

                        <label>Notice Date</label>

                        <asp:TextBox ID="txtEditNoticeDate"
                            runat="server"
                            CssClass="form-control"
                            TextMode="Date">
                        </asp:TextBox>

                    </div>


                    <!-- RESIGNATION DATE -->

                    <div class="form-group mb-3">

                        <label>Resignation Date</label>

                        <asp:TextBox ID="txtEditResignDate"
                            runat="server"
                            CssClass="form-control"
                            TextMode="Date">
                        </asp:TextBox>

                    </div>


                    <!-- REASON -->

                    <div class="form-group mb-3">

                        <label>Reason</label>

                        <asp:TextBox ID="txtEditReason"
                            runat="server"
                            CssClass="form-control"
                            TextMode="MultiLine"
                            Rows="3">
                        </asp:TextBox>

                    </div>

                </div>


                <!-- MODAL FOOTER -->

                <div class="modal-footer">

                    <button type="button"
                        class="btn btn-secondary"
                        data-bs-dismiss="modal">

                        Cancel

                    </button>


                    <asp:Button ID="btnSaveResignationChanges"
                        runat="server"
                        Text="Save"
                        CssClass="btn btn-primary"
                        OnClick="btnSaveResignationChanges_Click" />

                </div>

            </div>

        </div>

    </div>


    <!-- DATATABLE SORTING AND DATE FILTER SCRIPT -->

    <script type="text/javascript">
// @ts-nocheck

window.addEventListener('load', function () {

    // @ts-ignore
    var jq = window.jQuery;

    if (!jq || !jq.fn || !jq.fn.DataTable) {
        console.error("DataTables is not loaded.");
        return;
    }

    var table;

    if (jq.fn.DataTable.isDataTable('#resignationTable')) {
        table = jq('#resignationTable').DataTable();
    }
    else {
        table = jq('#resignationTable').DataTable({
            paging: true,
            searching: true,
            ordering: true,
            lengthChange: true,
            pageLength: 10,
            order: [[4, 'desc']],
            language: {
                lengthMenu: "Show _MENU_ entries"
            }
        });
    }

    // SORTING
    document.addEventListener('click', function (e) {

        var target = e.target;

        if (!target) return;

        var sortItem = target.closest
            ? target.closest('[data-resignation-sort]')
            : null;

        if (!sortItem) return;

        e.preventDefault();

        var direction = sortItem.getAttribute(
            'data-resignation-sort'
        );

        document.getElementById(
            'resignationSortLabel'
        ).textContent = sortItem.textContent.trim();

        // Column 4 = Resignation Date
        table.order([4, direction]).draw();

    });


    // DATE FILTER
    var selectedFilter = 'all';

    // @ts-ignore
    if (!window.resignationDateFilterRegistered) {

        jq.fn.dataTable.ext.search.push(

            function (settings, data, dataIndex) {

                if (settings.nTable.id !== 'resignationTable') {
                    return true;
                }

                if (selectedFilter === 'all') {
                    return true;
                }

                var value = data[4];

                if (!value) return false;

                var parts = value.trim().split('-');

                if (parts.length !== 3) return false;

                var resignationDate = new Date(
                    Number(parts[0]),
                    Number(parts[1]) - 1,
                    Number(parts[2])
                );

                resignationDate.setHours(0, 0, 0, 0);

                var today = new Date();
                today.setHours(0, 0, 0, 0);

                if (selectedFilter === 'today') {
                    return resignationDate.getTime() ===
                        today.getTime();
                }

                if (selectedFilter === 'lastweek') {

                    var startDate = new Date(today);
                    startDate.setDate(today.getDate() - 6);

                    return resignationDate >= startDate &&
                        resignationDate <= today;
                }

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

                if (selectedFilter === 'lastyear') {

                    var firstDayThisYear = new Date(
                        today.getFullYear(),
                        0,
                        1
                    );

                    var firstDayLastYear = new Date(
                        today.getFullYear() - 1,
                        0,
                        1
                    );

                    return resignationDate >= firstDayLastYear &&
                        resignationDate < firstDayThisYear;
                }

                return true;

            }
        );

        // @ts-ignore
        window.resignationDateFilterRegistered = true;
    }


    // FILTER CLICK
    document.addEventListener('click', function (e) {

        var target = e.target;

        if (!target) return;

        var filterItem = target.closest
            ? target.closest('[data-resignation-filter]')
            : null;

        if (!filterItem) return;

        e.preventDefault();

        selectedFilter = filterItem.getAttribute(
            'data-resignation-filter'
        );

        document.getElementById(
            'resignationDateLabel'
        ).textContent = filterItem.textContent.trim();

        table.draw();

    });

});


</script>


</asp:Content>
