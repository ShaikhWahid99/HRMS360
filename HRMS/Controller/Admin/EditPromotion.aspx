
<%@ Page Title="Edit Promotion"
    Language="C#"
    MasterPageFile="~/Controller/Admin.Master"
    AutoEventWireup="true"
    CodeBehind="EditPromotion.aspx.cs"
    Inherits="HRMS.Controller.EditPromotion" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="head"
    runat="server">
</asp:Content>

<asp:Content ID="Content2"
    ContentPlaceHolderID="ContentPlaceHolder1"
    runat="server">

    <div class="page-header">
        <div class="row align-items-center">
            <div class="col">
                <h3>Edit Promotion</h3>
                <p class="text-muted">
                    Update employee promotion details
                </p>
            </div>
        </div>
    </div>

    <div class="card">
        <div class="card-header">
            <h5 class="card-title">Promotion Details</h5>
        </div>

        <div class="card-body">

            <asp:HiddenField ID="hfPromotionId"
                runat="server" />

            <!-- Employee -->
            <div class="mb-3">
                <label class="form-label">Employee</label>

                <asp:DropDownList ID="ddlEditUser"
                    runat="server"
                    CssClass="form-select"
                    required="required">

                    <asp:ListItem Value="">
                        Select Employee
                    </asp:ListItem>

                </asp:DropDownList>
            </div>

            <!-- Designation From -->
            <div class="mb-3">
                <label class="form-label">
                    Designation From
                </label>

                <asp:DropDownList ID="ddlEditDesignationFrom"
                    runat="server"
                    CssClass="form-select"
                    required="required">

                    <asp:ListItem Value="">
                        Select Designation
                    </asp:ListItem>

                </asp:DropDownList>
            </div>

            <!-- Designation To -->
            <div class="mb-3">
                <label class="form-label">
                    Designation To
                </label>

                <asp:DropDownList ID="ddlEditDesignationTo"
                    runat="server"
                    CssClass="form-select"
                    required="required">

                    <asp:ListItem Value="">
                        Select Designation
                    </asp:ListItem>

                </asp:DropDownList>
            </div>

            <!-- Promotion Date -->
            <div class="mb-3">
                <label class="form-label">
                    Promotion Date
                </label>

                <asp:TextBox ID="txtEditPromotionDate"
                    runat="server"
                    TextMode="Date"
                    CssClass="form-control"
                    required="required">
                </asp:TextBox>
            </div>

            <!-- Buttons -->
            <div class="mt-4">

                <asp:Button ID="btnUpdatePromotion"
                    runat="server"
                    Text="Update"
                    CssClass="btn btn-primary"
                    OnClick="btnUpdatePromotion_Click" />

                <a href="promotion.aspx"
                    class="btn btn-secondary">
                    Cancel
                </a>

            </div>

        </div>
    </div>

</asp:Content>

