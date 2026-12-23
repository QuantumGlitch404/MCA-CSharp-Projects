
<%@ Page Language="C#" AutoEventWireup="true" CodeFile="UserDashboard.aspx.cs" Inherits="UserDashboard" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Student Dashboard</title>
    <meta name="viewport" content="width=device-width, initial-scale=1" />

    <style>
        * {
            margin: 0;
            padding: 0;
            box-sizing: border-box;
        }

        body {
            font-family: Arial, Helvetica, sans-serif;
            background: #f3f5f9;
            color: #1b2435;
        }

        a {
            text-decoration: none;
        }

        .main-layout {
            display: flex;
            min-height: 100vh;
        }

        /* LEFT SIDEBAR */
        .sidebar {
            width: 245px;
            background: #07152e;
            color: white;
            min-height: 100vh;
            padding: 25px 16px;
            flex-shrink: 0;
        }

        .university-name {
            font-size: 21px;
            font-weight: bold;
            padding: 15px 10px 30px;
            color: #ffffff;
            text-align: center;
            word-break: break-word;
        }

        .sidebar-menu {
            display: flex;
            flex-direction: column;
            gap: 8px;
        }

        .sidebar-menu a {
            display: block;
            color: #cbd5e1;
            padding: 14px 15px;
            border-radius: 7px;
            font-size: 14px;
            transition: 0.2s;
        }

        .sidebar-menu a:hover,
        .sidebar-menu a.active {
            background: #1d3155;
            color: white;
        }

        .sidebar-menu a.active {
            border-left: 4px solid #4da3ff;
        }

        .menu-icon {
            display: inline-block;
            width: 27px;
        }

        /* MAIN CONTENT */
        .main-content {
            flex: 1;
            min-width: 0;
        }

        /* TOP NAVBAR */
        .top-navbar {
            height: 72px;
            background: #07152e;
            display: flex;
            align-items: center;
            justify-content: flex-end;
            padding: 0 30px;
            gap: 12px;
        }

        .top-navbar a {
            color: white;
            font-size: 13px;
            padding: 11px 15px;
            border-radius: 6px;
        }

        .top-navbar a:hover {
            background: #1d3155;
        }

        .top-navbar .book-btn {
            background: #2563eb;
        }

        .top-navbar .book-btn:hover {
            background: #1d4ed8;
        }

        /* PAGE CONTAINER */
        .dashboard-container {
            padding: 25px;
            max-width: 1600px;
            margin: auto;
        }

        .welcome-section {
            background: white;
            padding: 25px;
            border-radius: 12px;
            margin-bottom: 22px;
            box-shadow: 0 3px 12px rgba(0,0,0,0.04);
        }

        .welcome-section h1 {
            font-size: 25px;
            margin-bottom: 9px;
            color: #172238;
        }

        .welcome-section p {
            color: #758196;
            font-size: 14px;
        }

        /* SUMMARY CARDS */
        .stats-grid {
            display: grid;
            grid-template-columns: repeat(3, 1fr);
            gap: 18px;
            margin-bottom: 22px;
        }

        .stat-card {
            padding: 23px;
            border-radius: 12px;
            color: white;
            min-height: 125px;
        }

        .stat-card h3 {
            font-size: 14px;
            font-weight: normal;
            margin-bottom: 16px;
        }

        .stat-card h2 {
            font-size: 32px;
        }

        .stat-total {
            background: #1d2e52;
        }

        .stat-pending {
            background: #2563eb;
        }

        .stat-approved {
            background: #0f766e;
        }

        /* GENERAL CARDS */
        .dashboard-card {
            background: white;
            border-radius: 12px;
            padding: 20px;
            margin-bottom: 22px;
            box-shadow: 0 3px 12px rgba(0,0,0,0.04);
        }

        .card-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 17px;
            gap: 10px;
        }

        .card-header h2 {
            font-size: 17px;
            color: #172238;
        }

        .card-header span {
            font-size: 12px;
            color: #8791a2;
        }

        /* TABLES */
        .table-wrapper {
            width: 100%;
            overflow-x: auto;
        }

        .dashboard-table {
            width: 100%;
            border-collapse: collapse;
            min-width: 600px;
        }

        .dashboard-table th {
            background: #14294b;
            color: white;
            padding: 12px;
            font-size: 12px;
            text-align: left;
        }

        .dashboard-table td {
            padding: 12px;
            border-bottom: 1px solid #e8edf3;
            font-size: 12px;
            color: #46546a;
        }

        .dashboard-table tr:hover td {
            background: #f8fafc;
        }

        /* TWO COLUMN LAYOUT */
        .two-column {
            display: grid;
            grid-template-columns: 1.6fr 1fr;
            gap: 22px;
            align-items: start;
        }

        .two-column.equal {
            grid-template-columns: 1fr 1fr;
        }

        /* COURSES */
        .course-item {
            padding: 14px 0;
            border-bottom: 1px solid #edf0f4;
        }

        .course-item:last-child {
            border-bottom: none;
        }

        .course-item h3 {
            font-size: 14px;
            color: #25344e;
            margin-bottom: 5px;
        }

        .course-item p {
            font-size: 12px;
            color: #8691a3;
        }

        /* ASSIGNMENTS */
        .assignment-item {
            padding: 14px 0;
            border-bottom: 1px solid #edf0f4;
        }

        .assignment-item:last-child {
            border-bottom: none;
        }

        .assignment-item h3 {
            font-size: 13px;
            margin-bottom: 7px;
            color: #273650;
        }

        .assignment-item p {
            font-size: 12px;
            color: #8791a2;
            margin-bottom: 8px;
        }

        .due-date {
            color: #dc4c4c !important;
        }

        .view-btn {
            display: inline-block;
            padding: 7px 12px;
            background: #18345c;
            color: white;
            border-radius: 5px;
            font-size: 11px;
        }

        /* ANNOUNCEMENTS */
        .announcement-item {
            display: flex;
            gap: 12px;
            padding: 13px 0;
            border-bottom: 1px solid #edf0f4;
        }

        .announcement-item:last-child {
            border-bottom: none;
        }

        .announcement-icon {
            width: 34px;
            height: 34px;
            border-radius: 7px;
            background: #e8eef9;
            color: #17365e;
            display: flex;
            align-items: center;
            justify-content: center;
            font-weight: bold;
            flex-shrink: 0;
        }

        .announcement-item h3 {
            font-size: 13px;
            margin-bottom: 5px;
        }

        .announcement-item p {
            font-size: 11px;
            color: #8993a3;
            line-height: 1.5;
        }

        /* ACADEMIC CALENDAR */
        .calendar-list {
            display: flex;
            flex-direction: column;
            gap: 13px;
        }

        .calendar-item {
            padding: 12px;
            background: #f5f7fb;
            border-radius: 8px;
        }

        .calendar-item h3 {
            font-size: 13px;
            margin-bottom: 5px;
            color: #263650;
        }

        .calendar-item p {
            font-size: 12px;
            color: #7b8799;
        }

        /* EVENT CALENDAR */
        .event-calendar {
            display: grid;
            grid-template-columns: repeat(7, 1fr);
            gap: 5px;
            text-align: center;
        }

        .calendar-day-name {
            padding: 8px 2px;
            font-size: 10px;
            font-weight: bold;
            color: #64748b;
        }

        .calendar-date {
            padding: 10px 3px;
            font-size: 11px;
            border-radius: 6px;
            color: #334155;
        }

        .calendar-date:hover {
            background: #e9eef7;
        }

        .calendar-date.event {
            background: #e0eaff;
            color: #1d4ed8;
            font-weight: bold;
        }

        .calendar-date.today {
            background: #1d3155;
            color: white;
        }

        .calendar-note {
            font-size: 11px;
            color: #8490a3;
            margin-top: 12px;
        }

        /* BUTTONS */
        .action-buttons {
            display: flex;
            flex-wrap: wrap;
            gap: 10px;
            margin-top: 18px;
        }

        .btn {
            display: inline-block;
            padding: 11px 16px;
            background: #2563eb;
            color: white;
            border-radius: 6px;
            font-size: 13px;
        }

        .btn-secondary {
            background: #1e293b;
        }

        /* FOOTER */
        .footer {
            text-align: center;
            color: #9aa4b3;
            padding: 20px;
            font-size: 12px;
        }

        /* RESPONSIVE */
        @media (max-width: 1100px) {
            .sidebar {
                width: 210px;
            }

            .two-column {
                grid-template-columns: 1fr;
            }
        }

        @media (max-width: 750px) {
            .main-layout {
                flex-direction: column;
            }

            .sidebar {
                width: 100%;
                min-height: auto;
                padding: 12px;
            }

            .university-name {
                padding: 10px;
                font-size: 18px;
            }

            .sidebar-menu {
                flex-direction: row;
                flex-wrap: wrap;
                justify-content: center;
            }

            .sidebar-menu a {
                padding: 10px;
                font-size: 12px;
            }

            .top-navbar {
                height: auto;
                padding: 12px;
                justify-content: center;
                flex-wrap: wrap;
            }

            .top-navbar a {
                padding: 9px 10px;
                font-size: 12px;
            }

            .dashboard-container {
                padding: 15px;
            }

            .stats-grid {
                grid-template-columns: 1fr;
                gap: 12px;
            }

            .welcome-section h1 {
                font-size: 21px;
            }
        }
    </style>
