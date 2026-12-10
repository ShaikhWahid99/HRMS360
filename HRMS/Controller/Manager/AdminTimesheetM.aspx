<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/Manager.Master" AutoEventWireup="true" CodeBehind="AdminTimesheetM.aspx.cs" Inherits="HRMS.Controller.Manager.AdminTimesheetM" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
     <title>Admin Timesheet Management</title>

    <link rel="stylesheet"
        href="https://cdn.datatables.net/1.13.5/css/jquery.dataTables.min.css" />
   
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

   <div class="content">

        <!-- Page Header -->

        <div class="d-md-flex d-block align-items-center justify-content-between page-breadcrumb mb-3">

            <div class="my-auto mb-2">

                <h2 class="mb-1">Admin Timesheet Management</h2>

            </div>


            <!-- Export Dropdown -->

            <div class="d-flex my-xl-auto right-content align-items-center flex-wrap">

                <div class="dropdown">

                    <a href="javascript:void(0);"
                        class="dropdown-toggle btn btn-white d-inline-flex align-items-center"
                        data-bs-toggle="dropdown">

                        <i class="ti ti-file-export me-1"></i>
                        Export

                    </a>

                    <ul class="dropdown-menu dropdown-menu-end p-3">

                        <li>
                            <a href="javascript:void(0);"
                                class="dropdown-item rounded-1"
                                id="exportPdfBtn">

                                <i class="ti ti-file-type-pdf me-1"></i>
                                Export as PDF

                            </a>
                        </li>

                        <li>
                            <a href="javascript:void(0);"
                                class="dropdown-item rounded-1"
                                id="exportExcelBtn">

                                <i class="ti ti-file-type-xls me-1"></i>
                                Export as Excel

                            </a>
                        </li>

                    </ul>

                </div>

            </div>

        </div>


        <!-- Approve and Reject Buttons -->

        <asp:Panel ID="pnlBulkActions" runat="server">

            <div class="d-flex justify-content-between mb-3">

                <div>

                    <asp:Button ID="btnBulkApprove"
                        runat="server"
                        Text="Approve Selected"
                        CssClass="btn btn-success me-2"
                        OnClick="btnBulkApprove_Click"
                        OnClientClick="return confirm('Approve selected timesheets?');" />

                    <asp:Button ID="btnBulkReject"
                        runat="server"
                        Text="Reject Selected"
                        CssClass="btn btn-danger"
                        OnClick="btnBulkReject_Click"
                        OnClientClick="return confirm('Reject selected timesheets?');" />

                </div>

            </div>

        </asp:Panel>


        <!-- Timesheet Card -->

        <div class="card">

            <div class="card-header d-flex align-items-center justify-content-between flex-wrap row-gap-3">

                <h5>Timesheet</h5>

                <div class="d-flex my-xl-auto right-content align-items-center flex-wrap row-gap-3">

                    <div class="card-body d-flex flex-wrap gap-3 align-items-center">

                        <!-- Search Project -->

                        <input type="text"
                            class="form-control w-auto"
                            id="adminSearchInput"
                            placeholder="Search by Project Name" />


                        <!-- Status Filter -->

                        <select id="adminStatusFilter"
                            class="form-control w-auto">

                            <option value="">All Status</option>

                            <option value="Pending Approval">Pending Approval</option>

                            <option value="Approved">Approved</option>

                            <option value="Rejected">Rejected</option>

                        </select>


                        <!-- Project Filter -->

                        <asp:DropDownList ID="ddlProjectFilter"
                            runat="server"
                            ClientIDMode="Static"
                            CssClass="form-control w-auto">

                            <asp:ListItem Value="">Projects</asp:ListItem>

                        </asp:DropDownList>

                    </div>

                </div>

            </div>


            <div class="card-body p-3">


                <!-- Entries Per Page -->

                <div class="row mb-3">

                    <div class="col-md-6">

                        <label class="d-flex align-items-center">

                            <span class="me-2">Show</span>

                            <select id="entriesPerPage"
                                class="form-select d-inline-block w-auto">

                                <option value="5" selected>5</option>

                                <option value="10">10</option>

                                <option value="25">25</option>

                                <option value="50">50</option>

                            </select>

                            <span class="ms-2">entries</span>

                        </label>

                    </div>

                </div>


                <!-- Timesheet Table -->

                <div class="table-responsive">

                    <asp:GridView ID="gvTimesheet"
                        runat="server"

                        CssClass="table table-bordered table-hover"
                        AutoGenerateColumns="False"
                        DataKeyNames="TimesheetId"
                        GridLines="Both"
                        ShowHeaderWhenEmpty="True"
                        EmptyDataText="No Timesheet Records Found">

                        <Columns>


                          

                            <asp:TemplateField>

                                <HeaderTemplate>

                                    <input type="checkbox"
                                        id="adminSelectAll" />

                                </HeaderTemplate>

                                <ItemTemplate>

                                    <asp:CheckBox ID="chkSelect"
                                        runat="server"
                                        CssClass="adminRowCheckbox" />

                                </ItemTemplate>

                            </asp:TemplateField>


                          

                            <asp:TemplateField HeaderText="Employee">

                                <ItemTemplate>

                                    <div class="d-flex align-items-center file-name-icon">

                                        <a href="#"
                                            class="avatar avatar-md border avatar-rounded">

                                            <img src='<%# GetProfilePicture(Eval("ProfilePicture")) %>'
                                                class="img-fluid"
                                                alt="User Image" />

                                        </a>

                                        <div class="ms-2">

                                            <h6 class="fw-medium">

                                                <a href="#">

                                                    <%# GetEmployeeName(Eval("FirstName"), Eval("LastName")) %>

                                                </a>

                                            </h6>

                                        </div>

                                    </div>

                                </ItemTemplate>

                            </asp:TemplateField>


                         

                            <asp:BoundField
                                DataField="Date"
                                HeaderText="Created At"
                                DataFormatString="{0:d}" />


                       

                            <asp:TemplateField HeaderText="Project">

                                <ItemTemplate>

                                    <%# Eval("ProjectName") == null ? "N/A" : Eval("ProjectName") %>

                                </ItemTemplate>

                            </asp:TemplateField>



                            <asp:BoundField
                                DataField="WorkHours"
                                HeaderText="Worked Hours" />


                        

                            <asp:TemplateField HeaderText="Status">

                                <ItemTemplate>

                                    <asp:Label ID="lblStatus"
                                        runat="server"

                                        Text='<%# Eval("Status") %>'

                                        CssClass='<%# GetStatusClass(Eval("Status")) %>'>

                                    </asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>


                        </Columns>

                    </asp:GridView>

                </div>


                <!-- Pagination -->

                <nav>

                    <ul class="pagination justify-content-end mt-3 me-3 mb-3"
                        id="adminPagination">

                    </ul>

                </nav>


            </div>

        </div>

    </div>


    <!-- JavaScript Libraries -->

    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>

    <script src="https://cdn.datatables.net/1.13.5/js/jquery.dataTables.min.js"></script>

    <script src="https://cdn.datatables.net/buttons/2.3.6/js/dataTables.buttons.min.js"></script>

    <script src="https://cdnjs.cloudflare.com/ajax/libs/jszip/3.1.3/jszip.min.js"></script>

    <script src="https://cdnjs.cloudflare.com/ajax/libs/pdfmake/0.1.53/pdfmake.min.js"></script>

    <script src="https://cdnjs.cloudflare.com/ajax/libs/pdfmake/0.1.53/vfs_fonts.js"></script>

    <script src="https://cdn.datatables.net/buttons/2.3.6/js/buttons.html5.min.js"></script>


    <!-- Admin Timesheet JavaScript -->

    <script>

        $(document).ready(function () {

            var table = $('#<%= gvTimesheet.ClientID %>').DataTable({

                pageLength: 5,

                lengthMenu: [
                    [5, 10, 25, 50],
                    [5, 10, 25, 50]
                ],

                dom: 'rtip',

                buttons: [

                    {
                        extend: 'pdfHtml5',
                        title: 'Admin Timesheet Management',
                        className: 'd-none'
                    },

                    {
                        extend: 'excelHtml5',
                        title: 'Admin Timesheet Management',
                        className: 'd-none'
                    }

                ]

            });


            // Entries Per Page

            $('#entriesPerPage').on('change', function () {

                table.page.len($(this).val()).draw();

            });


            // Search by Project Name

            $('#adminSearchInput').on('keyup', function () {

                table.column(3).search(this.value).draw();

            });


            // Filter by Status

            $('#adminStatusFilter').on('change', function () {

                table.column(5).search(this.value).draw();

            });


            // Filter by Project

            //$('#ddlProjectFilter').on('change', function () {

            //    table.column(3).search(this.value).draw();

            //});
            $('#ddlProjectFilter').on('change', function () {

                var projectName = $(this).find('option:selected').text();

                if ($(this).val() === '') {
                    projectName = '';
                }

                table.column(3).search(projectName).draw();

            });


            // Select All

            $('#adminSelectAll').on('change', function () {

                var checked = $(this).prop('checked');

                $('#<%= gvTimesheet.ClientID %> .adminRowCheckbox input')
                    .prop('checked', checked);

            });


            // Export PDF

            $('#exportPdfBtn').click(function () {

                table.button('.buttons-pdf').trigger();

            });


            // Export Excel

            $('#exportExcelBtn').click(function () {

                table.button('.buttons-excel').trigger();

            });

        });

    </script>
</asp:Content>
