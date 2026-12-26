# College Bus Transport and Pass Management System

An ASP.NET Web Forms (.NET Framework 4.8) and SQL Server application for managing college buses, routes, pickup stops, student registrations, transport requests, approvals, bus passes, fee payments, support tickets, and reporting.

**Group 4 Team**
- Kumar Manisk Gaurav (`R56553`)
- Nitesh Kumar (`R58372`)

**Subject:** .NET Framework and ASP.NET (`MCANFCO302T22`)  
**Tech Stack:** C#, ASP.NET Web Forms (.NET Framework 4.8), ADO.NET, Microsoft SQL Server / LocalDB, HTML, CSS, GridView

---

## Prerequisites

- Windows 10 or Windows 11
- Visual Studio 2022 or 2026 with the **ASP.NET and web development** workload
- **.NET Framework 4.8** SDK and targeting pack
- **SQL Server Express LocalDB** (included with Visual Studio)

> This is a Windows `.NET Framework 4.8` Web Forms website, not an ASP.NET Core (`.NET 8/9/10`) app.

---

## Setup and Run Guide

### 1. Start SQL Server LocalDB

Open a terminal / PowerShell and run:

```powershell
sqllocaldb create MSSQLLocalDB
sqllocaldb start MSSQLLocalDB
```

If the instance already exists, just run `sqllocaldb start MSSQLLocalDB`.

### 2. Create the Database

1. Open Visual Studio and go to **View > SQL Server Object Explorer**.
2. Connect to `(localdb)\MSSQLLocalDB` using **Windows Authentication**.
3. Open `Database/setup.sql`, connect the query editor to `(localdb)\MSSQLLocalDB`, and execute the full script (including `GO`).
   - This creates `CampusTransitDB`, the application tables, constraints, and sample records.
4. If you are upgrading an existing `CampusTransitDB` from an earlier version, run `Database/upgrade_features.sql` once instead of rerunning `setup.sql`.
5. If you need to reset the demo admin password on an existing database, run `Database/change_admin_password.sql`.

### 3. Open and Run in Visual Studio

1. In Visual Studio, select **File > Open > Web Site > File System**.
2. Select this project folder (the folder containing `Login.aspx`, `App_Code`, and `Web.config`).
3. Right-click `Login.aspx` and choose **Set As Start Page**.
4. Press **Ctrl+F5** (**Debug > Start Without Debugging**) to launch the site in IIS Express.
5. Sign in using the default demo credentials:
   - **Username:** `admin`
   - **Password:** `admin123`

> Change the default password through **My Profile** before deploying outside a demo environment.

### Troubleshooting Database Connection

Update the `CampusDb` connection string in `Web.config` if your SQL Server instance name differs:

```xml
<add name="CampusDb"
     connectionString="Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=CampusTransitDB;Integrated Security=True;MultipleActiveResultSets=False"
     providerName="System.Data.SqlClient" />
```

Make sure Visual Studio and IIS Express run under the same Windows user account that created the LocalDB instance.

---

## Features and Modules

| Module | Page | Capabilities |
| --- | --- | --- |
| Login / Signup | `Login.aspx`, `Signup.aspx` | Forms Authentication with salted PBKDF2-SHA256 password hashing; role-based access (`Admin` / `Member`) |
| Dashboard | `Dashboard.aspx` | Live counts of buses, routes, students, pending requests, and active passes |
| Bus Management | `Buses.aspx` | Full CRUD and search; prevents deleting buses assigned to active routes |
| Route Management | `Routes.aspx` | Full CRUD with bus assignment, departure time, and dependency protection |
| Bus Stops | `Stops.aspx` | Route-specific pickup stops and timings with delete protection when referenced |
| Student Registration | `Students.aspx` | Full CRUD with validation and transactional cleanup of dependent requests/passes |
| Transport Requests | `Requests.aspx` | Create, edit pending requests, approve/reject, and route/stop assignment |
| Bus Passes | `Passes.aspx`, `PassPrint.aspx` | Issue passes with capacity/overlap checks, payment status, Mark Paid, and printable view |
| Payments and Receipts | `Payments.aspx`, `PaymentReceipt.aspx` | Manual fee recording, optional Razorpay checkout, and printable receipts |
| Reports | `Reports.aspx` | Route-wise student list, bus occupancy, and payment/pass status filters |
| Profile and 2FA | `Profile.aspx`, `TwoFactor.aspx` | Edit profile, change password, optional TOTP authenticator setup, and JWT token issuance |
| Notifications and Tickets | `Notifications.aspx`, `Tickets.aspx` | Support tickets and system notifications |
| Import / Export | `ImportExport.aspx` | CSV import and export for records |
| AI Assistant | `AiAssistant.aspx` | Optional OpenAI-powered helper (requires API key) |

