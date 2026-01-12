-- Sales Tracker Database Schema (Improved)
-- SQL Server Tables

-- =============================================
-- AUTHENTICATION TABLES
-- =============================================

-- Users Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Users')
BEGIN
    CREATE TABLE Users (
        UserId INT PRIMARY KEY IDENTITY(1,1),
        Username NVARCHAR(100) NOT NULL,
        PasswordHash NVARCHAR(500) NOT NULL,
        Email NVARCHAR(200) NULL,
        FirstName NVARCHAR(100) NULL,
        LastName NVARCHAR(100) NULL,
        IsActive BIT NOT NULL DEFAULT 1,
        CreatedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        ModifiedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        LastLoginDate DATETIME2 NULL,
        CONSTRAINT UQ_Users_Username UNIQUE (Username)
    );

    CREATE INDEX IX_Users_Username ON Users (Username);
    CREATE INDEX IX_Users_Email ON Users (Email);
END

-- Refresh Tokens Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'RefreshTokens')
BEGIN
    CREATE TABLE RefreshTokens (
        RefreshTokenId INT PRIMARY KEY IDENTITY(1,1),
        UserId INT NOT NULL,
        Token NVARCHAR(500) NOT NULL,
        ExpiresAt DATETIME2 NOT NULL,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        RevokedAt DATETIME2 NULL,
        ReplacedByToken NVARCHAR(500) NULL,
        CONSTRAINT FK_RefreshTokens_User FOREIGN KEY (UserId) REFERENCES Users(UserId)
    );

    CREATE INDEX IX_RefreshTokens_UserId ON RefreshTokens (UserId);
    CREATE INDEX IX_RefreshTokens_Token ON RefreshTokens (Token);
END

-- =============================================
-- REFERENCE TABLES
-- =============================================

-- Status Reference Table (used in all tables)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Statuses')
BEGIN
    CREATE TABLE Statuses (
        StatusId INT PRIMARY KEY IDENTITY(1,1),
        StatusName NVARCHAR(50) NOT NULL,
        CONSTRAINT UQ_Statuses_StatusName UNIQUE (StatusName)
    );

    INSERT INTO Statuses (StatusName) VALUES ('Active'), ('Deleted');
END

-- Product Style Reference Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ProductStyles')
BEGIN
    CREATE TABLE ProductStyles (
        StyleId INT PRIMARY KEY IDENTITY(1,1),
        StyleName NVARCHAR(100) NOT NULL,
        StatusId INT NOT NULL DEFAULT 1,
        CreatedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        ModifiedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_ProductStyles_Status FOREIGN KEY (StatusId) REFERENCES Statuses(StatusId),
        CONSTRAINT UQ_ProductStyles_StyleName UNIQUE (StyleName)
    );
END

-- Manufacturers Reference Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Manufacturers')
BEGIN
    CREATE TABLE Manufacturers (
        ManufacturerId INT PRIMARY KEY IDENTITY(1,1),
        ManufacturerName NVARCHAR(200) NOT NULL,
        StatusId INT NOT NULL DEFAULT 1,
        CreatedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        ModifiedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_Manufacturers_Status FOREIGN KEY (StatusId) REFERENCES Statuses(StatusId),
        CONSTRAINT UQ_Manufacturers_ManufacturerName UNIQUE (ManufacturerName)
    );

    CREATE INDEX IX_Manufacturers_StatusId ON Manufacturers (StatusId);
END

-- =============================================
-- MAIN ENTITY TABLES
-- =============================================

