<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/User.Master" AutoEventWireup="true" CodeBehind="ApplyLeave.aspx.cs" Inherits="HRMS.Controller.Employee.ApplyLeave" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
       <title>Apply Leave</title>

  
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

 
    <div class="content">

        <!-- Success Message -->

        <asp:Panel ID="pnlSuccess"
            runat="server"
            Visible="false"
            CssClass="alert alert-success">

            <asp:Label ID="lblSuccess"
                runat="server"></asp:Label>

        </asp:Panel>


        <!-- Error Message -->

        <asp:Panel ID="pnlError"
            runat="server"
            Visible="false"
            CssClass="alert alert-danger">

            <asp:Label ID="lblError"
                runat="server"></asp:Label>

        </asp:Panel>


        <!-- Page Header -->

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
                            Employee
                        </li>

                        <li class="breadcrumb-item active">
                            Apply Leave
                        </li>

                    </ol>
                </nav>

            </div>

            <div class="d-flex my-xl-auto right-content align-items-center flex-wrap">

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


        <!-- Apply Leave Form -->

        <div class="card">

            <div class="card-header">

                <h3 class="card-title">Apply Leave</h3>

            </div>


            <div class="card-body">

                <div class="row">


                    <!-- Left Column -->

                    <div class="col-md-6">

                        <!-- Leave Type -->

                        <div class="form-group mb-3">

                            <label class="control-label">
                                Leave Type
                            </label>

                            <div class="input-group">

                                <asp:DropDownList ID="ddlLeaveType"
                                    runat="server"
                                    CssClass="form-control"
                                    AppendDataBoundItems="true"
                                    required="required">

                                    <asp:ListItem Value="">
                                        Select Leave Type
                                    </asp:ListItem>

                                </asp:DropDownList>

                                <span class="input-group-text">

                                    <i class="ti ti-calendar-event"></i>

                                </span>

                            </div>

                        </div>


                        <!-- Start Date -->

                        <div class="form-group mb-3">

                            <label class="control-label">
                                Start Date
                            </label>

                            <div class="input-group">

                                <asp:TextBox ID="txtStartDate"
                                    runat="server"
                                    TextMode="Date"
                                    CssClass="form-control"
                                    required="required">
                                </asp:TextBox>

                            </div>

                        </div>

                    </div>


                    <!-- Right Column -->

                    <div class="col-md-6">


                        <!-- End Date -->

                        <div class="form-group mb-3">

                            <label class="control-label">
                                End Date
                            </label>

                            <div class="input-group">

                                <asp:TextBox ID="txtEndDate"
                                    runat="server"
                                    TextMode="Date"
                                    CssClass="form-control"
                                    required="required">
                                </asp:TextBox>

                            </div>

                        </div>


                        <!-- Reason -->

                        <div class="form-group mb-3">

                            <label class="control-label">
                                Reason
                            </label>

                            <div class="input-group">

                                <asp:TextBox ID="txtReason"
                                    runat="server"
                                    TextMode="MultiLine"
                                    Rows="3"
                                    CssClass="form-control"
                                    required="required">
                                </asp:TextBox>

                            </div>

                        </div>

                    </div>

                </div>


                <!-- Buttons -->

                <div class="form-group mt-3">

                    <asp:Button ID="btnApply"
                        runat="server"
                        Text="Apply"
                        CssClass="btn btn-primary"
                        OnClick="btnApply_Click" />

                    <asp:HyperLink ID="lnkBack"
                        runat="server"
                        NavigateUrl="~/Controller/Employee/ViewMyLeaveRequest.aspx"
                        CssClass="btn btn-secondary">

                        Back to List

                    </asp:HyperLink>

                </div>

            </div>

        </div>

    </div>

</asp:Content>
