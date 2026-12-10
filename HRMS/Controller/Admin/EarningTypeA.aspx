<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="EarningTypeA.aspx.cs" Inherits="HRMS.Controller.Admin.EarningTypeA" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <style>
        .payroll-btns { display: flex; gap: 15px; }
        .payroll-btns .dropdown { flex: 1; position: relative; }
        .payroll-btns .dropdown-menu { position: absolute !important; top: 100%; z-index: 1050; }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

     <div class="d-flex flex-wrap gy-2 justify-content-between my-4">
        <div class="payroll-btns">
            <div class="dropdown">
                <a href="#" class="dropdown-toggle btn btn-white d-inline-flex align-items-center active border" data-bs-toggle="dropdown">Earning</a>
                <ul class="dropdown-menu dropdown-menu-start p-3">
                    <li><a runat="server" href="~/EarningType.aspx" class="dropdown-item rounded-1">Earning type</a></li>
                    <li><a runat="server" href="~/Earning.aspx" class="dropdown-item rounded-1">Earning</a></li>
                </ul>
            </div>

            <div class="dropdown">
                <a href="#" class="dropdown-toggle btn btn-white d-inline-flex align-items-center" data-bs-toggle="dropdown">Deduction</a>
                <ul class="dropdown-menu dropdown-menu-start p-3">
                    <li><a runat="server" href="~/DeductionType.aspx" class="dropdown-item rounded-1">Deduction type</a></li>
                    <li><a runat="server" href="~/Deduction.aspx" class="dropdown-item rounded-1">Deduction</a></li>
                </ul>
            </div>
        </div>

        <div class="mb-2">
            <button type="button" class="btn btn-primary d-flex align-items-center" data-bs-toggle="modal" data-bs-target="#earning_type">
                <i class="ti ti-circle-plus me-2"></i>Add Earning Type
            </button>
        </div>
    </div>

    <asp:Label ID="lblMessage" runat="server" EnableViewState="false" />

    <!-- Add modal -->
    <div class="modal" id="earning_type">
        <div class="modal-dialog modal-dialog-centered modal-md">
            <asp:Panel ID="pnlAdd" runat="server" CssClass="modal-content" DefaultButton="btnAdd">
                <div class="modal-header">
                    <h4 class="modal-title">Add Earning Type</h4>
                    <button type="button" class="btn-close custom-btn-close" data-bs-dismiss="modal" aria-label="Close">
                        <i class="ti ti-x"></i>
                    </button>
                </div>
                <div class="modal-body">
                    Earning Name
                    <asp:TextBox ID="txtEarningName" runat="server" CssClass="form-control" placeholder="Enter Earning Type Name" MaxLength="100" />
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-white border me-2" data-bs-dismiss="modal">Cancel</button>
                    <asp:Button ID="btnAdd" runat="server" Text="Add Earning Type" CssClass="btn btn-primary" OnClick="btnAdd_Click" />
                </div>
            </asp:Panel>
        </div>
    </div>

    <!-- Table -->
    <div class="card-body p-0">
        <div class="table-responsive">
            <asp:GridView ID="gvEarningType" runat="server" CssClass="table" GridLines="None"
                AutoGenerateColumns="false" DataKeyNames="EarntypeId"
                OnRowCommand="gvEarningType_RowCommand" EmptyDataText="No earning types found.">
                <HeaderStyle CssClass="thead-light" />
                <Columns>
                    <asp:BoundField DataField="EarntypeId" HeaderText="Id" />
                    <asp:BoundField DataField="EarningName" HeaderText="Earning Type Name" />
                    <asp:TemplateField HeaderText="Action">
                        <ItemTemplate>
                            <asp:LinkButton runat="server" CommandName="EditType" CommandArgument='<%# Eval("EarntypeId") %>' CssClass="btn btn-sm btn-primary me-2">Edit</asp:LinkButton>
                            <asp:LinkButton runat="server" CommandName="DeleteType" CommandArgument='<%# Eval("EarntypeId") %>' CssClass="btn btn-sm btn-danger" OnClientClick="return confirm('Delete this earning type?');">Delete</asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>

    <!-- Edit modal -->
    <div class="modal" id="editearningtype">
        <div class="modal-dialog modal-dialog-centered modal-md">
            <asp:Panel ID="pnlEdit" runat="server" CssClass="modal-content" DefaultButton="btnUpdate">
                <div class="modal-header">
                    <h4 class="modal-title">Edit Earning Type</h4>
                    <button type="button" class="btn-close custom-btn-close" data-bs-dismiss="modal" aria-label="Close">
                        <i class="ti ti-x"></i>
                    </button>
                </div>
                <div class="modal-body">
                    <asp:HiddenField ID="hfEarntypeId" runat="server" />
                    Earning Name
                    <asp:TextBox ID="txtEditEarningName" runat="server" CssClass="form-control" MaxLength="100" />
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-white border me-2" data-bs-dismiss="modal">Cancel</button>
                    <asp:Button ID="btnUpdate" runat="server" Text="Edit Earning Type" CssClass="btn btn-primary" OnClick="btnUpdate_Click" />
                </div>
            </asp:Panel>
        </div>
    </div>



</asp:Content>
