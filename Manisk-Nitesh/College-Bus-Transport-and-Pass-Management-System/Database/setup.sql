-- Group 4: Campus Transit - SQL Server / LocalDB database setup
-- Run this entire file using SQL Server Management Studio or sqlcmd on a local development DB.
-- Re-runnable: existing tables and saved records are preserved. Demo seed only runs if the individual table is empty.
IF DB_ID(N'CampusTransitDB') IS NULL
    CREATE DATABASE CampusTransitDB;
GO
USE CampusTransitDB;
GO

IF OBJECT_ID(N'dbo.Users',N'U') IS NULL
CREATE TABLE dbo.Users
(
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash VARBINARY(32) NOT NULL,
    PasswordSalt VARBINARY(16) NOT NULL,
    Iterations INT NOT NULL CHECK (Iterations >= 100000),
    IsActive BIT NOT NULL CONSTRAINT DF_Users_Active DEFAULT (1)
);
GO
IF OBJECT_ID(N'dbo.Buses',N'U') IS NULL
CREATE TABLE dbo.Buses
(
    BusId INT IDENTITY(1,1) PRIMARY KEY,
    BusNumber NVARCHAR(20) NOT NULL UNIQUE,
    Capacity INT NOT NULL CHECK (Capacity BETWEEN 1 AND 100),
    DriverName NVARCHAR(100) NOT NULL,
    ContactPhone NVARCHAR(20) NOT NULL,
    IsActive BIT NOT NULL CONSTRAINT DF_Buses_Active DEFAULT (1)
);
GO
IF OBJECT_ID(N'dbo.Routes',N'U') IS NULL
CREATE TABLE dbo.Routes
(
    RouteId INT IDENTITY(1,1) PRIMARY KEY,
    RouteName NVARCHAR(100) NOT NULL UNIQUE,
    StartPoint NVARCHAR(100) NOT NULL,
    EndPoint NVARCHAR(100) NOT NULL,
    BusId INT NOT NULL UNIQUE REFERENCES dbo.Buses(BusId),
    DepartureTime TIME(0) NOT NULL,
    IsActive BIT NOT NULL CONSTRAINT DF_Routes_Active DEFAULT (1)
);
GO
IF OBJECT_ID(N'dbo.Stops',N'U') IS NULL
CREATE TABLE dbo.Stops
(
    StopId INT IDENTITY(1,1) PRIMARY KEY,
    RouteId INT NOT NULL REFERENCES dbo.Routes(RouteId),
    StopName NVARCHAR(100) NOT NULL,
    StopOrder INT NOT NULL CHECK (StopOrder BETWEEN 1 AND 100),
    PickupTime TIME(0) NOT NULL,
    IsActive BIT NOT NULL CONSTRAINT DF_Stops_Active DEFAULT (1),
    CONSTRAINT UQ_Stops_Order UNIQUE(RouteId,StopOrder),
    CONSTRAINT UQ_Stops_Name UNIQUE(RouteId,StopName),
    CONSTRAINT UQ_Stops_StopRoute UNIQUE(StopId,RouteId)
);
GO
IF OBJECT_ID(N'dbo.Students',N'U') IS NULL
CREATE TABLE dbo.Students
(
    StudentId INT IDENTITY(1,1) PRIMARY KEY,
    EnrollmentNo NVARCHAR(30) NOT NULL UNIQUE,
    FullName NVARCHAR(100) NOT NULL,
    Course NVARCHAR(80) NOT NULL,
    Semester INT NOT NULL CHECK (Semester BETWEEN 1 AND 12),
    Phone NVARCHAR(20) NOT NULL,
    IsActive BIT NOT NULL CONSTRAINT DF_Students_Active DEFAULT (1)
);
GO
IF OBJECT_ID(N'dbo.TransportRequests',N'U') IS NULL
CREATE TABLE dbo.TransportRequests
(
    RequestId INT IDENTITY(1,1) PRIMARY KEY,
    StudentId INT NOT NULL REFERENCES dbo.Students(StudentId),
    RouteId INT NOT NULL REFERENCES dbo.Routes(RouteId),
    StopId INT NOT NULL,
    RequestDate DATETIME2(0) NOT NULL CONSTRAINT DF_Requests_Date DEFAULT SYSDATETIME(),
    Status NVARCHAR(10) NOT NULL CONSTRAINT DF_Requests_Status DEFAULT ('Pending')
         CHECK (Status IN (N'Pending',N'Approved',N'Rejected')),
    Notes NVARCHAR(200) NULL,
    CONSTRAINT FK_Requests_StopRoute FOREIGN KEY (StopId,RouteId) REFERENCES dbo.Stops(StopId,RouteId)
);
GO
IF OBJECT_ID(N'dbo.BusPasses',N'U') IS NULL
CREATE TABLE dbo.BusPasses
(
    PassId INT IDENTITY(1,1) PRIMARY KEY,
    PassNumber NVARCHAR(32) NOT NULL UNIQUE,
    RequestId INT NOT NULL REFERENCES dbo.TransportRequests(RequestId),
    ValidFrom DATE NOT NULL,
    ValidTo DATE NOT NULL,
    PaymentStatus NVARCHAR(10) NOT NULL CHECK (PaymentStatus IN (N'Pending',N'Paid')),
    Amount DECIMAL(10,2) NOT NULL CHECK (Amount BETWEEN 0 AND 100000),
    IssuedOn DATETIME2(0) NOT NULL CONSTRAINT DF_Passes_Issued DEFAULT SYSDATETIME(),
    CONSTRAINT CK_Passes_DateRange CHECK (ValidTo >= ValidFrom)
);
GO

