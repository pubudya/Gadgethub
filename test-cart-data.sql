-- Test cart data integrity
USE GadgetHubDB;
GO

PRINT 'Testing cart data integrity...';
PRINT '============================';

-- Check if Cart table exists
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Cart')
BEGIN
    PRINT 'ERROR: Cart table does not exist!';
    RETURN;
END

-- Check Cart table structure
PRINT 'Cart table structure:';
SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE, COLUMN_DEFAULT 
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'Cart' 
ORDER BY ORDINAL_POSITION;

-- Check for cart items with NULL ProductIDs
PRINT 'Checking for NULL ProductIDs in Cart:';
DECLARE @NullProductIDs INT;
SELECT @NullProductIDs = COUNT(*) FROM Cart WHERE ProductID IS NULL;

IF @NullProductIDs > 0
BEGIN
    PRINT 'WARNING: Found ' + CAST(@NullProductIDs AS VARCHAR) + ' cart items with NULL ProductID';
    SELECT 'NULL ProductID:' as Issue, * FROM Cart WHERE ProductID IS NULL;
END
ELSE
BEGIN
    PRINT '✓ No NULL ProductIDs found in Cart';
END

-- Check for cart items with invalid ProductIDs (not existing in Products table)
PRINT 'Checking for invalid ProductIDs in Cart:';
DECLARE @InvalidProductIDs INT;
SELECT @InvalidProductIDs = COUNT(*) FROM Cart c 
LEFT JOIN Products p ON c.ProductID = p.ProductID 
WHERE p.ProductID IS NULL;

IF @InvalidProductIDs > 0
BEGIN
    PRINT 'WARNING: Found ' + CAST(@InvalidProductIDs AS VARCHAR) + ' cart items with invalid ProductIDs';
    SELECT 'Invalid ProductID:' as Issue, c.* FROM Cart c 
    LEFT JOIN Products p ON c.ProductID = p.ProductID 
    WHERE p.ProductID IS NULL;
END
ELSE
BEGIN
    PRINT '✓ No invalid ProductIDs found in Cart';
END

-- Check for cart items with zero or negative ProductIDs
PRINT 'Checking for zero/negative ProductIDs in Cart:';
DECLARE @ZeroProductIDs INT;
SELECT @ZeroProductIDs = COUNT(*) FROM Cart WHERE ProductID <= 0;

IF @ZeroProductIDs > 0
BEGIN
    PRINT 'WARNING: Found ' + CAST(@ZeroProductIDs AS VARCHAR) + ' cart items with zero or negative ProductID';
    SELECT 'Zero/Negative ProductID:' as Issue, * FROM Cart WHERE ProductID <= 0;
END
ELSE
BEGIN
    PRINT '✓ No zero or negative ProductIDs found in Cart';
END

-- Show sample cart data
PRINT 'Sample cart data:';
SELECT TOP 10 
    c.CartID,
    c.CustomerID,
    c.ProductID,
    c.Quantity,
    p.ProductName,
    p.BasePrice
FROM Cart c
LEFT JOIN Products p ON c.ProductID = p.ProductID
ORDER BY c.CartID;

-- Check total cart items
PRINT 'Total cart items:';
SELECT COUNT(*) as TotalCartItems FROM Cart;

-- Check cart items by customer
PRINT 'Cart items by customer:';
SELECT 
    c.CustomerID,
    COUNT(*) as ItemCount,
    SUM(c.Quantity) as TotalQuantity
FROM Cart c
GROUP BY c.CustomerID
ORDER BY c.CustomerID;

PRINT 'Cart data integrity check completed!';
GO
