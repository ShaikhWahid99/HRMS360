
<%@ Page Title="Projects" Language="C#" MasterPageFile="~/Controller/Admin.master" AutoEventWireup="true" CodeBehind="ProjectList.aspx.cs" Inherits="HRMS.Controller.ProjectList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>Projects</title>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="container mt-4">

        
<!-- Page Heading and Breadcrumb -->
<div class="d-flex justify-content-between align-items-center mb-3">

    <div>
        <h2 class="mb-1">Projects</h2>

        <nav aria-label="breadcrumb">
            <ol class="breadcrumb mb-0">
                <li class="breadcrumb-item">Home</li>
                <li class="breadcrumb-item">Employee</li>
                <li class="breadcrumb-item active">Projects</li>
            </ol>
        </nav>
    </div>

    <!-- Top Right Buttons -->
    <div class="d-flex align-items-center gap-2">

        <button type="button" class="btn btn-outline-secondary"
            onclick="showListView()" title="List View">
            <i class="fa fa-list"></i>
        </button>

        <button type="button" class="btn btn-outline-secondary"
            onclick="showGridView()" title="Grid View">
            <i class="fa fa-th-large"></i>
        </button>

        <asp:Button ID="btnAddProject" runat="server"
            Text="⊕ Add Project"
            CssClass="btn btn-primary"
            OnClick="btnAddProject_Click"
            CausesValidation="false" />

    </div>

</div>


        <!-- Add / Edit Project Modal -->
        <div class="modal fade" id="addProjectModal" tabindex="-1">
            <div class="modal-dialog modal-lg">
                <div class="modal-content">

                    <div class="modal-header">
                        <h5 class="modal-title">
                            <asp:Label ID="lblModalTitle" runat="server"
                                Text="Add Project"></asp:Label>
                        </h5>

                        <button type="button" class="btn-close"
                            data-bs-dismiss="modal"></button>
                    </div>

                    <div class="modal-body">

                        <asp:HiddenField ID="hfProjectID" runat="server" />

                        <div class="mb-3">
                            <label>Project Name</label>
                            <asp:TextBox ID="txtProjectName" runat="server"
                                CssClass="form-control"
                                placeholder="Enter project name"></asp:TextBox>
                        </div>

                        <div class="mb-3">
                            <label>Description</label>
                            <asp:TextBox ID="txtDescription" runat="server"
                                CssClass="form-control"
                                TextMode="MultiLine" Rows="3"
                                placeholder="Enter description"></asp:TextBox>
                        </div>

                        <div class="mb-3">
                            <label>Project Leader</label>
                            <asp:TextBox ID="txtLeader" runat="server"
                                CssClass="form-control"
                                placeholder="Enter project leader"></asp:TextBox>
                        </div>

                        <div class="mb-3">
                            <label>Team</label>
                            <asp:TextBox ID="txtTeam" runat="server"
                                CssClass="form-control"
                                placeholder="Enter team members"></asp:TextBox>
                        </div>

                        <div class="mb-3">
                            <label>Deadline</label>
                            <asp:TextBox ID="txtDeadline" runat="server"
                                CssClass="form-control"
                                TextMode="Date"></asp:TextBox>
                        </div>

                        <div class="mb-3">
                            <label>Priority</label>
                            <asp:DropDownList ID="ddlPriority" runat="server"
                                CssClass="form-select">
                                <asp:ListItem Text="Select Priority" Value=""></asp:ListItem>
                                <asp:ListItem Text="High" Value="High"></asp:ListItem>
                                <asp:ListItem Text="Medium" Value="Medium"></asp:ListItem>
                                <asp:ListItem Text="Low" Value="Low"></asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <div class="mb-3">
                            <label>Status</label>
                            <asp:DropDownList ID="ddlStatus" runat="server"
                                CssClass="form-select">
                                <asp:ListItem Text="Select Status" Value=""></asp:ListItem>
                                <asp:ListItem Text="Not Started" Value="Not Started"></asp:ListItem>
                                <asp:ListItem Text="In Progress" Value="In Progress"></asp:ListItem>
                                <asp:ListItem Text="Completed" Value="Completed"></asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <div class="row">
                            <div class="col-md-6 mb-3">
                                <label>Completed Tasks</label>
                                <asp:TextBox ID="txtCompletedTasks" runat="server"
                                    CssClass="form-control"
                                    TextMode="Number" Text="0"></asp:TextBox>
                            </div>

                            <div class="col-md-6 mb-3">
                                <label>Total Tasks</label>
                                <asp:TextBox ID="txtTotalTasks" runat="server"
                                    CssClass="form-control"
                                    TextMode="Number" Text="0"></asp:TextBox>
                            </div>
                        </div>

                    </div>

                    <div class="modal-footer">
                        <button type="button" class="btn btn-secondary"
                            data-bs-dismiss="modal">Close</button>

                        <asp:Button ID="btnSaveProject" runat="server"
                            Text="Save Project"
                            CssClass="btn btn-primary"
                            OnClick="btnSaveProject_Click" />
                    </div>

                </div>
            </div>
        </div>

              
