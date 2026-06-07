-- =====================================================
-- GADGETHUB COMPLETE DATABASE SCRIPT
-- =====================================================
-- This script creates the complete GadgetHub database with all fixes applied
-- Run this script to set up the entire database from scratch
-- =====================================================

USE master;
GO

-- Create the database if it doesn't exist
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'GadgetHubDB')
BEGIN
    CREATE DATABASE GadgetHubDB;
    PRINT 'Database GadgetHubDB created successfully.';
END
ELSE
BEGIN
    PRINT 'Database GadgetHubDB already exists.';
END
GO

USE GadgetHubDB;
GO

-- =====================================================
-- DROP EXISTING TABLES (if they exist)
-- =====================================================
PRINT 'Dropping existing tables...';

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[OrderItems]') AND type in (N'U'))
    DROP TABLE [dbo].[OrderItems];
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Orders]') AND type in (N'U'))
    DROP TABLE [dbo].[Orders];
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DistributorQuotations]') AND type in (N'U'))
    DROP TABLE [dbo].[DistributorQuotations];
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[QuotationItems]') AND type in (N'U'))
    DROP TABLE [dbo].[QuotationItems];
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Quotations]') AND type in (N'U'))
    DROP TABLE [dbo].[Quotations];
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Cart]') AND type in (N'U'))
    DROP TABLE [dbo].[Cart];
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Products]') AND type in (N'U'))
    DROP TABLE [dbo].[Products];
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Distributors]') AND type in (N'U'))
    DROP TABLE [dbo].[Distributors];
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Customers]') AND type in (N'U'))
    DROP TABLE [dbo].[Customers];
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Notifications]') AND type in (N'U'))
    DROP TABLE [dbo].[Notifications];

PRINT 'Existing tables dropped successfully.';

-- =====================================================
-- CREATE TABLES
-- =====================================================
PRINT 'Creating tables...';

-- Create Customers table
CREATE TABLE Customers (
    CustomerID INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    Email NVARCHAR(100) UNIQUE NOT NULL,
    Password NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(20),
    Address NVARCHAR(255),
    CreatedDate DATETIME DEFAULT GETDATE(),
    IsActive BIT DEFAULT 1
);
PRINT 'Customers table created.';

-- Create Distributors table
CREATE TABLE Distributors (
    DistributorID INT IDENTITY(1,1) PRIMARY KEY,
    DistributorName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) UNIQUE NOT NULL,
    Password NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(20),
    Address NVARCHAR(255),
    ContactPerson NVARCHAR(100),
    CreatedDate DATETIME DEFAULT GETDATE(),
    IsActive BIT DEFAULT 1
);
PRINT 'Distributors table created.';
select* from Distributors
-- Create Products table
CREATE TABLE Products (
    ProductID INT IDENTITY(1,1) PRIMARY KEY,
    ProductName NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500),
    Category NVARCHAR(50),
    Brand NVARCHAR(50),
    Model NVARCHAR(50),
    ImageURL NVARCHAR(255),
    BasePrice DECIMAL(10,2),
    CreatedDate DATETIME DEFAULT GETDATE(),
    IsActive BIT DEFAULT 1
);
PRINT 'Products table created.';

-- Create Cart table
CREATE TABLE Cart (
    CartID INT IDENTITY(1,1) PRIMARY KEY,
    CustomerID INT NOT NULL,
    ProductID INT NOT NULL,
    Quantity INT NOT NULL DEFAULT 1,
    CreatedDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (CustomerID) REFERENCES Customers(CustomerID),
    FOREIGN KEY (ProductID) REFERENCES Products(ProductID)
);
PRINT 'Cart table created.';

