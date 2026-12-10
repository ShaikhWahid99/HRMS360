<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="TransactionHistoryA.aspx.cs" Inherits="HRMS.Controller.Admin.TransactionHistoryA" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <title>Transaction HistoryA</title>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

     <!-- Breadcrumb -->
    <div class="d-md-flex d-block align-items-center justify-content-between page-breadcrumb mb-3">
        <div class="mb-2">
            <h2 class="mb-1">Transaction History</h2>
            <nav>
                <ol class="breadcrumb mb-0">
                    <li class="breadcrumb-item"><i class="ti ti-smart-home"></i></li>
                    <li class="breadcrumb-item">HR</li>
                    <li class="breadcrumb-item active">Employee Salary</li>
                </ol>
            </nav>
        </div>

        <div>
            <button type="button" class="btn btn-white border me-2" onclick="window.print();">Print / Save as PDF</button>
            <asp:Button ID="btnExport" runat="server" Text="Export to Excel (CSV)" CssClass="btn btn-white border" OnClick="btnExport_Click" />
        </div>
    </div>

    <asp:Label ID="lblMessage" runat="server" CssClass="d-block mb-2 text-danger" EnableViewState="false" />

    <div class="card">
        <div class="card-header d-flex align-items-center justify-content-between flex-wrap row-gap-3">
            <h5>Payslip List</h5>

            <!-- Filters -->
            <div class="d-flex flex-wrap gap-3">
                <asp:DropDownList ID="ddlMonth" runat="server" CssClass="form-control w-auto" />
                <asp:DropDownList ID="ddlYear" runat="server" CssClass="form-control w-auto" />
                <asp:DropDownList ID="ddlDepartment" runat="server" CssClass="form-control w-auto" />
                <asp:DropDownList ID="ddlDesignation" runat="server" CssClass="form-control w-auto" />
                <asp:Button ID="btnFilter" runat="server" Text="Apply Filters" CssClass="btn btn-primary" OnClick="btnFilter_Click" />
            </div>
        </div>

        <div class="card-body p-0">
            <div class="table-responsive">
                <asp:GridView ID="payslipTable" runat="server" ClientIDMode="Static" CssClass="table display"
                    GridLines="None" AutoGenerateColumns="false" ShowHeaderWhenEmpty="true"
                    OnRowCommand="payslipTable_RowCommand">
                    <Columns>
                        <asp:BoundField DataField="UserId" HeaderText="Emp ID" />

                        <asp:TemplateField HeaderText="Employee">
                            <ItemTemplate>
                                <div class="d-flex align-items-center">
                                    <span class="avatar avatar-md border avatar-rounded">
                                        <img src='<%#: ResolveUrl("~/" + Eval("ProfilePicture")) %>' class="img-fluid" alt="Profile Picture" />
                                    </span>
                                    <div class="ms-2">
                                        <h6 class="fw-medium"><%#: Eval("FullName") %></h6>
                                        <span class="fs-12"><%#: Eval("Designation") %></span>
                                    </div>
                                </div>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:BoundField DataField="Email" HeaderText="Email" />
                        <asp:BoundField DataField="PhoneNumber" HeaderText="Phone" />
                        <asp:BoundField DataField="Department" HeaderText="Department" />
                        <asp:BoundField DataField="GeneratedOn" HeaderText="Generated On" DataFormatString="{0:dd'/'MM'/'yyyy}" />

                        <asp:TemplateField HeaderText="Month / Year">
                            <ItemTemplate><%#: Eval("Month") %> / <%#: Eval("Year") %></ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Actions">
                            <ItemTemplate>
                                <a href='<%#: "ViewPayslip.aspx?userId=" + Eval("UserId") + "&month=" + Eval("Month") + "&year=" + Eval("Year") %>'><i class="bi bi-eye"></i></a>
                                &nbsp;
                                <asp:LinkButton runat="server" CommandName="DownloadSlip" CommandArgument='<%# Eval("PayslipId") %>'><i class="ti ti-download"></i></asp:LinkButton>
                                &nbsp;
                                <asp:LinkButton runat="server" CommandName="DeleteSlip" CommandArgument='<%# Eval("PayslipId") %>'
                                    OnClientClick="return confirm('Are you sure to delete this payslip?');"><i class="bi bi-trash"></i></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>

    <!-- Search and paging (DataTables). Remove the jQuery line if Admin.master already loads jQuery -->
    <link href="https://cdn.datatables.net/1.13.5/css/jquery.dataTables.min.css" rel="stylesheet" />
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <script src="https://cdn.datatables.net/1.13.5/js/jquery.dataTables.min.js"></script>
    <script>
$(function () {
    $('#payslipTable').DataTable({
        pageLength: 10,
        lengthMenu: [[5, 10, 25, -1], [5, 10, 25, "All"]]
    });
});
</script>


</asp:Content>
