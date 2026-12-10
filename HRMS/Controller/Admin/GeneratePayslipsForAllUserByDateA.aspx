<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/Admin.Master" AutoEventWireup="true" CodeBehind="GeneratePayslipsForAllUserByDateA.aspx.cs" Inherits="HRMS.Controller.Admin.GeneratePayslipsForAllUserByDateA" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <div class="container mt-5">
        <div class="row justify-content-center">
            <div class="col-md-6">
                <div class="card shadow-lg border-0">
                    <div class="card-body">

                        <div class="mb-3">
                            <label>Select Employee</label>
                            <asp:DropDownList ID="ddlUser" runat="server" CssClass="form-control" />
                        </div>

                        <div class="mb-3">
                            <label>Select Month</label>
                            <asp:DropDownList ID="ddlMonth" runat="server" CssClass="form-control" />
                        </div>

                        <div class="mb-3">
                            <label>Enter Year</label>
                            <asp:TextBox ID="txtYear" runat="server" CssClass="form-control" TextMode="Number" min="2000" max="2100" />
                        </div>

                        <div class="d-grid">
                            <asp:Button ID="btnGenerate" runat="server" Text="Generate Payslips" CssClass="btn btn-primary" OnClick="btnGenerate_Click" />
                        </div>

                        <asp:Label ID="lblMessage" runat="server" CssClass="d-block mt-3 text-danger" EnableViewState="false" />

                    </div>
                </div>
            </div>
        </div>
    </div>

</asp:Content>