-- Create Quotations table
CREATE TABLE Quotations (
    QuotationID INT IDENTITY(1,1) PRIMARY KEY,
    CustomerID INT NOT NULL,
    QuotationDate DATETIME DEFAULT GETDATE(),
    Status NVARCHAR(20) DEFAULT 'Pending', -- Pending, Completed, Cancelled
    TotalAmount DECIMAL(10,2),
    FOREIGN KEY (CustomerID) REFERENCES Customers(CustomerID)
);
PRINT 'Quotations table created.';

-- Create QuotationItems table
CREATE TABLE QuotationItems (
    QuotationItemID INT IDENTITY(1,1) PRIMARY KEY,
    QuotationID INT NOT NULL,
    ProductID INT NOT NULL,
    Quantity INT NOT NULL,
    FOREIGN KEY (QuotationID) REFERENCES Quotations(QuotationID),
    FOREIGN KEY (ProductID) REFERENCES Products(ProductID)
);
PRINT 'QuotationItems table created.';

-- Create DistributorQuotations table
CREATE TABLE DistributorQuotations (
    DistributorQuotationID INT IDENTITY(1,1) PRIMARY KEY,
    QuotationID INT NOT NULL,
    DistributorID INT NOT NULL,
    ProductID INT NOT NULL,
    Price DECIMAL(10,2) NOT NULL,
    Availability INT NOT NULL, -- Number of units available
    DeliveryDate DATE NOT NULL,
    DeliveryTime INT NOT NULL, -- Delivery time in days
    Status NVARCHAR(20) DEFAULT 'Pending', -- Pending, Submitted, Selected
    SubmittedDate DATETIME,
    FOREIGN KEY (QuotationID) REFERENCES Quotations(QuotationID),
    FOREIGN KEY (DistributorID) REFERENCES Distributors(DistributorID),
    FOREIGN KEY (ProductID) REFERENCES Products(ProductID)
);
PRINT 'DistributorQuotations table created.';

-- Create Orders table
CREATE TABLE Orders (
    OrderID INT IDENTITY(1,1) PRIMARY KEY,
    QuotationID INT NOT NULL,
    CustomerID INT NOT NULL,
    DistributorID INT NOT NULL,
    OrderDate DATETIME DEFAULT GETDATE(),
    Status NVARCHAR(20) DEFAULT 'Pending', -- Pending, Confirmed, Cancelled, Delivered
    TotalAmount DECIMAL(10,2),
    EstimatedDeliveryDate DATE,
    ActualDeliveryDate DATE,
    OrderNumber NVARCHAR(50) UNIQUE,
    FOREIGN KEY (QuotationID) REFERENCES Quotations(QuotationID),
    FOREIGN KEY (CustomerID) REFERENCES Customers(CustomerID),
    FOREIGN KEY (DistributorID) REFERENCES Distributors(DistributorID)
);
PRINT 'Orders table created.';

-- Create OrderItems table
CREATE TABLE OrderItems (
    OrderItemID INT IDENTITY(1,1) PRIMARY KEY,
    OrderID INT NOT NULL,
    ProductID INT NOT NULL,
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(10,2) NOT NULL,
    TotalPrice DECIMAL(10,2) NOT NULL,
    FOREIGN KEY (OrderID) REFERENCES Orders(OrderID),
    FOREIGN KEY (ProductID) REFERENCES Products(ProductID)
);
PRINT 'OrderItems table created.';

-- Create Notifications table
CREATE TABLE Notifications (
    NotificationID INT IDENTITY(1,1) PRIMARY KEY,
    CustomerID INT,
    DistributorID INT,
    Title NVARCHAR(100) NOT NULL,
    Message NVARCHAR(500) NOT NULL,
    Type NVARCHAR(20) NOT NULL, -- Order, Quotation, System
    IsRead BIT DEFAULT 0,
    CreatedDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (CustomerID) REFERENCES Customers(CustomerID),
    FOREIGN KEY (DistributorID) REFERENCES Distributors(DistributorID)
);
PRINT 'Notifications table created.';
GO

-- =====================================================
-- CREATE INDEXES
-- =====================================================
PRINT 'Creating indexes...';

