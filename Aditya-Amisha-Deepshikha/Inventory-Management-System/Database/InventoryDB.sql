-- =========================================================================================
-- DATABASE CREATION & UPGRADE SCRIPT: Inventory and Stock Management System
-- Technology: Microsoft SQL Server 2016 / 2019 / 2022 / LocalDB
-- Description: Complete schema, constraints, indexes, views, stored procedures,
--              and mathematically consistent sample data.
-- =========================================================================================

-- 1. CREATE DATABASE
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'InventoryDB')
BEGIN
    CREATE DATABASE InventoryDB;
    PRINT 'Database [InventoryDB] created successfully.';
END
ELSE
BEGIN
    PRINT 'Database [InventoryDB] already exists.';
END
GO

USE InventoryDB;
GO

-- =========================================================================================
-- 2. CREATE CORE TABLES (IF NOT EXIST)
-- =========================================================================================

-- TABLE 1: Users (Admin & Operator Accounts)
IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users (
        UserID INT IDENTITY(1,1) NOT NULL,
        Username NVARCHAR(50) NOT NULL,
        PasswordHash NVARCHAR(255) NOT NULL,
        Role NVARCHAR(20) NOT NULL CONSTRAINT DF_Users_Role DEFAULT 'Admin',
        CreatedDate DATETIME NOT NULL CONSTRAINT DF_Users_CreatedDate DEFAULT GETDATE(),
        CONSTRAINT PK_Users PRIMARY KEY CLUSTERED (UserID ASC),
        CONSTRAINT UQ_Users_Username UNIQUE (Username)
    );
END
GO

-- Upgrade Users table with new authentication and profile columns if not present
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Users') AND name = 'FullName')
    ALTER TABLE dbo.Users ADD FullName NVARCHAR(100) NULL;
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Users') AND name = 'Email')
    ALTER TABLE dbo.Users ADD Email NVARCHAR(100) NULL;
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Users') AND name = 'MobileNumber')
    ALTER TABLE dbo.Users ADD MobileNumber NVARCHAR(20) NULL;
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Users') AND name = 'ProfileImage')
    ALTER TABLE dbo.Users ADD ProfileImage NVARCHAR(255) NULL;
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Users') AND name = 'TwoFactorEnabled')
    ALTER TABLE dbo.Users ADD TwoFactorEnabled BIT NOT NULL CONSTRAINT DF_Users_TwoFactorEnabled DEFAULT 0;
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Users') AND name = 'TwoFactorSecret')
    ALTER TABLE dbo.Users ADD TwoFactorSecret NVARCHAR(50) NULL;
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Users') AND name = 'OtpExpiry')
    ALTER TABLE dbo.Users ADD OtpExpiry DATETIME NULL;
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Users') AND name = 'OtpAttempts')
    ALTER TABLE dbo.Users ADD OtpAttempts INT NOT NULL CONSTRAINT DF_Users_OtpAttempts DEFAULT 0;
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Users') AND name = 'GoogleId')
    ALTER TABLE dbo.Users ADD GoogleId NVARCHAR(100) NULL;
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Users') AND name = 'AuthProvider')
    ALTER TABLE dbo.Users ADD AuthProvider NVARCHAR(50) NOT NULL CONSTRAINT DF_Users_AuthProvider DEFAULT 'Local';
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Users') AND name = 'LastLoginDate')
    ALTER TABLE dbo.Users ADD LastLoginDate DATETIME NULL;
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Users') AND name = 'LastLoginIP')
    ALTER TABLE dbo.Users ADD LastLoginIP NVARCHAR(50) NULL;
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Users') AND name = 'EmailVerified')
    ALTER TABLE dbo.Users ADD EmailVerified BIT NOT NULL CONSTRAINT DF_Users_EmailVerified DEFAULT 0;
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Users') AND name = 'PasswordResetToken')
    ALTER TABLE dbo.Users ADD PasswordResetToken NVARCHAR(100) NULL;
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Users') AND name = 'PasswordResetExpiry')
    ALTER TABLE dbo.Users ADD PasswordResetExpiry DATETIME NULL;
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Users') AND name = 'IsActive')
    ALTER TABLE dbo.Users ADD IsActive BIT NOT NULL CONSTRAINT DF_Users_IsActive DEFAULT 1;
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Users') AND name = 'Department')
    ALTER TABLE dbo.Users ADD Department NVARCHAR(60) NULL;
GO

