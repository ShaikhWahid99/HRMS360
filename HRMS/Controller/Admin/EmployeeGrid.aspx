<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="EmployeeGrid.aspx.cs" Inherits="HRMS.Controller.Admin.EmployeeGrid" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
	Employee Grid
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

				<!-- Breadcrumb -->
				<div class="d-md-flex d-block align-items-center justify-content-between page-breadcrumb mb-3">
					<div class="my-auto mb-2">
						<h2 class="mb-1">Employee</h2>
						<nav>
							<ol class="breadcrumb mb-0">
								<li class="breadcrumb-item">
									<a href="AdminDash.aspx"><i class="ti ti-smart-home"></i></a>
								</li>
								<li class="breadcrumb-item">
									Employee
								</li>
								<li class="breadcrumb-item active" aria-current="page">Employee Grid</li>
							</ol>
						</nav>
					</div>
					<div class="d-flex my-xl-auto right-content align-items-center flex-wrap ">
						<div class="me-2 mb-2">
							<div class="d-flex align-items-center border bg-white rounded p-1 me-2 icon-list">
								<a href="EmpList.aspx" class="btn btn-icon btn-sm me-1"><i class="ti ti-list-tree"></i></a>
								<a href="EmployeeGrid.aspx" class="btn btn-icon btn-sm active bg-primary text-white"><i class="ti ti-layout-grid"></i></a>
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

	<asp:Label ID="lblMessage" runat="server" Visible="false"></asp:Label>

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
										<%--<h4>1007</h4>--%>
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
										<%--<h4>1007</h4>--%>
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
										<h4><asp:Label ID="lblInactiveEmployees" runat="server" Text="0"></asp:Label></h4>
										<%--<h4>1007</h4>--%>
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
										<h4><asp:Label ID="lblNewJoiners" runat="server" Text="0"></asp:Label></h4>
										<%--<h4>67</h4>--%>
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
					<div class="card-body p-3">
						<div class="d-flex align-items-center justify-content-between flex-wrap row-gap-3">
							<h5>Employees Grid</h5>
							<div class="d-flex align-items-center flex-wrap row-gap-3">
                                <div class="dropdown me-3">
                                    <a href="javascript:void(0);" class="dropdown-toggle btn btn-white d-inline-flex align-items-center" data-bs-toggle="dropdown">
                                        <asp:Label ID="lblDesignationFilter" runat="server" Text="Designation"></asp:Label>
                                    </a>
                                    <ul class="dropdown-menu dropdown-menu-end p-3">
                                        <li>
                                            <asp:LinkButton ID="btnDesignationAll" runat="server" CssClass="dropdown-item rounded-1" OnClick="btnDesignationAll_Click">All Designations</asp:LinkButton>
                                        </li>
                                        <asp:Repeater ID="rptDesignations" runat="server" OnItemCommand="rptDesignations_ItemCommand">
                                            <ItemTemplate>
                                                <li>
                                                    <asp:LinkButton ID="btnDesignation" runat="server" CssClass="dropdown-item rounded-1" CommandName="pick" CommandArgument='<%# Eval("DesignationId") %>'><%# Eval("Name") %></asp:LinkButton>
                                                </li>
                                            </ItemTemplate>
                                        </asp:Repeater>
                                    </ul>
                                </div>
                                <div class="dropdown">
                                    <a href="javascript:void(0);" data-bs-toggle="dropdown" class="dropdown-toggle btn btn-white d-inline-flex align-items-center">Sort By :
                                        <asp:Label ID="lblSortFilter" runat="server" Text="Default"></asp:Label>
                                    </a>
                                    <ul class="dropdown-menu dropdown-menu-end p-3">
                                        <li>
                                            <asp:LinkButton ID="btnSortRecent" runat="server" CssClass="dropdown-item rounded-1" CommandArgument="Last7Days" OnClick="btnSort_Click">Last 7 Days</asp:LinkButton>
                                        </li>
                                        <li>
                                            <asp:LinkButton ID="btnSortAsc" runat="server" CssClass="dropdown-item rounded-1" CommandArgument="Ascending" OnClick="btnSort_Click">Ascending</asp:LinkButton>
                                        </li>
                                    </ul>
                                </div>
							</div>
						</div>
					</div>
				</div>

				<!-- Clients Grid -->
    <div class="row">
        <asp:Repeater ID="rptEmployees" runat="server">
            <ItemTemplate>
                <div class="col-xl-3 col-lg-4 col-md-6">
                    <div class="card">
                        <div class="card-body">
                            <div class="d-flex justify-content-between align-items-start mb-2">
                                <div class="form-check form-check-md">
                                    <input class="form-check-input" type="checkbox">
                                </div>
                                <div>
                                    <a href="EmployeeDetails.aspx" class="avatar avatar-xl avatar-rounded online border p-1 border-primary rounded-circle">
									<img src='<%# Eval("ProfilePicture").ToString() == "" ? ResolveUrl("~/assets/img/users/user-32.jpg") : ResolveUrl("~/" + Eval("ProfilePicture")) %>' class="img-fluid h-auto w-auto" alt="img">                                    </a>
                                </div>
                                <div class="dropdown">
                                 <button class="btn btn-icon btn-sm rounded-circle" type="button" data-bs-toggle="dropdown" aria-expanded="false">
                                        <i class="ti ti-dots-vertical"></i>
                                    </button>
                                      <%-- <ul class="dropdown-menu dropdown-menu-end p-3">
                                        <li>
                                            <a class="dropdown-item rounded-1" href="javascript:void(0);" data-bs-toggle="modal" data-bs-target="#edit_employee">
                                                <i class="ti ti-edit me-1"></i>Edit
                                            </a>
                                        </li>
                                        <li>
                                            <a class="dropdown-item rounded-1 delete-employee" href="javascript:void(0);" data-id='<%# Eval("UserId") %>' data-bs-toggle="modal" data-bs-target="#delete_modal"><i class="ti ti-trash me-1"></i>Delete</a>
                                        </li>
                                    </ul>--%>
                                </div>
                            </div>
                            <div class="text-center mb-3">
                                <h6 class="mb-1"><a href="EmployeeDetails.aspx"><%# Eval("FirstName") %> <%# Eval("LastName") %></a></h6>
                                <span class="badge bg-pink-transparent fs-10 fw-medium"><%# Eval("DesignationName").ToString() == "" ? Eval("RoleName") : Eval("DesignationName") %></span>
                            </div>
                            <div class="text-center">
                                <p class="mb-1 fs-12"><i class="ti ti-building me-1"></i><%# Eval("DepartmentName").ToString() == "" ? "-" : Eval("DepartmentName") %></p>
                                <p class="mb-2 fs-12"><i class="ti ti-mail me-1"></i><%# Eval("Email") %></p>
                                <span class='badge <%# Eval("Status").ToString() == "Active" ? "badge-success" : "badge-danger" %> d-inline-flex align-items-center badge-xs'>
                                    <i class="ti ti-point-filled me-1"></i><%# Eval("Status") %>
                                </span>
                            </div>
                        </div>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
				<!-- /Clients Grid -->

			<div class="footer d-sm-flex align-items-center justify-content-between border-top bg-white p-3">
				<p class="mb-0">2014 - 2025 &copy; SmartHR.</p>
				<p>Designed &amp; Developed By <a href="javascript:void(0);" class="text-primary">Dreams</a></p>
			</div>

		<!-- Add Employee -->
