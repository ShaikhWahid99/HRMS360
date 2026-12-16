<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/User.Master" AutoEventWireup="true" CodeBehind="CompanyLetter.aspx.cs" Inherits="HRMS.Controller.Employee.CompanyLetter" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <style type="text/css">

        .letter-page {
            background: #f8f9fa;
            font-family: Arial, sans-serif;
            color: #344054;
            padding-bottom: 30px;
            min-height: 100vh;
        }

        .page-title {
            font-size: 28px;
            font-weight: 700;
            color: #1e2a4a;
            margin: 25px 0 5px 28px;
        }

        .breadcrumb-text {
            margin-left: 30px;
            color: #777;
            margin-bottom: 40px;
            font-size: 14px;
        }

        .breadcrumb-text .current {
            color: #1e2a4a;
        }

        .letter-card {
            background: white;
            margin: 0 28px;
            border: 1px solid #e5e5e5;
            border-radius: 7px;
            box-shadow: 0 2px 5px rgba(0,0,0,0.05);
        }

        .card-heading {
            padding: 20px 25px;
            font-size: 18px;
            font-weight: 700;
            color: #1e2a4a;
            border-bottom: 1px solid #eee;
        }

        .letter-body {
            padding: 35px 25px 30px;
        }

        .letter-toolbar {
            display: flex;
            justify-content: space-between;
            align-items: center;
            flex-wrap: wrap;
            gap: 10px;
            margin-bottom: 20px;
            color: #777;
            font-size: 16px;
        }

        .letter-toolbar select,
        .letter-toolbar input[type=text] {
            border: 1px solid #d0d5dd;
            border-radius: 4px;
            padding: 6px 8px;
            font-size: 15px;
            background: #fff;
            color: #555;
        }

        .letter-toolbar input[type=text] {
            width: 210px;
            height: 38px;
        }

        /* ---------- Grid ---------- */
        .letter-grid {
            width: 100%;
            border-collapse: collapse;
        }

        .letter-grid th {
            background: #e9ebf0;
            color: #1e2a4a;
            font-weight: 700;
            text-align: center;
            padding: 15px 12px;
            border-bottom: 1px solid #1e2a4a;
            white-space: nowrap;
        }

        .letter-grid th a {
            color: #1e2a4a;
            text-decoration: none;
        }

        .letter-grid th a::after {
            content: " \21C5";
            font-size: 12px;
            color: #b0b4bd;
            margin-left: 6px;
        }

        .letter-grid th.sorted-asc a::after {
            content: " \25B2";
            color: #1e2a4a;
        }

        .letter-grid th.sorted-desc a::after {
            content: " \25BC";
            color: #1e2a4a;
        }

        .letter-grid td {
            text-align: center;
            padding: 15px 12px;
            color: #6b7280;
            border-bottom: 1px solid #e5e5e5;
        }

        .letter-grid td.doc-id {
            font-weight: 700;
            color: #1e2a4a;
        }

        .letter-grid a.act-icon {
            color: #1e2a4a;
            font-size: 16px;
            margin: 0 4px;
            text-decoration: none;
        }

        .letter-grid a.act-icon:hover {
            color: #f36b21;
        }

        .letter-grid tr.letter-pager td {
            border: none;
            padding-top: 18px;
            text-align: right;
        }

        .letter-grid tr.letter-pager table {
            margin-left: auto;
        }

        .letter-grid tr.letter-pager a,
        .letter-grid tr.letter-pager span {
            display: inline-block;
            min-width: 20px;
            padding: 9px 15px;
            margin-left: 4px;
            border: 1px solid transparent;
            border-radius: 3px;
            color: #6b7280;
            text-decoration: none;
        }

        .letter-grid tr.letter-pager span {
            border-color: #d0d5dd;
            background: #f3f4f6;
            color: #1e2a4a;
        }

        .letter-info {
            margin-top: 15px;
            color: #777;
            font-size: 16px;
        }

        .letter-empty {
            padding: 30px;
            text-align: center;
            color: #777;
        }

        @media(max-width: 768px) {
            .letter-body { padding: 20px 12px; }
            .letter-grid { display: block; overflow-x: auto; }
        }

        .act-icon { margin-right: 10px; font-size: 18px; color: #555; text-decoration: none; }
.act-icon:hover { color: #344054; }

    </style>

</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="letter-page">

        <h2 class="page-title">Generated Letter List</h2>

        <div class="breadcrumb-text">
            <i class="fa fa-home"></i>
            &nbsp; / &nbsp; Employee
            &nbsp; / &nbsp; <span class="current">Generated Letter List</span>
        </div>

        <div class="letter-card">

            <div class="card-heading">Generated Letter List</div>

            <div class="letter-body">

                <div class="letter-toolbar">
                    <div>
                        Row Per Page
                        <asp:DropDownList ID="ddlPageSize" runat="server" AutoPostBack="true"
                            OnSelectedIndexChanged="ddlPageSize_SelectedIndexChanged">
                            <asp:ListItem Text="5" Value="5" Selected="True" />
                            <asp:ListItem Text="10" Value="10" />
                            <asp:ListItem Text="25" Value="25" />
                            <asp:ListItem Text="50" Value="50" />
                        </asp:DropDownList>
                        Entries
                    </div>

                    <div>
                        Search:
                        <asp:TextBox ID="txtSearch" runat="server" AutoPostBack="true"
                            OnTextChanged="txtSearch_TextChanged" />
                    </div>
                </div>

                <asp:GridView ID="gvLetters" runat="server" CssClass="letter-grid"
                    AutoGenerateColumns="false" AllowPaging="true" PageSize="5"
                    AllowSorting="true" GridLines="None"
                    OnPageIndexChanging="gvLetters_PageIndexChanging"
                    OnSorting="gvLetters_Sorting"
                    OnRowCreated="gvLetters_RowCreated">

                    <PagerStyle CssClass="letter-pager" />
                    <PagerSettings Mode="NumericFirstLast" FirstPageText="&laquo;" LastPageText="&raquo;" />

                    <EmptyDataTemplate>
                        <div class="letter-empty">No letters found.</div>
                    </EmptyDataTemplate>

                    <Columns>
                        <asp:BoundField DataField="Id" HeaderText="Document ID"
                            SortExpression="Id" ItemStyle-CssClass="doc-id" />

                        <asp:BoundField DataField="FileName" HeaderText="Document Name"
                            SortExpression="FileName" />

                        <asp:BoundField DataField="AttachmentName" HeaderText="Attachment"
                            SortExpression="AttachmentName" />

                        <asp:TemplateField HeaderText="Action">
                            <ItemTemplate>
                                <a class="act-icon" target="_blank" title="View"
                                   href='CompanyLetter.aspx?action=view&id=<%# Eval("Id") %>'>
                                    <i class="ti ti-eye"></i></a>
                                <a class="act-icon" title="Download"
                                   href='CompanyLetter.aspx?action=download&id=<%# Eval("Id") %>'>
                                    <i class="ti ti-download"></i></a>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>

                <div class="letter-info">
                    <asp:Label ID="lblInfo" runat="server" />
                </div>

            </div>
        </div>
    </div>

</asp:Content>
