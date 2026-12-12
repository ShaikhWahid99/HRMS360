<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="AddEmployeeSalaryA.aspx.cs" Inherits="HRMS.Controller.Admin.AddEmployeeSalaryA" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

      <script>
        // function calculateSalary() {

        //     var totalSalary = parseFloat(
        //         document.getElementById('<%= txtTotalSalary.ClientID %>').value
        //     ) || 0;

        //     var totalEarnings = 0;
        //     var totalDeductions = 0;

        //     document.querySelectorAll(".earning-amount").forEach(function (input) {

        //         var percentage = parseFloat(input.getAttribute("data-percentage")) || 0;

        //         var amount = totalSalary * percentage / 100;

        //         input.value = amount.toFixed(2);

        //         totalEarnings += amount;
        //     });

        //     document.querySelectorAll(".deduction-amount").forEach(function (input) {

        //         var percentage = parseFloat(input.getAttribute("data-percentage")) || 0;

        //         var amount = totalSalary * percentage / 100;

        //         input.value = amount.toFixed(2);

        //         totalDeductions += amount;
        //     });

        //     document.getElementById('<%= txtNetSalary.ClientID %>').value =
        //         (totalSalary + totalEarnings - totalDeductions).toFixed(2);
        // }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

      <div class="card p-4">

        <h3 class="text-start mb-4">Add Employee Salary</h3>

        <!-- Employee -->
        <div class="form-group mb-3">

            <label>Select Employee</label>

            <asp:DropDownList ID="ddlEmployee" runat="server"
                CssClass="form-control"
                required="required">
            </asp:DropDownList>

        </div>

        <!-- Total Salary -->
        <div class="form-group mb-3">

            <label>Total Salary</label>

            <asp:TextBox ID="txtTotalSalary" runat="server"
                ClientIDMode="Static"
                TextMode="Number"
                step="0.01"
                CssClass="form-control"
                oninput="calculateSalary()">
            </asp:TextBox>

        </div>

        <!-- Earnings -->
        <h4>Earnings</h4>

        <div class="row">

            <asp:Repeater ID="rptEarnings" runat="server">

                <ItemTemplate>

                    <div class="col-md-3 mb-3">

                        <label>
                            <%# Eval("EarningName") %>
                            (<%# Eval("EarningsPercentage") %>%)
                        </label>

                        <asp:HiddenField ID="hfEarningId" runat="server"
                            Value='<%# Eval("EarningsId") %>' />

                        <asp:TextBox ID="txtEarningAmount" runat="server"
                            CssClass="form-control earning-amount"
                            TextMode="Number"
                            step="0.01"
                            ReadOnly="true">
                        </asp:TextBox>

                        <asp:HiddenField ID="hfEarningPercentage" runat="server"
                            Value='<%# Eval("EarningsPercentage") %>' />

                        <script>
// Percentage is assigned through the hidden field.
</script>

                    </div>

                </ItemTemplate>

            </asp:Repeater>

        </div>

        <!-- Deductions -->
        <h4>Deductions</h4>

        <div class="row">

            <asp:Repeater ID="rptDeductions" runat="server">

                <ItemTemplate>

                    <div class="col-md-3 mb-3">

                        <label>
                            <%# Eval("DeductionsName") %>
                            (<%# Eval("DeductionPercentage") %>%)
                        </label>

                        <asp:HiddenField ID="hfDeductionId" runat="server"
                            Value='<%# Eval("DeductionId") %>' />

                        <asp:TextBox ID="txtDeductionAmount" runat="server"
                            CssClass="form-control deduction-amount"
                            TextMode="Number"
                            step="0.01"
                            ReadOnly="true">
                        </asp:TextBox>

                        <asp:HiddenField ID="hfDeductionPercentage" runat="server"
                            Value='<%# Eval("DeductionPercentage") %>' />

                    </div>

                </ItemTemplate>

            </asp:Repeater>

        </div>

        <!-- Net Salary -->
        <div class="form-group mt-3">

            <label>Net Salary</label>

            <asp:TextBox ID="txtNetSalary" runat="server"
                CssClass="form-control"
                ReadOnly="true">
            </asp:TextBox>

        </div>

        <!-- Save Button -->
        <div class="d-flex justify-content-end mt-4">

            <asp:Button ID="btnSaveSalary" runat="server"
                Text="Save Salary"
                CssClass="btn btn-primary"
                OnClick="btnSaveSalary_Click" />

        </div>

        <asp:Label ID="lblMessage" runat="server"></asp:Label>

    </div>

</asp:Content>