CREATE INDEX IX_Cart_CustomerID ON Cart(CustomerID);
CREATE INDEX IX_Quotations_CustomerID ON Quotations(CustomerID);
CREATE INDEX IX_DistributorQuotations_QuotationID ON DistributorQuotations(QuotationID);
CREATE INDEX IX_DistributorQuotations_DistributorID ON DistributorQuotations(DistributorID);
CREATE INDEX IX_Orders_CustomerID ON Orders(CustomerID);
CREATE INDEX IX_Orders_DistributorID ON Orders(DistributorID);
CREATE INDEX IX_Notifications_CustomerID ON Notifications(CustomerID);
CREATE INDEX IX_Notifications_DistributorID ON Notifications(DistributorID);

PRINT 'Indexes created successfully.';
GO

-- =====================================================
-- INSERT SAMPLE DATA
-- =====================================================
PRINT 'Inserting sample data...';

-- Insert Distributors
INSERT INTO Distributors (DistributorName, Email, Password, Phone, Address, ContactPerson) VALUES
('TechWorld', 'techworld@gadgethub.com', 'password123', '+1234567890', '123 Tech Street, Tech City', 'John Tech'),
('ElectroCom', 'electrocom@gadgethub.com', 'password123', '+1234567891', '456 Electro Avenue, Electro City', 'Sarah Electro'),
('Gadget Central', 'gadgetcentral@gadgethub.com', 'password123', '+1234567892', '789 Gadget Road, Gadget City', 'Mike Gadget');

-- Insert Products
INSERT INTO Products (ProductName, Description, Category, Brand, Model, ImageURL, BasePrice, IsActive) VALUES
('iPhone 15 Pro', 'Latest Apple smartphone with Pro camera system and A17 Pro chip', 'Smartphones', 'Apple', 'iPhone 15 Pro', '/images/products/iphone15pro.jpg', 999.00, 1),
('Samsung Galaxy S24', 'Flagship Samsung smartphone with AI features and advanced camera', 'Smartphones', 'Samsung', 'Galaxy S24', '/images/products/samsung-galaxy-s24.jpg', 899.00, 1),
('MacBook Pro M3', 'Professional laptop with M3 chip and Liquid Retina XDR display', 'Laptops', 'Apple', 'MacBook Pro 14"', '/images/products/macbook-pro-m3.jpg', 1999.00, 1),
('Dell XPS 13', 'Premium ultrabook with Intel Core processor and InfinityEdge display', 'Laptops', 'Dell', 'XPS 13', '/images/products/dell-xps-13.jpg', 1299.00, 1),
('iPad Air', 'Powerful tablet with M1 chip and all-day battery life', 'Tablets', 'Apple', 'iPad Air 5th Gen', '/images/products/ipad-air.jpg', 599.00, 1),
('Samsung Galaxy Tab S9', 'Premium Android tablet with S Pen and AMOLED display', 'Tablets', 'Samsung', 'Galaxy Tab S9', '/images/products/samsung-galaxy-tab-s9.jpg', 799.00, 1),
('AirPods Pro', 'Wireless earbuds with Active Noise Cancellation', 'Audio', 'Apple', 'AirPods Pro 2nd Gen', '/images/products/airpods-pro.jpg', 249.00, 1),
('Sony WH-1000XM5', 'Premium wireless headphones with industry-leading noise cancellation', 'Audio', 'Sony', 'WH-1000XM5', '/images/products/sony-wh1000xm5.jpg', 399.00, 1),
('Apple Watch Series 9', 'Advanced smartwatch with health monitoring and GPS', 'Wearables', 'Apple', 'Watch Series 9', '/images/products/apple-watch-series9.jpg', 399.00, 1),
('Samsung Galaxy Watch 6', 'Smart watch with health tracking and long battery life', 'Wearables', 'Samsung', 'Galaxy Watch 6', '/images/products/samsung-galaxy-watch6.jpg', 329.00, 1);

