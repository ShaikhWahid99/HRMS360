<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="EmpList.aspx.cs" Inherits="HRMS.Controller.Admin.EmpList" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
	Employee List
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

				<!-- Breadcrumb -->
				<div class="d-md-flex d-block align-items-center justify-content-between page-breadcrumb mb-3">
					<div class="my-auto mb-2">
						<h2 class="mb-1">Employee</h2>
						<nav>
							<ol class="breadcrumb mb-0">
								<li class="breadcrumb-item">
									<a href="index.html"><i class="ti ti-smart-home"></i></a>
								</li>
								<li class="breadcrumb-item">
									Employee
								</li>
								<li class="breadcrumb-item active" aria-current="page">Employee List</li>
							</ol>
						</nav>
					</div>
					<div class="d-flex my-xl-auto right-content align-items-center flex-wrap ">
						<div class="me-2 mb-2">
							<div class="d-flex align-items-center border bg-white rounded p-1 me-2 icon-list">
								<a href="EmpList.aspx" class="btn btn-icon btn-sm active bg-primary text-white me-1"><i class="ti ti-list-tree"></i></a>
								<a href="EmployeeGrid.aspx" class="btn btn-icon btn-sm"><i class="ti ti-layout-grid"></i></a>
							</div>
						</div>
						<div class="me-2 mb-2">
							<div class="dropdown">
								<a href="javascript:void(0);" class="dropdown-toggle btn btn-white d-inline-flex align-items-center" data-bs-toggle="dropdown">
									<i class="ti ti-file-export me-1"></i>Export
								</a>
                                <ul class="dropdown-menu dropdown-menu-end p-3">
                                    <li>
                                        <asp:LinkButton
                                            ID="btnExportPDF"
                                            runat="server"
                                            CssClass="dropdown-item rounded-1"
                                            OnClick="btnExportPDF_Click"
                                            CausesValidation="false">
            <i class="ti ti-file-type-pdf me-1"></i>
            Export as PDF
        </asp:LinkButton>
                                    </li>

                                    <li>
                                        <asp:LinkButton
                                            ID="btnExportExcel"
                                            runat="server"
                                            CssClass="dropdown-item rounded-1"
                                            OnClick="btnExportExcel_Click"
                                            CausesValidation="false">
            <i class="ti ti-file-type-xls me-1"></i>
            Export as Excel
        </asp:LinkButton>
                                    </li>
                                </ul>
							</div>
						</div>
						<div class="mb-2">
							<a href="#" data-bs-toggle="modal" data-bs-target="#add_employee" class="btn btn-primary d-flex align-items-center"><i class="ti ti-circle-plus me-2"></i>Add Employee</a>
						</div>
						<div class="head-icons ms-2">
							<a href="javascript:void(0);" class="" data-bs-toggle="tooltip" data-bs-placement="top" data-bs-original-title="Collapse" id="collapse-header">
								<i class="ti ti-chevrons-up"></i>
							</a>
						</div>
					</div>
				</div>
				<!-- /Breadcrumb -->

				<div class="row">

					<!-- Total Plans -->
					<div class="col-lg-3 col-md-6 d-flex">
						<div class="card flex-fill">
							<div class="card-body d-flex align-items-center justify-content-between">
								<div class="d-flex align-items-center overflow-hidden">
									<div>
										<span class="avatar avatar-lg bg-dark rounded-circle"><i class="ti ti-users"></i></span>
									</div>
									<div class="ms-2 overflow-hidden">
										<p class="fs-12 fw-medium mb-1 text-truncate">Total Employee</p>
										<h4><asp:Label ID="lblTotalEmployees" runat="server" Text="0"></asp:Label></h4>
									</div>
								</div>
								<div>                                    
									<%--<span class="badge badge-soft-purple badge-sm fw-normal">
										<i class="ti ti-arrow-wave-right-down"></i>
										+19.01%
									</span>--%>
                                </div>
							</div>
						</div>
					</div>
					<!-- /Total Plans -->

					<!-- Total Plans -->
					<div class="col-lg-3 col-md-6 d-flex">
						<div class="card flex-fill">
							<div class="card-body d-flex align-items-center justify-content-between">
								<div class="d-flex align-items-center overflow-hidden">
									<div>
										<span class="avatar avatar-lg bg-success rounded-circle"><i class="ti ti-user-share"></i></span>
									</div>
									<div class="ms-2 overflow-hidden">
										<p class="fs-12 fw-medium mb-1 text-truncate">Active</p>
										<h4><asp:Label ID="lblActiveEmployees" runat="server" Text="0"></asp:Label></h4>
									</div>
								</div>
								<div>                                    
									<%--<span class="badge badge-soft-primary badge-sm fw-normal">
										<i class="ti ti-arrow-wave-right-down"></i>
										+19.01%
									</span>--%>
                                </div>
							</div>
						</div>
					</div>
					<!-- /Total Plans -->

					<!-- Inactive Plans -->
					<div class="col-lg-3 col-md-6 d-flex">
						<div class="card flex-fill">
							<div class="card-body d-flex align-items-center justify-content-between">
								<div class="d-flex align-items-center overflow-hidden">
									<div>
										<span class="avatar avatar-lg bg-danger rounded-circle"><i class="ti ti-user-pause"></i></span>
									</div>
									<div class="ms-2 overflow-hidden">
										<p class="fs-12 fw-medium mb-1 text-truncate">InActive</p>
										<h4>	<asp:Label ID="lblInactiveEmployees" runat="server" Text="0"></asp:Label></h4>
									</div>
								</div>
								<div>                                    
									<%--<span class="badge badge-soft-dark badge-sm fw-normal">
										<i class="ti ti-arrow-wave-right-down"></i>
										+19.01%
									</span>--%>
                                </div>
							</div>
						</div>
					</div>
					<!-- /Inactive Companies -->

					<!-- No of Plans  -->
					<div class="col-lg-3 col-md-6 d-flex">
						<div class="card flex-fill">
							<div class="card-body d-flex align-items-center justify-content-between">
								<div class="d-flex align-items-center overflow-hidden">
									<div>
										<span class="avatar avatar-lg bg-info rounded-circle"><i class="ti ti-user-plus"></i></span>
									</div>
									<div class="ms-2 overflow-hidden">
										<p class="fs-12 fw-medium mb-1 text-truncate">New Joiners</p>
										<h4>	<asp:Label ID="lblNewJoiners" runat="server" Text="0"></asp:Label></h4>
									</div>
								</div>
								<div>                                    
									<%--<span class="badge badge-soft-secondary badge-sm fw-normal">
										<i class="ti ti-arrow-wave-right-down"></i>
										+19.01%
									</span>--%>
                                </div>
							</div>
						</div>
					</div>
					<!-- /No of Plans -->

				</div>

				<div class="card">
					
                    <div class="card-header d-flex align-items-center justify-content-between flex-wrap row-gap-3">
                        <h5>Employee List</h5>

                        <div class="d-flex my-xl-auto right-content align-items-center flex-wrap row-gap-3">

                            <div class="me-3">
                                <div class="input-icon-end position-relative">
                                    <asp:TextBox ID="txtDateFilter" runat="server"
                                        CssClass="form-control date-range daterange"
                                        placeholder="dd/mm/yyyy - dd/mm/yyyy"
                                        autocomplete="off">
                                    </asp:TextBox>
                                </div>
                            </div>

                            <div class="me-3">
                                <asp:DropDownList ID="ddlDesignationFilter" runat="server"
                                    CssClass="form-select"
                                    AutoPostBack="true"
                                    OnSelectedIndexChanged="ddlDesignationFilter_SelectedIndexChanged">
                                </asp:DropDownList>
                            </div>

                            <div class="me-3">
                                <asp:DropDownList ID="ddlStatusFilter" runat="server"
                                    CssClass="form-select"
                                    AutoPostBack="true"
                                    OnSelectedIndexChanged="ddlStatusFilter_SelectedIndexChanged">
                                    <asp:ListItem Text="All Status" Value=""></asp:ListItem>
                                    <asp:ListItem Text="Active" Value="Active"></asp:ListItem>
                                    <asp:ListItem Text="Inactive" Value="Inactive"></asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div>
                                <asp:DropDownList ID="ddlSortBy" runat="server"
                                    CssClass="form-select"
                                    AutoPostBack="true"
                                    OnSelectedIndexChanged="ddlSortBy_SelectedIndexChanged">

                                    <asp:ListItem Text="All Employees" Value="" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="Last 7 Days" Value="Last7Days"></asp:ListItem>
                                    <asp:ListItem Text="Last Month" Value="LastMonth"></asp:ListItem>
                                    <asp:ListItem Text="Ascending" Value="Ascending"></asp:ListItem>
                                    <asp:ListItem Text="Descending" Value="Descending"></asp:ListItem>

                                </asp:DropDownList>
                            </div>

                            <div class="ms-3">
                                <asp:Button ID="btnDateFilter" runat="server"
                                    Text="Apply"
                                    CssClass="btn btn-primary"
                                    OnClick="btnDateFilter_Click" />
                            </div>

                        </div>
                    </div>



                    <asp:Label ID="lblMessage" runat="server"
                        CssClass="text-danger d-block mb-2">
					</asp:Label>
                    <div class="card-body p-0">
						<div class="custom-datatable-filter txtEmail-responsive">
                            <table id="tblEmployees" class="table datatable" data-order="[]">
                                <thead class="thead-light">
                                    <tr>
                                        <th>Id</th>
                                        <th>Name</th>
                                        <th>Email</th>
                                        <th>Number</th>
                                        <th>Designation</th>
                                        <th>Reporting Manager</th>
                                        <th>DOJ</th>
                                        <th>Status</th>
                                        <th>CreatedBy</th>
                                        <th>ModifiedBy</th>
                                        <th>Action</th>
                                    </tr>
                                </thead>

                                <tbody>
                                    <asp:Repeater ID="rptEmployees" runat="server"  OnItemCommand="rptEmployees_ItemCommand">
                                        <ItemTemplate>
                                            <tr>
                                                <td><%# Eval("UserId") %></td>

                                                <td>
                                                    <div class="d-flex align-items-center">
                                                        <span class="avatar avatar-md">
                                                            <img src='<%# ResolveUrl("~/" + Eval("ProfilePicture")) %>'
                                                                class="img-fluid rounded-circle"
                                                                alt="Profile" />
                                                             <%--   onerror="this.src='../../assets/img/users/user-01.jpg';" />--%>
                                                        </span>
                                                        <div class="ms-2">
                                                            <p class="text-dark mb-0">
                                                                <%# Eval("FirstName") %> <%# Eval("LastName") %>
                                                            </p>
                                                        </div>
                                                    </div>
                                                </td>

                                                <td><%# Eval("Email") %></td>
                                                <td><%# Eval("PhoneNumber") %></td>
                                                <td><%# Eval("DesignationName") %></td>
                                                <td><%# Eval("ReportingManager") %></td>
                                                <td><%# Eval("DateOfJoining", "{0:dd MMM yyyy}") %></td>

                                                <td>
                                                    <span class='<%# Eval("Status").ToString() == "Active" ? "badge badge-success d-inline-flex align-items-center badge-xs" : "badge badge-danger d-inline-flex align-items-center badge-xs" %>'>
                                                        <i class="ti ti-point-filled me-1"></i>
                                                        <%# Eval("Status") %>
                        </span>
                                                </td>

                                                <td><%# Eval("CreatedBy") %></td>
                                                <td><%# Eval("ModifiedBy") %></td>

                                                <td>
                                                    <div class="action-icon d-inline-flex">
                                                        <a href="javascript:void(0);" class="me-2 edit-emp"
                                                            data-bs-toggle="modal" data-bs-target="#edit_employee"
                                                            data-id='<%# Eval("UserId") %>'
                                                            data-first='<%# HttpUtility.HtmlAttributeEncode(Convert.ToString(Eval("FirstName"))) %>'
                                                            data-last='<%# HttpUtility.HtmlAttributeEncode(Convert.ToString(Eval("LastName"))) %>'
                                                            data-email='<%# HttpUtility.HtmlAttributeEncode(Convert.ToString(Eval("Email"))) %>'
                                                            data-phone='<%# HttpUtility.HtmlAttributeEncode(Convert.ToString(Eval("PhoneNumber"))) %>'
                                                            data-doj='<%# Eval("DateOfJoining", "{0:yyyy-MM-dd}") %>'
                                                            data-dob='<%# Eval("DateOfBirth", "{0:yyyy-MM-dd}") %>'
                                                            data-role='<%# Eval("RoleId") %>'
                                                            data-dept='<%# Eval("DepartmentId") %>'
                                                            data-desig='<%# Eval("DesignationId") %>'
                                                            data-manager='<%# HttpUtility.HtmlAttributeEncode(Convert.ToString(Eval("ReportingManager"))) %>'
                                                            data-gender='<%# HttpUtility.HtmlAttributeEncode(Convert.ToString(Eval("Gender"))) %>'
                                                            data-status='<%# HttpUtility.HtmlAttributeEncode(Convert.ToString(Eval("Status"))) %>'
                                                            data-address='<%# HttpUtility.HtmlAttributeEncode(Convert.ToString(Eval("Address"))) %>'
                                                            data-about='<%# HttpUtility.HtmlAttributeEncode(Convert.ToString(Eval("AboutEmployee"))) %>'>
                                                            <i class="ti ti-edit"></i>
                                                        </a>

                                                        <asp:LinkButton
                                                            ID="btnSelectDelete"
                                                            runat="server"
                                                            CssClass="dropdown-item"
                                                            CommandName="SelectDelete"
                                                            CommandArgument='<%# Eval("UserId") %>'
                                                            CausesValidation="false">
															<i class="ti ti-trash me-2"></i>
														</asp:LinkButton>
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


			<div class="footer d-sm-flex align-items-center justify-content-between border-top bg-white p-3">
				<p class="mb-0">2014 - 2025 &copy; SmartHR.</p>
				<p>Designed &amp; Developed By <a href="javascript:void(0);" class="text-primary">Dreams</a></p>
			</div>

    <!-- Add Employee -->
    <div class="modal fade" id="add_employee" tabindex="-1">
        <div class="modal-dialog modal-dialog-centered modal-lg">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title">Add New Employee</h4>
                    <button type="button" class="btn-close custom-btn-close"
                        data-bs-dismiss="modal" aria-label="Close">
                    </button>
                </div>

                <div class="modal-body pb-0">


                    <asp:Label ID="lblAddMessage" runat="server"
                        Visible="false"
                        CssClass="alert alert-danger d-block mb-3">
    </asp:Label>

                    <div class="row">

                        <div class="col-md-12">
                            <div class="bg-light rounded p-3 mb-4">
                                <h6 class="mb-1">Upload Profile Image</h6>
                                <p class="fs-12">Image should be below 4 MB.</p>
                                <asp:FileUpload ID="fuProfileImage" runat="server"
                                    CssClass="form-control"
                                    accept=".jpg,.jpeg,.png,.webp" />
                            </div>
                        </div>

                        <div class="col-md-6">
                            <div class="mb-3">
                                <label class="form-label">First Name *</label>
                                <asp:TextBox ID="txtFirstName" runat="server"
                                    CssClass="form-control" MaxLength="100" />
                            </div>
                        </div>

                        <div class="col-md-6">
                            <div class="mb-3">
                                <label class="form-label">Last Name *</label>
                                <asp:TextBox ID="txtLastName" runat="server"
                                    CssClass="form-control" MaxLength="100" />
                            </div>
                        </div>

                        <div class="col-md-6">
                            <div class="mb-3">
                                <label class="form-label">Email *</label>
                                <asp:TextBox ID="txtEmail" runat="server"
                                    CssClass="form-control"
                                    TextMode="Email"
                                    MaxLength="255"
                                    autocomplete="new-password" />

                            </div>
                        </div>

                        <div class="col-md-6">
                            <div class="mb-3">
                                <label class="form-label">Phone Number *</label>
                                <asp:TextBox ID="txtPhone" runat="server"
                                    CssClass="form-control" MaxLength="20" />
                            </div>
                        </div>

                        <div class="col-md-6">
                            <div class="mb-3">
                                <label class="form-label">Password *</label>
                                <asp:TextBox ID="txtPassword" runat="server"
                                    CssClass="form-control" TextMode="Password" autocomplete="new-password" />
                            </div>
                        </div>

                        <div class="col-md-6">
                            <div class="mb-3">
                                <label class="form-label">Confirm Password *</label>
                                <asp:TextBox ID="txtConfirmPassword" runat="server"
                                    CssClass="form-control" TextMode="Password" autocomplete="new-password"/>
                            </div>
                        </div>

                        <div class="col-md-6">
                            <div class="mb-3">
                                <label class="form-label">Joining Date *</label>
                                <asp:TextBox ID="txtJoiningDate" runat="server"
                                    CssClass="form-control" TextMode="Date" />
                            </div>
                        </div>

                        <div class="col-md-6">
                            <div class="mb-3">
                                <label class="form-label">Birth Date *</label>
                                <asp:TextBox ID="txtBirthDate" runat="server"
                                    CssClass="form-control" TextMode="Date" />
                            </div>
                        </div>

                        <div class="col-md-6">
                            <div class="mb-3">
                                <label class="form-label">Role *</label>
                                <asp:DropDownList ID="ddlAddRole" runat="server"
                                    CssClass="form-select" />
                            </div>
                        </div>

                        <div class="col-md-6">
                            <div class="mb-3">
                                <label class="form-label">Department *</label>
                                <asp:DropDownList ID="ddlAddDepartment" runat="server"
                                    CssClass="form-select" />
                            </div>
                        </div>

                        <div class="col-md-6">
                            <div class="mb-3">
                                <label class="form-label">Designation *</label>
                                <asp:DropDownList ID="ddlAddDesignation" runat="server"
                                    CssClass="form-select" />
                            </div>
                        </div>

                        <div class="col-md-6">
                            <div class="mb-3">
                                <label class="form-label">Reporting Manager</label>
                                <asp:DropDownList ID="ddlAddManager" runat="server"
                                    CssClass="form-select" />
                            </div>
                        </div>

                        <div class="col-md-6">
                            <div class="mb-3">
                                <label class="form-label">Gender *</label>
                                <asp:DropDownList ID="ddlAddGender" runat="server"
                                    CssClass="form-select">
                                    <asp:ListItem Text="Select Gender" Value="" />
                                    <asp:ListItem Text="Male" Value="Male" />
                                    <asp:ListItem Text="Female" Value="Female" />
                                    <asp:ListItem Text="Other" Value="Other" />
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-md-6">
                            <div class="mb-3">
                                <label class="form-label">Status *</label>
                                <asp:DropDownList ID="ddlAddStatus" runat="server"
                                    CssClass="form-select">
                                    <asp:ListItem Text="Select Status" Value="" />
                                    <asp:ListItem Text="Active" Value="Active" />
                                    <asp:ListItem Text="Inactive" Value="Inactive" />
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="col-md-12">
                            <div class="mb-3">
                                <label class="form-label">Address *</label>
                                <asp:TextBox ID="txtAddress" runat="server"
                                    CssClass="form-control" TextMode="MultiLine"
                                    Rows="2" />
                            </div>
                        </div>

                        <div class="col-md-12">
                            <div class="mb-3">
                                <label class="form-label">About Employee *</label>
                                <asp:TextBox ID="txtAbout" runat="server"
                                    CssClass="form-control" TextMode="MultiLine"
                                    Rows="3" />
                            </div>
                        </div>

                    </div>
                </div>

                <div class="modal-footer">
                    <button type="button" class="btn btn-outline-light border me-2"
                        data-bs-dismiss="modal">
                        Cancel
               
                    </button>

                    <asp:Button ID="btnAddEmployee" runat="server"
                        Text="Save Employee"
                        CssClass="btn btn-primary"
                        OnClick="btnAddEmployee_Click"
                        UseSubmitBehavior="false" />
                </div>

            </div>
        </div>
    </div>
    <!-- /Add Employee -->


    <!-- Edit Employee -->
    <asp:HiddenField ID="hfEditId" runat="server" ClientIDMode="Static" />
    <div class="modal fade" id="edit_employee" tabindex="-1">
        <div class="modal-dialog modal-dialog-centered modal-lg">
            <div class="modal-content">
                <div class="modal-header">
                    <div class="d-flex align-items-center">
                        <h4 class="modal-title me-2">Edit Employee</h4>
                        <span>Employee ID : <span id="spnEditId"></span></span>
                    </div>
                    <button type="button" class="btn-close custom-btn-close" data-bs-dismiss="modal" aria-label="Close">
                        <i class="ti ti-x"></i>
                    </button>
                </div>
                <div class="modal-body pb-0">
                    <asp:Label ID="lblEditMessage" runat="server" Visible="false"
                        CssClass="alert alert-danger d-block mb-3"></asp:Label>
                    <div class="row">
                        <div class="col-md-6">
                            <div class="mb-3">
                                <label class="form-label">First Name *</label>
                                <asp:TextBox ID="txtEditFirstName" runat="server" ClientIDMode="Static" CssClass="form-control" MaxLength="100" />
                            </div>
                        </div>
                        <div class="col-md-6">
                            <div class="mb-3">
                                <label class="form-label">Last Name *</label>
                                <asp:TextBox ID="txtEditLastName" runat="server" ClientIDMode="Static" CssClass="form-control" MaxLength="100" />
                            </div>
                        </div>
                        <div class="col-md-6">
                            <div class="mb-3">
                                <label class="form-label">Email *</label>
                                <asp:TextBox ID="txtEditEmail" runat="server" ClientIDMode="Static" CssClass="form-control" TextMode="Email" MaxLength="255" autocomplete="off" />
                            </div>
                        </div>
                        <div class="col-md-6">
                            <div class="mb-3">
                                <label class="form-label">Phone Number *</label>
                                <asp:TextBox ID="txtEditPhone" runat="server" ClientIDMode="Static" CssClass="form-control" MaxLength="20" />
                            </div>
                        </div>
                        <div class="col-md-6">
                            <div class="mb-3">
                                <label class="form-label">Joining Date *</label>
                                <asp:TextBox ID="txtEditJoiningDate" runat="server" ClientIDMode="Static" CssClass="form-control" TextMode="Date" />
                            </div>
                        </div>
                        <div class="col-md-6">
                            <div class="mb-3">
                                <label class="form-label">Birth Date *</label>
                                <asp:TextBox ID="txtEditBirthDate" runat="server" ClientIDMode="Static" CssClass="form-control" TextMode="Date" />
                            </div>
                        </div>
                        <div class="col-md-6">
                            <div class="mb-3">
                                <label class="form-label">Role *</label>
                                <asp:DropDownList ID="ddlEditRole" runat="server" ClientIDMode="Static" CssClass="form-select" />
                            </div>
                        </div>
                        <div class="col-md-6">
                            <div class="mb-3">
                                <label class="form-label">Department *</label>
                                <asp:DropDownList ID="ddlEditDepartment" runat="server" ClientIDMode="Static" CssClass="form-select" />
                            </div>
                        </div>
                        <div class="col-md-6">
                            <div class="mb-3">
                                <label class="form-label">Designation *</label>
                                <asp:DropDownList ID="ddlEditDesignation" runat="server" ClientIDMode="Static" CssClass="form-select" />
                            </div>
                        </div>
                        <div class="col-md-6">
                            <div class="mb-3">
                                <label class="form-label">Reporting Manager</label>
                                <asp:DropDownList ID="ddlEditManager" runat="server" ClientIDMode="Static" CssClass="form-select" />
                            </div>
                        </div>
                        <div class="col-md-6">
                            <div class="mb-3">
                                <label class="form-label">Gender *</label>
                                <asp:DropDownList ID="ddlEditGender" runat="server" ClientIDMode="Static" CssClass="form-select">
                                    <asp:ListItem Text="Select Gender" Value="" />
                                    <asp:ListItem Text="Male" Value="Male" />
                                    <asp:ListItem Text="Female" Value="Female" />
                                    <asp:ListItem Text="Other" Value="Other" />
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="col-md-6">
                            <div class="mb-3">
                                <label class="form-label">Status *</label>
                                <asp:DropDownList ID="ddlEditStatus" runat="server" ClientIDMode="Static" CssClass="form-select">
                                    <asp:ListItem Text="Select Status" Value="" />
                                    <asp:ListItem Text="Active" Value="Active" />
                                    <asp:ListItem Text="Inactive" Value="Inactive" />
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="col-md-12">
                            <div class="mb-3">
                                <label class="form-label">Address *</label>
                                <asp:TextBox ID="txtEditAddress" runat="server" ClientIDMode="Static" CssClass="form-control" TextMode="MultiLine" Rows="2" />
                            </div>
                        </div>
                        <div class="col-md-12">
                            <div class="mb-3">
                                <label class="form-label">About Employee *</label>
                                <asp:TextBox ID="txtEditAbout" runat="server" ClientIDMode="Static" CssClass="form-control" TextMode="MultiLine" Rows="3" />
                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-outline-light border me-2" data-bs-dismiss="modal">Cancel</button>
                    <asp:Button ID="btnSaveEmployee" runat="server" Text="Save"
                        CssClass="btn btn-primary" OnClick="btnSaveEmployee_Click"
                        UseSubmitBehavior="false" />
                </div>
            </div>
        </div>
    </div>
    <!-- /Edit Employee -->

		<!-- Add Employee Success -->
		<div class="modal fade" id="success_modal" role="dialog">
			<div class="modal-dialog modal-dialog-centered modal-sm">
				<div class="modal-content">
					<div class="modal-body">
						<div class="text-center p-3">
							<span class="avatar avatar-lg avatar-rounded bg-success mb-3"><i class="ti ti-check fs-24"></i></span>
							<h5 class="mb-2">Employee Added Successfully</h5>
							<p class="mb-3">Stephan Peralt has been added with Client ID : <span class="text-primary">#EMP - 0001</span>
							</p>
							<div>
								<div class="row g-2">
									<div class="col-6">
										<a href="EmpList.aspx" class="btn btn-dark w-100">Back to List</a>
									</div>
									<div class="col-6">
										<a href="EmployeeDetails.aspx" class="btn btn-primary w-100">Detail Page</a>
									</div>
								</div>
							</div>
						</div>
					</div>
				</div>
			</div>
		</div>
		<!-- /Add Client Success -->


	<asp:HiddenField ID="hfDeleteEmployeeId" runat="server" />

    <!-- Delete Modal -->
    <div class="modal fade" id="delete_modal" tabindex="-1">
        <div class="modal-dialog modal-dialog-centered modal-sm">
            <div class="modal-content">
                <div class="modal-body text-center">

                    <span class="avatar avatar-xl bg-transparent-danger text-danger mb-3">
                        <i class="ti ti-trash-x fs-36"></i>
                    </span>

                    <h4 class="mb-1">Confirm Delete</h4>

                    <p class="mb-3">
                        Are you sure you want to delete this employee?
                    This action cannot be undone.
               
                    </p>

                    <div class="d-flex justify-content-center">
                        <button type="button" class="btn btn-light me-3"
                            data-bs-dismiss="modal">
                            Cancel
                   
                        </button>

                        <asp:Button
                            ID="btnDeleteEmployee"
                            runat="server"
                            Text="Yes, Delete"
                            CssClass="btn btn-danger"
                            OnClick="btnDeleteEmployee_Click"
                            CausesValidation="false" />
                    </div>

                </div>
            </div>
        </div>
    </div>
    <!-- /Delete Modal -->

