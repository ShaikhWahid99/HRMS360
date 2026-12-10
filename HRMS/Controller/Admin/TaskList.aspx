
<%@ Page Title="Tasks" Language="C#" MasterPageFile="~/Controller/Admin.master" AutoEventWireup="true" CodeBehind="TaskList.aspx.cs" Inherits="HRMS.Controller.TaskList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>Tasks</title>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="container-fluid mt-4">

        <div class="d-flex justify-content-between align-items-center mb-4">
            <h3>Task Management</h3>
            <asp:HyperLink ID="btnAddTask"
    runat="server"
    NavigateUrl="~/Controller/Admin/TaskForm.aspx"
    Text="+ Add Task"
    CssClass="btn text-white"
    Style="background-color:#FF6B00; border-color:#FF6B00;" />
        </div>

        <!-- Filters -->
        <div class="row mb-3">

            <div class="col-md-3">
                <asp:DropDownList ID="ddlPriority" runat="server"
                    CssClass="form-select"
                    AutoPostBack="true"
                    OnSelectedIndexChanged="FilterTasks">
                    <asp:ListItem Value="All">All Priorities</asp:ListItem>
                    <asp:ListItem Value="High">High</asp:ListItem>
                    <asp:ListItem Value="Medium">Medium</asp:ListItem>
                    <asp:ListItem Value="Low">Low</asp:ListItem>
                </asp:DropDownList>
            </div>

            <div class="col-md-3">
                <asp:TextBox ID="txtDueDate" runat="server"
                    TextMode="Date"
                    CssClass="form-control"
                    AutoPostBack="true"
                    OnTextChanged="FilterTasks">
                </asp:TextBox>
            </div>

        </div>

        <!-- Task Grid -->
        <div class="card shadow-sm">
            <div class="card-body">

                <asp:GridView ID="gvTasks" runat="server"
                    AutoGenerateColumns="False"
                    CssClass="table table-bordered table-hover"
                    DataKeyNames="TaskId"
                    OnRowCommand="gvTasks_RowCommand"
                    EmptyDataText="No tasks found">

                    <Columns>

                        <asp:BoundField DataField="TaskId"
                            HeaderText="ID" />

                        <asp:BoundField DataField="Title"
                            HeaderText="Task Title" />

                        <asp:BoundField DataField="ProjectId"
                            HeaderText="Project ID" />

                        <asp:BoundField DataField="Status"
                            HeaderText="Status" />

                        <asp:BoundField DataField="Priority"
                            HeaderText="Priority" />

                        <asp:BoundField DataField="Deadline"
                            HeaderText="Deadline"
                            DataFormatString="{0:dd-MM-yyyy}" />

                        <asp:TemplateField HeaderText="Actions">
                            <ItemTemplate>

                                <asp:LinkButton ID="btnEdit" runat="server"
                                    Text="Edit"
                                    CssClass="btn btn-sm btn-warning"
                                    CommandName="EditTask"
                                    CommandArgument='<%# Eval("TaskId") %>' />

                                <asp:LinkButton ID="btnDelete" runat="server"
                                    Text="Delete"
                                    CssClass="btn btn-sm btn-danger"
                                    CommandName="DeleteTask"
                                    CommandArgument='<%# Eval("TaskId") %>'
                                    OnClientClick="return confirm('Are you sure you want to delete this task?');" />

                            </ItemTemplate>
                        </asp:TemplateField>

                    </Columns>

                </asp:GridView>

            </div>
        </div>

    </div>

</asp:Content>
