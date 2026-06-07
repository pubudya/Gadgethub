# Start GadgetHub System
Write-Host "=============================" -ForegroundColor Magenta
Write-Host "  Starting GadgetHub System  " -ForegroundColor Magenta
Write-Host "=============================" -ForegroundColor Magenta

Write-Host ""
Write-Host "Starting GadgetHub API..." -ForegroundColor Green
Start-Process powershell -ArgumentList "-Command", "cd '$PSScriptRoot\GadgetHubAPI'; Write-Host 'GadgetHub API Starting...' -ForegroundColor Yellow; dotnet run --urls='https://localhost:57874;http://localhost:57875'" -WindowStyle Normal

Write-Host "Waiting for API to initialize..." -ForegroundColor Yellow
Start-Sleep 8

Write-Host ""
Write-Host "=============================" -ForegroundColor Green
Write-Host "   System Ready!            " -ForegroundColor Green
Write-Host "=============================" -ForegroundColor Green
Write-Host ""
Write-Host "API Server: https://localhost:57874" -ForegroundColor Cyan
Write-Host "           http://localhost:57875" -ForegroundColor Cyan
Write-Host ""
Write-Host "Web Client: Open your web server and navigate to:" -ForegroundColor Yellow
Write-Host "           GadgethubClient/Default.aspx" -ForegroundColor Cyan
Write-Host ""
Write-Host "Demo Login Credentials:" -ForegroundColor Magenta
Write-Host "  Customer: any email (e.g. customer@test.com)" -ForegroundColor White
Write-Host "  Distributor: distributor@test.com" -ForegroundColor White
Write-Host "  Password: any password" -ForegroundColor White
Write-Host ""
Write-Host "Press any key to open the API root endpoint..." -ForegroundColor Yellow
Read-Host

# Open API root in browser
Start-Process "http://localhost:57875"
