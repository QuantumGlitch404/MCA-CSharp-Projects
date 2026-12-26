# Group 4 - Manual test cases

**Execution status:** The original project compiled and its SQL database was initialized successfully on 19 Nov 2026; login/dashboard were shown running. The **new revised ZIP requires a fresh build and functional retest**. Mark each case Pass/Fail after running it.

| ID | Module | Input / steps | Expected result | Result |
|---|---|---|---|---|
| T01 | Login | admin + admin123 | Dashboard opens | Not run |
| T02 | Login | Invalid username / password | Login error; protected pages remain inaccessible | Not run |
| T03 | Buses | Save CT-104, capacity 30, driver and phone | Record appears in GridView | Not run |
| T04 | Buses | Set capacity to 0 | Validation error; nothing saved | Not run |
| T05 | Buses | Search CT-101 | Existing demo bus appears | Not run |
| T06 | Routes | Assign new bus to a route | Route is created | Not run |
| T07 | Routes | Assign same bus to two routes | Unique constraint causes user-facing error | Not run |
| T08 | Stops | Add stop 1 for route | Stop appears in GridView | Not run |
| T09 | Stops | Duplicate stop order on a route | Error; duplicate not inserted | Not run |
| T10 | Students | Add fictional student DEMO007 | Student appears in directory | Not run |
| T11 | Requests | Choose route and then a stop | Stop dropdown shows stops for selected route | Not run |
| T12 | Requests | Create request and click Approve | Status changes Pending -> Approved | Not run |
| T13 | Requests | Create duplicate active request for student | Validation error | Not run |
| T14 | Passes | Issue valid pass to approved request | Unique pass number generated | Not run |
| T15 | Passes | Start date after end date | Validation error | Not run |
| T16 | Passes | Issue overlapping pass for same student | Duplicate validity rejected | Not run |
| T17 | Passes | Pending -> Mark paid | Payment status becomes Paid | Not run |
| T18 | Passes | Click Print | Printable pass displays student, route, stop, validity, payment | Not run |
| T19 | Reports | View occupancy report | Capacity, occupied and available seats shown | Not run |
| T20 | Reports | Filter by route | Only riders for selected route shown | Not run |
| T21 | Auth | Open Dashboard.aspx after sign-out | Redirected to login | Not run |
| T22 | Error handling | Wrong DB name in Web.config | Error surfaced without SQL stack trace in production mode | Not run |
| T23 | Reports | Select one route and Apply Filter | Occupancy, students and payments all show the selected route | Not run |
| T24 | Routes | Edit a route with an already-assigned bus | Assigned bus remains available for editing | Not run |
| T25 | Requests | Submit a request with an inactive student/route/stop | Reject and display validation message | Not run |
| T26 | Students | Enter phone as abc or 123 | Invalid phone number rejected | Not run |
| T27 | Header | Navigate to Buses, Routes and Reports | Active navigation and title change; username displays Admin | Not run |
| T28 | UI | Inspect login, sidebar, footer and printable pass | No Academic Demo label; consistent header and layout | Not run |
| T29 | Requests | Student with only expired passes submits a new request | New request permitted, pending approval | Not run |
| T30 | ViewState postback | Open a fresh Buses page, click Search, Clear, Save, and Edit; then apply Reports filter | No ViewState MAC exception; commands reach their handlers | Not run |
| T31 | Students | Add a new fictional student, then click Delete and confirm | Student is absent from GridView and dbo.Students | Not run |
| T32 | Students | Click Delete on a student with requests and passes; confirm | Student, linked requests, linked passes deleted together | Not run |
| T33 | Students | Click Delete then Cancel | No records deleted | Not run |

## Quick walkthrough acceptance

- [ ] Execute SQL script successfully in LocalDB
- [ ] Login with demo admin
- [ ] Check initial counts (normally 3 buses, 3 routes, 6 students, 3 passes; values vary if previous tests modified the database)
- [ ] Create and search a new bus
- [ ] Create route + stop
- [ ] Create and approve transport request for DEMO006
- [ ] Issue pass and print it
- [ ] Confirm report updates
- [ ] Capture authentic screenshots from the running app for project report
- [ ] Each team member rehearses two .NET concepts

**Deletion warning:** The new Students action permanently removes the selected fictional student, their requests and bus passes after explicit confirmation. There is no database migration required.


## New CRUD revision: functional acceptance (run on Windows)

| ID | Module | Action | Expected result | Result |
|---|---|---|---|---|
| T34 | Buses | Add, Edit, Update bus phone; Delete unassigned test bus | New values persist; unassigned bus removed | Not run |
| T35 | Buses | Try Delete bus already assigned to route | Deletion blocked with explanation | Not run |
| T36 | Routes | Add, Edit, Update route; Delete after stops removed | Edited route persists; safe deletion works | Not run |
| T37 | Routes | Try Delete route with stops or requests | Deletion blocked | Not run |
| T38 | Stops | Add, Edit, Update, Delete unused stop | Stop CRUD works | Not run |
| T39 | Stops | Try Delete stop used by request | Deletion blocked | Not run |
| T40 | Students | Add, Edit, Update, Delete test student | Student CRUD works and cascades linked records | Not run |
| T41 | Requests | Add, Edit notes, Update, Approve or Reject | Pending request editable; status changes | Not run |
| T42 | Requests | Delete request with generated pass | Request and pass deleted atomically | Not run |
| T43 | Passes | Add, Edit, Update dates/amount/payment, Print and Delete | Data changes persist; pass printable and deletable | Not run |
| T44 | Passes | Update to overlap student pass / exceed capacity | Validation blocks operation | Not run |
| T45 | All | Click Delete then cancel confirmation | Record remains unchanged | Not run |
| T46 | All | Click Update without first selecting Edit | Validation error; no insert/update | Not run |
| T47 | All | Apply Filter, Search, Add, Update repeatedly | No ViewState MAC failure | Not run |