---

## CRUD Restrictions

| Module | Restriction |
| --- | --- |
| Buses | Cannot delete while assigned to a route |
| Routes | Cannot delete while referenced by stops or requests |
| Stops | Cannot delete while referenced by transport requests |
| Students | Deleting removes related requests and passes inside a transaction |
| Transport Requests | Only `Pending` requests can be edited; deleting removes linked passes |
| Bus Passes | Linked request cannot be changed after issue; dates and seat capacity are revalidated |

---

## Optional Environment Variables

Core transport management works offline with SQL Server LocalDB only. External integrations are optional and disabled until configured via environment variables:

| Integration | Environment Variables |
| --- | --- |
| Google Sign-In | `CAMPUS_GOOGLE_CLIENT_ID`, `CAMPUS_GOOGLE_CLIENT_SECRET` |
| Razorpay Payments (test keys recommended) | `CAMPUS_RAZORPAY_KEY_ID`, `CAMPUS_RAZORPAY_KEY_SECRET` |
| JWT API (`ApiStatus.ashx`) | `CAMPUS_JWT_SECRET` |
| AI Assistant | `OPENAI_API_KEY`, optional `CAMPUS_AI_MODEL` (default `gpt-4o-mini`) |

---

## Architecture

- **Presentation:** ASP.NET Web Forms (`.aspx`), Master Page (`Site.master`), HTML, CSS (`Content/site.css`), GridView controls
- **Business Logic:** C# code-behind files and shared services in `App_Code/` (`AccountService`, `PassService`, `GatewayService`, `NotificationsService`, `Totp`, `ApiTokens`, `CsvTools`)
- **Data Access:** Parameterized ADO.NET queries via `App_Code/Db.cs`
- **Database:** SQL Server / LocalDB (`CampusTransitDB`)

---

## Project Structure

```text
College-Bus-Transport-and-Pass-Management-System/
├── App_Code/              # Shared C# services, DB helper, auth, TOTP, CSV, JSON helpers
├── Content/               # Stylesheet (site.css) and SVG bus illustration
├── Database/              # setup.sql, upgrade_features.sql, change_admin_password.sql
├── Documentation/         # Project report, presentation, and live Visual Studio screenshots
├── Tests/                 # Manual_Test_Cases.md and SmokeTest.ps1
├── *.aspx / *.aspx.cs     # Web Forms pages and code-behind
├── Site.master(.cs)       # Shared layout, sidebar navigation, and header
└── Web.config             # Connection string, auth, and IIS Express configuration
```

---

## Suggested Demo Walkthrough

1. Sign in as `admin` / `admin123` and show the Dashboard summary.
2. Open **Buses** and add a bus (for example, `CT-104`, capacity `30`).
3. Open **Routes** and assign `CT-104`, then add a stop under **Bus Stops**.
4. Register a student under **Students**, submit a **Transport Request** for that route/stop, and approve it.
5. Issue a pass in **Bus Passes**, mark it paid, and open **Print** to show the pass/receipt.
6. Open **Reports** to show updated occupancy, route-wise students, and payment status.

---

## Screenshots

Live captures from Visual Studio are stored in `Documentation/Runtime_Screenshots/`:

- `01_Dashboard_Overview.png`
- `02_Dashboard_Requests.png`
- `03_Students_Registration.png`
- `04_Routes_Management.png`
- `05_Stops_Management.png`
- `06_Students_Full_Form.png`