</head>

<body>
<form id="form1" runat="server">

<div class="main-layout">

    <!-- LEFT SIDEBAR -->
    <aside class="sidebar">

        <div class="university-name">
            JAIPUR NATIONAL UNIVERSITY 
        </div>

        <nav class="sidebar-menu">

            <a href="UserDashboard.aspx" class="active">
                <span class="menu-icon"></span> Dashboard
            </a>

            <a href="Courses.aspx">
                <span class="menu-icon"></span> Courses
            </a>

            <a href="Attendance.aspx">
                <span class="menu-icon"></span> Attendance
            </a>

            <a href="TimeTable.aspx">
                <span class="menu-icon"></span> Time Table
            </a>

            <a href="Complaint.aspx">
                <span class="menu-icon"></span> Complaint
            </a>

            <a href="Logout.aspx">
                <span class="menu-icon"></span> Logout
            </a>

        </nav>
    </aside>

    <!-- MAIN CONTENT -->
    <main class="main-content">

        <!-- TOP NAVBAR -->
        <div class="top-navbar">

            <a class="book-btn" href="BookAppointment.aspx">
                Book Appointment
            </a>

            <a href="MyAppointments.aspx">
                My Appointments
            </a>

            <a href="Profile.aspx">
                Profile
            </a>

        </div>

        <div class="dashboard-container">

            <!-- WELCOME SECTION -->
            <section class="welcome-section">

                <h1>
                    Welcome,
                    <asp:Literal ID="litName" runat="server" />
                </h1>

                <p>MCA Student Dashboard | Manage your academic activities and campus services.</p>

                <div class="action-buttons">
                    <a class="btn" href="BookAppointment.aspx">Book an Appointment</a>
                    <a class="btn btn-secondary" href="MyAppointments.aspx">View My Appointments</a>
                </div>

            </section>

            <!-- APPOINTMENT STATISTICS -->
            <section class="stats-grid">

                <div class="stat-card stat-total">
                    <h3>Total Requests</h3>
                    <h2>
                        <asp:Literal ID="litTotal" runat="server" />
                    </h2>
                </div>

                <div class="stat-card stat-pending">
                    <h3>Pending Requests</h3>
                    <h2>
                        <asp:Literal ID="litPending" runat="server" />
                    </h2>
                </div>

                <div class="stat-card stat-approved">
                    <h3>Approved Requests</h3>
                    <h2>
                        <asp:Literal ID="litApproved" runat="server" />
                    </h2>
                </div>

            </section>

            <!-- TODAY'S CLASSES -->
            <section class="dashboard-card">

                <div class="card-header">
                    <h2>Today's Classes</h2>
                    <span>MCA Semester</span>
                </div>

                <div class="table-wrapper">

                    <table class="dashboard-table">

                        <thead>
                            <tr>
                                <th>Time</th>
                                <th>Subject</th>
                                <th>Room</th>
                                <th>Faculty</th>
                            </tr>
                        </thead>

                        <tbody>
                            <tr>
                                <td>09:00 - 10:00 AM</td>
                                <td>Data Structures</td>
                                <td>Room 101</td>
                                <td>Prof. Faculty 1</td>
                            </tr>

                            <tr>
                                <td>10:00 - 11:00 AM</td>
                                <td>Database Management</td>
                                <td>Lab 02</td>
                                <td>Prof. Faculty 2</td>
                            </tr>

                            <tr>
                                <td>11:00 - 12:00 PM</td>
                                <td>Java Programming</td>
                                <td>Room 102</td>
                                <td>Prof. Faculty 3</td>
                            </tr>

                            <tr>
                                <td>01:00 - 02:00 PM</td>
                                <td>Operating Systems</td>
                                <td>Room 103</td>
                                <td>Prof. Faculty 4</td>
                            </tr>

                            <tr>
                                <td>02:00 - 03:00 PM</td>
                                <td>Computer Networks</td>
                                <td>Lab 01</td>
                                <td>Prof. Faculty 5</td>
                            </tr>
                        </tbody>

                    </table>

                </div>

            </section>

            <!-- MCA WEEKLY TIMETABLE -->
            <section class="dashboard-card">

                <div class="card-header">
                    <h2>MCA Student Weekly Timetable</h2>
                    <span>Monday - Saturday</span>
                </div>

                <div class="table-wrapper">

                    <table class="dashboard-table">

                        <thead>
                            <tr>
                                <th>Time</th>
                                <th>Monday</th>
                                <th>Tuesday</th>
                                <th>Wednesday</th>
                                <th>Thursday</th>
                                <th>Friday</th>
                                <th>Saturday</th>
                            </tr>
                        </thead>

                        <tbody>

                            <tr>
                                <td>09:00 - 10:00</td>
                                <td>Data Structures</td>
                                <td>Java</td>
                                <td>DBMS</td>
                                <td>Networks</td>
                                <td>Python</td>
                                <td>Library</td>
                            </tr>

                            <tr>
                                <td>10:00 - 11:00</td>
                                <td>DBMS</td>
                                <td>Operating Systems</td>
                                <td>Java</td>
                                <td>Data Structures</td>
                                <td>Networks</td>
                                <td>Practical</td>
                            </tr>

                            <tr>
                                <td>11:00 - 12:00</td>
                                <td>Java</td>
                                <td>DBMS Lab</td>
                                <td>Networks</td>
                                <td>Python</td>
                                <td>Operating Systems</td>
                                <td>Seminar</td>
                            </tr>

                            <tr>
                                <td>12:00 - 01:00</td>
                                <td colspan="6" style="text-align:center;background:#fff8e8;">
                                    Lunch Break
                                </td>
                            </tr>

                            <tr>
                                <td>01:00 - 02:00</td>
                                <td>Operating Systems</td>
                                <td>Networks</td>
                                <td>Python</td>
                                <td>Java Lab</td>
                                <td>DBMS</td>
                                <td>Project Work</td>
                            </tr>

                            <tr>
                                <td>02:00 - 03:00</td>
                                <td>Python</td>
                                <td>Data Structures</td>
                                <td>Java Lab</td>
                                <td>Operating Systems</td>
                                <td>Project Work</td>
                                <td>Mentoring</td>
                            </tr>

                        </tbody>

                    </table>

                </div>

            </section>

            <!-- COURSES AND ASSIGNMENTS -->
            <div class="two-column equal">

                <!-- COURSES -->
                <section class="dashboard-card">

                    <div class="card-header">
                        <h2>Courses</h2>
                        <span>My Subjects</span>
                    </div>

                    <div class="course-item">
                        <h3>Data Structures</h3>
                        <p>MCA Core Subject</p>
                    </div>

                    <div class="course-item">
                        <h3>Database Management Systems</h3>
                        <p>MCA Core Subject</p>
                    </div>

                    <div class="course-item">
                        <h3>Java Programming</h3>
                        <p>Programming Subject</p>
                    </div>

                    <div class="course-item">
                        <h3>Operating Systems</h3>
                        <p>MCA Core Subject</p>
                    </div>

                    <div class="course-item">
                        <h3>Computer Networks</h3>
                        <p>MCA Core Subject</p>
                    </div>

                </section>

                <!-- ASSIGNMENTS -->
                <section class="dashboard-card">

                    <div class="card-header">
                        <h2>Assignments</h2>
                        <span>Upcoming Work</span>
                    </div>

                    <div class="assignment-item">
                        <h3>Data Structures - Assignment 1</h3>
                        <p>Topic: Linked Lists</p>
                        <p class="due-date">Due: 25 November</p>
                        <a href="#" class="view-btn">View</a>
                    </div>

                    <div class="assignment-item">
                        <h3>DBMS - Assignment 2</h3>
                        <p>Topic: SQL Queries</p>
                        <p class="due-date">Due: 27 November</p>
                        <a href="#" class="view-btn">View</a>
                    </div>

                    <div class="assignment-item">
                        <h3>Java - Assignment 3</h3>
                        <p>Topic: Object Oriented Programming</p>
                        <p class="due-date">Due: 30 November</p>
                        <a href="#" class="view-btn">View</a>
                    </div>

                </section>

            </div>

            <!-- ANNOUNCEMENTS AND ACADEMIC CALENDAR -->
            <div class="two-column equal">

                <!-- ANNOUNCEMENTS -->
                <section class="dashboard-card">

                    <div class="card-header">
                        <h2>Announcements</h2>
                        <span>Latest Updates</span>
                    </div>

                    <div class="announcement-item">
                        <div class="announcement-icon">A</div>
                        <div>
                            <h3>Welcome to MCA</h3>
                            <p>Welcome students to the new academic session. Please check your timetable regularly.</p>
                        </div>
                    </div>

                    <div class="announcement-item">
                        <div class="announcement-icon">N</div>
                        <div>
                            <h3>Assignment Submission</h3>
                            <p>Submit your assignments before the deadline provided by your faculty.</p>
                        </div>
                    </div>

                    <div class="announcement-item">
                        <div class="announcement-icon">E</div>
                        <div>
                            <h3>Examination Notice</h3>
                            <p>Students are advised to check examination-related updates regularly.</p>
                        </div>
                    </div>

                    <div class="announcement-item">
                        <div class="announcement-icon">C</div>
                        <div>
            <h3>Campus Notice</h3>
            <p>Check campus notices for upcoming events and important academic information.</p>
                        </div>
                    </div>

                </section>

                <!-- ACADEMIC CALENDAR -->
                <section class="dashboard-card">

                    <div class="card-header">
                        <h2>Academic Calendar</h2>
                        <span>Academic Events</span>
                    </div>

                    <div class="calendar-list">

                        <div class="calendar-item">
                            <h3>Semester Begins</h3>
                            <p>Academic session commencement</p>
                        </div>

                        <div class="calendar-item">
                            <h3>Internal Assessment</h3>
                            <p>Internal examination period</p>
                        </div>

                        <div class="calendar-item">
                            <h3>Practical Examination</h3>
                            <p>Lab and practical assessment</p>
                        </div>

                        <div class="calendar-item">
                            <h3>End Semester Examination</h3>
                            <p>Final semester examinations</p>
                        </div>

                        <div class="calendar-item">
                            <h3>Semester Break</h3>
                            <p>Semester holidays</p>
                        </div>

                    </div>

                </section>

            </div>

            <!-- EVENT CALENDAR -->
            <section class="dashboard-card">

                <div class="card-header">
                    <h2>Event Calendar</h2>
                    <span>Monthly View</span>
                </div>

                <div class="event-calendar">

                    <div class="calendar-day-name">SUN</div>
                    <div class="calendar-day-name">MON</div>
                    <div class="calendar-day-name">TUE</div>
                    <div class="calendar-day-name">WED</div>
                    <div class="calendar-day-name">THU</div>
                    <div class="calendar-day-name">FRI</div>
                    <div class="calendar-day-name">SAT</div>

                    <div class="calendar-date"> </div>
                    <div class="calendar-date"> </div>
                    <div class="calendar-date"> </div>
                    <div class="calendar-date"> </div>
                    <div class="calendar-date"> </div>
                    <div class="calendar-date"> </div>
                    <div class="calendar-date">1</div>

                    <div class="calendar-date">2</div>
                    <div class="calendar-date">3</div>
                    <div class="calendar-date">4</div>
                    <div class="calendar-date">5</div>
                    <div class="calendar-date">6</div>
                    <div class="calendar-date event">7</div>
                    <div class="calendar-date">8</div>

                    <div class="calendar-date">9</div>
                    <div class="calendar-date">10</div>
                    <div class="calendar-date">11</div>
                    <div class="calendar-date">12</div>
                    <div class="calendar-date">13</div>
                    <div class="calendar-date">14</div>
                    <div class="calendar-date event">15</div>

                    <div class="calendar-date">16</div>
                    <div class="calendar-date">17</div>
                    <div class="calendar-date">18</div>
                    <div class="calendar-date">19</div>
                    <div class="calendar-date today">20</div>
                    <div class="calendar-date">21</div>
                    <div class="calendar-date">22</div>

                    <div class="calendar-date">23</div>
                    <div class="calendar-date event">24</div>
                    <div class="calendar-date">25</div>
                    <div class="calendar-date">26</div>
                    <div class="calendar-date">27</div>
                    <div class="calendar-date">28</div>
                    <div class="calendar-date">29</div>

                    <div class="calendar-date">30</div>
                    <div class="calendar-date"> </div>
                    <div class="calendar-date"> </div>
                    <div class="calendar-date"> </div>
                    <div class="calendar-date"> </div>
                    <div class="calendar-date"> </div>
                    <div class="calendar-date"> </div>

                </div>

                <p class="calendar-note">
                    Highlighted dates indicate scheduled academic events.
                </p>

            </section>

            <div class="footer">
                Student Dashboard | University Portal
            </div>

        </div>

    </main>

</div>

</form>
</body>
</html>
