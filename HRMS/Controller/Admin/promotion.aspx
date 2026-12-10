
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

    <!-- Hidden Fields and Buttons -->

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


    <!-- Main Container -->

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

        <!-- Promotion List Card -->

        <div class="card">

            <div class="card-header d-flex align-items-center justify-content-between flex-wrap row-gap-3">

                <h5>Promotion List</h5>

                <div class="d-flex align-items-center flex-wrap row-gap-3">

                    <div class="dropdown">

                        <select id="sortBy" class="form-select">
                            <option value="ascending">Sort By: Ascending</option>
                            <option value="descending">Descending</option>
                        </select>

                    </div>

                    <div class="dropdown">

                        <a href="javascript:void(0);"
                            class="dropdown-toggle btn btn-white d-inline-flex align-items-center fs-12"
                            data-bs-toggle="dropdown">

                            <p class="fs-12 d-inline-flex me-1">
                                Filter By Date:
                            </p>

                            All Records

                        </a>

                        <ul class="dropdown-menu dropdown-menu-end p-3">

                            <li>
                                <a href="javascript:void(0);" class="dropdown-item" data-filter="today">Today</a>
                            </li>

                            <li>
                                <a href="javascript:void(0);" class="dropdown-item" data-filter="tomorrow">Tomorrow</a>
                            </li>

                            <li>
                                <a href="javascript:void(0);" class="dropdown-item" data-filter="last7days">Last 7 Days</a>
                            </li>

                            <li>
                                <a href="javascript:void(0);" class="dropdown-item" data-filter="lastmonth">Last Month</a>
                            </li>

                            <li>
                                <a href="javascript:void(0);" class="dropdown-item" data-filter="all">All Records</a>
                            </li>

                        </ul>

                    </div>

                </div>

            </div>


            <!-- Promotion Table -->

            <div class="table-responsive">

                <table id="promotionTable" class="table table-bordered">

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


    <!-- Add Promotion Modal -->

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


    <!-- Edit Promotion Modal -->

    <div class="modal fade"
        id="editPromotionModal"
        tabindex="-1"
        aria-labelledby="editPromotionModalLabel"
        aria-hidden="true">

        <div class="modal-dialog modal-lg">

            <div class="modal-content">

                <div class="modal-header">

                    <h5 class="modal-title" id="editPromotionModalLabel">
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


                    <!-- Employee -->

                    <div class="mb-3">

                        <label class="form-label">Employee</label>

                        <asp:DropDownList ID="ddlEditUser"
                            runat="server"
                            CssClass="form-select">
                        </asp:DropDownList>

                    </div>


                    <!-- Designation From -->

                    <div class="mb-3">

                        <label class="form-label">Designation From</label>

                        <asp:DropDownList ID="ddlEditDesignationFrom"
                            runat="server"
                            CssClass="form-select">
                        </asp:DropDownList>

                    </div>


                    <!-- Designation To -->

                    <div class="mb-3">

                        <label class="form-label">Designation To</label>

                        <asp:DropDownList ID="ddlEditDesignationTo"
                            runat="server"
                            CssClass="form-select">
                        </asp:DropDownList>

                    </div>


                    <!-- Promotion Date -->

                    <div class="mb-3">

                        <label class="form-label">Promotion Date</label>

                        <asp:TextBox ID="txtEditPromotionDate"
                            runat="server"
                            TextMode="Date"
                            CssClass="form-control">
                        </asp:TextBox>

                    </div>


                    <!-- Update Button -->

                    <asp:Button ID="btnUpdatePromotion"
                        runat="server"
                        Text="Update"
                        CssClass="btn btn-primary"
                        OnClick="btnUpdatePromotion_Click" />

                </div>

            </div>

        </div>

    </div>


    <!-- DataTable Script -->

    <script>
window.addEventListener('load', function () {

    // @ts-ignore
    var jq = window.jQuery;

    if (jq && jq.fn && jq.fn.DataTable) {

        if (!jq.fn.DataTable.isDataTable('#promotionTable')) {

            jq('#promotionTable').DataTable({
                paging: true,
                searching: true,
                ordering: true,
                lengthChange: true,
                pageLength: 10,

                language: {
                    lengthMenu: "Show _MENU_ entries"
                }
            });

        }
    }

});
</script>


    <!-- Edit and Delete Scripts -->


<script>

// @ts-ignore
function openEditPromotion(id) {

    var hf = document.getElementById("hfSelectedPromotionId");
    var btn = document.getElementById("btnLoadPromotion");

    if (hf && btn) {
        // @ts-ignore
        hf.value = id;
        btn.click();
    }
}

// @ts-ignore
function deletePromotion(id) {

    if (confirm("Are you sure you want to delete this promotion?")) {

        var hf = document.getElementById("hfDeletePromotionId");
        var btn = document.getElementById("btnDeletePromotion");

        if (hf && btn) {
            // @ts-ignore
            hf.value = id;
            btn.click();
        }
    }
}

</script>


</asp:Content>
