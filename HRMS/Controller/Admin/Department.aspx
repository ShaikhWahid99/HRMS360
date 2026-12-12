<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="Department.aspx.cs" Inherits="HRMS.Controller.Admin.Department" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
	Department
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">


				<!-- Breadcrumb -->
	<asp:Label ID="lblMessage" runat="server" Visible="false"></asp:Label>
				<div class="d-md-flex d-block align-items-center justify-content-between page-breadcrumb mb-3">
					<div class="my-auto mb-2">
						<h2 class="mb-1">Departments</h2>
						<nav>
							<ol class="breadcrumb mb-0">
								<li class="breadcrumb-item">
									<a href="AdminDash.aspx"><i class="ti ti-smart-home"></i></a>
								</li>
								<li class="breadcrumb-item">
									Admin
								</li>
								<li class="breadcrumb-item active" aria-current="page">Departments</li>
							</ol>
						</nav>
					</div>
					<div class="d-flex my-xl-auto right-content align-items-center flex-wrap ">
						<div class="me-2 mb-2">
							<div class="dropdown">
								<a href="javascript:void(0);" class="dropdown-toggle btn btn-white d-inline-flex align-items-center" data-bs-toggle="dropdown">
									<i class="ti ti-file-export me-1"></i>Export
								</a>
								<ul class="dropdown-menu  dropdown-menu-end p-3">
									<li>
                                        <asp:LinkButton
                                            ID="lbExportPDF"
                                            runat="server"
                                            CssClass="dropdown-item rounded-1"
                                            OnClick="lbExportPDF_Click"
                                            CausesValidation="false">
                                        <i class="ti ti-file-type-pdf me-1"></i>Export as PDF
                                    </asp:LinkButton>
                                    </li>
                                    <li>
                                        <asp:LinkButton ID="lbExportExcel" runat="server" CssClass="dropdown-item rounded-1" OnClick="lbExportExcel_Click">
        <i class="ti ti-file-type-xls me-1"></i>Export as Excel
                                        </asp:LinkButton>
                                    </li>
								</ul>
							</div>
						</div>
						<div class="mb-2">
							<a href="#" data-bs-toggle="modal" data-bs-target="#add_department" class="btn btn-primary d-flex align-items-center"><i class="ti ti-circle-plus me-2"></i>Add Department</a>
						</div>
						<div class="head-icons ms-2">
							<a href="javascript:void(0);" class="" data-bs-toggle="tooltip" data-bs-placement="top" data-bs-original-title="Collapse" id="collapse-header">
								<i class="ti ti-chevrons-up"></i>
							</a>
						</div>
					</div>
				</div>
				<!-- /Breadcrumb -->

				<!-- Performance Indicator list -->
				<div class="card">
					<div class="card-header d-flex align-items-center justify-content-between flex-wrap row-gap-3">
						<h5>Department List</h5>
						<div class="d-flex my-xl-auto right-content align-items-center flex-wrap row-gap-3">
                            <div class="dropdown me-3">
                                <a href="javascript:void(0);" class="dropdown-toggle btn btn-white d-inline-flex align-items-center" data-bs-toggle="dropdown">
                                    <asp:Label ID="lblStatusText" runat="server" Text="Status"></asp:Label>
                                </a>
                                <ul class="dropdown-menu  dropdown-menu-end p-3">
                                    <li>
                                        <asp:LinkButton runat="server" CssClass="dropdown-item rounded-1" CommandArgument="All" OnClick="Status_Click">All</asp:LinkButton></li>
                                    <li>
                                        <asp:LinkButton runat="server" CssClass="dropdown-item rounded-1" CommandArgument="Active" OnClick="Status_Click">Active</asp:LinkButton></li>
                                    <li>
                                        <asp:LinkButton runat="server" CssClass="dropdown-item rounded-1" CommandArgument="Inactive" OnClick="Status_Click">Inactive</asp:LinkButton></li>
                                </ul>
                            </div>
                            <div class="dropdown">
                                <a href="javascript:void(0);" class="dropdown-toggle btn btn-white d-inline-flex align-items-center" data-bs-toggle="dropdown">
                                    <asp:Label ID="lblSortText" runat="server" Text="Sort By"></asp:Label>
                                </a>
                                <ul class="dropdown-menu  dropdown-menu-end p-3">
                                    <li>
                                        <asp:LinkButton runat="server" CssClass="dropdown-item rounded-1" CommandArgument="All" OnClick="Sort_Click">Default</asp:LinkButton></li>
                                    <li>
                                        <asp:LinkButton runat="server" CssClass="dropdown-item rounded-1" CommandArgument="RecentlyAdded" OnClick="Sort_Click">Recently Added</asp:LinkButton></li>
                                    <li>
                                        <asp:LinkButton runat="server" CssClass="dropdown-item rounded-1" CommandArgument="Ascending" OnClick="Sort_Click">Ascending</asp:LinkButton></li>
                                    <li>
                                        <asp:LinkButton runat="server" CssClass="dropdown-item rounded-1" CommandArgument="Descending" OnClick="Sort_Click">Descending</asp:LinkButton></li>
                                    <li>
                                        <asp:LinkButton runat="server" CssClass="dropdown-item rounded-1" CommandArgument="LastMonth" OnClick="Sort_Click">Last Month</asp:LinkButton></li>
                                    <li>
                                        <asp:LinkButton runat="server" CssClass="dropdown-item rounded-1" CommandArgument="Last7Days" OnClick="Sort_Click">Last 7 Days</asp:LinkButton></li>
                                </ul>
                            </div>
						</div>
					</div>
					<div class="card-body p-0">
						<div class="custom-datatable-filter table-responsive">
                            <table class="table datatable" data-order="[]">
                                <thead class="thead-light">
                                    <tr>
                                        <th>Id</th>
                                        <th>Department</th>
                                        <th>No of Employees</th>
                                        <th>Status</th>
                                        <th>Created By</th>
                                        <th>Modified By</th>
                                        <th class="no-sort"></th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <asp:Repeater ID="rptDepartments" runat="server">
                                        <ItemTemplate>
                                            <tr>
                                                <td><%# Eval("DepartmentId") %></td>
                                                <td>
                                                    <h6 class="fw-medium"><a href="#"><%# Eval("Name") %></a></h6>
                                                </td>
                                                <td><%# Eval("NoOfEmployee") %></td>
                                                <td>
                                                    <span class='badge <%# Eval("Status").ToString() == "Active" ? "badge-success" : "badge-danger" %> d-inline-flex align-items-center badge-xs'>
                                                        <i class="ti ti-point-filled me-1"></i><%# Eval("Status") %>
                                                    </span>
                                                </td>
                                                <td><%# Eval("CreatedBy") ?? "-" %></td>
                                                <td><%# Eval("ModifiedBy") ?? "-" %></td>
                                                <td>
                                                    <div class="action-icon d-inline-flex">
                                                        <a href="#" class="me-2 edit-dept" data-bs-toggle="modal" data-bs-target="#edit_department"
                                                            data-id='<%# Eval("DepartmentId") %>'
                                                            data-name='<%# HttpUtility.HtmlAttributeEncode(Eval("Name").ToString()) %>'
                                                            data-status='<%# Eval("Status") %>'><i class="ti ti-edit"></i></a>
                                                        <a href="javascript:void(0);" class="delete-dept" data-bs-toggle="modal" data-bs-target="#delete_modal"
                                                            data-id='<%# Eval("DepartmentId") %>'><i class="ti ti-trash"></i></a>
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
				<!-- /Performance Indicator list -->


			<div class="footer d-sm-flex align-items-center justify-content-between border-top bg-white p-3">
				<p class="mb-0">2014 - 2025 &copy; SmartHR.</p>
				<p>Designed &amp; Developed By <a href="javascript:void(0);" class="text-primary">Dreams</a></p>
			</div>

		<!-- /Page Wrapper -->

    <!-- Add Department -->
    <div class="modal fade" id="add_department">
        <div class="modal-dialog modal-dialog-centered modal-md">
            <div class="modal-content">
                <div class="modal-header">
                    <h4 class="modal-title">Add Department</h4>
                    <button type="button" class="btn-close custom-btn-close" data-bs-dismiss="modal" aria-label="Close">
                        <i class="ti ti-x"></i>
                    </button>
                </div>
                <div>
                    <div class="modal-body pb-0">
                        <div class="row">
                            <div class="col-md-12">
                                <div class="mb-3">
                                    <label class="form-label">Department Name</label>
                                    <asp:TextBox ID="txtAddName" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-12">
                                <div class="mb-3">
                                    <label class="form-label">Status</label>
                                    <asp:DropDownList ID="ddlAddStatus" runat="server" CssClass="select">
                                        <asp:ListItem Value="">Select</asp:ListItem>
                                        <asp:ListItem Value="Active">Active</asp:ListItem>
                                        <asp:ListItem Value="Inactive">Inactive</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="modal-footer">
                        <button type="button" class="btn btn-light me-2" data-bs-dismiss="modal">Cancel</button>
                        <asp:Button ID="btnAdd" runat="server" Text="Add Department" CssClass="btn btn-primary" OnClick="btnAdd_Click" />
                    </div>
                </div>
            </div>
        </div>
    </div>
    <!-- /Add Department -->

    <!-- Edit Department -->
    <div class="modal fade" id="edit_department">
        <div class="modal-dialog modal-dialog-centered modal-md">
            <div class="modal-content">
                <div class="modal-header">
                    <h4 class="modal-title">Edit Department</h4>
                    <button type="button" class="btn-close custom-btn-close" data-bs-dismiss="modal" aria-label="Close">
                        <i class="ti ti-x"></i>
                    </button>
                </div>
                <div>
                    <div class="modal-body pb-0">
                        <asp:HiddenField ID="hfEditId" runat="server" ClientIDMode="Static" />
                        <div class="row">
                            <div class="col-md-12">
                                <div class="mb-3">
                                    <label class="form-label">Department Name</label>
                                    <asp:TextBox ID="txtEditName" runat="server" CssClass="form-control" ClientIDMode="Static"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-12">
                                <div class="mb-3">
                                    <label class="form-label">Status</label>
                                    <asp:DropDownList ID="ddlEditStatus" runat="server" CssClass="select" ClientIDMode="Static">
                                        <asp:ListItem Value="">Select</asp:ListItem>
                                        <asp:ListItem Value="Active">Active</asp:ListItem>
                                        <asp:ListItem Value="Inactive">Inactive</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="modal-footer">
                        <button type="button" class="btn btn-light me-2" data-bs-dismiss="modal">Cancel</button>
                        <asp:Button ID="btnSave" runat="server" Text="Save Department" CssClass="btn btn-primary" OnClick="btnSave_Click" />
                    </div>
                </div>
            </div>
        </div>
    </div>
    <!-- /Edit Department -->

    <!-- Delete Modal -->
    <div class="modal fade" id="delete_modal">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content">
                <div class="modal-body text-center">
                    <asp:HiddenField ID="hfDeleteId" runat="server" ClientIDMode="Static" />
                    <span class="avatar avatar-xl bg-transparent-danger text-danger mb-3">
                        <i class="ti ti-trash-x fs-36"></i>
                    </span>
                    <h4 class="mb-1">Confirm Delete</h4>
                    <p class="mb-3">Are you sure you want to delete this department? This can't be undone.</p>
                    <div class="d-flex justify-content-center">
                        <a href="javascript:void(0);" class="btn btn-light me-3" data-bs-dismiss="modal">Cancel</a>
                        <asp:LinkButton ID="btnDelete" runat="server" CssClass="btn btn-danger" OnClick="btnDelete_Click">Yes, Delete</asp:LinkButton>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <!-- /Delete Modal -->


    <script>
    window.addEventListener('load', function () {
        $(document).on('click', '.edit-dept', function () {
            $('#hfEditId').val($(this).data('id'));
            $('#txtEditName').val($(this).attr('data-name'));
            $('#ddlEditStatus').val($(this).attr('data-status')).trigger('change');
        });
        $(document).on('click', '.delete-dept', function () {
            $('#hfDeleteId').val($(this).data('id'));
        });
    });
    </script>

</asp:Content>
