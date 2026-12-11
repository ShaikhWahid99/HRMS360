<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/Manager.Master" AutoEventWireup="true" CodeBehind="ManagerProfile.aspx.cs" Inherits="HRMS.Controller.Manager.ManagerProfile" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    Manager Profile
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">


				<!-- Breadcrumb -->
				<div class="d-md-flex d-block align-items-center justify-content-between page-breadcrumb mb-3">
					<div class="my-auto mb-2">
						<h6 class="fw-medium d-inline-flex align-items-center mb-3 mb-sm-0"><a href="EmployeeDetails.aspx">
							Employee Details</a>
						</h6>
					</div>
					<div class="d-flex my-xl-auto right-content align-items-center flex-wrap ">
						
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
					<div class="col-xl-4 theiaStickySidebar">
						<div class="card card-bg-1">
							<div class="card-body p-0">
								<span class="avatar avatar-xl avatar-rounded border border-2 border-white m-auto d-flex mb-2">
                                    <asp:Image ID="imgProfile" runat="server" CssClass="w-auto h-auto" AlternateText="Profile" />
                                </span>
                                <div class="text-center px-3 pb-3 border-bottom">
    <div class="mb-3">
        <h5 class="d-flex align-items-center justify-content-center mb-1">
            <asp:Label ID="lblName" runat="server"></asp:Label>
            <i class="ti ti-discount-check-filled text-success ms-1"></i>
        </h5>
        <span class="badge badge-soft-dark fw-medium me-2">
            <i class="ti ti-point-filled me-1"></i><asp:Label ID="lblDesignation" runat="server"></asp:Label>
        </span>
    </div>
    <div>
        <div class="d-flex align-items-center justify-content-between mb-2">
            <span class="d-inline-flex align-items-center">
                <i class="ti ti-id me-2"></i>
                Employee ID
            </span>
            <p class="text-dark"><asp:Label ID="lblEmpId" runat="server"></asp:Label></p>
        </div>
        <div class="d-flex align-items-center justify-content-between mb-2">
            <span class="d-inline-flex align-items-center">
                <i class="ti ti-star me-2"></i>
                Department
            </span>
            <p class="text-dark"><asp:Label ID="lblDepartment" runat="server"></asp:Label></p>
        </div>
        <div class="d-flex align-items-center justify-content-between mb-2">
            <span class="d-inline-flex align-items-center">
                <i class="ti ti-calendar-check me-2"></i>
                Date Of Join
            </span>
            <p class="text-dark"><asp:Label ID="lblJoinDate" runat="server"></asp:Label></p>
        </div>
        <div class="d-flex align-items-center justify-content-between">
            <span class="d-inline-flex align-items-center">
                <i class="ti ti-user-check me-2"></i>
                Reporting Manager
            </span>
            <p class="text-gray-9 mb-0"><asp:Label ID="lblReportingManager" runat="server"></asp:Label></p>
        </div>
        <div class="row gx-2 mt-3">
            <div class="col-6">
                <div>
                    <a href="#" class="btn btn-dark w-100" data-bs-toggle="modal" data-bs-target="#edit_employee"><i class="ti ti-edit me-1"></i>Edit Info</a>
                </div>
            </div>
        </div>
    </div>
</div>
							<div class="p-3 border-bottom">
    <div class="d-flex align-items-center justify-content-between mb-2">
        <h6>Basic information</h6>
        <a href="javascript:void(0);" class="btn btn-icon btn-sm" data-bs-toggle="modal" data-bs-target="#edit_employee"><i class="ti ti-edit"></i></a>
    </div>
    <div class="d-flex align-items-center justify-content-between mb-2">
        <span class="d-inline-flex align-items-center">
            <i class="ti ti-phone me-2"></i>
            Phone
        </span>
        <p class="text-dark"><asp:Label ID="lblPhone" runat="server"></asp:Label></p>
    </div>
    <div class="d-flex align-items-center justify-content-between mb-2">
        <span class="d-inline-flex align-items-center">
            <i class="ti ti-mail-check me-2"></i>
            Email
        </span>
        <asp:Label ID="lblEmail" runat="server" CssClass="text-info"></asp:Label>
    </div>
    <div class="d-flex align-items-center justify-content-between mb-2">
        <span class="d-inline-flex align-items-center">
            <i class="ti ti-gender-male me-2"></i>
            Gender
        </span>
        <p class="text-dark text-end"><asp:Label ID="lblGender" runat="server"></asp:Label></p>
    </div>
    <div class="d-flex align-items-center justify-content-between mb-2">
        <span class="d-inline-flex align-items-center">
            <i class="ti ti-cake me-2"></i>
            Birthday
        </span>
        <p class="text-dark text-end"><asp:Label ID="lblBirthday" runat="server"></asp:Label></p>
    </div>
    <div class="d-flex align-items-center justify-content-between">
        <span class="d-inline-flex align-items-center">
            <i class="ti ti-map-pin-check me-2"></i>
            Address
        </span>
        <p class="text-dark text-end"><asp:Label ID="lblAddress" runat="server"></asp:Label></p>
    </div>
