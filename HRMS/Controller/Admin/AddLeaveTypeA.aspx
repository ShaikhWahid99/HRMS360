<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="AddLeaveTypeA.aspx.cs" Inherits="HRMS.Controller.Admin.AddLeaveTypeA" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
     <title> Add Leave Type A</title>
      <link href="https://cdn.datatables.net/1.13.5/css/jquery.dataTables.min.css"
        rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

      <div class="d-md-flex d-block align-items-center justify-content-between page-breadcrumb mb-3">
        <div class="my-auto mb-2">
            <h2 class="mb-1">Leaves</h2>
            <nav>
                <ol class="breadcrumb mb-0">
                    <li class="breadcrumb-item">
                        <a href="index.html"><i class="ti ti-smart-home"></i></a>
                    </li>
                    <li class="breadcrumb-item">Admin</li>
                    <li class="breadcrumb-item active">Add LeaveType</li>
                </ol>
            </nav>
        </div>

        <div class="d-flex my-xl-auto right-content align-items-center flex-wrap">
            <div class="mb-2">
                <asp:Button ID="btnShowForm" runat="server"
                    Text="Add Leave Type"
                    CssClass="btn btn-primary"
                    OnClick="btnShowForm_Click"
                    CausesValidation="false" />
            </div>
        </div>
    </div>

    <!-- Success/Error Messages -->
    <asp:Panel ID="pnlMessage" runat="server" Visible="false">
        <asp:Label ID="lblMessage" runat="server"></asp:Label>
    </asp:Panel>

    <!-- Add Leave Type Form -->
    <asp:Panel ID="pnlAddLeave" runat="server" Visible="false" CssClass="card mb-3">
        <div class="card-header">
            <h5>Add Leave Type</h5>
        </div>

        <div class="card-body">
            <div class="form-group mb-3">
                <label>Leave Type</label>

                <asp:TextBox ID="txtLeaveType" runat="server"
                    CssClass="form-control"
                    placeholder="Enter Leave Type">
                </asp:TextBox>

                <asp:RequiredFieldValidator ID="rfvLeaveType" runat="server"
                    ControlToValidate="txtLeaveType"
                    ErrorMessage="Please enter leave type."
                    ForeColor="Red"
                    Display="Dynamic"
                    ValidationGroup="LeaveType">
                </asp:RequiredFieldValidator>
            </div>

            <asp:Button ID="btnSubmit" runat="server"
                Text="Submit"
                CssClass="btn btn-primary"
                ValidationGroup="LeaveType"
                OnClick="btnSubmit_Click" />

            <asp:Button ID="btnCancel" runat="server"
                Text="Cancel"
                CssClass="btn btn-secondary"
                CausesValidation="false"
                OnClick="btnCancel_Click" />
        </div>
    </asp:Panel>

    <hr />

    <!-- Leave Type List -->
    <div class="card">
        <div class="card-header">
            <h5 class="mb-0">LeaveType List</h5>
        </div>

        <div class="card-body">

            <table class="table table-bordered table-hover"
                id="leaveTypeTable">

                <thead class="thead-light">
                    <tr>
                        <th>Leave Type</th>
                        <th>Status</th>
                        <th>Actions</th>
                    </tr>
                </thead>

                <tbody>
                    <asp:Repeater ID="rptLeaveTypes" runat="server"
                        OnItemCommand="rptLeaveTypes_ItemCommand">

                        <ItemTemplate>
                            <tr>
                                <td>
                                    <%#: Eval("LeaveType") %>
                                </td>

                                <td>
                                    <%# GetStatusBadge(Eval("Status")) %>
                                </td>

                                <td>
                                    <asp:LinkButton ID="btnDelete" runat="server"
                                        CommandName="DeleteLeave"
                                        CommandArgument='<%# Eval("LeaveTypeId") %>'
                                        CssClass="btn btn-sm btn-danger"
                                        CausesValidation="false"
                                        OnClientClick="return confirm('Are you sure you want to delete this leave type?');">
                                        <i class="bi bi-trash"></i>
                                    </asp:LinkButton>
                                </td>
                            </tr>
                        </ItemTemplate>

                    </asp:Repeater>
                </tbody>
            </table>

            <asp:Label ID="lblNoRecords" runat="server"
                Text="No leave types found."
                Visible="false"
                CssClass="text-center d-block">
            </asp:Label>

        </div>
    </div>

    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <script src="https://cdn.datatables.net/1.13.5/js/jquery.dataTables.min.js"></script>

    <script>
        $(document).ready(function () {
            $('#leaveTypeTable').DataTable({
                pageLength: 10,
                lengthMenu: [5, 10, 25, 50],
                language: {
                    search: "Search:",
                    lengthMenu: "Show _MENU_ entries per page"
                }
            });
        });
    </script>
</asp:Content>
