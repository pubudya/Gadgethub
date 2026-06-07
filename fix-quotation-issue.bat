@echo off
echo Fixing Quotation table structure...
echo.

REM Check if ProductId column exists and remove it
echo Checking for ProductId column in Quotations table...
sqlcmd -S localhost -d GadgetHubDB -Q "IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Quotations' AND COLUMN_NAME = 'ProductId') BEGIN ALTER TABLE Quotations DROP COLUMN ProductId; PRINT 'ProductId column removed.'; END ELSE PRINT 'ProductId column does not exist.';"

echo.
echo Ensuring correct table structure...

REM Add missing columns if they don't exist
sqlcmd -S localhost -d GadgetHubDB -Q "IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Quotations' AND COLUMN_NAME = 'CustomerID') BEGIN ALTER TABLE Quotations ADD CustomerID INT NOT NULL DEFAULT 1; PRINT 'CustomerID column added.'; END ELSE PRINT 'CustomerID column exists.';"

sqlcmd -S localhost -d GadgetHubDB -Q "IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Quotations' AND COLUMN_NAME = 'Status') BEGIN ALTER TABLE Quotations ADD Status NVARCHAR(20) NOT NULL DEFAULT 'Pending'; PRINT 'Status column added.'; END ELSE PRINT 'Status column exists.';"

sqlcmd -S localhost -d GadgetHubDB -Q "IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Quotations' AND COLUMN_NAME = 'QuotationDate') BEGIN ALTER TABLE Quotations ADD QuotationDate DATETIME NOT NULL DEFAULT GETDATE(); PRINT 'QuotationDate column added.'; END ELSE PRINT 'QuotationDate column exists.';"

sqlcmd -S localhost -d GadgetHubDB -Q "IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Quotations' AND COLUMN_NAME = 'TotalAmount') BEGIN ALTER TABLE Quotations ADD TotalAmount DECIMAL(10,2) NULL; PRINT 'TotalAmount column added.'; END ELSE PRINT 'TotalAmount column exists.';"

echo.
echo Ensuring QuotationItems table exists...
sqlcmd -S localhost -d GadgetHubDB -Q "IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'QuotationItems') BEGIN CREATE TABLE QuotationItems (QuotationItemID INT IDENTITY(1,1) PRIMARY KEY, QuotationID INT NOT NULL, ProductID INT NOT NULL, Quantity INT NOT NULL, FOREIGN KEY (QuotationID) REFERENCES Quotations(QuotationID), FOREIGN KEY (ProductID) REFERENCES Products(ProductID)); PRINT 'QuotationItems table created.'; END ELSE PRINT 'QuotationItems table exists.';"

echo.
echo Displaying final table structure...
sqlcmd -S localhost -d GadgetHubDB -Q "SELECT TABLE_NAME, COLUMN_NAME, DATA_TYPE, IS_NULLABLE FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Quotations' ORDER BY ORDINAL_POSITION;"

echo.
echo Fix completed!
pause
