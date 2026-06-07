-- Fix Quotations table creation and stored procedure
USE GadgetHubDB;
GO

-- Drop and recreate Quotations table if needed
IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Quotations')
BEGIN
    -- Check if the table has the correct columns
    IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Quotations' AND COLUMN_NAME = 'CustomerID')
    OR NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Quotations' AND COLUMN_NAME = 'Status')
    OR NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Quotations' AND COLUMN_NAME = 'QuotationDate')
    BEGIN
        PRINT 'Quotations table missing required columns. Dropping and recreating...'
        DROP TABLE IF EXISTS QuotationItems;
        DROP TABLE IF EXISTS DistributorQuotations;
        DROP TABLE IF EXISTS Quotations;
    END
END

-- Create Quotations table with correct schema
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Quotations')
BEGIN
    CREATE TABLE Quotations (
        QuotationID INT IDENTITY(1,1) PRIMARY KEY,
        CustomerID INT NOT NULL,
        QuotationDate DATETIME DEFAULT GETDATE(),
        Status NVARCHAR(20) DEFAULT 'Pending', -- Pending, Completed, Cancelled
        TotalAmount DECIMAL(10,2),
        FOREIGN KEY (CustomerID) REFERENCES Customers(CustomerID)
    );
    PRINT 'Quotations table created successfully'
END

-- Create QuotationItems table if it doesn't exist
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
    PRINT 'QuotationItems table created successfully'
END

-- Create DistributorQuotations table if it doesn't exist
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'DistributorQuotations')
BEGIN
    CREATE TABLE DistributorQuotations (
        DistributorQuotationID INT IDENTITY(1,1) PRIMARY KEY,
        QuotationID INT NOT NULL,
        DistributorID INT NOT NULL,
        ProductID INT NOT NULL,
        Price DECIMAL(10,2) NOT NULL,
        Availability INT NOT NULL,
        DeliveryDate DATE NOT NULL,
        DeliveryTime INT NOT NULL,
        Status NVARCHAR(20) DEFAULT 'Pending',
        SubmittedDate DATETIME,
        FOREIGN KEY (QuotationID) REFERENCES Quotations(QuotationID),
        FOREIGN KEY (DistributorID) REFERENCES Distributors(DistributorID),
        FOREIGN KEY (ProductID) REFERENCES Products(ProductID)
    );
    PRINT 'DistributorQuotations table created successfully'
END

-- Drop and recreate the stored procedure
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'CreateQuotationFromCart')
    DROP PROCEDURE CreateQuotationFromCart
GO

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

-- Verify tables exist with correct columns
SELECT 'Quotations table columns:' as Info;
SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE 
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'Quotations' 
ORDER BY ORDINAL_POSITION;

SELECT 'QuotationItems table columns:' as Info;
SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE 
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'QuotationItems' 
ORDER BY ORDINAL_POSITION;

-- Verify stored procedure exists
SELECT 'Stored procedures:' as Info;
SELECT name FROM sys.procedures WHERE name = 'CreateQuotationFromCart';

PRINT 'Quotation table and procedure fix completed!';