-- Insert sample customer
INSERT INTO Customers (FirstName, LastName, Email, Password, Phone, Address) VALUES
('John', 'Doe', 'john.doe@email.com', 'password123', '+1234567890', '123 Customer Street, Customer City');

PRINT 'Sample data inserted successfully.';
GO

-- =====================================================
-- CREATE STORED PROCEDURES
-- =====================================================
PRINT 'Creating stored procedures...';

-- Drop existing stored procedures if they exist
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GetCustomerCart]') AND type in (N'P', N'PC'))
    DROP PROCEDURE [dbo].[GetCustomerCart];
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CreateQuotationFromCart]') AND type in (N'P', N'PC'))
    DROP PROCEDURE [dbo].[CreateQuotationFromCart];
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GetBestDistributorForQuotation]') AND type in (N'P', N'PC'))
    DROP PROCEDURE [dbo].[GetBestDistributorForQuotation];

GO

-- Stored procedure to get customer cart
CREATE PROCEDURE GetCustomerCart
    @CustomerID INT
AS
BEGIN
    SELECT c.CartID, c.ProductID, c.Quantity, c.CreatedDate,
           p.ProductName, p.Description, p.BasePrice, p.ImageURL
    FROM Cart c
    INNER JOIN Products p ON c.ProductID = p.ProductID
    WHERE c.CustomerID = @CustomerID
    ORDER BY c.CreatedDate DESC;
END
GO

-- Stored procedure to create quotation from cart (FIXED VERSION)
CREATE PROCEDURE CreateQuotationFromCart
    @CustomerID INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        DECLARE @QuotationID INT;
        
        -- Create quotation
        INSERT INTO Quotations (CustomerID, Status, QuotationDate)
        VALUES (@CustomerID, 'Pending', GETDATE());
        
        SET @QuotationID = SCOPE_IDENTITY();
        
        -- Validate cart items before moving them
        IF NOT EXISTS (SELECT 1 FROM Cart WHERE CustomerID = @CustomerID)
        BEGIN
            THROW 50001, 'Customer has no items in cart', 1;
        END
        
        -- Check for invalid ProductIDs
        IF EXISTS (SELECT 1 FROM Cart c 
                   LEFT JOIN Products p ON c.ProductID = p.ProductID 
                   WHERE c.CustomerID = @CustomerID AND p.ProductID IS NULL)
        BEGIN
            THROW 50002, 'Cart contains items with invalid ProductIDs', 1;
        END
        
        -- Move cart items to quotation items
        INSERT INTO QuotationItems (QuotationID, ProductID, Quantity)
        SELECT @QuotationID, ProductID, Quantity
        FROM Cart
        WHERE CustomerID = @CustomerID;
        
        -- Clear customer cart
        DELETE FROM Cart WHERE CustomerID = @CustomerID;
        
        COMMIT TRANSACTION;
        
        -- Return the QuotationID in the result set
        SELECT @QuotationID AS QuotationID;
        
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        
        -- Re-throw the error
        THROW;
    END CATCH
END
GO

-- Stored procedure to get best distributor for quotation
CREATE PROCEDURE GetBestDistributorForQuotation
    @QuotationID INT
AS
BEGIN
    WITH DistributorScores AS (
        SELECT 
            dq.DistributorID,
            d.DistributorName,
            dq.ProductID,
            dq.Price,
            dq.Availability,
            dq.DeliveryTime,
            -- Scoring algorithm: Lower price, higher availability, faster delivery = better score
            (100 - (dq.Price / 1000 * 30)) + 
            (dq.Availability * 2) + 
            (100 - dq.DeliveryTime * 5) AS Score
        FROM DistributorQuotations dq
        INNER JOIN Distributors d ON dq.DistributorID = d.DistributorID
        WHERE dq.QuotationID = @QuotationID AND dq.Status = 'Submitted'
    )
    SELECT TOP 1 
        DistributorID,
        DistributorName,
        ProductID,
        Price,
        Availability,
        DeliveryTime,
        Score
    FROM DistributorScores
    ORDER BY Score DESC;