</div>
								
							</div>
						</div>
                        
                        
					</div>
					<div class="col-xl-8">
						<div>
							<div class="tab-content custom-accordion-items">
								<div class="tab-pane active show" id="bottom-justified-tab1" role="tabpanel">
									<div class="accordion accordions-items-seperate" id="accordionExample">
										<div class="accordion-item">
                                            <div class="accordion-header" id="headingOne">
												<div class="accordion-button">
													<div class="d-flex align-items-center flex-fill">
														<h5>About Employee</h5>

														<a href="#" class="btn btn-sm btn-icon ms-auto" data-bs-toggle="modal" data-bs-target="#edit_employee"><i class="ti ti-edit"></i></a>
														<a href="#" class="d-flex align-items-center collapsed collapse-arrow" data-bs-toggle="collapse" data-bs-target="#primaryBorderOne" aria-expanded="false" aria-controls="primaryBorderOne">
															<i class="ti ti-chevron-down fs-18"></i>
														</a>
													</div>
												</div>
                                            </div>
											<div id="primaryBorderOne" class="accordion-collapse collapse show border-top" aria-labelledby="headingOne" data-bs-parent="#accordionExample">
												<div class="accordion-body mt-2">
    <asp:Label ID="lblAbout" runat="server"></asp:Label>
