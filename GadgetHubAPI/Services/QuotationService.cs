using GadgetHubAPI.Data;
using GadgetHubAPI.Models;
using System.Data;

namespace GadgetHubAPI.Services
{
    public class QuotationService
    {
        private readonly DatabaseService _databaseService;
        private readonly NotificationService _notificationService;

        public QuotationService(DatabaseService databaseService, NotificationService notificationService)
        {
            _databaseService = databaseService;
            _notificationService = notificationService;
        }

        public async Task<int> CreateQuotationFromCartAsync(int customerID)
        {
            // Use manual SQL approach directly for better error handling
            using var connection = _databaseService.GetConnection();
            await connection.OpenAsync();
            
            using var transaction = connection.BeginTransaction();
            
            try
            {
                // Step 1: Log current table structure for debugging
                await LogTableStructureAsync(connection, transaction);
                
                // Step 2: Check existing table structure and add missing columns
                var fixTableQuery = @"
                    -- Ensure columns exist, add them if missing
                    IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Quotations' AND COLUMN_NAME = 'CustomerID')
                    BEGIN
                        ALTER TABLE Quotations ADD CustomerID INT NOT NULL DEFAULT 1;
                    END
                    
                    IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Quotations' AND COLUMN_NAME = 'Status')
                    BEGIN
                        ALTER TABLE Quotations ADD Status NVARCHAR(20) NOT NULL DEFAULT 'Pending';
                    END
                    
                    IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Quotations' AND COLUMN_NAME = 'QuotationDate')
                    BEGIN
                        ALTER TABLE Quotations ADD QuotationDate DATETIME NOT NULL DEFAULT GETDATE();
                    END
                    
                    IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Quotations' AND COLUMN_NAME = 'TotalAmount')
                    BEGIN
                        ALTER TABLE Quotations ADD TotalAmount DECIMAL(10,2);
                    END
                    
                    -- Ensure QuotationItems table exists
                    IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'QuotationItems')
                    BEGIN
                        CREATE TABLE QuotationItems (
                            QuotationItemID INT IDENTITY(1,1) PRIMARY KEY,
                            QuotationID INT NOT NULL,
                            ProductID INT NOT NULL,
                            Quantity INT NOT NULL,
                            FOREIGN KEY (QuotationID) REFERENCES Quotations(QuotationID),
                            FOREIGN KEY (ProductID) REFERENCES Products(ProductID)
                        );
                    END";
                
                using var fixTableCmd = new Microsoft.Data.SqlClient.SqlCommand(fixTableQuery, connection, transaction);
                await fixTableCmd.ExecuteNonQueryAsync();
                
                // Step 3: Check if DistributorId column exists and handle it properly
                var checkDistributorIdQuery = @"
                    SELECT COUNT(*) as HasDistributorId
                    FROM INFORMATION_SCHEMA.COLUMNS 
                    WHERE TABLE_NAME = 'Quotations' AND COLUMN_NAME = 'DistributorId'";
                
                using var checkDistributorIdCmd = new Microsoft.Data.SqlClient.SqlCommand(checkDistributorIdQuery, connection, transaction);
                var hasDistributorId = Convert.ToInt32(await checkDistributorIdCmd.ExecuteScalarAsync()) > 0;
                
                // Step 4: Create quotation with proper column handling
                string createQuotationQuery;
                if (hasDistributorId)
                {
                    createQuotationQuery = @"
                        INSERT INTO Quotations (CustomerID, Status, QuotationDate, DistributorId) 
                        VALUES (@CustomerID, 'Pending', GETDATE(), NULL);
                        SELECT SCOPE_IDENTITY() AS QuotationID;";
                }
                else
                {
                    createQuotationQuery = @"
                        INSERT INTO Quotations (CustomerID, Status, QuotationDate) 
                        VALUES (@CustomerID, 'Pending', GETDATE());
                        SELECT SCOPE_IDENTITY() AS QuotationID;";
                }
                
                using var createQuotationCmd = new Microsoft.Data.SqlClient.SqlCommand(createQuotationQuery, connection, transaction);
                createQuotationCmd.Parameters.AddWithValue("@CustomerID", customerID);
                
                var quotationIDResult = await createQuotationCmd.ExecuteScalarAsync();
                int quotationID = Convert.ToInt32(quotationIDResult);
                
                // Step 5: Move cart items to quotation items
                // First, validate that cart items have valid ProductIDs
                var validateCartQuery = @"
                    SELECT COUNT(*) as InvalidItems
                    FROM Cart 
                    WHERE CustomerID = @CustomerID AND (ProductID IS NULL OR ProductID <= 0)";
                
                using var validateCartCmd = new Microsoft.Data.SqlClient.SqlCommand(validateCartQuery, connection, transaction);
                validateCartCmd.Parameters.AddWithValue("@CustomerID", customerID);
                
                var invalidItemsCount = Convert.ToInt32(await validateCartCmd.ExecuteScalarAsync());
                if (invalidItemsCount > 0)
                {
                    throw new Exception($"Found {invalidItemsCount} cart items with invalid ProductID for customer {customerID}");
                }
                
                // Check if customer has items in cart
                var cartItemCountQuery = @"
                    SELECT COUNT(*) as ItemCount
                    FROM Cart 
                    WHERE CustomerID = @CustomerID";
                
                using var cartItemCountCmd = new Microsoft.Data.SqlClient.SqlCommand(cartItemCountQuery, connection, transaction);
                cartItemCountCmd.Parameters.AddWithValue("@CustomerID", customerID);
                
                var cartItemCount = Convert.ToInt32(await cartItemCountCmd.ExecuteScalarAsync());
                if (cartItemCount == 0)
                {
                    throw new Exception($"Customer {customerID} has no items in cart");
                }
                
                var moveItemsQuery = @"
                    INSERT INTO QuotationItems (QuotationID, ProductID, Quantity)
                    SELECT @QuotationID, ProductID, Quantity
                    FROM Cart
                    WHERE CustomerID = @CustomerID";
                
                using var moveItemsCmd = new Microsoft.Data.SqlClient.SqlCommand(moveItemsQuery, connection, transaction);
                moveItemsCmd.Parameters.AddWithValue("@QuotationID", quotationID);
                moveItemsCmd.Parameters.AddWithValue("@CustomerID", customerID);
                
                var insertedRows = await moveItemsCmd.ExecuteNonQueryAsync();
                if (insertedRows != cartItemCount)
                {
                    throw new Exception($"Expected to insert {cartItemCount} items but only inserted {insertedRows}");
                }
                
                // Step 6: Clear customer cart
                var clearCartQuery = "DELETE FROM Cart WHERE CustomerID = @CustomerID";
                
                using var clearCartCmd = new Microsoft.Data.SqlClient.SqlCommand(clearCartQuery, connection, transaction);
                clearCartCmd.Parameters.AddWithValue("@CustomerID", customerID);
                
                await clearCartCmd.ExecuteNonQueryAsync();
                
                // Commit transaction
                transaction.Commit();
                
                // Send notifications to all distributors
                await SendQuotationToDistributorsAsync(quotationID);
                
                return quotationID;
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                throw new Exception($"Failed to create quotation from cart: {ex.Message}", ex);
            }
        }

