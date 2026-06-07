-- Verify and fix Quotations table structure
USE GadgetHubDB;
GO

PRINT 'Verifying Quotations table structure...';

-- Check if Quotations table exists
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Quotations')
BEGIN
    PRINT 'Quotations table does not exist. Creating it...';
    
    CREATE TABLE Quotations (
        QuotationID INT IDENTITY(1,1) PRIMARY KEY,
        CustomerID INT NOT NULL,
        QuotationDate DATETIME DEFAULT GETDATE(),
        Status NVARCHAR(20) DEFAULT 'Pending',
        TotalAmount DECIMAL(10,2),
        FOREIGN KEY (CustomerID) REFERENCES Customers(CustomerID)
    );
    
    PRINT 'Quotations table created successfully.';
END
ELSE
BEGIN
    PRINT 'Quotations table exists. Checking structure...';
    
    -- Check and add missing columns
    IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Quotations' AND COLUMN_NAME = 'CustomerID')
    BEGIN
        PRINT 'Adding CustomerID column...';
        ALTER TABLE Quotations ADD CustomerID INT NOT NULL DEFAULT 1;
    END
    
    IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Quotations' AND COLUMN_NAME = 'Status')
    BEGIN
        PRINT 'Adding Status column...';
        ALTER TABLE Quotations ADD Status NVARCHAR(20) NOT NULL DEFAULT 'Pending';
    END
    
    IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Quotations' AND COLUMN_NAME = 'QuotationDate')
    BEGIN
        PRINT 'Adding QuotationDate column...';
        ALTER TABLE Quotations ADD QuotationDate DATETIME NOT NULL DEFAULT GETDATE();
    END
    
    IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Quotations' AND COLUMN_NAME = 'TotalAmount')
    BEGIN
        PRINT 'Adding TotalAmount column...';
        ALTER TABLE Quotations ADD TotalAmount DECIMAL(10,2);
    END
    
    -- Handle DistributorId column if it exists
    IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Quotations' AND COLUMN_NAME = 'DistributorId')
    BEGIN
        PRINT 'DistributorId column exists. Making it nullable...';
        ALTER TABLE Quotations ALTER COLUMN DistributorId INT NULL;
    END
END

-- Check if QuotationItems table exists
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'QuotationItems')
BEGIN
    PRINT 'QuotationItems table does not exist. Creating it...';
    
    CREATE TABLE QuotationItems (
        QuotationItemID INT IDENTITY(1,1) PRIMARY KEY,
        QuotationID INT NOT NULL,
        ProductID INT NOT NULL,
        Quantity INT NOT NULL,
        FOREIGN KEY (QuotationID) REFERENCES Quotations(QuotationID),
        FOREIGN KEY (ProductID) REFERENCES Products(ProductID)
    );
    
    PRINT 'QuotationItems table created successfully.';
END
ELSE
BEGIN
    PRINT 'QuotationItems table exists.';
END

-- Check if Cart table exists and has correct structure
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Cart')
BEGIN
    PRINT 'Cart table does not exist. Creating it...';
    
    CREATE TABLE Cart (
        CartID INT IDENTITY(1,1) PRIMARY KEY,
        CustomerID INT NOT NULL,
        ProductID INT NOT NULL,
        Quantity INT NOT NULL DEFAULT 1,
        CreatedDate DATETIME DEFAULT GETDATE(),
        FOREIGN KEY (CustomerID) REFERENCES Customers(CustomerID),
        FOREIGN KEY (ProductID) REFERENCES Products(ProductID)
    );
    
    PRINT 'Cart table created successfully.';
END
ELSE
BEGIN
    PRINT 'Cart table exists. Checking structure...';
    
    -- Verify ProductID column is NOT NULL
    IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Cart' AND COLUMN_NAME = 'ProductID' AND IS_NULLABLE = 'YES')
    BEGIN
        PRINT 'WARNING: Cart.ProductID is nullable. This may cause issues.';
    END
END

-- Show final table structures
PRINT 'Final table structures:';
PRINT '======================';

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

-- Check for any data integrity issues
PRINT 'Checking for data integrity issues...';

-- Check for cart items with invalid ProductIDs
DECLARE @InvalidCartItems INT;
SELECT @InvalidCartItems = COUNT(*) FROM Cart c 
LEFT JOIN Products p ON c.ProductID = p.ProductID 
WHERE p.ProductID IS NULL;

IF @InvalidCartItems > 0
BEGIN
    PRINT 'WARNING: Found ' + CAST(@InvalidCartItems AS VARCHAR) + ' cart items with invalid ProductIDs';
    
    -- Show the problematic cart items
    SELECT 'Invalid cart item:' as Info, c.* FROM Cart c 
    LEFT JOIN Products p ON c.ProductID = p.ProductID 
    WHERE p.ProductID IS NULL;
END
ELSE
BEGIN
    PRINT 'No data integrity issues found in Cart table.';
END

PRINT 'Table verification completed!';
GO
