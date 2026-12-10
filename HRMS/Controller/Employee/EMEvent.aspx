<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/User.Master" AutoEventWireup="true" CodeBehind="EMEvent.aspx.cs" Inherits="HRMS.Controller.Employee.EMEvent" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css"
          rel="stylesheet" />

    <style>

        body {
            background: #f5f6fa;
            font-family: Arial, sans-serif;
        }

        /* Main Layout */

        .calendar-card {
            background: white;
            border-radius: 10px;
            padding: 20px;
            box-shadow: 0 2px 10px rgba(0,0,0,.05);
        }

        .upcoming-card {
            background: white;
            border-radius: 10px;
            padding: 20px;
            box-shadow: 0 2px 10px rgba(0,0,0,.08);
            min-height: 400px;
        }

        /* Calendar Header */

        .calendar-header {
            display: grid;
            grid-template-columns: 1fr 1fr 1fr;
            align-items: center;
            margin-bottom: 30px;
            gap: 10px;
        }

        .calendar-month {
            text-align: center;
            font-size: 25px;
            font-weight: bold;
            color: #202b3c;
            margin: 0;
        }

        .calendar-navigation {
            display: flex;
            gap: 5px;
            align-items: center;
        }

        .calendar-navigation .btn-dark {
            background: #171c2b;
            border: none;
            padding: 10px 16px;
        }

        .btn-today {
            background: #43818d;
            color: white;
            border: none;
            padding: 10px 16px;
        }

        .btn-today:hover {
            background: #356b76;
            color: white;
        }

        /* Calendar Table */

        .calendar-table {
            width: 100%;
            table-layout: fixed;
            border-collapse: collapse;
        }

        .calendar-table th {
            border: 1px solid #ddd;
            padding: 18px 10px;
            text-align: center;
            background: white;
            color: #202b3c;
            font-weight: 600;
        }

        .calendar-table td {
            height: 115px;
            border: 1px solid #ddd;
            padding: 7px;
            vertical-align: top;
            background: white;
        }

        .day-number {
            font-size: 15px;
            font-weight: 600;
        }

        .other-month {
            color: #bbb;
        }

        .today-cell {
            background: #fff9df !important;
        }

        .event-item {
            color: white;
            font-size: 12px;
            padding: 8px 4px;
            margin-top: 8px;
            border-radius: 5px;
            text-align: center;
            overflow-wrap: anywhere;
        }

        /* Add New Event Button */
/*
        .btn-add-event {
            display: block;
            width: 100%;
            background: #f36b21;
            color: white;
            border: none;
            padding: 19px 10px;
            font-size: 22px;
            font-weight: 600;
            border-radius: 7px;
            margin-bottom: 24px;
        }

        .btn-add-event:hover {
            background: #dc5b16;
            color: white;
        }*/

        /* Upcoming Event Cards */

        .event-card {
            background: white;
            border: 1px solid #ddd;
            border-left: 5px solid #c90000;
            border-radius: 7px;
            padding: 18px;
            margin-bottom: 18px;
            box-shadow: 0 2px 5px rgba(0,0,0,.08);
        }

        .event-card h5 {
            color: #202b3c;
            font-size: 20px;
            font-weight: bold;
            margin-bottom: 12px;
        }

        .event-date {
            color: #45a6a8;
            font-weight: bold;
            font-size: 17px;
            margin-top: 8px;
        }

        /* Add Event Popup */

        .modal-overlay {
            position: fixed;
            inset: 0;
            background: rgba(0,0,0,.55);
            z-index: 1000;
            display: flex;
            justify-content: center;
            align-items: center;
            padding: 15px;
            overflow-y: auto;
        }

        .event-form {
            background: white;
            width: 100%;
            max-width: 620px;
            border-radius: 8px;
            padding: 22px;
        }

        .type-color {
            width: 35px;
            height: 25px;
            border: 1px solid #ccc;
        }

        /* Responsive */

        @media(max-width: 992px) {

            .calendar-header {
                grid-template-columns: 1fr;
                text-align: center;
            }

            .calendar-navigation {
                justify-content: center;
            }

            .calendar-table td {
                height: 90px;
            }

        }

        @media(max-width: 576px) {

            .calendar-table th {
                padding: 8px 2px;
                font-size: 11px;
            }

            .calendar-table td {
                height: 75px;
                padding: 3px;
            }

            .event-item {
                font-size: 9px;
                padding: 3px;
            }

            .calendar-month {
                font-size: 21px;
            }

            .event-card h5 {
                font-size: 17px;
            }

        }

    </style>