        private async Task LogTableStructureAsync(Microsoft.Data.SqlClient.SqlConnection connection, Microsoft.Data.SqlClient.SqlTransaction transaction)
        {
            try
            {
                var tableStructureQuery = @"
                    SELECT 
                        TABLE_NAME,
                        COLUMN_NAME,
                        DATA_TYPE,
                        IS_NULLABLE,
                        COLUMN_DEFAULT
                    FROM INFORMATION_SCHEMA.COLUMNS 
                    WHERE TABLE_NAME IN ('Quotations', 'QuotationItems', 'Cart')
                    ORDER BY TABLE_NAME, ORDINAL_POSITION";
                
                using var cmd = new Microsoft.Data.SqlClient.SqlCommand(tableStructureQuery, connection, transaction);
                using var reader = await cmd.ExecuteReaderAsync();
                
                var structure = new System.Text.StringBuilder();
                structure.AppendLine("Current table structure:");
                
                while (await reader.ReadAsync())
                {
                    structure.AppendLine($"  {reader["TABLE_NAME"]}.{reader["COLUMN_NAME"]}: {reader["DATA_TYPE"]} {(reader["IS_NULLABLE"] == "YES" ? "NULL" : "NOT NULL")} Default: {reader["COLUMN_DEFAULT"]}");
                }
                
                // Log the structure (you can replace this with proper logging)
                System.Diagnostics.Debug.WriteLine(structure.ToString());
            }
            catch (Exception ex)
            {
                // Don't fail the main operation if logging fails
                System.Diagnostics.Debug.WriteLine($"Failed to log table structure: {ex.Message}");
            }
        }

