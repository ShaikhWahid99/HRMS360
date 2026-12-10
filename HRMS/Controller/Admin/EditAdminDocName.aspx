<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="EditAdminDocName.aspx.cs" Inherits="HRMS.Controller.Admin.EditAdminDocName" %>



<asp:Content ID="Content1"
    ContentPlaceHolderID="head"
    runat="server">

    <style type="text/css">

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

        .document-card {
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
            margin-bottom: 5px;
            display: block;
        }

        .form-control {
            height: 47px;
            border: 1px solid #ddd;
            border-radius: 6px;
            width: 450px;
            max-width: 100%;
            padding: 10px 12px;
            margin-bottom: 15px;
        }

        .btn-blue {
            background: #1684e8;
            color: white;
            padding: 12px 20px;
            border: none;
            border-radius: 5px;
            cursor: pointer;
        }

        .btn-blue:hover {
            background: #086dcc;
            color: white;
        }

        .message {
            display: block;
            margin-bottom: 12px;
        }

    </style>

</asp:Content>


<asp:Content ID="Content2"
    ContentPlaceHolderID="ContentPlaceHolder1"
    runat="server">

    <div class="main-container">

        <div class="mb-4">

            <h2 class="page-heading">
                Edit Admin Document Name
            </h2>

            <span>
                ⌂ &nbsp; / &nbsp; Admin &nbsp; / &nbsp; Edit Admin Document Name
            </span>

        </div>


        <div class="document-card">

            <div class="card-header">

                <h4>Edit Admin Document Name</h4>

            </div>


            <div class="card-body">

                <asp:Label ID="lblMessage" runat="server"
                    CssClass="message">
                </asp:Label>

                <div class="form-group">

                    <label class="form-label">
                        Document Name
                    </label>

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
