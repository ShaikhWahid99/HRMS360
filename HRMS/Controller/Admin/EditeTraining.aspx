<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="EditeTraining.aspx.cs" Inherits="HRMS.Controller.Admin.EditeTraining" %>




<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <style>
        .edit-training-card {
            background: white;
            padding: 35px 38px;
            border: 1px solid #e5e5e5;
            border-radius: 8px;
            box-shadow: 0 1px 4px #ddd;
            margin: 25px;
        }

        .edit-training-card h3 {
            color: #30394a;
            font-size: 22px;
            font-weight: bold;
            margin-bottom: 35px;
        }

        .edit-training-card label {
            display: block;
            color: #30394a;
            font-weight: 600;
            margin-bottom: 10px;
        }

        .edit-training-card .form-control {
            width: 100%;
            min-height: 45px;
            margin-bottom: 20px;
            border-radius: 6px;
        }

        .edit-training-card textarea.form-control {
            height: 100px;
        }

        .btn-save {
            background: #f36b21;
            color: white;
            border: none;
            padding: 13px 25px;
            border-radius: 5px;
            font-weight: bold;
        }

        .btn-save:hover {
            background: #df5b16;
            color: white;
        }

        .btn-cancel {
            background: #397482;
            color: white;
            border: none;
            padding: 13px 22px;
            border-radius: 5px;
            text-decoration: none;
            display: inline-block;
        }

        .btn-cancel:hover {
            background: #30616d;
            color: white;
        }
    </style>

</asp:Content>

<asp:Content ID="Content2"
    ContentPlaceHolderID="ContentPlaceHolder1"
    runat="server">

    <div class="edit-training-card">

        <h3>Edit Training</h3>

        <div class="row">

            <div class="col-md-6">
                <label>Trainer</label>

                <asp:DropDownList ID="ddlTrainer"
                    runat="server"
                    CssClass="form-control">
                </asp:DropDownList>
            </div>

            <div class="col-md-6">
                <label>Training Type</label>

                <asp:DropDownList ID="ddlTrainingType"
                    runat="server"
                    CssClass="form-control">
                </asp:DropDownList>
            </div>

            <div class="col-md-6">
                <label>User (Employee)</label>

                <asp:DropDownList ID="ddlEmployee"
                    runat="server"
                    CssClass="form-control">
                </asp:DropDownList>
            </div>

            <div class="col-md-6">
                <label>Training Cost</label>

                <asp:TextBox ID="txtTrainingCost"
                    runat="server"
                    CssClass="form-control"
                    TextMode="Number">
                </asp:TextBox>
            </div>

            <div class="col-md-12">
                <label>Description</label>

                <asp:TextBox ID="txtDescription"
                    runat="server"
                    CssClass="form-control"
                    TextMode="MultiLine"
                    Rows="4">
                </asp:TextBox>
            </div>

            <div class="col-md-6">
                <label>Status</label>

                <asp:DropDownList ID="ddlStatus"
                    runat="server"
                    CssClass="form-control">

                    <asp:ListItem Text="Active" Value="Active" />
                    <asp:ListItem Text="Inactive" Value="Inactive" />

                </asp:DropDownList>
            </div>

            <div class="col-md-6">
                <label>Start Date</label>

                <asp:TextBox ID="txtStartDate"
                    runat="server"
                    CssClass="form-control"
                    TextMode="Date">
                </asp:TextBox>
            </div>

            <div class="col-md-6">
                <label>End Date</label>

                <asp:TextBox ID="txtEndDate"
                    runat="server"
                    CssClass="form-control"
                    TextMode="Date">
                </asp:TextBox>
            </div>

        </div>

        <asp:Label ID="lblMessage"
            runat="server"
            ForeColor="Red">
        </asp:Label>

        <br /><br />

        <asp:Button ID="btnSave"
            runat="server"
            Text="Save Changes"
            CssClass="btn-save"
            OnClick="btnSave_Click" />

        <asp:HyperLink ID="lnkCancel"
            runat="server"
            NavigateUrl="ATrainingList.aspx"
            CssClass="btn-cancel">
            Cancel
        </asp:HyperLink>

    </div>

</asp:Content>

