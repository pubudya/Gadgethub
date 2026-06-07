# Test script for GadgetHub API
# Make sure the API is running before executing this script

$baseUrl = "http://localhost:57875/api"

Write-Host "Testing GadgetHub API..." -ForegroundColor Green
Write-Host "Base URL: $baseUrl" -ForegroundColor Yellow
Write-Host ""

# Test 1: Health Check
Write-Host "1. Testing Health Check..." -ForegroundColor Cyan
try {
    $response = Invoke-RestMethod -Uri "$baseUrl/health" -Method Get
    Write-Host "   ✓ Health check passed: $($response.message)" -ForegroundColor Green
} catch {
    Write-Host "   ✗ Health check failed: $($_.Exception.Message)" -ForegroundColor Red
}
Write-Host ""

# Test 2: Get Products
Write-Host "2. Testing Get Products..." -ForegroundColor Cyan
try {
    $response = Invoke-RestMethod -Uri "$baseUrl/product" -Method Get
    Write-Host "   ✓ Products retrieved: $($response.Count) products found" -ForegroundColor Green
} catch {
    Write-Host "   ✗ Get products failed: $($_.Exception.Message)" -ForegroundColor Red
}
Write-Host ""

# Test 3: Customer Login (using sample data)
Write-Host "3. Testing Customer Login..." -ForegroundColor Cyan
$loginData = @{
    Email = "john.doe@email.com"
    Password = "password123"
} | ConvertTo-Json

try {
    $response = Invoke-RestMethod -Uri "$baseUrl/auth/customer/login" -Method Post -Body $loginData -ContentType "application/json"
    if ($response.success) {
        Write-Host "   ✓ Customer login successful: $($response.customer.FirstName) $($response.customer.LastName)" -ForegroundColor Green
        $customerId = $response.customer.CustomerID
    } else {
        Write-Host "   ✗ Customer login failed: $($response.message)" -ForegroundColor Red
    }
} catch {
    Write-Host "   ✗ Customer login failed: $($_.Exception.Message)" -ForegroundColor Red
}
Write-Host ""

# Test 4: Get Customer Cart (if login was successful)
if ($customerId) {
    Write-Host "4. Testing Get Customer Cart..." -ForegroundColor Cyan
    try {
        $response = Invoke-RestMethod -Uri "$baseUrl/cart/$customerId" -Method Get
        Write-Host "   ✓ Cart retrieved: $($response.Count) items in cart" -ForegroundColor Green
    } catch {
        Write-Host "   ✗ Get cart failed: $($_.Exception.Message)" -ForegroundColor Red
    }
    Write-Host ""
}

# Test 5: Distributor Login
Write-Host "5. Testing Distributor Login..." -ForegroundColor Cyan
$distributorLoginData = @{
    Email = "techworld@gadgethub.com"
    Password = "password123"
} | ConvertTo-Json

try {
    $response = Invoke-RestMethod -Uri "$baseUrl/auth/distributor/login" -Method Post -Body $distributorLoginData -ContentType "application/json"
    if ($response.success) {
        Write-Host "   ✓ Distributor login successful: $($response.distributor.DistributorName)" -ForegroundColor Green
        $distributorId = $response.distributor.DistributorID
    } else {
        Write-Host "   ✗ Distributor login failed: $($response.message)" -ForegroundColor Red
    }
} catch {
    Write-Host "   ✗ Distributor login failed: $($_.Exception.Message)" -ForegroundColor Red
}
Write-Host ""

# Test 6: Get Distributor Quotations (if login was successful)
if ($distributorId) {
    Write-Host "6. Testing Get Distributor Quotations..." -ForegroundColor Cyan
    try {
        $response = Invoke-RestMethod -Uri "$baseUrl/distributor/$distributorId/quotations" -Method Get
        Write-Host "   ✓ Distributor quotations retrieved: $($response.quotations.Count) quotations found" -ForegroundColor Green
    } catch {
        Write-Host "   ✗ Get distributor quotations failed: $($_.Exception.Message)" -ForegroundColor Red
    }
    Write-Host ""
}

Write-Host "API Testing Complete!" -ForegroundColor Green
Write-Host ""
Write-Host "Next steps:" -ForegroundColor Yellow
Write-Host "1. Start the client application (GadgethubClient)" -ForegroundColor White
Write-Host "2. Navigate to http://localhost:port/Default.aspx" -ForegroundColor White
Write-Host "3. Test the login functionality with the sample credentials" -ForegroundColor White
Write-Host "4. Browse products and add items to cart" -ForegroundColor White 