</asp:Content>

<asp:Content ID="Content2"
    ContentPlaceHolderID="ContentPlaceHolder1"
    runat="server">

<div class="container-fluid p-4">

    <h2 class="mb-4">Calendar</h2>

    <div class="row g-4">

        <!-- LEFT SIDE CALENDAR -->

        <div class="col-xl-9 col-lg-8">

            <div class="calendar-card">

                <!-- Calendar Header -->

                <div class="calendar-header">

                    <div class="calendar-navigation">

                        <asp:Button ID="btnPrevious" runat="server"
                            Text="❮"
                            CssClass="btn btn-dark"
                            OnClick="btnPrevious_Click" />

                        <asp:Button ID="btnNext" runat="server"
                            Text="❯"
                            CssClass="btn btn-dark"
                            OnClick="btnNext_Click" />

                        <asp:Button ID="btnToday" runat="server"
                            Text="Today"
                            CssClass="btn btn-today"
                            OnClick="btnToday_Click" />

                    </div>

                    <h3 class="calendar-month">

                        <asp:Label ID="lblMonth" runat="server">
                        </asp:Label>

                    </h3>

                    <div></div>

                </div>

                <!-- Calendar Table -->

                <div class="table-responsive">

                    <asp:Literal ID="litCalendar" runat="server">
                    </asp:Literal>

                </div>

            </div>

        </div>

        <!-- RIGHT SIDE UPCOMING EVENTS -->

        <div class="col-xl-3 col-lg-4">

            <div class="upcoming-card">

                <!-- Orange Add New Event Button -->

               <%-- <asp:Button ID="btnAddEvent" runat="server"
                    Text="Add New Event"
                    CssClass="btn-add-event"
                    OnClick="btnAddEvent_Click" />--%>

                <!-- Event Cards From Database -->

                <asp:Literal ID="litUpcomingEvents" runat="server">
                </asp:Literal>

            </div>

        </div>

    </div>

</div>

<!-- ADD EVENT POPUP -->

<asp:Panel ID="pnlAddEvent" runat="server"
    CssClass="modal-overlay"
    Visible="false">

    <div class="event-form shadow-lg">

        <!-- Popup Header -->

        <div class="d-flex justify-content-between
                    align-items-center border-bottom pb-3 mb-3">

            <h4 class="mb-0">Add New Event</h4>

            <asp:Button ID="btnClose" runat="server"
                Text="✕"
                CssClass="btn btn-light"
                OnClick="btnClose_Click" />

        </div>

        <!-- Event Title -->

        <div class="mb-3">

            <label class="form-label">Event Title</label>

            <asp:TextBox ID="txtTitle" runat="server"
                CssClass="form-control"
                placeholder="Enter event title">
            </asp:TextBox>

        </div>

        <!-- Event Date -->

        <div class="mb-3">

            <label class="form-label">Event Date</label>

            <asp:TextBox ID="txtDate" runat="server"
                TextMode="Date"
                CssClass="form-control">
            </asp:TextBox>

        </div>

        <!-- Event Type -->

        <div class="mb-3">

            <label class="form-label">Event Type</label>

            <asp:DropDownList ID="ddlEventType" runat="server"
                CssClass="form-select">
            </asp:DropDownList>

        </div>

        <!-- Message -->

        <asp:Label ID="lblMessage" runat="server"
            CssClass="d-block mb-3">
        </asp:Label>

        <!-- Buttons -->

        <div class="d-flex gap-2">

            <asp:Button ID="btnSaveEvent" runat="server"
                Text="Add Event"
                CssClass="btn btn-orange"
                OnClick="btnSaveEvent_Click" />

            <asp:Button ID="btnCancel" runat="server"
                Text="Cancel"
                CssClass="btn btn-secondary"
                OnClick="btnClose_Click" />

        </div>

    </div>

</asp:Panel>

</asp:Content>