</div>
                                            </div>
                                        </div>
										<div class="accordion-item">
                                            <div class="accordion-header" id="headingTwo">
                                                <div class="accordion-button">
                                                    <div class="d-flex align-items-center flex-fill">
                                                        <h5>Bank Information</h5>
                                                        <a href="#" class="btn btn-icon btn-sm ms-auto" data-bs-toggle="modal" data-bs-target="#add_bank"><i class="ti ti-plus"></i></a>
                                                        <a href="#" class="btn btn-icon btn-sm" data-bs-toggle="modal" data-bs-target="#edit_bank"><i class="ti ti-edit"></i></a>
														<a href="#" class="d-flex align-items-center collapsed collapse-arrow"  data-bs-toggle="collapse" data-bs-target="#primaryBorderTwo" aria-expanded="false" aria-controls="primaryBorderTwo">
															<i class="ti ti-chevron-down fs-18"></i>
														</a>
                                                    </div>
                                                </div>
                                            </div>
											<div id="primaryBorderTwo" class="accordion-collapse collapse border-top" aria-labelledby="headingTwo" data-bs-parent="#accordionExample">
                                                <div class="accordion-body">
                                                    <asp:Label ID="lblBankEmpty" runat="server" Text="No bank details added yet." Visible="false"></asp:Label>
                                                    <asp:Repeater ID="rptBank" runat="server">
                                                        <ItemTemplate>
                                                            <div class="row mb-3">
                                                                <div class="col-md-3">
                                                                    <span class="d-inline-flex align-items-center">Bank Name</span>
                                                                    <h6 class="d-flex align-items-center fw-medium mt-1"><%#: Eval("BankName") %></h6>
                                                                </div>
                                                                <div class="col-md-3">
                                                                    <span class="d-inline-flex align-items-center">Bank account no</span>
                                                                    <h6 class="d-flex align-items-center fw-medium mt-1"><%#: Eval("AccountNumber") %></h6>
                                                                </div>
                                                                <div class="col-md-3">
                                                                    <span class="d-inline-flex align-items-center">IFSC Code</span>
                                                                    <h6 class="d-flex align-items-center fw-medium mt-1"><%#: Eval("IFSCCode") %></h6>
                                                                </div>
                                                                <div class="col-md-3">
                                                                    <span class="d-inline-flex align-items-center">Branch</span>
                                                                    <h6 class="d-flex align-items-center fw-medium mt-1"><%#: Eval("BranchName") %></h6>
                                                                </div>
                                                            </div>
                                                        </ItemTemplate>
                                                    </asp:Repeater>
                                                </div>
											</div>
										</div>
										<div class="accordion-item">
                                            <div class="accordion-header" id="headingThree">
                                                <div class="accordion-button">
													<div class="d-flex align-items-center justify-content-between flex-fill">
														<h5>Family Information</h5>														
														<div class="d-flex">
                                                            <a href="#" class="btn btn-icon btn-sm" data-bs-toggle="modal" data-bs-target="#add_family"><i class="ti ti-plus"></i></a>

															<a href="#" class="btn btn-icon btn-sm" data-bs-toggle="modal" data-bs-target="#edit_family"><i class="ti ti-edit"></i></a>
															<a href="#" class="d-flex align-items-center collapsed collapse-arrow" data-bs-toggle="collapse" data-bs-target="#primaryBorderThree" aria-expanded="false" aria-controls="primaryBorderThree">
																<i class="ti ti-chevron-down fs-18"></i>
															</a>
														</div>
													</div>
												</div>                                       
                                            </div>
											<div id="primaryBorderThree" class="accordion-collapse collapse border-top" aria-labelledby="headingThree" data-bs-parent="#accordionExample">
                                                <div class="accordion-body">
                                                    <asp:Label ID="lblFamilyEmpty" runat="server" Text="No family members added yet." Visible="false"></asp:Label>
                                                    <asp:Repeater ID="rptFamily" runat="server">
                                                        <ItemTemplate>
                                                            <div class="row mb-3">
                                                                <div class="col-md-3">
                                                                    <span class="d-inline-flex align-items-center">Name</span>
                                                                    <h6 class="d-flex align-items-center fw-medium mt-1"><%#: Eval("Name") %></h6>
                                                                </div>
                                                                <div class="col-md-3">
                                                                    <span class="d-inline-flex align-items-center">Relationship</span>
                                                                    <h6 class="d-flex align-items-center fw-medium mt-1"><%#: Eval("Relation") %></h6>
                                                                </div>
                                                                <div class="col-md-3">
                                                                    <span class="d-inline-flex align-items-center">Date of birth</span>
                                                                    <h6 class="d-flex align-items-center fw-medium mt-1"><%# Convert.ToDateTime(Eval("DateOfBirth")).ToString("d MMM yyyy") %></h6>
                                                                </div>
                                                                <div class="col-md-3">
                                                                    <span class="d-inline-flex align-items-center">Phone</span>
                                                                    <h6 class="d-flex align-items-center fw-medium mt-1"><%#: Eval("phone") %></h6>
                                                                </div>
                                                            </div>
                                                        </ItemTemplate>
                                                    </asp:Repeater>
                                                </div>
											</div>
										</div>
										<div class="row">
											<div class="col-md-6">
												<div class="accordion-item">
													<div class="row">												
														<div class="accordion-header" id="headingFour">
															<div class="accordion-button">
																<div class="d-flex align-items-center justify-content-between flex-fill">
																	<h5>Education Details</h5>														
																	<div class="d-flex">
                                                                        <a href="#" class="btn btn-icon btn-sm" data-bs-toggle="modal" data-bs-target="#add_education"><i class="ti ti-plus"></i></a>

																		<a href="#" class="btn btn-icon btn-sm"  data-bs-toggle="modal" data-bs-target="#edit_education"><i class="ti ti-edit"></i></a>
																		<a href="#" class="d-flex align-items-center collapsed collapse-arrow" data-bs-toggle="collapse" data-bs-target="#primaryBorderFour" aria-expanded="false" aria-controls="primaryBorderFour">
																			<i class="ti ti-chevron-down fs-18"></i>
																		</a>
																	</div>
																</div>
															</div>                                       
														</div>
														<div id="primaryBorderFour" class="accordion-collapse collapse border-top" aria-labelledby="headingFour" data-bs-parent="#accordionExample">
                                                            <div class="accordion-body">
                                                                <asp:Label ID="lblEducationEmpty" runat="server" Text="No education added yet." Visible="false"></asp:Label>
                                                                <asp:Repeater ID="rptEducation" runat="server">
                                                                    <ItemTemplate>
                                                                        <div class="mb-3">
                                                                            <div class="d-flex align-items-center justify-content-between">
                                                                                <div>
                                                                                    <span class="d-inline-flex align-items-center fw-normal"><%#: Eval("UniversityName") %></span>
                                                                                    <h6 class="d-flex align-items-center mt-1"><%#: Eval("EducationType") %></h6>
                                                                                </div>
                                                                                <p class="text-dark">
                                                                                    <%# Eval("startdate") == null ? "-" : Convert.ToDateTime(Eval("startdate")).ToString("yyyy") %>
                        -
                        <%# Eval("enddate") == null ? "-" : Convert.ToDateTime(Eval("enddate")).ToString("yyyy") %>
                                                                                </p>
                                                                            </div>
                                                                        </div>
                                                                    </ItemTemplate>
                                                                </asp:Repeater>
                                                            </div>
														</div>
													</div>
												</div>
											</div>
											<div class="col-md-6">
												<div class="accordion-item">
													<div class="row">												
														<div class="accordion-header" id="headingFive">
															<div class="accordion-button collapsed">
																<div class="d-flex align-items-center justify-content-between flex-fill">
																	<h5>Experience</h5>														
																	<div class="d-flex">
                                                                        <a href="#" class="btn btn-icon btn-sm" data-bs-toggle="modal" data-bs-target="#add_experience"><i class="ti ti-plus"></i></a>

																		<a href="#" class="btn btn-icon btn-sm" data-bs-toggle="modal" data-bs-target="#edit_experience"><i class="ti ti-edit"></i></a>
																		<a href="#" class="d-flex align-items-center collapsed collapse-arrow" data-bs-toggle="collapse" data-bs-target="#primaryBorderFive" aria-expanded="false" aria-controls="primaryBorderFive">
																			<i class="ti ti-chevron-down fs-18"></i>
																		</a>
																	</div>
																</div>
															</div>                                       
														</div>
														<div id="primaryBorderFive" class="accordion-collapse collapse border-top" aria-labelledby="headingFive" data-bs-parent="#accordionExample">
                                                            <div class="accordion-body">
                                                                <asp:Label ID="lblExperienceEmpty" runat="server" Text="No experience added yet." Visible="false"></asp:Label>
                                                                <asp:Repeater ID="rptExperience" runat="server">
                                                                    <ItemTemplate>
                                                                        <div class="mb-3">
                                                                            <div class="d-flex align-items-center justify-content-between">
                                                                                <div>
                                                                                    <h6 class="d-inline-flex align-items-center fw-medium"><%#: Eval("CompanyName") %></h6>
                                                                                    <span class="d-flex align-items-center badge bg-secondary-transparent mt-1"><i class="ti ti-point-filled me-1"></i><%#: Eval("DesignationName") %></span>
                                                                                </div>
                                                                                <p class="text-dark">
                                                                                    <%# Convert.ToDateTime(Eval("FromDate")).ToString("MMM yyyy") %>
                        -
                        <%# Convert.ToDateTime(Eval("ToDate")).ToString("MMM yyyy") %>
                                                                                </p>
                                                                            </div>
                                                                        </div>
                                                                    </ItemTemplate>
                                                                </asp:Repeater>
                                                            </div>
														</div>
													</div>
												</div>
											</div>
										</div>			
														
									</div>
								</div>
							</div>
						</div>
					</div>
				</div>

			<div class="footer d-sm-flex align-items-center justify-content-between border-top bg-white p-3">
				<p class="mb-0">2014 - 2025 &copy; SmartHR.</p>
				<p>Designed &amp; Developed By <a href="#" class="text-primary">Dreams</a></p>
			</div>
	

		<!-- Edit Employee -->
