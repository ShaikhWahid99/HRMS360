<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="EditEmployeeDocName.aspx.cs" Inherits="HRMS.Controller.Admin.EditEmployeeDocName" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <style>
        body {
            background: #f8f9fa;
            font-family: Arial, sans-serif;
        }

        .main-container {
            margin: 28px;
        }

        .page-heading {
            color: #30394a;
            font-size: 28px;
            font-weight: bold;
            margin-bottom: 25px;
        }

        .training-card {
            background: white;
            border: 1px solid #e5e5e5;
            border-radius: 5px;
            box-shadow: 0 1px 4px #ddd;
        }

        .card-header {
            padding: 20px 25px;
            border-bottom: 1px solid #eee;
        }

        .card-header h4 {
            font-size: 19px;
            font-weight: bold;
            margin: 0;
            color: #30394a;
        }

        .card-body {
            padding: 25px;
        }

        .form-label {
            color: #777;
            margin-bottom: 7px;
            display: block;
        }

        .form-control {
            height: 45px;
            border: 1px solid #ddd;
            border-radius: 6px;
            margin-bottom: 18px;
            width: 100%;
            padding: 8px 12px;
        }

        .btn-blue {
            background: #1684c7;
            color: white;
            padding: 11px 22px;
            border: none;
            border-radius: 5px;
            cursor: pointer;
        }

        .btn-blue:hover {
            background: #086eae;
            color: white;
        }

        .error-message {
            color: red;
            display: block;
            margin-bottom: 15px;
        }
    </style>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="main-container">

        <div class="mb-4">
            <h2 class="page-heading">Edit Employee Document Name</h2>

            <span>
                ⌂ &nbsp; / &nbsp; Employee &nbsp; / &nbsp;
                Edit Employee Document Name
            </span>
        </div>

        <div class="training-card">

            <div class="card-header">
                <h4>Edit Employee Document Name</h4>
            </div>

            <div class="card-body">

                <asp:Label ID="lblMessage" runat="server"
                    CssClass="error-message">
                </asp:Label>

                <div class="form-group">

                    <label class="form-label">Document Name</label>

                    <asp:TextBox ID="txtDocName" runat="server"
                        CssClass="form-control"
                        placeholder="Enter Document Name">
                    </asp:TextBox>

                </div>

                <asp:Button ID="btnUpdate" runat="server"
                    Text="Update"
                    CssClass="btn-blue"
                    OnClick="btnUpdate_Click" />

            </div>

        </div>

    </div>

</asp:Content>
