
<%@ Page Language="C#" AutoEventWireup="true" CodeFile="BookAppointment.aspx.cs" Inherits="BookAppointment" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Campus Helpdesk | Book Appointment</title>
    <meta name="viewport" content="width=device-width, initial-scale=1" />

<style>
    * {
        box-sizing: border-box;
    }

    body {
        margin: 0;
        font-family: "Segoe UI", Arial, sans-serif;
        background: #eef2ff;
        color: #1e293b;
    }

    /* NAVBAR */
    .navbar {
        background: #14264f;
        color: white;
        height: 68px;
        padding: 0 5%;
        display: flex;
        align-items: center;
        justify-content: space-between;
    }

    .brand {
        font-size: 20px;
        font-weight: 700;
        color: white;
        text-decoration: none;
        letter-spacing: .3px;
    }

    .nav-links {
        display: flex;
        gap: 24px;
        align-items: center;
    }

    .nav-links a {
        color: white;
        text-decoration: none;
        font-size: 14px;
        font-weight: 600;
    }

    .nav-links a:hover {
        color: #bcd3ff;
    }

    /* PAGE HEADING */
    .page-heading {
        text-align: center;
        padding: 32px 20px 26px;
        background: #ffffff;
        border-bottom: 1px solid #e4e9f2;
    }

    .page-heading h1 {
        font-size: 32px;
        margin: 0 0 10px;
        color: #17243a;
    }

    .page-heading h2 {
        font-size: 20px;
        font-weight: 400;
        color: #64748b;
        margin: 0 0 8px;
    }

    .page-heading p {
        color: #8792a5;
        margin: 0;
        font-size: 14px;
    }

    /* MAIN BOOKING LAYOUT */
    .booking-container {
        width: 96%;
        max-width: 1550px;
        margin: 35px auto;
    }

    .booking-grid {
        display: grid;
        grid-template-columns: 1.05fr 1.05fr 1.1fr;
        gap: 26px;
        align-items: start;
    }

    .booking-card {
        background: #ffffff;
        border-radius: 22px;
        padding: 26px;
        box-shadow: 0 12px 35px rgba(31, 41, 55, 0.07);
    }

    .booking-card h3 {
        font-size: 21px;
        margin: 0 0 10px;
        color: #202b3c;
    }

    .card-subtitle {
        color: #758196;
        font-size: 14px;
        margin-bottom: 22px;
    }

    /* CALENDAR */
    .calendar-top {
        display: flex;
        align-items: center;
        justify-content: space-between;
        margin-bottom: 20px;
    }

    .calendar-top h3 {
        margin: 0;
        font-size: 20px;
    }

    .calendar-arrows {
        display: flex;
        gap: 12px;
    }

    .calendar-arrows button {
        border: none;
        background: transparent;
        color: #428b75;
        font-size: 24px;
        cursor: pointer;
    }

    .calendar-grid {
        display: grid;
        grid-template-columns: repeat(7, 1fr);
        gap: 6px;
        text-align: center;
    }

    .calendar-weekday {
        font-size: 12px;
        font-weight: 600;
        color: #718096;
        padding: 9px 0;
    }

    .calendar-day {
        min-height: 40px;
        display: flex;
        justify-content: center;
        align-items: center;
        border-radius: 9px;
        font-size: 13px;
        color: #64748b;
    }

    .calendar-day.empty {
        background: transparent;
    }

    .calendar-day.today {
        background: #e9efff;
        color: #2457c5;
        font-weight: 700;
    }

    .calendar-day.sample-event {
        background: #eefaf5;
        color: #429578;
    }

    .calendar-day.selected {
        background: #3563df;
        color: white;
        font-weight: 700;
    }

    .calendar-legend {
        margin-top: 22px;
        display: flex;
        flex-direction: column;
        gap: 9px;
        font-size: 12px;
        color: #64748b;
    }

    .legend-item {
        display: flex;
        align-items: center;
        gap: 9px;
    }

    .legend-dot {
        width: 12px;
        height: 12px;
        border-radius: 4px;
        display: inline-block;
    }

    .legend-blue {
        background: #e9efff;
        border: 1px solid #c7d8ff;
    }

    .legend-green {
        background: #eefaf5;
        border: 1px solid #c8ecdd;
    }

    /* TIME SLOTS */
    .slot-card {
        min-height: 300px;
    }

    .slot-field label {
        display: block;
        font-size: 14px;
        color: #64748b;
        margin-bottom: 12px;
    }

    .slot-dropdown {
        width: 100%;
        padding: 14px;
        border: 1px solid #dce3ed;
        border-radius: 12px;
        font-size: 14px;
        background: white;
        color: #1e293b;
        outline: none;
    }

    .slot-dropdown:focus {
        border-color: #4c7ff0;
        box-shadow: 0 0 0 3px rgba(76, 127, 240, .1);
    }

    .slot-note {
        background: #f3f7ff;
        border: 1px solid #dce8ff;
        border-radius: 12px;
        padding: 15px;
        margin-top: 22px;
        font-size: 13px;
        color: #49658f;
        line-height: 1.6;
    }

    .slot-note strong {
        display: block;
        margin-bottom: 4px;
        color: #244477;
    }

    /* BOOKING FORM */
    .form-card h3 {
        margin-bottom: 8px;
    }

    .form-intro {
        color: #64748b;
        font-size: 13px;
        margin-bottom: 22px;
        line-height: 1.6;
    }

    .form-field {
        margin-bottom: 19px;
    }

    .form-field label {
        display: block;
        margin-bottom: 8px;
        font-size: 13px;
        font-weight: 600;
        color: #475569;
    }

    .form-control {
        width: 100%;
        border: 1px solid #d4dce8;
        border-radius: 11px;
        padding: 13px 14px;
        font-family: inherit;
        font-size: 14px;
        color: #263449;
        background: #ffffff;
        outline: none;
        transition: .2s;
    }

    .form-control:focus {
        border-color: #4c7ff0;
        box-shadow: 0 0 0 3px rgba(76,127,240,.10);
    }

    .description-box {
        min-height: 130px;
        resize: vertical;
    }

    /* HELP NOTICE */
    .help-notice {
        background: #eff5ff;
        border: 1px solid #d4e3ff;
        padding: 14px;
        border-radius: 12px;
        margin-bottom: 20px;
    }

    .help-notice h4 {
        margin: 0 0 7px;
        color: #24467d;
        font-size: 14px;
    }

    .help-notice p {
        margin: 0;
        color: #58739d;
        font-size: 12px;
        line-height: 1.6;
    }

    /* SUBMIT BUTTON */
    .submit-btn {
        display: block;
        width: 100%;
        border: none;
        background: #3563df;
        color: white;
        padding: 15px;
        border-radius: 10px;
        font-size: 14px;
        font-weight: 600;
        cursor: pointer;
        transition: .2s;
    }

    .submit-btn:hover {
        background: #2452c5;
    }

    /* MESSAGE */
    .message {
        display: block;
        margin-top: 15px;
        font-size: 13px;
        color: #d14343;
        line-height: 1.5;
    }

    .success {
        color: #17845c;
        background: #effaf5;
        padding: 12px;
        border-radius: 9px;
    }

    /* FOOTER */
    .footer {
        text-align: center;
        padding: 25px;
        color: #8a96a8;
        font-size: 12px;
    }

    /* RESPONSIVE */
    @media (max-width: 1200px) {
        .booking-grid {
            grid-template-columns: 1fr 1fr;
        }

        .form-card {
            grid-column: 1 / -1;
        }
    }

    @media (max-width: 760px) {
        .navbar {
            height: auto;
            padding: 15px;
            flex-direction: column;
            gap: 15px;
        }

        .nav-links {
            flex-wrap: wrap;
            justify-content: center;
            gap: 15px;
        }

        .page-heading h1 {
            font-size: 25px;
        }

        .page-heading h2 {
            font-size: 17px;
        }

        .booking-container {
            width: 94%;
            margin: 20px auto;
        }

        .booking-grid {
            grid-template-columns: 1fr;
        }

        .form-card {
            grid-column: auto;
        }

        .booking-card {
            padding: 20px;
        }
    }