<!-- Search and Filter Projects -->
<div class="row mb-3">

    <div class="col-md-4">
        <asp:TextBox ID="txtSearch" runat="server"
            CssClass="form-control"
            placeholder="Search project..."
            AutoPostBack="true"
            OnTextChanged="txtSearch_TextChanged">
        </asp:TextBox>
    </div>

    <div class="col-md-3">
        <asp:DropDownList ID="ddlFilterPriority" runat="server"
            CssClass="form-select"
            AutoPostBack="true"
            OnSelectedIndexChanged="ddlFilter_SelectedIndexChanged">
            <asp:ListItem Text="All Priorities" Value=""></asp:ListItem>
            <asp:ListItem Text="High" Value="High"></asp:ListItem>
            <asp:ListItem Text="Medium" Value="Medium"></asp:ListItem>
            <asp:ListItem Text="Low" Value="Low"></asp:ListItem>
        </asp:DropDownList>
    </div>

    <div class="col-md-3">
        <asp:DropDownList ID="ddlFilterStatus" runat="server"
            CssClass="form-select"
            AutoPostBack="true"
            OnSelectedIndexChanged="ddlFilter_SelectedIndexChanged">
            <asp:ListItem Text="All Status" Value=""></asp:ListItem>
            <asp:ListItem Text="Not Started" Value="Not Started"></asp:ListItem>
            <asp:ListItem Text="In Progress" Value="In Progress"></asp:ListItem>
            <asp:ListItem Text="Completed" Value="Completed"></asp:ListItem>
        </asp:DropDownList>
    </div>

</div>

       
        <!-- Project GridView -->
        <div id="listViewContainer" class="table-responsive">

            <asp:GridView ID="gvProjects" runat="server"
                CssClass="table table-bordered table-striped table-hover"
                AutoGenerateColumns="false"
                EmptyDataText="No Project Records Found"
                OnRowCommand="gvProjects_RowCommand">

                <Columns>

                    <asp:BoundField DataField="ProjectID" HeaderText="Project ID" />
                    <asp:BoundField DataField="ProjectName" HeaderText="Project Name" />
                    <asp:BoundField DataField="Leader" HeaderText="Leader" />
                    <asp:BoundField DataField="Team" HeaderText="Team" />

                    <asp:BoundField DataField="Deadline" HeaderText="Deadline"
                        DataFormatString="{0:dd-MM-yyyy}" />

                    <asp:BoundField DataField="Priority" HeaderText="Priority" />
                    <asp:BoundField DataField="Status" HeaderText="Status" />

                    <asp:TemplateField HeaderText="Action">
                        <ItemTemplate>

                            <asp:Button ID="btnEdit" runat="server"
                                Text="Edit"
                                CssClass="btn btn-warning btn-sm"
                                CommandName="EditProject"
                                CommandArgument='<%# Eval("ProjectID") %>'
                                CausesValidation="false" />

                            <asp:Button ID="btnDelete" runat="server"
                                Text="Delete"
                                CssClass="btn btn-danger btn-sm"
                                CommandName="DeleteProject"
                                CommandArgument='<%# Eval("ProjectID") %>'
                                OnClientClick="return confirm('Are you sure you want to delete this project?');"
                                CausesValidation="false" />

                        </ItemTemplate>
                    </asp:TemplateField>

                </Columns>

            </asp:GridView>

        </div>

        
        <!-- Project Grid View Cards -->
        <div id="gridViewContainer" style="display:none;">

            <div class="row">

                <asp:Repeater ID="rptProjects" runat="server">
                    <ItemTemplate>

                        <div class="col-md-6 col-lg-3 mb-4">

                            <div class="card shadow-sm h-100">

                                <div class="card-body">

                                    <h5 class="card-title">
                                        <%# Eval("ProjectName") %>
                                    </h5>

                                    <p class="text-muted">
                                        <%# Eval("Description") %>
                                    </p>

                                    <p>
                                        <strong>Project ID:</strong>
                                        <%# Eval("ProjectID") %>
                                    </p>

                                    <p>
                                        <strong>Project Leader:</strong>
                                        <%# Eval("Leader") %>
                                    </p>

                                    <p>
                                        <strong>Team:</strong>
                                        <%# Eval("Team") %>
                                    </p>

                                    <p>
                                        <strong>Deadline:</strong>
                                        <%# Eval("Deadline", "{0:dd-MM-yyyy}") %>
                                    </p>

                                    <p>
                                        <strong>Priority:</strong>
                                        <%# Eval("Priority") %>
                                    </p>

                                    <p>
                                        <strong>Status:</strong>
                                        <%# Eval("Status") %>
                                    </p>

                                    <p>
                                        <strong>Tasks Completed:</strong>
                                        <%# Eval("CompletedTasks") %> /
                                        <%# Eval("TotalTasks") %>
                                    </p>

                                </div>

                            </div>

                        </div>

                    </ItemTemplate>
                </asp:Repeater>

            </div>

        </div>


    </div>

    
<script type="text/javascript">

    function showListView() {
        document.getElementById("listViewContainer").style.display = "block";
        document.getElementById("gridViewContainer").style.display = "none";
    }

    function showGridView() {
        document.getElementById("listViewContainer").style.display = "none";
        document.getElementById("gridViewContainer").style.display = "block";
    }

</script>


</asp:Content>