-- Demo user account: admin / admin123. Change before non-demo use.
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username=N'admin')
INSERT INTO dbo.Users(Username,PasswordHash,PasswordSalt,Iterations)
VALUES (N'admin',0x318324D0BE3A620292001A16C46A05F0E3C15294FC78F218834D5BB60E83D35F,0xFB664093DFFCD46C6524B1FA98B7B40A,200000);
GO
IF NOT EXISTS(SELECT 1 FROM dbo.Buses)
INSERT INTO dbo.Buses(BusNumber,Capacity,DriverName,ContactPhone)
VALUES (N'CT-101',40,N'Ravi Kumar',N'9000000001'),
       (N'CT-102',35,N'Mohan Singh',N'9000000002'),
       (N'CT-103',45,N'Arjun Mehta',N'9000000003');
GO
IF NOT EXISTS(SELECT 1 FROM dbo.Routes)
INSERT INTO dbo.Routes(RouteName,StartPoint,EndPoint,BusId,DepartureTime)
SELECT d.RouteName,d.StartPoint,d.EndPoint,b.BusId,d.DepartureTime
FROM (VALUES
(N'North City Route',N'Central Station',N'College Campus',N'CT-101',CONVERT(time,'07:30')),
(N'East Campus Route',N'East Market',N'College Campus',N'CT-102',CONVERT(time,'07:45')),
(N'South Residential Route',N'South Circle',N'College Campus',N'CT-103',CONVERT(time,'07:15'))
) d(RouteName,StartPoint,EndPoint,BusNumber,DepartureTime)
JOIN dbo.Buses b ON b.BusNumber=d.BusNumber;
GO
IF NOT EXISTS(SELECT 1 FROM dbo.Stops)
INSERT INTO dbo.Stops(RouteId,StopName,StopOrder,PickupTime)
SELECT r.RouteId,d.StopName,d.StopOrder,d.PickupTime
FROM (VALUES
(N'North City Route',N'Central Station',1,CONVERT(time,'07:30')),
(N'North City Route',N'Museum Junction',2,CONVERT(time,'07:45')),
(N'East Campus Route',N'East Market',1,CONVERT(time,'07:45')),
(N'East Campus Route',N'Library Square',2,CONVERT(time,'08:00')),
(N'South Residential Route',N'South Circle',1,CONVERT(time,'07:15')),
(N'South Residential Route',N'Green Park',2,CONVERT(time,'07:35'))
) d(RouteName,StopName,StopOrder,PickupTime)
JOIN dbo.Routes r ON r.RouteName=d.RouteName;
GO
IF NOT EXISTS(SELECT 1 FROM dbo.Students)
INSERT INTO dbo.Students(EnrollmentNo,FullName,Course,Semester,Phone)
VALUES (N'DEMO001',N'Aanya Sharma',N'MCA',3,N'9000001001'),
(N'DEMO002',N'Kabir Verma',N'MCA',3,N'9000001002'),
(N'DEMO003',N'Diya Jain',N'BCA',5,N'9000001003'),
(N'DEMO004',N'Rohan Gupta',N'MCA',1,N'9000001004'),
(N'DEMO005',N'Meera Patel',N'BTech CSE',5,N'9000001005'),
(N'DEMO006',N'Aarav Joshi',N'BCA',3,N'9000001006');
GO
IF NOT EXISTS(SELECT 1 FROM dbo.TransportRequests)
INSERT INTO dbo.TransportRequests(StudentId,RouteId,StopId,Status,Notes)
SELECT s.StudentId,r.RouteId,st.StopId,d.Status,N'Demonstration record'
FROM (VALUES
(N'DEMO001',N'North City Route',N'Central Station',N'Approved'),
(N'DEMO002',N'North City Route',N'Museum Junction',N'Approved'),
(N'DEMO003',N'East Campus Route',N'East Market',N'Approved'),
(N'DEMO004',N'South Residential Route',N'Green Park',N'Pending'),
(N'DEMO005',N'East Campus Route',N'Library Square',N'Pending')
) d(EnrollmentNo,RouteName,StopName,Status)
JOIN dbo.Students s ON s.EnrollmentNo=d.EnrollmentNo
JOIN dbo.Routes r ON r.RouteName=d.RouteName
JOIN dbo.Stops st ON st.RouteId=r.RouteId AND st.StopName=d.StopName;
GO
IF NOT EXISTS(SELECT 1 FROM dbo.BusPasses)
INSERT INTO dbo.BusPasses(PassNumber,RequestId,ValidFrom,ValidTo,PaymentStatus,Amount)
SELECT d.PassNumber,tr.RequestId,DATEADD(day,-10,CAST(GETDATE() AS date)),
       DATEADD(day,50,CAST(GETDATE() AS date)),d.PaymentStatus,d.Amount
FROM (VALUES
(N'CT-DEMO-001',N'DEMO001',N'Paid',CAST(1200.00 AS decimal(10,2))),
(N'CT-DEMO-002',N'DEMO002',N'Pending',CAST(1200.00 AS decimal(10,2))),
(N'CT-DEMO-003',N'DEMO003',N'Paid',CAST(900.00 AS decimal(10,2)))
) d(PassNumber,EnrollmentNo,PaymentStatus,Amount)
JOIN dbo.Students s ON s.EnrollmentNo=d.EnrollmentNo
JOIN dbo.TransportRequests tr ON tr.StudentId=s.StudentId AND tr.Status=N'Approved';
GO
PRINT N'CampusTransitDB ready. Demo login: admin / admin123';
GO