<div class="modal fade" id="edit_employee">
    <div class="modal-dialog modal-dialog-centered modal-lg">
        <div class="modal-content">
            <div class="modal-header">
                <div class="d-flex align-items-center">
                    <h4 class="modal-title me-2">Edit Employee</h4>
                    <span><asp:Label ID="lblEmpIdModal" runat="server"></asp:Label></span>
                </div>
                <button type="button" class="btn-close custom-btn-close" data-bs-dismiss="modal" aria-label="Close">
                    <i class="ti ti-x"></i>
                </button>
            </div>
           
            <div class="modal-body pb-0">
                <div class="row">
                    <div class="col-md-6">
                        <div class="mb-3">
                            <label class="form-label">First Name <span class="text-danger"> *</span></label>
                            <asp:TextBox ID="txtFirstName" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-6">
                        <div class="mb-3">
                            <label class="form-label">Last Name</label>
                            <asp:TextBox ID="txtLastName" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-6">
                        <div class="mb-3">
                            <label class="form-label">Email <span class="text-danger"> *</span></label>
                            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-6">
                        <div class="mb-3">
                            <label class="form-label">Phone Number <span class="text-danger"> *</span></label>
                            <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-6">
                        <div class="mb-3">
                            <label class="form-label">Joining Date <span class="text-danger"> *</span></label>
                            <asp:TextBox ID="txtJoinDate" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-6">
                        <div class="mb-3">
                            <label class="form-label">Date of Birth <span class="text-danger"> *</span></label>
                            <asp:TextBox ID="txtBirthDate" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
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
                            <label class="form-label">Department</label>
                            <asp:DropDownList ID="ddlDepartment" runat="server" CssClass="select"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-6">
                        <div class="mb-3">
                            <label class="form-label">Designation</label>
                            <asp:DropDownList ID="ddlDesignation" runat="server" CssClass="select"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-12">
                        <div class="mb-3">
                            <label class="form-label">Address</label>
                            <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-12">
                        <div class="mb-3">
                            <label class="form-label">About</label>
                            <asp:TextBox ID="txtAbout" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                </div>
            </div>
            <div class="modal-footer">
                <button type="button" class="btn btn-outline-light border me-2" data-bs-dismiss="modal">Cancel</button>
                <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-primary" OnClick="btnSave_Click" />
            </div>
        </div>
    </div>
