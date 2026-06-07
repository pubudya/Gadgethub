# Fix Quotation Table Structure Issue
# This script fixes the ProductId column issue in the Quotations table

Write-Host "Fixing Quotation table structure..." -ForegroundColor Green

# SQL commands to fix the issue
$sqlCommands = @"

USE GadgetHubDB;
GO

-- Check if ProductId column exists (this shouldn't exist in the correct schema)
IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Quotations' AND COLUMN_NAME = 'ProductId')
BEGIN
    PRINT 'WARNING: Found ProductId column in Quotations table. This column should not exist.';
    PRINT 'Removing ProductId column from Quotations table...';
    
    ALTER TABLE Quotations DROP COLUMN ProductId;
    PRINT 'ProductId column removed successfully.';
END
ELSE
BEGIN
    PRINT 'ProductId column does not exist in Quotations table (correct).';
END

-- Ensure the table has the correct structure
PRINT 'Ensuring Quotations table has correct structure...';

-- Add CustomerID column if it doesn't exist
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Quotations' AND COLUMN_NAME = 'CustomerID')
BEGIN
    PRINT 'Adding CustomerID column to Quotations table...';
    ALTER TABLE Quotations ADD CustomerID INT NOT NULL DEFAULT 1;
END

-- Add Status column if it doesn't exist
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Quotations' AND COLUMN_NAME = 'Status')
BEGIN
    PRINT 'Adding Status column to Quotations table...';
    ALTER TABLE Quotations ADD Status NVARCHAR(20) NOT NULL DEFAULT 'Pending';
END

-- Add QuotationDate column if it doesn't exist
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Quotations' AND COLUMN_NAME = 'QuotationDate')
BEGIN
    PRINT 'Adding QuotationDate column to Quotations table...';
    ALTER TABLE Quotations ADD QuotationDate DATETIME NOT NULL DEFAULT GETDATE();
END

-- Add TotalAmount column if it doesn't exist
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Quotations' AND COLUMN_NAME = 'TotalAmount')
BEGIN
    PRINT 'Adding TotalAmount column to Quotations table...';
    ALTER TABLE Quotations ADD TotalAmount DECIMAL(10,2) NULL;
END

-- Ensure QuotationItems table exists with correct structure
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'QuotationItems')
BEGIN
    PRINT 'Creating QuotationItems table...';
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
    
    -- Ensure ProductID column exists and is NOT NULL
    IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'QuotationItems' AND COLUMN_NAME = 'ProductID' AND IS_NULLABLE = 'YES')
    BEGIN
        PRINT 'WARNING: ProductID column in QuotationItems is nullable. Making it NOT NULL...';
        ALTER TABLE QuotationItems ALTER COLUMN ProductID INT NOT NULL;
        PRINT 'ProductID column made NOT NULL successfully.';
    END
END

-- Display final table structure
PRINT 'Final Quotations table structure:';
SELECT 
    TABLE_NAME,
    COLUMN_NAME,
    DATA_TYPE,
    IS_NULLABLE,
    COLUMN_DEFAULT
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'Quotations'
ORDER BY ORDINAL_POSITION;

PRINT 'Final QuotationItems table structure:';
SELECT 
    TABLE_NAME,
    COLUMN_NAME,
    DATA_TYPE,
    IS_NULLABLE,
    COLUMN_DEFAULT
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'QuotationItems'
ORDER BY ORDINAL_POSITION;

PRINT 'Table structure fix completed successfully!';
GO

"@

# Write SQL commands to a temporary file
$tempFile = "temp_fix_script.sql"
$sqlCommands | Out-File -FilePath $tempFile -Encoding UTF8

try {
    # Run the SQL script
    Write-Host "Running SQL fix script..." -ForegroundColor Yellow
    $result = sqlcmd -S localhost -d GadgetHubDB -i $tempFile
    
    # Display results
    Write-Host "SQL script execution completed." -ForegroundColor Green
    Write-Host "Results:" -ForegroundColor Cyan
    $result | ForEach-Object { Write-Host $_ }
    
} catch {
    Write-Host "Error executing SQL script: $($_.Exception.Message)" -ForegroundColor Red
} finally {
    # Clean up temporary file
    if (Test-Path $tempFile) {
        Remove-Item $tempFile
        Write-Host "Temporary file cleaned up." -ForegroundColor Gray
    }
}

Write-Host "Fix completed!" -ForegroundColor Green