        public async Task<List<QuotationItem>> GetQuotationItemsAsync(int quotationID)
        {
            var query = @"
                SELECT qi.QuotationItemID, qi.QuotationID, qi.ProductID, qi.Quantity,
                       p.ProductName, p.Description, p.BasePrice, p.ImageURL
                FROM QuotationItems qi
                INNER JOIN Products p ON qi.ProductID = p.ProductID
                WHERE qi.QuotationID = @QuotationID";

            var parameters = new Dictionary<string, object>
            {
                { "@QuotationID", quotationID }
            };

            var result = await _databaseService.ExecuteQueryAsync(query, parameters);
            var items = new List<QuotationItem>();

            foreach (DataRow row in result.Rows)
            {
                items.Add(new QuotationItem
                {
                    QuotationItemID = Convert.ToInt32(row["QuotationItemID"]),
                    QuotationID = Convert.ToInt32(row["QuotationID"]),
                    ProductID = Convert.ToInt32(row["ProductID"]),
                    Quantity = Convert.ToInt32(row["Quantity"]),
                    Product = new Product
                    {
                        ProductID = Convert.ToInt32(row["ProductID"]),
                        ProductName = row["ProductName"].ToString()!,
                        Description = row["Description"]?.ToString(),
                        BasePrice = Convert.ToDecimal(row["BasePrice"]),
                        ImageURL = row["ImageURL"]?.ToString()
                    }
                });
            }

            return items;
        }

        public async Task<bool> SubmitDistributorQuotationAsync(DistributorQuotationRequest request)
        {
            var query = @"
                INSERT INTO DistributorQuotations 
                (QuotationID, DistributorID, ProductID, Price, Availability, DeliveryDate, DeliveryTime, Status, SubmittedDate)
                VALUES (@QuotationID, @DistributorID, @ProductID, @Price, @Availability, @DeliveryDate, @DeliveryTime, 'Submitted', GETDATE())";

            var parameters = new Dictionary<string, object>
            {
                { "@QuotationID", request.QuotationID },
                { "@DistributorID", request.DistributorID },
                { "@ProductID", request.ProductID },
                { "@Price", request.Price },
                { "@Availability", request.Availability },
                { "@DeliveryDate", request.DeliveryDate },
                { "@DeliveryTime", request.DeliveryTime }
            };

            var result = await _databaseService.ExecuteNonQueryAsync(query, parameters);

            // Check if all distributors have submitted quotations
            await CheckAndProcessQuotationCompletionAsync(request.QuotationID);

            return result > 0;
        }

