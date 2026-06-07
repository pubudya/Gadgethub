# PowerShell script to update the CreateQuotationFromCart stored procedure
param(
    [string]$ServerInstance = ".\SQLEXPRESS",
    [string]$DatabaseName = "GadgetHub"
)

Write-Host "Updating CreateQuotationFromCart stored procedure..." -ForegroundColor Yellow

# Check if sqlcmd is available
if (!(Get-Command sqlcmd -ErrorAction SilentlyContinue)) {
    Write-Host "Error: sqlcmd is not available. Please install SQL Server Command Line Utilities." -ForegroundColor Red
    exit 1
}

# Get the script directory
$ScriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path

# Execute the SQL script
try {
    Write-Host "Executing SQL script: Create_Quotation_Procedure.sql" -ForegroundColor Green
    sqlcmd -S $ServerInstance -d $DatabaseName -i "$ScriptDir\Create_Quotation_Procedure.sql"
    
    if ($LASTEXITCODE -eq 0) {
        Write-Host "✓ CreateQuotationFromCart stored procedure updated successfully!" -ForegroundColor Green
        
        # Test if the procedure exists
        Write-Host "Verifying procedure exists..." -ForegroundColor Yellow
        $result = sqlcmd -S $ServerInstance -d $DatabaseName -Q "SELECT name FROM sys.procedures WHERE name = 'CreateQuotationFromCart'" -h -1
        
        if ($result -match "CreateQuotationFromCart") {
            Write-Host "✓ Procedure verification successful!" -ForegroundColor Green
        } else {
            Write-Host "⚠ Warning: Procedure may not have been created properly." -ForegroundColor Yellow
        }
    } else {
        Write-Host "✗ Error occurred while updating the stored procedure." -ForegroundColor Red
        exit 1
    }
}
catch {
    Write-Host "✗ Error: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}

Write-Host "Operation completed!" -ForegroundColor Cyan
