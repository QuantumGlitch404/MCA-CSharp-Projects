# Online Examination System (OES.WEB)

ASP.NET Core Razor Pages Online Examination System built with .NET 10 and SQL Server.

## Team Members
- **Lovnish Saini**
- **Deepak**
- **Raveedra**

## Solution Structure
- `OES.WEB` – Razor Pages web application (Admin & Student portals, authentication, exam flow)
- `OES.MODELS` – Domain models and view models
- `OES.DATA` – SQL Server data access repositories
- `OES.SERVICES` – Business logic and authentication services
- `OES.TESTS` – Project tests
- `InitTables_Clean.sql` – SQL Server schema script (10 tables)

## Getting Started
1. Run `InitTables_Clean.sql` on your SQL Server / LocalDB database named `OES`.
2. Update `OES.WEB/appsettings.json` (or use .NET User Secrets) with:
   - `ConnectionStrings:DefaultConnection` (defaults to `(localdb)\MSSQLLocalDB`)
   - `Authentication:Google:ClientId` and `ClientSecret` (optional, for Google Sign-In)
   - `Gemini:ApiKey` (optional, for AI question generation)
3. Build and run:
   ```powershell
   dotnet build OES.WEB.slnx
   dotnet run --project OES.WEB/OES.WEB.csproj
   ```

> Note: Production configuration (`appsettings.Production.json`) and local deployment scripts containing credentials are intentionally excluded from this repository.
