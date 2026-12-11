<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="AdminDocNameList.aspx.cs" Inherits="HRMS.Controller.Admin.AdminDocNameList" %>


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

        .btn-orange {
            background: #f36b21;
            color: white;
            padding: 12px 18px;
            border: none;
            border-radius: 5px;
            text-decoration: none;
            display: inline-block;
        }

        .btn-orange:hover {
            background: #df5b16;
            color: white;
        }

        .table thead th {
            background: #e8e8e8;
            color: #30394a;
            white-space: nowrap;
            text-align: center;
        }

        .table td {
            vertical-align: middle;
            text-align: center;
        }

        .action-link {
            margin: 0 5px;
            text-decoration: none;
            font-weight: bold;
        }

             .action-icon {
    color: #202c2c;
    margin-right: 12px;
    font-size: 18px;
    text-decoration: none;
    display: inline-block;
    border: none;
    background: transparent;
    cursor: pointer;
}

.action-icon:hover {
    color: #f36b21;
}

        .table-responsive {
            overflow-x: auto;
        }

    </style>

</asp:Content>


<asp:Content ID="Content2"
    ContentPlaceHolderID="ContentPlaceHolder1"
    runat="server">

    <div class="main-container">

        <div class="d-flex justify-content-between align-items-center mb-4">

            <div>

                <h2 class="page-heading">
                    Admin Document Name List
                </h2>

                <span>
                    ⌂ &nbsp; / &nbsp; Admin &nbsp; / &nbsp; Admin Document Name List
                </span>

            </div>

            <a href="AddAdminDocName.aspx"
                class="btn-orange">

                + Add Document

            </a>

        </div>


        <div class="document-card">

            <div class="card-header">

                <h4>Admin Document Name List</h4>

            </div>


            <div class="card-body">

                <asp:Label ID="lblMessage" runat="server">
                </asp:Label>

                <div class="table-responsive">

                    <asp:GridView ID="gvDocuments" runat="server"
                        AutoGenerateColumns="False"
                        CssClass="table table-bordered table-hover"
                        DataKeyNames="Id"
                        GridLines="Horizontal"
                        OnRowCommand="gvDocuments_RowCommand"
                        EmptyDataText="No documents available">

                        <Columns>

                            <asp:BoundField
                                DataField="Id"
                                HeaderText="Document ID" />

                            <asp:BoundField
                                DataField="DocName"
                                HeaderText="Document Name" />

                            <asp:TemplateField HeaderText="Action">

                                <ItemTemplate>

                                    <asp:LinkButton ID="btnEdit"
                                        runat="server"
                                       
                                        ToolTip="Edit"
                                        CssClass="action-icon"
                                        CommandName="EditDocument"
                                        CommandArgument='<%# Eval("Id") %>'>
                                         <i class="ti ti-edit"></i>
                                    </asp:LinkButton>

                                    <asp:LinkButton ID="btnDelete"
                                        runat="server"
                                        Text="♜"
                                        ToolTip="Delete"
                                        CssClass="action-icon"
                                        CommandName="DeleteDocument"
                                        CommandArgument='<%# Eval("Id") %>'
                                        OnClientClick="return confirm('Are you sure you want to delete this document?');">
                                         <i class="ti ti-trash"></i>
                                    </asp:LinkButton>

                                </ItemTemplate>

                            </asp:TemplateField>

                        </Columns>

                    </asp:GridView>

                </div>

            </div>

        </div>

    </div>

</asp:Content>
