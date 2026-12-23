# Inventory & Stock Management System (Inventory Pro)

A full-featured web-based **Inventory & Stock Management System** built with **ASP.NET Web Forms (.NET Framework 4.8)**, **C#**, **ADO.NET**, and **SQL Server**. It helps businesses manage products, suppliers, purchases, sales, real-time stock levels, low-stock alerts, payments, receipts, notifications, support tickets, and AI-assisted inventory analytics from a single dashboard.

Developed by **Team 4** — **Aditya Kumar**, **Amisha**, and **Deepshikha**.

---

## Table of Contents

1. [Features](#features)
2. [Tech Stack](#tech-stack)
3. [Database Schema](#database-schema)
4. [Project Structure](#project-structure)
5. [Prerequisites](#prerequisites)
6. [Getting Started](#getting-started)
7. [Configuration (`Web.config`)](#configuration-webconfig)
8. [Default Demo Accounts](#default-demo-accounts)
9. [REST-Style JSON API](#rest-style-json-api)
10. [Security Notice](#security-notice)
11. [Team Members](#team-members)

---

## Features

- **Authentication & Security**
  - Standard username/email and password login with SHA-256 password hashing
  - User registration, Forgot Password, and Reset Password flows
  - Email OTP login and Two-Factor Authentication (2FA) via SMTP
  - JWT (HS256) token generation and validation (`App_Code/JwtManager.cs`)
  - Google OAuth 2.0 client ID configuration support
  - Role-based access (`Main Admin` and `Employee`) with session management
- **Dashboard & Analytics**
  - Executive KPI cards powered by SQL Server stored procedures
  - Monthly sales & purchases summaries, category distribution, and top-selling products
- **Core Inventory Operations**
  - **Products**: Add, view, update, and manage catalog items, pricing, and minimum stock thresholds
  - **Suppliers**: Add, view, and manage vendor contact details
  - **Purchases**: Record supplier purchase orders and view purchase reports
  - **Sales**: Record customer sales transactions and view sales reports
  - **Stock Management**: Track and adjust available stock quantities
  - **Low Stock Alerts**: Automatic sidebar/navbar badges and dedicated shortage reports
- **AI Inventory Assistant**
  - Natural-language inventory query interface (`AIAssistant.aspx`)
  - Built-in SQL statistical engine covering inventory health summary, low/out-of-stock items, fast-moving and slow-moving products, reorder quantity (EOQ) recommendations, sales trends, and category valuation
  - Optional **Google Gemini API** integration when `GeminiApiKey` is set in `Web.config`
- **Payments & Receipts**
  - Razorpay integration (test/sandbox and live modes) with HMAC-SHA256 signature verification
  - Direct UPI QR payment workflow with UTR reference capture
  - Duplicate transaction prevention and automatic receipt numbering (`REC-YYYYMM-XXXX`)
  - Printable/viewable payment receipts (`Payments/ViewReceipt.aspx`)
- **Communication & Support**
  - Real-time notification center (`Notifications.aspx`)
  - Support ticket creation and threaded message replies (`Tickets/SupportTickets.aspx`, `Tickets/TicketDetails.aspx`)
- **Reports & Data Tools**
  - Stock Report, Low Stock Report, and Monthly Report
  - Data Import (`Data/ImportData.aspx`) and Export (`Data/ExportData.aspx`)
- **Administration & Settings**
  - Admin Panel (`Admin/AdminPanel.aspx`) for employee management, roles, and access control
  - Change Password, Profile management, and Settings page with live SQL Server connectivity check

---

## Tech Stack

| Layer | Technology |
| :--- | :--- |
| Framework | ASP.NET Web Forms (.NET Framework 4.8) |
| Language | C# |
| Data Access | ADO.NET (`System.Data.SqlClient`) with parameterized queries & stored procedures |
| Database | Microsoft SQL Server Express (`.\SQLEXPRESS`) or LocalDB (`(localdb)\MSSQLLocalDB`) |
| Frontend | HTML5, CSS3, Bootstrap 5.3, Bootstrap Icons, JavaScript |
| Server | IIS Express (port `51234`) / Visual Studio |
| Integrations | SMTP (Gmail), Razorpay, Direct UPI QR, Google OAuth (optional), Google Gemini API (optional) |

---

## Database Schema

`Database/InventoryDB.sql` creates and seeds the `InventoryDB` database idempotently:

- **Tables (11)**: `Users`, `Suppliers`, `Products`, `Purchases`, `PurchaseItems`, `Sales`, `SaleItems`, `Notifications`, `Payments`, `SupportTickets`, `TicketMessages`
- **Views (3)**: `vw_ProductStockStatus`, `vw_PurchaseSummary`, `vw_SaleSummary`
- **Stored Procedures (8)**:
  - `sp_AuthenticateUser`
  - `sp_ChangePassword`
  - `sp_GetDashboardStatistics`
  - `sp_GetLowStockProducts`
  - `sp_GetMonthlySales`
  - `sp_GetMonthlyPurchases`
  - `sp_GetCategoryDistribution`
  - `sp_GetTopSellingProducts`

> `App_Code/DBConnection.cs` also automatically checks and initializes `InventoryDB` on startup if the SQL Server instance is reachable and permissions allow it.

---

## Project Structure

```text
Inventory-Management-System/
├── InventoryManagementSystem.sln
├── run.bat                          # Builds with MSBuild, starts SQL Express & IIS Express
├── setup_database.bat               # Initializes InventoryDB on .\SQLEXPRESS
├── migrate_to_sqlexpress.bat        # Migrates LocalDB InventoryDB to .\SQLEXPRESS
├── Database/
│   ├── InventoryDB.sql              # Full schema, views, stored procedures & seed data
│   └── MigrateToSqlExpress.ps1      # PowerShell migration & verification script
├── InventoryManagementSystem/
│   ├── Admin/                       # AdminPanel, ChangePassword
│   ├── Api/                         # AuthHandler.ashx, InventoryApi.ashx
│   ├── App_Code/                    # DBConnection, JwtManager, EmailService, RazorpayService,
│   │                                # NotificationService, AIAssistantService
│   ├── Content/                     # style.css & images/
│   ├── Data/                        # ImportData, ExportData
│   ├── Database/InventoryDB.sql     # App-local SQL schema copy for auto-init
│   ├── Payments/                    # PaymentManagement, Receipts, ViewReceipt
│   ├── Products/                    # AddProduct, ViewProducts
│   ├── Properties/AssemblyInfo.cs
│   ├── Purchases/                   # AddPurchase, PurchaseReport
│   ├── Reports/                     # StockReport, LowStock, MonthlyReport
│   ├── Sales/                       # AddSale, SalesReport
│   ├── Scripts/script.js
│   ├── Stock/StockManagement.aspx
│   ├── Suppliers/                   # AddSupplier, ViewSuppliers
│   ├── Tickets/                     # SupportTickets, TicketDetails
│   ├── Uploads/Profiles/
│   ├── Site.Master                  # Main navigation layout
│   ├── Web.config                   # Connection strings & app settings (placeholders)
│   └── *.aspx                       # Login, Register, 2FA, Dashboard, AI Assistant, Profile, etc.
├── .gitignore
└── README.md
```

---

## Prerequisites

- **Windows** with **.NET Framework 4.8** (Developer Pack for building)
- **Visual Studio 2022** (with ASP.NET and web development workload) *or* **MSBuild + IIS Express**
- **SQL Server Express** (`.\SQLEXPRESS`) — *or* **SQL Server LocalDB** (`(localdb)\MSSQLLocalDB`)
- **SQL Server Management Studio (SSMS)** (optional, recommended for inspecting data)

---

## Getting Started

1. **Clone the repository** and navigate to this project folder:
   ```powershell
   git clone https://github.com/QuantumGlitch404/MCA-CSharp-Projects.git
   cd MCA-CSharp-Projects\Aditya-Amisha-Deepshikha\Inventory-Management-System
   ```
2. **Set up the database** (choose one method):
   - **SQL Server Express (default):** Run `setup_database.bat` (or `migrate_to_sqlexpress.bat`) as needed.
   - **SQL Server LocalDB:** Uncomment the LocalDB connection string in `InventoryManagementSystem\Web.config`, then run `InventoryManagementSystem\setup_database.bat`.
   - **Manual (SSMS):** Connect to your SQL Server instance, open `Database\InventoryDB.sql`, and click **Execute (F5)**.
3. **Configure `InventoryManagementSystem\Web.config`** with your local credentials (see [Configuration](#configuration-webconfig)).
4. **Run the application:**
   - **Quick Launch:** Double-click `run.bat` — it compiles the solution with MSBuild, starts SQL Server Express if installed, launches IIS Express on `http://localhost:51234/`, and opens `Login.aspx` in your browser.
   - **Visual Studio:** Open `InventoryManagementSystem.sln` and press `F5`.

---

## Configuration (`Web.config`)

Before deploying or testing optional integrations, update these keys in `InventoryManagementSystem/Web.config`:

| Key | Purpose | Default / Placeholder |
| :--- | :--- | :--- |
| `InventoryConnectionString` | SQL Server connection string | `Data Source=.\SQLEXPRESS;Initial Catalog=InventoryDB;Integrated Security=True;...` |
| `JwtSecretKey` | Signing secret for HS256 JWT tokens | Replace with a strong random secret |
| `RazorpayKeyId` / `RazorpayKeySecret` | Razorpay payment gateway keys | `rzp_test_placeholder_key` / `rzp_test_placeholder_secret` |
| `MerchantUpiId` / `MerchantUpiName` | Direct UPI QR receiver details | `your-upi-id@bank` / `YOUR MERCHANT NAME` |
| `GoogleClientId` | Optional Google OAuth 2.0 Client ID | `your-google-client-id.apps.googleusercontent.com` |
| `GeminiApiKey` | Optional Google Gemini API key for AI Assistant | *(empty — uses built-in SQL engine)* |
| `SmtpHost` / `SmtpPort` / `SmtpEnableSsl` | SMTP server for OTP & password reset emails | `smtp.gmail.com` / `587` / `true` |
| `SmtpUser` / `SmtpPassword` / `SmtpFrom` | SMTP credentials (use a Gmail App Password) | `your-email@gmail.com` / `your-gmail-app-password` |

> **Static UPI QR Image (Optional):** To show your own static QR code for Direct UPI payments in `Payments/PaymentManagement.aspx`, place your QR image locally at `InventoryManagementSystem/Content/images/merchant-upi-qr.jpg`. It is excluded by `.gitignore` so personal payment QR images are never committed.

---

## Default Demo Accounts

After executing `Database/InventoryDB.sql`, the following sample accounts are seeded (passwords hashed with SHA-256; change them after first login):

| Username | Role | Email | Password |
| :--- | :--- | :--- | :--- |
| `admin` | Main Admin | `admin@inventorypro.com` | `Admin@123` |
| `aditya` | Main Admin | `aditya@inventorypro.com` | `Admin@123` |
| `rohan` | Employee | `rohan@inventorypro.com` | `Admin@123` |

---

## REST-Style JSON API

### 1. Authenticate & Obtain a JWT Token

```http
POST /Api/AuthHandler.ashx
Content-Type: application/json

{
  "username": "admin",
  "password": "YourPassword"
}
```

### 2. Query Protected Endpoints

Include the returned token in the `Authorization` header:

```http
GET /Api/InventoryApi.ashx?action=products
Authorization: Bearer <jwt_token>
```

Supported `action` values: `dashboard` (or `stats`), `products`, `lowstock`, `sales`, `purchases`, `notifications`.

---

## Security Notice

All sensitive credentials in this repository copy — including SMTP passwords, JWT signing keys, personal UPI IDs/QR images, and personal email addresses in SQL seed data — have been replaced with safe placeholders. Never commit real passwords, API keys, or personal banking QR codes to version control.

---

## Team Members

- **Aditya Kumar**
- **Amisha**
- **Deepshikha**

*(MCA 3rd Semester — C# / ASP.NET Project)*