</div>
<!-- /Edit Employee -->

		<!-- Edit Personal -->
		<div class="modal fade" id="edit_personal">
			<div class="modal-dialog modal-dialog-centered modal-lg">
				<div class="modal-content">
					<div class="modal-header">
						<h4 class="modal-title">Edit Personal Info</h4>
						<button type="button" class="btn-close custom-btn-close" data-bs-dismiss="modal" aria-label="Close">
							<i class="ti ti-x"></i>
						</button>
					</div>
					<div >
						<div class="modal-body pb-0">
							<div class="row">
								<div class="col-md-6">
									<div class="mb-3">
										<label class="form-label">Passport No <span class="text-danger"> *</span></label>
										<input type="text" class="form-control">
									</div>									
								</div>
								<div class="col-md-6">
									<div class="mb-3">
										<label class="form-label">Passport Expiry Date <span class="text-danger"> *</span></label>
										<div class="input-icon-end position-relative">
											<input type="text" class="form-control datetimepicker" placeholder="dd/mm/yyyy">
											<span class="input-icon-addon">
												<i class="ti ti-calendar text-gray-7"></i>
											</span>
										</div>
									</div>
								</div>
								<div class="col-md-6">
									<div class="mb-3">
										<label class="form-label">Nationality <span class="text-danger"> *</span></label>
										<input type="text" class="form-control">
									</div>									
								</div>
								<div class="col-md-6">
									<div class="mb-3">
										<label class="form-label">Religion</label>
										<input type="text" class="form-control">
									</div>									
								</div>
								<div class="col-md-12">
									<div class="mb-3">
										<label class="form-label">Marital status <span class="text-danger"> *</span></label>
										<select class="select">
											<option>Select</option>
											<option>Yes</option>
											<option>Nos</option>
										</select>
									</div>									
								</div>
								<div class="col-md-6">
									<div class="mb-3">
										<label class="form-label">Employment spouse</label>
										<input type="text" class="form-control">
									</div>									
								</div>
								<div class="col-md-6">
									<div class="mb-3">
										<label class="form-label">No. of children</label>
										<input type="text" class="form-control">
									</div>									
								</div>
							</div>
						</div>
						<div class="modal-footer">
							<button type="button" class="btn btn-white border me-2" data-bs-dismiss="modal">Cancel</button>
							<button type="submit" class="btn btn-primary">Save</button>
						</div>
					</div>
				</div>
			</div>
		</div>
		<!-- /Edit Personal -->

		<!-- Edit Emergency Contact -->
		<div class="modal fade" id="edit_emergency">
			<div class="modal-dialog modal-dialog-centered modal-lg">
				<div class="modal-content">
					<div class="modal-header">
						<h4 class="modal-title">Emergency Contact Details</h4>
						<button type="button" class="btn-close custom-btn-close" data-bs-dismiss="modal" aria-label="Close">
							<i class="ti ti-x"></i>
						</button>
					</div>
					<div class="modal-body pb-0">
						<div class="border-bottom mb-3 ">
							<div class="row">
								<h5 class="mb-3">Secondary Contact Details</h5>
								<div class="col-md-6">
										<div class="mb-3">
											<label class="form-label">Name <span class="text-danger"> *</span></label>
											<input type="text" class="form-control">
										</div>									
									</div>
									<div class="col-md-6">
										<div class="mb-3">
											<label class="form-label">Relationship </label>
											<input type="text" class="form-control">
										</div>									
									</div>
									<div class="col-md-6">
										<div class="mb-3">
											<label class="form-label">Phone No 1 <span class="text-danger"> *</span></label>
											<input type="text" class="form-control">
										</div>									
									</div>
									<div class="col-md-6">
										<div class="mb-3">
											<label class="form-label">Phone No 2 </label>
											<input type="text" class="form-control">
										</div>									
									</div>
								</div>
							</div>
							<div class="row">
								<h5 class="mb-3">Secondary Contact Details</h5>
								<div class="col-md-6">
									<div class="mb-3">
										<label class="form-label">Name <span class="text-danger"> *</span></label>
										<input type="text" class="form-control">
									</div>									
								</div>
								<div class="col-md-6">
									<div class="mb-3">
										<label class="form-label">Relationship </label>
										<input type="text" class="form-control">
									</div>									
								</div>
								<div class="col-md-6">
									<div class="mb-3">
										<label class="form-label">Phone No 1 <span class="text-danger"> *</span></label>
										<input type="text" class="form-control">
									</div>									
								</div>
								<div class="col-md-6">
									<div class="mb-3">
										<label class="form-label">Phone No 2 </label>
										<input type="text" class="form-control">
									</div>									
								</div>
							</div>
						</div>
						<div class="modal-footer">
							<button type="button" class="btn btn-white border me-2" data-bs-dismiss="modal">Cancel</button>
							<button type="submit" class="btn btn-primary">Save</button>
						</div>
					</div>
				</div>
		</div>
		<!-- /Edit Emergency Contact -->

    <!-- Add Bank -->
    <div class="modal fade" id="add_bank">
        <div class="modal-dialog modal-dialog-centered modal-lg">
            <div class="modal-content">
                <div class="modal-header">
                    <h4 class="modal-title">Add Bank Details</h4>
                    <button type="button" class="btn-close custom-btn-close" data-bs-dismiss="modal" aria-label="Close">
                        <i class="ti ti-x"></i>
                    </button>
                </div>
                <div class="modal-body pb-0">
                    <div class="row">
                        <div class="col-md-12">
                            <div class="mb-3">
                                <label class="form-label">Bank Name <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txtBankName" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-md-12">
                            <div class="mb-3">
                                <label class="form-label">Bank account No <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txtAccountNo" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-md-12">
                            <div class="mb-3">
                                <label class="form-label">IFSC Code <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txtIfsc" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-md-12">
                            <div class="mb-3">
                                <label class="form-label">Branch <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txtBranch" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-white border me-2" data-bs-dismiss="modal">Cancel</button>
                    <asp:Button ID="btnSaveBank" runat="server" Text="Save" CssClass="btn btn-primary" OnClick="btnSaveBank_Click" />
                </div>
            </div>
        </div>
    </div>
    <!-- /Add Bank -->
		 
	<!-- Add Family -->
<div class="modal fade" id="add_family">
    <div class="modal-dialog modal-dialog-centered modal-lg">
        <div class="modal-content">
            <div class="modal-header">
                <h4 class="modal-title">Add Family Member</h4>
                <button type="button" class="btn-close custom-btn-close" data-bs-dismiss="modal" aria-label="Close">
                    <i class="ti ti-x"></i>
                </button>
            </div>
            <div class="modal-body pb-0">
                <div class="row">
                    <div class="col-md-12">
                        <div class="mb-3">
                            <label class="form-label">Name <span class="text-danger"> *</span></label>
                            <asp:TextBox ID="txtFamName" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-12">
                        <div class="mb-3">
                            <label class="form-label">Relationship <span class="text-danger"> *</span></label>
                            <asp:TextBox ID="txtFamRelation" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-12">
                        <div class="mb-3">
                            <label class="form-label">Phone <span class="text-danger"> *</span></label>
                            <asp:TextBox ID="txtFamPhone" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-12">
                        <div class="mb-3">
                            <label class="form-label">Date of Birth <span class="text-danger"> *</span></label>
                            <asp:TextBox ID="txtFamDob" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                </div>
            </div>
            <div class="modal-footer">
                <button type="button" class="btn btn-white border me-2" data-bs-dismiss="modal">Cancel</button>
                <asp:Button ID="btnSaveFamily" runat="server" Text="Save" CssClass="btn btn-primary" OnClick="btnSaveFamily_Click" />
            </div>
        </div>
    </div>
