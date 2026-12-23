
<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Profile.aspx.cs" Inherits="UserProfilePage" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>My Profile | Campus Helpdesk</title>
    <link href="Styles/Site.css" rel="stylesheet" />

    <style>
        body {
            background: #f3f6fc;
            font-family: Arial, Helvetica, sans-serif;
            margin: 0;
            color: #172b4d;
        }

        .profile-page {
            max-width: 1150px;
            margin: 45px auto;
            padding: 0 22px;
        }

        .profile-heading {
            margin-bottom: 25px;
        }

        .profile-heading h1 {
            margin: 0 0 8px;
            font-size: 30px;
            color: #172b4d;
        }

        .profile-heading p {
            color: #718096;
            font-size: 15px;
            margin: 0;
        }

        .profile-layout {
            display: grid;
            grid-template-columns: 330px 1fr;
            gap: 25px;
            align-items: start;
        }

        .profile-card {
            background: #ffffff;
            border-radius: 18px;
            padding: 30px;
            box-shadow: 0 5px 24px rgba(26, 46, 82, 0.06);
            border: 1px solid #e8edf5;
        }

        .profile-left {
            text-align: center;
            padding: 35px 25px;
        }

        .profile-avatar {
            width: 105px;
            height: 105px;
            border-radius: 50%;
            background: linear-gradient(135deg, #1b2d59, #315ca8);
            color: #ffffff;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 38px;
            font-weight: bold;
            margin: 0 auto 20px;
            box-shadow: 0 8px 20px rgba(38, 78, 145, 0.2);
        }

        .profile-left h2 {
            font-size: 23px;
            margin: 0 0 8px;
            color: #172b4d;
        }

        .profile-subtitle {
            color: #8490a5;
            font-size: 14px;
            margin-bottom: 20px;
        }

        .profile-badge {
            display: inline-block;
            padding: 8px 14px;
            background: #edf4ff;
            color: #315ca8;
            border-radius: 20px;
            font-size: 13px;
            font-weight: 600;
        }

        .profile-divider {
            border: none;
            border-top: 1px solid #edf0f5;
            margin: 25px 0;
        }

        .profile-note {
            text-align: left;
            background: #f7f9fd;
            padding: 16px;
            border-radius: 12px;
            color: #66758c;
            font-size: 14px;
            line-height: 1.6;
        }

        .profile-note strong {
            color: #243b63;
            display: block;
            margin-bottom: 5px;
        }

        .profile-right h2 {
            font-size: 22px;
            margin: 0 0 8px;
        }

        .profile-description {
            color: #8792a5;
            font-size: 14px;
            margin-bottom: 28px;
        }

        .profile-field {
            margin-bottom: 22px;
        }

        .profile-field label {
            display: block;
            font-size: 14px;
            font-weight: 600;
            margin-bottom: 9px;
            color: #344563;
        }

        .profile-input {
            width: 100%;
            box-sizing: border-box;
            padding: 13px 15px;
            border: 1px solid #dbe2ed;
            border-radius: 10px;
            background: #ffffff;
            font-size: 15px;
            color: #263854;
            outline: none;
            transition: 0.2s;
        }

        .profile-input:focus {
            border-color: #4c78ce;
            box-shadow: 0 0 0 3px rgba(76, 120, 206, 0.12);
        }

        .profile-input[readonly] {
            background: #f5f7fb;
            color: #78869b;
            cursor: not-allowed;
        }

        .profile-save {
            background: #2457c5;
            color: white;
            border: none;
            border-radius: 9px;
            padding: 13px 23px;
            font-size: 14px;
            font-weight: 600;
            cursor: pointer;
            transition: 0.2s;
        }

        .profile-save:hover {
            background: #19449e;
            transform: translateY(-1px);
        }

        .profile-message {
            display: block;
            margin-top: 18px;
            font-size: 14px;
        }

        .profile-right .message.success {
            color: #218354;
        }

        @media (max-width: 800px) {
            .profile-layout {
                grid-template-columns: 1fr;
            }

            .profile-page {
                margin: 25px auto;
            }

            .profile-left {
                padding: 25px;
            }
        }

        @media (max-width: 500px) {
            .profile-card {
                padding: 22px;
            }

            .profile-heading h1 {
                font-size: 25px;
            }
        }
    </style>
</head>

<body>

<form id="form1" runat="server">

    <!-- Navigation -->
    <div class="nav">
        <a class="brand" href="UserDashboard.aspx">Campus Helpdesk</a>
        <a href="UserDashboard.aspx">Dashboard</a>
        <a href="BookAppointment.aspx">Book</a>
        <a href="MyAppointments.aspx">My Appointments</a>
        <a href="Logout.aspx">Logout</a>
    </div>

    <div class="profile-page">

        <!-- Page Heading -->
        <div class="profile-heading">
            <h1>My Profile</h1>
            <p>Manage your personal information and account details.</p>
        </div>

        <!-- Main Layout -->
        <div class="profile-layout">

            <!-- LEFT PROFILE CARD -->
            <div class="profile-card profile-left">

                <div class="profile-avatar">
                    <svg width="55" height="55" viewBox="0 0 24 24"
                         fill="none" stroke="white" stroke-width="1.7"
                         stroke-linecap="round" stroke-linejoin="round">
                        <circle cx="12" cy="8" r="4"></circle>
                        <path d="M5 21v-2a7 7 0 0 1 14 0v2"></path>
                    </svg>
                </div>

                <h2>Student Profile</h2>

                <div class="profile-subtitle">
                    Campus Helpdesk Account
                </div>

                <div class="profile-badge">
                    Personal Account
                </div>

                <hr class="profile-divider" />

                <div class="profile-note">
                    <strong>Profile Information</strong>
                    Keep your contact details updated so the university
                    support team can communicate with you regarding your
                    service requests and appointments.
                </div>

            </div>

            <!-- RIGHT EDIT PROFILE CARD -->
            <div class="profile-card profile-right">

                <h2>Personal Information</h2>

                <div class="profile-description">
                    Update your details below.
                </div>

                <!-- Full Name -->
                <div class="profile-field">
                    <label for="txtName">Full Name</label>

                    <asp:TextBox
                        ID="txtName"
                        runat="server"
                        CssClass="profile-input">
                    </asp:TextBox>
                </div>

                <!-- Email -->
                <div class="profile-field">
                    <label for="txtEmail">Email Address</label>

                    <asp:TextBox
                        ID="txtEmail"
                        runat="server"
                        CssClass="profile-input"
                        ReadOnly="true">
                    </asp:TextBox>
                </div>

                <!-- Phone -->
                <div class="profile-field">
                    <label for="txtPhone">Phone Number</label>

                    <asp:TextBox
                        ID="txtPhone"
                        runat="server"
                        CssClass="profile-input">
                    </asp:TextBox>
                </div>

                <!-- Save Button -->
                <asp:Button
                    ID="btnSave"
                    runat="server"
                    Text="Save Changes"
                    CssClass="profile-save"
                    OnClick="btnSave_Click" />

                <!-- Message -->
                <asp:Label
                    ID="lblMessage"
                    runat="server"
                    CssClass="profile-message message">
                </asp:Label>

            </div>

        </div>
    </div>

</form>

</body>
</html>
