
<%@ Page Title="" Language="C#" MasterPageFile="~/Controller/Admin.Master"
    AutoEventWireup="true" CodeBehind="Event.aspx.cs"
    Inherits="HRMS.Controller.Event" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <link href="https://cdn.jsdelivr.net/npm/fullcalendar@5.10.1/main.min.css"
        rel="stylesheet" />

    <style>

        .calendar-main {
            display: flex;
            width: 100%;
            gap: 20px;
            align-items: flex-start;
        }

        #calendar {
            width: 70%;
            min-height: 780px;
            background: #fff;
            padding: 15px;
            border-radius: 5px;
        }

        #sidebar-container {
            width: 30%;
        }

        /* Right Side Panel */
        #event-sidebar {
            width: 100%;
            min-height: 700px;
            padding: 20px;
            background-color: #f9f9f9;
            border: 1px solid #ddd;
            border-radius: 5px;
            box-shadow: 0 2px 4px rgba(0,0,0,0.1);
        }

        /* Add New Event Button - TOP */
        .btn-add-event-container {
            width: 100%;
            margin-bottom: 20px;
        }

        .btn-add-event {
            background-color: #f36b21;
            color: white;
            font-size: 22px;
            font-weight: bold;
            padding: 22px;
            width: 100%;
            border: none;
            border-radius: 5px;
        }

        .btn-add-event:hover {
            background-color: #e85d16;
            color: white;
        }

        /* Event List */
        .event-list {
            list-style: none;
            padding: 0;
            margin: 0;
        }

        .event-item {
            background-color: #ffffff;
            padding: 20px;
            margin-bottom: 18px;
            border: 1px solid #ddd;
            border-radius: 7px;
            font-size: 16px;
            box-shadow: 0 2px 5px rgba(0,0,0,0.1);
        }

        .event-item h6 {
            margin: 0 0 12px 0;
            font-weight: bold;
            font-size: 22px;
            color: #26364a;
        }

        .event-item .event-date {
            color: #39a5aa;
            font-weight: bold;
            font-size: 18px;
        }

        .event-item .event-description {
            margin-top: 8px;
            font-size: 14px;
            color: #555;
        }

        .fc-event {
            color: white !important;
        }

        @media(max-width: 992px) {

            .calendar-main {
                flex-direction: column;
            }

            #calendar,
            #sidebar-container {
                width: 100%;
            }

        }

    </style>

</asp:Content>


<asp:Content ID="Content2"
    ContentPlaceHolderID="ContentPlaceHolder1"
    runat="server">


    <div class="calendar-main">

        <!-- LEFT SIDE CALENDAR -->

        <div id="calendar"></div>


        <!-- RIGHT SIDE EVENT PANEL -->

        <div id="sidebar-container">

            <div id="event-sidebar">


                <!-- ADD NEW EVENT BUTTON FIRST -->

                <% if (Session["UserRole"] != null &&
                       Session["UserRole"].ToString() == "Admin")
                   { %>

                    <div class="btn-add-event-container">

                        <button type="button"
                            class="btn btn-add-event"
                            id="btnmod"
                            data-bs-toggle="modal"
                            data-bs-target="#addEventModal">

                            Add New Event

                        </button>

                    </div>

                <% } %>


                <!-- EVENT CARDS BELOW BUTTON -->

                <ul class="event-list" id="eventList">

                    <!-- Events loaded through event.js -->

                </ul>


            </div>

        </div>

    </div>


    <!-- ADD NEW EVENT POPUP -->

    <div class="modal fade"
        id="addEventModal"
        tabindex="-1"
        aria-labelledby="addEventModalLabel"
        aria-hidden="true">

        <div class="modal-dialog">

            <div class="modal-content">

                <div class="modal-header">

                    <h5 class="modal-title" id="addEventModalLabel">
                        Add New Event
                    </h5>

                    <button type="button"
                        class="btn-close"
                        data-bs-dismiss="modal">
                    </button>

                </div>


                <div class="modal-body">

                    <div id="addEventForm">

                        <!-- EVENT TITLE -->

                        <div class="mb-3">

                            <label class="form-label">
                                Event Title
                            </label>

                            <input type="text"
                                class="form-control"
                                id="eventTitle"
                                placeholder="Enter Event Title"
                                required />

                        </div>


                        <!-- EVENT DATE -->

                        <div class="mb-3">

                            <label class="form-label">
                                Event Date
                            </label>

                            <input type="date"
                                class="form-control"
                                id="eventDate"
                                required />

                        </div>


                        <!-- EVENT TYPE -->

                        <div class="mb-3">

                            <label class="form-label">
                                Event Type
                            </label>

                            <select class="form-control"
                                id="eventType"
                                required>

                                <option value="">
                                    Select Event Type
                                </option>

                            </select>

                        </div>


                        <!-- SAVE BUTTON -->

                        <button type="button"
                            id="savemod"
                            class="btn btn-primary">

                            Add Event

                        </button>

                    </div>

                </div>

            </div>

        </div>

    </div>


    <!-- JQUERY -->

    <script src="assets/js/jquery-3.7.1.min.js"></script>


    <!-- BOOTSTRAP -->

    <script src="assets/js/bootstrap.bundle.min.js"></script>


    <!-- FULLCALENDAR -->

    <script src="https://cdn.jsdelivr.net/npm/fullcalendar@5.10.1/main.min.js"></script>


    <!-- YOUR EVENT JS -->

    <script src="<%= ResolveUrl("~/js/event.js") %>"></script>


    <!-- CALENDAR INITIALIZATION -->

    <script>

document.addEventListener('DOMContentLoaded', function () {

    var calendarEl = document.getElementById('calendar');

    var calendar = new FullCalendar.Calendar(calendarEl, {

        initialView: 'dayGridMonth',

        headerToolbar: {
            left: 'prev,next today',
            center: 'title',
            right: 'dayGridMonth,timeGridWeek,timeGridDay'
        },

        height: 750,

        events: [],

        eventClick: function (info) {

            alert(
                "Event: " + info.event.title +
                "\nDate: " +
                info.event.start.toLocaleDateString()
            );

        }

    });

    calendar.render();

});

</script>


</asp:Content>
