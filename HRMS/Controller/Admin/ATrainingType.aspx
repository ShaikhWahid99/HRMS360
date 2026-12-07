
<%@ Page Title="Training Type" Language="C#"
    MasterPageFile="~/Controller/Admin.Master"
    AutoEventWireup="true"
    CodeBehind="ATrainingType.aspx.cs"
    Inherits="HRMS.Controller.ATrainingType" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <style>
        .training-card {
            border: 1px solid #e5e7eb;
            border-radius: 8px;
        }

        .training-table th {
            background-color: #e9ecef;
            color: #212529;
        }

        .training-add-btn {
            background-color: #f36b21;
            color: white;
            border: none;
        }

        .training-add-btn:hover {
            background-color: #dc5d1d;
            color: white;
        }

        .active-badge {
            background-color: #12c76a;
            color: white;
        }

        .inactive-badge {
            background-color: #dc3545;
            color: white;
        }

        .action-icon {
            text-decoration: none;
            margin-right: 12px;
            font-size: 17px;
        }
    </style>

</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="container-fluid">

        <!-- PAGE HEADER -->

        <div class="d-md-flex d-block align-items-center justify-content-between page-breadcrumb mb-3">

            <div class="my-auto mb-2">

                <h2 class="mb-1">Training Type</h2>

                <nav>
                    <ol class="breadcrumb mb-0">

                        <li class="breadcrumb-item">
                            <a href="javascript:void(0);">
                                <i class="ti ti-smart-home"></i>
                            </a>
                        </li>

                        <li class="breadcrumb-item">
                            Performance
                        </li>

                        <li class="breadcrumb-item active">
                            Training Type
                        </li>

                    </ol>
                </nav>

            </div>


            <div class="d-flex align-items-center">

                <button type="button"
                    class="btn training-add-btn d-flex align-items-center"
                    data-bs-toggle="modal"
                    data-bs-target="#add_training_type">

                    <i class="ti ti-circle-plus me-2"></i>
                    Add Training Type

                </button>

            </div>

        </div>


        <!-- MESSAGE -->

        <asp:Label ID="lblMsg" runat="server"
            CssClass="text-success mb-3 d-block">
        </asp:Label>


        <!-- TRAINING TYPE LIST -->

        <div class="card training-card">

            <div class="card-header d-flex align-items-center justify-content-between">

                <h5 class="mb-0">Training Type List</h5>

                <div class="dropdown">

                    <asp:DropDownList ID="ddlSort"
                        runat="server"
                        CssClass="form-select"
                        AutoPostBack="true"
                        OnSelectedIndexChanged="ddlSort_SelectedIndexChanged">

                        <asp:ListItem Text="Sort By: Recently Added" Value="recentlyAdded" />
                        <asp:ListItem Text="Ascending" Value="ascending" />
                        <asp:ListItem Text="Descending" Value="descending" />

                    </asp:DropDownList>

                </div>

            </div>


            <div class="card-body">

                <!-- SEARCH -->

                <div class="row mb-3">

                    <div class="col-md-4 ms-auto">

                        <div class="input-group">

                            <asp:TextBox ID="txtSearch"
                                runat="server"
                                CssClass="form-control"
                                placeholder="Search Training Type">
                            </asp:TextBox>

                            <asp:Button ID="btnSearch"
                                runat="server"
                                Text="Search"
                                CssClass="btn btn-primary"
                                OnClick="btnSearch_Click" />

                        </div>

                    </div>

                </div>


                <!-- REPEATER TABLE -->

                <div class="table-responsive">

                    <asp:Repeater ID="rptTrainingType"
                        runat="server"
                        OnItemCommand="rptTrainingType_ItemCommand">

                        <HeaderTemplate>

                            <table class="table table-hover training-table align-middle">

                                <thead>
                                    <tr>
                                        <th>ID</th>
                                        <th>Type</th>
                                        <th>Description</th>
                                        <th>Status</th>
                                        <th>Action</th>
                                    </tr>
                                </thead>

                                <tbody>

                        </HeaderTemplate>


                        <ItemTemplate>

                            <tr>

                                <td>
                                    <%# Eval("TrainingTypeId") %>
                                </td>

                                <td>
                                    <%# Eval("TrainingTypeName") %>
                                </td>

                                <td>
                                    <%# Eval("Description") %>
                                </td>

                                <td>

                                    <asp:Label ID="lblStatus"
                                        runat="server"
                                        Text='<%# Eval("Status") %>'
                                        CssClass='<%# Eval("Status").ToString() == "Active" ? "badge active-badge" : Eval("Status").ToString() == "Inactive" ? "badge inactive-badge" : "badge bg-secondary" %>'>
                                    </asp:Label>

                                </td>

                                <td>

                                    <!-- EDIT -->

                                    <asp:LinkButton ID="btnEdit"
                                        runat="server"
                                        CommandName="EditTraining"
                                        CommandArgument='<%# Eval("TrainingTypeId") %>'
                                        CssClass="action-icon text-primary"
                                        CausesValidation="false">

                                        <i class="ti ti-edit"></i>

                                    </asp:LinkButton>


                                    <!-- DELETE -->

                                    <asp:LinkButton ID="btnDelete"
                                        runat="server"
                                        CommandName="DeleteTraining"
                                        CommandArgument='<%# Eval("TrainingTypeId") %>'
                                        CssClass="action-icon text-danger"
                                        CausesValidation="false"
                                        OnClientClick="return confirm('Are you sure you want to delete this record?');">

                                        <i class="ti ti-trash"></i>

                                    </asp:LinkButton>

                                </td>

                            </tr>

                        </ItemTemplate>


                        <FooterTemplate>

                                </tbody>

                            </table>

                        </FooterTemplate>

                    </asp:Repeater>

                </div>

            </div>

        </div>



        <!-- ADD TRAINING TYPE MODAL -->

        <div class="modal fade"
            id="add_training_type"
            tabindex="-1"
            aria-hidden="true">

            <div class="modal-dialog modal-dialog-centered">

                <div class="modal-content">

                    <div class="modal-header">

                        <h5 class="modal-title">
                            Add Training Type
                        </h5>

                        <button type="button"
                            class="btn-close"
                            data-bs-dismiss="modal">
                        </button>

                    </div>


                    <div class="modal-body">

                        <div class="mb-3">

                            <label class="form-label">
                                Training Type
                            </label>

                            <asp:TextBox ID="txtType"
                                runat="server"
                                CssClass="form-control"
                                MaxLength="100"
                                placeholder="Enter Training Type">
                            </asp:TextBox>

                        </div>


                        <div class="mb-3">

                            <label class="form-label">
                                Description
                            </label>

                            <asp:TextBox ID="txtDescription"
                                runat="server"
                                CssClass="form-control"
                                TextMode="MultiLine"
                                Rows="3"
                                placeholder="Enter Description">
                            </asp:TextBox>

                        </div>


                        <div class="mb-3">

                            <label class="form-label">
                                Status
                            </label>

                            <asp:DropDownList ID="ddlStatus"
                                runat="server"
                                CssClass="form-select">

                                <asp:ListItem Text="Active" Value="Active" />
                                <asp:ListItem Text="Inactive" Value="Inactive" />

                            </asp:DropDownList>

                        </div>

                    </div>


                    <div class="modal-footer">

                        <button type="button"
                            class="btn btn-secondary"
                            data-bs-dismiss="modal">
                            Cancel
                        </button>

                        <asp:Button ID="btnAdd"
                            runat="server"
                            Text="Save"
                            CssClass="btn btn-primary"
                            OnClick="btnAdd_Click" />

                    </div>

                </div>

            </div>

        </div>



        <!-- EDIT TRAINING TYPE MODAL -->

        <div class="modal fade"
            id="edit_training_type"
            tabindex="-1"
            aria-hidden="true">

            <div class="modal-dialog modal-dialog-centered">

                <div class="modal-content">

                    <div class="modal-header">

                        <h5 class="modal-title">
                            Edit Training Type
                        </h5>

                        <button type="button"
                            class="btn-close"
                            data-bs-dismiss="modal">
                        </button>

                    </div>


                    <div class="modal-body">

                        <asp:HiddenField ID="hfTrainingTypeId"
                            runat="server" />


                        <div class="mb-3">

                            <label class="form-label">
                                Training Type
                            </label>

                            <asp:TextBox ID="txtEditType"
                                runat="server"
                                CssClass="form-control"
                                MaxLength="100">
                            </asp:TextBox>

                        </div>


                        <div class="mb-3">

                            <label class="form-label">
                                Description
                            </label>

                            <asp:TextBox ID="txtEditDescription"
                                runat="server"
                                CssClass="form-control"
                                TextMode="MultiLine"
                                Rows="3">
                            </asp:TextBox>

                        </div>


                        <div class="mb-3">

                            <label class="form-label">
                                Status
                            </label>

                            <asp:DropDownList ID="ddlEditStatus"
                                runat="server"
                                CssClass="form-select">

                                <asp:ListItem Text="Active" Value="Active" />
                                <asp:ListItem Text="Inactive" Value="Inactive" />

                            </asp:DropDownList>

                        </div>

                    </div>


                    <div class="modal-footer">

                        <button type="button"
                            class="btn btn-secondary"
                            data-bs-dismiss="modal">
                            Cancel
                        </button>

                        <asp:Button ID="btnUpdate"
                            runat="server"
                            Text="Update"
                            CssClass="btn btn-primary"
                            OnClick="btnUpdate_Click" />

                    </div>

                </div>

            </div>

        </div>

    </div>

</asp:Content>
