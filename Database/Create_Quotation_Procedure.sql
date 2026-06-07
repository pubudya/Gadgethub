-- Create or update the CreateQuotationFromCart stored procedure
-- This procedure creates a quotation from the customer's cart items

-- Drop the procedure if it exists
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'CreateQuotationFromCart')
    DROP PROCEDURE CreateQuotationFromCart
GO

-- Create the new procedure that returns the QuotationID in the result set
CREATE PROCEDURE CreateQuotationFromCart
    @CustomerID INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        DECLARE @QuotationID INT;
        DECLARE @HasDistributorId BIT = 0;
        
        -- Check if DistributorId column exists in Quotations table
        SELECT @HasDistributorId = 1
        FROM INFORMATION_SCHEMA.COLUMNS 
        WHERE TABLE_NAME = 'Quotations' AND COLUMN_NAME = 'DistributorId';
        
        -- Create quotation with proper column handling
        IF @HasDistributorId = 1
        BEGIN
            INSERT INTO Quotations (CustomerID, Status, QuotationDate, DistributorId)
            VALUES (@CustomerID, 'Pending', GETDATE(), NULL);
        END
        ELSE
        BEGIN
            INSERT INTO Quotations (CustomerID, Status, QuotationDate)
            VALUES (@CustomerID, 'Pending', GETDATE());
        END
        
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
