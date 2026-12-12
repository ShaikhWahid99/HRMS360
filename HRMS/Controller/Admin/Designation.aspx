<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="Designation.aspx.cs" Inherits="HRMS.Controller.Admin.Designation" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    Designation
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <!-- Breadcrumb -->
    <div class="d-md-flex d-block align-items-center justify-content-between page-breadcrumb mb-3">
        <div class="my-auto mb-2">
            <h2 class="mb-1">Designations</h2>
            <nav>
                <ol class="breadcrumb mb-0">
                    <li class="breadcrumb-item">
                        <a href="index.html"><i class="ti ti-smart-home"></i></a>
                    </li>
                    <li class="breadcrumb-item">Employee</li>
                    <li class="breadcrumb-item active">Designations</li>
                </ol>
            </nav>
        </div>


        <div class="d-flex my-xl-auto right-content align-items-center flex-wrap">

    <!-- Export Dropdown -->
    <div class="dropdown me-2 mb-2 export-dropdown">

        <a href="javascript:void(0);"
           class="btn btn-white d-inline-flex align-items-center"
           data-bs-toggle="dropdown"
           aria-expanded="false">

            <i class="ti ti-file-export me-2"></i>
            Export
            <i class="ti ti-chevron-down ms-2"></i>
        </a>

        <ul class="dropdown-menu dropdown-menu-end p-2">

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
                <asp:LinkButton ID="btnExportPDF" runat="server"
                    CssClass="dropdown-item rounded-1"
                    OnClick="btnExportPDF_Click"
                    CausesValidation="false">

                    <i class="ti ti-file-type-pdf me-2"></i>
                    Export as PDF

                </asp:LinkButton>
            </li>

        </ul>
    </div>

    <!-- Add Designation -->
    <div class="mb-2">
        <a href="#" data-bs-toggle="modal"
           data-bs-target="#add_designation"
           class="btn btn-primary d-flex align-items-center">

            <i class="ti ti-circle-plus me-2"></i>
            Add Designation

        </a>
    </div>

