-- The Gadget Hub Database Schema
-- SQL Server Management Studio Database Creation Script

USE master;
GO

-- Create the database if it doesn't exist
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'GadgetHubDB')
BEGIN
    CREATE DATABASE GadgetHubDB;
END
GO

USE GadgetHubDB;
GO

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
GO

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
GO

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
GO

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
GO

-- Create Quotations table
CREATE TABLE Quotations (
    QuotationID INT IDENTITY(1,1) PRIMARY KEY,
    CustomerID INT NOT NULL,
    QuotationDate DATETIME DEFAULT GETDATE(),
    Status NVARCHAR(20) DEFAULT 'Pending', -- Pending, Completed, Cancelled
    TotalAmount DECIMAL(10,2),
    FOREIGN KEY (CustomerID) REFERENCES Customers(CustomerID)
);
GO

-- Create QuotationItems table (for individual products in quotation)
CREATE TABLE QuotationItems (
    QuotationItemID INT IDENTITY(1,1) PRIMARY KEY,
    QuotationID INT NOT NULL,
    ProductID INT NOT NULL,
    Quantity INT NOT NULL,
    FOREIGN KEY (QuotationID) REFERENCES Quotations(QuotationID),
    FOREIGN KEY (ProductID) REFERENCES Products(ProductID)
);
GO

-- Create DistributorQuotations table (distributor responses)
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
GO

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
GO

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
GO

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
GO

-- Insert sample data

-- Insert Distributors
INSERT INTO Distributors (DistributorName, Email, Password, Phone, Address, ContactPerson) VALUES
('TechWorld', 'techworld@gadgethub.com', 'password123', '+1234567890', '123 Tech Street, Tech City', 'John Tech'),
('ElectroCom', 'electrocom@gadgethub.com', 'password123', '+1234567891', '456 Electro Avenue, Electro City', 'Sarah Electro'),
('Gadget Central', 'gadgetcentral@gadgethub.com', 'password123', '+1234567892', '789 Gadget Road, Gadget City', 'Mike Gadget');
GO

-- Insert Products
INSERT INTO Products (ProductName, Description, Category, Brand, Model, BasePrice) VALUES
('iPhone 15 Pro', 'Latest iPhone with advanced features', 'Smartphones', 'Apple', 'iPhone 15 Pro', 999.99),
('Samsung Galaxy S24', 'Premium Android smartphone', 'Smartphones', 'Samsung', 'Galaxy S24', 899.99),
('MacBook Pro M3', 'Professional laptop with M3 chip', 'Laptops', 'Apple', 'MacBook Pro M3', 1999.99),
('Dell XPS 13', 'Ultra-thin premium laptop', 'Laptops', 'Dell', 'XPS 13', 1299.99),
('iPad Air', 'Versatile tablet for work and play', 'Tablets', 'Apple', 'iPad Air', 599.99),
('Samsung Galaxy Tab S9', 'Premium Android tablet', 'Tablets', 'Samsung', 'Galaxy Tab S9', 699.99),
('AirPods Pro', 'Wireless noise-cancelling earbuds', 'Audio', 'Apple', 'AirPods Pro', 249.99),
('Sony WH-1000XM5', 'Premium wireless headphones', 'Audio', 'Sony', 'WH-1000XM5', 349.99),
('Apple Watch Series 9', 'Advanced smartwatch', 'Wearables', 'Apple', 'Apple Watch Series 9', 399.99),
('Samsung Galaxy Watch 6', 'Premium Android smartwatch', 'Wearables', 'Samsung', 'Galaxy Watch 6', 349.99);
GO

-- Insert sample customer
INSERT INTO Customers (FirstName, LastName, Email, Password, Phone, Address) VALUES
('John', 'Doe', 'john.doe@email.com', 'password123', '+1234567890', '123 Customer Street, Customer City');
GO

-- Create indexes for better performance
CREATE INDEX IX_Cart_CustomerID ON Cart(CustomerID);
CREATE INDEX IX_Quotations_CustomerID ON Quotations(CustomerID);
CREATE INDEX IX_DistributorQuotations_QuotationID ON DistributorQuotations(QuotationID);
CREATE INDEX IX_DistributorQuotations_DistributorID ON DistributorQuotations(DistributorID);
CREATE INDEX IX_Orders_CustomerID ON Orders(CustomerID);
CREATE INDEX IX_Orders_DistributorID ON Orders(DistributorID);
CREATE INDEX IX_Notifications_CustomerID ON Notifications(CustomerID);
CREATE INDEX IX_Notifications_DistributorID ON Notifications(DistributorID);
GO

-- Create stored procedures for common operations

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

-- Stored procedure to create quotation from cart
CREATE PROCEDURE CreateQuotationFromCart
    @CustomerID INT,
    @QuotationID INT OUTPUT
AS
BEGIN
    BEGIN TRANSACTION;
    
    -- Create quotation
    INSERT INTO Quotations (CustomerID, Status)
    VALUES (@CustomerID, 'Pending');
    
    SET @QuotationID = SCOPE_IDENTITY();
    
    -- Move cart items to quotation items
    INSERT INTO QuotationItems (QuotationID, ProductID, Quantity)
    SELECT @QuotationID, ProductID, Quantity
    FROM Cart
    WHERE CustomerID = @CustomerID;
    
    -- Clear customer cart
    DELETE FROM Cart WHERE CustomerID = @CustomerID;
    
    COMMIT TRANSACTION;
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

PRINT 'GadgetHub Database created successfully!';
PRINT 'Sample data inserted:';
PRINT '- 3 Distributors (TechWorld, ElectroCom, Gadget Central)';
PRINT '- 10 Products (Smartphones, Laptops, Tablets, Audio, Wearables)';
PRINT '- 1 Sample Customer';
PRINT '- Stored procedures for common operations'; 