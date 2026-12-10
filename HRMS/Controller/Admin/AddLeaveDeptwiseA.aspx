<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="AddLeaveDeptwiseA.aspx.cs" Inherits="HRMS.Controller.Admin.AddLeaveDeptwiseA" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

      <title> Add Leave Deptwise A</title>
  <link href="https://cdn.datatables.net/1.13.5/css/jquery.dataTables.min.css"
    rel="stylesheet" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

      <div class="card p-4">

        <h3 class="text-start mb-4">Allocate Leave Deptwise</h3>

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

        <div class="mb-3">
            <label>Select Department</label>

            <asp:DropDownList ID="ddlDepartment" runat="server"
                CssClass="form-control"
                AppendDataBoundItems="true"
                required="required">

                <asp:ListItem Text="Select Department" Value="" />
            </asp:DropDownList>
        </div>

        <div class="mb-3">
            <label>Select Leave Type</label>

            <asp:DropDownList ID="ddlLeaveType" runat="server"
                CssClass="form-control"
                AppendDataBoundItems="true"
                required="required">

                <asp:ListItem Text="Select Leave Type" Value="" />
            </asp:DropDownList>
        </div>

        <div class="mb-3">
            <label>Number of Leaves Allocated</label>

            <asp:TextBox ID="txtLeavesCount" runat="server"
                TextMode="Number"
                CssClass="form-control"
                min="1"
                required="required">
            </asp:TextBox>
        </div>

        <asp:Button ID="btnAllocate" runat="server"
            Text="Allocate Leave"
            CssClass="btn btn-primary"
            style ="width:150px"
            OnClick="btnAllocate_Click" />

    </div>
</asp:Content>
