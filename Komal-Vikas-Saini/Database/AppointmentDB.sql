CREATE DATABASE AppointmentDB;
GO
USE AppointmentDB;
GO

CREATE TABLE Users(
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(150) NOT NULL UNIQUE,
    Phone NVARCHAR(20) NULL,
    PasswordHash NVARCHAR(300) NOT NULL,
    Role NVARCHAR(10) NOT NULL DEFAULT 'User'
        CHECK (Role IN ('User','Admin')),
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
);

CREATE TABLE ServiceCategories(
    CategoryID INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(100) NOT NULL UNIQUE,
    Description NVARCHAR(300) NULL,
    IsActive BIT NOT NULL DEFAULT 1
);

CREATE TABLE AppointmentSlots(
    SlotID INT IDENTITY(1,1) PRIMARY KEY,
    SlotDate DATE NOT NULL,
    StartTime TIME NOT NULL,
    EndTime TIME NOT NULL,
    CONSTRAINT CK_Slot_Time CHECK (EndTime > StartTime),
    CONSTRAINT UQ_Slot UNIQUE(SlotDate,StartTime,EndTime)
);

CREATE TABLE Appointments(
    AppointmentID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NOT NULL FOREIGN KEY REFERENCES Users(UserID),
    CategoryID INT NOT NULL FOREIGN KEY REFERENCES ServiceCategories(CategoryID),
    SlotID INT NOT NULL FOREIGN KEY REFERENCES AppointmentSlots(SlotID),
    Description NVARCHAR(1000) NOT NULL,
    Status NVARCHAR(15) NOT NULL DEFAULT 'Pending'
        CHECK (Status IN ('Pending','Approved','Rejected','Cancelled')),
    RequestDate DATETIME NOT NULL DEFAULT GETDATE()
);
CREATE INDEX IX_Appointments_Slot_Status ON Appointments(SlotID,Status);
CREATE INDEX IX_Appointments_Date_Status ON Appointments(Status);

INSERT INTO ServiceCategories(CategoryName,Description) VALUES
('Computer Lab Support','Computer, software and lab-related assistance'),
('College Helpdesk','General student support and information'),
('Library Service','Library account and book-related assistance'),
('IT Support','Network, email and technical support');
GO
