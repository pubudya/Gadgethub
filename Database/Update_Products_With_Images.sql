-- Update existing products with sample image URLs
-- This script adds realistic image URLs to the existing products

USE GadgetHubDB;
GO

-- Update iPhone 15 Pro
UPDATE Products 
SET ImageURL = '/images/products/iphone15pro.jpg'
WHERE ProductName = 'iPhone 15 Pro';

-- Update Samsung Galaxy S24
UPDATE Products 
SET ImageURL = '/images/products/samsung-galaxy-s24.jpg'
WHERE ProductName = 'Samsung Galaxy S24';

-- Update MacBook Pro M3
UPDATE Products 
SET ImageURL = '/images/products/macbook-pro-m3.jpg'
WHERE ProductName = 'MacBook Pro M3';

-- Update Dell XPS 13
UPDATE Products 
SET ImageURL = '/images/products/dell-xps-13.jpg'
WHERE ProductName = 'Dell XPS 13';

-- Update iPad Air
UPDATE Products 
SET ImageURL = '/images/products/ipad-air.jpg'
WHERE ProductName = 'iPad Air';

-- Update Samsung Galaxy Tab S9
UPDATE Products 
SET ImageURL = '/images/products/samsung-galaxy-tab-s9.jpg'
WHERE ProductName = 'Samsung Galaxy Tab S9';

-- Update AirPods Pro
UPDATE Products 
SET ImageURL = '/images/products/airpods-pro.jpg'
WHERE ProductName = 'AirPods Pro';

-- Update Sony WH-1000XM5
UPDATE Products 
SET ImageURL = '/images/products/sony-wh1000xm5.jpg'
WHERE ProductName = 'Sony WH-1000XM5';

-- Update Apple Watch Series 9
UPDATE Products 
SET ImageURL = '/images/products/apple-watch-series9.jpg'
WHERE ProductName = 'Apple Watch Series 9';

-- Update Samsung Galaxy Watch 6
UPDATE Products 
SET ImageURL = '/images/products/samsung-galaxy-watch6.jpg'
WHERE ProductName = 'Samsung Galaxy Watch 6';

-- Verify the updates
SELECT ProductID, ProductName, ImageURL FROM Products ORDER BY ProductID;
GO 