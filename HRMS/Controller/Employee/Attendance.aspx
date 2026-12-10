<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/User.Master" AutoEventWireup="true" CodeBehind="Attendance.aspx.cs" Inherits="HRMS.Controller.Employee.Attendance" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <script src="https://cdnjs.cloudflare.com/ajax/libs/xlsx/0.17.1/xlsx.full.min.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/jspdf/2.5.1/jspdf.umd.min.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/jspdf-autotable/3.5.25/jspdf.plugin.autotable.min.js"></script>
    <style type="text/css">
        .btn-close {
            width: 10px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    
    <asp:Panel ID="pnlError" runat="server" Visible="false"
        CssClass="alert alert-danger">
        <asp:Label ID="lblError" runat="server" />
    </asp:Panel>

    <!-- Page heading -->
    <div class="d-md-flex align-items-center justify-content-between page-breadcrumb mb-3">
        <div>
            <h2 class="mb-1">Employee Attendance</h2>
        </div>

        <div class="d-flex align-items-center flex-wrap">
            <div class="dropdown me-2 mb-2">
                <a href="javascript:void(0);"
                   class="dropdown-toggle btn btn-white"
                   data-bs-toggle="dropdown">
                    <i class="ti ti-file-export me-1"></i> Export
                </a>

                <ul class="dropdown-menu dropdown-menu-end p-3">
                    <li>
                        <a href="javascript:void(0);" class="dropdown-item"
                           onclick="exportToPDF()">Export as PDF</a>
                    </li>
                    <li>
                        <a href="javascript:void(0);" class="dropdown-item"
                           onclick="exportToExcel()">Export as Excel</a>
                    </li>
                </ul>
            </div>

            <div class="mb-2">
                <a href="#" class="btn btn-primary"
                   data-bs-toggle="modal"
                   data-bs-target="#attendance_report">
                    <i class="ti ti-file-analytics me-2"></i>Report
                </a>
            </div>
        </div>
    </div>

    <!-- Attendance dashboard -->
    <div class="row">

        <!-- Employee attendance card -->
        <div class="col-xl-3 col-lg-4 d-flex">
            <div class="card flex-fill">
                <div class="card-body text-center">

                    <h6 class="fw-medium text-gray-5 mb-2">
                        Good Morning,
                        <asp:Label ID="lblFirstName" runat="server" Text="Employee" />
                    </h6>

                    <h4>
                        <asp:Label ID="lblCurrentTime" runat="server" />
                        <br />
                        <asp:Label ID="lblCurrentDate" runat="server" />
                    </h4>

                    <div class="attendance-circle-progress mx-auto mb-3"
                         data-value="65">
                        <span class="progress-left">
                            <span class="progress-bar border-success"></span>
                        </span>
                        <span class="progress-right">
                            <span class="progress-bar border-success"></span>
                        </span>
                        <div class="avatar avatar-xxl avatar-rounded">
                            <asp:Image ID="imgProfile" runat="server"
                                ImageUrl="~/assets/img/profiles/avatar-01.jpg"
                                AlternateText="User Image" />
                        </div>
                    </div>

                    <div class="badge badge-md badge-primary mb-3">
                        Production:
                        <asp:Label ID="lblProduction" runat="server" Text="0h:0m" />
                    </div>

                    <h6 class="fw-medium mb-3">
                        <i class="ti ti-fingerprint text-primary me-1"></i>
                        Punch In at
                        <asp:Label ID="lblCheckIn" runat="server"
                            Text="Not Checked In" />
                    </h6>

                    <asp:Button ID="btnAttendance" runat="server"
                        Text="Check-In"
                        CssClass="btn btn-primary btn-lg"
                        OnClick="btnAttendance_Click" />

                </div>
            </div>
        </div>

        <!-- Summary cards -->
        <div class="col-xl-9 col-lg-8">
            <div class="row">

                <div class="col-xl-3 col-md-6">
                    <div class="card">
                        <div class="card-body">
                            <span class="avatar avatar-sm bg-primary mb-2">
                                <i class="ti ti-clock-stop"></i>
                            </span>
                            <h2>
                                <asp:Label ID="lblTodayHours" runat="server" Text="0h:0m" />
                            </h2>
                            <p>Total Hours Today</p>
                        </div>
                    </div>
                </div>

                <div class="col-xl-3 col-md-6">
                    <div class="card">
                        <div class="card-body">
                            <span class="avatar avatar-sm bg-dark mb-2">
                                <i class="ti ti-clock-up"></i>
                            </span>
                            <h2>
                                <asp:Label ID="lblWeekHours" runat="server" Text="0h:0m" />
                            </h2>
                            <p>Total Hours Week</p>
                        </div>
                    </div>
                </div>

                <div class="col-xl-3 col-md-6">
                    <div class="card">
                        <div class="card-body">
                            <span class="avatar avatar-sm bg-info mb-2">
                                <i class="ti ti-calendar-up"></i>
                            </span>
                            <h2>
                                <asp:Label ID="lblMonthHours" runat="server" Text="0h:0m" />
                            </h2>
                            <p>Total Hours Month</p>
                        </div>
                    </div>
                </div>

                <div class="col-xl-3 col-md-6">
                    <div class="card">
                        <div class="card-body">
                            <span class="avatar avatar-sm bg-pink mb-2">
                                <i class="ti ti-calendar-star"></i>
                            </span>
                            <h2>
                                <asp:Label ID="lblOvertimeMonth" runat="server" Text="0h:0m" />
                            </h2>
                            <p>Overtime This Month</p>
                        </div>
                    </div>
                </div>

                <!-- Working hours details -->
                <div class="col-md-12">
                    <div class="card">
                        <div class="card-body">
                            <div class="row">

                                <div class="col-xl-3">
                                    <p>Total Working Hours</p>
                                    <h3>
                                        <asp:Label ID="lblWorkingFormatted" runat="server"
                                            Text="0h:0m" />
                                    </h3>
                                </div>

                                <div class="col-xl-3">
                                    <p>Productive Hours</p>
                                    <h3>
                                        <asp:Label ID="lblProductiveFormatted" runat="server"
                                            Text="0h:0m" />
                                    </h3>
                                </div>

                                <div class="col-xl-3">
                                    <p>Break Hours</p>
                                    <h3>
                                        <asp:Label ID="lblBreakFormatted" runat="server"
                                            Text="0h:0m" />
                                    </h3>
                                </div>

                                <div class="col-xl-3">
                                    <p>Overtime</p>
                                    <h3>
                                        <asp:Label ID="lblOvertimeFormatted" runat="server"
                                            Text="0h:0m" />
                                    </h3>
                                </div>

                            </div>

                            <div class="progress bg-transparent-dark mb-3"
                                 style="height:24px;">
                                <div class="progress-bar bg-success" style="width:18%;"></div>
                                <div class="progress-bar bg-warning" style="width:5%;"></div>
                                <div class="progress-bar bg-success" style="width:28%;"></div>
                                <div class="progress-bar bg-warning" style="width:17%;"></div>
                                <div class="progress-bar bg-info" style="width:10%;"></div>
                            </div>
                        </div>
                    </div>
                </div>

            </div>
        </div>
    </div>

    <!-- Attendance table -->
    <div class="card">
        <div class="card-header d-flex align-items-center justify-content-between flex-wrap">
            <h5>Employee Attendance</h5>

            <div class="d-flex align-items-center flex-wrap">

                <div class="d-flex align-items-center me-3 mb-2">
                    <label class="me-2">Start:</label>
                    <input type="date" class="form-control"
                        id="startDate" onchange="filterTable()" />
                </div>

                <div class="d-flex align-items-center me-3 mb-2">
                    <label class="me-2">End:</label>
                    <input type="date" class="form-control"
                        id="endDate" onchange="filterTable()" />
                </div>

                <select class="form-select me-3 mb-2"
                    id="statusFilter" onchange="filterTable()">
                    <option value="All">All Status</option>
                    <option value="Present">Present</option>
                    <option value="Absent">Absent</option>
                    <option value="Half Day">Half Day</option>
                </select>

                <select class="form-select me-3 mb-2"
                    id="sortFilter" onchange="sortTable()">
                    <option value="recent">Recently Added</option>
                    <option value="asc">Ascending</option>
                    <option value="desc">Descending</option>
                </select>

            </div>
        </div>

        <div class="card-body">

            <div class="d-flex justify-content-between mb-3">
                <div>
                    <label>Rows:</label>
                    <select id="rowsPerPage" class="form-select form-select-sm"
                        onchange="paginateTable()">
                        <option value="10">10</option>
                        <option value="25">25</option>
                        <option value="50">50</option>
                        <option value="100">100</option>
                    </select>
                </div>

                <div style="width:200px;">
                    <input type="text" id="searchInput"
                        class="form-control form-control-sm"
                        placeholder="Search"
                        oninput="filterTable()" />
                </div>
            </div>

            <div class="table-responsive">
                <table class="table" id="attendanceTable">
                    <thead class="thead-light">
                        <tr>
                            <th>Date</th>
                            <th>Check In</th>
                            <th>Status</th>
                            <th>Check Out</th>
                            <th>Break</th>
                            <th>Late</th>
                            <th>Overtime</th>
                            <th>Production Hours</th>
                        </tr>
                    </thead>

                    <tbody>
                        <asp:Repeater ID="rptAttendance" runat="server">
                            <ItemTemplate>
                                <tr>
                                    <td>
                                        <%# Eval("Date", "{0:yyyy/MM/dd}") %>
                                    </td>
                                    <td>
                                        <%# Eval("CheckIn", "{0:hh:mm tt}") %>
                                    </td>
                                    <td>
                                        <!-- 'GetStatusClass' before eval-->
                                        <span class='badge <%# (Eval("Status")) %>'>
                                            <%# Eval("Status") %>
                                        </span>
                                    </td>
                                    <td>
                                        <%# Eval("CheckOut", "{0:hh:mm tt}") %>
                                    </td>
                                    <td>
                                        <%# Eval("BreakHours") %> hrs
                                    </td>
                                    <td>
                                        <%# Eval("Late") %> min
                                    </td>
                                    <td>
                                        <%# Eval("OvertimeHours") %> hrs
                                    </td>
                                    <td>
                                        <%# Eval("ProductionHours") %>
                                    </td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>

                <asp:Label ID="lblNoRecords" runat="server"
                    Text="No attendance records found."
                    Visible="false" CssClass="text-muted" />
            </div>
        </div>
    </div>

    <!-- Attendance report modal -->
    <div class="modal fade" id="attendance_report" tabindex="-1">
        <div class="modal-dialog modal-dialog-centered modal-lg">
            <div class="modal-content">

                <div class="modal-header">
                    <h4 class="modal-title">Attendance Report</h4>
                    <button type="button" class="btn-close"
                        data-bs-dismiss="modal" aria-label="Close" text="Button"  ></button>
                </div>

                <div class="modal-body">
                    <div class="row">

                        <div class="col-sm-3">
                            <span>Date</span>
                            <p><strong>
                                <asp:Label ID="lblReportDate" runat="server" />
                            </strong></p>
                        </div>

                        <div class="col-sm-3">
                            <span>Punch In</span>
                            <p><strong>
                                <asp:Label ID="lblReportCheckIn" runat="server" />
                            </strong></p>
                        </div>

                        <div class="col-sm-3">
                            <span>Punch Out</span>
                            <p><strong>
                                <asp:Label ID="lblReportCheckOut" runat="server" />
                            </strong></p>
                        </div>

                        <div class="col-sm-3">
                            <span>Status</span>
                            <p><strong>
                                <asp:Label ID="lblReportStatus" runat="server" />
                            </strong></p>
                        </div>

                    </div>

                    <hr />

                    <div class="row">
                        <div class="col-md-3">
                            <p>Total Working Hours</p>
                            <h4><asp:Label ID="lblReportWorking" runat="server" /></h4>
                        </div>
                        <div class="col-md-3">
                            <p>Productive Hours</p>
                            <h4><asp:Label ID="lblReportProductive" runat="server" /></h4>
                        </div>
                        <div class="col-md-3">
                            <p>Break Hours</p>
                            <h4><asp:Label ID="lblReportBreak" runat="server" /></h4>
                        </div>
                        <div class="col-md-3">
                            <p>Overtime</p>
                            <h4><asp:Label ID="lblReportOvertime" runat="server" /></h4>
                        </div>
                    </div>
                </div>

            </div>
        </div>
    </div>

    <script>
        function filterTable() {
            var table = document.getElementById("attendanceTable");
            var rows = table.tBodies[0].rows;

            var search = document.getElementById("searchInput").value.toLowerCase();
            var status = document.getElementById("statusFilter").value;
            var start = document.getElementById("startDate").value;
            var end = document.getElementById("endDate").value;

            for (var i = 0; i < rows.length; i++) {
                var cells = rows[i].cells;
                var rowDate = cells[0].innerText.trim().replaceAll("/", "-");
                var rowStatus = cells[2].innerText.trim();

                var matchesSearch = rows[i].innerText.toLowerCase().includes(search);
                var matchesStatus = status === "All" || rowStatus === status;
                var matchesStart = !start || rowDate >= start;
                var matchesEnd = !end || rowDate <= end;

                rows[i].style.display =
                    matchesSearch && matchesStatus && matchesStart && matchesEnd
                    ? "" : "none";
            }

            paginateTable();
        }

        function sortTable() {
            var table = document.getElementById("attendanceTable");
            var tbody = table.tBodies[0];
            var rows = Array.from(tbody.rows);
            var sortValue = document.getElementById("sortFilter").value;

            rows.sort(function (a, b) {
                var dateA = new Date(a.cells[0].innerText.replaceAll("/", "-"));
                var dateB = new Date(b.cells[0].innerText.replaceAll("/", "-"));

                if (sortValue === "asc") return dateA - dateB;
                return dateB - dateA;
            });

            rows.forEach(function (row) {
                tbody.appendChild(row);
            });

            filterTable();
        }

        function paginateTable() {
            var table = document.getElementById("attendanceTable");
            var rows = table.tBodies[0].rows;
            var limit = parseInt(document.getElementById("rowsPerPage").value);
            var visibleCount = 0;

            for (var i = 0; i < rows.length; i++) {
                if (rows[i].style.display === "none") continue;

                visibleCount++;

                if (visibleCount > limit) {
                    rows[i].style.display = "none";
                }
            }
        }

        function exportToExcel() {
            var table = document.getElementById("attendanceTable");
            var workbook = XLSX.utils.table_to_book(table, { sheet: "Attendance" });
            XLSX.writeFile(workbook, "attendance.xlsx");
        }

        function exportToPDF() {
            const { jsPDF } = window.jspdf;
            var doc = new jsPDF();

            doc.autoTable({ html: "#attendanceTable" });
            doc.save("attendance.pdf");
        }
    </script>
</asp:Content>