        public async Task<List<DistributorQuotation>> GetDistributorQuotationsAsync(int quotationID)
        {
            var query = @"
                SELECT dq.DistributorQuotationID, dq.QuotationID, dq.DistributorID, dq.ProductID,
                       dq.Price, dq.Availability, dq.DeliveryDate, dq.DeliveryTime, dq.Status, dq.SubmittedDate,
                       d.DistributorName, d.Email,
                       p.ProductName, p.Description
                FROM DistributorQuotations dq
                INNER JOIN Distributors d ON dq.DistributorID = d.DistributorID
                INNER JOIN Products p ON dq.ProductID = p.ProductID
                WHERE dq.QuotationID = @QuotationID
                ORDER BY dq.ProductID, dq.Price";

            var parameters = new Dictionary<string, object>
            {
                { "@QuotationID", quotationID }
            };

            var result = await _databaseService.ExecuteQueryAsync(query, parameters);
            var quotations = new List<DistributorQuotation>();

            foreach (DataRow row in result.Rows)
            {
                quotations.Add(new DistributorQuotation
                {
                    DistributorQuotationID = Convert.ToInt32(row["DistributorQuotationID"]),
                    QuotationID = Convert.ToInt32(row["QuotationID"]),
                    DistributorID = Convert.ToInt32(row["DistributorID"]),
                    ProductID = Convert.ToInt32(row["ProductID"]),
                    Price = Convert.ToDecimal(row["Price"]),
                    Availability = Convert.ToInt32(row["Availability"]),
                    DeliveryDate = Convert.ToDateTime(row["DeliveryDate"]),
                    DeliveryTime = Convert.ToInt32(row["DeliveryTime"]),
                    Status = row["Status"].ToString()!,
                    SubmittedDate = row["SubmittedDate"] != DBNull.Value ? Convert.ToDateTime(row["SubmittedDate"]) : null,
                    Distributor = new Distributor
                    {
                        DistributorID = Convert.ToInt32(row["DistributorID"]),
                        DistributorName = row["DistributorName"].ToString()!,
                        Email = row["Email"].ToString()!
                    },
                    Product = new Product
                    {
                        ProductID = Convert.ToInt32(row["ProductID"]),
                        ProductName = row["ProductName"].ToString()!,
                        Description = row["Description"]?.ToString()
                    }
                });
            }

            return quotations;
        }

        public async Task<List<QuotationComparisonResult>> CompareQuotationsAsync(int quotationID)
        {
            var quotations = await GetDistributorQuotationsAsync(quotationID);
            var items = await GetQuotationItemsAsync(quotationID);
            var results = new List<QuotationComparisonResult>();

            foreach (var item in items)
            {
                var productQuotations = quotations.Where(q => q.ProductID == item.ProductID).ToList();
                var distributorQuotes = new List<DistributorQuote>();

                foreach (var quote in productQuotations)
                {
                    var score = CalculateDistributorScore(quote);
                    distributorQuotes.Add(new DistributorQuote
                    {
                        DistributorID = quote.DistributorID,
                        DistributorName = quote.Distributor?.DistributorName ?? "",
                        Price = quote.Price,
                        Availability = quote.Availability,
                        DeliveryTime = quote.DeliveryTime,
                        DeliveryDate = quote.DeliveryDate,
                        Score = score,
                        IsSelected = false
                    });
                }

                var bestQuote = distributorQuotes.OrderByDescending(q => q.Score).FirstOrDefault();
                if (bestQuote != null)
                {
                    bestQuote.IsSelected = true;
                }

                results.Add(new QuotationComparisonResult
                {
                    QuotationID = quotationID,
                    ProductID = item.ProductID,
                    ProductName = item.Product?.ProductName ?? "",
                    Quantity = item.Quantity,
                    DistributorQuotes = distributorQuotes,
                    BestQuote = bestQuote
                });
            }

            return results;
        }

        private decimal CalculateDistributorScore(DistributorQuotation quote)
        {
            // Scoring algorithm: Lower price, higher availability, faster delivery = better score
            // Price weight: 40%, Availability weight: 30%, Delivery time weight: 30%
            
            // Normalize price (assume max price is 2000, min is 0)
            var priceScore = Math.Max(0, 100 - (quote.Price / 20)); // 100 - (price/20)
            
            // Availability score (more is better, max 100)
            var availabilityScore = Math.Min(100, quote.Availability * 10);
            
            // Delivery time score (faster is better, max 100)
            var deliveryScore = Math.Max(0, 100 - (quote.DeliveryTime * 10));
            
            // Calculate weighted score
            var totalScore = (priceScore * 0.4m) + (availabilityScore * 0.3m) + (deliveryScore * 0.3m);
            
            return Math.Round(totalScore, 2);
        }

        private async Task SendQuotationToDistributorsAsync(int quotationID)
        {
            var items = await GetQuotationItemsAsync(quotationID);
            var distributors = await GetAllDistributorsAsync();

            foreach (var distributor in distributors)
            {
                await _notificationService.CreateNotificationAsync(new CreateNotificationRequest
                {
                    DistributorID = distributor.DistributorID,
                    Title = "New Quotation Request",
                    Message = $"You have received a new quotation request (ID: {quotationID}) with {items.Count} items. Please review and submit your pricing.",
                    Type = "Quotation"
                });
            }
        }

