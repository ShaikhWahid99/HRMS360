
<%@ Page Title="Add New Board" Language="C#" MasterPageFile="~/Controller/Manager.Master" AutoEventWireup="true" CodeBehind="TaskBoardForm.aspx.cs" Inherits="HRMS.Controller.Manager.TaskBoardForm" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="container-fluid">
        <div class="card p-4">

            <h3 class="mb-4">Add New Board</h3>

            <div class="mb-3">
                <label>Select Project</label>
                <asp:DropDownList ID="ddlProject" runat="server"
                    CssClass="form-select"
                    AutoPostBack="true"
                    OnSelectedIndexChanged="ddlProject_SelectedIndexChanged">
                </asp:DropDownList>
            </div>

            <div class="mb-3">
                <label>Select Task</label>
                <asp:DropDownList ID="ddlTask" runat="server"
                    CssClass="form-select">
                    <asp:ListItem Value="">-- Select Task --</asp:ListItem>
                </asp:DropDownList>
            </div>

            <div class="mb-3">
                <label>Percentage</label>
                <asp:TextBox ID="txtPercentage" runat="server"
                    CssClass="form-control"
                    TextMode="Number"
                    min="0" max="100">
                </asp:TextBox>
            </div>

            <div class="mb-3">
                <label>Due Date</label>
                <asp:TextBox ID="txtDueDate" runat="server"
                    CssClass="form-control"
                    TextMode="Date">
                </asp:TextBox>
            </div>

            <asp:Label ID="lblMessage" runat="server"
                CssClass="text-danger mb-3">
            </asp:Label>

            <div>
                <asp:Button ID="btnSave" runat="server"
                    Text="Save Board"
                    CssClass="btn text-white"
                    Style="background-color:#FF6B00; border-color:#FF6B00;"
                    OnClick="btnSave_Click" />

                <a href="TaskBoard.aspx" class="btn btn-secondary">Cancel</a>
            </div>

        </div>
    </div>

</asp:Content>
