<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/User.Master" AutoEventWireup="true" CodeBehind="ViewMyLeaveRequest.aspx.cs" Inherits="HRMS.Controller.ViewMyLeaveRequest" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
      <style>
      #myLeaveRequestsTable th,
      #myLeaveRequestsTable td {
          text-align: center;
          border-right: none !important;
          border-left: none !important;
      }
  </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

     <div class="content">

        <!-- Page Header -->

        <div class="d-md-flex d-block align-items-center justify-content-between page-breadcrumb mb-3">

            <div class="my-auto mb-2">

                <h2 class="mb-1">Leave Requests</h2>

                <nav>
                    <ol class="breadcrumb mb-0">

                        <li class="breadcrumb-item">
                            <a href="index.html">
                                <i class="ti ti-smart-home"></i>
                            </a>
                        </li>

                        <li class="breadcrumb-item">
                            Employee
                        </li>

                        <li class="breadcrumb-item active">
                            Leave Requests
                        </li>

                    </ol>
                </nav>

            </div>


            <!-- Apply Leave Button -->

            <div class="d-flex my-xl-auto right-content align-items-center flex-wrap">

                <div class="mb-2">

                    <asp:HyperLink ID="lnkApplyLeave"
                        runat="server"
                        NavigateUrl="ApplyLeave.aspx"
                        CssClass="btn btn-primary d-flex align-items-center">

                        <i class="ti ti-circle-plus me-2"></i>
                        Apply Leave

                    </asp:HyperLink>

                </div>

                <div class="head-icons ms-2">

                    <a href="javascript:void(0);"
                        data-bs-toggle="tooltip"
                        data-bs-placement="top"
                        title="Collapse"
                        id="collapse-header">

                        <i class="ti ti-chevrons-up"></i>

                    </a>

                </div>

            </div>

        </div>


        <br />


        <!-- Leave Balance Cards -->

        <div class="row">

            <asp:Repeater ID="rptLeaveBalance"
                runat="server">

                <ItemTemplate>

                    <div class="col-xl-3 col-md-6">

                        <div class="card bg-blue-le">

                            <div class="card-body">

                                <div class="d-flex align-items-center justify-content-between">

                                    <div class="text-start">

                                        <p class="mb-1">
                                            <%# Eval("LeaveType") %>
                                        </p>

                                        <h4>
                                            <%# Eval("TotalLeaves") %>
                                        </h4>

                                    </div>

                                    <div class="d-flex">

                                        <div class="flex-shrink-0 me-2">

                                            <span class="avatar avatar-md d-flex">

                                                <i class="ti ti-calendar-event fs-32"></i>

                                            </span>

                                        </div>

                                    </div>

                                </div>

                            </div>

                            <span class="badge bg-info-transparent">

                                Remaining Leaves :
                                <%# Eval("RemainingLeaves") %>

                            </span>

                        </div>

                    </div>

                </ItemTemplate>

            </asp:Repeater>

        </div>


        <br />


        <!-- My Leave Requests Table -->

        <div class="card">

            <div class="card-header d-flex align-items-center justify-content-between flex-wrap row-gap-3">

                <h5 class="mb-0">My Leave Requests</h5>

            </div>


            <div class="card-body">

                <div class="table-responsive">

                    <asp:GridView ID="gvMyLeaveRequests"
                        runat="server"

                        ClientIDMode="Static"
                        CssClass="table table-bordered mt-4"
                        AutoGenerateColumns="False"
                        GridLines="Both"
                        ShowHeaderWhenEmpty="True"
                        EmptyDataText="No records found.">

                        <Columns>

                            

                            <asp:BoundField
                                DataField="LeaveRequestId"
                                HeaderText="Leave ID" />


                            

                            <asp:TemplateField HeaderText="Leave Type">

                                <ItemTemplate>

                                    <%# Eval("MasterLeaveType.LeaveType") %>

                                </ItemTemplate>

                            </asp:TemplateField>


                            

                            <asp:BoundField
                                DataField="StartDate"
                                HeaderText="Start Date"
                                DataFormatString="{0:d}" />



                            <asp:BoundField
                                DataField="EndDate"
                                HeaderText="End Date"
                                DataFormatString="{0:d}" />


                           

                            <asp:BoundField
                                DataField="Reason"
                                HeaderText="Reason" />



                            <asp:BoundField
                                DataField="NumberOfDays"
                                HeaderText="No of Days" />


                          

                            <asp:TemplateField HeaderText="Status">

                                <ItemTemplate>

                                    <asp:Label ID="lblStatus"
                                        runat="server"

                                        Text='<%# GetLeaveStatus(Eval("Status")) %>'

                                        CssClass='<%# GetLeaveStatusClass(Eval("Status")) %>'>

                                    </asp:Label>

                                </ItemTemplate>

                            </asp:TemplateField>

                        </Columns>

                    </asp:GridView>

                </div>

            </div>

        </div>

    </div>


    <!-- jQuery -->

    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>


    <!-- DataTables -->

    <script src="https://cdn.datatables.net/1.13.4/js/jquery.dataTables.min.js"></script>


    <!-- DataTable Initialization -->

    <script>

$(document).ready(function () {

    $('#myLeaveRequestsTable').DataTable({

        paging: true,

        searching: true,

        lengthChange: true,

        pageLength: 5,

        lengthMenu: [5, 10, 25, 50, 100],

        language: {

            lengthMenu: "Row Per Page _MENU_ Entries",

            emptyTable: "No records found."

        }

    });

});

</script>
</asp:Content>
