# Test database connection script
$connectionString = "Server=(localdb)\MSSQLLocalDB;Database=GadgetHubDB;Trusted_Connection=true;TrustServerCertificate=true;MultipleActiveResultSets=true"

try {
    # Test connection
    $connection = New-Object System.Data.SqlClient.SqlConnection($connectionString)
    $connection.Open()
    Write-Host "Database connection successful!" -ForegroundColor Green
    
    # Test Customers table
    $command = New-Object System.Data.SqlClient.SqlCommand("SELECT COUNT(*) FROM Customers", $connection)
    $count = $command.ExecuteScalar()
    Write-Host "Customers table has $count records" -ForegroundColor Green
    
    # Test sample customer login
    $loginCommand = New-Object System.Data.SqlClient.SqlCommand("SELECT CustomerID, FirstName, LastName, Email FROM Customers WHERE Email = 'john.doe@email.com' AND Password = 'password123'", $connection)
    $reader = $loginCommand.ExecuteReader()
    
    if ($reader.Read()) {
        Write-Host "Sample customer found:" -ForegroundColor Green
        Write-Host "CustomerID: $($reader['CustomerID'])" -ForegroundColor Yellow
        Write-Host "Name: $($reader['FirstName']) $($reader['LastName'])" -ForegroundColor Yellow
        Write-Host "Email: $($reader['Email'])" -ForegroundColor Yellow
    } else {
        Write-Host "Sample customer not found!" -ForegroundColor Red
    }
    
    $reader.Close()
    $connection.Close()
}
catch {
    Write-Host "Database connection failed: $($_.Exception.Message)" -ForegroundColor Red
}
finally {
    if ($connection -and $connection.State -eq 'Open') {
        $connection.Close()
    }
} 