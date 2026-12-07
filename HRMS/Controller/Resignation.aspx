
<%@ Page Title="Resignation" Language="C#"
    MasterPageFile="~/Controller/Admin.Master"
    AutoEventWireup="true"
    CodeBehind="resignation.aspx.cs"
    Inherits="HRMS.Controller.Resignation" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        #resignationTable td a {
            color: #333;
            font-size: 16px;
            cursor: pointer;
            text-decoration: none;
            margin: 0 8px;
        }

        #resignationTable td a:hover {
            color: #0d6efd;
        }

        #resignationTable td.actions-column {
            text-align: center;
            white-space: nowrap;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <!-- Page Heading -->
    <div class="d-md-flex d-block align-items-center justify-content-between page-breadcrumb mb-3">
        <div class="my-auto mb-2">
            <h2 class="mb-1">Resignation</h2>

            <nav>
                <ol class="breadcrumb mb-0">
                    <li class="breadcrumb-item">
                        <a href="AdminHome.aspx">
                            <i class="ti ti-smart-home"></i>
                        </a>
                    </li>
                    <li class="breadcrumb-item">Performance</li>
                    <li class="breadcrumb-item active">Resignation</li>
                </ol>
            </nav>
        </div>

        <div class="d-flex my-xl-auto right-content align-items-center flex-wrap">
            <div class="mb-2">
                <a href="AddResignation.aspx"
                   class="btn btn-primary d-flex align-items-center">
                    <i class="ti ti-circle-plus me-2"></i>
                    Add Resignation
                </a>
            </div>

            <div class="head-icons ms-2">
                <a href="javascript:void(0);"
                   data-bs-toggle="tooltip"
                   title="Collapse"
                   id="collapse-header">
                    <i class="ti ti-chevrons-up"></i>
                </a>
            </div>
        </div>
    </div>

    <!-- Resignation List -->
    <div class="card">
        <div class="card-header d-flex align-items-center justify-content-between flex-wrap">
            <h5>Resignation List</h5>

            <div class="d-flex align-items-center">

                <!-- Sort By -->
                <div class="dropdown me-2">
                    <a href="#"
                       class="dropdown-toggle btn btn-white fs-12"
                       data-bs-toggle="dropdown">
                        <span class="fs-12 me-1">Sort By:</span>
                        Ascending/Descending
                    </a>

                    <ul class="dropdown-menu dropdown-menu-end p-3">
                        <li>
                            <a href="#" class="dropdown-item">Ascending</a>
                        </li>
                        <li>
                            <a href="#" class="dropdown-item">Descending</a>
                        </li>
                    </ul>
                </div>

                <!-- Filter By Date -->
                <div class="dropdown">
                    <a href="#"
                       class="dropdown-toggle btn btn-white fs-12"
                       data-bs-toggle="dropdown">
                        <span class="fs-12 me-1">Filter By Date:</span>
                        Select Range
                    </a>

                    <ul class="dropdown-menu dropdown-menu-end p-3">
                        <li><a href="#" class="dropdown-item">Today</a></li>
                        <li><a href="#" class="dropdown-item">Last Week</a></li>
                        <li><a href="#" class="dropdown-item">Last Month</a></li>
                        <li><a href="#" class="dropdown-item">Last Year</a></li>
                        <li><a href="#" class="dropdown-item">All</a></li>
                    </ul>
                </div>
            </div>
        </div>

        <!-- Table -->
        <div class="card-body">
            <table class="table" id="resignationTable">
                <thead>
                    <tr>
                        <th>Resigning Employee</th>
                        <th>Department</th>
                        <th>Reason</th>
                        <th>Notice Date</th>
                        <th>Resignation Date</th>
                        <th class="text-center">Actions</th>
                    </tr>
                </thead>

                <tbody>
                    <asp:Repeater ID="rptResignations"
                        runat="server"
                        OnItemCommand="rptResignations_ItemCommand">

                        <ItemTemplate>
                            <tr>
                                <td>
                                  <div style="display:flex; align-items:center; gap:10px;">

                                      <img src='<%# GetProfilePicture(Eval("ProfilePicture")) %>'
                                              style="width:40px;
                                                     height:40px;
                                                     border-radius:50%;
                                                     object-fit:cover;
                                                     object-position:center;
                                                     display:block;" />

                                                     <span><%# Eval("EmployeeName") %></span>

                                     </div>
                                  </td>

                                <td><%# Eval("DepartmentName") %></td>
                                <td><%# Eval("Reason") %></td>

                                <td>
                                    <%# Eval("NoticeDate", "{0:yyyy-MM-dd}") %>
                                </td>

                                <td>
                                    <%# Eval("ResignDate", "{0:yyyy-MM-dd}") %>
                                </td>

                                <td class="actions-column">

                                    <!-- Edit -->
                                    <asp:LinkButton ID="btnEdit"
                                        runat="server"
                                        CommandName="EditResignation"
                                        CommandArgument='<%# Eval("ResignationId") %>'
                                        ToolTip="Edit">
                                        <i class="ti ti-edit"></i>
                                    </asp:LinkButton>

                                    <!-- Delete -->
                                    <asp:LinkButton ID="btnDelete"
                                        runat="server"
                                        CommandName="DeleteResignation"
                                        CommandArgument='<%# Eval("ResignationId") %>'
                                        OnClientClick="return confirm('Are you sure you want to delete this resignation?');"
                                        ToolTip="Delete">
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

    <!-- Edit Resignation Popup -->
    <div class="modal fade"
         id="editResignationModal"
         tabindex="-1"
         aria-labelledby="editResignationModalLabel"
         aria-hidden="true">

        <div class="modal-dialog">
            <div class="modal-content">

                <!-- Modal Header -->
                <div class="modal-header">
                    <h5 class="modal-title" id="editResignationModalLabel">
                        Edit Resignation
                    </h5>

                    <button type="button"
                        class="btn-close"
                        data-bs-dismiss="modal"
                        aria-label="Close">
                    </button>
                </div>

                <!-- Modal Body -->
                <div class="modal-body">

                    <asp:HiddenField ID="hfEditResignationId" runat="server" />

                    <asp:HiddenField ID="hfEditDepartmentId" runat="server" />

                    <!-- Employee -->
                    <div class="form-group mb-3">
                        <label>Resigning Employee</label>

                        <asp:DropDownList ID="ddlEditUser"
                            runat="server"
                            CssClass="form-control">
                        </asp:DropDownList>
                    </div>

                    <!-- Notice Date -->
                    <div class="form-group mb-3">
                        <label>Notice Date</label>

                        <asp:TextBox ID="txtEditNoticeDate"
                            runat="server"
                            CssClass="form-control"
                            TextMode="Date">
                        </asp:TextBox>
                    </div>

                    <!-- Resignation Date -->
                    <div class="form-group mb-3">
                        <label>Resignation Date</label>

                        <asp:TextBox ID="txtEditResignDate"
                            runat="server"
                            CssClass="form-control"
                            TextMode="Date">
                        </asp:TextBox>
                    </div>

                    <!-- Reason -->
                    <div class="form-group mb-3">
                        <label>Reason</label>

                        <asp:TextBox ID="txtEditReason"
                            runat="server"
                            CssClass="form-control"
                            TextMode="MultiLine"
                            Rows="3">
                        </asp:TextBox>
                    </div>

                </div>

                <!-- Modal Footer -->
                <div class="modal-footer">
                    <button type="button"
                        class="btn btn-secondary"
                        data-bs-dismiss="modal">
                        Cancel
                    </button>

                    <asp:Button ID="btnSaveResignationChanges"
                        runat="server"
                        Text="Save"
                        CssClass="btn btn-primary"
                        OnClick="btnSaveResignationChanges_Click" />
                </div>

            </div>
        </div>
    </div>

    <!-- DataTable Script -->
    <script type="text/javascript">
window.addEventListener('load', function () {
    // @ts-ignore
    var jq = window.jQuery;

    if (jq && jq.fn && jq.fn.DataTable) {
        if (!jq.fn.DataTable.isDataTable('#resignationTable')) {
            jq('#resignationTable').DataTable({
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
