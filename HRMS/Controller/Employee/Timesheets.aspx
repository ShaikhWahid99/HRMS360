<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/User.Master" AutoEventWireup="true" CodeBehind="Timesheets.aspx.cs" Inherits="HRMS.Controller.Employee.Timesheets" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
      <title>Timesheets</title>

    <style>
        .primary-btn {
            background-color: #F26522;
            color: white;
        }

        .table-responsive {
            overflow-x: auto;
        }

        .table th {
            background-color: #f8f9fa;
        }
    </style>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    
    
<div class="content">

    <!-- Breadcrumb -->

    <div class="d-flex justify-content-between align-items-center mb-3">

        <h2>Timesheets</h2>

        <div class="d-flex gap-2">

            <!-- Export -->

            <div class="dropdown">

                <button type="button"
                    class="btn btn-white dropdown-toggle"
                    data-bs-toggle="dropdown">

                    Export

                </button>

                <ul class="dropdown-menu">

                    <li>
                        <a href="javascript:void(0);" id="exportPdf"
                            class="dropdown-item">
                            Export as PDF
                        </a>
                    </li>

                    <li>
                        <a href="javascript:void(0);" id="exportExcel"
                            class="dropdown-item">
                            Export as Excel
                        </a>
                    </li>

                </ul>

            </div>


            <!-- Add Timesheet -->

            <asp:Button ID="AddTimesheetBtn"
                runat="server"
                Text="Add Timesheet"
                CssClass="btn primary-btn"
                OnClientClick="return false;"
                data-bs-toggle="modal"
                data-bs-target="#exampleModal" />

        </div>

    </div>


    <!-- Filter Buttons -->

    <div class="mb-3">

       <asp:Button ID="allBtn" runat="server"
    Text="All"
    CssClass="btn btn-outline-secondary"
    OnClick="allBtn_Click" />

<asp:Button ID="weeklyBtn" runat="server"
    Text="Weekly"
    CssClass="btn btn-outline-secondary"
    OnClick="weeklyBtn_Click" />

<asp:Button ID="monthlyBtn" runat="server"
    Text="Monthly"
    CssClass="btn btn-outline-secondary"
    OnClick="monthlyBtn_Click" />


        <asp:Button ID="btnSendApproval"
            runat="server"
            Text="Send for Approval"
            CssClass="btn btn-outline-primary"
            Enabled="false"
            OnClick="btnSendApproval_Click" />

    </div>


    <!-- Timesheet Card -->

    <div class="card">

        <div class="card-header d-flex justify-content-between align-items-center">

            <h5>Timesheet</h5>

            <div class="d-flex gap-2">

                <!-- Search -->

                <asp:TextBox ID="inp"
                    runat="server"
                    CssClass="form-control"
                    placeholder="Search by project name"
                      AutoPostBack="true"
                    OnTextChanged="inp_TextChanged">
                </asp:TextBox>


                <!-- Sorting -->

                <asp:DropDownList ID="opt"
                    runat="server"
                    CssClass="form-control" 
                    AutoPostBack="true"
                    OnSelectedIndexChanged="opt_SelectedIndexChanged">

                    <asp:ListItem Value="">Sort By</asp:ListItem>
                    <asp:ListItem Value="asc">Ascending</asp:ListItem>
                    <asp:ListItem Value="desc">Descending</asp:ListItem>

                </asp:DropDownList>

            </div>

        </div>


        <!-- Add Timesheet Modal -->

        <div class="modal fade" id="exampleModal" tabindex="-1">

            <div class="modal-dialog">

                <div class="modal-content">

                    <div class="modal-header">

                        <h5 class="modal-title">Add Today's Work</h5>

                        <button type="button"
                            class="btn-close"
                            data-bs-dismiss="modal">
                        </button>

                    </div>


                    <div class="modal-body">

                        <!-- Project -->

                        <div class="mb-3">

                            <label>Project</label>

                            <asp:DropDownList ID="ddlProject"
                                runat="server"
                                CssClass="form-control">

                                <asp:ListItem Value="">Select a Project</asp:ListItem>

                            </asp:DropDownList>

                        </div>


                        <!-- Date -->

                        <div class="mb-3">

                            <label>Date</label>

                            <asp:TextBox ID="txtDate"
                                runat="server"
                                TextMode="Date"
                                CssClass="form-control">
                            </asp:TextBox>

                        </div>


                        <!-- Hours -->

                        <div class="mb-3">

                            <label>Hours</label>

                            <asp:TextBox ID="txtHours"
                                runat="server"
                                TextMode="Number"
                                CssClass="form-control">
                            </asp:TextBox>

                        </div>

                    </div>


                    <div class="modal-footer">

                        <asp:Button ID="btnAdd"
                            runat="server"
                            Text="Add"
                            CssClass="btn btn-primary"
                            OnClick="btnAdd_Click" />

                    </div>

                </div>

            </div>

        </div>


        <!-- Entries -->

        <div class="card-body">

            <div class="mb-3">

                Show

                <asp:DropDownList ID="entriesPerPage"
                    runat="server"
                    CssClass="form-select d-inline-block w-auto">

                    <asp:ListItem Value="5" Selected="True">5</asp:ListItem>
                    <asp:ListItem Value="10">10</asp:ListItem>
                    <asp:ListItem Value="25">25</asp:ListItem>
                    <asp:ListItem Value="50">50</asp:ListItem>

                </asp:DropDownList>

                entries

            </div>


            <!-- GridView -->

            <div class="table-responsive">

                <asp:GridView ID="gvTimesheet"
                    runat="server"
                    AutoGenerateColumns="False"
                    CssClass="table table-bordered table-striped"
                    DataKeyNames="TimesheetId"
                    OnRowDataBound="gvTimesheet_RowDataBound"
                    GridLines="Both"
                    Width="100%"
                    EmptyDataText="No Timesheet Records Found">

                    <Columns>

                        <asp:TemplateField HeaderText="Select">

                            <HeaderTemplate>
                                <asp:CheckBox ID="selectAll"
                                    runat="server" 
                                    AutoPostBack="true"
                                    OnCheckedChanged="selectAll_CheckedChanged" />/>
                            </HeaderTemplate>

                            <ItemTemplate>

                                <asp:CheckBox ID="chkSelect"
                                    runat="server"
                                     AutoPostBack="true"
                                     OnCheckedChanged="chkSelect_CheckedChanged"/>

                            </ItemTemplate>

                        </asp:TemplateField>


                        <asp:BoundField
                            DataField="EmployeeName"
                            HeaderText="Employee" />


                        <asp:BoundField
                            DataField="ProjectName"
                            HeaderText="Project" />


                        <asp:BoundField
                            DataField="Date"
                            HeaderText="Date"
                            DataFormatString="{0:dd-MM-yyyy}" />


                        <asp:BoundField
                            DataField="WorkHours"
                            HeaderText="Worked Hours" />


                        <asp:BoundField
                            DataField="Status"
                            HeaderText="Status" />

                    </Columns>

                </asp:GridView>

            </div>


            <!-- Pagination -->

            <ul class="pagination justify-content-end"
                id="pagination">
            </ul>

        </div>

    </div>

</div>


<script src="<%= ResolveUrl("~/lib/jquery/dist/jquery.js") %>"></script>

<script src="<%= ResolveUrl("~/js/TimesheetJavascript.js") %>"></script>


</asp:Content>