END
GO

PRINT 'Stored procedures created successfully.';
GO

-- =====================================================
-- VERIFICATION AND FINAL CHECKS
-- =====================================================
PRINT 'Performing final verification...';
GO

-- Show all tables
PRINT 'Database tables created:';
SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE' ORDER BY TABLE_NAME;

-- Show table structures
PRINT 'Table structures:';
PRINT '================';

PRINT 'Quotations table:';
SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE, COLUMN_DEFAULT 
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'Quotations' 
ORDER BY ORDINAL_POSITION;

PRINT 'QuotationItems table:';
SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE, COLUMN_DEFAULT 
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'QuotationItems' 
ORDER BY ORDINAL_POSITION;

PRINT 'Cart table:';
SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE, COLUMN_DEFAULT 
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'Cart' 
ORDER BY ORDINAL_POSITION;

-- Count records in each table
PRINT 'Record counts:';
PRINT '==============';
SELECT 'Customers' as TableName, COUNT(*) as RecordCount FROM Customers
UNION ALL
SELECT 'Distributors', COUNT(*) FROM Distributors
UNION ALL
SELECT 'Products', COUNT(*) FROM Products
UNION ALL
SELECT 'Cart', COUNT(*) FROM Cart
UNION ALL
SELECT 'Quotations', COUNT(*) FROM Quotations
UNION ALL
SELECT 'QuotationItems', COUNT(*) FROM QuotationItems
UNION ALL
SELECT 'DistributorQuotations', COUNT(*) FROM DistributorQuotations
UNION ALL
SELECT 'Orders', COUNT(*) FROM Orders
UNION ALL
SELECT 'OrderItems', COUNT(*) FROM OrderItems
UNION ALL
SELECT 'Notifications', COUNT(*) FROM Notifications;

-- =====================================================
-- COMPLETION MESSAGE
-- =====================================================
PRINT '';
PRINT '=====================================================';
PRINT 'GADGETHUB DATABASE CREATED SUCCESSFULLY!';
PRINT '=====================================================';
PRINT 'Database: GadgetHubDB';
PRINT 'Tables created: 10';
PRINT 'Stored procedures: 3';
PRINT 'Sample data: 3 Distributors, 10 Products, 1 Customer';
PRINT 'All quotation issues have been resolved!';
PRINT '=====================================================';
PRINT '';
PRINT 'The database is now ready for use with:';
PRINT '- Proper table structures';
PRINT '- Fixed quotation creation procedures';
PRINT '- Sample data for testing';
PRINT '- All necessary indexes for performance';
PRINT '';
PRINT 'You can now run the application without the ProductId NULL error.';
GO




-- Query to see all distributors in the database
SELECT * FROM Distributors;

-- Or if you want just the key information:
SELECT 
    DistributorID,
    DistributorName,
    Email,
    Phone,
    Address,
    ContactPerson,
    CreatedDate,
    IsActive
FROM Distributors
ORDER BY DistributorID;

SELECT * FROM Customers;



-- Remove the problematic ProductId column
IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Quotations' AND COLUMN_NAME = 'ProductId')
BEGIN
    ALTER TABLE Quotations DROP COLUMN ProductId;
    PRINT 'ProductId column removed successfully.';
END

-- Ensure QuotationItems table exists for storing products
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'QuotationItems')
BEGIN
    CREATE TABLE QuotationItems (
        QuotationItemID INT IDENTITY(1,1) PRIMARY KEY,
        QuotationID INT NOT NULL,
        ProductID INT NOT NULL,
        Quantity INT NOT NULL,
        FOREIGN KEY (QuotationID) REFERENCES Quotations(QuotationID),
        FOREIGN KEY (ProductID) REFERENCES Products(ProductID)
    );
END