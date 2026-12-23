ONLINE APPOINTMENT AND SERVICE REQUEST MANAGEMENT SYSTEM
ASP.NET Web Forms | C# | .NET Framework 4.8 | SQL Server | ADO.NET

REQUIREMENTS
- Visual Studio 2019/2022 with ASP.NET and web development workload
- .NET Framework 4.8 Developer Pack
- SQL Server Express / LocalDB / SQL Server
- SQL Server Management Studio (optional)

SETUP
1. Extract the ZIP.
2. Open SQL Server Management Studio and run Database/AppointmentDB.sql.
3. Open the folder in Visual Studio:
   - File > Open > Web Site
   - Select the extracted AppointmentManagementSystem folder.
   (This is an ASP.NET Web Site project, so it does not need a .csproj file.)
4. Open Web.config and update the connection string if your SQL Server instance is not
   (localdb)\MSSQLLocalDB.
5. Run the website using Login.aspx as the start page.
6. Register a normal user account.
7. To create an admin account:
   - Register a user normally.
   - In SQL Server run:
       UPDATE Users SET Role='Admin' WHERE Email='your-email@example.com';
   - Log out and log in again.
8. Log in as admin and open Admin/ManageCategories.aspx and Admin/ManageSlots.aspx
   to add service categories and appointment slots.

DEMO FLOW
- Register a user and log in.
- Admin creates categories and future slots.
- User books a slot from BookAppointment.aspx.
- Admin approves/rejects the request in Admin/ManageAppointments.aspx.
- User checks status in MyAppointments.aspx and can cancel pending/approved requests.

IMPORTANT
- This is an academic/demo project. Change the database password/connection settings
  for your environment. Do not deploy with demo settings.
- Passwords are stored as salted PBKDF2 hashes.
- All SQL commands use parameters.
- Admin role is assigned manually in SQL to prevent users selecting their own role.
- Slot availability is calculated from Pending/Approved appointments, so a rejected
  or cancelled appointment releases the slot.