        private async Task CheckAndProcessQuotationCompletionAsync(int quotationID)
        {
            var query = @"
                SELECT COUNT(DISTINCT DistributorID) as SubmittedCount,
                       (SELECT COUNT(*) FROM Distributors WHERE IsActive = 1) as TotalDistributors
                FROM DistributorQuotations 
                WHERE QuotationID = @QuotationID AND Status = 'Submitted'";

            var parameters = new Dictionary<string, object>
            {
                { "@QuotationID", quotationID }
            };

            var result = await _databaseService.ExecuteQueryAsync(query, parameters);
            
            if (result.Rows.Count > 0)
            {
                var submittedCount = Convert.ToInt32(result.Rows[0]["SubmittedCount"]);
                var totalDistributors = Convert.ToInt32(result.Rows[0]["TotalDistributors"]);

                if (submittedCount >= totalDistributors)
                {
                    // All distributors have submitted, process the quotation
                    await ProcessQuotationCompletionAsync(quotationID);
                }
            }
        }

        private async Task ProcessQuotationCompletionAsync(int quotationID)
        {
            var comparisonResults = await CompareQuotationsAsync(quotationID);
            var customerID = await GetCustomerIDFromQuotationAsync(quotationID);

            // Update quotation status
            var updateQuery = "UPDATE Quotations SET Status = 'Completed' WHERE QuotationID = @QuotationID";
            var updateParams = new Dictionary<string, object> { { "@QuotationID", quotationID } };
            await _databaseService.ExecuteNonQueryAsync(updateQuery, updateParams);

            // Mark best distributor quotations as selected
            foreach (var result in comparisonResults)
            {
                if (result.BestQuote != null)
                {
                    var selectQuery = @"
                        UPDATE DistributorQuotations 
                        SET Status = 'Selected' 
                        WHERE QuotationID = @QuotationID 
                        AND DistributorID = @DistributorID 
                        AND ProductID = @ProductID";
                    
                    var selectParams = new Dictionary<string, object>
                    {
                        { "@QuotationID", quotationID },
                        { "@DistributorID", result.BestQuote.DistributorID },
                        { "@ProductID", result.ProductID }
                    };
                    
                    await _databaseService.ExecuteNonQueryAsync(selectQuery, selectParams);
                }
            }

            // Create order for the best overall distributor (the one with highest total score)
            var bestDistributor = await GetBestOverallDistributorAsync(comparisonResults);
            if (bestDistributor != null)
            {
                await CreateOrderFromQuotationAsync(quotationID, bestDistributor.DistributorID, comparisonResults);
            }

            // Send notification to customer
            await _notificationService.CreateNotificationAsync(new CreateNotificationRequest
            {
                CustomerID = customerID,
                Title = "Quotation Complete - Order Created",
                Message = $"Your quotation (ID: {quotationID}) has been processed. An order has been created with the best distributor ({bestDistributor?.DistributorName}). Please check your orders for details.",
                Type = "Order"
            });

            // Send notification to selected distributor
            if (bestDistributor != null)
            {
                await _notificationService.CreateNotificationAsync(new CreateNotificationRequest
                {
                    DistributorID = bestDistributor.DistributorID,
                    Title = "New Order Received",
                    Message = $"You have been selected for quotation {quotationID} and an order has been created. Please review and confirm the order.",
                    Type = "Order"
                });
            }
        }

        private async Task<List<Distributor>> GetAllDistributorsAsync()
        {
            var query = "SELECT DistributorID, DistributorName, Email FROM Distributors WHERE IsActive = 1";
            var result = await _databaseService.ExecuteQueryAsync(query);
            var distributors = new List<Distributor>();

            foreach (DataRow row in result.Rows)
            {
                distributors.Add(new Distributor
                {
                    DistributorID = Convert.ToInt32(row["DistributorID"]),
                    DistributorName = row["DistributorName"].ToString()!,
                    Email = row["Email"].ToString()!
                });
            }

            return distributors;
        }