<script>
window.addEventListener('load', function () {

    // Fill the edit modal when an edit icon is clicked
    // (getAttribute keeps leading zeros in phone numbers; jQuery .data() would remove them)
    document.addEventListener('click', function (e) {
        var a = e.target.closest('.edit-emp');
        if (!a) return;

        document.getElementById('hfEditId').value = a.getAttribute('data-id');
        document.getElementById('spnEditId').innerText = a.getAttribute('data-id');
        document.getElementById('txtEditFirstName').value = a.getAttribute('data-first');
        document.getElementById('txtEditLastName').value = a.getAttribute('data-last');
        document.getElementById('txtEditEmail').value = a.getAttribute('data-email');
        document.getElementById('txtEditPhone').value = a.getAttribute('data-phone');
        document.getElementById('txtEditJoiningDate').value = a.getAttribute('data-doj');
        document.getElementById('txtEditBirthDate').value = a.getAttribute('data-dob');
        document.getElementById('ddlEditRole').value = a.getAttribute('data-role');
        document.getElementById('ddlEditDepartment').value = a.getAttribute('data-dept');
        document.getElementById('ddlEditDesignation').value = a.getAttribute('data-desig');
        document.getElementById('ddlEditGender').value = a.getAttribute('data-gender');
        document.getElementById('ddlEditStatus').value = a.getAttribute('data-status');
        document.getElementById('txtEditAddress').value = a.getAttribute('data-address');
        document.getElementById('txtEditAbout').value = a.getAttribute('data-about');

        // Manager is stored as a name, so select by text
        var mgr = document.getElementById('ddlEditManager');
        mgr.selectedIndex = 0;
        for (var i = 0; i < mgr.options.length; i++) {
            if (mgr.options[i].text === a.getAttribute('data-manager')) {
                mgr.selectedIndex = i;
                break;
            }
        }
    });

    // Stop Chrome from putting the login email into the table search box
    function cleanSearch() {
        var box = document.querySelector('#tblEmployees_wrapper input[type="search"]')
               || document.querySelector('#tblEmployees_filter input');
        if (!box) return;
        box.setAttribute('autocomplete', 'off');
        box.setAttribute('name', 'empTableSearch');
        if (box.value.indexOf('@') > -1 && document.activeElement !== box) {
            box.value = '';
            box.dispatchEvent(new Event('input', { bubbles: true }));
        }
    }
    cleanSearch();
    setTimeout(cleanSearch, 500);
    setTimeout(cleanSearch, 1500);
});
</script>

</asp:Content>
