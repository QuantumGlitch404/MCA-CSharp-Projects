# Student Management System

A complete web-based Student Management System built with ASP.NET Web Forms (.NET Framework 4.8) and SQL Server LocalDB. It helps schools and colleges manage students, teachers, courses, attendance, exams, online tests, fees, timetables, internal mail, complaints, and announcements in one place.

Created by Meezab, Lokesh, and Aman (QuantumGlitch404).

---

## Table of Contents

1. [What This Project Does](#what-this-project-does)
2. [What You Need Before You Start](#what-you-need-before-you-start)
3. [Option 1: Easy Install Using the Setup File (.exe)](#option-1-easy-install-using-the-setup-file-exe)
4. [Option 2: Run From Source Code (For Developers)](#option-2-run-from-source-code-for-developers)
5. [How to Start and Stop the App](#how-to-start-and-stop-the-app)
6. [Default Login Accounts](#default-login-accounts)
7. [First-Time Setup Guide](#first-time-setup-guide)
8. [How to Use: Admin Guide and Screenshots](#how-to-use-admin-guide-and-screenshots)
9. [How to Use: Faculty Guide and Screenshots](#how-to-use-faculty-guide-and-screenshots)
10. [How to Use: Student Guide and Screenshots](#how-to-use-student-guide-and-screenshots)
11. [Setting Up Email (Mail Center)](#setting-up-email-mail-center)
12. [Setting Up Optional Integrations](#setting-up-optional-integrations)
13. [Database Backup and Restore](#database-backup-and-restore)
14. [Project Folder Structure](#project-folder-structure)
15. [Common Problems and Fixes](#common-problems-and-fixes)
16. [Credits and License](#credits-and-license)

---

## What This Project Does

Instead of keeping separate Excel sheets for attendance, fee registers, exam marks, and student details, this system puts everything into one local web application. It runs on your own Windows PC or campus server using IIS Express and SQL Server LocalDB, so you do not need any paid cloud hosting to use it.

There are four user roles in the system:

- **Admin**: Full control over users, courses, academic sessions, timetables, fee plans, payments, mail center, online tests, announcements, complaints, backups, and system settings.
- **Faculty**: Take daily class attendance, enter exam marks, view assigned classes, reply to student complaints, and update their profile.
- **Student**: Check today's classes, view attendance percentage, view published exam results, pay fees online, take online tests, raise complaints, and manage account settings.
- **Parent**: Read-only access to view their child's attendance, marks, fees, and notices.

---

## What You Need Before You Start

### If you are using the installer (.exe)
- Windows 10 or Windows 11 (64-bit)
- At least 4 GB RAM (8 GB recommended)
- Around 2 GB free disk space
- .NET Framework 4.8 (already included in modern Windows 10/11)
- IIS Express 10 and SQL Server LocalDB (used to host the web app and database locally)
- Any modern web browser (Chrome, Edge, or Firefox)

### If you are building from source code
- Everything listed above, plus:
- Visual Studio 2022 (or Visual Studio Build Tools with Web Development / .NET Framework 4.8 targeting pack)
- NuGet packages restored (included in the project references)
- Optional: Inno Setup 6 if you want to rebuild the `.exe` installer

---

## Option 1: Easy Install Using the Setup File (.exe)

If you just want to test or use the software without opening Visual Studio, download the installer from the **Releases** section of this GitHub repository.

1. Go to the **Releases** page on GitHub and download `StudentManagementSystem-Setup.exe`.
2. Double-click `StudentManagementSystem-Setup.exe` to start the installer.
3. If Windows Defender SmartScreen shows a warning because the file is not digitally signed, click **More info** and then click **Run anyway**.
4. Click **Next** through the setup wizard. By default, it installs to `E:\StudentManagementSystem` (or `C:\Program Files\Student Management System` if there is no `E:` drive).
5. Keep **Create a desktop shortcut** checked so you can launch the app easily later.
6. During installation, the setup helper automatically creates the `StudentSMS` database in SQL Server LocalDB and runs all database tables and sample data scripts.
7. When installation finishes, double-click the **Student Management System** shortcut on your Desktop.
8. A small terminal window starts IIS Express on port `8080`, and your default browser opens `http://localhost:8080/`.

---

## Option 2: Run From Source Code (For Developers)

If you want to edit the C# code, pages, or database scripts yourself:

1. Clone or download this repository to your computer.
2. Open the `StudentManagementSystem` folder and open `StudentManagementSystem.csproj` in Visual Studio (or build it from PowerShell using MSBuild).
3. To build from PowerShell:
   ```powershell
   & "C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe" "StudentManagementSystem\StudentManagementSystem.csproj" /t:Build /p:Configuration=Release /m
   ```
   (Adjust the MSBuild path if you use Visual Studio Professional, Enterprise, or Build Tools.)
4. Make sure SQL Server LocalDB is running:
   ```powershell
   sqllocaldb start MSSQLLocalDB
   ```
5. Run the SQL scripts inside `StudentManagementSystem\Database\` in order (`01_CreateDatabase.sql` through `31_HelpFaqRich.sql`) against `(localdb)\MSSQLLocalDB`, or run the compiled `SmsSetup.exe` helper from `Deploy\SetupHelper\SmsSetup.cs`.
6. Check `StudentManagementSystem\Web.config` to make sure the connection string points to `(localdb)\MSSQLLocalDB` and database `StudentSMS`.
7. Press **F5** in Visual Studio, or start IIS Express from the command line:
   ```powershell
   & "C:\Program Files\IIS Express\iisexpress.exe" /path:"D:\path\to\StudentManagementSystem" /port:8080 /clr:v4.0
   ```
8. Open your browser and go to `http://localhost:8080/`.

---

## How to Start and Stop the App

After installing with the `.exe`:

- **To start the app**: Double-click the **Student Management System** shortcut on your Desktop, or run `Start-SMS.cmd` inside the installation folder (`E:\StudentManagementSystem\Start-SMS.cmd`).
- **To stop the app**: Run `Stop-SMS.cmd` inside the installation folder, or right-click the IIS Express icon in your Windows system tray (near the clock) and click **Exit**.

---

## Default Login Accounts

When you open `http://localhost:8080/` for the first time, you will see the login screen.

![Login Screen](docs/screenshots/login.png)

Use these default accounts to test each role:

| Role | Email | Password |
| --- | --- | --- |
| Admin | `admin@sms.edu` | `Admin@123` |
| Faculty | `faculty@sms.edu` | `Faculty@123` |
| Student | `student@sms.edu` | `Student@123` |

Note: For security, the system may ask you to set a new password on your first login in production use. You can also create your own accounts from the Admin panel or via the Signup page.

---

## First-Time Setup Guide

Once you log in as Admin, follow these basic steps to set up your institution:

1. **Institution Settings**: Go to **Settings** from the top bar or sidebar to set your school or college name, timezone, and general preferences.
2. **Academic Sessions**: Open **Academic sessions** and create or activate the current year/semester (for example, `2025-2026`).
3. **Courses and Subjects**: Open **Courses and subjects** to add your programs (like BCA, MCA, B.Sc) and map subjects to each semester.
4. **Add People**: Open **Students and users** to add students and faculty members one by one, or use **Import/Export** to upload a CSV list.
5. **Fee Plans**: Open **Fee types** to create fee structures per course and publish them so students can see their dues.
6. **Timetable**: Open **Timetable** to add weekly class slots.
7. **Mail Center**: Open **Mail centre > Setup** if you want the app to send real emails (notices, password resets, fee reminders) using your Gmail or Outlook account.

---

## How to Use: Admin Guide and Screenshots

### 1. Admin Dashboard
The dashboard gives a quick overview of total students, faculty, courses, recent activity, pending approvals, and quick shortcuts.

![Admin Dashboard](docs/screenshots/admin-dashboard.png)

### 2. Students and Users
Add new students, faculty, or admins, edit existing profiles, approve pending registrations, or reset passwords.

![Admin Users](docs/screenshots/admin-users.png)

### 3. Courses and Subjects
Create courses, define semesters, and assign subjects to teachers.

![Admin Academics](docs/screenshots/admin-academics.png)

### 4. Academic Sessions
Manage academic years and mark which session is currently active.

![Admin Sessions](docs/screenshots/admin-sessions.png)

### 5. Attendance Overview
View attendance records across classes and dates, and check students with low attendance.

![Admin Attendance](docs/screenshots/admin-attendance.png)

### 6. Exams and Results
Create exam schedules, review marks entered by faculty, and publish results to students.

![Admin Exams](docs/screenshots/admin-exams.png)

### 7. Online Tests
Create online MCQ tests with timers, question banks, scheduled windows, and optional tab-switch proctoring warnings.

![Admin Online Tests](docs/screenshots/admin-onlinetests.png)

### 8. Fee Types and Structures
Define fee heads (Tuition, Lab, Exam, Library), due dates, and amounts for each course.

![Admin Fees](docs/screenshots/admin-fees.png)

### 9. Payments
Track paid and pending student fees, record manual cash/cheque payments, and view receipts.

![Admin Payments](docs/screenshots/admin-payments.png)

### 10. Mail Center (5 Tabs)
The built-in Mail Center lets you send bulk or individual emails using your own mailbox without paying for third-party email services.

**Compose**: Pick your sender account, choose an audience (all students, faculty, specific course, or manual email addresses), insert merge tags like `{{name}}`, load templates, preview, and send or schedule.

![Mail Center Compose](docs/screenshots/admin-mail-compose.png)

**Queue**: Watch campaign progress bars, pause/resume/cancel scheduled sends, retry failed recipients, and inspect per-recipient delivery status.

![Mail Center Queue](docs/screenshots/admin-mail-queue.png)

**Inbox**: Read synced emails in a 3-pane layout with folders (Inbox, Starred, Archive, Trash), search, star/unstar, mark unread, archive, delete, and one-click Reply.

![Mail Center Inbox](docs/screenshots/admin-mail-inbox.png)

**Templates**: Create, edit, and reuse email templates with merge fields.

![Mail Center Templates](docs/screenshots/admin-mail-templates.png)

**Setup**: Add SMTP/IMAP accounts using one-click presets (Gmail, Outlook, Yahoo, Zoho), test sending, set rate limits, and manage the suppression list.

![Mail Center Setup](docs/screenshots/admin-mail-setup.png)

### 11. Announcements
Publish campus-wide or role-specific notices that appear on dashboards and the top notification ticker.

![Admin Announcements](docs/screenshots/admin-announcements.png)

### 12. Complaints
View and respond to complaints submitted by students or staff and mark them resolved.

![Admin Complaints](docs/screenshots/admin-complaints.png)

### 13. Audit Logs
See a full log of logins, edits, mail campaigns, and important system actions.

![Admin Audit](docs/screenshots/admin-audit.png)

### 14. Settings
Configure general institution details, integrations (Google, Razorpay), backups, and appearance.

![Admin Settings](docs/screenshots/admin-settings.png)

### 15. Help and Guides
Searchable help articles and role-based Frequently Asked Questions in English, Hindi, and Hinglish.

![Help and Guides](docs/screenshots/admin-help.png)

### 16. Local AI Assistant
Ask questions about how to use the system or query your records using the built-in offline AI model.

![AI Assistant](docs/screenshots/admin-chatbot.png)

---

## How to Use: Faculty Guide and Screenshots

### 1. Faculty Dashboard
Shows today's classes, quick links to take attendance or enter marks, and recent announcements.

![Faculty Dashboard](docs/screenshots/faculty-dashboard.png)

### 2. Take Attendance
Select your course, subject, and date. All students start marked present so you only need to mark absences and click Save.

![Faculty Attendance](docs/screenshots/faculty-attendance.png)

### 3. Marks Entry
Pick an exam and subject, type marks inline for each student, and save.

![Faculty Marks](docs/screenshots/faculty-marks.png)

### 4. Complaint Replies
Read student tickets assigned to you or your department, reply in the thread, and close resolved issues.

![Faculty Complaints](docs/screenshots/faculty-complaints.png)

### 5. Faculty Profile
View and update your personal details and contact information.

![Faculty Profile](docs/screenshots/faculty-profile.png)

---

## How to Use: Student Guide and Screenshots

### 1. Student Dashboard
Shows today's timetable, attendance summary, fee status, and recent notices.

![Student Dashboard](docs/screenshots/student-dashboard.png)

### 2. My Attendance
Check subject-wise attendance percentage and see which dates were marked absent.

![Student Attendance](docs/screenshots/student-attendance.png)

### 3. Exam Results
View published marks, grades, and overall performance.

![Student Results](docs/screenshots/student-results.png)

### 4. Fees and Payments
See paid and pending fee instalments, pay online (or in Demo mode), and download receipts.

![Student Fees](docs/screenshots/student-fees.png)

### 5. Online Tests
View available online tests, start a timed test, and see your score after submission.

![Student Online Tests](docs/screenshots/student-onlinetests.png)

### 6. Complaints
Submit a new complaint or support request and track replies from faculty or admin.

![Student Complaints](docs/screenshots/student-complaints.png)

### 7. Notifications
View all personal alerts, fee reminders, and announcements in one place.

![Student Notifications](docs/screenshots/student-notifications.png)

### 8. Student Profile
View your academic profile, roll number, course details, and guardian info.

![Student Profile](docs/screenshots/student-profile.png)

---

## Setting Up Email (Mail Center)

You can connect any free Gmail, Outlook, Yahoo, or Zoho mailbox to send and receive emails right inside the app.

### Example: Connecting Gmail
1. Turn on **2-Step Verification** on your Google account.
2. Go to **Google Account > Security > App passwords** and create a new 16-character App Password for Mail.
3. In the app, go to **Mail centre > Setup**.
4. Click the **Gmail** preset button (this automatically fills `smtp.gmail.com:587` and `imap.gmail.com:993` with SSL).
5. Enter a label (for example, `Campus Office`), your Gmail address, your SMTP/IMAP username (same Gmail address), and paste the 16-character App Password.
6. Check **Default account** and **Active**, then click **Save account**.
7. Click **Send test** to verify it works.

All passwords are encrypted using Windows DPAPI before they are saved to the database.

---

## Setting Up Optional Integrations

You can use the entire system without any external API keys. If you want optional online features, you can add them in **Admin > Settings** or `Web.config`:

- **Google Sign-In**: Create an OAuth Client ID in Google Cloud Console with redirect URI `http://localhost:8080/Account/GoogleCallback.aspx` and enter the Client ID and Secret in Settings.
- **Razorpay Payments**: Enter your Razorpay Test or Live Key ID and Secret in Settings to accept online fee payments. Without keys, the fee checkout works in Demo mode so you can still test receipts.
- **Local AI Model**: The installer packages the local `llama-server.exe` runtime and Qwen model into the `AI\` folder next to the site, so the AI Assistant works offline without any API key.

---

## Database Backup and Restore

To avoid losing data before bulk imports or updates:

1. Log in as **Admin** and open **Settings** (or **Backup & Restore**).
2. Click **Create Backup** to generate a `.bak` file of the `StudentSMS` database.
3. You can restore from any saved backup file from the same screen.

---

## Project Folder Structure

```text
Student-Management-System/
|-- Deploy/                  Installer script (installer.iss), Start/Stop scripts, SmsSetup.cs
|-- docs/
|   |-- screenshots/         Screenshots of Login, Admin, Faculty, and Student pages
|   |-- ...                  User, Admin, Faculty, Student, and setup guides
|-- scripts/                 Helper scripts (e.g. fetch-model.ps1)
|-- StudentManagementSystem/ Main ASP.NET Web Forms application
|   |-- Account/             Login, Signup, Settings, Password Reset, 2FA, Google Callback
|   |-- Admin/               Admin dashboard, Users, Academics, Fees, MailCenter, OnlineTests, Settings
|   |-- Calendar/            Academic calendar
|   |-- Chatbot/             Offline AI assistant page
|   |-- Code/                C# business logic, Data repositories, Integrations, Helpers
|   |-- Content/             CSS themes, fonts, icons, JavaScript
|   |-- Database/            Ordered SQL migration and seed scripts (01 to 31)
|   |-- Faculty/             Faculty dashboard, Attendance, Marks, Complaints, Profile
|   |-- Handlers/            ASHX HTTP handlers (notifications, ticker, receipts, AI, webhooks)
|   |-- Help/                Help center and searchable multi-language FAQs
|   |-- Notifications/       Notification center
|   |-- Student/             Student dashboard, Attendance, Results, Fees, OnlineTests, Complaints
|   |-- Timetable/           Timetable view and management
|   |-- Web.config           App settings and LocalDB connection string
|-- Build-All.ps1            Automated build script
|-- README.md                This documentation
```

---

## Common Problems and Fixes

- **Port 8080 is already in use**: Open `port.txt` in the installation folder (`E:\StudentManagementSystem\port.txt`), change `8080` to another free port like `8090`, and run `Start-SMS.cmd` again.
- **Database connection error**: Make sure SQL Server LocalDB is installed and running by opening Command Prompt and running `sqllocaldb start MSSQLLocalDB`.
- **SmartScreen blocks the installer**: Click **More info** and then **Run anyway**. This happens because the `.exe` is self-published without a paid code-signing certificate.
- **Mail Center test email fails**: Double-check that you used a 16-character App Password (not your regular Gmail password) and that 2-Step Verification is enabled on your email account.
- **First page load takes 10 to 15 seconds**: ASP.NET compiles pages and wakes up LocalDB on the very first request after starting IIS Express. Subsequent page loads are fast.

---

## Credits and License

Built by **Meezab**, **Lokesh**, and **Aman** (`QuantumGlitch404`) as an MCA C# Project.

Licensed under the MIT License. See [LICENSE](LICENSE) for details.
