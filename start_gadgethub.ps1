#!/usr/bin/env pwsh
# GadgetHub Startup Script

Write-Host "Starting GadgetHub Application..." -ForegroundColor Green

# Function to check if a port is available
function Test-Port {
    param([int]$Port)
    try {
        $listener = [System.Net.Sockets.TcpListener]::new([System.Net.IPAddress]::Any, $Port)
        $listener.Start()
        $listener.Stop()
        return $true
    }
    catch {
        return $false
    }
}

# Check if API port is available
if (-not (Test-Port 57875)) {
    Write-Host "Port 57875 is already in use. Attempting to stop existing process..." -ForegroundColor Yellow
    $processes = Get-NetTCPConnection -LocalPort 57875 -ErrorAction SilentlyContinue | Select-Object -ExpandProperty OwningProcess
    foreach ($pid in $processes) {
        try {
            Stop-Process -Id $pid -Force
            Write-Host "Stopped process $pid" -ForegroundColor Yellow
        }
        catch {
            Write-Host "Could not stop process $pid" -ForegroundColor Red
        }
    }
    Start-Sleep -Seconds 2
}

# Start API in background
Write-Host "Starting GadgetHub API..." -ForegroundColor Blue
$apiProcess = Start-Process -FilePath "dotnet" -ArgumentList "run" -WorkingDirectory ".\GadgetHubAPI" -WindowStyle Hidden -PassThru

# Wait for API to start
Write-Host "Waiting for API to start..." -ForegroundColor Blue
$timeout = 30
$elapsed = 0
do {
    Start-Sleep -Seconds 1
    $elapsed++
    try {
        $response = Invoke-WebRequest -Uri "http://localhost:57875/" -TimeoutSec 2 -ErrorAction SilentlyContinue
        if ($response.StatusCode -eq 200) {
            Write-Host "✅ API started successfully!" -ForegroundColor Green
            break
        }
    }
    catch {
        # API not ready yet
    }
    
    if ($elapsed -ge $timeout) {
        Write-Host "❌ API failed to start within $timeout seconds" -ForegroundColor Red
        exit 1
    }
} while ($true)

# Test API endpoints
Write-Host "Testing API endpoints..." -ForegroundColor Blue
try {
    $healthResponse = Invoke-WebRequest -Uri "http://localhost:57875/api/health" -ErrorAction SilentlyContinue
    Write-Host "✅ Health endpoint working" -ForegroundColor Green
}
catch {
    Write-Host "⚠️  Health endpoint not available" -ForegroundColor Yellow
}

try {
    $productsResponse = Invoke-WebRequest -Uri "http://localhost:57875/api/products" -ErrorAction SilentlyContinue
    Write-Host "✅ Products endpoint working" -ForegroundColor Green
}
catch {
    Write-Host "⚠️  Products endpoint not available" -ForegroundColor Yellow
}

Write-Host ""
Write-Host "🚀 GadgetHub is now running!" -ForegroundColor Green
Write-Host "📊 API: http://localhost:57875" -ForegroundColor Cyan
Write-Host "🌐 Client: Use IIS or Visual Studio to run the web application" -ForegroundColor Cyan
Write-Host ""
Write-Host "To test the cart functionality:" -ForegroundColor Yellow
Write-Host "1. Open the GadgethubClient project in Visual Studio" -ForegroundColor White
Write-Host "2. Run the project (F5)" -ForegroundColor White
Write-Host "3. Register a new customer account" -ForegroundColor White
Write-Host "4. Login and navigate to Products" -ForegroundColor White
Write-Host "5. Click 'Add to Cart' on any product" -ForegroundColor White
Write-Host "6. Check that the cart count updates in the sidebar" -ForegroundColor White
Write-Host ""
Write-Host "Press Ctrl+C to stop the API server" -ForegroundColor Red

# Keep the script running to maintain the API
try {
    while ($true) {
        Start-Sleep -Seconds 1
        if ($apiProcess.HasExited) {
            Write-Host "❌ API process has stopped" -ForegroundColor Red
            break
        }
    }
}
finally {
    # Cleanup
    Write-Host "Stopping API..." -ForegroundColor Yellow
    if (-not $apiProcess.HasExited) {
        $apiProcess.Kill()
    }
    Write-Host "GadgetHub stopped." -ForegroundColor Green
}