</style>
</head>

<body>

<form id="form1" runat="server">

    <!-- NAVBAR -->
    <header class="navbar">

        <a href="UserDashboard.aspx" class="brand">
            Campus Helpdesk
        </a>

        <nav class="nav-links">
            <a href="UserDashboard.aspx">Dashboard</a>
            <a href="MyAppointments.aspx">My Appointments</a>
            <a href="Profile.aspx">Profile</a>
            <a href="Logout.aspx">Logout</a>
        </nav>

    </header>

    <!-- PAGE HEADING -->
    <section class="page-heading">
        <h1>Book Your Appointment</h1>
        <h2>University Student Services</h2>
        <p>Select an appointment slot and submit your service request.</p>
    </section>

    <!-- MAIN CONTENT -->
    <main class="booking-container">

        <div class="booking-grid">

            <!-- LEFT: CALENDAR -->
            <section class="booking-card">

                <div class="calendar-top">
                    <h3 id="calendarMonth">Appointment Calendar</h3>

                    <div class="calendar-arrows">
                        <button type="button" id="prevMonth">&#8249;</button>
                        <button type="button" id="nextMonth">&#8250;</button>
                    </div>
                </div>

                <div class="calendar-grid" id="calendarGrid">

                    <div class="calendar-weekday">Sun</div>
                    <div class="calendar-weekday">Mon</div>
                    <div class="calendar-weekday">Tue</div>
                    <div class="calendar-weekday">Wed</div>
                    <div class="calendar-weekday">Thu</div>
                    <div class="calendar-weekday">Fri</div>
                    <div class="calendar-weekday">Sat</div>

                </div>

                <div class="calendar-legend">
                    <div class="legend-item">
                        <span class="legend-dot legend-green"></span>
                        Calendar dates
                    </div>

                    <div class="legend-item">
                        <span class="legend-dot legend-blue"></span>
                        Today
                    </div>
                </div>

                <div class="slot-note">
                    <strong>Appointment scheduling</strong>
                    Please select your actual available appointment date and time from the slot list in the next panel.
                </div>

            </section>

            <!-- MIDDLE: AVAILABLE SLOT -->
            <section class="booking-card slot-card">

                <h3>Available Appointment</h3>

                <p class="card-subtitle">
                    Choose your preferred appointment slot.
                </p>

                <div class="slot-field">

                    <label for="ddlSlot">Available date and time</label>

                    <asp:DropDownList
                        ID="ddlSlot"
                        runat="server"
                        CssClass="slot-dropdown" />

                </div>

                <div class="slot-note">
                    <strong>Choose a suitable time</strong>
                    Only available slots are displayed. Slots already booked by other students will not be available.
                </div>

                <div class="slot-note">
                    <strong>Appointment status</strong>
                    Your request will be submitted for approval. You can track its status through My Appointments.
                </div>

            </section>

            <!-- RIGHT: BOOKING DETAILS -->
            <section class="booking-card form-card">

                <h3>Appointment Details</h3>

                <p class="form-intro">
                    Provide the service you need and explain your request so the university department can assist you.
                </p>

                <div class="help-notice">
                    <h4>Campus Helpdesk</h4>
                    <p>
                        Choose the appropriate service category and provide clear details about your issue or requirement.
                    </p>
                </div>

                <!-- SERVICE CATEGORY -->
                <div class="form-field">

                    <label for="ddlCategory">Service Category *</label>

                    <asp:DropDownList
                        ID="ddlCategory"
                        runat="server"
                        CssClass="form-control" />

                </div>

                <!-- DESCRIPTION -->
                <div class="form-field">

                    <label for="txtDescription">Describe Your Request *</label>

                    <asp:TextBox
                        ID="txtDescription"
                        runat="server"
                        CssClass="form-control description-box"
                        TextMode="MultiLine"
                        Rows="5"
                        placeholder="Explain your issue or request in detail..." />

                </div>

                <!-- SUBMIT -->
                <asp:Button
                    ID="btnBook"
                    runat="server"
                    Text="Submit Appointment Request"
                    CssClass="submit-btn"
                    OnClick="btnBook_Click" />

                <!-- MESSAGE -->
                <asp:Label
                    ID="lblMessage"
                    runat="server"
                    CssClass="message" />

            </section>

        </div>

    </main>

    <footer class="footer">
        Campus Helpdesk | University Appointment Management System
    </footer>

