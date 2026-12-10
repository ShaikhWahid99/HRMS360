
<%@ Page Title="Add Task" Language="C#" MasterPageFile="~/Controller/Admin.master" AutoEventWireup="true" CodeBehind="TaskForm.aspx.cs" Inherits="HRMS.Controller.TaskForm" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>Task Form</title>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="container-fluid mt-4">

        <div class="d-flex justify-content-between align-items-center mb-4">
            <h3>
                <asp:Label ID="lblHeading" runat="server" Text="Add Task"></asp:Label>
            </h3>

            <asp:HyperLink ID="lnkBack"
                runat="server"
                NavigateUrl="~/Controller/Admin/TaskList.aspx"
                CssClass="btn btn-secondary">
                Back
            </asp:HyperLink>
        </div>

        <div class="card shadow-sm">
            <div class="card-body">

                <div class="row">

                    <!-- Task Title -->
                    <div class="col-md-6 mb-3">
                        <label>Task Title</label>

                        <asp:TextBox ID="txtTitle"
                            runat="server"
                            CssClass="form-control"
                            placeholder="Enter task title">
                        </asp:TextBox>

                        <asp:RequiredFieldValidator
                            ID="rfvTitle"
                            runat="server"
                            ControlToValidate="txtTitle"
                            ErrorMessage="Task title is required"
                            ForeColor="Red"
                            ValidationGroup="Task">
                        </asp:RequiredFieldValidator>
                    </div>

                    <!-- Project -->
                    <div class="col-md-6 mb-3">
                        <label>Select Project</label>

                        <asp:DropDownList ID="ddlProject"
                            runat="server"
                            CssClass="form-select"
                            AutoPostBack="true"
                            OnSelectedIndexChanged="ddlProject_SelectedIndexChanged">
                        </asp:DropDownList>
                    </div>

                    <!-- Deadline -->
                    <div class="col-md-6 mb-3">
                        <label>Deadline</label>

                        <asp:TextBox ID="txtDeadline"
                            runat="server"
                            TextMode="Date"
                            CssClass="form-control">
                        </asp:TextBox>

                        <asp:RequiredFieldValidator
                            ID="rfvDeadline"
                            runat="server"
                            ControlToValidate="txtDeadline"
                            ErrorMessage="Deadline is required"
                            ForeColor="Red"
                            ValidationGroup="Task">
                        </asp:RequiredFieldValidator>
                    </div>

                    <!-- Status -->
                    <div class="col-md-6 mb-3">
                        <label>Status</label>

                        <asp:DropDownList ID="ddlStatus"
                            runat="server"
                            CssClass="form-select">

                            <asp:ListItem Value="Pending">Pending</asp:ListItem>
                            <asp:ListItem Value="Inprogress">In Progress</asp:ListItem>
                            <asp:ListItem Value="Completed">Completed</asp:ListItem>
                            <asp:ListItem Value="Onhold">On Hold</asp:ListItem>

                        </asp:DropDownList>
                    </div>

                    <!-- Priority -->
                    <div class="col-md-6 mb-3">
                        <label>Priority</label>

                        <asp:DropDownList ID="ddlPriority"
                            runat="server"
                            CssClass="form-select">

                            <asp:ListItem Value="High">High</asp:ListItem>
                            <asp:ListItem Value="Medium">Medium</asp:ListItem>
                            <asp:ListItem Value="Low">Low</asp:ListItem>

                        </asp:DropDownList>
                    </div>

                    <!-- Team Members -->
                    <div class="col-md-6 mb-3">
                        <label>Assign Team Members</label>

                        <asp:CheckBoxList ID="cblMembers"
                            runat="server"
                            CssClass="form-check"
                            RepeatDirection="Vertical">
                        </asp:CheckBoxList>

                        <asp:Label ID="lblNoMembers"
                            runat="server"
                            ForeColor="Gray"
                            Text="Select a project to load team members.">
                        </asp:Label>
                    </div>

                    <!-- Description -->
                    <div class="col-md-12 mb-3">
                        <label>Description</label>

                        <asp:TextBox ID="txtDescription"
                            runat="server"
                            TextMode="MultiLine"
                            Rows="4"
                            CssClass="form-control"
                            placeholder="Enter task description">
                        </asp:TextBox>
                    </div>

                    <!-- Attachment -->
                    <div class="col-md-12 mb-3">
                        <label>Attachment</label>

                        <asp:FileUpload ID="fuAttachment"
                            runat="server"
                            CssClass="form-control" />

                        <asp:Label ID="lblFile"
                            runat="server"
                            ForeColor="Gray">
                        </asp:Label>
                    </div>

                </div>

                <asp:Label ID="lblMessage"
                    runat="server">
                </asp:Label>

                <div class="mt-3">

                    <asp:Button ID="btnSave"
                        runat="server"
                        Text="Save Task"
                        CssClass="btn text-white"
                        Style="background-color:#FF6B00; border-color:#FF6B00;"
                        ValidationGroup="Task"
                        OnClick="btnSave_Click" />

                    <asp:HyperLink ID="lnkCancel"
                        runat="server"
                        NavigateUrl="~/Controller/Admin/TaskList.aspx"
                        CssClass="btn btn-secondary ms-2">
                        Cancel
                    </asp:HyperLink>

                </div>

            </div>
        </div>

    </div>

</asp:Content>
