
<%@ Page Title="Training List" Language="C#"
    MasterPageFile="~/Controller/Admin.Master"
    AutoEventWireup="true"
    CodeBehind="ATrainingList.aspx.cs"
    Inherits="HRMS.Controller.Admin.ATrainingList" %>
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
            background: #df5b16;
            color: white;
            padding: 11px 18px;
            border: none;
            border-radius: 5px;
            text-decoration: none;
            display: inline-block;
        }

        .btn-orange:hover {
            background: #e8e8e8;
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
                <h2 class="page-heading">Training</h2>
                <span>⌂ &nbsp; / &nbsp; Performance &nbsp; / &nbsp; Training List</span>
            </div>

            <a href="AddTraining.aspx" class="btn-orange">
                + Add Training
            </a>

        </div>

        <div class="training-card">

            <div class="card-header">

                <h4>Training List</h4>

                <asp:DropDownList ID="ddlSort" runat="server"
                    CssClass="form-control"
                    Width="180px"
                    AutoPostBack="true"
                    OnSelectedIndexChanged="ddlSort_SelectedIndexChanged">

                    <asp:ListItem Text="Sort By: Ascending" Value="ASC" />
                    <asp:ListItem Text="Sort By: Descending" Value="DESC" />

                </asp:DropDownList>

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

                    <asp:GridView ID="gvTraining" runat="server"
                        AutoGenerateColumns="False"
                        CssClass="table table-bordered table-hover"
                        GridLines="Horizontal"
                        DataKeyNames="TrainingId"
                        AllowPaging="true"
                        PageSize="5"
                        OnPageIndexChanging="gvTraining_PageIndexChanging"
                        OnRowCommand="gvTraining_RowCommand"
                        EmptyDataText="No data available in table">

                        <Columns>

                            <asp:BoundField DataField="TrainingId"
                                HeaderText="TrainingId" />

                            <asp:BoundField DataField="TrainerName"
                                HeaderText="Trainer Name" />

                            <asp:BoundField DataField="TrainingTypeName"
                                HeaderText="Training Type" />

                            <asp:BoundField DataField="EmployeeName"
                                HeaderText="User (Employee)" />

                            <asp:BoundField DataField="TrainingCost"
                                HeaderText="Training Cost"
                                DataFormatString="{0:N2}" />

                            <asp:BoundField DataField="Description"
                                HeaderText="Description" />

                            <asp:BoundField DataField="Status"
                                HeaderText="Status" />

                            <asp:BoundField DataField="StartDate"
                                HeaderText="Start Date"
                                DataFormatString="{0:dd-MM-yyyy}" />

                            <asp:BoundField DataField="EndDate"
                                HeaderText="End Date"
                                DataFormatString="{0:dd-MM-yyyy}" />

                            <asp:TemplateField HeaderText="Actions">

                                <ItemTemplate>

                                   <%-- <a class="action-link edit-link"
                                       href='AddTraining.aspx?id=<%# Eval("TrainingId") %>'>
                                        Edit
                                    </a>--%>
                                    <asp:HyperLink ID="lnkEdit"
                                        runat="server"
                                        NavigateUrl='<%# "EditeTraining.aspx?id=" + Eval("TrainingId") %>'
                                        CssClass="action-icon">

    <i class="ti ti-edit"></i>

                                    </asp:HyperLink>
                                    <asp:LinkButton ID="btnDelete"
                                        runat="server"
                                        Text="Delete"
                                        CssClass="action-icon"
                                        CommandName="DeleteTraining"
                                        CommandArgument='<%# Eval("TrainingId") %>'
                                        OnClientClick="return confirm('Are you sure you want to delete this training?');">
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
