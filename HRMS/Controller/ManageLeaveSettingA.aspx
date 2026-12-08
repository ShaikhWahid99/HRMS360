<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="ManageLeaveSettingA.aspx.cs" Inherits="HRMS.Controller.ManageLeaveSettingA" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <title>Manage Leave Setting</title>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2 class="mb-4">Manage Leave Settings</h2>

    <!-- Success Message -->
    <asp:Label ID="lblSuccess" runat="server"
        CssClass="alert alert-success d-block"
        Visible="false">
    </asp:Label>

    <!-- Error Message -->
    <asp:Label ID="lblError" runat="server"
        CssClass="alert alert-danger d-block"
        Visible="false">
    </asp:Label>

    <div class="row">

        <asp:Repeater ID="rptLeaveSettings" runat="server">

            <ItemTemplate>

                <div class="col-xl-4 col-md-6 mb-3">

                    <div class="card">

                        <div class="card-body d-flex align-items-center justify-content-between">

                            <div class="d-flex align-items-center">

                                <div class="form-check form-switch me-2">

                                    <asp:HiddenField ID="hfLeaveTypeId"
                                        runat="server"
                                        Value='<%# Eval("LeaveTypeId") %>' />

                                    <asp:CheckBox ID="chkStatus"
                                        runat="server"
                                        CssClass="form-check-input"
                                        Checked='<%# Eval("Status").ToString() == "Active" %>'
                                        AutoPostBack="true"
                                        OnCheckedChanged="chkStatus_CheckedChanged" />

                                </div>

                                <h6 class="mb-0">
                                    <%# Eval("LeaveType") %>
                                </h6>

                            </div>

                            <div class="d-flex align-items-center">

                                <a href="javascript:void(0);"
                                    class="text-decoration-underline me-2"
                                    data-bs-toggle="modal"
                                    data-bs-target="#add_custom_policy">
                                    Custom Policy
                                </a>

                                <a href="javascript:void(0);"
                                    data-bs-toggle="modal"
                                    data-bs-target="#leave_settings">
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
