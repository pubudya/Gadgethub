# Database Setup Guide

## Prerequisites

1. **SQL Server** - Make sure you have SQL Server installed and running
   - SQL Server Express (free)
   - SQL Server Developer Edition
   - SQL Server LocalDB (recommended for development)

2. **SQL Server Management Studio (SSMS)** - Optional but recommended for database management

## Setup Steps

### Option 1: Using LocalDB (Recommended for Development)

1. **Install LocalDB** (if not already installed):
   ```bash
   # Download from Microsoft website or use winget
   winget install Microsoft.SqlServer.LocalDB
   ```

2. **Create Database**:
   ```sql
   -- Open SQL Server Management Studio or sqlcmd
   -- Connect to: (localdb)\MSSQLLocalDB
   
   -- Create database
   CREATE DATABASE GadgetHubDB;
   GO
   
   USE GadgetHubDB;
   GO
   ```

3. **Run the Database Script**:
   - Open `Database/GadgetHub_Database.sql` in SSMS
   - Execute the script to create all tables

### Option 2: Using SQL Server Express/Developer

1. **Update Connection String** in `GadgetHubAPI/appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=localhost;Database=GadgetHubDB;Trusted_Connection=true;TrustServerCertificate=true;MultipleActiveResultSets=true"
     }
   }
   ```

2. **Create Database**:
   ```sql
   -- Connect to your SQL Server instance
   CREATE DATABASE GadgetHubDB;
   GO
   
   USE GadgetHubDB;
   GO
   ```

3. **Run the Database Script**:
   - Open `Database/GadgetHub_Database.sql` in SSMS
   - Execute the script to create all tables

## Troubleshooting

### Common Issues

1. **Connection Failed**:
   - Make sure SQL Server is running
   - Check if the server name is correct in connection string
   - Verify Windows Authentication is enabled

2. **Database Not Found**:
   - Create the database first
   - Run the database creation script

3. **Tables Not Found**:
   - Execute the `GadgetHub_Database.sql` script
   - Make sure you're connected to the correct database

### Testing Database Connection

1. **Using the API**:
   - Start the API: `dotnet run`
   - Test health endpoint: `http://localhost:57875/api/health`

2. **Using PowerShell**:
   ```powershell
   # Run the test script
   .\test-api.ps1
   ```

3. **Using Browser**:
   - Open: `http://localhost:57875/api/health`
   - Should return JSON with database status

## Sample Data

After setting up the database, you can add sample data:

```sql
-- Add sample customer
INSERT INTO Customers (FirstName, LastName, Email, Password, Phone, Address, CreatedDate, IsActive)
VALUES ('John', 'Doe', 'john@example.com', 'password123', '123-456-7890', '123 Main St', GETDATE(), 1);

-- Add sample distributor
INSERT INTO Distributors (DistributorName, Email, Password, Phone, Address, ContactPerson, CreatedDate, IsActive)
VALUES ('Tech Distributors', 'info@techdist.com', 'password123', '987-654-3210', '456 Business Ave', 'Jane Smith', GETDATE(), 1);
```

## Verification

To verify everything is working:

1. **Start the API**: `dotnet run`
2. **Test Health Endpoint**: Visit `http://localhost:57875/api/health`
3. **Test Login**: Use the test page at `http://localhost:57875/test.html`
4. **Check Console Output**: Look for database connection messages 