
<%@ Page Title="Add Resignation" Language="C#"
    MasterPageFile="~/Controller/Admin.Master"
    AutoEventWireup="true"
    CodeBehind="AddResignation.aspx.cs"
    Inherits="HRMS.Controller.AddResignation" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="card">

        <div class="card-header">
            <h3 class="card-title">Add Resignation</h3>
        </div>

        <div class="card-body">

            <!-- Employee -->
            <div class="form-group mb-3">

                <label>Resigning Employee</label>

                <asp:DropDownList ID="ddlUser"
                    runat="server"
                    CssClass="form-control"
                    required="required">

                    <asp:ListItem Value="">Select Employee</asp:ListItem>

                </asp:DropDownList>

            </div>

            <!-- Notice Date -->
            <div class="form-group mb-3">

                <label>Notice Date</label>

                <asp:TextBox ID="txtNoticeDate"
                    runat="server"
                    CssClass="form-control"
                    TextMode="Date"
                    required="required">
                </asp:TextBox>

            </div>

            <!-- Resignation Date -->
            <div class="form-group mb-3">

                <label>Resignation Date</label>

                <asp:TextBox ID="txtResignDate"
                    runat="server"
                    CssClass="form-control"
                    TextMode="Date"
                    required="required">
                </asp:TextBox>

            </div>

            <!-- Reason -->
            <div class="form-group mb-3">

                <label>Reason</label>

                <asp:TextBox ID="txtReason"
                    runat="server"
                    CssClass="form-control"
                    TextMode="MultiLine"
                    Rows="3"
                    required="required">
                </asp:TextBox>

            </div>

            <!-- Save -->
            <asp:Button ID="btnSave"
                runat="server"
                Text="Save"
                CssClass="btn btn-primary"
                OnClick="btnSave_Click"/>

            <br />
            <br />

            <asp:Label ID="lblMessage"
                runat="server"
                CssClass="text-danger">
            </asp:Label>

        </div>
    </div>

</asp:Content>

