-- Fix the DistributorId column issue in Quotations table
USE GadgetHubDB;
GO

PRINT 'Checking and fixing DistributorId column in Quotations table...';

-- Check current table structure
PRINT 'Current Quotations table structure:';
SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE, COLUMN_DEFAULT 
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'Quotations' 
ORDER BY ORDINAL_POSITION;

-- Fix the DistributorId column if it exists and is NOT NULL
IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
           WHERE TABLE_NAME = 'Quotations' 
           AND COLUMN_NAME = 'DistributorId' 
           AND IS_NULLABLE = 'NO')
BEGIN
    PRINT 'DistributorId column found and is NOT NULL - making it nullable...';
    ALTER TABLE Quotations ALTER COLUMN DistributorId INT NULL;
    PRINT 'DistributorId column is now nullable';
END
ELSE IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
                WHERE TABLE_NAME = 'Quotations' 
                AND COLUMN_NAME = 'DistributorId')
BEGIN
    PRINT 'DistributorId column exists and is already nullable';
END
ELSE
BEGIN
    PRINT 'DistributorId column does not exist - this is expected';
END

-- Show final table structure
PRINT 'Final Quotations table structure:';
SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE, COLUMN_DEFAULT 
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'Quotations' 
ORDER BY ORDINAL_POSITION;

PRINT 'Database fix completed!';
GO
