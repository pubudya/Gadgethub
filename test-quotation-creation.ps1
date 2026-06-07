# Test script for quotation creation functionality
param(
    [string]$ApiUrl = "http://localhost:5000",
    [int]$CustomerID = 1
)

Write-Host "Testing Quotation Creation..." -ForegroundColor Yellow

# Wait for API to be ready
Write-Host "Waiting for API to start..." -ForegroundColor Green
Start-Sleep 5

# Test API health
try {
    $healthResponse = Invoke-WebRequest -Uri "$ApiUrl/api/health" -Method GET -ErrorAction SilentlyContinue
    if ($healthResponse.StatusCode -eq 200) {
        Write-Host "✓ API is running and healthy" -ForegroundColor Green
    } else {
        Write-Host "⚠ API health check returned status: $($healthResponse.StatusCode)" -ForegroundColor Yellow
    }
} catch {
    Write-Host "✗ API is not responding. Error: $($_.Exception.Message)" -ForegroundColor Red
    Write-Host "Make sure the API is running on $ApiUrl" -ForegroundColor Yellow
    exit 1
}

# Test quotation creation
try {
    Write-Host "Testing quotation creation for Customer ID: $CustomerID" -ForegroundColor Green
    
    $body = $CustomerID | ConvertTo-Json
    $headers = @{
        'Content-Type' = 'application/json'
    }
    
    $response = Invoke-WebRequest -Uri "$ApiUrl/api/quotation/create-from-cart" -Method POST -Body $body -Headers $headers
    
    if ($response.StatusCode -eq 200) {
        $result = $response.Content | ConvertFrom-Json
        Write-Host "✓ Quotation creation test successful!" -ForegroundColor Green
        Write-Host "Response: $($response.Content)" -ForegroundColor Cyan
    } else {
        Write-Host "⚠ Quotation creation returned status: $($response.StatusCode)" -ForegroundColor Yellow
        Write-Host "Response: $($response.Content)" -ForegroundColor Yellow
    }
} catch {
    $errorResponse = $_.Exception.Response
    if ($errorResponse) {
        $reader = New-Object System.IO.StreamReader($errorResponse.GetResponseStream())
        $errorContent = $reader.ReadToEnd()
        Write-Host "✗ Quotation creation failed with status: $($errorResponse.StatusCode)" -ForegroundColor Red
        Write-Host "Error details: $errorContent" -ForegroundColor Red
    } else {
        Write-Host "✗ Quotation creation failed: $($_.Exception.Message)" -ForegroundColor Red
    }
}

Write-Host "Test completed!" -ForegroundColor Cyan

