<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="ADocumentList.aspx.cs" Inherits="HRMS.Controller.Admin.ADocumentList" %>



<asp:Content ID="Content1"
    ContentPlaceHolderID="head"
    runat="server">

   

    <style>

        .document-page {
            background: #f8f9fa;
            min-height: 100vh;
            padding: 20px 28px 40px;
            font-family: Arial, sans-serif;
            color: #344054;
        }

        .page-title {
            font-size: 28px;
            font-weight: 600;
            margin-bottom: 5px;
        }

        .breadcrumb-text {
            color: #777;
            margin-bottom: 55px;
        }

        .document-card {
            background: white;
            border: 1px solid #e5e5e5;
            border-radius: 7px;
            box-shadow: 0 2px 5px rgba(0,0,0,.05);
        }

        .card-heading {
            padding: 20px 25px;
            font-size: 20px;
            font-weight: 600;
            border-bottom: 1px solid #eee;
        }

        .document-body {
            padding: 35px 25px;
        }

        .search-box {
            max-width: 220px;
            height: 40px;
        }

        .document-table {
            width: 100%;
            border-collapse: collapse;
            text-align: center;
        }

        .document-table th {
            background: #e5e7eb;
            color: #222;
            padding: 17px 12px;
            border-bottom: 1px solid #333;
        }

        .document-table td {
            padding: 15px 12px;
            border-bottom: 1px solid #ddd;
            color: #777;
            font-size: 16px;
        }

        .document-table td:first-child {
            color: #111;
            font-weight: 600;
        }

        .action-btn {
            border: none;
            background: transparent;
            color: #222;
            font-size: 17px;
            margin: 0 3px;
            cursor: pointer;
            text-decoration: none;
        }

        .action-btn:hover {
            color: #f36b21;
        }

        .delete-btn:hover {
            color: red;
        }

        .message {
            display: block;
            margin-top: 15px;
            font-weight: 600;
        }

        .pagination {
            margin-top: 20px;
        }

        @media(max-width:768px) {
            .document-page {
                padding: 15px;
            }

            .document-body {
                padding: 20px 10px;
                overflow-x: auto;
            }

            .document-table {
                min-width: 650px;
            }
        }

    </style>

</asp:Content>


<asp:Content ID="Content2"
    ContentPlaceHolderID="ContentPlaceHolder1"
    runat="server">

    <div class="document-page">

        <h2 class="page-title">
            Uploaded Document List
        </h2>

        <div class="breadcrumb-text">
            <i class="fa fa-home"></i>
            &nbsp; / &nbsp; Documents
            &nbsp; / &nbsp; Uploaded Document List
        </div>

        <div class="document-card">

            <div class="card-heading">
                Uploaded Document List
            </div>

            <div class="document-body">

                <div class="row mb-3 align-items-center">

                    <div class="col-md-6">
                        <label>Row Per Page</label>

                        <asp:DropDownList ID="ddlPageSize"
                            runat="server"
                            AutoPostBack="true"
                            CssClass="form-select d-inline-block"
                            Width="75px"
                            OnSelectedIndexChanged="ddlPageSize_SelectedIndexChanged">

                            <asp:ListItem Text="5" Value="5" Selected="True" />
                            <asp:ListItem Text="10" Value="10" />
                            <asp:ListItem Text="25" Value="25" />
                            <asp:ListItem Text="50" Value="50" />

                        </asp:DropDownList>

                        Entries
                    </div>

                    <div class="col-md-6 text-md-end mt-2 mt-md-0">

                        Search:

                        <asp:TextBox ID="txtSearch"
                            runat="server"
                            CssClass="form-control d-inline-block search-box"
                            AutoPostBack="true"
                            OnTextChanged="txtSearch_TextChanged"
                            placeholder="Search document..." />

                    </div>

                </div>


                <asp:GridView ID="gvDocuments"
                    runat="server"
                    AutoGenerateColumns="False"
                    DataKeyNames="id"
                    CssClass="document-table"
                    GridLines="None"
                    AllowPaging="True"
                    PageSize="5"
                    OnPageIndexChanging="gvDocuments_PageIndexChanging"
                    OnRowCommand="gvDocuments_RowCommand"
                    EmptyDataText="No Documents Found">

                    <Columns>

                        <asp:BoundField
                            DataField="id"
                            HeaderText="Document ID" />

                        <asp:BoundField
                            DataField="FileName"
                            HeaderText="Document Name" />

                        <asp:BoundField
                            DataField="UserId"
                            HeaderText="User ID" />

                        <asp:TemplateField HeaderText="Action">

                            <ItemTemplate>

                                <%-- View --%>

                                <asp:LinkButton ID="btnView"
                                    runat="server"
                                    CssClass="action-btn"
                                    CommandName="VIEW"
                                    CommandArgument='<%# Eval("id") %>'
                                    ToolTip="View Document">
                                   <i class="ti ti-eye"></i>

                                </asp:LinkButton>


                              

                                <asp:LinkButton ID="btnDownload"
                                    runat="server"
                                    CssClass="action-btn"
                                    CommandName="DOWNLOAD"
                                    CommandArgument='<%# Eval("id") %>'
                                    ToolTip="Download Document">

                                   <i class="ti ti-download"></i>

                                </asp:LinkButton>


                               

                                <asp:LinkButton ID="btnDelete"
                                    runat="server"
                                    CssClass="action-btn delete-btn"
                                    CommandName="DELETEFILE"
                                    CommandArgument='<%# Eval("id") %>'
                                    ToolTip="Delete Document"
                                    OnClientClick="return confirm('Are you sure you want to delete this document?');">

                                <i class="ti ti-trash"></i>
                                </asp:LinkButton>

                            </ItemTemplate>

                        </asp:TemplateField>

                    </Columns>

                    <PagerStyle CssClass="pagination" />

                </asp:GridView>


                <asp:Label ID="lblMessage"
                    runat="server"
                    CssClass="message">
                </asp:Label>

            </div>

        </div>

    </div>

</asp:Content>
