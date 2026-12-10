<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="ManageLeaveSettingA.aspx.cs" Inherits="HRMS.Controller.Admin.ManageLeaveSettingA" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>Manage Leave Setting A</title>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

     <h2 class="mb-4">Manage Leave Settings</h2>

    <asp:Label ID="lblMessage" runat="server" EnableViewState="false" />

    <div class="row">
        <asp:Repeater ID="rptLeave" runat="server" OnItemDataBound="rptLeave_ItemDataBound">
            <ItemTemplate>
                <div class="col-xl-4 col-md-6">
                    <div class="card">
                        <div class="card-body d-flex align-items-center justify-content-between">
                            <div class="d-flex align-items-center">
                                <div class="form-check form-check-md form-switch me-1">
                                    <asp:HiddenField ID="hfId" runat="server" Value='<%# Eval("LeaveTypeId") %>' />
                                    <asp:CheckBox ID="chkStatus" runat="server" AutoPostBack="true"
                                        Checked='<%# Convert.ToString(Eval("Status")) == "Active" %>'
                                        OnCheckedChanged="chkStatus_CheckedChanged" />
                                </div>
                                <h6 class="d-flex align-items-center"><%#: Eval("LeaveType") %></h6>
                            </div>
                            <div class="d-flex align-items-center">
                                <a href="javascript:void(0);" class="text-decoration-underline me-2" data-bs-toggle="modal" data-bs-target="#add_custom_policy">Custom Policy</a>
                                <a href="javascript:void(0);" data-bs-toggle="modal" data-bs-target="#leave_settings">
                                    <i class="ti ti-settings"></i>
                                </a>
                            </div>
                        </div>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
</asp:Content>
