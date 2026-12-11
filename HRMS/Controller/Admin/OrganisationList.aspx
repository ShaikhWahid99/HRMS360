<%@ Page Title="Organizations List" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="OrganisationList.aspx.cs" Inherits="HRMS.Controller.Admin.OrganisationList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    Org List
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:Label ID="lblMessage" runat="server" Visible="false"></asp:Label>

    <asp:Panel ID="pnlList" runat="server">
        <div class="d-md-flex d-block align-items-center justify-content-between page-breadcrumb mb-3">
            <div class="my-auto mb-2">
                <h2 class="mb-1">Organizations List</h2>
                <nav>
                    <ol class="breadcrumb mb-0">
                        <li class="breadcrumb-item">
                            <a href="AdminDash.aspx"><i class="ti ti-smart-home"></i></a>
                        </li>
                        <li class="breadcrumb-item">Organizations</li>
                        <li class="breadcrumb-item active" aria-current="page">Organizations List</li>
                    </ol>
                </nav>
            </div>
            <div class="d-flex my-xl-auto right-content align-items-center flex-wrap">
                <div class="mb-2">
                    <asp:LinkButton ID="btnShowAdd" runat="server" CssClass="btn btn-primary d-flex align-items-center" OnClick="btnShowAdd_Click">
                        <i class="ti ti-circle-plus me-2"></i>Add Organizations
                    </asp:LinkButton>
                </div>
            </div>
        </div>

        <div class="card">
            <div class="card-header d-flex align-items-center justify-content-between flex-wrap row-gap-3">
                <h5 class="mb-0">Organizations List</h5>
            </div>
            <div class="card-body">
                <div class="table-responsive">
                    <table class="table datatable" data-order="[]">
                        <thead>
                            <tr>
                                <th>OrganizationName</th>
                                <th>OrganizationAddress</th>
                                <th>OrganizationPhone</th>
                                <th>OrganizationEmail</th>
                                <th>OrganizationLogo</th>
                                <th>Actions</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptOrganizations" runat="server" OnItemCommand="rptOrganizations_ItemCommand">
                                <ItemTemplate>
                                    <tr>
                                        <td><%# string.IsNullOrEmpty(Eval("OrganizationName") as string) ? "-" : Eval("OrganizationName") %></td>
                                        <td><%# string.IsNullOrEmpty(Eval("OrganizationAddress") as string) ? "-" : Eval("OrganizationAddress") %></td>
                                        <td><%# string.IsNullOrEmpty(Eval("OrganizationPhone") as string) ? "-" : Eval("OrganizationPhone") %></td>
                                        <td><%# string.IsNullOrEmpty(Eval("OrganizationEmail") as string) ? "-" : Eval("OrganizationEmail") %></td>
                                        <td>
                                            <%# string.IsNullOrEmpty(Eval("OrganizationLogo") as string)
                                                ? "<span>No Logo</span>"
                                                : "<img src='" + ResolveUrl(Eval("OrganizationLogo").ToString()) + "' alt='Logo' style='width:80px;height:auto;' />" %>
                                        </td>
                                        <td>
                                            <asp:LinkButton ID="btnDelete" runat="server" CommandName="DeleteOrg" CommandArgument='<%# Eval("OrganizationId") %>'
                                                CssClass="me-2 text-danger" OnClientClick="return confirm('Are you sure you want to delete this organization?');" ToolTip="Delete">
                                                <i class="ti ti-trash"></i>
                                            </asp:LinkButton>
                                            <asp:LinkButton ID="btnEdit" runat="server" CommandName="EditOrg" CommandArgument='<%# Eval("OrganizationId") %>'
                                                CssClass="text-primary" ToolTip="Edit">
                                                <i class="ti ti-edit"></i>
                                            </asp:LinkButton>
                                        </td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                </div>
            </div>
        </div>
    </asp:Panel>

    <asp:Panel ID="pnlAdd" runat="server" Visible="false">
        <div class="card">
            <div class="card-header">
                <h3 class="card-title mb-0">Add Organization</h3>
            </div>
            <div class="card-body">
                <div class="row">
                    <div class="col-md-6">
                        <div class="form-group mb-3">
                            <label class="form-label">Organization Name</label>
                            <div class="input-group">
                                <asp:TextBox ID="txtAddName" runat="server" CssClass="form-control"></asp:TextBox>
                                <span class="input-group-text"><i class="ti ti-user"></i></span>
                            </div>
                        </div>
                        <div class="form-group mb-3">
                            <label class="form-label">Organization Contact</label>
                            <div class="input-group">
                                <asp:TextBox ID="txtAddPhone" runat="server" CssClass="form-control"></asp:TextBox>
                                <span class="input-group-text"><i class="ti ti-phone"></i></span>
                            </div>
                        </div>
                        <div class="form-group mb-3">
                            <label class="form-label">Organization Address</label>
                            <div class="input-group">
                                <asp:TextBox ID="txtAddAddress" runat="server" TextMode="MultiLine" Rows="2" CssClass="form-control"></asp:TextBox>
                                <span class="input-group-text"><i class="ti ti-map-pin"></i></span>
                            </div>
                        </div>
                    </div>
                    <div class="col-md-6">
                        <div class="form-group mb-3">
                            <label class="form-label">Organization Email</label>
                            <div class="input-group">
                                <asp:TextBox ID="txtAddEmail" runat="server" CssClass="form-control"></asp:TextBox>
                                <span class="input-group-text"><i class="ti ti-mail"></i></span>
                            </div>
                        </div>
                        <div class="form-group mb-3">
                            <label class="form-label">Organization Logo (PNG/JPG only)</label>
                            <div class="input-group">
                                <asp:FileUpload ID="fuAddLogo" runat="server" CssClass="form-control" accept=".png,.jpg,.jpeg" />
                            </div>
                        </div>
                        <div class="form-group mb-3">
                            <label class="form-label">Organization Description</label>
                            <div class="input-group">
                                <asp:TextBox ID="txtAddDescription" runat="server" TextMode="MultiLine" Rows="2" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="form-group mt-3">
                    <asp:Button ID="btnAddSave" runat="server" Text="Add" CssClass="btn btn-primary me-2" OnClick="btnAddSave_Click" />
                    <asp:Button ID="btnAddCancel" runat="server" Text="Back to List" CssClass="btn btn-secondary" OnClick="btnCancelToList_Click" />
                </div>
            </div>
        </div>
    </asp:Panel>

    <asp:Panel ID="pnlEdit" runat="server" Visible="false">
        <div class="card">
            <div class="card-header">
                <h3 class="card-title mb-0">Edit Organisation</h3>
            </div>
            <div class="card-body">
                <asp:HiddenField ID="hfEditId" runat="server" />
                <asp:HiddenField ID="hfCurrentLogo" runat="server" />
                <div class="row">
                    <div class="col-md-6">
                        <div class="form-group mb-3">
                            <label class="form-label">Organisation Name</label>
                            <div class="input-group">
                                <asp:TextBox ID="txtEditName" runat="server" CssClass="form-control"></asp:TextBox>
                                <span class="input-group-text"><i class="ti ti-user"></i></span>
                            </div>
                        </div>
                        <div class="form-group mb-3">
                            <label class="form-label">Organisation Contact</label>
                            <div class="input-group">
                                <asp:TextBox ID="txtEditPhone" runat="server" CssClass="form-control"></asp:TextBox>
                                <span class="input-group-text"><i class="ti ti-phone"></i></span>
                            </div>
                        </div>
                        <div class="form-group mb-3">
                            <label class="form-label">Organisation Address</label>
                            <div class="input-group">
                                <asp:TextBox ID="txtEditAddress" runat="server" TextMode="MultiLine" Rows="2" CssClass="form-control"></asp:TextBox>
                                <span class="input-group-text"><i class="ti ti-map-pin"></i></span>
                            </div>
                        </div>
                    </div>
                    <div class="col-md-6">
                        <div class="form-group mb-3">
                            <label class="form-label">Organisation Email</label>
                            <div class="input-group">
                                <asp:TextBox ID="txtEditEmail" runat="server" CssClass="form-control"></asp:TextBox>
                                <span class="input-group-text"><i class="ti ti-mail"></i></span>
                            </div>
                        </div>
                        <div class="form-group mb-3">
                            <label class="form-label">Organisation Logo (PNG/JPG only)</label>
                            <div class="input-group">
                                <asp:FileUpload ID="fuEditLogo" runat="server" CssClass="form-control" accept=".png,.jpg,.jpeg" />
                            </div>
                            <div class="mt-2">
                                <asp:Image ID="imgEditLogo" runat="server" Width="100" Height="100" Visible="false" />
                            </div>
                        </div>
                        <div class="form-group mb-3">
                            <label class="form-label">Organisation Description</label>
                            <div class="input-group">
                                <asp:TextBox ID="txtEditDescription" runat="server" TextMode="MultiLine" Rows="2" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="form-group mt-3">
                    <asp:Button ID="btnEditSave" runat="server" Text="Update" CssClass="btn btn-primary me-2" OnClick="btnEditSave_Click" />
                    <asp:Button ID="btnEditCancel" runat="server" Text="Back to List" CssClass="btn btn-secondary" OnClick="btnCancelToList_Click" />
                </div>
            </div>
        </div>
    </asp:Panel>
</asp:Content>