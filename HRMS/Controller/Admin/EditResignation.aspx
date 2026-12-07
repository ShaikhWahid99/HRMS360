
<%@ Page Title="Edit Resignation" Language="C#"
    MasterPageFile="~/Controller/Admin.Master"
    AutoEventWireup="true"
    CodeBehind="EditResignation.aspx.cs"
    Inherits="HRMS.Controller.EditResignation" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="card">

        <div class="card-header">
            <h3 class="card-title">Edit Resignation</h3>
        </div>

        <div class="card-body">

            <asp:HiddenField ID="hfResignationId" runat="server" />
            <asp:HiddenField ID="hfDepartmentId" runat="server" />

            <div class="form-group mb-3">
                <label>Resigning Employee</label>

                <asp:DropDownList ID="ddlEditUser"
                    runat="server"
                    CssClass="form-control">
                </asp:DropDownList>
            </div>

            <div class="form-group mb-3">
                <label>Notice Date</label>

                <asp:TextBox ID="txtEditNoticeDate"
                    runat="server"
                    CssClass="form-control"
                    TextMode="Date">
                </asp:TextBox>
            </div>

            <div class="form-group mb-3">
                <label>Resignation Date</label>

                <asp:TextBox ID="txtEditResignDate"
                    runat="server"
                    CssClass="form-control"
                    TextMode="Date">
                </asp:TextBox>
            </div>

            <div class="form-group mb-3">
                <label>Reason</label>

                <asp:TextBox ID="txtEditReason"
                    runat="server"
                    CssClass="form-control"
                    TextMode="MultiLine"
                    Rows="3">
                </asp:TextBox>
            </div>

            <asp:Button ID="btnSaveResignationChanges"
                runat="server"
                Text="Save"
                CssClass="btn btn-primary" />

            <a href="resignation.aspx"
                class="btn btn-secondary">
                Cancel
            </a>

        </div>
    </div>

</asp:Content>