<div class="modal fade" id="add_employee">
    <div class="modal-dialog modal-dialog-centered modal-lg">
        <div class="modal-content">
            <div class="modal-header">
                <h4 class="modal-title me-2">Add New Employee</h4>
                <button type="button" class="btn-close custom-btn-close" data-bs-dismiss="modal" aria-label="Close">
                    <i class="ti ti-x"></i>
                </button>
            </div>
            <div>
                <div class="contact-grids-tab">
                    <ul class="nav nav-underline" id="myTab" role="tablist">
                        <li class="nav-item" role="presentation">
                            <button class="nav-link active" id="info-tab" data-bs-toggle="tab" data-bs-target="#basic-info" type="button" role="tab" aria-selected="true">Basic Information</button>
                        </li>
                    </ul>
                </div>
                <div class="tab-content" id="myTabContent">
                    <div class="tab-pane fade show active" id="basic-info" role="tabpanel" aria-labelledby="info-tab" tabindex="0">
                        <div class="modal-body pb-0">

                            <asp:Label ID="lblAddMessage" runat="server" Visible="false" CssClass="alert alert-danger d-block mb-3"></asp:Label>

                            <!-- Profile image -->
                                <div class="col-md-12">
                                    <div class="d-flex align-items-center flex-wrap row-gap-3 bg-light w-100 rounded p-3 mb-4">
                                        <div class="d-flex align-items-center justify-content-center avatar avatar-xxl rounded-circle border border-dashed me-2 flex-shrink-0 text-dark frames">
                                            <i class="ti ti-photo text-gray-2 fs-16"></i>
                                        </div>
                                        <div class="profile-upload">
                                            <div class="mb-2">
                                                <h6 class="mb-1">Upload Profile Image</h6>
                                                <p class="fs-12">Image should be below 4 mb</p>
                                            </div>
                                            <div class="profile-uploader d-flex align-items-center">
                                                <div class="drag-upload-btn btn btn-sm btn-primary me-2">
                                                    Upload
                                                    <asp:FileUpload ID="fuProfileImage" runat="server" CssClass="form-control image-sign"  accept=".jpg,.jpeg,.png,.webp" />
                                                </div>
                                                <a href="javascript:void(0);" id="btnCancelUpload" class="btn btn-light btn-sm">Cancel</a>
												<span id="lblSelectedFileName" class="ms-2 fs-12 text-muted">No file chosen</span>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <!-- First Name / Last Name -->
                                <div class="col-md-6">
                                    <div class="mb-3">
                                        <label class="form-label">First Name <span class="text-danger">*</span></label>
                                        <asp:TextBox ID="txtFirstName" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="mb-3">
                                        <label class="form-label">Last Name</label>
                                        <asp:TextBox ID="txtLastName" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                </div>

                                <!-- Email / Password -->
                                <div class="col-md-6">
                                    <div class="mb-3">
                                        <label class="form-label">Email <span class="text-danger">*</span></label>
                                        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="mb-3">
                                        <label class="form-label">Password <span class="text-danger">*</span></label>
                                        <div class="pass-group">
                                            <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="pass-input form-control"></asp:TextBox>
                                            <span class="ti toggle-password ti-eye-off"></span>
                                        </div>
                                    </div>
                                </div>

                                <!-- Joining Date / Birth Date -->
                                <div class="col-md-6">
                                    <div class="mb-3">
                                        <label class="form-label">Joining Date <span class="text-danger">*</span></label>
                                        <div class="input-icon-end position-relative">
                                            <asp:TextBox ID="txtJoiningDate" runat="server" CssClass="form-control datetimepicker" placeholder="dd/mm/yyyy"></asp:TextBox>
                                            <span class="input-icon-addon">
                                                <i class="ti ti-calendar text-gray-7"></i>
                                            </span>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="mb-3">
                                        <label class="form-label">Birth Date <span class="text-danger">*</span></label>
                                        <div class="input-icon-end position-relative">
                                            <asp:TextBox ID="txtBirthDate" runat="server" CssClass="form-control datetimepicker" placeholder="dd/mm/yyyy"></asp:TextBox>
                                            <span class="input-icon-addon">
                                                <i class="ti ti-calendar text-gray-7"></i>
                                            </span>
                                        </div>
                                    </div>
                                </div>

                                <!-- Role / Department -->
                                <div class="col-md-6">
                                    <div class="mb-3">
                                        <label class="form-label">Role</label>
                                        <asp:DropDownList ID="ddlRole" runat="server" CssClass="select">
                                            <asp:ListItem Value="">-- Select Role --</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="mb-3">
                                        <label class="form-label">Department</label>
                                        <asp:DropDownList ID="ddlDepartment" runat="server" CssClass="select">
                                            <asp:ListItem Value="">-- Select Department --</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>

                                <!-- Manager / Designation -->
                                <div class="col-md-6">
                                    <div class="mb-3">
                                        <label class="form-label">Manager</label>
                                        <asp:DropDownList ID="ddlManager" runat="server" CssClass="select" >
                                            <asp:ListItem Value="">-- Select Manager --</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="mb-3">
                                        <label class="form-label">Designation</label>
                                        <asp:DropDownList ID="ddlDesignation" runat="server" CssClass="select">
                                            <asp:ListItem Value="">-- Select Designation --</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>

                                <!-- Phone / Address -->
                                <div class="col-md-6">
                                    <div class="mb-3">
                                        <label class="form-label">Phone Number <span class="text-danger">*</span></label>
                                        <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="mb-3">
                                        <label class="form-label">Address <span class="text-danger">*</span></label>
                                        <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                </div>

                                <!-- Gender / Status -->
                                <div class="col-md-6">
                                    <div class="mb-3">
                                        <label class="form-label">Gender</label>
                                        <asp:DropDownList ID="ddlGender" runat="server" CssClass="select">
                                            <asp:ListItem Value="">Select</asp:ListItem>
                                            <asp:ListItem Value="Male">Male</asp:ListItem>
                                            <asp:ListItem Value="Female">Female</asp:ListItem>
                                            <asp:ListItem Value="Other">Other</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="mb-3">
                                        <label class="form-label">Status</label>
                                        <asp:DropDownList ID="ddlStatus" runat="server" CssClass="select">
                                            <asp:ListItem Value="">Select</asp:ListItem>
                                            <asp:ListItem Value="Active">Active</asp:ListItem>
                                            <asp:ListItem Value="Inactive">Inactive</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>

                                <!-- About -->
                                <div class="col-md-12">
                                    <div class="mb-3">
                                        <label class="form-label">About <span class="text-danger">*</span></label>
                                        <asp:TextBox ID="txtAbout" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control"></asp:TextBox>
                                    </div>
                                </div>

                            </div>
                        </div>
                        <div class="modal-footer">
                            <button type="button" class="btn btn-outline-light border me-2" data-bs-dismiss="modal">Cancel</button>
                           <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-primary" UseSubmitBehavior="false" OnClick="btnSave_Click" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</div>
