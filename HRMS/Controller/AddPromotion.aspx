
<%@ Page Title="Add Promotion"
    Language="C#"
    MasterPageFile="~/Controller/Admin.Master"
    AutoEventWireup="true"
    CodeBehind="AddPromotion.aspx.cs"
    Inherits="HRMS.Controller.AddPromotion" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="head"
    runat="server">
</asp:Content>

<asp:Content ID="Content2"
    ContentPlaceHolderID="ContentPlaceHolder1"
    runat="server">

    <div class="page-header">
        <h3>Add Promotion</h3>
        <p class="text-muted">
            Enter employee promotion details
        </p>
    </div>

    <div class="card">
        <div class="card-header">
            <h5>Promotion Details</h5>
        </div>

        <div class="card-body">

            <!-- Employee -->
            <div class="mb-3">
                <label class="form-label">Employee</label>

                <asp:DropDownList ID="ddlUser"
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

                <asp:DropDownList ID="ddlDesignationFrom"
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

                <asp:DropDownList ID="ddlDesignationTo"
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

                <asp:TextBox ID="txtPromotionDate"
                    runat="server"
                    TextMode="Date"
                    CssClass="form-control"
                    required="required">
                </asp:TextBox>
            </div>

            <!-- Buttons -->
            <asp:Button ID="btnSavePromotion"
                runat="server"
                Text="Save"
                CssClass="btn btn-primary"
                OnClick="btnSavePromotion_Click" />

            <a href="promotion.aspx"
                class="btn btn-secondary">
                Cancel
            </a>

        </div>
    </div>

</asp:Content>