</div>
<!-- /Add Family -->


	<!-- Add Education -->
<div class="modal fade" id="add_education">
    <div class="modal-dialog modal-dialog-centered modal-lg">
        <div class="modal-content">
            <div class="modal-header">
                <h4 class="modal-title">Add Education</h4>
                <button type="button" class="btn-close custom-btn-close" data-bs-dismiss="modal" aria-label="Close">
                    <i class="ti ti-x"></i>
                </button>
            </div>
            <div class="modal-body pb-0">
                <div class="row">
                    <div class="col-md-6">
                        <div class="mb-3">
                            <label class="form-label">Institution Name <span class="text-danger"> *</span></label>
                            <asp:TextBox ID="txtInstitution" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-6">
                        <div class="mb-3">
                            <label class="form-label">Course <span class="text-danger"> *</span></label>
                            <asp:TextBox ID="txtCourse" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-6">
                        <div class="mb-3">
                            <label class="form-label">Start Date</label>
                            <asp:TextBox ID="txtEduStart" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-6">
                        <div class="mb-3">
                            <label class="form-label">End Date</label>
                            <asp:TextBox ID="txtEduEnd" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                </div>
            </div>
            <div class="modal-footer">
                <button type="button" class="btn btn-white border me-2" data-bs-dismiss="modal">Cancel</button>
                <asp:Button ID="btnSaveEducation" runat="server" Text="Save" CssClass="btn btn-primary" OnClick="btnSaveEducation_Click" />
            </div>
        </div>
    </div>
</div>
<!-- /Add Education -->

		<!-- Add Experience -->
<div class="modal fade" id="add_experience">
    <div class="modal-dialog modal-dialog-centered modal-lg">
        <div class="modal-content">
            <div class="modal-header">
                <h4 class="modal-title">Add Experience</h4>
                <button type="button" class="btn-close custom-btn-close" data-bs-dismiss="modal" aria-label="Close">
                    <i class="ti ti-x"></i>
                </button>
            </div>
            <div class="modal-body pb-0">
                <div class="row">
                    <div class="col-md-6">
                        <div class="mb-3">
                            <label class="form-label">Previous Company Name <span class="text-danger"> *</span></label>
                            <asp:TextBox ID="txtExpCompany" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-6">
                        <div class="mb-3">
                            <label class="form-label">Designation <span class="text-danger"> *</span></label>
                            <asp:TextBox ID="txtExpDesignation" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-6">
                        <div class="mb-3">
                            <label class="form-label">Start Date <span class="text-danger"> *</span></label>
                            <asp:TextBox ID="txtExpFrom" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-6">
                        <div class="mb-3">
                            <label class="form-label">End Date <span class="text-danger"> *</span></label>
                            <asp:TextBox ID="txtExpTo" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                </div>
            </div>
            <div class="modal-footer">
                <button type="button" class="btn btn-white border me-2" data-bs-dismiss="modal">Cancel</button>
                <asp:Button ID="btnSaveExperience" runat="server" Text="Save" CssClass="btn btn-primary" OnClick="btnSaveExperience_Click" />
            </div>
        </div>
    </div>
</div>
<!-- /Add Experience -->

<!-- Edit Bank -->
<div class="modal fade" id="edit_bank">
    <div class="modal-dialog modal-dialog-centered modal-lg">
        <div class="modal-content">
            <div class="modal-header">
                <h4 class="modal-title">Edit Bank Details</h4>
                <button type="button" class="btn-close custom-btn-close" data-bs-dismiss="modal" aria-label="Close">
                    <i class="ti ti-x"></i>
                </button>
            </div>
            <div class="modal-body pb-0">
                <div class="row">
                    <div class="col-md-12">
                        <div class="mb-3">
                            <label class="form-label">Bank Id</label>
                            <asp:TextBox ID="txtEditBankId" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-12">
                        <div class="mb-3">
                            <label class="form-label">Bank Name <span class="text-danger"> *</span></label>
                            <asp:TextBox ID="txtEditBankName" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-12">
                        <div class="mb-3">
                            <label class="form-label">Bank account No <span class="text-danger"> *</span></label>
                            <asp:TextBox ID="txtEditAccountNo" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-12">
                        <div class="mb-3">
                            <label class="form-label">IFSC Code <span class="text-danger"> *</span></label>
                            <asp:TextBox ID="txtEditIfsc" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-12">
                        <div class="mb-3">
                            <label class="form-label">Branch <span class="text-danger"> *</span></label>
                            <asp:TextBox ID="txtEditBranch" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                </div>
            </div>
            <div class="modal-footer">
                <button type="button" class="btn btn-white border me-2" data-bs-dismiss="modal">Cancel</button>
                <asp:Button ID="btnUpdateBank" runat="server" Text="Save" CssClass="btn btn-primary" OnClick="btnUpdateBank_Click" />
            </div>
        </div>
    </div>
</div>
<!-- /Edit Bank -->

