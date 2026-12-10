<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/Manager.Master" AutoEventWireup="true" CodeBehind="DepartmentLeaveDetailsM.aspx.cs" Inherits="HRMS.Controller.Manager.DepartmentLeaveDetailsM" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
     <title>Department Leave Details</title>

    <link rel="stylesheet"
        href="https://cdn.datatables.net/1.13.5/css/jquery.dataTables.min.css" />

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <!-- this is also used in leave details of employee -->
       <!-- Page Header and Breadcrumb -->

    <div class="d-md-flex d-block align-items-center justify-content-between page-breadcrumb mb-3">

        <div class="my-auto mb-2">

            <h2 class="mb-1">Leaves</h2>

            <nav>
                <ol class="breadcrumb mb-0">

                    <li class="breadcrumb-item">
                        <a href="index.html">
                            <i class="ti ti-smart-home"></i>
                        </a>
                    </li>

                    <li class="breadcrumb-item">
                        Admin
                    </li>

                    <li class="breadcrumb-item active"
                        aria-current="page">
                        Department Leave Allocation
                    </li>

                </ol>
            </nav>

        </div>


        <!-- Export Dropdown -->

        <div class="d-flex my-xl-auto right-content align-items-center flex-wrap">

            <div class="me-2 mb-2">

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
                                id="exportPdf">

                                <i class="ti ti-file-type-pdf me-1"></i>
                                Export as PDF

                            </a>
                        </li>

                        <li>
                            <a href="javascript:void(0);"
                                class="dropdown-item rounded-1"
                                id="exportExcel">

                                <i class="ti ti-file-type-xls me-1"></i>
                                Export as Excel

                            </a>
                        </li>

                    </ul>

                </div>

            </div>


            <!-- Collapse Header -->

            <div class="head-icons ms-2">

                <a href="javascript:void(0);"
                    data-bs-toggle="tooltip"
                    data-bs-placement="top"
                    data-bs-original-title="Collapse"
                    id="collapse-header">

                    <i class="ti ti-chevrons-up"></i>

                </a>

            </div>

        </div>

    </div>


    <br />


    <!-- Department Leave Details Card -->

    <div class="card">

        <div class="card-header d-flex align-items-center justify-content-between flex-wrap row-gap-3">

            <h5 class="mb-0">Department Leave Details</h5>

        </div>


        <div class="card-body">

            <asp:Label ID="lblMessage"
                runat="server">
            </asp:Label>


            <div class="table-responsive">

                <asp:GridView ID="gvDepartmentLeaves"
                    runat="server"

                    CssClass="table table-bordered table-hover"
                    AutoGenerateColumns="False"
                    DataKeyNames="DepartmentLeavesId"
                    GridLines="Both"
                    ShowHeaderWhenEmpty="True"
                    EmptyDataText="No leave records found."

                    OnRowCommand="gvDepartmentLeaves_RowCommand">


                    <Columns>


                     

                        <asp:TemplateField HeaderText="Department Name">

                            <ItemTemplate>

                               <%# Eval("Name") %>

                            </ItemTemplate>

                        </asp:TemplateField>



                        <asp:TemplateField HeaderText="Leave Type">

                            <ItemTemplate>

                               <%# Eval("LeaveType") %>

                            </ItemTemplate>

                        </asp:TemplateField>


                      

                        <asp:BoundField
                            DataField="LeavesCount"
                            HeaderText="No. of Leaves" />


                       

                        <asp:TemplateField HeaderText="Status">

                            <ItemTemplate>

                                <asp:Label ID="lblStatus"
                                    runat="server"

                                    Text='<%# Eval("Status") %>'

                                    CssClass='<%# Convert.ToString(Eval("Status")) == "Active" ? "badge badge-success d-inline-flex align-items-center badge-xs" : Convert.ToString(Eval("Status")) == "Inactive" ? "badge badge-danger d-inline-flex align-items-center badge-xs" : "badge badge-secondary d-inline-flex align-items-center badge-xs" %>'>

                                </asp:Label>

                            </ItemTemplate>

                        </asp:TemplateField>


                       

                        <asp:TemplateField HeaderText="Action">

                            <ItemTemplate>

                                <asp:LinkButton ID="btnDelete"
                                    runat="server"

                                    CommandName="DeleteLeave"

                                    CommandArgument='<%# Eval("DepartmentLeavesId") %>'

                                    CssClass="text-danger"

                                    OnClientClick="return confirm('Are you sure you want to delete this leave?');">

                                    <i class="ti ti-trash"></i>

                                </asp:LinkButton>

                            </ItemTemplate>

                        </asp:TemplateField>


                    </Columns>

                </asp:GridView>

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


    <!-- DataTables Initialization -->

    <script>

        $(document).ready(function () {

            var table = $('#<%= gvDepartmentLeaves.ClientID %>').DataTable({

                pageLength: 10,

                lengthMenu: [
                    [5, 10, 25, -1],
                    [5, 10, 25, "All"]
                ],

                dom: 'lBfrtip',

                buttons: [

                    {
                        extend: 'pdfHtml5',

                        text: 'Export as PDF',

                        className: 'd-none',

                        title: 'Department Leave Details',

                        customize: function (doc) {

                            doc.content[1].table.widths =
                                ['25%', '25%', '25%', '15%', '10%'];

                        }

                    },

                    {
                        extend: 'excelHtml5',

                        text: 'Export as Excel',

                        className: 'd-none',

                        title: 'Department Leave Details'

                    }

                ]

            });


            // Export PDF

            $('#exportPdf').click(function () {

                table.button('.buttons-pdf').trigger();

            });


            // Export Excel

            $('#exportExcel').click(function () {

                table.button('.buttons-excel').trigger();

            });

        });

</script>


  
</asp:Content>
