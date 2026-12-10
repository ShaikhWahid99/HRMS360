<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="EmployeeSalaryA.aspx.cs" Inherits="HRMS.Controller.Admin.EmployeeSalaryA" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>EmployeeSalaryA</title>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <div class="d-flex flex-wrap gy-2 justify-content-end my-4">
        <div class="mb-2">
            <asp:Button ID="btnGenerate" runat="server" CssClass="btn btn-primary"
                Text="Generate Payslips for Selected Employees" OnClick="btnGenerate_Click" />
        </div>
    </div>

    <asp:Label ID="lblMessage" runat="server" EnableViewState="false" />

    <div class="card">
        <div class="card-header d-flex justify-content-between">
            <h5>Employee Salary List</h5>
            <asp:Panel ID="pnlFilter" runat="server" DefaultButton="btnFilter" CssClass="d-flex align-items-center gap-2">
                <asp:TextBox ID="txtDateRange" runat="server" CssClass="form-control me-2" placeholder="dd/mm/yyyy - dd/mm/yyyy" />
                <asp:DropDownList ID="ddlSortBy" runat="server" CssClass="form-select me-2">
                    <asp:ListItem>Recently Added</asp:ListItem>
                    <asp:ListItem>Ascending</asp:ListItem>
                    <asp:ListItem>Descending</asp:ListItem>
                    <asp:ListItem>Last Month</asp:ListItem>
                    <asp:ListItem>Last 7 Days</asp:ListItem>
                </asp:DropDownList>
                <asp:Button ID="btnFilter" runat="server" Text="Filter" CssClass="btn btn-primary" OnClick="btnFilter_Click" />
            </asp:Panel>
        </div>

        <div class="card-body">
            <div class="table-responsive">
                <asp:GridView ID="gvSalaries" runat="server" CssClass="table" GridLines="None"
                    AutoGenerateColumns="false" DataKeyNames="SalaryId,UserId"
                    OnRowDeleting="gvSalaries_RowDeleting" EmptyDataText="No salary records found.">
                    <Columns>
                        <asp:TemplateField>
                            <HeaderTemplate>
                                <input type="checkbox" onclick="toggleAll(this)" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="chkSelect" runat="server" CssClass="row-check" />
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:BoundField DataField="UserId" HeaderText="Emp ID" DataFormatString="Emp-{0}" />

                        <asp:TemplateField HeaderText="Name">
                            <ItemTemplate>
                                <div class="d-flex align-items-center file-name-icon">
                                    <span class="avatar avatar-md">
                                        <img src='<%#: ResolveUrl("~/" + Eval("ProfilePicture")) %>' class="img-fluid rounded-circle" alt="Profile" />
                                    </span>
                                    <div class="ms-2">
                                        <h6 class="fw-medium"><%#: Eval("FirstName") %> <%#: Eval("LastName") %></h6>
                                    </div>
                                </div>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:BoundField DataField="Email" HeaderText="Email" />
                        <asp:BoundField DataField="PhoneNumber" HeaderText="Phone" />
                        <asp:BoundField DataField="DateOfJoining" HeaderText="Joining Date" DataFormatString="{0:dd MMM yyyy}" />
                        <asp:BoundField DataField="TotalSalary" HeaderText="Salary" DataFormatString="${0}" />

                        <asp:HyperLinkField HeaderText="GeneratePayslip PDF" Text="GeneratePayslip PDF"
                            DataNavigateUrlFields="UserId" DataNavigateUrlFormatString="~/GeneratePayslip.aspx?id={0}" />

                        <asp:TemplateField HeaderText="Actions">
                            <ItemTemplate>
                                <asp:LinkButton runat="server" CommandName="Delete" CssClass="btn btn-sm"
                                    OnClientClick="return confirm('Delete this salary record?');">
                                    <i class="bi bi-trash"></i>
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>

    <script>
function toggleAll(source) {
    document.querySelectorAll('.row-check input').forEach(function (box) {
        box.checked = source.checked;
    });
}
</script>
</asp:Content>