-- Products Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Products')
BEGIN
    CREATE TABLE Products (
        ProductId INT PRIMARY KEY IDENTITY(1,1),
        Name NVARCHAR(200) NOT NULL,
        ManufacturerId INT NOT NULL,
        StyleId INT NULL,
        PurchasePrice DECIMAL(18, 2) NOT NULL,
        SalePrice DECIMAL(18, 2) NOT NULL,
        QtyOnHand INT NOT NULL DEFAULT 0,
        CommissionPercentage DECIMAL(5, 2) NOT NULL DEFAULT 0,
        StatusId INT NOT NULL DEFAULT 1,
        CreatedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        ModifiedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_Products_Manufacturer FOREIGN KEY (ManufacturerId) REFERENCES Manufacturers(ManufacturerId),
        CONSTRAINT FK_Products_Style FOREIGN KEY (StyleId) REFERENCES ProductStyles(StyleId),
        CONSTRAINT FK_Products_Status FOREIGN KEY (StatusId) REFERENCES Statuses(StatusId),
        CONSTRAINT UQ_Products_Name_Manufacturer UNIQUE (Name, ManufacturerId)
    );

    CREATE INDEX IX_Products_Name_ManufacturerId ON Products (Name, ManufacturerId);
    CREATE INDEX IX_Products_ManufacturerId ON Products (ManufacturerId);
    CREATE INDEX IX_Products_StyleId ON Products (StyleId);
    CREATE INDEX IX_Products_StatusId ON Products (StatusId);
END

-- Salespersons Table (plural)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Salespersons')
BEGIN
    CREATE TABLE Salespersons (
        SalespersonId INT PRIMARY KEY IDENTITY(1,1),
        FirstName NVARCHAR(100) NOT NULL,
        LastName NVARCHAR(100) NOT NULL,
        StartDate DATE NOT NULL,
        TerminationDate DATE NULL,
        ManagerId INT NULL,
        StatusId INT NOT NULL DEFAULT 1,
        CreatedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        ModifiedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_Salespersons_Manager FOREIGN KEY (ManagerId) REFERENCES Salespersons(SalespersonId),
        CONSTRAINT FK_Salespersons_Status FOREIGN KEY (StatusId) REFERENCES Statuses(StatusId)
    );

    CREATE INDEX IX_Salespersons_FirstName_LastName ON Salespersons (FirstName, LastName);
    CREATE INDEX IX_Salespersons_ManagerId ON Salespersons (ManagerId);
    CREATE INDEX IX_Salespersons_StatusId ON Salespersons (StatusId);
    
    -- Filtered unique index: only active salespersons must have unique FirstName + LastName
    CREATE UNIQUE INDEX UQ_Salespersons_Active_FirstName_LastName 
        ON Salespersons (FirstName, LastName) 
        WHERE StatusId = 1;
END

-- Migration: Update existing constraint if table already exists
IF EXISTS (SELECT 1 FROM sys.objects WHERE name = 'UQ_Salespersons_FirstName_LastName_StartDate' AND type = 'UQ')
BEGIN
    ALTER TABLE Salespersons DROP CONSTRAINT UQ_Salespersons_FirstName_LastName_StartDate;
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UQ_Salespersons_Active_FirstName_LastName' AND object_id = OBJECT_ID('Salespersons'))
BEGIN
    CREATE UNIQUE INDEX UQ_Salespersons_Active_FirstName_LastName 
        ON Salespersons (FirstName, LastName) 
        WHERE StatusId = 1;
END

-- Add SalespersonId to Users table (after Salespersons table exists)
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Users') AND name = 'SalespersonId')
BEGIN
    ALTER TABLE Users ADD SalespersonId INT NULL;
    ALTER TABLE Users ADD CONSTRAINT FK_Users_Salesperson FOREIGN KEY (SalespersonId) REFERENCES Salespersons(SalespersonId);
    CREATE INDEX IX_Users_SalespersonId ON Users (SalespersonId);
END

-- Customers Table (plural)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Customers')
BEGIN
    CREATE TABLE Customers (
        CustomerId INT PRIMARY KEY IDENTITY(1,1),
        FirstName NVARCHAR(100) NOT NULL,
        LastName NVARCHAR(100) NOT NULL,
        StartDate DATE NOT NULL,
        StatusId INT NOT NULL DEFAULT 1,
        CreatedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        ModifiedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_Customers_Status FOREIGN KEY (StatusId) REFERENCES Statuses(StatusId)
    );

    CREATE INDEX IX_Customers_FirstName_LastName ON Customers (FirstName, LastName);
    CREATE INDEX IX_Customers_StatusId ON Customers (StatusId);
