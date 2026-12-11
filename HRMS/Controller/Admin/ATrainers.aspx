<%@ Page Title="Trainers" Language="C#"
    MasterPageFile="~/Controller/Admin.Master"
    AutoEventWireup="true"
    CodeBehind="ATrainers.aspx.cs"
    Inherits="HRMS.Controller.Admin.ATrainers" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <style>
        .trainer-card {
            border: 1px solid #e5e7eb;
            border-radius: 8px;
        }

        .trainer-table th {
            background-color: #e5e7eb;
            color: #212529;
        }

        .trainer-add-btn {
            background-color: #f36b21;
            color: white;
            border: none;
        }

        .trainer-add-btn:hover {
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
    color: #202c2c;
    margin-right: 12px;
    font-size: 18px;
    text-decoration: none;
    display: inline-block;
    border: none;
    background: transparent;
    cursor: pointer;
}

.action-icon:hover {
    color: #f36b21;
}

        .trainer-photo {
            width: 35px;
            height: 35px;
            object-fit: cover;
            border-radius: 50%;
            margin-right: 8px;
        }
    </style>

</asp:Content>

<asp:Content ID="Content2"
    ContentPlaceHolderID="ContentPlaceHolder1"
    runat="server">

    <div class="container-fluid">

        <!-- PAGE HEADER -->

        <div class="d-flex align-items-center justify-content-between page-breadcrumb mb-3">

            <div>
                <h2 class="mb-1">Trainers</h2>

                <nav>
                    <ol class="breadcrumb mb-0">
                        <li class="breadcrumb-item">Performance</li>
                        <li class="breadcrumb-item active">Trainers List</li>
                    </ol>
                </nav>
            </div>

            <button type="button"
                class="btn trainer-add-btn"
                data-bs-toggle="modal"
                data-bs-target="#add_trainer">

                <i class="ti ti-circle-plus me-2"></i>
                Add Trainer

            </button>

        </div>

        <asp:Label ID="lblMsg"
            runat="server"
            CssClass="text-success d-block mb-3">
        </asp:Label>

        <!-- TRAINER LIST -->

        <div class="card trainer-card">

            <div class="card-header d-flex justify-content-between align-items-center">

                <h5 class="mb-0">Trainer List</h5>

                <asp:DropDownList ID="ddlSort"
                    runat="server"
                    CssClass="form-select"
                    Style="width:220px"
                    AutoPostBack="true"
                    OnSelectedIndexChanged="ddlSort_SelectedIndexChanged">

                    <asp:ListItem Text="Sort By: Recently Added" Value="recentlyAdded" />
                    <asp:ListItem Text="Ascending" Value="ascending" />
                    <asp:ListItem Text="Descending" Value="descending" />

                </asp:DropDownList>

            </div>

            <div class="card-body">

                <!-- SEARCH -->

                <div class="row mb-3">

                    <div class="col-md-4 ms-auto">

                        <div class="input-group">

                            <asp:TextBox ID="txtSearch"
                                runat="server"
                                CssClass="form-control"
                                placeholder="Search">
                            </asp:TextBox>

                            <asp:Button ID="btnSearch"
                                runat="server"
                                Text="Search"
                                CssClass="btn btn-primary"
                                OnClick="btnSearch_Click" />

                        </div>

                    </div>

                </div>

                <!-- TABLE -->

                <div class="table-responsive">

                    <asp:Repeater ID="rptTrainers"
                        runat="server"
                        OnItemCommand="rptTrainers_ItemCommand">

                        <HeaderTemplate>

                            <table class="table table-hover trainer-table align-middle">

                                <thead>
                                    <tr>
                                        <th>TrainerId</th>
                                        <th>Name</th>
                                        <th>Phone</th>
                                        <th>Email</th>
                                        <th>Description</th>
                                        <th>Status</th>
                                        <th>Actions</th>
                                    </tr>
                                </thead>

                                <tbody>

                        </HeaderTemplate>

                        <ItemTemplate>

                            <tr>

                                <td>
                                    <%# Eval("TrainerId") %>
                                </td>

                                <td>

                                    <img class="trainer-photo"
                                        src='<%# ResolveUrl("~/Uploads/Trainers/" + Eval("ProfilePicture")) %>'
                                        alt="Trainer" />

                                    <%# Eval("FirstName") %>
                                    <%# Eval("LastName") %>

                                </td>

                                <td>
                                    <%# Eval("Phone") %>
                                </td>

                                <td>
                                    <%# Eval("Email") %>
                                </td>

                                <td>
                                    <%# Eval("Description") %>
                                </td>

                                <td>

                                    <span class='<%# Convert.ToString(Eval("Status")) == "Active" ? "badge active-badge" : "badge inactive-badge" %>'>

                                        <%# Eval("Status") %>

                                    </span>

                                </td>

                                <td>

                                    <!-- EDIT PAGE -->

                                    <asp:HyperLink ID="lnkEdit"
                                        runat="server"
                                        NavigateUrl='<%# "EditeTrainer.aspx?id=" + Eval("TrainerId") %>'
                                        CssClass="action-icon">

                                        <i class="ti ti-edit"></i>

                                    </asp:HyperLink>

                                    <!-- DELETE -->

                                    <asp:LinkButton ID="btnDelete"
                                        runat="server"
                                        CommandName="DeleteTrainer"
                                        CommandArgument='<%# Eval("TrainerId") %>'
                                        CssClass="action-icon"
                                        CausesValidation="false"
                                        OnClientClick="return confirm('Are you sure you want to delete this trainer?');">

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

        <!-- ADD TRAINER MODAL -->

        <div class="modal fade"
            id="add_trainer"
            tabindex="-1"
            aria-hidden="true">

            <div class="modal-dialog modal-lg modal-dialog-centered">

                <div class="modal-content">

                    <div class="modal-header">

                        <h5 class="modal-title">Add Trainer</h5>

                        <button type="button"
                            class="btn-close"
                            data-bs-dismiss="modal">
                        </button>

                    </div>

                    <div class="modal-body">

                        <div class="row">

                            <div class="col-md-6 mb-3">
                                <label class="form-label">First Name</label>

                                <asp:TextBox ID="txtFirstName"
                                    runat="server"
                                    CssClass="form-control">
                                </asp:TextBox>
                            </div>

                            <div class="col-md-6 mb-3">
                                <label class="form-label">Last Name</label>

                                <asp:TextBox ID="txtLastName"
                                    runat="server"
                                    CssClass="form-control">
                                </asp:TextBox>
                            </div>

                            <div class="col-md-6 mb-3">
                                <label class="form-label">Phone no</label>

                                <asp:TextBox ID="txtPhone"
                                    runat="server"
                                    CssClass="form-control">
                                </asp:TextBox>
                            </div>

                            <div class="col-md-6 mb-3">
                                <label class="form-label">Upload Image</label>

                                <asp:FileUpload ID="fuTrainerImage"
                                    runat="server"
                                    CssClass="form-control" />
                            </div>

                            <div class="col-md-6 mb-3">
                                <label class="form-label">Role</label>

                                <asp:DropDownList ID="ddlRole"
                                    runat="server"
                                    CssClass="form-select">

                                    <asp:ListItem Text="Employee" Value="Employee" />
                                    <asp:ListItem Text="Trainer" Value="Trainer" />
                                    <asp:ListItem Text="Admin" Value="Admin" />

                                </asp:DropDownList>
                            </div>

                            <div class="col-md-6 mb-3">
                                <label class="form-label">Email</label>

                                <asp:TextBox ID="txtEmail"
                                    runat="server"
                                    CssClass="form-control">
                                </asp:TextBox>
                            </div>

                            <div class="col-md-12 mb-3">
                                <label class="form-label">Description</label>

                                <asp:TextBox ID="txtDescription"
                                    runat="server"
                                    CssClass="form-control"
                                    TextMode="MultiLine"
                                    Rows="3">
                                </asp:TextBox>
                            </div>

                            <div class="col-md-12 mb-3">
                                <label class="form-label">Status</label>

                                <asp:DropDownList ID="ddlStatus"
                                    runat="server"
                                    CssClass="form-select">

                                    <asp:ListItem Text="Active" Value="Active" />
                                    <asp:ListItem Text="Inactive" Value="Inactive" />

                                </asp:DropDownList>
                            </div>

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
                            Text="Save Trainer"
                            CssClass="btn trainer-add-btn"
                            OnClick="btnAdd_Click" />

                    </div>

                </div>

            </div>

        </div>

    </div>

</asp:Content>