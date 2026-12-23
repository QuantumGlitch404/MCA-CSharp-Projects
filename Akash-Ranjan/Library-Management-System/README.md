# Library Management System (.NET 8 + Blazor Server + MudBlazor)

A full-stack, production-ready **Library Management System** built with **Clean Architecture (N-Tier)**, **ASP.NET Core 8**, **Entity Framework Core 8**, **Blazor Server + MudBlazor**, **Dual Authentication (Cookie + JWT)**, **Serilog**, **xUnit/Moq/bUnit**, **Docker Compose**, and **GitHub Actions CI**.

![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)
![Blazor Server](https://img.shields.io/badge/Blazor-Server-512BD4?logo=blazor)
![MudBlazor](https://img.shields.io/badge/UI-MudBlazor-594AE2)
![EF Core](https://img.shields.io/badge/ORM-EF%20Core%208-512BD4)
![Docker](https://img.shields.io/badge/Docker-Compose-2496ED?logo=docker)

---

## Features

- **Role-Based Access Control:** `Admin`, `Librarian`, and `Member` roles with ASP.NET Core Identity.
- **Dual Authentication:** Cookie authentication for Blazor Server UI + **JWT Bearer tokens** for REST API endpoints (`/api/*`).
- **Catalogue Management:** Full CRUD for Books, Authors, Publishers, and Genres with search, filters, sorting, and availability badges.
- **Loans, Returns & Fines:**
  - Enforces borrowing guards (available copies > 0, active member only).
  - Automatic due date calculation using configurable `LoanPeriodDays` (default: 14 days).
  - Late return fine calculation (`FinePerDay`, default: `5.00`/day) with 1:1 `Fine` ledger records.
  - Real-time overdue detection & visual row highlighting in UI and `GET /api/loans/overdue`.
  - Book deletion guard (books with loan history cannot be deleted) & copy-reduction guard.
- **Modern MudBlazor UI:** Responsive side drawer, AppBar, equal-height dashboard KPI cards, dialogs, snackbars, theme-aware Login/Register tabs, and **persisted Dark/Light mode toggle** (`localStorage`).
- **One-Click Windows Setup:** Includes `start-library.bat`, which automatically checks/installs the .NET 8 SDK (no admin required), restores packages, builds, picks a free port, waits for readiness, and opens the browser.
- **Provider-Portable Database:** Switch seamlessly between **SQLite** (local dev default), **PostgreSQL**, and **SQL Server** via `DatabaseProvider`.
- **Observability:** Structured logging with **Serilog** (console + rolling file sink) and RFC 7807 ProblemDetails API error responses.
- **Automated Testing:** 26 unit, SQLite in-memory integration, and bUnit component tests (all passing).

---

## Clean Architecture

Dependency direction strictly points inward: `Domain ← Application ← Infrastructure ← Web`.

```mermaid
flowchart LR
    Browser["Web Browser (Blazor Server + MudBlazor)"] --> Web["LibrarySystem.Web"]
    ApiClient["REST Clients / Swagger"] --> Web
    Web --> App["LibrarySystem.Application"]
    Infra["LibrarySystem.Infrastructure"] --> App
    App --> Domain["LibrarySystem.Domain"]
    Infra --> Domain
```

### Solution Structure

```text
LibraryManagementSystem/
├── .github/workflows/ci.yml        # Restore, build, test & Docker image CI
├── src/
│   ├── LibrarySystem.Domain/       # Entities, BaseEntity, Enums, Domain Exceptions
│   ├── LibrarySystem.Application/  # Interfaces, DTOs, Services, FineCalculator, FluentValidation
│   ├── LibrarySystem.Infrastructure/ # LibraryDbContext, EF Migrations, Repositories, UoW, JWT, Seed
│   └── LibrarySystem.Web/          # Blazor Server (MudBlazor), REST API, Auth Endpoints, Middleware
├── tests/
│   └── LibrarySystem.Tests/        # Unit (xUnit+Moq), Integration (SQLite :memory:), Component (bUnit)
├── Dockerfile                      # Multi-stage production build
├── docker-compose.yml              # Web App + PostgreSQL 16
├── start-library.bat               # One-click Windows setup & launcher (auto-installs .NET 8)
└── .env.example                    # Environment configuration template
```

---

## Database Schema (ERD)

```mermaid
erDiagram
    Author ||--o{ Book : writes
    Publisher ||--o{ Book : publishes
    Genre ||--o{ Book : categorizes
    Book ||--o{ Loan : "lent in"
    Member ||--o{ Loan : borrows
    Loan ||--o| Fine : incurs
    Book ||--o{ Reservation : "reserved via"
    Member ||--o{ Reservation : places
    ApplicationUser }o--o| Member : "linked to"
```

---

## Default Seeded Accounts (Development)

Seeded automatically on first startup (override via environment variables in production):

| Role | Email | Password |
|---|---|---|
| **Admin** | `admin@library.local` | `Admin@Library123!` |
| **Librarian** | `librarian@library.local` | `Librarian@Library123!` |
| **Member** | `member@library.local` | `Member@Library123!` |

> Change these credentials via `.env` / environment variables before deploying anywhere publicly.

---

## Quick Start

### Option 1 — One-Click Launch on Windows (Recommended)

Simply **double-click `start-library.bat`** from the project root folder!

It automatically:
1. Checks for **.NET 8 SDK** across standard paths (and installs it silently to `%USERPROFILE%\.dotnet` without needing admin privileges if missing).
2. Verifies project files and restores NuGet packages on first run (skips restore on subsequent runs for faster startup).
3. Builds `LibrarySystem.Web` in **Release** mode (with `UseStaticWebAssets()` enabled so MudBlazor CSS/JS always load in both Development and Production).
4. Picks a free local port (`5000`, `5001`, `5050`, `5080`, `8085`, or `5095`), prints demo login accounts, waits until `/api/books` responds with HTTP `200`, and opens your browser automatically.

### Option 2 — Run Locally via CLI (.NET 8 SDK + SQLite)

```bash
git clone <your-repo-url>
cd LibraryManagementSystem
dotnet restore
dotnet build
dotnet run --project src/LibrarySystem.Web
```

- Web UI: `http://localhost:5000` (configured in `src/LibrarySystem.Web/Properties/launchSettings.json`)
- Swagger API Docs: `http://localhost:5000/swagger`
- Local SQLite database is created automatically at `src/LibrarySystem.Web/data/library.db` and seeded on first run.

### Option 3 — Run with Docker Compose (App + PostgreSQL 16)

```bash
cp .env.example .env
# Edit .env with your own secure passwords and JWT secret key
docker compose up --build -d
```

- Web UI: `http://localhost:8080`
- Swagger UI: `http://localhost:8080/swagger`
- Stop containers: `docker compose down`

### Switching Database Provider

Set `DatabaseProvider` in `appsettings.json` or environment variables:
- `Sqlite` *(default for local dev)*
- `PostgreSQL` *(default in `docker-compose.yml`)*
- `SqlServer`

> Note: When switching from SQLite to PostgreSQL or SQL Server in production, generate provider-specific migrations with `dotnet ef migrations add InitialCreate --project src/LibrarySystem.Infrastructure --startup-project src/LibrarySystem.Web`.

---

## REST API Endpoints

All protected endpoints accept either a **JWT Bearer token** (`Authorization: Bearer <token>`) or an authenticated session cookie.

| Area | Method & Route | Auth | Description |
|---|---|---|---|
| **Auth** | `POST /api/auth/login` | Anonymous | Authenticate & receive JWT token |
| **Auth** | `POST /api/auth/register` | Anonymous | Register a new Member account & receive JWT |
| **Books** | `GET /api/books` | Anonymous | Search/filter by `search`, `authorId`, `genreId`, `available` |
| **Books** | `GET /api/books/{id}` | Anonymous | Get book details + loan history |
| **Books** | `POST /api/books` | Admin, Librarian | Create a new book |
| **Books** | `PUT /api/books/{id}` | Admin, Librarian | Update book (validates active loans vs copies) |
| **Books** | `DELETE /api/books/{id}` | Admin, Librarian | Delete book (blocked if loan history exists) |
| **Catalog** | `GET/POST /api/authors` | Read: Public / Write: Staff | List or create authors |
| **Catalog** | `GET/POST /api/publishers` | Read: Public / Write: Staff | List or create publishers |
| **Catalog** | `GET/POST /api/genres` | Read: Public / Write: Staff | List or create genres |
| **Members** | `GET /api/members` | Admin, Librarian | Search/filter members by status |
| **Members** | `GET /api/members/{id}` | Admin, Librarian | Get member details |
| **Members** | `POST /api/members` | Admin, Librarian | Create library member |
| **Members** | `PUT /api/members/{id}` | Admin, Librarian | Update library member |
| **Members** | `PATCH /api/members/{id}/status` | Admin, Librarian | Activate or suspend member |
| **Loans** | `GET /api/loans` | Admin, Librarian | List loans (filter by `status`) |
| **Loans** | `GET /api/loans/my` | Authenticated | List current member's loans |
| **Loans** | `GET /api/loans/overdue` | Admin, Librarian | List overdue loans with estimated fines |
| **Loans** | `POST /api/loans/borrow` | Authenticated | Borrow a book (members only for self) |
| **Loans** | `POST /api/loans/{id}/return` | Admin, Librarian | Return loan & auto-create fine if late |
| **Fines** | `GET /api/fines` | Admin, Librarian | List fines (filter by `isPaid`) |
| **Fines** | `GET /api/fines/{id}` | Admin, Librarian | Get fine details |
| **Fines** | `PUT /api/fines/{id}/pay` | Admin, Librarian | Mark fine as paid |
| **Dashboard** | `GET /api/dashboard/summary` | Admin, Librarian | KPI metrics & recent overdue loans |

---

## Running Automated Tests

```bash
dotnet test LibraryManagementSystem.sln --verbosity normal
```

**26/26 tests passing:**
- **Unit tests (19):** `FineCalculatorTests`, `LoanServiceTests`, `BookServiceTests`, `ValidatorTests`
- **Integration tests (4):** SQLite in-memory repository CRUD, sequential member codes, overdue queries, full borrow → late return → fine → pay flow
- **Blazor component tests (3):** bUnit rendering of `BookList` and `LoanList` overdue row highlighting

---

## Pushing to GitHub

```bash
git init
git add .
git commit -m "Initial commit: Full-stack .NET 8 Library Management System"
git branch -M main
git remote add origin https://github.com/<your-username>/<your-repo>.git
git push -u origin main
```

---

## License

MIT License.
