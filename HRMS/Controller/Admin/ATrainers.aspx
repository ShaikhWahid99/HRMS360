<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="ATrainers.aspx.cs" Inherits="HRMS.Controller.ATrainers" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <!-- Breadcrumb -->
    <div class="d-md-flex d-block align-items-center justify-content-between page-breadcrumb mb-3">
        <div class="my-auto mb-2">
            <h2 class="mb-1">Training Type</h2>
            <nav>
                <ol class="breadcrumb mb-0">
                    <li class="breadcrumb-item">
                        <a href="index.html"><i class="ti ti-smart-home"></i></a>
                    </li>
                    <li class="breadcrumb-item">Performance</li>
                    <li class="breadcrumb-item active">Training Type</li>
                </ol>
            </nav>
        </div>

        <div class="d-flex my-xl-auto right-content align-items-center flex-wrap">
            <div class="mb-2">
                <a href="#" data-bs-toggle="modal" data-bs-target="#add_training_type"
                    class="btn btn-primary d-flex align-items-center">
                    <i class="ti ti-circle-plus me-2"></i>Add Training type
                </a>
            </div>
            <div class="head-icons ms-2">
                <a href="javascript:void(0);" data-bs-toggle="tooltip"
                    data-bs-placement="top" data-bs-original-title="Collapse"
                    id="collapse-header">
                    <i class="ti ti-chevrons-up"></i>
                </a>
            </div>
        </div>
    </div>

    <!-- Training Type List -->
    <div class="card">

        <div class="card-header d-flex align-items-center justify-content-between flex-wrap row-gap-3">
            <h5>Training Type List</h5>

            <div class="d-flex my-xl-auto right-content align-items-center flex-wrap row-gap-3">
                <div class="dropdown">
                    <a href="javascript:void(0);" class="dropdown-toggle btn btn-white d-inline-flex align-items-center"
                        data-bs-toggle="dropdown">Sort By : Recently Added
                    </a>
                    <ul class="dropdown-menu dropdown-menu-end p-3">
                        <li><a href="javascript:void(0);" class="dropdown-item">Recently Added</a></li>
                        <li><a href="javascript:void(0);" class="dropdown-item">Ascending</a></li>
                        <li><a href="javascript:void(0);" class="dropdown-item">Descending</a></li>
                    </ul>
                </div>
            </div>
        </div>

        <div class="card-body p-0">
            <div class="custom-datatable-filter table-responsive">

                <table class="table datatable">
                    <thead class="thead-light">
                        <tr>
                            <th class="no-sort">
                                <div class="form-check form-check-md">
                                    <input class="form-check-input" type="checkbox" id="select-all" />
                                </div>
                            </th>
                            <th>Type</th>
                            <th>Description</th>
                            <th>Status</th>
                            <th></th>
                        </tr>
                    </thead>

                    <tbody>

                        <asp:Repeater ID="rptTrainingType" runat="server"
                            OnItemCommand="rptTrainingType_ItemCommand">

                            <ItemTemplate>
                                <tr>
                                    <td>
                                        <div class="form-check form-check-md">
                                            <input class="form-check-input" type="checkbox" />
                                        </div>
                                    </td>

                                    <td>
                                        <a href="#"><%#: Eval("TrainingTypeName") %></a>
                                    </td>

                                    <td>
                                        <%#: Eval("Description") %>
                                    </td>

                                    <td>
                                        <span class='<%# Convert.ToString(Eval("Status")) == "Active" ? "badge badge-success d-inline-flex align-items-center badge-xs" : "badge badge-danger d-inline-flex align-items-center badge-xs" %>'>
                                            <i class="ti ti-point-filled me-1"></i>
                                            <%#: Eval("Status") %>
                                        </span>
                                    </td>

                                    <td>
                                        <div class="action-icon d-inline-flex">

                                            <a href='<%# ".TrainingType.aspx?edit=" + Eval("TrainingTypeId") %>'
                                                class="me-2">
                                                <i class="ti ti-edit"></i>
                                            </a>

                                            <asp:LinkButton ID="btnDelete" runat="server"
                                                CommandName="DeleteTraining"
                                                CommandArgument='<%# Eval("TrainingTypeId") %>'
                                                OnClientClick="return confirm('Are you sure you want to delete this training type?');">
                                                <i class="ti ti-trash"></i>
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



    <!-- ADD TRAINING TYPE MODAL -->
    <div class="modal fade" id="add_training_type" tabindex="-1">
        <div class="modal-dialog modal-dialog-centered modal-md">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title">Add Training Type</h4>
                    <button type="button" class="btn-close custom-btn-close"
                        data-bs-dismiss="modal" aria-label="Close">
                        <i class="ti ti-x"></i>
                    </button>
                </div>

                <div class="modal-body pb-0">
                    <div class="row">

                        <div class="col-md-12">
                            <div class="mb-3">
                                <label class="form-label">Type</label>
                                <asp:TextBox ID="txtType" runat="server"
                                    CssClass="form-control" placeholder="Enter Training Type" />
                            </div>
                        </div>

                        <div class="col-md-12">
                            <div class="mb-3">
                                <label class="form-label">Description</label>
                                <asp:TextBox ID="txtDescription" runat="server"
                                    CssClass="form-control" TextMode="MultiLine" Rows="3" />
                            </div>
                        </div>

                        <div class="col-md-12">
                            <div class="mb-3">
                                <label class="form-label">Status</label>
                                <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select">
                                    <asp:ListItem Text="Active" Value="Active" Selected="True" />
                                    <asp:ListItem Text="Inactive" Value="Inactive" />
                                </asp:DropDownList>
                            </div>
                        </div>

                    </div>
                </div>

                <div class="modal-footer">
                    <button type="button" class="btn btn-light me-2" data-bs-dismiss="modal">Cancel</button>

                    <asp:Button ID="btnAdd" runat="server"
                        Text="Add Training Type"
                        CssClass="btn btn-primary"
                        OnClick="btnAdd_Click" />
                </div>

            </div>
        </div>
    </div>


    <!-- EDIT TRAINING TYPE MODAL -->
    <div class="modal fade" id="edit_training_type" tabindex="-1">
        <div class="modal-dialog modal-dialog-centered modal-md">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title">Edit Training Type</h4>
                    <button type="button" class="btn-close custom-btn-close"
                        data-bs-dismiss="modal" aria-label="Close">
                        <i class="ti ti-x"></i>
                    </button>
                </div>

                <div class="modal-body pb-0">
                    <div class="row">

                        <asp:HiddenField ID="hfTrainingTypeId" runat="server" />

                        <div class="col-md-12">
                            <div class="mb-3">
                                <label class="form-label">Type</label>
                                <asp:TextBox ID="txtEditType" runat="server" CssClass="form-control" />
                            </div>
                        </div>

                        <div class="col-md-12">
                            <div class="mb-3">
                                <label class="form-label">Description</label>
                                <asp:TextBox ID="txtEditDescription" runat="server"
                                    CssClass="form-control" TextMode="MultiLine" Rows="3" />
                            </div>
                        </div>

                        <div class="col-md-12">
                            <div class="mb-3">
                                <label class="form-label">Status</label>
                                <asp:DropDownList ID="ddlEditStatus" runat="server" CssClass="form-select">
                                    <asp:ListItem Text="Active" Value="Active" />
                                    <asp:ListItem Text="Inactive" Value="Inactive" />
                                </asp:DropDownList>
                            </div>
                        </div>

                    </div>
                </div>

                <div class="modal-footer">
                    <button type="button" class="btn btn-light me-2" data-bs-dismiss="modal">Cancel</button>

                    <asp:Button ID="btnUpdate" runat="server"
                        Text="Save Changes"
                        CssClass="btn btn-primary"
                        OnClick="btnUpdate_Click" />
                </div>

            </div>
        </div>
    </div>

</asp:Content>

