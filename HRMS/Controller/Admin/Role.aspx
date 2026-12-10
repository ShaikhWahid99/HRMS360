<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="Role.aspx.cs" Inherits="HRMS.Controller.Admin.Role" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    Role
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <!-- Breadcrumb and Top Buttons -->
    <div class="d-md-flex d-block align-items-center justify-content-between page-breadcrumb mb-3 no-print">

        <div class="my-auto mb-2">
            <h2 class="mb-1">Roles</h2>

            <nav>
                <ol class="breadcrumb mb-0">
                    <li class="breadcrumb-item">
                        <a href="index.html">
                            <i class="ti ti-smart-home"></i>
                        </a>
                    </li>
                    <li class="breadcrumb-item">Admin</li>
                    <li class="breadcrumb-item active">Roles</li>
                </ol>
            </nav>
        </div>

        <div class="d-flex align-items-center mb-2">

            <!-- Export Dropdown -->
            <div class="dropdown me-2">
                <a href="javascript:void(0);"
                   class="btn btn-white d-inline-flex align-items-center"
                   data-bs-toggle="dropdown">

                    <i class="ti ti-file-export me-2"></i>
                    Export
                    <i class="ti ti-chevron-down ms-2"></i>
                </a>

                <ul class="dropdown-menu dropdown-menu-end p-3">

                    <li>
                        <asp:LinkButton ID="btnExportExcel" runat="server"
                            CssClass="dropdown-item rounded-1"
                            OnClick="btnExportExcel_Click"
                            CausesValidation="false">

                            <i class="ti ti-file-type-xls me-2"></i>
                            Export as Excel

                        </asp:LinkButton>
                    </li>

                    <li>
                        <a href="javascript:void(0);"
                           onclick="window.print(); return false;"
                           class="dropdown-item rounded-1">

                            <i class="ti ti-file-type-pdf me-2"></i>
                            Export as PDF

                        </a>
                    </li>

                </ul>
            </div>

            <!-- Add Role -->
            <a href="javascript:void(0);"
               data-bs-toggle="modal"
               data-bs-target="#add_role"
               class="btn btn-primary d-flex align-items-center me-2">

                <i class="ti ti-circle-plus me-2"></i>
                Add Role

            </a>

            <!-- Collapse Button -->
            <a href="javascript:void(0);"
               id="collapse-header"
               class="btn btn-white d-flex align-items-center justify-content-center"
               title="Collapse Header">

                <i class="ti ti-chevrons-up"></i>

            </a>

        </div>
    </div>

    <!-- Message -->
    <asp:Label ID="lblMessage" runat="server"
        Visible="false"
        EnableViewState="false">
    </asp:Label>

    <!-- Role List Card -->
    <div class="card">

        <div class="card-header d-flex align-items-center justify-content-between flex-wrap row-gap-3 no-print">

            <h5>Role List</h5>

            <div class="d-flex align-items-center flex-wrap row-gap-2">

                <!-- Status Filter -->
                <div class="me-2">

                    <asp:DropDownList ID="ddlStatusFilter" runat="server"
                        CssClass="form-select select"
                        AutoPostBack="true"
                        OnSelectedIndexChanged="ddlStatusFilter_SelectedIndexChanged">

                        <asp:ListItem Text="All Status" Value="" />
                        <asp:ListItem Text="Active" Value="Active" />
                        <asp:ListItem Text="Inactive" Value="Inactive" />

                    </asp:DropDownList>

                </div>

                <!-- Sort By -->
                <div>

                    <asp:DropDownList ID="ddlSortBy" runat="server"
                        CssClass="form-select select"
                        AutoPostBack="true"
                        OnSelectedIndexChanged="ddlSortBy_SelectedIndexChanged">

                        <asp:ListItem Text="Recently Added" Value="RecentlyAdded" />
                        <asp:ListItem Text="Ascending" Value="Ascending" />
                        <asp:ListItem Text="Descending" Value="Descending" />
                        <asp:ListItem Text="Last Month" Value="LastMonth" />
                        <asp:ListItem Text="Last 7 Days" Value="Last7Days" />

                    </asp:DropDownList>

                </div>

            </div>

        </div>

        <!-- Table -->
        <div class="card-body p-0">

            <div class="custom-datatable-filter table-responsive">

                <table class="table datatable" data-order="[]">

                    <thead class="thead-light">
                        <tr>

                            <th>Id</th>
                            <th>Role Name</th>
                            <th>Status</th>
                            <th>CreatedBy</th>
                            <th>ModifiedBy</th>
                            <th></th>

                        </tr>
                    </thead>

                    <tbody>

                        <asp:Repeater ID="rptRole" runat="server">

                            <ItemTemplate>

                                <tr>

                                    <td>
                                        <%# Eval("RoleId") %>
                                    </td>

                                    <td>
                                        <h6 class="fw-medium fs-14 text-dark">
                                            <%#: Eval("RoleName") %>
                                        </h6>
                                    </td>

                                    <td>

                                        <span class='<%# Eval("Status").ToString() == "Active" ? "badge badge-success d-inline-flex align-items-center badge-xs" : "badge badge-danger d-inline-flex align-items-center badge-xs" %>'>

                                            <i class="ti ti-point-filled me-1"></i>

                                            <%#: Eval("Status") %>

                                        </span>

                                    </td>

                                    <td>
                                        <%# string.IsNullOrEmpty(Convert.ToString(Eval("CreatedBy"))) ? "null" : Eval("CreatedBy") %>
                                    </td>

                                    <td>
                                        <%# string.IsNullOrEmpty(Convert.ToString(Eval("ModifiedBy"))) ? "null" : Eval("ModifiedBy") %>
                                    </td>

                                    <td>

                                        <div class="action-icon d-inline-flex">

                                            <!-- Edit -->
                                            <a href="javascript:void(0);"
                                               class="me-2 edit-role"
                                               data-bs-toggle="modal"
                                               data-bs-target="#edit_role"
                                               data-id="<%# Eval("RoleId") %>"
                                               data-name="<%# System.Web.HttpUtility.HtmlAttributeEncode(Convert.ToString(Eval("RoleName"))) %>"
                                               data-status="<%# Eval("Status") %>">

                                                <i class="ti ti-edit"></i>

                                            </a>

                                            <!-- Delete -->
                                            <a href="javascript:void(0);"
                                               class="delete-role"
                                               data-bs-toggle="modal"
                                               data-bs-target="#delete_modal"
                                               data-id="<%# Eval("RoleId") %>">

                                                <i class="ti ti-trash"></i>

                                            </a>

                                        </div>

                                    </td>

                                </tr>

                            </ItemTemplate>

                        </asp:Repeater>

                    </tbody>

                </table>

            </div>

        </div>

    </div>

    <!-- Add Role Modal -->
    <div class="modal fade" id="add_role">

        <div class="modal-dialog modal-dialog-centered">

            <div class="modal-content">

                <div class="modal-header">

                    <h4 class="modal-title">Add Role</h4>

                    <button type="button"
                        class="btn-close custom-btn-close"
                        data-bs-dismiss="modal">
                    </button>

                </div>

                <div class="modal-body pb-0">

                    <div class="row">

                        <div class="col-md-12">

                            <div class="mb-3">

                                <label class="form-label">Role Name</label>

                                <asp:TextBox ID="txtAddRoleName" runat="server"
                                    CssClass="form-control"
                                    placeholder="Enter role name">
                                </asp:TextBox>

                            </div>

                        </div>

                        <div class="col-md-12">

                            <div class="mb-3">

                                <label class="form-label">Status</label>

                                <asp:DropDownList ID="ddlAddStatus" runat="server"
                                    CssClass="select">

                                    <asp:ListItem Text="Select Status" Value="" />
                                    <asp:ListItem Text="Active" Value="Active" />
                                    <asp:ListItem Text="Inactive" Value="Inactive" />

                                </asp:DropDownList>

                            </div>

                        </div>

                    </div>

                </div>

                <div class="modal-footer">

                    <button type="button"
                        class="btn btn-light me-2"
                        data-bs-dismiss="modal">
                        Cancel
                    </button>

                    <asp:Button ID="btnAdd" runat="server"
                        Text="Add Role"
                        CssClass="btn btn-primary"
                        OnClick="btnAdd_Click" />

                </div>

            </div>

        </div>

    </div>

    <!-- Edit Role Modal -->
    <div class="modal fade" id="edit_role">

        <div class="modal-dialog modal-dialog-centered">

            <div class="modal-content">

                <div class="modal-header">

                    <h4 class="modal-title">Edit Role</h4>

                    <button type="button"
                        class="btn-close custom-btn-close"
                        data-bs-dismiss="modal">
                    </button>

                </div>

                <div class="modal-body pb-0">

                    <div class="row">

                        <asp:HiddenField ID="hfEditId" runat="server"
                            ClientIDMode="Static" />

                        <div class="col-md-12">

                            <div class="mb-3">

                                <label class="form-label">Role Name</label>

                                <asp:TextBox ID="txtEditRoleName" runat="server"
                                    ClientIDMode="Static"
                                    CssClass="form-control">
                                </asp:TextBox>

                            </div>

                        </div>

                        <div class="col-md-12">

                            <div class="mb-3">

                                <label class="form-label">Status</label>

                                <asp:DropDownList ID="ddlEditStatus" runat="server"
                                    ClientIDMode="Static"
                                    CssClass="select">

                                    <asp:ListItem Text="Select Status" Value="" />
                                    <asp:ListItem Text="Active" Value="Active" />
                                    <asp:ListItem Text="Inactive" Value="Inactive" />

                                </asp:DropDownList>

                            </div>

                        </div>

                    </div>

                </div>

                <div class="modal-footer">

                    <button type="button"
                        class="btn btn-light me-2"
                        data-bs-dismiss="modal">
                        Cancel
                    </button>

                    <asp:Button ID="btnSave" runat="server"
                        Text="Save Changes"
                        CssClass="btn btn-primary"
                        OnClick="btnSave_Click" />

                </div>

            </div>

        </div>

    </div>

    <!-- Delete Modal -->
    <div class="modal fade" id="delete_modal">

        <div class="modal-dialog modal-dialog-centered">

            <div class="modal-content">

                <div class="modal-body text-center">

                    <span class="avatar avatar-xl bg-transparent-danger text-danger mb-3">

                        <i class="ti ti-trash-x fs-36"></i>

                    </span>

                    <h4 class="mb-1">Confirm Delete</h4>

                    <p class="mb-3">
                        Are you sure you want to delete this role?
                    </p>

                    <asp:HiddenField ID="hfDeleteId" runat="server"
                        ClientIDMode="Static" />

                    <div class="d-flex justify-content-center">

                        <button type="button"
                            class="btn btn-light me-3"
                            data-bs-dismiss="modal">
                            Cancel
                        </button>

                        <asp:Button ID="btnDelete" runat="server"
                            Text="Yes, Delete"
                            CssClass="btn btn-danger"
                            OnClick="btnDelete_Click" />

                    </div>

                </div>

            </div>

        </div>

    </div>

    <!-- Edit and Delete Script -->
    <script>

window.addEventListener('load', function () {

    // Edit role
    document.querySelectorAll('.edit-role').forEach(function (item) {

        item.addEventListener('click', function () {

            document.getElementById('hfEditId').value =
                item.getAttribute('data-id') || '';

            document.getElementById('txtEditRoleName').value =
                item.getAttribute('data-name') || '';

            $('#ddlEditStatus')
                .val(item.getAttribute('data-status'))
                .trigger('change');

        });

    });

    // Delete role
    document.querySelectorAll('.delete-role').forEach(function (item) {

        item.addEventListener('click', function () {

            document.getElementById('hfDeleteId').value =
                item.getAttribute('data-id') || '';

        });

    });

});

</script>

</asp:Content>
