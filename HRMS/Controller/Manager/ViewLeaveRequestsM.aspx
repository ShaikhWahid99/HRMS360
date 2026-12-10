<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/Manager.Master" AutoEventWireup="true" CodeBehind="ViewLeaveRequestsM.aspx.cs" Inherits="HRMS.Controller.Manager.ViewLeaveRequestsM" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

 <title>View Leave Requests</title>

    <link rel="stylesheet"
        href="https://cdn.datatables.net/1.13.5/css/jquery.dataTables.min.css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">


    
<div class="card">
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
                     Manager
                 </li>

                 <li class="breadcrumb-item active"
                     aria-current="page">
                     View Leave Request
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


    <div class="card-header d-flex align-items-center justify-content-between flex-wrap gap-3">


        <h5 class="mb-0">Leave List</h5>

        <asp:DropDownList ID="ddlLeaveType" runat="server"
            CssClass="form-select"
            Style="width: 180px;"
             AutoPostBack="true"
    OnSelectedIndexChanged="ddlLeaveType_SelectedIndexChanged">
        </asp:DropDownList>

       <div class="d-flex gap-2">

    <asp:DropDownList ID="ddlStartDateSortBy" runat="server"
        CssClass="form-select"
        Style="width: 180px;"
        AutoPostBack="true"
        OnSelectedIndexChanged="ddlStartDateSortBy_SelectedIndexChanged">

        <asp:ListItem Text="Filters" Value=""></asp:ListItem>
        <asp:ListItem Text="Last 7 Days" Value="last7days"></asp:ListItem>
        <asp:ListItem Text="Last Month" Value="lastMonth"></asp:ListItem>
        <asp:ListItem Text="Today" Value="today"></asp:ListItem>
        <asp:ListItem Text="This Year" Value="thisYear"></asp:ListItem>
        <asp:ListItem Text="Yesterday" Value="yesterday"></asp:ListItem>

    </asp:DropDownList>


    <asp:DropDownList ID="ddlStartDate" runat="server"
        CssClass="form-select"
        Style="width: 180px;"
        AutoPostBack="true"
        OnSelectedIndexChanged="ddlStartDate_SelectedIndexChanged">

        <asp:ListItem Text="Sort By" Value=""></asp:ListItem>
        <asp:ListItem Text="Ascending" Value="ascending"></asp:ListItem>
        <asp:ListItem Text="Descending" Value="descending"></asp:ListItem>

    </asp:DropDownList>

</div>

    </div>

    <div class="card-body">

        <div class="table-responsive">

            <asp:GridView ID="gvLeaveRequests" runat="server"
                CssClass="table table-bordered table-hover w-100"
                AutoGenerateColumns="False"
                DataKeyNames="LeaveRequestId"
                GridLines="Both"
                ShowHeaderWhenEmpty="True"
                OnRowCommand="gvLeaveRequests_RowCommand"
                EmptyDataText="No Leave Requests Found">

                <HeaderStyle BackColor="#E9ECEF"
                    ForeColor="#212529"
                    Font-Bold="True" />

                <Columns>

                    <asp:BoundField DataField="LeaveRequestId"
                        HeaderText="Leave ID" />

                    <asp:BoundField DataField="LeaveType"
                        HeaderText="Leave Type" />

                    <asp:BoundField DataField="EmployeeName"
                        HeaderText="Employees" />

                    <asp:BoundField DataField="ApprovedBy"
                        HeaderText="Approved By" />

                    <asp:BoundField DataField="StartDate"
                        HeaderText="Start Date"
                        DataFormatString="{0:M/d/yyyy}" />

                    <asp:BoundField DataField="EndDate"
                        HeaderText="End Date"
                        DataFormatString="{0:M/d/yyyy}" />

                    <asp:BoundField DataField="Reason"
                        HeaderText="Reason"
                        NullDisplayText="nil" />

                    <asp:BoundField DataField="NumberOfDays"
                        HeaderText="No of Days" />

                    <asp:TemplateField HeaderText="Status">

                        <ItemTemplate>

                            <asp:Label ID="lblStatus" runat="server"
                                Text='<%# Eval("Status") %>'
                                CssClass='<%# Eval("Status").ToString() == "Approved" ? "badge bg-success" : Eval("Status").ToString() == "Pending" ? "badge bg-warning text-dark" : "badge bg-danger" %>' />

                        </ItemTemplate>

                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Action">

                        <ItemTemplate>

                            <asp:Button ID="btnApprove" runat="server"
                                Text="Approve"
                                CssClass="btn btn-sm btn-success"
                                CommandName="ApproveLeave"
                                CommandArgument='<%# Container.DataItemIndex %>'
                                Visible='<%# Eval("Status").ToString() != "Processed" %>' />

                            <asp:Button ID="btnReject" runat="server"
                                Text="Reject"
                                CssClass="btn btn-sm btn-danger"
                                CommandName="RejectLeave"
                                CommandArgument='<%# Container.DataItemIndex %>'
                                Visible='<%# Eval("Status").ToString() != "Processed" %>' />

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


    <!-- Your DataTables JavaScript -->

    <script>


    $(document).ready(function () {

    var table = $('#<%= gvLeaveRequests.ClientID %>').DataTable({
        pageLength: 10,
        lengthMenu: [[5, 10, 25, -1], [5, 10, 25, "All"]],
        dom: 'lBfrtip',
        buttons: [
            {
                extend: 'pdfHtml5',
                title: 'Leave Request Details',
                className: 'd-none'
            },
            {
                extend: 'excelHtml5',
                title: 'Leave Request Details',
                className: 'd-none'
            }
        ]
    });

    $('#exportPdf').click(function () {
        table.button('.buttons-pdf').trigger();
    });

    $('#exportExcel').click(function () {
        table.button('.buttons-excel').trigger();
    });

});

</script>
</asp:Content>
