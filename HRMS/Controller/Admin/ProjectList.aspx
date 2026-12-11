
<%@ Page Title="Projects" Language="C#" MasterPageFile="~/Controller/Admin.master" AutoEventWireup="true" CodeBehind="ProjectList.aspx.cs" Inherits="HRMS.Controller.ProjectList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>Projects</title>

    <style>
        .projects-page { padding: 25px; }
        .project-heading h2 { font-weight: 600; color: #202c4b; }
        .breadcrumb { font-size: 13px; }

        .project-card {
            background: #fff;
            border: 1px solid #eee;
            border-radius: 10px;
            padding: 22px;
            margin-top: 25px;
            box-shadow: 0 2px 8px rgba(0,0,0,.03);
        }

        .project-toolbar {
            display: flex;
            justify-content: space-between;
            align-items: center;
            flex-wrap: wrap;
            gap: 12px;
            margin-bottom: 20px;
        }

        .project-toolbar h5 { font-weight: 600; color: #202c4b; }
        .project-search { max-width: 260px; }
        .project-input { border: 1px solid #e5e7eb; border-radius: 6px; padding: 9px 12px; }

        .btn-orange {
            background: #FF6B00 !important;
            border: 1px solid #FF6B00 !important;
            color: white !important;
            border-radius: 6px;
        }

        .view-btn {
            border: 1px solid #ddd;
            background: #fff;
            color: #555;
            padding: 8px 12px;
            border-radius: 6px;
        }

        .project-table { width: 100%; border-collapse: separate; border-spacing: 0; }

        .project-table th {
            background: #f5f6fa;
            color: #555;
            font-size: 13px;
            font-weight: 600;
            padding: 15px 12px;
            border-bottom: 1px solid #e5e7eb;
            white-space: nowrap;
        }

        .project-table td {
            padding: 15px 12px;
            vertical-align: middle;
            font-size: 13px;
            color: #555;
            border-bottom: 1px solid #eee;
        }

        .priority-badge, .status-badge {
            display: inline-block;
            padding: 5px 10px;
            border-radius: 5px;
            font-size: 12px;
            font-weight: 500;
        }

        .priority-high { background: #ffe5e5; color: #d93025; }
        .priority-medium { background: #fff2d6; color: #b7791f; }
        .priority-low { background: #e3f7eb; color: #198754; }

        .status-completed { background: #e3f7eb; color: #198754; }
        .status-progress { background: #e5efff; color: #2463c7; }
        .status-notstarted { background: #f1f1f1; color: #666; }

        .project-card-grid {
            border: 1px solid #eee;
            border-radius: 9px;
        }

        .team-dropdown {
            width: 100%;
            max-height: 240px;
            overflow-y: auto;
        }

        .team-checkbox-list label {
            margin-left: 7px;
            margin-bottom: 8px;
            font-weight: normal;
        }

        .team-checkbox-list input { margin-right: 5px; }

        /* Project team employee pictures */
        .project-team {
            display: flex;
            align-items: center;
            flex-wrap: wrap;
            gap: 8px;
            min-width: 150px;
        }

        .project-team-member {
            display: flex;
            align-items: center;
            gap: 5px;
            white-space: nowrap;
        }

        .project-team-member img {
            width: 30px;
            height: 30px;
            border-radius: 50%;
            object-fit: cover;
            border: 2px solid #fff;
        }

        .project-team-member span {
            font-size: 12px;
            color: #555;
        }

        @media(max-width:768px) {
            .projects-page { padding: 12px; }
            .project-toolbar { align-items: stretch; }
            .project-search { max-width: 100%; }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<div class="container-fluid projects-page">

    <!-- Heading -->
    <div class="d-flex justify-content-between align-items-center flex-wrap mb-3">
        <div class="project-heading">
            <h2 class="mb-1">Projects</h2>
            <nav aria-label="breadcrumb">
                <ol class="breadcrumb mb-0">
                    <li class="breadcrumb-item">Home</li>
                    <li class="breadcrumb-item">Employee</li>
                    <li class="breadcrumb-item active">Projects</li>
                </ol>
            </nav>
        </div>

        <div class="d-flex align-items-center gap-2 mt-2">
            <button type="button" class="view-btn" onclick="showListView()">
                <i class="fa fa-list"></i>
            </button>

            <button type="button" class="view-btn" onclick="showGridView()">
                <i class="fa fa-th-large"></i>
            </button>
            
<div class="dropdown">
    <button type="button" class="btn btn-orange dropdown-toggle"
        data-bs-toggle="dropdown" aria-expanded="false">
        <i class="fa fa-download me-1"></i> Export
    </button>

    <ul class="dropdown-menu">
        <li>
            <asp:LinkButton ID="btnExportPDF" runat="server"
                CssClass="dropdown-item"
                OnClick="btnExportPDF_Click"
                CausesValidation="false">
                <i class="fa fa-file-pdf me-2 text-danger"></i>
                Export PDF
            </asp:LinkButton>
        </li>

        <li>
            <asp:LinkButton ID="btnExportExcel" runat="server"
                CssClass="dropdown-item"
                OnClick="btnExportExcel_Click"
                CausesValidation="false">
                <i class="fa fa-file-excel me-2 text-success"></i>
                Export Excel
            </asp:LinkButton>
        </li>
    </ul>
</div>


            <asp:Button ID="btnAddProject" runat="server"
                Text="+ Add Project"
                CssClass="btn btn-orange"
                OnClick="btnAddProject_Click"
                CausesValidation="false" />
        </div>
    </div>

    <!-- Project List -->
    <div class="project-card">

        <div class="project-toolbar">
            <h5>Project List</h5>

            <div class="project-search">
                <asp:TextBox ID="txtSearch" runat="server"
                    CssClass="form-control project-input"
                    placeholder="Search projects..."
                    AutoPostBack="true"
                    OnTextChanged="txtSearch_TextChanged">
                </asp:TextBox>
            </div>
        </div>

        <!-- Filters -->
        <div class="row g-2 mb-3">
            <div class="col-md-3">
                <asp:DropDownList ID="ddlFilterPriority" runat="server"
                    CssClass="form-select project-input"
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
                    CssClass="form-select project-input"
                    AutoPostBack="true"
                    OnSelectedIndexChanged="ddlFilter_SelectedIndexChanged">
                    <asp:ListItem Text="All Status" Value=""></asp:ListItem>
                    <asp:ListItem Text="Not Started" Value="Not Started"></asp:ListItem>
                    <asp:ListItem Text="In Progress" Value="In Progress"></asp:ListItem>
                    <asp:ListItem Text="Completed" Value="Completed"></asp:ListItem>
                </asp:DropDownList>
            </div>
        </div>

        <!-- List View -->
        <div id="listViewContainer" class="table-responsive">

            <asp:GridView ID="gvProjects" runat="server"
                CssClass="table project-table"
                AutoGenerateColumns="false"
                GridLines="None"
                EmptyDataText="No Project Records Found"
                OnRowCommand="gvProjects_RowCommand">

                <Columns>
                    <asp:BoundField DataField="ProjectID" HeaderText="Project ID" />
                    <asp:BoundField DataField="ProjectName" HeaderText="Project Name" />
                    <asp:BoundField DataField="Leader" HeaderText="Leader" />

                   <%-- Team members with employee photos --%>
                    <asp:TemplateField HeaderText="Team">
                        <ItemTemplate>
                            <div class="project-team">
                                <asp:Repeater ID="rptTeamMembers" runat="server"
                                    DataSource='<%# Eval("TeamMembers") %>'>
                                    <ItemTemplate>
                                        <div class="project-team-member">
                                            <img src='<%# ResolveUrl(Convert.ToString(Eval("ProfilePicture"))) %>'
                                                alt="Employee" />
                                            <span><%# Eval("FullName") %></span>
                                        </div>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </div>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:BoundField DataField="Deadline" HeaderText="Deadline"
                        DataFormatString="{0:dd-MM-yyyy}" />

                    <asp:TemplateField HeaderText="Priority">
                        <ItemTemplate>
                            <span class='<%# "priority-badge priority-" + Convert.ToString(Eval("Priority")).ToLower() %>'>
                                <%# Eval("Priority") %>
                            </span>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Status">
                        <ItemTemplate>
                            <span class='<%# "status-badge " + (Convert.ToString(Eval("Status")) == "Completed" ? "status-completed" : Convert.ToString(Eval("Status")) == "In Progress" ? "status-progress" : "status-notstarted") %>'>
                                <%# Eval("Status") %>
                            </span>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Action">
                        <ItemTemplate>
                            <asp:Button ID="btnEdit" runat="server"
                                Text="Edit"
                                CssClass="btn btn-sm btn-outline-warning"
                                CommandName="EditProject"
                                CommandArgument='<%# Eval("ProjectID") %>'
                                CausesValidation="false" />

                            <asp:Button ID="btnDelete" runat="server"
                                Text="Delete"
                                CssClass="btn btn-sm btn-outline-danger"
                                CommandName="DeleteProject"
                                CommandArgument='<%# Eval("ProjectID") %>'
                                OnClientClick="return confirm('Are you sure you want to delete this project?');"
                                CausesValidation="false" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>

        <!-- Grid View -->
        <div id="gridViewContainer" style="display:none;">
            <div class="row g-3">
                <asp:Repeater ID="rptProjects" runat="server">
                    <ItemTemplate>
                        <div class="col-md-6 col-lg-4 col-xl-3">
                            <div class="card project-card-grid h-100">
                                <div class="card-body">
                                    <h5 class="card-title fw-semibold"><%# Eval("ProjectName") %></h5>
                                    <p class="text-muted small"><%# Eval("Description") %></p>
                                    <p><strong>Project ID:</strong> <%# Eval("ProjectID") %></p>
                                    <p><strong>Leader:</strong> <%# Eval("Leader") %></p>

                                    <p><strong>Team:</strong></p>
                                    <div class="project-team mb-3">
                                        <asp:Repeater ID="rptGridTeamMembers" runat="server"
                                            DataSource='<%# Eval("TeamMembers") %>'>
                                            <ItemTemplate>
                                                <div class="project-team-member">
                                                    <img src='<%# ResolveUrl(Convert.ToString(Eval("ProfilePicture"))) %>'
                                                        alt="Employee" />
                                                    <span><%# Eval("FullName") %></span>
                                                </div>
                                            </ItemTemplate>
                                        </asp:Repeater>
                                    </div>

                                    <p><strong>Deadline:</strong> <%# Eval("Deadline", "{0:dd-MM-yyyy}") %></p>
                                    <p><strong>Priority:</strong> <%# Eval("Priority") %></p>
                                    <p><strong>Status:</strong> <%# Eval("Status") %></p>
                                    <p><strong>Tasks:</strong>
                                        <%# Eval("CompletedTasks") %> / <%# Eval("TotalTasks") %>
                                    </p>
                                </div>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </div>

    </div>
</div>

<!-- Add / Edit Project Modal -->
<div class="modal fade" id="addProjectModal" tabindex="-1">
    <div class="modal-dialog modal-lg">
        <div class="modal-content">

            <div class="modal-header">
                <h5 class="modal-title">
                    <asp:Label ID="lblModalTitle" runat="server" Text="Add Project"></asp:Label>
                </h5>
                <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
            </div>

            <div class="modal-body">

                <asp:HiddenField ID="hfProjectID" runat="server" />

                <div class="mb-3">
                    <label>Project Name</label>
                    <asp:TextBox ID="txtProjectName" runat="server"
                        CssClass="form-control" placeholder="Enter project name"></asp:TextBox>
                </div>

                <div class="mb-3">
                    <label>Description</label>
                    <asp:TextBox ID="txtDescription" runat="server"
                        CssClass="form-control" TextMode="MultiLine" Rows="3"
                        placeholder="Enter description"></asp:TextBox>
                </div>

                <div class="row">
                    <div class="col-md-6 mb-3">
                        <label>Project Leader</label>
                        <asp:TextBox ID="txtLeader" runat="server"
                            CssClass="form-control" placeholder="Enter project leader"></asp:TextBox>
                    </div>

                    <!-- MULTI SELECT TEAM MEMBERS -->
                    <div class="col-md-6 mb-3">
                        <label>Team Members</label>

                        <div class="dropdown">
                            <button type="button"
                                class="form-select text-start"
                                data-bs-toggle="dropdown"
                                aria-expanded="false">
                                Select Team Members
                            </button>

                            <div class="dropdown-menu p-3 team-dropdown"
                                onclick="event.stopPropagation();">

                                <asp:CheckBoxList ID="cblTeamMembers"
                                    runat="server"
                                    RepeatLayout="Flow"
                                    RepeatDirection="Vertical"
                                    CssClass="team-checkbox-list">
                                </asp:CheckBoxList>

                            </div>
                        </div>
                    </div>
                </div>

                <div class="row">
                    <div class="col-md-6 mb-3">
                        <label>Deadline</label>
                        <asp:TextBox ID="txtDeadline" runat="server"
                            CssClass="form-control" TextMode="Date"></asp:TextBox>
                    </div>

                    <div class="col-md-6 mb-3">
                        <label>Priority</label>
                        <asp:DropDownList ID="ddlPriority" runat="server" CssClass="form-select">
                            <asp:ListItem Text="Select Priority" Value=""></asp:ListItem>
                            <asp:ListItem Text="High" Value="High"></asp:ListItem>
                            <asp:ListItem Text="Medium" Value="Medium"></asp:ListItem>
                            <asp:ListItem Text="Low" Value="Low"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div>

                <div class="mb-3">
                    <label>Status</label>
                    <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select">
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
                            CssClass="form-control" TextMode="Number" Text="0"></asp:TextBox>
                    </div>

                    <div class="col-md-6 mb-3">
                        <label>Total Tasks</label>
                        <asp:TextBox ID="txtTotalTasks" runat="server"
                            CssClass="form-control" TextMode="Number" Text="0"></asp:TextBox>
                    </div>
                </div>

            </div>

            <div class="modal-footer">
                <button type="button" class="btn btn-secondary"
                    data-bs-dismiss="modal">Close</button>

                <asp:Button ID="btnSaveProject" runat="server"
                    Text="Save Project"
                    CssClass="btn btn-orange"
                    OnClick="btnSaveProject_Click" />
            </div>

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
