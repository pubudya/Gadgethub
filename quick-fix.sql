USE GadgetHubDB;
GO

-- Remove ProductId column if it exists
IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Quotations' AND COLUMN_NAME = 'ProductId')
BEGIN
    ALTER TABLE Quotations DROP COLUMN ProductId;
    PRINT 'ProductId column removed successfully.';
END
ELSE
BEGIN
    PRINT 'ProductId column does not exist.';
END

-- Ensure QuotationItems table exists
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
    PRINT 'QuotationItems table created successfully.';
END
ELSE
BEGIN
    PRINT 'QuotationItems table already exists.';
END

PRINT 'Fix completed successfully!';
GO
