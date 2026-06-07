-- Fix Quotations table DistributorId column issue
-- This script ensures that if DistributorId column exists in Quotations table, it's nullable
-- Since initial quotations are created before any distributor is assigned

USE GadgetHubDB;
GO

PRINT 'Checking and fixing Quotations table structure...';

-- Check if DistributorID column exists in Quotations table
IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Quotations' AND COLUMN_NAME = 'DistributorID')
BEGIN
    PRINT 'DistributorID column found in Quotations table';
    
    -- Check if it's currently NOT NULL
    IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Quotations' AND COLUMN_NAME = 'DistributorID' AND IS_NULLABLE = 'NO')
    BEGIN
        PRINT 'Making DistributorID column nullable...';
        
        -- First, update any existing NULL values to prevent constraint violation
        UPDATE Quotations SET DistributorID = NULL WHERE DistributorID IS NULL;
        
        -- Alter the column to allow NULL values
        ALTER TABLE Quotations ALTER COLUMN DistributorID INT NULL;
        
        PRINT 'DistributorID column is now nullable';
    END
    ELSE
    BEGIN
        PRINT 'DistributorID column is already nullable';
    END
END
ELSE
BEGIN
    PRINT 'DistributorID column does not exist in Quotations table - this is correct for the base schema';
END

-- Verify current table structure
PRINT 'Current Quotations table structure:';
SELECT 
    COLUMN_NAME, 
    DATA_TYPE, 
    IS_NULLABLE,
    COLUMN_DEFAULT
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'Quotations' 
ORDER BY ORDINAL_POSITION;

PRINT 'Quotations table fix completed successfully!';
GO
