
<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MyAppointments.aspx.cs" Inherits="MyAppointments" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>My Appointments | Campus Helpdesk</title>
    <meta name="viewport" content="width=device-width, initial-scale=1" />

<style>
    * {
        box-sizing: border-box;
    }

    body {
        margin: 0;
        font-family: "Segoe UI", Arial, sans-serif;
        background: #f3f6fc;
        color: #1e293b;
    }

    /* NAVBAR */
    .navbar {
        height: 70px;
        background: #14264f;
        display: flex;
        align-items: center;
        justify-content: space-between;
        padding: 0 5%;
        color: white;
    }

    .brand {
        color: white;
        font-size: 20px;
        font-weight: 700;
        text-decoration: none;
    }

    .nav-links {
        display: flex;
        align-items: center;
        gap: 26px;
    }

    .nav-links a {
        color: white;
        text-decoration: none;
        font-size: 14px;
        font-weight: 600;
        transition: .2s;
    }

    .nav-links a:hover {
        color: #bcd3ff;
    }

    /* MAIN */
    .main-container {
        max-width: 1400px;
        width: 94%;
        margin: 35px auto;
    }

    /* WELCOME BANNER */
    .welcome-banner {
        background: linear-gradient(120deg, #14264f, #254c88);
        border-radius: 22px;
        padding: 34px;
        color: white;
        display: flex;
        justify-content: space-between;
        align-items: center;
        gap: 25px;
        position: relative;
        overflow: hidden;
        margin-bottom: 28px;
    }

    .welcome-banner:after {
        content: "";
        position: absolute;
        width: 230px;
        height: 230px;
        border: 1px solid rgba(255,255,255,.10);
        border-radius: 50%;
        right: 40px;
        top: -90px;
        box-shadow: 0 0 0 35px rgba(255,255,255,.035),
                    0 0 0 70px rgba(255,255,255,.025);
        pointer-events: none;
    }

    .welcome-content {
        position: relative;
        z-index: 1;
    }

    .welcome-content h1 {
        margin: 0 0 12px;
        font-size: 30px;
        font-weight: 700;
    }

    .welcome-content p {
        margin: 0;
        color: #d5e2f7;
        font-size: 14px;
        line-height: 1.7;
    }

    .book-btn {
        background: white;
        color: #20477e;
        text-decoration: none;
        padding: 14px 20px;
        border-radius: 11px;
        font-size: 14px;
        font-weight: 700;
        white-space: nowrap;
        position: relative;
        z-index: 2;
        transition: .2s;
    }

    .book-btn:hover {
        background: #eaf1ff;
        transform: translateY(-2px);
    }

    /* STATS */
    .stats-grid {
        display: grid;
        grid-template-columns: repeat(4, 1fr);
        gap: 18px;
        margin-bottom: 30px;
    }

    .stat-card {
        background: white;
        border-radius: 17px;
        padding: 22px;
        box-shadow: 0 5px 20px rgba(27,43,74,.035);
        display: flex;
        align-items: center;
        gap: 16px;
        border: 1px solid #edf0f6;
    }

    .stat-icon {
        width: 48px;
        height: 48px;
        border-radius: 14px;
        display: flex;
        align-items: center;
        justify-content: center;
        font-size: 21px;
        flex-shrink: 0;
    }

    .icon-blue {
        background: #eaf1ff;
        color: #3563c9;
    }

    .icon-orange {
        background: #fff3df;
        color: #bc852b;
    }

    .icon-green {
        background: #e6f7ef;
        color: #27936a;
    }

    .icon-red {
        background: #fff0f0;
        color: #cf5757;
    }

    .stat-info p {
        margin: 0 0 6px;
        font-size: 13px;
        color: #8490a3;
    }

    .stat-info h2 {
        margin: 0;
        font-size: 26px;
        color: #23344f;
    }

    /* CONTENT PANEL */
    .content-panel {
        background: white;
        border-radius: 20px;
        padding: 28px;
        box-shadow: 0 6px 25px rgba(27,43,74,.04);
        border: 1px solid #edf0f6;
    }

    .panel-header {
        display: flex;
        justify-content: space-between;
        align-items: center;
        flex-wrap: wrap;
        gap: 15px;
        margin-bottom: 24px;
    }

    .panel-title h2 {
        margin: 0 0 7px;
        font-size: 23px;
        color: #1e2e47;
    }

    .panel-title p {
        margin: 0;
        color: #8994a7;
        font-size: 13px;
    }

    /* SEARCH */
    .search-box {
        position: relative;
        min-width: 240px;
    }

    .search-box input {
        width: 100%;
        border: 1px solid #e0e6ef;
        border-radius: 10px;
        padding: 12px 15px;
        font-size: 13px;
        outline: none;
        background: #fafcff;
    }

    .search-box input:focus {
        border-color: #6087df;
        box-shadow: 0 0 0 3px rgba(96,135,223,.09);
    }

    /* FILTERS */
    .filter-bar {
        display: flex;
        flex-wrap: wrap;
        gap: 10px;
        margin-bottom: 28px;
    }

    .filter-btn {
        border: 1px solid #e3e8f0;
        background: white;
        color: #64748b;
        padding: 9px 16px;
        border-radius: 9px;
        font-size: 13px;
        cursor: pointer;
        transition: .2s;
    }

    .filter-btn:hover {
        background: #f2f6ff;
        color: #3563c9;
    }

    .filter-btn.active {
        background: #244b87;
        color: white;
        border-color: #244b87;
    }

    /* TIMELINE */
    .timeline {
        position: relative;
        padding-left: 35px;
    }

    .timeline:before {
        content: "";
        position: absolute;
        left: 15px;
        top: 10px;
        bottom: 10px;
        width: 2px;
        background: #e3eaf5;
    }

    .timeline-item {
        position: relative;
        margin-bottom: 25px;
    }

    .timeline-item:last-child {
        margin-bottom: 0;
    }

    .timeline-marker {
        position: absolute;
        left: -35px;
        top: 22px;
        width: 32px;
        height: 32px;
        border-radius: 50%;
        background: #eaf1ff;
        border: 4px solid white;
        box-shadow: 0 0 0 1px #d9e5fa;
        z-index: 2;
    }

    .timeline-marker.pending {
        background: #ffefcf;
        box-shadow: 0 0 0 1px #f5ddb1;
    }

    .timeline-marker.approved {
        background: #d8f4e5;
        box-shadow: 0 0 0 1px #b8e6ce;
    }

    .timeline-marker.cancelled {
        background: #ffe0e0;
        box-shadow: 0 0 0 1px #f4c5c5;
    }

    .timeline-marker.completed {
        background: #e6defc;
        box-shadow: 0 0 0 1px #d1c1f5;
    }

    /* APPOINTMENT CARD */
    .appointment-card {
        border: 1px solid #e8edf5;
        border-radius: 16px;
        padding: 22px;
        background: #ffffff;
        transition: .25s;
    }

    .appointment-card:hover {
        border-color: #d4e1f6;
        box-shadow: 0 7px 20px rgba(30,64,120,.06);
        transform: translateY(-2px);
    }

    .appointment-top {
        display: flex;
        justify-content: space-between;
        align-items: flex-start;
        gap: 15px;
        margin-bottom: 15px;
    }

    .appointment-title {
        font-size: 17px;
        font-weight: 700;
        color: #263650;
        margin-bottom: 6px;
    }

    .appointment-id {
        font-size: 12px;
        color: #98a3b5;
    }

    /* STATUS BADGES */
    .status-badge {
        display: inline-block;
        padding: 7px 12px;
        border-radius: 20px;
        font-size: 11px;
        font-weight: 700;
        white-space: nowrap;
    }

    .status-pending {
        background: #fff4dc;
        color: #a87318;
    }

    .status-approved {
        background: #e6f7ef;
        color: #23835c;
    }

    .status-cancelled {
        background: #fff0f0;
        color: #c74b4b;
    }

    .status-completed {
        background: #efe9ff;
        color: #7752b2;
    }

    .status-rejected {
        background: #ffe9e9;
        color: #bc4545;
    }

    .status-default {
        background: #edf2f8;
        color: #64748b;
    }

    /* APPOINTMENT DETAILS */
    .appointment-details {
        display: flex;
        flex-wrap: wrap;
        gap: 22px;
        margin-bottom: 16px;
    }

    .detail-item {
        display: flex;
        align-items: center;
        gap: 8px;
        color: #69778d;
        font-size: 13px;
    }

    .detail-icon {
        font-size: 15px;
    }

    .request-box {
        background: #f7f9fc;
        border-radius: 10px;
        padding: 14px;
        margin-top: 12px;
    }

    .request-label {
        font-size: 11px;
        text-transform: uppercase;
        letter-spacing: .7px;
        color: #98a3b5;
        font-weight: 700;
        margin-bottom: 7px;
    }

    .request-text {
        color: #56657b;
        font-size: 13px;
        line-height: 1.7;
        word-break: break-word;
    }

    /* CARD FOOTER */
    .appointment-footer {
        display: flex;
        justify-content: flex-end;
        align-items: center;
        border-top: 1px solid #edf0f5;
        padding-top: 15px;
        margin-top: 16px;
    }

    .cancel-btn {
        border: 1px solid #f0cccc;
        color: #c34e4e;
        background: #fff;
        border-radius: 8px;
        padding: 9px 15px;
        font-size: 12px;
        font-weight: 600;
        cursor: pointer;
        transition: .2s;
    }

    .cancel-btn:hover {
        background: #fff0f0;
    }

    /* EMPTY STATE */
    .empty-state {
        text-align: center;
        padding: 55px 20px;
        border: 1px dashed #dbe3ef;
        border-radius: 16px;
        background: #fafcff;
    }

    .empty-icon {
        width: 75px;
        height: 75px;
        margin: 0 auto 18px;
        background: #eaf1ff;
        border-radius: 22px;
        display: flex;
        align-items: center;
        justify-content: center;
        font-size: 32px;
    }

    .empty-state h3 {
        margin: 0 0 10px;
        color: #34445f;
        font-size: 20px;
    }

    .empty-state p {
        color: #8a96a8;
        font-size: 13px;
        line-height: 1.7;
        max-width: 400px;
        margin: 0 auto 22px;
    }

    .empty-book-btn {
        display: inline-block;
        text-decoration: none;
        background: #3563df;
        color: white;
        padding: 12px 20px;
        border-radius: 9px;
        font-size: 13px;
        font-weight: 600;
    }

    /* MESSAGE */
    .message {
        display: block;
        margin-bottom: 20px;
        font-size: 13px;
        color: #c54b4b;
    }

    .message.success {
        color: #18825c;
        background: #edf9f3;
        border-radius: 9px;
        padding: 12px 15px;
    }

    /* FOOTER */
    .footer {
        text-align: center;
        color: #98a3b5;
        padding: 30px 15px;
        font-size: 12px;
    }

    /* RESPONSIVE */
    @media (max-width: 1000px) {
        .stats-grid {
            grid-template-columns: repeat(2, 1fr);
        }
    }

    @media (max-width: 700px) {
        .navbar {
            height: auto;
            padding: 17px;
            flex-direction: column;
            gap: 15px;
        }

        .nav-links {
            flex-wrap: wrap;
            justify-content: center;
            gap: 14px;
        }

        .main-container {
            width: 94%;
            margin: 20px auto;
        }

        .welcome-banner {
            flex-direction: column;
            align-items: flex-start;
            padding: 25px;
        }

        .welcome-content h1 {
            font-size: 25px;
        }

        .stats-grid {
            gap: 10px;
        }

        .stat-card {
            padding: 15px;
            gap: 10px;
        }

        .stat-icon {
            width: 40px;
            height: 40px;
            font-size: 17px;
        }

        .stat-info h2 {
            font-size: 22px;
        }

        .content-panel {
            padding: 18px;
        }

        .panel-header {
            align-items: flex-start;
            flex-direction: column;
        }

        .search-box {
            width: 100%;
        }

        .appointment-card {
            padding: 16px;
        }

        .appointment-top {
            flex-direction: column;
        }

        .appointment-details {
            flex-direction: column;
            gap: 12px;
        }
    }
</style>
</head>

<body>

<form id="form1" runat="server">

    <!-- NAVBAR -->
    <header class="navbar">
        <a class="brand" href="UserDashboard.aspx">Campus Helpdesk</a>

        <nav class="nav-links">
            <a href="UserDashboard.aspx">Dashboard</a>
            <a href="BookAppointment.aspx">Book Appointment</a>
            <a href="Profile.aspx">Profile</a>
            <a href="Logout.aspx">Logout</a>
        </nav>
    </header>

    <main class="main-container">

        <!-- WELCOME BANNER -->
        <section class="welcome-banner">
            <div class="welcome-content">
                <h1>My Appointment Journey</h1>
                <p>Track your campus service requests and stay updated on every step.</p>
                <p style="margin-top:8px;">Your university services, all in one place.</p>
            </div>

            <a href="BookAppointment.aspx" class="book-btn">
                + Book New Appointment
            </a>
        </section>

        <!-- SUMMARY CARDS -->
        <section class="stats-grid">

            <div class="stat-card">
                <div class="stat-icon icon-blue">T</div>
                <div class="stat-info">
                    <p>Total Requests</p>
                    <h2><asp:Literal ID="litTotal" runat="server" /></h2>
                </div>
            </div>

            <div class="stat-card">
                <div class="stat-icon icon-orange">P</div>
                <div class="stat-info">
                    <p>Pending</p>
                    <h2><asp:Literal ID="litPending" runat="server" /></h2>
                </div>
            </div>

            <div class="stat-card">
                <div class="stat-icon icon-green">A</div>
                <div class="stat-info">
                    <p>Approved</p>
                    <h2><asp:Literal ID="litApproved" runat="server" /></h2>
                </div>
            </div>

            <div class="stat-card">
                <div class="stat-icon icon-red">C</div>
                <div class="stat-info">
                    <p>Cancelled</p>
                    <h2><asp:Literal ID="litCancelled" runat="server" /></h2>
                </div>
            </div>

        </section>

        <!-- APPOINTMENT PANEL -->
        <section class="content-panel">

            <div class="panel-header">

                <div class="panel-title">
                    <h2>Appointment Timeline</h2>
                    <p>View and manage your appointment requests.</p>
                </div>

                <div class="search-box">
                    <input type="text"
                           id="appointmentSearch"
                           placeholder="Search your appointments..."
                           onkeyup="filterAppointments()" />
                </div>

            </div>

            <asp:Label ID="lblMessage" runat="server" CssClass="message" />

            <!-- FILTER BUTTONS -->
            <div class="filter-bar">
                <button type="button" class="filter-btn active"
                        onclick="setFilter('all', this)">All</button>

                <button type="button" class="filter-btn"
                        onclick="setFilter('pending', this)">Pending</button>

                <button type="button" class="filter-btn"
                        onclick="setFilter('approved', this)">Approved</button>

                <button type="button" class="filter-btn"
                        onclick="setFilter('cancelled', this)">Cancelled</button>

                <button type="button" class="filter-btn"
                        onclick="setFilter('completed', this)">Completed</button>
            </div>

            <!-- TIMELINE -->
            <asp:Panel ID="pnlTimeline" runat="server">

                <div class="timeline" id="appointmentTimeline">

                    <asp:Repeater ID="rptAppointments" runat="server"
                        OnItemCommand="rptAppointments_ItemCommand">

                        <ItemTemplate>

                            <div class="timeline-item appointment-entry"
                                 data-status='<%# Eval("Status") %>'>

                                <div class='timeline-marker <%# GetStatusCss(Eval("Status")) %>'></div>

                                <div class="appointment-card">

                                    <div class="appointment-top">

                                        <div>
                                            <div class="appointment-title">
                                                <%# Server.HtmlEncode(Convert.ToString(Eval("CategoryName"))) %>
                                            </div>

                                            <div class="appointment-id">
                                                Appointment #<%# Eval("AppointmentID") %>
                                            </div>
                                        </div>

                                        <span class='status-badge <%# GetStatusCss(Eval("Status")) %>'>
                                            <%# Server.HtmlEncode(Convert.ToString(Eval("Status"))) %>
                                        </span>

                                    </div>

                                    <div class="appointment-details">

                                        <div class="detail-item">
                                            <span class="detail-icon">📅</span>
                                            <span>
                                                <%# Eval("SlotDate", "{0:dddd, dd MMM yyyy}") %>
                                            </span>
                                        </div>

                                        <div class="detail-item">
                                            <span class="detail-icon">◷</span>
                                            <span>
                                                <%# Server.HtmlEncode(Convert.ToString(Eval("StartTime"))) %>
                                            </span>
                                        </div>

                                    </div>

                                    <div class="request-box">

                                        <div class="request-label">Your Request</div>

                                        <div class="request-text">
                                            <%# Server.HtmlEncode(Convert.ToString(Eval("Description"))) %>
                                        </div>

                                    </div>

                                    <asp:Panel runat="server"
                                        Visible='<%# IsCancelable(Eval("Status")) %>'
                                        CssClass="appointment-footer">

                                        <asp:Button runat="server"
                                            Text="Cancel Appointment"
                                            CssClass="cancel-btn"
                                            CommandName="CancelRequest"
                                            CommandArgument='<%# Eval("AppointmentID") %>'
                                            OnClientClick="return confirm('Are you sure you want to cancel this appointment?');" />

                                    </asp:Panel>

                                </div>

                            </div>

                        </ItemTemplate>

                        </asp:Repeater>

                </div>

            </asp:Panel>

            <!-- EMPTY STATE -->
            <asp:Panel ID="pnlEmpty" runat="server" Visible="false">

                <div class="empty-state">

                    <div class="empty-icon">NA..</div>

                    <h3>No appointments yet</h3>

                    <p>
                        You haven't submitted any campus service appointment requests.
                        Book an appointment to get help from your university departments.
                    </p>

                    <a href="BookAppointment.aspx" class="empty-book-btn">
                        Book Your First Appointment
                    </a>

                </div>

            </asp:Panel>

            <!-- NO FILTER RESULTS -->
            <div id="noFilterResults" class="empty-state" style="display:none; padding:35px;">
                <div class="empty-icon">🔎</div>
                <h3>No matching appointments</h3>
                <p>Try changing your search text or status filter.</p>
            </div>

        </section>

    </main>

    <footer class="footer">
        Campus Helpdesk · University Appointment Management System
    </footer>

</form>

<!-- SEARCH AND STATUS FILTER -->
<script>
let currentFilter = "all";

function setFilter(status, button) {

    currentFilter = status;

    document.querySelectorAll(".filter-btn").forEach(function(btn) {
        btn.classList.remove("active");
    });

    button.classList.add("active");

    filterAppointments();
}

function filterAppointments() {

    const searchText = document.getElementById("appointmentSearch")
        .value.toLowerCase();

    const entries = document.querySelectorAll(".appointment-entry");

    let visibleCount = 0;

    entries.forEach(function(entry) {

        const status = entry.getAttribute("data-status").toLowerCase();
        const text = entry.innerText.toLowerCase();

        const matchesStatus =
            currentFilter === "all" || status === currentFilter;

        const matchesSearch =
            text.includes(searchText);

        if (matchesStatus && matchesSearch) {
            entry.style.display = "";
            visibleCount++;
        }
        else {
            entry.style.display = "none";
        }

    });

    const noResults = document.getElementById("noFilterResults");

    if (noResults) {
        noResults.style.display =
            entries.length > 0 && visibleCount === 0 ? "block" : "none";
    }
    }
</script>

</body>
</html>
