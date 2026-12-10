
<%@ Page Title="Edit Training Type" Language="C#"
    MasterPageFile="~/Controller/Admin.Master"
    AutoEventWireup="true"
    CodeBehind="EditeTrainerType.aspx.cs"
    Inherits="HRMS.Controller.Admin.EditeTrainerType" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <style>
        .edit-card {
            border: 1px solid #e5e7eb;
            border-radius: 8px;
            padding: 30px;
        }

        .edit-card h4 {
            font-weight: 600;
            margin-bottom: 30px;
        }

        .edit-card .form-label {
            font-weight: 500;
        }

        .edit-card .form-control,
        .edit-card .form-select {
            min-height: 48px;
        }

        .edit-btn {
            background-color: #f36b21;
            color: white;
            border: none;
            padding: 12px 20px;
        }

        .edit-btn:hover {
            background-color: #dc5d1d;
            color: white;
        }
    </style>

</asp:Content>


<asp:Content ID="Content2"
    ContentPlaceHolderID="ContentPlaceHolder1"
    runat="server">

    <div class="container-fluid">

        <div class="card edit-card">

            <h4>Edit Training Type</h4>

            <asp:HiddenField ID="hfTrainingTypeId"
                runat="server" />

            <div class="mb-3">

                <label class="form-label">Training Type</label>

                <asp:TextBox ID="txtEditType"
                    runat="server"
                    CssClass="form-control">
                </asp:TextBox>

            </div>

            <div class="mb-3">

                <label class="form-label">Description</label>

                <asp:TextBox ID="txtEditDescription"
                    runat="server"
                    CssClass="form-control"
                    TextMode="MultiLine"
                    Rows="3">
                </asp:TextBox>

            </div>

            <div class="mb-4">

                <label class="form-label">Status</label>

                <asp:DropDownList ID="ddlEditStatus"
                    runat="server"
                    CssClass="form-select">

                    <asp:ListItem Text="Active" Value="Active" />
                    <asp:ListItem Text="Inactive" Value="Inactive" />

                </asp:DropDownList>

            </div>

            <div class="d-flex gap-2">

                <asp:Button ID="btnUpdate"
                    runat="server"
                    Text="Save Changes"
                    CssClass="btn edit-btn"
                    OnClick="btnUpdate_Click" />

                <asp:Button ID="btnCancel"
                    runat="server"
                    Text="Cancel"
                    CssClass="btn btn-secondary"
                    CausesValidation="false"
                    OnClick="btnCancel_Click" />

            </div>

            <asp:Label ID="lblMsg"
                runat="server"
                CssClass="text-danger mt-3 d-block">
            </asp:Label>

        </div>

    </div>

</asp:Content>
