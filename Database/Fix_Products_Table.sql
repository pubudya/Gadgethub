-- Fix Products table to add missing columns and sample data
USE GadgetHubDB;
GO

-- Add missing columns to Products table
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Products' AND COLUMN_NAME = 'Category')
BEGIN
    ALTER TABLE Products ADD Category NVARCHAR(50);
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Products' AND COLUMN_NAME = 'Brand')
BEGIN
    ALTER TABLE Products ADD Brand NVARCHAR(50);
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Products' AND COLUMN_NAME = 'Model')
BEGIN
    ALTER TABLE Products ADD Model NVARCHAR(50);
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Products' AND COLUMN_NAME = 'ImageURL')
BEGIN
    ALTER TABLE Products ADD ImageURL NVARCHAR(255);
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Products' AND COLUMN_NAME = 'IsActive')
BEGIN
    ALTER TABLE Products ADD IsActive BIT DEFAULT 1;
END

-- Fix ProductID column name if needed
IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Products' AND COLUMN_NAME = 'ProductId')
BEGIN
    EXEC sp_rename 'Products.ProductId', 'ProductID', 'COLUMN';
END

-- Clear existing products and add sample data
DELETE FROM Products;

-- Insert sample products with images and proper details
INSERT INTO Products (ProductName, Description, Category, Brand, Model, ImageURL, BasePrice, IsActive) VALUES
('iPhone 15 Pro', 'Latest Apple smartphone with Pro camera system and A17 Pro chip', 'Smartphones', 'Apple', 'iPhone 15 Pro', '/images/products/iphone15pro.jpg', 999.00, 1),
('Samsung Galaxy S24', 'Flagship Samsung smartphone with AI features and advanced camera', 'Smartphones', 'Samsung', 'Galaxy S24', '/images/products/samsung-galaxy-s24.jpg', 899.00, 1),
('MacBook Pro M3', 'Professional laptop with M3 chip and Liquid Retina XDR display', 'Laptops', 'Apple', 'MacBook Pro 14"', '/images/products/macbook-pro-m3.jpg', 1999.00, 1),
('Dell XPS 13', 'Premium ultrabook with Intel Core processor and InfinityEdge display', 'Laptops', 'Dell', 'XPS 13', '/images/products/dell-xps-13.jpg', 1299.00, 1),
('iPad Air', 'Powerful tablet with M1 chip and all-day battery life', 'Tablets', 'Apple', 'iPad Air 5th Gen', '/images/products/ipad-air.jpg', 599.00, 1),
('Samsung Galaxy Tab S9', 'Premium Android tablet with S Pen and AMOLED display', 'Tablets', 'Samsung', 'Galaxy Tab S9', '/images/products/samsung-galaxy-tab-s9.jpg', 799.00, 1),
('AirPods Pro', 'Wireless earbuds with Active Noise Cancellation', 'Audio', 'Apple', 'AirPods Pro 2nd Gen', '/images/products/airpods-pro.jpg', 249.00, 1),
('Sony WH-1000XM5', 'Premium wireless headphones with industry-leading noise cancellation', 'Audio', 'Sony', 'WH-1000XM5', '/images/products/sony-wh1000xm5.jpg', 399.00, 1),
('Apple Watch Series 9', 'Advanced smartwatch with health monitoring and GPS', 'Wearables', 'Apple', 'Watch Series 9', '/images/products/apple-watch-series9.jpg', 399.00, 1),
('Samsung Galaxy Watch 6', 'Smart watch with health tracking and long battery life', 'Wearables', 'Samsung', 'Galaxy Watch 6', '/images/products/samsung-galaxy-watch6.jpg', 329.00, 1);

-- Verify the products were inserted
SELECT ProductID, ProductName, Category, Brand, BasePrice, ImageURL FROM Products;

PRINT 'Products table updated successfully with sample data!';
GO