-- TABLE 2: Suppliers
IF OBJECT_ID(N'dbo.Suppliers', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Suppliers (
        SupplierID INT IDENTITY(1,1) NOT NULL,
        SupplierName NVARCHAR(100) NOT NULL,
        ContactNumber NVARCHAR(15) NULL,
        Email NVARCHAR(100) NULL,
        Address NVARCHAR(250) NULL,
        CreatedDate DATETIME NOT NULL CONSTRAINT DF_Suppliers_CreatedDate DEFAULT GETDATE(),
        CONSTRAINT PK_Suppliers PRIMARY KEY CLUSTERED (SupplierID ASC)
    );
END
GO

-- TABLE 3: Products
IF OBJECT_ID(N'dbo.Products', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Products (
        ProductID INT IDENTITY(1,1) NOT NULL,
        ProductName NVARCHAR(100) NOT NULL,
        Category NVARCHAR(50) NOT NULL,
        SupplierID INT NOT NULL,
        PurchasePrice DECIMAL(10,2) NOT NULL,
        SellingPrice DECIMAL(10,2) NOT NULL,
        Quantity INT NOT NULL CONSTRAINT DF_Products_Quantity DEFAULT 0,
        MinimumStock INT NOT NULL CONSTRAINT DF_Products_MinimumStock DEFAULT 5,
        CreatedDate DATETIME NOT NULL CONSTRAINT DF_Products_CreatedDate DEFAULT GETDATE(),
        CONSTRAINT PK_Products PRIMARY KEY CLUSTERED (ProductID ASC),
        CONSTRAINT FK_Products_Suppliers FOREIGN KEY (SupplierID) REFERENCES dbo.Suppliers (SupplierID),
        CONSTRAINT CHK_Products_PurchasePrice CHECK (PurchasePrice >= 0),
        CONSTRAINT CHK_Products_SellingPrice CHECK (SellingPrice >= 0),
        CONSTRAINT CHK_Products_Quantity CHECK (Quantity >= 0),
        CONSTRAINT CHK_Products_MinimumStock CHECK (MinimumStock >= 0)
    );
END
GO

-- TABLE 4: Purchases (Master/Header)
IF OBJECT_ID(N'dbo.Purchases', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Purchases (
        PurchaseID INT IDENTITY(1,1) NOT NULL,
        SupplierID INT NOT NULL,
        PurchaseDate DATETIME NOT NULL CONSTRAINT DF_Purchases_PurchaseDate DEFAULT GETDATE(),
        TotalAmount DECIMAL(12,2) NOT NULL CONSTRAINT DF_Purchases_TotalAmount DEFAULT 0.00,
        Remarks NVARCHAR(250) NULL,
        CONSTRAINT PK_Purchases PRIMARY KEY CLUSTERED (PurchaseID ASC),
        CONSTRAINT FK_Purchases_Suppliers FOREIGN KEY (SupplierID) REFERENCES dbo.Suppliers (SupplierID),
        CONSTRAINT CHK_Purchases_TotalAmount CHECK (TotalAmount >= 0)
    );
END
GO

-- TABLE 5: PurchaseItems (Detail/Lines)
IF OBJECT_ID(N'dbo.PurchaseItems', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PurchaseItems (
        PurchaseItemID INT IDENTITY(1,1) NOT NULL,
        PurchaseID INT NOT NULL,
        ProductID INT NOT NULL,
        Quantity INT NOT NULL,
        PurchasePrice DECIMAL(10,2) NOT NULL,
        Subtotal DECIMAL(12,2) NOT NULL,
        CONSTRAINT PK_PurchaseItems PRIMARY KEY CLUSTERED (PurchaseItemID ASC),
        CONSTRAINT FK_PurchaseItems_Purchases FOREIGN KEY (PurchaseID) REFERENCES dbo.Purchases (PurchaseID) ON DELETE CASCADE,
        CONSTRAINT FK_PurchaseItems_Products FOREIGN KEY (ProductID) REFERENCES dbo.Products (ProductID),
        CONSTRAINT CHK_PurchaseItems_Quantity CHECK (Quantity > 0),
        CONSTRAINT CHK_PurchaseItems_Price CHECK (PurchasePrice >= 0),
        CONSTRAINT CHK_PurchaseItems_Subtotal CHECK (Subtotal >= 0)
    );
END
GO

-- TABLE 6: Sales (Master/Header)
IF OBJECT_ID(N'dbo.Sales', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Sales (
        SaleID INT IDENTITY(1,1) NOT NULL,
        CustomerName NVARCHAR(100) NULL CONSTRAINT DF_Sales_CustomerName DEFAULT 'Walk-in Customer',
        CustomerContact NVARCHAR(20) NULL,
        SaleDate DATETIME NOT NULL CONSTRAINT DF_Sales_SaleDate DEFAULT GETDATE(),
        TotalAmount DECIMAL(12,2) NOT NULL CONSTRAINT DF_Sales_TotalAmount DEFAULT 0.00,
        CONSTRAINT PK_Sales PRIMARY KEY CLUSTERED (SaleID ASC),
        CONSTRAINT CHK_Sales_TotalAmount CHECK (TotalAmount >= 0)
    );
END
GO

-- TABLE 7: SaleItems (Detail/Lines)
IF OBJECT_ID(N'dbo.SaleItems', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SaleItems (
        SaleItemID INT IDENTITY(1,1) NOT NULL,
        SaleID INT NOT NULL,
        ProductID INT NOT NULL,
        Quantity INT NOT NULL,
        SellingPrice DECIMAL(10,2) NOT NULL,
        Subtotal DECIMAL(12,2) NOT NULL,
        CONSTRAINT PK_SaleItems PRIMARY KEY CLUSTERED (SaleItemID ASC),
        CONSTRAINT FK_SaleItems_Sales FOREIGN KEY (SaleID) REFERENCES dbo.Sales (SaleID) ON DELETE CASCADE,
        CONSTRAINT FK_SaleItems_Products FOREIGN KEY (ProductID) REFERENCES dbo.Products (ProductID),
        CONSTRAINT CHK_SaleItems_Quantity CHECK (Quantity > 0),
        CONSTRAINT CHK_SaleItems_Price CHECK (SellingPrice >= 0),
        CONSTRAINT CHK_SaleItems_Subtotal CHECK (Subtotal >= 0)
    );
END
GO

-- TABLE 8: Notifications
IF OBJECT_ID(N'dbo.Notifications', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Notifications (
        NotificationID INT IDENTITY(1,1) NOT NULL,
        UserID INT NULL,
        Title NVARCHAR(150) NOT NULL,
        Message NVARCHAR(500) NOT NULL,
        Type NVARCHAR(50) NOT NULL CONSTRAINT DF_Notifications_Type DEFAULT 'System',
        IsRead BIT NOT NULL CONSTRAINT DF_Notifications_IsRead DEFAULT 0,
        LinkUrl NVARCHAR(255) NULL,
        CreatedDate DATETIME NOT NULL CONSTRAINT DF_Notifications_CreatedDate DEFAULT GETDATE(),
        CONSTRAINT PK_Notifications PRIMARY KEY CLUSTERED (NotificationID ASC),
        CONSTRAINT FK_Notifications_Users FOREIGN KEY (UserID) REFERENCES dbo.Users (UserID) ON DELETE SET NULL
    );
END
GO

-- TABLE 9: Payments
IF OBJECT_ID(N'dbo.Payments', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Payments (
        PaymentID INT IDENTITY(1,1) NOT NULL,
        ReceiptNumber NVARCHAR(50) NOT NULL,
        OrderId NVARCHAR(100) NULL,
        TransactionId NVARCHAR(100) NULL,
        CustomerName NVARCHAR(100) NOT NULL,
        CustomerEmail NVARCHAR(100) NULL,
        CustomerContact NVARCHAR(20) NULL,
        Amount DECIMAL(12,2) NOT NULL,
        PaymentMethod NVARCHAR(50) NOT NULL CONSTRAINT DF_Payments_Method DEFAULT 'Razorpay',
        PaymentStatus NVARCHAR(30) NOT NULL CONSTRAINT DF_Payments_Status DEFAULT 'Success',
        Notes NVARCHAR(255) NULL,
        SaleID INT NULL,
        Signature NVARCHAR(255) NULL,
        PaymentDate DATETIME NOT NULL CONSTRAINT DF_Payments_PaymentDate DEFAULT GETDATE(),
        CONSTRAINT PK_Payments PRIMARY KEY CLUSTERED (PaymentID ASC),
        CONSTRAINT UQ_Payments_ReceiptNumber UNIQUE (ReceiptNumber),
        CONSTRAINT FK_Payments_Sales FOREIGN KEY (SaleID) REFERENCES dbo.Sales (SaleID) ON DELETE SET NULL
    );
END
GO

-- TABLE 10: SupportTickets
IF OBJECT_ID(N'dbo.SupportTickets', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SupportTickets (
        TicketID INT IDENTITY(1,1) NOT NULL,
        TicketNumber NVARCHAR(50) NOT NULL,
        Subject NVARCHAR(200) NOT NULL,
        Category NVARCHAR(50) NOT NULL CONSTRAINT DF_SupportTickets_Category DEFAULT 'General',
        Priority NVARCHAR(20) NOT NULL CONSTRAINT DF_SupportTickets_Priority DEFAULT 'Medium',
        Status NVARCHAR(30) NOT NULL CONSTRAINT DF_SupportTickets_Status DEFAULT 'Open',
        CreatedByUserID INT NOT NULL,
        CreatedDate DATETIME NOT NULL CONSTRAINT DF_SupportTickets_CreatedDate DEFAULT GETDATE(),
        UpdatedDate DATETIME NOT NULL CONSTRAINT DF_SupportTickets_UpdatedDate DEFAULT GETDATE(),
        LastRepliedBy NVARCHAR(50) NULL,
        CONSTRAINT PK_SupportTickets PRIMARY KEY CLUSTERED (TicketID ASC),
        CONSTRAINT UQ_SupportTickets_TicketNumber UNIQUE (TicketNumber),
        CONSTRAINT FK_SupportTickets_Users FOREIGN KEY (CreatedByUserID) REFERENCES dbo.Users (UserID)
    );
END
GO

-- TABLE 11: TicketMessages
IF OBJECT_ID(N'dbo.TicketMessages', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TicketMessages (
        MessageID INT IDENTITY(1,1) NOT NULL,
        TicketID INT NOT NULL,
        SenderUserID INT NOT NULL,
        SenderRole NVARCHAR(20) NOT NULL CONSTRAINT DF_TicketMessages_SenderRole DEFAULT 'Admin',
        Message NVARCHAR(MAX) NOT NULL,
        CreatedDate DATETIME NOT NULL CONSTRAINT DF_TicketMessages_CreatedDate DEFAULT GETDATE(),
        CONSTRAINT PK_TicketMessages PRIMARY KEY CLUSTERED (MessageID ASC),
        CONSTRAINT FK_TicketMessages_Tickets FOREIGN KEY (TicketID) REFERENCES dbo.SupportTickets (TicketID) ON DELETE CASCADE,
        CONSTRAINT FK_TicketMessages_Users FOREIGN KEY (SenderUserID) REFERENCES dbo.Users (UserID)
    );
END
GO

-- =========================================================================================
-- 3. INDEXES FOR HIGH QUERY PERFORMANCE
-- =========================================================================================
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Users_Username' AND object_id = OBJECT_ID('dbo.Users'))
    CREATE NONCLUSTERED INDEX IX_Users_Username ON dbo.Users (Username ASC);
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Users_Email' AND object_id = OBJECT_ID('dbo.Users'))
    CREATE NONCLUSTERED INDEX IX_Users_Email ON dbo.Users (Email ASC);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Suppliers_SupplierName' AND object_id = OBJECT_ID('dbo.Suppliers'))
    CREATE NONCLUSTERED INDEX IX_Suppliers_SupplierName ON dbo.Suppliers (SupplierName ASC);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Products_ProductName' AND object_id = OBJECT_ID('dbo.Products'))
    CREATE NONCLUSTERED INDEX IX_Products_ProductName ON dbo.Products (ProductName ASC);
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Products_Category' AND object_id = OBJECT_ID('dbo.Products'))
    CREATE NONCLUSTERED INDEX IX_Products_Category ON dbo.Products (Category ASC);
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Products_SupplierID' AND object_id = OBJECT_ID('dbo.Products'))
    CREATE NONCLUSTERED INDEX IX_Products_SupplierID ON dbo.Products (SupplierID ASC);
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Products_Quantity' AND object_id = OBJECT_ID('dbo.Products'))
    CREATE NONCLUSTERED INDEX IX_Products_Quantity ON dbo.Products (Quantity ASC, MinimumStock ASC);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Purchases_SupplierID' AND object_id = OBJECT_ID('dbo.Purchases'))
    CREATE NONCLUSTERED INDEX IX_Purchases_SupplierID ON dbo.Purchases (SupplierID ASC);
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Purchases_PurchaseDate' AND object_id = OBJECT_ID('dbo.Purchases'))
    CREATE NONCLUSTERED INDEX IX_Purchases_PurchaseDate ON dbo.Purchases (PurchaseDate DESC);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_PurchaseItems_PurchaseID' AND object_id = OBJECT_ID('dbo.PurchaseItems'))
    CREATE NONCLUSTERED INDEX IX_PurchaseItems_PurchaseID ON dbo.PurchaseItems (PurchaseID ASC);
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_PurchaseItems_ProductID' AND object_id = OBJECT_ID('dbo.PurchaseItems'))
    CREATE NONCLUSTERED INDEX IX_PurchaseItems_ProductID ON dbo.PurchaseItems (ProductID ASC);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Sales_SaleDate' AND object_id = OBJECT_ID('dbo.Sales'))
    CREATE NONCLUSTERED INDEX IX_Sales_SaleDate ON dbo.Sales (SaleDate DESC);
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_SaleItems_SaleID' AND object_id = OBJECT_ID('dbo.SaleItems'))
    CREATE NONCLUSTERED INDEX IX_SaleItems_SaleID ON dbo.SaleItems (SaleID ASC);
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_SaleItems_ProductID' AND object_id = OBJECT_ID('dbo.SaleItems'))
    CREATE NONCLUSTERED INDEX IX_SaleItems_ProductID ON dbo.SaleItems (ProductID ASC);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Notifications_UserID_IsRead' AND object_id = OBJECT_ID('dbo.Notifications'))
    CREATE NONCLUSTERED INDEX IX_Notifications_UserID_IsRead ON dbo.Notifications (UserID ASC, IsRead ASC, CreatedDate DESC);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Payments_PaymentDate' AND object_id = OBJECT_ID('dbo.Payments'))
    CREATE NONCLUSTERED INDEX IX_Payments_PaymentDate ON dbo.Payments (PaymentDate DESC);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_SupportTickets_Status' AND object_id = OBJECT_ID('dbo.SupportTickets'))
    CREATE NONCLUSTERED INDEX IX_SupportTickets_Status ON dbo.SupportTickets (Status ASC, CreatedDate DESC);
GO

-- =========================================================================================
-- 4. VIEWS
-- =========================================================================================

-- View 1: Complete Product Stock Status
CREATE OR ALTER VIEW dbo.vw_ProductStockStatus
AS
SELECT 
    p.ProductID,
    p.ProductName,
    p.Category,
    s.SupplierID,
    s.SupplierName,
    p.PurchasePrice,
    p.SellingPrice,
    p.Quantity,
    p.MinimumStock,
    CASE 
        WHEN p.Quantity = 0 THEN 'Out of Stock'
        WHEN p.Quantity <= p.MinimumStock THEN 'Low Stock'
        ELSE 'In Stock'
    END AS StockStatus,
    CAST((p.Quantity * p.PurchasePrice) AS DECIMAL(14,2)) AS TotalStockValue,
    p.CreatedDate
FROM dbo.Products p
INNER JOIN dbo.Suppliers s ON p.SupplierID = s.SupplierID;
GO

-- View 2: Purchase Summary View
CREATE OR ALTER VIEW dbo.vw_PurchaseSummary
AS
SELECT 
    p.PurchaseID,
    p.PurchaseDate,
    s.SupplierID,
    s.SupplierName,
    s.ContactNumber,
    p.TotalAmount,
    COUNT(pi.PurchaseItemID) AS TotalItems,
    SUM(pi.Quantity) AS TotalUnitsPurchased,
    p.Remarks
FROM dbo.Purchases p
INNER JOIN dbo.Suppliers s ON p.SupplierID = s.SupplierID
LEFT JOIN dbo.PurchaseItems pi ON p.PurchaseID = pi.PurchaseID
GROUP BY 
    p.PurchaseID, p.PurchaseDate, s.SupplierID, s.SupplierName, s.ContactNumber, p.TotalAmount, p.Remarks;
GO

-- View 3: Sales Summary View
CREATE OR ALTER VIEW dbo.vw_SaleSummary
AS
SELECT 
    s.SaleID,
    s.SaleDate,
    s.CustomerName,
    s.CustomerContact,
    s.TotalAmount,
    COUNT(si.SaleItemID) AS TotalItems,
    SUM(si.Quantity) AS TotalUnitsSold
FROM dbo.Sales s
LEFT JOIN dbo.SaleItems si ON s.SaleID = si.SaleID
GROUP BY 
    s.SaleID, s.SaleDate, s.CustomerName, s.CustomerContact, s.TotalAmount;
GO

-- =========================================================================================
-- 5. STORED PROCEDURES
-- =========================================================================================

-- SP 1: Authenticate User
CREATE OR ALTER PROCEDURE dbo.sp_AuthenticateUser
    @Username NVARCHAR(100),
    @PasswordHash NVARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        UserID,
        Username,
        FullName,
        Email,
        MobileNumber,
        ProfileImage,
        Role,
        TwoFactorEnabled,
        AuthProvider,
        CreatedDate
    FROM dbo.Users
    WHERE (Username = @Username OR Email = @Username)
      AND PasswordHash = @PasswordHash;
END;
GO

-- SP 2: Change Password
CREATE OR ALTER PROCEDURE dbo.sp_ChangePassword
    @UserID INT,
    @OldPasswordHash NVARCHAR(255),
    @NewPasswordHash NVARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.Users WHERE UserID = @UserID AND PasswordHash = @OldPasswordHash)
    BEGIN
        UPDATE dbo.Users
        SET PasswordHash = @NewPasswordHash
        WHERE UserID = @UserID;
        SELECT 1 AS [Success], 'Password updated successfully.' AS [Message];
    END
    ELSE
    BEGIN
        SELECT 0 AS [Success], 'Current password does not match.' AS [Message];
    END
END;
GO

-- SP 3: Dashboard Statistics
CREATE OR ALTER PROCEDURE dbo.sp_GetDashboardStatistics
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @TotalProducts INT = (SELECT COUNT(*) FROM dbo.Products);
    DECLARE @TotalSuppliers INT = (SELECT COUNT(*) FROM dbo.Suppliers);
    DECLARE @TotalPurchases DECIMAL(12,2) = (SELECT ISNULL(SUM(TotalAmount), 0.00) FROM dbo.Purchases);
    DECLARE @TotalSales DECIMAL(12,2) = (SELECT ISNULL(SUM(TotalAmount), 0.00) FROM dbo.Sales);
    DECLARE @TotalAvailableStock INT = (SELECT ISNULL(SUM(Quantity), 0) FROM dbo.Products);
    DECLARE @LowStockProductsCount INT = (SELECT COUNT(*) FROM dbo.Products WHERE Quantity <= MinimumStock AND Quantity > 0);
    DECLARE @OutOfStockProductsCount INT = (SELECT COUNT(*) FROM dbo.Products WHERE Quantity = 0);
    DECLARE @TotalStockValue DECIMAL(14,2) = (SELECT ISNULL(SUM(Quantity * PurchasePrice), 0.00) FROM dbo.Products);

    SELECT 
        @TotalProducts AS TotalProducts,
        @TotalSuppliers AS TotalSuppliers,
        @TotalPurchases AS TotalPurchases,
        @TotalSales AS TotalSales,
        @TotalAvailableStock AS TotalAvailableStock,
        (@LowStockProductsCount + @OutOfStockProductsCount) AS LowStockProductsCount,
        @OutOfStockProductsCount AS OutOfStockProductsCount,
        @TotalStockValue AS TotalStockValue,
        @TotalSales AS TotalRevenue;
END;
GO

-- SP 4: Get Low Stock Products
CREATE OR ALTER PROCEDURE dbo.sp_GetLowStockProducts
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        p.ProductID,
        p.ProductName,
        p.Category,
        s.SupplierName,
        s.ContactNumber,
        p.Quantity,
        p.MinimumStock,
        (p.MinimumStock - p.Quantity) AS Shortage,
        CASE 
            WHEN p.Quantity = 0 THEN 'OUT OF STOCK'
            ELSE 'LOW STOCK'
        END AS AlertLevel
    FROM dbo.Products p
    INNER JOIN dbo.Suppliers s ON p.SupplierID = s.SupplierID
    WHERE p.Quantity <= p.MinimumStock
    ORDER BY p.Quantity ASC, p.ProductName ASC;
END;
GO

-- SP 5: Monthly Sales
CREATE OR ALTER PROCEDURE dbo.sp_GetMonthlySales
    @Year INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @Year IS NULL SET @Year = YEAR(GETDATE());

    SELECT 
        MONTH(SaleDate) AS [MonthNumber],
        DATENAME(MONTH, SaleDate) AS [MonthName],
        COUNT(SaleID) AS [TotalOrders],
        ISNULL(SUM(TotalAmount), 0.00) AS [TotalRevenue]
    FROM dbo.Sales
    WHERE YEAR(SaleDate) = @Year
    GROUP BY MONTH(SaleDate), DATENAME(MONTH, SaleDate)
    ORDER BY [MonthNumber] ASC;
END;
GO

-- SP 6: Monthly Purchases
CREATE OR ALTER PROCEDURE dbo.sp_GetMonthlyPurchases
    @Year INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @Year IS NULL SET @Year = YEAR(GETDATE());

    SELECT 
        MONTH(PurchaseDate) AS [MonthNumber],
        DATENAME(MONTH, PurchaseDate) AS [MonthName],
        COUNT(PurchaseID) AS [TotalOrders],
        ISNULL(SUM(TotalAmount), 0.00) AS [TotalExpense]
    FROM dbo.Purchases
    WHERE YEAR(PurchaseDate) = @Year
    GROUP BY MONTH(PurchaseDate), DATENAME(MONTH, PurchaseDate)
    ORDER BY [MonthNumber] ASC;
END;
GO

-- SP 7: Category Distribution
CREATE OR ALTER PROCEDURE dbo.sp_GetCategoryDistribution
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        Category,
        COUNT(ProductID) AS ProductCount,
        ISNULL(SUM(Quantity), 0) AS TotalUnits,
        ISNULL(SUM(Quantity * PurchasePrice), 0.00) AS CategoryStockValue
    FROM dbo.Products
    GROUP BY Category
    ORDER BY TotalUnits DESC;
END;
GO

-- SP 8: Top Selling Products
CREATE OR ALTER PROCEDURE dbo.sp_GetTopSellingProducts
    @TopCount INT = 5
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (@TopCount)
        p.ProductID,
        p.ProductName,
        p.Category,
        ISNULL(SUM(si.Quantity), 0) AS TotalUnitsSold,
        ISNULL(SUM(si.Subtotal), 0.00) AS TotalRevenue
    FROM dbo.SaleItems si
    INNER JOIN dbo.Products p ON si.ProductID = p.ProductID
    GROUP BY p.ProductID, p.ProductName, p.Category
    ORDER BY TotalUnitsSold DESC;
END;
GO

-- =========================================================================================
-- 6. INSERT SAMPLE DATA
-- =========================================================================================

-- Main Admin User: admin / Admin@123
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = 'admin')
BEGIN
    INSERT INTO dbo.Users (Username, PasswordHash, Role, FullName, Email, MobileNumber, TwoFactorEnabled, AuthProvider, IsActive, Department)
    VALUES ('admin', 'E86F78A8A3CAF0B60D8E74E5942AA6D86DC150CD3C03338AEF25B7D2D7E3ACC7', 'Main Admin', 'System Administrator', 'admin@inventorypro.com', '9876543210', 0, 'Local', 1, 'Administration');
END
ELSE
BEGIN
    UPDATE dbo.Users 
    SET Role = 'Main Admin',
        FullName = ISNULL(FullName, 'System Administrator'),
        Email = ISNULL(Email, 'admin@inventorypro.com'),
        MobileNumber = ISNULL(MobileNumber, '9876543210'),
        Department = ISNULL(Department, 'Administration')
    WHERE Username = 'admin';
END
GO

-- Main Admin User: Aditya Kumar / aditya@inventorypro.com
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Email = 'aditya@inventorypro.com')
BEGIN
    INSERT INTO dbo.Users (Username, PasswordHash, Role, FullName, Email, MobileNumber, TwoFactorEnabled, AuthProvider, IsActive, Department)
    VALUES ('aditya', 'E86F78A8A3CAF0B60D8E74E5942AA6D86DC150CD3C03338AEF25B7D2D7E3ACC7', 'Main Admin', 'Aditya Kumar', 'aditya@inventorypro.com', '9876543210', 0, 'Local', 1, 'Management');
END
ELSE
BEGIN
    UPDATE dbo.Users
    SET Role = 'Main Admin',
        Department = ISNULL(Department, 'Management')
    WHERE Email = 'aditya@inventorypro.com';
END
GO

-- Employee User: Rohan Kohli / rohan@inventorypro.com
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Email = 'rohan@inventorypro.com')
BEGIN
    INSERT INTO dbo.Users (Username, PasswordHash, Role, FullName, Email, MobileNumber, TwoFactorEnabled, AuthProvider, IsActive, Department)
    VALUES ('rohan', 'E86F78A8A3CAF0B60D8E74E5942AA6D86DC150CD3C03338AEF25B7D2D7E3ACC7', 'Employee', 'Rohan Kohli', 'rohan@inventorypro.com', '9876543210', 0, 'Local', 1, 'Operations');
END
GO

-- Suppliers
IF NOT EXISTS (SELECT 1 FROM dbo.Suppliers)
BEGIN
    INSERT INTO dbo.Suppliers (SupplierName, ContactNumber, Email, Address)
    VALUES 
    ('Apex Tech Solutions', '9876543210', 'sales@apextech.com', 'Plot 42, Electronic City, Bengaluru, Karnataka'),
    ('Nexus Peripherals Ltd', '9811223344', 'contact@nexusperipherals.in', 'Sector 18, Cyber Hub, Gurugram, Haryana'),
    ('Global Micro Components', '9722334455', 'orders@globalmicro.com', 'Andheri East, MIDC, Mumbai, Maharashtra'),
    ('Omni Net Cables & Connectors', '9633445566', 'support@omnicables.in', 'Salt Lake Sector V, Kolkata, West Bengal'),
    ('Prime Office Supplies', '9544556677', 'info@primeoffice.com', 'Anna Salai, Guindy, Chennai, Tamil Nadu');
END
GO

-- Products
IF NOT EXISTS (SELECT 1 FROM dbo.Products)
BEGIN
    INSERT INTO dbo.Products (ProductName, Category, SupplierID, PurchasePrice, SellingPrice, Quantity, MinimumStock)
    VALUES
    ('Dell OptiPlex 7090 Desktop', 'Computers', 1, 42000.00, 48500.00, 10, 5),
    ('Logitech MX Master 3S Mouse', 'Accessories', 2, 6500.00, 8200.00, 25, 10),
    ('HP LaserJet Pro M404dn', 'Printers', 1, 22000.00, 26500.00, 2, 3),
    ('Kingston Fury 16GB DDR4 RAM', 'Components', 3, 3200.00, 4100.00, 5, 8),
    ('Samsung 27" Curved IPS Monitor', 'Monitors', 2, 14500.00, 17800.00, 8, 5),
    ('Cat6 Shielded Cable 305m Drum', 'Networking', 4, 5800.00, 7500.00, 1, 4),
    ('SanDisk 1TB Portable SSD', 'Storage', 3, 7200.00, 9100.00, 2, 6),
    ('APC 1100VA Line-Interactive UPS', 'Power Supply', 1, 6100.00, 7800.00, 4, 5),
    ('HDMI to VGA Active Adapter', 'Accessories', 2, 350.00, 650.00, 0, 5);
END
GO

-- Purchases & Purchase Items
IF NOT EXISTS (SELECT 1 FROM dbo.Purchases)
BEGIN
    INSERT INTO dbo.Purchases (SupplierID, PurchaseDate, TotalAmount, Remarks)
    VALUES (1, '2026-09-10 10:30:00', 823000.00, 'Initial hardware stock batch 1');
    INSERT INTO dbo.PurchaseItems (PurchaseID, ProductID, Quantity, PurchasePrice, Subtotal)
    VALUES
    (1, 1, 15, 42000.00, 630000.00),
    (1, 3, 6, 22000.00, 132000.00),
    (1, 8, 10, 6100.00, 61000.00);

    INSERT INTO dbo.Purchases (SupplierID, PurchaseDate, TotalAmount, Remarks)
    VALUES (2, '2026-10-05 11:15:00', 439250.00, 'Peripherals and display restock');
    INSERT INTO dbo.PurchaseItems (PurchaseID, ProductID, Quantity, PurchasePrice, Subtotal)
    VALUES
    (2, 2, 40, 6500.00, 260000.00),
    (2, 5, 12, 14500.00, 174000.00),
    (2, 9, 15, 350.00, 5250.00);

    INSERT INTO dbo.Purchases (SupplierID, PurchaseDate, TotalAmount, Remarks)
    VALUES (3, '2026-10-18 14:00:00', 240000.00, 'Memory and SSD procurement');
    INSERT INTO dbo.PurchaseItems (PurchaseID, ProductID, Quantity, PurchasePrice, Subtotal)
    VALUES
    (3, 4, 30, 3200.00, 96000.00),
    (3, 7, 20, 7200.00, 144000.00);

    INSERT INTO dbo.Purchases (SupplierID, PurchaseDate, TotalAmount, Remarks)
    VALUES (4, '2026-11-01 16:45:00', 46400.00, 'Networking cabling bulk purchase');
    INSERT INTO dbo.PurchaseItems (PurchaseID, ProductID, Quantity, PurchasePrice, Subtotal)
    VALUES
    (4, 6, 8, 5800.00, 46400.00);
END
GO

-- Sales & Sale Items
IF NOT EXISTS (SELECT 1 FROM dbo.Sales)
BEGIN
    INSERT INTO dbo.Sales (CustomerName, CustomerContact, SaleDate, TotalAmount)
    VALUES ('TechnoServe Infotech', '9899001122', '2026-10-12 11:30:00', 395700.00);
    INSERT INTO dbo.SaleItems (SaleID, ProductID, Quantity, SellingPrice, Subtotal)
    VALUES
    (1, 1, 5, 48500.00, 242500.00),
    (1, 2, 10, 8200.00, 82000.00),
    (1, 5, 4, 17800.00, 71200.00);

    INSERT INTO dbo.Sales (CustomerName, CustomerContact, SaleDate, TotalAmount)
    VALUES ('Sunrise Learning Academy', '9877112233', '2026-10-25 15:20:00', 255300.00);
    INSERT INTO dbo.SaleItems (SaleID, ProductID, Quantity, SellingPrice, Subtotal)
    VALUES
    (2, 3, 4, 26500.00, 106000.00),
    (2, 8, 6, 7800.00, 46800.00),
    (2, 4, 25, 4100.00, 102500.00);

    INSERT INTO dbo.Sales (CustomerName, CustomerContact, SaleDate, TotalAmount)
    VALUES ('QuickFix Systems', '9866223344', '2026-11-05 17:00:00', 267050.00);
    INSERT INTO dbo.SaleItems (SaleID, ProductID, Quantity, SellingPrice, Subtotal)
    VALUES
    (3, 2, 5, 8200.00, 41000.00),
    (3, 6, 7, 7500.00, 52500.00),
    (3, 7, 18, 9100.00, 163800.00),
    (3, 9, 15, 650.00, 9750.00);
END
GO

-- Sample Notifications
IF NOT EXISTS (SELECT 1 FROM dbo.Notifications)
BEGIN
    INSERT INTO dbo.Notifications (UserID, Title, Message, Type, IsRead, LinkUrl, CreatedDate)
    VALUES
    (1, 'Critical Out of Stock Alert', 'HDMI to VGA Active Adapter is completely out of stock (0 units remaining).', 'OutOfStock', 0, '~/Reports/LowStock.aspx', DATEADD(MINUTE, -30, GETDATE())),
    (1, 'Low Stock Warning', 'HP LaserJet Pro M404dn stock (2 units) has dropped below threshold (3 units).', 'LowStock', 0, '~/Reports/LowStock.aspx', DATEADD(HOUR, -2, GETDATE())),
    (1, 'Payment Received Successfully', 'Payment of ₹267,050.00 received from QuickFix Systems via Razorpay.', 'PaymentSuccess', 0, '~/Payments/Receipts.aspx', DATEADD(HOUR, -5, GETDATE())),
    (1, 'New Purchase Order Logged', 'PO #4 recorded for Omni Net Cables & Connectors (₹46,400.00).', 'Purchase', 1, '~/Purchases/PurchaseReport.aspx', DATEADD(DAY, -1, GETDATE())),
    (1, 'New Support Ticket Created', 'Ticket TKT-1001 "Urgent restock inquiry for Monitors" requires administrator review.', 'SupportTicket', 0, '~/Tickets/SupportTickets.aspx', DATEADD(DAY, -2, GETDATE()));
END
GO

-- Sample Payments & Receipts
IF NOT EXISTS (SELECT 1 FROM dbo.Payments)
BEGIN
    INSERT INTO dbo.Payments (ReceiptNumber, OrderId, TransactionId, CustomerName, CustomerEmail, CustomerContact, Amount, PaymentMethod, PaymentStatus, Notes, SaleID, PaymentDate)
    VALUES
    ('REC-202611-0001', 'order_demo_101', 'pay_demo_rzp_9901', 'TechnoServe Infotech', 'accounts@technoserve.com', '9899001122', 395700.00, 'Razorpay UPI', 'Success', 'Payment for Invoice #1 (Desktops, Mice, Monitors)', 1, '2026-10-12 11:35:00'),
    ('REC-202611-0002', 'order_demo_102', 'pay_demo_rzp_9902', 'Sunrise Learning Academy', 'finance@sunriseacademy.edu', '9877112233', 255300.00, 'Razorpay NetBanking', 'Success', 'Payment for Invoice #2 (Printers, UPS, RAM)', 2, '2026-10-25 15:25:00'),
    ('REC-202611-0003', 'order_demo_103', 'pay_demo_rzp_9903', 'QuickFix Systems', 'billing@quickfixsys.com', '9866223344', 267050.00, 'Razorpay Card', 'Success', 'Payment for Invoice #3 (Cables, SSD, Adapters)', 3, '2026-11-05 17:05:00');
END
GO

-- Sample Support Tickets & Messages
IF NOT EXISTS (SELECT 1 FROM dbo.SupportTickets)
BEGIN
    INSERT INTO dbo.SupportTickets (TicketNumber, Subject, Category, Priority, Status, CreatedByUserID, CreatedDate, UpdatedDate, LastRepliedBy)
    VALUES
    ('TKT-1001', 'Urgent Restock Request for Samsung 27" Monitors', 'Inventory Discrepancy', 'High', 'Open', 1, DATEADD(DAY, -2, GETDATE()), DATEADD(HOUR, -4, GETDATE()), 'admin'),
    ('TKT-1002', 'Discrepancy in QuickFix Systems Payment Settlement', 'Payment Issue', 'Medium', 'Resolved', 1, DATEADD(DAY, -5, GETDATE()), DATEADD(DAY, -1, GETDATE()), 'admin');

    INSERT INTO dbo.TicketMessages (TicketID, SenderUserID, SenderRole, Message, CreatedDate)
    VALUES
    (1, 1, 'Admin', 'We are receiving high demand for 27" monitors. Current stock is 8 units and will deplete within this week. Requesting PO to Nexus Peripherals.', DATEADD(DAY, -2, GETDATE())),
    (1, 1, 'Admin', 'Nexus Peripherals confirmed stock availability. Waiting for quote approval.', DATEADD(HOUR, -4, GETDATE())),
    (2, 1, 'Admin', 'Razorpay transaction pay_demo_rzp_9903 settlement was delayed by 2 hours. Verified with bank gateway.', DATEADD(DAY, -5, GETDATE())),
    (2, 1, 'Admin', 'Settlement received and credited to company account. Ticket marked as resolved.', DATEADD(DAY, -1, GETDATE()));
END
GO

PRINT '=====================================================================';
PRINT 'InventoryDB upgrade completed successfully!';
PRINT 'All existing tables and new modules are ready.';
PRINT '=====================================================================';
GO