</div>

    </div>

    <!-- Message -->
    <asp:Label ID="lblMessage" runat="server" Visible="false"></asp:Label>

    <!-- Designation List -->
    <div class="card">
        <div class="card-header">
            <h5>Designation List</h5>
        </div>

        <div class="card-body p-0">
            <div class="custom-datatable-filter table-responsive">

                <table class="table datatable" data-order="[]">

                    <thead class="thead-light">
                        <tr>
                            <th>Id</th>
                            <th>Designation Name</th>
                            <th>Department Name</th>
                            <th>NoOfEmp</th>
                            <th>Status</th>
                            <th>CreatedBy</th>
                            <th>ModifiedBy</th>
                            <th></th>
                        </tr>
                    </thead>

                    <tbody>

                        <asp:Repeater ID="rptDesignation" runat="server">
                            <ItemTemplate>

                                <tr>
                                    <td><%# Eval("DesignationId") %></td>

                                    <td>
                                        <h6 class="fw-medium fs-14 text-dark">
                                            <%#: Eval("Name") %>
                                        </h6>
                                    </td>

                                    <td><%#: Eval("DepartmentName") %></td>

                                    <td><%# Eval("NoOfEmployee") %></td>

                                    <td>
                                        <span class='<%# Eval("status").ToString() == "Active" ? "badge badge-success d-inline-flex align-items-center badge-xs" : "badge badge-danger d-inline-flex align-items-center badge-xs" %>'>
                                            <i class="ti ti-point-filled me-1"></i>
                                            <%#: Eval("status") %>
                                        </span>
                                    </td>

                                    <td>
                                        <%# string.IsNullOrEmpty(Convert.ToString(Eval("CreatedBy"))) ? "-" : Eval("CreatedBy") %>
                                    </td>

                                    <td>
                                        <%# string.IsNullOrEmpty(Convert.ToString(Eval("ModifiedBy"))) ? "-" : Eval("ModifiedBy") %>
                                    </td>

                                    <td>
                                        <div class="action-icon d-inline-flex">

                                            <a href="#" class="me-2 edit-designation"
                                                data-bs-toggle="modal"
                                                data-bs-target="#edit_designation"
                                                data-id="<%# Eval("DesignationId") %>"
                                                data-name="<%# System.Web.HttpUtility.HtmlAttributeEncode(Convert.ToString(Eval("Name"))) %>"
                                                data-department="<%# Eval("DepartmentId") %>"
                                                data-status="<%# Eval("status") %>">

                                                <i class="ti ti-edit"></i>
                                            </a>

                                            <a href="javascript:void(0);"
                                                class="delete-designation"
                                                data-bs-toggle="modal"
                                                data-bs-target="#delete_modal"
                                                data-id="<%# Eval("DesignationId") %>">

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

    <!-- Add Designation Modal -->
    <div class="modal fade" id="add_designation">
        <div class="modal-dialog modal-dialog-centered modal-md">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title">Add Designation</h4>
                    <button type="button" class="btn-close custom-btn-close"
                        data-bs-dismiss="modal">
                    </button>
                </div>

                <div class="modal-body pb-0">
                    <div class="row">

                        <div class="col-md-12">
                            <div class="mb-3">
                                <label class="form-label">Designation Name</label>

                                <asp:TextBox ID="txtAddName" runat="server"
                                    CssClass="form-control"
                                    placeholder="Enter designation name">
                                </asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-12">
                            <div class="mb-3">
                                <label class="form-label">Department Name</label>

                                <asp:DropDownList ID="ddlAddDepartment" runat="server"
                                    CssClass="select">
                                </asp:DropDownList>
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
                    <button type="button" class="btn btn-light me-2"
                        data-bs-dismiss="modal">Cancel</button>

                    <asp:Button ID="btnAdd" runat="server"
                        Text="Add Designation"
                        CssClass="btn btn-primary"
                        OnClick="btnAdd_Click" />
                </div>

            </div>
        </div>
    </div>

    <!-- Edit Designation Modal -->
    <div class="modal fade" id="edit_designation">
        <div class="modal-dialog modal-dialog-centered modal-md">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title">Edit Designation</h4>

                    <button type="button" class="btn-close custom-btn-close"
                        data-bs-dismiss="modal">
                    </button>
                </div>

                <div class="modal-body pb-0">
                    <div class="row">

                        <asp:HiddenField ID="hfEditId" runat="server"
                            ClientIDMode="Static" />

                        <div class="col-md-12">
                            <div class="mb-3">
                                <label class="form-label">Designation Name</label>

                                <asp:TextBox ID="txtEditName" runat="server"
                                    ClientIDMode="Static"
                                    CssClass="form-control">
                                </asp:TextBox>
                            </div>
                        </div>

                        <div class="col-md-12">
                            <div class="mb-3">
                                <label class="form-label">Department Name</label>

                                <asp:DropDownList ID="ddlEditDepartment" runat="server"
                                    ClientIDMode="Static"
                                    CssClass="select">
                                </asp:DropDownList>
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
                    <button type="button" class="btn btn-light me-2"
                        data-bs-dismiss="modal">Cancel</button>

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
                        Are you sure you want to delete this designation?
                    </p>

                    <asp:HiddenField ID="hfDeleteId" runat="server"
                        ClientIDMode="Static" />

                    <div class="d-flex justify-content-center">

                        <button type="button" class="btn btn-light me-3"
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

    // Edit designation
    document.querySelectorAll('.edit-designation').forEach(function (item) {

        item.addEventListener('click', function () {

            document.getElementById('hfEditId').value =
                this.getAttribute('data-id');

            document.getElementById('txtEditName').value =
                this.getAttribute('data-name');

            $('#ddlEditDepartment')
                .val(this.getAttribute('data-department'))
                .trigger('change');

            $('#ddlEditStatus')
                .val(this.getAttribute('data-status'))
                .trigger('change');

        });

    });

    // Delete designation
    document.querySelectorAll('.delete-designation').forEach(function (item) {

        item.addEventListener('click', function () {

            document.getElementById('hfDeleteId').value =
                this.getAttribute('data-id');

        });

    });

});
</script>

</asp:Content>
