<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/User.Master" AutoEventWireup="true" CodeBehind="SelectPayslipMonth.aspx.cs" Inherits="HRMS.Controller.Employee.SelectPayslipMonth" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
      <title>Select Payslip Month</title>

    <link href="https://cdn.datatables.net/1.13.5/css/jquery.dataTables.min.css" rel="stylesheet" />

</asp:Content>



<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    
<div class="content">

    <!-- Breadcrumb -->

    <div class="d-flex justify-content-between align-items-center page-breadcrumb mb-3">

        <div>
            <h2 class="mb-1">Select Payslip Month</h2>

            <nav>
                <ol class="breadcrumb mb-0">

                    <li class="breadcrumb-item">
                        <a href="index.html">Home</a>
                    </li>

                    <li class="breadcrumb-item">
                        HR
                    </li>

                    <li class="breadcrumb-item active">
                        Employee Salary
                    </li>

                </ol>
            </nav>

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


    <!-- Payslip Card -->

    <div class="card">

        <div class="card-header d-flex justify-content-between align-items-center flex-wrap">

            <h5>Payslip</h5>

            <div class="d-flex align-items-center flex-wrap gap-2">

                <!-- Month Filter -->

                <asp:DropDownList ID="filterMonth"
                    runat="server"
                    CssClass="form-control w-auto">

                    <asp:ListItem Value="">Select Month</asp:ListItem>
                    <asp:ListItem Value="January">January</asp:ListItem>
                    <asp:ListItem Value="February">February</asp:ListItem>
                    <asp:ListItem Value="March">March</asp:ListItem>
                    <asp:ListItem Value="April">April</asp:ListItem>
                    <asp:ListItem Value="May">May</asp:ListItem>
                    <asp:ListItem Value="June">June</asp:ListItem>
                    <asp:ListItem Value="July">July</asp:ListItem>
                    <asp:ListItem Value="August">August</asp:ListItem>
                    <asp:ListItem Value="September">September</asp:ListItem>
                    <asp:ListItem Value="October">October</asp:ListItem>
                    <asp:ListItem Value="November">November</asp:ListItem>
                    <asp:ListItem Value="December">December</asp:ListItem>

                </asp:DropDownList>


                <!-- Year Filter -->

                <asp:DropDownList ID="filterYear"
                    runat="server"
                    CssClass="form-control w-auto">
                    <asp:ListItem Value="">Select Year</asp:ListItem>
                </asp:DropDownList>


                <!-- Apply Filter -->

                <asp:Button ID="applyFiltersBtn"
                    runat="server"
                    Text="Apply Filters"
                    CssClass="btn btn-primary"
                    OnClick="applyFiltersBtn_Click" />

            </div>

        </div>


        <!-- Payslip Table -->

        <div class="card-body">

            <div class="table-responsive">
                  <!-- Month / Year line 130-->
                <!-- View Payslip  line 145-->
                 <!-- Download Payslip 163 -->

                <asp:GridView ID="gvPayslip"
                    runat="server"
                    AutoGenerateColumns="False"
                    CssClass="table table-bordered table-striped"
                    GridLines="None"
                    Width="100%"
                    DataKeyNames="PayslipPath"
                    EmptyDataText="No payslips available.">

                    <Columns>

                        <asp:TemplateField HeaderText="Month / Year">

                            <ItemTemplate>

                                <%# Eval("Month") %>
                                /
                                <%# Eval("Year") %>

                            </ItemTemplate>

                        </asp:TemplateField>


                        

                        <asp:TemplateField HeaderText="View Payslip">

                            <ItemTemplate>

                                <asp:HyperLink ID="lnkView"
                                    runat="server"
                                    NavigateUrl='<%# "GeneratePayslip.aspx?month=" + Server.UrlEncode(Convert.ToString(Eval("Month"))) + "&year=" + Server.UrlEncode(Convert.ToString(Eval("Year"))) %>'>

                                    <i class="bi bi-eye"></i>

                                </asp:HyperLink>

                            </ItemTemplate>

                        </asp:TemplateField>


                        <asp:TemplateField HeaderText="Download Payslip">

                            <ItemTemplate>

                                <asp:HyperLink ID="lnkDownload"
                                    runat="server"
                                    NavigateUrl='<%# "DownloadPayslip.aspx?payslipPath=" + Server.UrlEncode(Convert.ToString(Eval("PayslipPath"))) %>'>

                                    <i class="ti ti-download"></i>

                                </asp:HyperLink>

                            </ItemTemplate>

                        </asp:TemplateField>

                    </Columns>

                </asp:GridView>

            </div>

        </div>


        <!-- Footer -->

        <div class="footer d-sm-flex justify-content-between border-top bg-white p-3">

            <p class="mb-0">2014 - 2025 © SmartHR.</p>

            <p>
                Designed &amp; Developed By
                <a href="javascript:void(0);" class="text-primary">Dreams</a>
            </p>

        </div>

    </div>

</div>


<script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>

<script src="https://cdn.datatables.net/1.13.5/js/jquery.dataTables.min.js"></script>


<script>

    $(document).ready(function () {

        if ($('#<%= gvPayslip.ClientID %> tr').length > 1) {

            $('#<%= gvPayslip.ClientID %>').DataTable({

                pageLength: 10,

                lengthMenu: [
                    [5, 10, 25, -1],
                    [5, 10, 25, "All"]
                ],

                language: {
                    lengthMenu: "Show _MENU_ entries per page",

                    paginate: {
                        first: "First",
                        last: "Last",
                        next: "Next",
                        previous: "Previous"
                    }
                }

            });

        }

    });

</script>
</asp:Content>