<!-- /Add Employee -->

		<!-- Edit Employee -->
		<%--<div class="modal fade" id="edit_employee">
			<div class="modal-dialog modal-dialog-centered modal-lg">
				<div class="modal-content">
					<div class="modal-header">
						<div class="d-flex align-items-center">
							<h4 class="modal-title me-2">Edit Employee</h4><span>Employee  ID : EMP -0024</span>
						</div>
						<button type="button" class="btn-close custom-btn-close" data-bs-dismiss="modal" aria-label="Close">
							<i class="ti ti-x"></i>
						</button>
					</div>
					<div action="EmployeeGrid.aspx">
						<div class="contact-grids-tab">
							<ul class="nav nav-underline" id="myTab2" role="tablist">
								<li class="nav-item" role="presentation">
								  <button class="nav-link active" id="info-tab2" data-bs-toggle="tab" data-bs-target="#basic-info2" type="button" role="tab" aria-selected="true">Basic Information</button>
								</li>
								
							</ul>
						</div>
						<div class="tab-content" id="myTabContent2">
							<div class="tab-pane fade show active" id="basic-info2" role="tabpanel" aria-labelledby="info-tab2" tabindex="0">
									<div class="modal-body pb-0 ">	
										<div class="row">
											<div class="col-md-12">
												<div class="d-flex align-items-center flex-wrap row-gap-3 bg-light w-100 rounded p-3 mb-4">                                                
													<div class="d-flex align-items-center justify-content-center avatar avatar-xxl rounded-circle border border-dashed me-2 flex-shrink-0 text-dark frames">
														<img src="assets/img/users/user-13.jpg" alt="img" class="rounded-circle">
													</div>                                              
													<div class="profile-upload">
														<div class="mb-2">
															<h6 class="mb-1">Upload Profile Image</h6>
															<p class="fs-12">Image should be below 4 mb</p>
														</div>
														<div class="profile-uploader d-flex align-items-center">
															<div class="drag-upload-btn btn btn-sm btn-primary me-2">
																Upload
																<input type="file" class="form-control image-sign" multiple="">
															</div>
															<a href="javascript:void(0);" class="btn btn-light btn-sm">Cancel</a>
														</div>
														
													</div>
												</div>
											</div>
											<div class="col-md-6">
												<div class="mb-3">
													<label class="form-label">First Name <span class="text-danger"> *</span></label>
													<input type="text" class="form-control" value="Anthony">
												</div>									
											</div>
											<div class="col-md-6">
												<div class="mb-3">
													<label class="form-label">Last Name</label>
													<input type="text" class="form-control" value="Lewis">
												</div>									
											</div>
											<div class="col-md-6">
												<div class="mb-3">
													<label class="form-label">Employee ID <span class="text-danger"> *</span></label>
													<input type="text" class="form-control" value="Emp-001">
												</div>									
											</div>
											<div class="col-md-6">
												<div class="mb-3">
													<label class="form-label">Joining Date <span class="text-danger"> *</span></label>
													<div class="input-icon-end position-relative">
														<input type="text" class="form-control datetimepicker" placeholder="dd/mm/yyyy" value="17-10-2022">
														<span class="input-icon-addon">
															<i class="ti ti-calendar text-gray-7"></i>
														</span>
													</div>
												</div>
											</div>
											<div class="col-md-6">
												<div class="mb-3">
													<label class="form-label">Username <span class="text-danger"> *</span></label>
													<input type="text" class="form-control" value="Anthony">
												</div>									
											</div>
											<div class="col-md-6">
												<div class="mb-3">
													<label class="form-label">Email <span class="text-danger"> *</span></label>
													<input type="email" class="form-control" value="anthony@example.com	">
												</div>									
											</div>
											<div class="col-md-6">
												<div class="mb-3 ">
													<label class="form-label">Password <span class="text-danger"> *</span></label>
													<div class="pass-group">
														<input type="password" class="pass-input form-control">
														<span class="ti toggle-password ti-eye-off"></span>
													</div>
												</div>
											</div>
											<div class="col-md-6">
												<div class="mb-3 ">
													<label class="form-label">Confirm Password <span class="text-danger"> *</span></label>
													<div class="pass-group">
														<input type="password" class="pass-inputs form-control">
														<span class="ti toggle-passwords ti-eye-off"></span>
													</div>
												</div>
											</div>
											<div class="col-md-6">
												<div class="mb-3">
													<label class="form-label">Phone Number <span class="text-danger"> *</span></label>
													<input type="text" class="form-control" value="(123) 4567 890">
												</div>									
											</div>
											<div class="col-md-6">
												<div class="mb-3">
													<label class="form-label">Company<span class="text-danger"> *</span></label>
													<input type="text" class="form-control" value="Abac Company">
												</div>									
											</div>
											<div class="col-md-6">
												<div class="mb-3">
													<label class="form-label">Department</label>
													<select class="select">
														<option>Select</option>
														<option>All Department</option>
														<option selected>Finance</option>
														<option>Developer</option>
														<option>Executive</option>
													</select>
												</div>		
											</div>
											<div class="col-md-6">
												<div class="mb-3">
													<label class="form-label">Designation</label>
													<select class="select">
														<option>Select</option>
														<option selected>Finance</option>
														<option>Developer</option>
														<option>Executive</option>
													</select>
												</div>		
											</div>
											<div class="col-md-12">
												<div class="mb-3">
													<label class="form-label">About <span class="text-danger"> *</span></label>
													<textarea class="form-control" rows="3"></textarea>
												</div>
											</div>
										</div>
									</div>
									<div class="modal-footer">
										<button type="button" class="btn btn-outline-light border me-2" data-bs-dismiss="modal">Cancel</button>
										<button type="submit" class="btn btn-primary">Save </button>
									</div>
							</div>
							
						</div>
					</div>
				</div>
			</div>
		</div>--%>
		<!-- /Edit Employee -->

		<!-- Add Employee Success -->
		<%--<div class="modal fade" id="success_modal" role="dialog">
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
		</div>--%>
		<!-- /Add Client Success -->

    <!-- Delete Modal -->
   <%-- <div class="modal fade" id="delete_modal">
        <div class="modal-dialog modal-dialog-centered modal-sm">
            <div class="modal-content">
                <div class="modal-body text-center">
                    <asp:HiddenField ID="hfDeleteId" runat="server" ClientIDMode="Static" />
                    <span class="avatar avatar-xl bg-transparent-danger text-danger mb-3">
                        <i class="ti ti-trash-x fs-36"></i>
                    </span>
                    <h4 class="mb-1">Confirm Delete</h4>
                    <p class="mb-3">Are you sure you want to delete this employee? This can't be undone.</p>
                    <div class="d-flex justify-content-center">
                        <a href="javascript:void(0);" class="btn btn-light me-3" data-bs-dismiss="modal">Cancel</a>
                        <asp:LinkButton ID="btnDelete" runat="server" CssClass="btn btn-danger" OnClick="btnDelete_Click">Yes, Delete</asp:LinkButton>
                    </div>
                </div>
            </div>
        </div>
    </div>--%>
    <!-- /Delete Modal -->


    <script>
window.addEventListener('load', function () {
    $(document).on('click', '.delete-employee', function () {
        $('#hfDeleteId').val($(this).data('id'));
    });

    var fileInput = document.getElementById('<%= fuProfileImage.ClientID %>');
    var fileLabel = document.getElementById('lblSelectedFileName');
    var cancelBtn = document.getElementById('btnCancelUpload');

    if (fileInput && fileLabel) {
        fileInput.addEventListener('change', function () {
            if (this.files && this.files.length > 0) {
                fileLabel.textContent = this.files[0].name;
            } else {
                fileLabel.textContent = 'No file chosen';
            }
        });
    }

    if (cancelBtn && fileInput && fileLabel) {
        cancelBtn.addEventListener('click', function () {
            fileInput.value = '';
            fileLabel.textContent = 'No file chosen';
        });
    }
});
</script>
</asp:Content>
