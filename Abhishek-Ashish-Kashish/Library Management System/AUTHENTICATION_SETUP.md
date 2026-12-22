# SHELFWISE — AUTHENTICATION & IDENTITY INTEGRATION GUIDE
## Comprehensive Setup for Email/Password & Google Sign-In (OpenID Connect)

This document provides complete instructions for configuring and verifying secure Email/Password authentication and Google OAuth 2.0 / OpenID Connect integration in the Shelfwise ASP.NET Core MVC application.

---

## 1. Architecture & Security Overview

- **Core Framework**: ASP.NET Core Identity on .NET 10 / C# 14.
- **Data Persistence**: Entity Framework Core 10 (SQLite for local development, SQL Server for production).
- **Session & Cookie Security**:
  - Application Cookie: `LibraryManagement.Auth` (HttpOnly, SameSite=Lax, sliding expiration, secure in production).
  - External OAuth Cookie: `LibraryManagement.External` (HttpOnly, SameSite=Lax).
  - Anti-forgery tokens automatically validated on all state-changing HTTP POST actions (`AutoValidateAntiforgeryTokenAttribute`).
- **Role Isolation Policy**:
  - Public registration and Google sign-ups are strictly isolated to the **`Member`** role.
  - External claims or Google tokens can **never** escalate privileges to `Admin` or `Staff`.
  - Administrator and Staff accounts cannot be created or modified via public/OAuth flows.
- **Account Lockout & Brute-Force Defense**:
  - 5 consecutive failed sign-in attempts triggers a 15-minute account lockout.
  - Rate limiting applied to password recovery and verification endpoints (`FixedWindowLimiter`).
- **Anti-Account-Enumeration**:
  - Sign-in, registration, email confirmation, and password reset endpoints return unified responses that do not reveal whether an email address exists in the library registry.

---

## 2. Google OAuth 2.0 / OpenID Connect Setup

### Step 1: Create a Google Cloud Project
1. Navigate to the [Google Cloud Console](https://console.cloud.google.com/).
2. Click **Select a project** > **New Project**.
3. Name your project (e.g., `Shelfwise-Digital-Library`) and click **Create**.

### Step 2: Configure the OAuth Consent Screen
1. In the left navigation menu, go to **APIs & Services** > **OAuth consent screen**.
2. Select User Type:
   - Choose **External** (standard for public users / library members).
   - Click **Create**.
3. Fill in the App Information:
   - **App name**: `Shelfwise Digital Library`
   - **User support email**: Your support or admin email.
   - **Developer contact information**: Your email address.
4. Scopes:
   - Click **Add or Remove Scopes**.
   - Select: `openid`, `.../auth/userinfo.email`, and `.../auth/userinfo.profile`.
   - Click **Save and Continue**.
5. Test Users (while in "Testing" publishing status):
   - Add your test Google email addresses to the Test Users list.

### Step 3: Create OAuth 2.0 Credentials
1. Go to **APIs & Services** > **Credentials**.
2. Click **+ CREATE CREDENTIALS** > **OAuth client ID**.
3. Select **Application type**: `Web application`.
4. Name: `Shelfwise Web Client`.
5. **Authorized JavaScript origins**:
   - `http://localhost:5000`
   - *(Add production domain when deployed, e.g., `https://shelfwise.example.com`)*
6. **Authorized redirect URIs**:
   - `http://localhost:5000/signin-google`
   - *(Add production redirect URI, e.g., `https://shelfwise.example.com/signin-google`)*
7. Click **Create**.
8. Copy your **Client ID** and **Client Secret**.

---

## 3. Configuring Secrets in Shelfwise

### Option A: Using .NET User Secrets (Recommended for Local Dev)
In your terminal, navigate to the project directory and run:

```powershell
# Set Google OAuth Credentials
dotnet user-secrets set "Authentication:Google:ClientId" "YOUR_GOOGLE_CLIENT_ID.apps.googleusercontent.com"
dotnet user-secrets set "Authentication:Google:ClientSecret" "YOUR_GOOGLE_CLIENT_SECRET"

# Set SMTP Email Credentials (e.g. Gmail App Password or Mailtrap)
dotnet user-secrets set "Email:SmtpHost" "smtp.gmail.com"
dotnet user-secrets set "Email:SmtpPort" "587"
dotnet user-secrets set "Email:EnableSsl" "true"
dotnet user-secrets set "Email:Username" "your-email@gmail.com"
dotnet user-secrets set "Email:Password" "your-16-char-app-password"
dotnet user-secrets set "Email:FromAddress" "your-email@gmail.com"
dotnet user-secrets set "Email:FromName" "Shelfwise Library"
dotnet user-secrets set "Email:PublicBaseUrl" "http://localhost:5000"
```

### Option B: Using Environment Variables (Production & CI/CD)
Set the following environment variables on your host or container:

```bash
# Google OAuth
Authentication__Google__ClientId="YOUR_GOOGLE_CLIENT_ID.apps.googleusercontent.com"
Authentication__Google__ClientSecret="YOUR_GOOGLE_CLIENT_SECRET"

# SMTP Email Delivery
Email__SmtpHost="smtp.sendgrid.net"
Email__SmtpPort="587"
Email__EnableSsl="true"
Email__Username="apikey"
Email__Password="YOUR_SENDGRID_API_KEY"
Email__FromAddress="noreply@shelfwise.local"
Email__FromName="Shelfwise Library"
Email__PublicBaseUrl="https://shelfwise.example.com"
```

### Option C: Fallback / Unconfigured Mode
If Google credentials or SMTP settings are omitted:
- Shelfwise **starts normally** without crashing or throwing unhandled configuration exceptions.
- The UI displays an informative **"Setup Required"** status on the Google button with hints.
- Email delivery falls back to safe logging without disrupting user registration.

---

## 4. SMTP Email Delivery Providers

### Gmail Configuration
1. Enable **2-Step Verification** on your Google Account.
2. Go to [Google Account App Passwords](https://myaccount.google.com/apppasswords).
3. Generate a new app password for "Shelfwise".
4. Configure:
   - `Email:SmtpHost` = `smtp.gmail.com`
   - `Email:SmtpPort` = `587`
   - `Email:EnableSsl` = `true`
   - `Email:Username` = your Gmail address
   - `Email:Password` = the 16-character app password

### Mailtrap (Development & Staging Sandbox)
1. Sign up at [Mailtrap.io](https://mailtrap.io).
2. Go to Email Testing > Inboxes > SMTP Settings.
3. Copy Host (`sandbox.smtp.mailtrap.io`), Port (`2525`), Username, and Password.

---

## 5. Security Safeguards Implemented

| Security Rule | Implementation |
|---|---|
| **Role Restriction** | `AccountController.Register` and `ExternalLoginConfirmation` strictly assign the `Member` role only. |
| **Sole Auth Safeguard** | Users cannot unlink Google if they do not possess a local password or another linked provider. |
| **Password Policy** | Minimum 10 characters, requiring uppercase, lowercase, digit, and special character. |
| **Token Invalidation** | Password reset and email confirmation tokens are single-use; security stamps update on password change. |
| **Audit Trails** | All sign-ins, failures, lockouts, email confirmations, and link/unlink events are logged to the `ActivityLog` table. |

---

## 6. Running Security & Unit Tests

To run the automated authentication, security, and business logic tests:

```powershell
dotnet run --no-build -- --run-tests
```

All test suites verify:
- Password complexity enforcement.
- Role isolation on self-registration.
- Email confirmation token verification and single-use enforcement.
- Google OAuth login linking and duplicate prevention.
- Lockout after 5 failed attempts.
