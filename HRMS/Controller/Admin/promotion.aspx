
<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="promotion.aspx.cs"
    Inherits="HRMS.Controller.promotion"
    MasterPageFile="~/Controller/Admin.Master" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="head"
    runat="server">
</asp:Content>

<asp:Content ID="Content2"
    ContentPlaceHolderID="ContentPlaceHolder1"
    runat="server">

    <!-- HIDDEN FIELDS AND BUTTONS -->

    <asp:HiddenField ID="hfSelectedPromotionId"
        runat="server"
        ClientIDMode="Static" />

    <asp:Button ID="btnLoadPromotion"
        runat="server"
        Text="Load"
        Style="display:none;"
        ClientIDMode="Static"
        OnClick="btnLoadPromotion_Click" />

    <asp:HiddenField ID="hfDeletePromotionId"
        runat="server"
        ClientIDMode="Static" />

    <asp:Button ID="btnDeletePromotion"
        runat="server"
        Text="Delete"
        Style="display:none;"
        ClientIDMode="Static"
        OnClick="btnDeletePromotion_Click" />


    <!-- MAIN CONTAINER -->

    <div class="container mt-4">

        <div class="d-flex justify-content-between align-items-center">

            <h2>Promotion</h2>

            <button type="button"
                id="addPromotionButton"
                class="btn btn-primary"
                data-bs-toggle="modal"
                data-bs-target="#addPromotionModal">

                <i class="ti ti-circle-plus me-2"></i>
                Add Promotion

            </button>

        </div>

        <br />


        <!-- PROMOTION LIST CARD -->

        <div class="card">

            <div class="card-header d-flex align-items-center justify-content-between flex-wrap row-gap-3">

                <h5>Promotion List</h5>

                <div class="d-flex align-items-center flex-wrap row-gap-3">


                    <!-- SORT BY DROPDOWN -->

                    <div class="dropdown me-2">

                        <a href="#"
                            class="dropdown-toggle btn btn-white fs-12"
                            data-bs-toggle="dropdown">

                            <span class="fs-12 me-1">
                                Sort By:
                            </span>

                            <span id="sortLabel">
                                Descending
                            </span>

                        </a>

                        <ul class="dropdown-menu dropdown-menu-end p-3">

                            <li>
                                <a href="#"
                                    class="dropdown-item"
                                    data-sort="asc">

                                    Ascending

                                </a>
                            </li>

                            <li>
                                <a href="#"
                                    class="dropdown-item"
                                    data-sort="desc">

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

                            <span id="dateFilterLabel">
                                All Records
                            </span>

                        </a>

                        <ul class="dropdown-menu dropdown-menu-end p-3">

                            <li>
                                <a href="#"
                                    class="dropdown-item"
                                    data-filter="today">
                                    Today
                                </a>
                            </li>

                            <li>
                                <a href="#"
                                    class="dropdown-item"
                                    data-filter="tomorrow">
                                    Tomorrow
                                </a>
                            </li>

                            <li>
                                <a href="#"
                                    class="dropdown-item"
                                    data-filter="last7days">
                                    Last 7 Days
                                </a>
                            </li>

                            <li>
                                <a href="#"
                                    class="dropdown-item"
                                    data-filter="lastmonth">
                                    Last Month
                                </a>
                            </li>

                            <li>
                                <a href="#"
                                    class="dropdown-item"
                                    data-filter="all">
                                    All Records
                                </a>
                            </li>

                        </ul>

                    </div>

                </div>

            </div>


            <!-- PROMOTION TABLE -->

            <div class="table-responsive">

                <table id="promotionTable"
                    class="table table-bordered">

                    <thead>

                        <tr>

                            <th>Employee Name</th>

                            <th>Designation From</th>

                            <th>Designation To</th>

                            <th>Promotion Date</th>

                            <th>Action</th>

                        </tr>

                    </thead>

                    <tbody id="table">
                    </tbody>

                </table>

            </div>

        </div>

    </div>


    <!-- ADD PROMOTION MODAL -->

    <div class="modal fade"
        id="addPromotionModal"
        tabindex="-1"
        aria-labelledby="addPromotionModalLabel"
        aria-hidden="true">

        <div class="modal-dialog modal-lg">

            <div class="modal-content">

                <div class="modal-body p-0">

                    <iframe
                        src="AddPromotion.aspx"
                        style="width:100%; height:550px; border:none;">
                    </iframe>

                </div>

            </div>

        </div>

    </div>


    <!-- EDIT PROMOTION MODAL -->

    <div class="modal fade"
        id="editPromotionModal"
        tabindex="-1"
        aria-labelledby="editPromotionModalLabel"
        aria-hidden="true">

        <div class="modal-dialog modal-lg">

            <div class="modal-content">

                <div class="modal-header">

                    <h5 class="modal-title"
                        id="editPromotionModalLabel">

                        Edit Promotion

                    </h5>

                    <button type="button"
                        class="btn-close"
                        data-bs-dismiss="modal">
                    </button>

                </div>


                <div class="modal-body">

                    <asp:HiddenField ID="hfEditPromotionId"
                        runat="server" />


                    <!-- EMPLOYEE -->

                    <div class="mb-3">

                        <label class="form-label">
                            Employee
                        </label>

                        <asp:DropDownList ID="ddlEditUser"
                            runat="server"
                            CssClass="form-select">
                        </asp:DropDownList>

                    </div>


                    <!-- DESIGNATION FROM -->

                    <div class="mb-3">

                        <label class="form-label">
                            Designation From
                        </label>

                        <asp:DropDownList ID="ddlEditDesignationFrom"
                            runat="server"
                            CssClass="form-select">
                        </asp:DropDownList>

                    </div>


                    <!-- DESIGNATION TO -->

                    <div class="mb-3">

                        <label class="form-label">
                            Designation To
                        </label>

                        <asp:DropDownList ID="ddlEditDesignationTo"
                            runat="server"
                            CssClass="form-select">
                        </asp:DropDownList>

                    </div>


                    <!-- PROMOTION DATE -->

                    <div class="mb-3">

                        <label class="form-label">
                            Promotion Date
                        </label>

                        <asp:TextBox ID="txtEditPromotionDate"
                            runat="server"
                            TextMode="Date"
                            CssClass="form-control">
                        </asp:TextBox>

                    </div>


                    <!-- UPDATE BUTTON -->

                    <asp:Button ID="btnUpdatePromotion"
                        runat="server"
                        Text="Update"
                        CssClass="btn btn-primary"
                        OnClick="btnUpdatePromotion_Click" />

                </div>

            </div>

        </div>

    </div>


    <!-- DATATABLE, SORTING AND DATE FILTER -->

    <script type="text/javascript">

        window.addEventListener('load', function () {

            var jq = window.jQuery;

            // CHECK DATATABLES
            if (!jq || !jq.fn || !jq.fn.DataTable) {

                console.error("DataTables is not loaded.");

                return;
            }


            // INITIALIZE DATATABLE

            var table;

            if (jq.fn.DataTable.isDataTable('#promotionTable')) {

                table = jq('#promotionTable').DataTable();

            }
            else {

                table = jq('#promotionTable').DataTable({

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


            // SORT BY ASCENDING / DESCENDING

            document.addEventListener('click', function (e) {

                var sortItem = e.target.closest('[data-sort]');

                if (!sortItem) {
                    return;
                }

                e.preventDefault();

                var direction =
                    sortItem.getAttribute('data-sort');

                document.getElementById('sortLabel').textContent =
                    sortItem.textContent.trim();

                // Column 3 = Promotion Date
                table.order([3, direction]).draw();

            });


            // DATE FILTER

            var selectedFilter = 'all';


            // CUSTOM DATE FILTER

            jq.fn.dataTable.ext.search.push(

                function (settings, data, dataIndex) {

                    if (settings.nTable.id !== 'promotionTable') {
                        return true;
                    }

                    if (selectedFilter === 'all') {
                        return true;
                    }

                    // Promotion Date column
                    // Format: yyyy-MM-dd

                    var value = data[3];

                    if (!value) {
                        return false;
                    }

                    var parts = value.trim().split('-');

                    if (parts.length !== 3) {
                        return false;
                    }

                    var promotionDate = new Date(
                        parseInt(parts[0], 10),
                        parseInt(parts[1], 10) - 1,
                        parseInt(parts[2], 10)
                    );

                    var today = new Date();

                    today.setHours(0, 0, 0, 0);


                    // TODAY

                    if (selectedFilter === 'today') {

                        return promotionDate.getTime() ===
                            today.getTime();

                    }


                    // TOMORROW

                    if (selectedFilter === 'tomorrow') {

                        var tomorrow = new Date(today);

                        tomorrow.setDate(
                            today.getDate() + 1
                        );

                        return promotionDate.getTime() ===
                            tomorrow.getTime();

                    }


                    // LAST 7 DAYS

                    if (selectedFilter === 'last7days') {

                        var last7Days = new Date(today);

                        last7Days.setDate(
                            today.getDate() - 6
                        );

                        return promotionDate >= last7Days &&
                               promotionDate <= today;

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

                        return promotionDate >= firstDayLastMonth &&
                               promotionDate < firstDayThisMonth;

                    }

                    return true;

                }

            );


            // FILTER BY DATE CLICK

            document.addEventListener('click', function (e) {

                var filterItem = e.target.closest('[data-filter]');

                if (!filterItem) {
                    return;
                }

                e.preventDefault();

                selectedFilter =
                    filterItem.getAttribute('data-filter');

                document.getElementById('dateFilterLabel').textContent =
                    filterItem.textContent.trim();

                table.draw();

            });

        });

    </script>


    <!-- EDIT AND DELETE SCRIPTS -->

    <script type="text/javascript">

// EDIT PROMOTION

function openEditPromotion(id) {

    var hf = document.getElementById(
        "hfSelectedPromotionId"
    );

    var btn = document.getElementById(
        "btnLoadPromotion"
    );

    if (hf && btn) {

        hf.value = id;

        btn.click();

    }

}


// DELETE PROMOTION

function deletePromotion(id) {

    if (confirm(
        "Are you sure you want to delete this promotion?"
    )) {

        var hf = document.getElementById(
            "hfDeletePromotionId"
        );

        var btn = document.getElementById(
            "btnDeletePromotion"
        );

        if (hf && btn) {

            hf.value = id;

            btn.click();

        }

    }

}

</script>

</asp:Content>