        private async Task<int> GetCustomerIDFromQuotationAsync(int quotationID)
        {
            var query = "SELECT CustomerID FROM Quotations WHERE QuotationID = @QuotationID";
            var parameters = new Dictionary<string, object> { { "@QuotationID", quotationID } };
            var result = await _databaseService.ExecuteScalarAsync(query, parameters);
            return Convert.ToInt32(result);
        }

        public async Task<Quotation?> GetQuotationByIdAsync(int quotationID)
        {
            var query = @"
                SELECT q.QuotationID, q.CustomerID, q.Status, q.QuotationDate,
                       c.FirstName + ' ' + c.LastName as CustomerName, c.Email as CustomerEmail
                FROM Quotations q
                INNER JOIN Customers c ON q.CustomerID = c.CustomerID
                WHERE q.QuotationID = @QuotationID";

            var parameters = new Dictionary<string, object>
            {
                { "@QuotationID", quotationID }
            };

            var result = await _databaseService.ExecuteQueryAsync(query, parameters);

            if (result.Rows.Count > 0)
            {
                var row = result.Rows[0];
                var quotation = new Quotation
                {
                    QuotationID = Convert.ToInt32(row["QuotationID"]),
                    CustomerID = Convert.ToInt32(row["CustomerID"]),
                    Status = row["Status"].ToString()!,
                    QuotationDate = Convert.ToDateTime(row["QuotationDate"]),
                    Customer = new Customer
                    {
                        CustomerID = Convert.ToInt32(row["CustomerID"]),
                        FirstName = row["CustomerName"].ToString()!.Split(' ')[0],
                        LastName = row["CustomerName"].ToString()!.Split(' ').Length > 1 ? row["CustomerName"].ToString()!.Split(' ')[1] : "",
                        Email = row["CustomerEmail"].ToString()!
                    }
                };

                // Get quotation items
                quotation.QuotationItems = await GetQuotationItemsAsync(quotationID);

                return quotation;
            }

            return null;
        }

        private async Task<DistributorQuote?> GetBestOverallDistributorAsync(List<QuotationComparisonResult> comparisonResults)
        {
            if (!comparisonResults.Any() || !comparisonResults.Any(r => r.BestQuote != null))
                return null;

            // Group by distributor and calculate total scores
            var distributorScores = comparisonResults
                .Where(r => r.BestQuote != null)
                .GroupBy(r => r.BestQuote!.DistributorID)
                .Select(g => new
                {
                    DistributorID = g.Key,
                    DistributorName = g.First().BestQuote!.DistributorName,
                    TotalScore = g.Sum(x => x.BestQuote!.Score),
                    ProductCount = g.Count()
                })
                .OrderByDescending(d => d.TotalScore)
                .ThenByDescending(d => d.ProductCount)
                .First();

            // Find the first best quote from this distributor
            var bestQuote = comparisonResults
                .Where(r => r.BestQuote != null && r.BestQuote.DistributorID == distributorScores.DistributorID)
                .Select(r => r.BestQuote)
                .First();

            return bestQuote;
        }

        private async Task CreateOrderFromQuotationAsync(int quotationID, int distributorID, List<QuotationComparisonResult> comparisonResults)
        {
            // Calculate total amount and prepare order items
            decimal totalAmount = 0;
            var orderItems = new List<OrderItemRequest>();

            // Get quotation items for this distributor
            foreach (var result in comparisonResults)
            {
                var distributorQuote = result.DistributorQuotes.FirstOrDefault(q => q.DistributorID == distributorID);
                if (distributorQuote != null)
                {
                    var itemTotal = distributorQuote.Price * result.Quantity;
                    totalAmount += itemTotal;

                    orderItems.Add(new OrderItemRequest
                    {
                        ProductID = result.ProductID,
                        Quantity = result.Quantity,
                        UnitPrice = distributorQuote.Price
                    });
                }
            }

            // Create order using OrderService through dependency injection
            var orderService = new OrderService(_databaseService, _notificationService);
            
            var createOrderRequest = new CreateOrderRequest
            {
                QuotationID = quotationID,
                CustomerID = await GetCustomerIDFromQuotationAsync(quotationID),
                DistributorID = distributorID,
                Items = orderItems
            };

            await orderService.CreateOrderAsync(createOrderRequest);
        }
    }
} 