</form>

<!-- CALENDAR DISPLAY SCRIPT -->
<script>
    (function () {

        const monthNames = [
            "January", "February", "March", "April",
            "May", "June", "July", "August",
            "September", "October", "November", "December"
        ];

        const grid = document.getElementById("calendarGrid");
        const monthLabel = document.getElementById("calendarMonth");

        const today = new Date();
        let currentMonth = new Date(today.getFullYear(), today.getMonth(), 1);

        function renderCalendar() {

            // Preserve weekday headings
            grid.innerHTML = "";

            const weekdays = ["Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat"];

            weekdays.forEach(function (day) {
                const header = document.createElement("div");
                header.className = "calendar-weekday";
                header.textContent = day;
                grid.appendChild(header);
            });

            const year = currentMonth.getFullYear();
            const month = currentMonth.getMonth();

            monthLabel.textContent = monthNames[month] + " " + year;

            const firstDay = new Date(year, month, 1).getDay();
            const daysInMonth = new Date(year, month + 1, 0).getDate();

            // Empty cells before month begins
            for (let i = 0; i < firstDay; i++) {
                const empty = document.createElement("div");
                empty.className = "calendar-day empty";
                grid.appendChild(empty);
            }

            // Month dates
            for (let day = 1; day <= daysInMonth; day++) {

                const cell = document.createElement("div");
                cell.className = "calendar-day";
                cell.textContent = day;

                const isToday =
                    day === today.getDate() &&
                    month === today.getMonth() &&
                    year === today.getFullYear();

                if (isToday) {
                    cell.classList.add("today");
                }

                // Visual calendar only; actual availability comes from ddlSlot.
                if (!isToday && (day % 5 === 0 || day % 7 === 0)) {
                    cell.classList.add("sample-event");
                }

                grid.appendChild(cell);
            }
        }

        document.getElementById("prevMonth").addEventListener("click", function () {
            currentMonth.setMonth(currentMonth.getMonth() - 1);
            renderCalendar();
        });

        document.getElementById("nextMonth").addEventListener("click", function () {
            currentMonth.setMonth(currentMonth.getMonth() + 1);
            renderCalendar();
        });

        renderCalendar();

    })();
</script>

</body>
</html>