<!-- Edit Family -->
<div class="modal fade" id="edit_family">
    <div class="modal-dialog modal-dialog-centered modal-lg">
        <div class="modal-content">
            <div class="modal-header">
                <h4 class="modal-title">Edit Family Member</h4>
                <button type="button" class="btn-close custom-btn-close" data-bs-dismiss="modal" aria-label="Close">
                    <i class="ti ti-x"></i>
                </button>
            </div>
            <div class="modal-body pb-0">
                <div class="row">
                    <div class="col-md-12">
                        <div class="mb-3">
                            <label class="form-label">Family Id</label>
                            <asp:TextBox ID="txtEditFamId" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-12">
                        <div class="mb-3">
                            <label class="form-label">Name <span class="text-danger"> *</span></label>
                            <asp:TextBox ID="txtEditFamName" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-12">
                        <div class="mb-3">
                            <label class="form-label">Relationship <span class="text-danger"> *</span></label>
                            <asp:TextBox ID="txtEditFamRelation" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-12">
                        <div class="mb-3">
                            <label class="form-label">Phone <span class="text-danger"> *</span></label>
                            <asp:TextBox ID="txtEditFamPhone" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-12">
                        <div class="mb-3">
                            <label class="form-label">Date of Birth <span class="text-danger"> *</span></label>
                            <asp:TextBox ID="txtEditFamDob" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                </div>
            </div>
            <div class="modal-footer">
                <button type="button" class="btn btn-white border me-2" data-bs-dismiss="modal">Cancel</button>
                <asp:Button ID="btnUpdateFamily" runat="server" Text="Save" CssClass="btn btn-primary" OnClick="btnUpdateFamily_Click" />
            </div>
        </div>
    </div>
</div>
<!-- /Edit Family -->

<!-- Edit Education -->
<div class="modal fade" id="edit_education">
    <div class="modal-dialog modal-dialog-centered modal-lg">
        <div class="modal-content">
            <div class="modal-header">
                <h4 class="modal-title">Edit Education</h4>
                <button type="button" class="btn-close custom-btn-close" data-bs-dismiss="modal" aria-label="Close">
                    <i class="ti ti-x"></i>
                </button>
            </div>
            <div class="modal-body pb-0">
                <div class="row">
                    <div class="col-md-12">
                        <div class="mb-3">
                            <label class="form-label">Education Id</label>
                            <asp:TextBox ID="txtEditEduId" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-6">
                        <div class="mb-3">
                            <label class="form-label">Institution Name <span class="text-danger"> *</span></label>
                            <asp:TextBox ID="txtEditInstitution" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-6">
                        <div class="mb-3">
                            <label class="form-label">Course <span class="text-danger"> *</span></label>
                            <asp:TextBox ID="txtEditCourse" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-6">
                        <div class="mb-3">
                            <label class="form-label">Start Date</label>
                            <asp:TextBox ID="txtEditEduStart" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-6">
                        <div class="mb-3">
                            <label class="form-label">End Date</label>
                            <asp:TextBox ID="txtEditEduEnd" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                </div>
            </div>
            <div class="modal-footer">
                <button type="button" class="btn btn-white border me-2" data-bs-dismiss="modal">Cancel</button>
                <asp:Button ID="btnUpdateEducation" runat="server" Text="Save" CssClass="btn btn-primary" OnClick="btnUpdateEducation_Click" />
            </div>
        </div>
    </div>
</div>
<!-- /Edit Education -->

<!-- Edit Experience -->
<div class="modal fade" id="edit_experience">
    <div class="modal-dialog modal-dialog-centered modal-lg">
        <div class="modal-content">
            <div class="modal-header">
                <h4 class="modal-title">Edit Experience</h4>
                <button type="button" class="btn-close custom-btn-close" data-bs-dismiss="modal" aria-label="Close">
                    <i class="ti ti-x"></i>
                </button>
            </div>
            <div class="modal-body pb-0">
                <div class="row">
                    <div class="col-md-12">
                        <div class="mb-3">
                            <label class="form-label">Experience Id</label>
                            <asp:TextBox ID="txtEditExpId" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-6">
                        <div class="mb-3">
                            <label class="form-label">Previous Company Name <span class="text-danger"> *</span></label>
                            <asp:TextBox ID="txtEditExpCompany" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-6">
                        <div class="mb-3">
                            <label class="form-label">Designation <span class="text-danger"> *</span></label>
                            <asp:TextBox ID="txtEditExpDesignation" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-6">
                        <div class="mb-3">
                            <label class="form-label">Start Date <span class="text-danger"> *</span></label>
                            <asp:TextBox ID="txtEditExpFrom" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-6">
                        <div class="mb-3">
                            <label class="form-label">End Date <span class="text-danger"> *</span></label>
                            <asp:TextBox ID="txtEditExpTo" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                </div>
            </div>
            <div class="modal-footer">
                <button type="button" class="btn btn-white border me-2" data-bs-dismiss="modal">Cancel</button>
                <asp:Button ID="btnUpdateExperience" runat="server" Text="Save" CssClass="btn btn-primary" OnClick="btnUpdateExperience_Click" />
            </div>
        </div>
    </div>
