<%@ Page Title="Termination"
    Language="C#"
    MasterPageFile="~/Controller/Admin.Master"
    AutoEventWireup="true"
    CodeBehind="Termination.aspx.cs"
    Inherits="HRMS.Controller.Termination" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="head"
    runat="server">
</asp:Content>

<asp:Content ID="Content2"
    ContentPlaceHolderID="ContentPlaceHolder1"
    runat="server">

    <!-- Page Header -->
    <div class="d-md-flex d-block align-items-center justify-content-between page-breadcrumb mb-3">
        <div class="my-auto mb-2">
            <h2 class="mb-1">Termination</h2>

            <nav>
                <ol class="breadcrumb mb-0">
                    <li class="breadcrumb-item">
                        <a href="#"><i class="ti ti-smart-home"></i></a>
                    </li>
                    <li class="breadcrumb-item">Performance</li>
                    <li class="breadcrumb-item active">Termination</li>
                </ol>
            </nav>
        </div>

        <div class="d-flex align-items-center">
            <button type="button"
                class="btn btn-primary d-flex align-items-center"
                data-bs-toggle="modal"
                data-bs-target="#addTerminationModal">

                <i class="ti ti-circle-plus me-2"></i>
                Add Termination

           
            </button>
        </div>
    </div>

    <!-- Termination List -->
    <div class="card">

        <div class="card-header d-flex align-items-center justify-content-between flex-wrap">
            <h5>Termination List</h5>

            <div class="d-flex align-items-center">

                <!-- Sort -->
                <div class="dropdown me-2">
                    <a href="#" class="dropdown-toggle btn btn-white fs-12"
                        data-bs-toggle="dropdown">Sort By: Ascending/Descending
                    </a>

                    <ul class="dropdown-menu dropdown-menu-end p-3">
                        <li>
                            <a href="#" class="dropdown-item sort-option" data-sort="asc">Ascending
                            </a>
                        </li>
                        <li>
                            <a href="#" class="dropdown-item sort-option" data-sort="desc">Descending
                            </a>
                        </li>
                    </ul>
                </div>

                <!-- Date Filter -->
                <div>
                    <select id="dateFilter" class="form-select">
                        <option value="all">All Records</option>
                        <option value="today">Today</option>
                        <option value="tomorrow">Tomorrow</option>
                        <option value="last7days">Last 7 Days</option>
                        <option value="lastmonth">Last Month</option>
                    </select>
                </div>

            </div>
        </div>

        <!-- Table -->
        <div class="card-body">
            <div class="table-responsive">

                <table class="table" id="terminationTable">
                    <thead>
                        <tr>
                            <th>Employee Name</th>
                            <th>Termination Type</th>
                            <th>Notice Date</th>
                            <th>Resign Date</th>
                            <th>Reason</th>
                            <th>Action</th>
                        </tr>
                    </thead>

                    <tbody id="terminationTableBody">

                        <asp:Repeater ID="rptTerminations"
                            runat="server"
                            OnItemCommand="rptTerminations_ItemCommand">

                            <ItemTemplate>
                                <tr>

                                    <!-- Employee Name -->
                                    <td>
                                        <div class="d-flex align-items-center">

                                            <img src='<%# GetProfilePicture(Eval("ProfilePicture")) %>'
                                                style="width: 40px; height: 40px; border-radius: 50%; object-fit: cover;"
                                                class="me-2" />

                                            <%#: Eval("EmployeeName") %>
                                        </div>
                                    </td>

                                    <!-- Termination Type -->
                                    <td>
                                        <%#: Eval("TerminationType") %>
                                    </td>

                                    <!-- Notice Date -->
                                    <td>
                                        <%# Eval("NoticeDate", "{0:dd-MM-yyyy}") %>
                                    </td>

                                    <!-- Resign Date -->
                                    <td>
                                        <%# Eval("ResignDate", "{0:dd-MM-yyyy}") %>
                                    </td>

                                    <!-- Reason -->
                                    <td>
                                        <%#: Eval("Reason") %>
                                    </td>

                                    <!-- Action -->
                                    <td>

                                        <!-- Edit Icon -->
                                        <asp:LinkButton ID="btnEditTermination"
                                            runat="server"
                                            CommandName="EditTermination"
                                            CommandArgument='<%# Eval("TerminationId") %>'
                                            CausesValidation="false"
                                            CssClass="me-2"
                                            Style="color: #333;"
                                            ToolTip="Edit">

                                   <i class="ti ti-edit"></i>

                                        </asp:LinkButton>

                                        <!-- Delete Icon -->
                                        <asp:LinkButton ID="btnDeleteTermination"
                                            runat="server"
                                            CommandName="DeleteTermination"
                                            CommandArgument='<%# Eval("TerminationId") %>'
                                            CausesValidation="false"
                                            CssClass="text-dark"
                                            ToolTip="Delete"
                                            OnClientClick="return confirm('Are you sure you want to delete this termination?');">

                                   <i class="ti ti-trash"></i>

                                        </asp:LinkButton>

                                    </td>

                                </tr>
                            </ItemTemplate>

                        </asp:Repeater>

                    </tbody>
                </table>

            </div>
        </div>

    </div>

    <!-- Add Termination Modal -->
    <div class="modal fade" id="addTerminationModal"
        tabindex="-1" aria-hidden="true">

        <div class="modal-dialog modal-lg">
            <div class="modal-content">

                <div class="modal-header">
                    <h5 class="modal-title">Add Termination</h5>

                    <button type="button" class="btn-close"
                        data-bs-dismiss="modal">
                    </button>
                </div>

                <div class="modal-body">
                    <div id="addTerminationPartial">

                        <div class="mb-3">
                            <label class="form-label">Employee</label>

                            <asp:DropDownList ID="ddlEmployee"
                                runat="server"
                                CssClass="form-select">
                                <asp:ListItem Value="">Select Employee</asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <div class="mb-3">
                            <label class="form-label">Termination Type</label>

                            <asp:DropDownList ID="ddlTerminationType"
                                runat="server"
                                CssClass="form-select">
                                <asp:ListItem Value="">Select Termination Type</asp:ListItem>
                                <asp:ListItem Value="Retirement">Retirement</asp:ListItem>
                                <asp:ListItem Value="Lack of Skills">Lack of Skills</asp:ListItem>
                                <asp:ListItem Value="Insubordination">Insubordination</asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <div class="mb-3">
                            <label class="form-label">Notice Date</label>
                            <asp:TextBox ID="txtNoticeDate"
                                runat="server"
                                TextMode="Date"
                                CssClass="form-control" />
                        </div>

                        <div class="mb-3">
                            <label class="form-label">Resign Date</label>
                            <asp:TextBox ID="txtResignDate"
                                runat="server"
                                TextMode="Date"
                                CssClass="form-control" />
                        </div>

                        <div class="mb-3">
                            <label class="form-label">Reason</label>
                            <asp:TextBox ID="txtReason"
                                runat="server"
                                TextMode="MultiLine"
                                MaxLength="500"
                                CssClass="form-control" />
                        </div>

                        <asp:Button ID="btnAddTermination"
                            runat="server"
                            Text="Submit"
                            CssClass="btn btn-primary"
                            OnClick="btnAddTermination_Click" />

                    </div>
                </div>

            </div>
        </div>
    </div>

    <!-- Edit Termination Modal -->
    <div class="modal fade" id="editTerminationModal"
        tabindex="-1" aria-hidden="true">

        <div class="modal-dialog modal-lg">
            <div class="modal-content">

                <div class="modal-header">
                    <h5 class="modal-title">Edit Termination</h5>

                    <button type="button" class="btn-close"
                        data-bs-dismiss="modal">
                    </button>
                </div>

                <div class="modal-body">
                    <div id="editTerminationPartial">

                        <asp:HiddenField ID="hfTerminationId" runat="server" />

                        <div class="mb-3">
                            <label class="form-label">Employee</label>
                            <asp:DropDownList ID="ddlEditEmployee"
                                runat="server"
                                CssClass="form-select">
                            </asp:DropDownList>
                        </div>

                        <div class="mb-3">
                            <label class="form-label">Termination Type</label>
                            <asp:DropDownList ID="ddlEditTerminationType"
                                runat="server"
                                CssClass="form-select">
                                <asp:ListItem Value="">Select Termination Type</asp:ListItem>
                                <asp:ListItem Value="Retirement">Retirement</asp:ListItem>
                                <asp:ListItem Value="Lack of Skills">Lack of Skills</asp:ListItem>
                                <asp:ListItem Value="Insubordination">Insubordination</asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <div class="mb-3">
                            <label class="form-label">Notice Date</label>
                            <asp:TextBox ID="txtEditNoticeDate"
                                runat="server"
                                TextMode="Date"
                                CssClass="form-control" />
                        </div>

                        <div class="mb-3">
                            <label class="form-label">Resign Date</label>
                            <asp:TextBox ID="txtEditResignDate"
                                runat="server"
                                TextMode="Date"
                                CssClass="form-control" />
                        </div>

                        <div class="mb-3">
                            <label class="form-label">Reason</label>
                            <asp:TextBox ID="txtEditReason"
                                runat="server"
                                TextMode="MultiLine"
                                MaxLength="500"
                                CssClass="form-control" />
                        </div>

                        <asp:Button ID="btnUpdateTermination"
                            runat="server"
                            Text="Update"
                            CssClass="btn btn-primary"
                            OnClick="btnUpdateTermination_Click" />

                    </div>
                </div>

            </div>
        </div>
    </div>

    <!-- DataTable -->
    <script>
window.addEventListener('load', function () {

    // @ts-ignore
    var jq = window.jQuery;

    if (jq && jq.fn && jq.fn.DataTable) {

        if (!jq.fn.DataTable.isDataTable('#terminationTable')) {

            jq('#terminationTable').DataTable({
                paging: true,
                searching: true,
                ordering: true,
                lengthChange: true,
                pageLength: 10,
                language: {
                    lengthMenu: "Show _MENU_ entries"
                }
            });

        }
    }
});
</script>

</asp:Content>