END

-- =============================================
-- ADDRESS TABLES (Multiple per entity with Primary flag)
-- =============================================

-- Salesperson Addresses
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'SalespersonAddresses')
BEGIN
    CREATE TABLE SalespersonAddresses (
        AddressId INT PRIMARY KEY IDENTITY(1,1),
        SalespersonId INT NOT NULL,
        StreetAddress1 NVARCHAR(200) NOT NULL,
        StreetAddress2 NVARCHAR(200) NULL,
        City NVARCHAR(100) NOT NULL,
        State NVARCHAR(100) NOT NULL,
        Zip NVARCHAR(20) NOT NULL,
        Country NVARCHAR(100) NOT NULL DEFAULT 'USA',
        IsPrimary BIT NOT NULL DEFAULT 0,
        StatusId INT NOT NULL DEFAULT 1,
        CreatedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        ModifiedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_SalespersonAddresses_Salesperson FOREIGN KEY (SalespersonId) REFERENCES Salespersons(SalespersonId),
        CONSTRAINT FK_SalespersonAddresses_Status FOREIGN KEY (StatusId) REFERENCES Statuses(StatusId)
    );

    CREATE INDEX IX_SalespersonAddresses_SalespersonId ON SalespersonAddresses (SalespersonId);
    
    CREATE UNIQUE INDEX IX_SalespersonAddresses_Primary 
        ON SalespersonAddresses (SalespersonId) 
        WHERE IsPrimary = 1 AND StatusId = 1;
END

-- Customer Addresses
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'CustomerAddresses')
BEGIN
    CREATE TABLE CustomerAddresses (
        AddressId INT PRIMARY KEY IDENTITY(1,1),
        CustomerId INT NOT NULL,
        StreetAddress1 NVARCHAR(200) NOT NULL,
        StreetAddress2 NVARCHAR(200) NULL,
        City NVARCHAR(100) NOT NULL,
        State NVARCHAR(100) NOT NULL,
        Zip NVARCHAR(20) NOT NULL,
        Country NVARCHAR(100) NOT NULL DEFAULT 'USA',
        IsPrimary BIT NOT NULL DEFAULT 0,
        StatusId INT NOT NULL DEFAULT 1,
        CreatedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        ModifiedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_CustomerAddresses_Customer FOREIGN KEY (CustomerId) REFERENCES Customers(CustomerId),
        CONSTRAINT FK_CustomerAddresses_Status FOREIGN KEY (StatusId) REFERENCES Statuses(StatusId)
    );

    CREATE INDEX IX_CustomerAddresses_CustomerId ON CustomerAddresses (CustomerId);
    
    CREATE UNIQUE INDEX IX_CustomerAddresses_Primary 
        ON CustomerAddresses (CustomerId) 
        WHERE IsPrimary = 1 AND StatusId = 1;
END

-- =============================================
-- PHONE TABLES (Multiple per entity with Primary flag)
-- =============================================

-- Salesperson Phones
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'SalespersonPhones')
BEGIN
    CREATE TABLE SalespersonPhones (
        PhoneId INT PRIMARY KEY IDENTITY(1,1),
        SalespersonId INT NOT NULL,
        PhoneNumber NVARCHAR(50) NOT NULL,
        Extension NVARCHAR(20) NULL,
        IsPrimary BIT NOT NULL DEFAULT 0,
        StatusId INT NOT NULL DEFAULT 1,
        CreatedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        ModifiedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_SalespersonPhones_Salesperson FOREIGN KEY (SalespersonId) REFERENCES Salespersons(SalespersonId),
        CONSTRAINT FK_SalespersonPhones_Status FOREIGN KEY (StatusId) REFERENCES Statuses(StatusId)
    );

    CREATE INDEX IX_SalespersonPhones_SalespersonId ON SalespersonPhones (SalespersonId);
    
    CREATE UNIQUE INDEX IX_SalespersonPhones_Primary 
        ON SalespersonPhones (SalespersonId) 
        WHERE IsPrimary = 1 AND StatusId = 1;