</div>
<!-- /Edit Experience -->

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
										<a href="Employee" class="btn btn-dark w-100">Back to List</a>
									</div>
									<div class="col-6">
										<a href="employee-details.html" class="btn btn-primary w-100">Detail Page</a>
									</div>
								</div>
							</div>
						</div>
					</div>
				</div>
			</div>
		</div>
		<!-- /Add Client Success -->


		<!-- Asset Information -->
		<div class="modal fade" id="asset_info">
			<div class="modal-dialog modal-dialog-centered modal-lg">
				<div class="modal-content">
					<div class="modal-header">
						<h4 class="modal-title">Asset Information</h4>
						<button type="button" class="btn-close custom-btn-close" data-bs-dismiss="modal" aria-label="Close">
							<i class="ti ti-x"></i>
						</button>
					</div>
					<div class="modal-body">
						<div class="bg-light p-3 rounded d-flex align-items-center mb-3">
							<span class="avatar avatar-lg flex-shrink-0 me-2">
								<img src="assets/img/laptop.jpg" alt="img" class="ig-fluid rounded-circle">
							</span>
							<div>
								<h6>Dell Laptop - #343556656</h6>
								<p class="fs-13"><span class="text-primary">AST - 001 </span><i class="ti ti-point-filled text-primary"></i> Assigned on 22 Nov, 2022 10:32AM</p>
							</div>
						</div>
						<div class="row">
							<div class="col-md-6">
								<div class="mb-3">
									<p class="fs-13 mb-0">Type</p>
									<p class="text-gray-9">Laptop</p>
								</div>
							</div>
							<div class="col-md-6">
								<div class="mb-3">
									<p class="fs-13 mb-0">Brand</p>
									<p class="text-gray-9">Dell</p>
								</div>
							</div>
							<div class="col-md-6">
								<div class="mb-3">
									<p class="fs-13 mb-0">Category</p>
									<p class="text-gray-9">Computer</p>
								</div>
							</div>
							<div class="col-md-6">
								<div class="mb-3">
									<p class="fs-13 mb-0">Serial No</p>
									<p class="text-gray-9">3647952145678</p>
								</div>
							</div>
							<div class="col-md-6">
								<div class="mb-3">
									<p class="fs-13 mb-0">Cost</p>
									<p class="text-gray-9">$800</p>
								</div>
							</div>
							<div class="col-md-6">
								<div class="mb-3">
									<p class="fs-13 mb-0">Vendor</p>
									<p class="text-gray-9">Compusoft Systems Ltd.,</p>
								</div>
							</div>
							<div class="col-md-6">
								<div class="mb-3">
									<p class="fs-13 mb-0">Warranty</p>
									<p class="text-gray-9">12 Jan 2022 - 12 Jan 2026</p>
								</div>
							</div>
							<div class="col-md-6">
								<div class="mb-3">
									<p class="fs-13 mb-0">Location</p>
									<p class="text-gray-9">46 Laurel Lane, TX 79701</p>
								</div>
							</div>
						</div>
						<div>
							<p class="fs-13 mb-2">Asset Images</p>
							<div class="d-flex align-items-center">
								<img src="assets/img/laptop-01.jpg" alt="img" class="img-fluid rounded me-2">
								<img src="assets/img/laptop-2.jpg" alt="img" class="img-fluid rounded me-2">
								<img src="assets/img/laptop-3.jpg" alt="img" class="img-fluid rounded">
							</div>
						</div> 
					</div>
				</div>
			</div>
		</div>
		<!-- /Asset Information -->

		<!-- Refuse -->
		<div class="modal fade" id="refuse_msg">
			<div class="modal-dialog modal-dialog-centered modal-md">
				<div class="modal-content">
					<div class="modal-header">
						<h4 class="modal-title">Raise Issue</h4>
						<button type="button" class="btn-close custom-btn-close" data-bs-dismiss="modal" aria-label="Close">
							<i class="ti ti-x"></i>
						</button>
					</div>
					<div >
						<div class="modal-body pb-0">
							<div class="row">
								<div class="col-md-12">
									<div class="mb-3">
										<label class="form-label">Description<span class="text-danger"> *</span></label>
										<textarea class="form-control" rows="4"></textarea>
									</div>									
								</div>
							</div>
						</div>
						<div class="modal-footer">
							<button type="button" class="btn btn-white border me-2" data-bs-dismiss="modal">Cancel</button>
							<button type="submit" class="btn btn-primary">Submit</button>
						</div>
					</div>
				</div>
			</div>
		</div>
		 <!-- /Refuse -->

		<!-- Delete Modal -->
		<div class="modal fade" id="delete_modal">
			<div class="modal-dialog modal-dialog-centered modal-sm">
				<div class="modal-content">
					<div class="modal-body text-center">
						<span class="avatar avatar-xl bg-transparent-danger text-danger mb-3">
							<i class="ti ti-trash-x fs-36"></i>
						</span>
						<h4 class="mb-1">Confirm Delete</h4>
						<p class="mb-3">You want to delete all the marked items, this cant be undone once you delete.</p>
						<div class="d-flex justify-content-center">
							<a href="javascript:void(0);" class="btn btn-light me-3" data-bs-dismiss="modal">Cancel</a>
							<a href="employee-details.html" class="btn btn-danger">Yes, Delete</a>
						</div>
					</div>
				</div>
			</div>
		</div>
		<!-- /Delete Modal -->
</asp:Content>