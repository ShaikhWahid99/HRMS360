<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/User.Master" AutoEventWireup="true" CodeBehind="EmployeeFileList.aspx.cs" Inherits="HRMS.Controller.Employee.EmployeeFileList" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    Emp File List

    <style type="text/css">

        .file-list-page {
            background: #f8f9fa;
            min-height: 100vh;
            padding: 20px 0 30px;
            font-family: Arial, sans-serif;
            color: #344054;
        }

        .page-title {
            font-size: 28px;
            font-weight: 600;
            margin: 5px 0;
        }

        .breadcrumb-text {
            color: #777;
            margin-bottom: 30px;
            font-size: 14px;
        }

        .upload-card {
            background: white;
            border: 1px solid #e5e5e5;
            border-radius: 7px;
            box-shadow: 0 2px 5px rgba(0,0,0,0.05);
            width: 100%;
        }

        .card-heading {
            padding: 20px 25px;
            font-size: 20px;
            font-weight: 600;
            border-bottom: 1px solid #eee;
        }

        .upload-body {
            padding: 25px;
        }

        .file-grid {
            width: 100%;
            border-collapse: collapse;
            margin-top: 10px;
        }

        .file-grid th {
            background: #f8f9fa;
            padding: 14px;
            text-align: left;
            border: 1px solid #eee;
        }

        .file-grid td {
            padding: 14px;
            border: 1px solid #eee;
        }

        .upload-btn {
            display: inline-block;
            background: #f36b21;
            color: white;
            padding: 11px 20px;
            border-radius: 6px;
            text-decoration: none;
            margin-bottom: 20px;
        }

        .upload-btn:hover {
            background: #dc5716;
            color: white;
            text-decoration: none;
        }

        .message {
            display: block;
            margin-top: 15px;
            color: #dc3545;
        }

        @media(max-width:768px) {
            .upload-body {
                padding: 15px;
                overflow-x: auto;
            }
        }

    </style>

</asp:Content>


<asp:Content ID="Content2"
    ContentPlaceHolderID="ContentPlaceHolder1"
    runat="server">

    <div class="file-list-page">

        <div class="container-fluid">

            <h3 class="page-title">My Uploaded Files</h3>

            <div class="breadcrumb-text">
                Employee / Documents / My Uploaded Files
            </div>

            <a href="EmployeeFileUpload.aspx" class="upload-btn">
                + Upload New File
            </a>

            <div class="upload-card">

                <div class="card-heading">
                    My Uploaded Files
                </div>

                <div class="upload-body">

                    <asp:GridView
                        ID="gvFiles"
                        runat="server"
                        AutoGenerateColumns="False"
                        CssClass="file-grid"
                        GridLines="None"
                        EmptyDataText="No files uploaded yet.">

                        <Columns>

                            <asp:BoundField
                                DataField="id"
                                HeaderText="ID" />

                            <asp:BoundField
                                DataField="FileName"
                                HeaderText="File Name" />

                            <asp:HyperLinkField
                                DataTextField="FileName"
                                DataNavigateUrlFields="FilePath"
                                DataNavigateUrlFormatString="~/{0}"
                                HeaderText="Download"
                                Target="_blank" />

                        </Columns>

                    </asp:GridView>

                    <asp:Label
                        ID="lblMessage"
                        runat="server"
                        CssClass="message">
                    </asp:Label>

                </div>

            </div>

        </div>

    </div>

</asp:Content>