END

-- Customer Phones
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'CustomerPhones')
BEGIN
    CREATE TABLE CustomerPhones (
        PhoneId INT PRIMARY KEY IDENTITY(1,1),
        CustomerId INT NOT NULL,
        PhoneNumber NVARCHAR(50) NOT NULL,
        Extension NVARCHAR(20) NULL,
        IsPrimary BIT NOT NULL DEFAULT 0,
        StatusId INT NOT NULL DEFAULT 1,
        CreatedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        ModifiedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_CustomerPhones_Customer FOREIGN KEY (CustomerId) REFERENCES Customers(CustomerId),
        CONSTRAINT FK_CustomerPhones_Status FOREIGN KEY (StatusId) REFERENCES Statuses(StatusId)
    );

    CREATE INDEX IX_CustomerPhones_CustomerId ON CustomerPhones (CustomerId);
    
    CREATE UNIQUE INDEX IX_CustomerPhones_Primary 
        ON CustomerPhones (CustomerId) 
        WHERE IsPrimary = 1 AND StatusId = 1;
END

-- =============================================
-- TRANSACTION TABLES
-- =============================================

-- Sales Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Sales')
BEGIN
    CREATE TABLE Sales (
        SalesId INT PRIMARY KEY IDENTITY(1,1),
        ProductId INT NOT NULL,
        SalespersonId INT NOT NULL,
        CustomerId INT NOT NULL,
        SalesDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        Quantity INT NOT NULL DEFAULT 1,
        UnitPrice DECIMAL(18, 2) NOT NULL,
        TotalPrice DECIMAL(18, 2) NOT NULL,
        CommissionAmount DECIMAL(18, 2) NOT NULL,
        StatusId INT NOT NULL DEFAULT 1,
        CreatedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        ModifiedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_Sales_Product FOREIGN KEY (ProductId) REFERENCES Products(ProductId),
        CONSTRAINT FK_Sales_Salesperson FOREIGN KEY (SalespersonId) REFERENCES Salespersons(SalespersonId),
        CONSTRAINT FK_Sales_Customer FOREIGN KEY (CustomerId) REFERENCES Customers(CustomerId),
        CONSTRAINT FK_Sales_Status FOREIGN KEY (StatusId) REFERENCES Statuses(StatusId)
    );

    CREATE INDEX IX_Sales_ProductId ON Sales (ProductId);
    CREATE INDEX IX_Sales_SalespersonId ON Sales (SalespersonId);
    CREATE INDEX IX_Sales_CustomerId ON Sales (CustomerId);
    CREATE INDEX IX_Sales_SalesDate ON Sales (SalesDate);
    CREATE INDEX IX_Sales_StatusId ON Sales (StatusId);
END

-- Discounts Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Discounts')
BEGIN
    CREATE TABLE Discounts (
        DiscountId INT PRIMARY KEY IDENTITY(1,1),
        ProductId INT NOT NULL,
        BeginDate DATE NOT NULL,
        EndDate DATE NOT NULL,
        DiscountPercentage DECIMAL(5, 2) NOT NULL,
        StatusId INT NOT NULL DEFAULT 1,
        CreatedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        ModifiedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_Discounts_Product FOREIGN KEY (ProductId) REFERENCES Products(ProductId),
        CONSTRAINT FK_Discounts_Status FOREIGN KEY (StatusId) REFERENCES Statuses(StatusId),
        CONSTRAINT CK_Discounts_DateRange CHECK (EndDate >= BeginDate),
        CONSTRAINT CK_Discounts_Percentage CHECK (DiscountPercentage >= 0 AND DiscountPercentage <= 100)
    );

    CREATE INDEX IX_Discounts_ProductId ON Discounts (ProductId);
    CREATE INDEX IX_Discounts_DateRange ON Discounts (BeginDate, EndDate);
    CREATE INDEX IX_Discounts_StatusId ON Discounts (StatusId);
END
