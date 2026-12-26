-- Run ONCE (safe to rerun) against the EXISTING LocalDB instance.
-- Preserves all existing buses, routes, students, passes and passwords.
USE CampusTransitDB;
GO
IF COL_LENGTH('dbo.Users','Email') IS NULL ALTER TABLE dbo.Users ADD Email NVARCHAR(254) NULL;
IF COL_LENGTH('dbo.Users','DisplayName') IS NULL ALTER TABLE dbo.Users ADD DisplayName NVARCHAR(100) NULL;
IF COL_LENGTH('dbo.Users','UserRole') IS NULL ALTER TABLE dbo.Users ADD UserRole NVARCHAR(12) NOT NULL CONSTRAINT DF_Users_Role DEFAULT N'Admin';
IF COL_LENGTH('dbo.Users','GoogleSubject') IS NULL ALTER TABLE dbo.Users ADD GoogleSubject NVARCHAR(128) NULL;
IF COL_LENGTH('dbo.Users','TotpSecret') IS NULL ALTER TABLE dbo.Users ADD TotpSecret VARBINARY(MAX) NULL;
IF COL_LENGTH('dbo.Users','TwoFactorEnabled') IS NULL ALTER TABLE dbo.Users ADD TwoFactorEnabled BIT NOT NULL CONSTRAINT DF_Users_2FA DEFAULT 0;
GO
IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID('dbo.Users') AND name='UX_Users_Email')
 CREATE UNIQUE INDEX UX_Users_Email ON dbo.Users(Email) WHERE Email IS NOT NULL;
IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID('dbo.Users') AND name='UX_Users_Google')
 CREATE UNIQUE INDEX UX_Users_Google ON dbo.Users(GoogleSubject) WHERE GoogleSubject IS NOT NULL;
GO
IF OBJECT_ID('dbo.Notifications','U') IS NULL
 CREATE TABLE dbo.Notifications (
 NotificationId INT IDENTITY PRIMARY KEY, UserId INT NOT NULL REFERENCES dbo.Users(UserId) ON DELETE CASCADE,
 Title NVARCHAR(120) NOT NULL, Body NVARCHAR(400) NOT NULL, IsRead BIT NOT NULL DEFAULT 0,
 CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME());
GO
IF OBJECT_ID('dbo.SupportTickets','U') IS NULL
 CREATE TABLE dbo.SupportTickets (
 TicketId INT IDENTITY PRIMARY KEY, UserId INT NOT NULL REFERENCES dbo.Users(UserId),
 Subject NVARCHAR(160) NOT NULL, Description NVARCHAR(1500) NOT NULL,
 Status NVARCHAR(16) NOT NULL DEFAULT 'Open' CHECK (Status IN ('Open','In Progress','Resolved','Closed')),
 CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(), UpdatedAt DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME());
GO
IF OBJECT_ID('dbo.TicketReplies','U') IS NULL
 CREATE TABLE dbo.TicketReplies (
 ReplyId INT IDENTITY PRIMARY KEY, TicketId INT NOT NULL REFERENCES dbo.SupportTickets(TicketId) ON DELETE CASCADE,
 UserId INT NOT NULL REFERENCES dbo.Users(UserId), Message NVARCHAR(1200) NOT NULL,
 CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME());
GO
IF OBJECT_ID('dbo.GatewayOrders','U') IS NULL
 CREATE TABLE dbo.GatewayOrders (
 GatewayOrderId INT IDENTITY PRIMARY KEY, PassId INT NOT NULL REFERENCES dbo.BusPasses(PassId),
 ProviderOrderId NVARCHAR(100) NOT NULL UNIQUE, PaymentId NVARCHAR(100) NULL,
 AmountPaise BIGINT NOT NULL CHECK (AmountPaise > 0),
 Status NVARCHAR(16) NOT NULL DEFAULT 'Created' CHECK(Status IN('Created','Paid')),
 CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(), VerifiedAt DATETIME2(0) NULL);
GO
IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID('dbo.Notifications') AND name='IX_Notifications_User')
 CREATE INDEX IX_Notifications_User ON dbo.Notifications(UserId,IsRead,CreatedAt DESC);
IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID('dbo.SupportTickets') AND name='IX_Tickets_User')
 CREATE INDEX IX_Tickets_User ON dbo.SupportTickets(UserId,CreatedAt DESC);
IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID('dbo.BusPasses') AND name='IX_Passes_Validity')
 CREATE INDEX IX_Passes_Validity ON dbo.BusPasses(ValidTo,ValidFrom) INCLUDE(RequestId,PaymentStatus);
IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID('dbo.TransportRequests') AND name='IX_Requests_Route_Status')
 CREATE INDEX IX_Requests_Route_Status ON dbo.TransportRequests(RouteId,Status) INCLUDE(StudentId,StopId);
GO
PRINT 'Optional features schema ready. All previous records preserved.';
