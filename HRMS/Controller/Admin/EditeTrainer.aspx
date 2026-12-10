
<%@ Page Title="Edit Trainer" Language="C#"
    MasterPageFile="~/Controller/Admin.Master"
    AutoEventWireup="true"
    CodeBehind="EditTrainer.aspx.cs"
    Inherits="HRMS.Controller.Admin.EditTrainer" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <style>

        .edit-trainer-card {
            border: 1px solid #e5e7eb;
            border-radius: 8px;
            padding: 30px;
        }

        .edit-trainer-card h4 {
            font-weight: 600;
            margin-bottom: 30px;
        }

        .edit-trainer-card .form-label {
            font-weight: 500;
        }

        .edit-trainer-card .form-control,
        .edit-trainer-card .form-select {
            min-height: 48px;
        }

        .edit-trainer-btn {
            background-color: #f36b21;
            color: white;
            border: none;
            padding: 12px 20px;
        }

        .edit-trainer-btn:hover {
            background-color: #dc5d1d;
            color: white;
        }

        .trainer-preview {
            width: 120px;
            height: 140px;
            object-fit: cover;
            border: 1px solid #ddd;
            border-radius: 5px;
            padding: 5px;
            margin-top: 10px;
        }

    </style>

</asp:Content>


<asp:Content ID="Content2"
    ContentPlaceHolderID="ContentPlaceHolder1"
    runat="server">

    <div class="container-fluid">

        <div class="card edit-trainer-card">

            <h4>Edit Trainer</h4>

            <asp:HiddenField ID="hfTrainerId" runat="server" />

            <asp:HiddenField ID="hfProfilePicture" runat="server" />


            <div class="row">

                <!-- FIRST NAME -->

                <div class="col-md-6 mb-3">

                    <label class="form-label">First Name</label>

                    <asp:TextBox ID="txtFirstName"
                        runat="server"
                        CssClass="form-control">
                    </asp:TextBox>

                </div>


                <!-- LAST NAME -->

                <div class="col-md-6 mb-3">

                    <label class="form-label">Last Name</label>

                    <asp:TextBox ID="txtLastName"
                        runat="server"
                        CssClass="form-control">
                    </asp:TextBox>

                </div>


                <!-- PHONE -->

                <div class="col-md-6 mb-3">

                    <label class="form-label">Phone no</label>

                    <asp:TextBox ID="txtPhone"
                        runat="server"
                        CssClass="form-control">
                    </asp:TextBox>

                </div>


                <!-- IMAGE -->

                <div class="col-md-6 mb-3">

                    <label class="form-label">Upload Image (Optional)</label>

                    <asp:FileUpload ID="fuTrainerImage"
                        runat="server"
                        CssClass="form-control" />

                    <asp:Image ID="imgTrainer"
                        runat="server"
                        CssClass="trainer-preview" />

                </div>


                <!-- ROLE -->

                <div class="col-md-6 mb-3">

                    <label class="form-label">Role</label>

                    <asp:DropDownList ID="ddlRole"
                        runat="server"
                        CssClass="form-select">

                        <asp:ListItem Text="Employee" Value="Employee" />
                        <asp:ListItem Text="Trainer" Value="Trainer" />
                        <asp:ListItem Text="Admin" Value="Admin" />

                    </asp:DropDownList>

                </div>


                <!-- EMAIL -->

                <div class="col-md-6 mb-3">

                    <label class="form-label">Email</label>

                    <asp:TextBox ID="txtEmail"
                        runat="server"
                        CssClass="form-control">
                    </asp:TextBox>

                </div>


                <!-- DESCRIPTION -->

                <div class="col-md-12 mb-3">

                    <label class="form-label">Description</label>

                    <asp:TextBox ID="txtDescription"
                        runat="server"
                        CssClass="form-control"
                        TextMode="MultiLine"
                        Rows="4"
                        Style="height:135px">
                    </asp:TextBox>

                </div>


                <!-- STATUS -->

                <div class="col-md-12 mb-4">

                    <label class="form-label">Status</label>

                    <asp:DropDownList ID="ddlStatus"
                        runat="server"
                        CssClass="form-select">

                        <asp:ListItem Text="Active" Value="Active" />
                        <asp:ListItem Text="Inactive" Value="Inactive" />

                    </asp:DropDownList>

                </div>


                <!-- BUTTONS -->

                <div class="col-md-12">

                    <asp:Button ID="btnUpdate"
                        runat="server"
                        Text="Save Changes"
                        CssClass="btn edit-trainer-btn"
                        OnClick="btnUpdate_Click" />

                    <asp:Button ID="btnCancel"
                        runat="server"
                        Text="Cancel"
                        CssClass="btn btn-secondary ms-2"
                        CausesValidation="false"
                        OnClick="btnCancel_Click" />

                </div>


                <div class="col-md-12">

                    <asp:Label ID="lblMsg"
                        runat="server"
                        CssClass="text-danger mt-3 d-block">
                    </asp:Label>

                </div>

            </div>

        </div>

    </div>

</asp:Content>
