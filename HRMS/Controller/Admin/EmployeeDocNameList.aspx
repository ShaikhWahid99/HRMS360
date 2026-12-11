<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="EmployeeDocNameList.aspx.cs" Inherits="HRMS.Controller.Admin.EmployeeDocNameList" %>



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

        .training-card {
            background: white;
            border: 1px solid #e5e5e5;
            border-radius: 5px;
            box-shadow: 0 1px 4px #ddd;
        }

        .card-header {
            padding: 20px 25px;
            border-bottom: 1px solid #eee;
            display: flex;
            justify-content: space-between;
            align-items: center;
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
            padding: 11px 18px;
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
        }

        .table td {
            vertical-align: middle;
        }

        .action-link {
            margin-right: 10px;
            text-decoration: none;
            font-weight: bold;
        }

/*        .edit-link {
            color: #1684c7;
        }

        .delete-link {
            color: #dc3545;
        }*/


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

        .search-box {
            width: 210px;
            margin-bottom: 15px;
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
                    Employee Document Name List
                </h2>

                <span>
                    ⌂ &nbsp; / &nbsp; Employee &nbsp; / &nbsp;
                    Employee Document Name List
                </span>
            </div>

            <a href="AddEmployeeDocName.aspx" class="btn-orange">
                + Add Document
            </a>

        </div>


        <div class="training-card">

            <div class="card-header">

                <h4>Employee Document Name List</h4>

            </div>


            <div class="card-body">

                <div class="d-flex justify-content-between mb-3">

                    <div>
                        Row Per Page:

                        <asp:DropDownList ID="ddlPageSize" runat="server"
                            AutoPostBack="true"
                            OnSelectedIndexChanged="ddlPageSize_SelectedIndexChanged">

                            <asp:ListItem Text="5" Value="5" />
                            <asp:ListItem Text="10" Value="10" />
                            <asp:ListItem Text="25" Value="25" />

                        </asp:DropDownList>

                        Entries
                    </div>

                    <asp:TextBox ID="txtSearch" runat="server"
                        CssClass="form-control search-box"
                        placeholder="Search"
                        AutoPostBack="true"
                        OnTextChanged="txtSearch_TextChanged">
                    </asp:TextBox>

                </div>


                <div class="table-responsive">

                    <asp:GridView ID="gvEmployeeDocName" runat="server"
                        AutoGenerateColumns="False"
                        CssClass="table table-bordered table-hover"
                        GridLines="Horizontal"
                        DataKeyNames="Id"
                        AllowPaging="true"
                        PageSize="5"
                        OnPageIndexChanging="gvEmployeeDocName_PageIndexChanging"
                        OnRowCommand="gvEmployeeDocName_RowCommand"
                        EmptyDataText="No data available in table">

                        <Columns>

                            <asp:BoundField DataField="Id"
                                HeaderText="Document ID" />

                            <asp:BoundField DataField="DocName"
                                HeaderText="Document Name" />

                            <asp:TemplateField HeaderText="Action">

                                <ItemTemplate>

                                    <a class="action-link"
                                       href='AddEmployeeDocName.aspx?id=<%# Eval("Id") %>'>
                                       <i class="ti ti-edit"></i>
                                    </a>

                                    <asp:LinkButton ID="btnDelete"
                                        runat="server"
                                        Text="Delete"
                                        CssClass="action-link"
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

                <asp:Label ID="lblTotal" runat="server"
                    ForeColor="Gray">
                </asp:Label>

            </div>

        </div>

    </div>

</asp:Content>
