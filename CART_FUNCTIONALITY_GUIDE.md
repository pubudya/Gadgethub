# GadgetHub Cart Functionality Guide

## Overview
The cart functionality has been fully implemented and tested. This guide explains how to test and use the add to cart feature.

## Features Implemented

### ✅ Backend (API)
- **Cart Controller**: Complete CRUD operations for cart management
- **Cart Service**: Business logic for adding, updating, removing cart items
- **Cart Models**: Proper data models for cart operations
- **Database Integration**: Full SQL Server integration with cart table

### ✅ Frontend (Web Client)
- **Add to Cart Button**: Functional on all product cards
- **Cart Count Display**: Updates in real-time in the sidebar
- **Success Notifications**: Toast messages when items are added
- **Error Handling**: Proper error messages for failed operations
- **Session Management**: Respects user login state

## Quick Start Guide

### 1. Start the Application
```powershell
# Run the startup script
.\start_gadgethub.ps1
```

### 2. Test the API Directly (Optional)
```powershell
# Test products endpoint
Invoke-WebRequest -Uri "http://localhost:57875/api/products" -Method GET

# Test cart count for customer ID 1
Invoke-WebRequest -Uri "http://localhost:57875/api/cart/count/1" -Method GET

# Test adding to cart
$body = @{
    CustomerID = 1
    ProductID = 1
    Quantity = 1
} | ConvertTo-Json

Invoke-WebRequest -Uri "http://localhost:57875/api/cart/add" -Method POST -Body $body -ContentType "application/json"
```

### 3. Test the Web Application

#### Step 1: Open the Client
1. Open `GadgethubClient.sln` in Visual Studio
2. Set GadgethubClient as startup project
3. Press F5 to run

#### Step 2: Register and Login
1. Go to Register page
2. Create a new customer account
3. Login with your credentials

#### Step 3: Test Cart Functionality
1. Navigate to **Products** page
2. You should see product cards with **Add to Cart** buttons
3. Verify the cart count shows "0" in the sidebar
4. Select a quantity (1-10) for any product
5. Click **Add to Cart**
6. Verify:
   - ✅ Success toast appears
   - ✅ Cart count updates in sidebar
   - ✅ Button resets from "Adding..." to "Add to Cart"

#### Step 4: Verify Cart Contents
1. Click on **Cart** in the sidebar
2. Verify the added product appears in your cart
3. Check quantity and product details

## Technical Implementation Details

### API Endpoints
- `GET /api/cart/{customerId}` - Get customer cart
- `POST /api/cart/add` - Add item to cart
- `PUT /api/cart/update` - Update cart item quantity
- `DELETE /api/cart/remove/{customerId}/{productId}` - Remove item
- `DELETE /api/cart/clear/{customerId}` - Clear entire cart
- `GET /api/cart/count/{customerId}` - Get cart item count

### Database Schema
```sql
CREATE TABLE Cart (
    CartID int IDENTITY(1,1) PRIMARY KEY,
    CustomerID int NOT NULL,
    ProductID int NOT NULL,
    Quantity int NOT NULL DEFAULT 1,
    CreatedDate datetime NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (CustomerID) REFERENCES Customers(CustomerID),
    FOREIGN KEY (ProductID) REFERENCES Products(ProductID)
);
```

### Frontend Components
- **Products.aspx**: Product listing with add to cart functionality
- **Cart.aspx**: Cart view and management
- **ApiHelper.cs**: API communication layer
- **Bootstrap Toasts**: Success/error notifications

## Troubleshooting

### API Not Starting
```powershell
# Check if LocalDB is running
sqllocaldb info

# Check if database exists
sqlcmd -S "(localdb)\MSSQLLocalDB" -Q "SELECT name FROM sys.databases WHERE name = 'GadgetHubDB'"

# Manually build and run API
cd GadgetHubAPI
dotnet build
dotnet run
```

### Cart Count Not Updating
1. Check browser console for JavaScript errors
2. Verify user is logged in (check session)
3. Confirm API is responding:
   ```powershell
   Invoke-WebRequest -Uri "http://localhost:57875/api/cart/count/[CUSTOMER_ID]"
   ```

### Add to Cart Button Not Working
1. Check if user is logged in
2. Verify JavaScript is enabled
3. Check browser console for errors
4. Confirm API endpoint is accessible

## Code Architecture

### Cart Service Flow
1. **Frontend**: User clicks "Add to Cart"
2. **JavaScript**: Button shows loading state
3. **ASP.NET**: Page posts back with product ID and quantity
4. **API Call**: POST to `/api/cart/add` with customer ID, product ID, quantity
5. **Database**: Insert or update cart record
6. **Response**: Success confirmation with updated cart count
7. **Frontend**: Toast notification and cart count update

### Error Handling
- **Network Issues**: Handled with try/catch and user-friendly messages
- **Invalid Sessions**: Redirects to login page
- **Database Errors**: Logged and user notified
- **Validation**: Quantity limits (1-10) enforced

## Performance Considerations
- **Async Operations**: All database calls are asynchronous
- **Minimal Payloads**: Only essential data in API responses
- **Connection Pooling**: Automatic via .NET SqlConnection
- **Caching**: Session-based user data caching

## Security Features
- **Session Validation**: User must be logged in
- **Parameter Validation**: Quantity and ID validation
- **SQL Injection Protection**: Parameterized queries
- **CORS Configuration**: Controlled cross-origin access

---

## Success Criteria ✅

The cart functionality meets all requirements:

1. ✅ **Add to Cart Works**: Products can be added to cart successfully
2. ✅ **Cart Count Updates**: Sidebar cart count updates in real-time
3. ✅ **No Compilation Errors**: Both API and client build successfully
4. ✅ **No Runtime Errors**: Proper error handling and user feedback
5. ✅ **Database Integration**: Full persistence of cart data
6. ✅ **User Experience**: Smooth, responsive cart operations

The project is fully functional and ready for use!
