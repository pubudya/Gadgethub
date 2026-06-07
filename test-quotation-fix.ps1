# Test Quotation Creation Fix
Write-Host "Testing Quotation Creation Fix..." -ForegroundColor Green

# Wait for API to be ready
Write-Host "Waiting for API to be ready..." -ForegroundColor Yellow
Start-Sleep 5

# Test quotation creation
try {
    Write-Host "Attempting to create quotation from cart..." -ForegroundColor Cyan
    
    $response = Invoke-RestMethod -Uri "http://localhost:57875/api/quotation/create-from-cart" -Method POST -Body "1" -ContentType "application/json" -TimeoutSec 30
    
    Write-Host "SUCCESS! Quotation created successfully!" -ForegroundColor Green
    Write-Host "Response: $($response | ConvertTo-Json -Depth 3)" -ForegroundColor White
    
    # Verify in database
    Write-Host "Verifying quotation in database..." -ForegroundColor Cyan
    $quotationId = $response.quotationID
    
    # Check if quotation was created
    $dbCheck = sqlcmd -S .\SQLEXPRESS -d GadgetHubDB -E -Q "SELECT QuotationID, CustomerID, Status, QuotationDate FROM Quotations WHERE QuotationID = $quotationId"
    Write-Host "Database verification: $dbCheck" -ForegroundColor White
    
} catch {
    Write-Host "ERROR: Failed to create quotation" -ForegroundColor Red
    Write-Host "Error: $($_.Exception.Message)" -ForegroundColor Red
    
    if ($_.Exception.Response) {
        $reader = [System.IO.StreamReader]::new($_.Exception.Response.GetResponseStream())
        $errorResponse = $reader.ReadToEnd()
        Write-Host "API Response: $errorResponse" -ForegroundColor Red
    }
}

Write-Host "Test completed." -ForegroundColor Green