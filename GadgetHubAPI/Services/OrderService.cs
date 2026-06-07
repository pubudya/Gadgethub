using GadgetHubAPI.Data;
using GadgetHubAPI.Models;
using System.Data;

namespace GadgetHubAPI.Services
{
    public class OrderService
    {
        private readonly DatabaseService _databaseService;
        private readonly NotificationService _notificationService;

        public OrderService(DatabaseService databaseService, NotificationService notificationService)
        {
            _databaseService = databaseService;
            _notificationService = notificationService;
        }

        public async Task<int> CreateOrderAsync(CreateOrderRequest request)
        {
            // Generate order number
            var orderNumber = await GenerateOrderNumberAsync();
            
            // Calculate total amount
            var totalAmount = request.Items.Sum(item => item.UnitPrice * item.Quantity);

            var query = @"
                INSERT INTO Orders (QuotationID, CustomerID, DistributorID, OrderDate, Status, TotalAmount, OrderNumber)
                VALUES (@QuotationID, @CustomerID, @DistributorID, GETDATE(), 'Pending', @TotalAmount, @OrderNumber);
                SELECT SCOPE_IDENTITY();";

            var parameters = new Dictionary<string, object>
            {
                { "@QuotationID", request.QuotationID },
                { "@CustomerID", request.CustomerID },
                { "@DistributorID", request.DistributorID },
                { "@TotalAmount", totalAmount },
                { "@OrderNumber", orderNumber }
            };

            var orderID = await _databaseService.ExecuteScalarAsync(query, parameters);
            var orderIDInt = Convert.ToInt32(orderID);

            // Insert order items
            foreach (var item in request.Items)
            {
                var itemQuery = @"
                    INSERT INTO OrderItems (OrderID, ProductID, Quantity, UnitPrice, TotalPrice)
                    VALUES (@OrderID, @ProductID, @Quantity, @UnitPrice, @TotalPrice)";

                var itemParams = new Dictionary<string, object>
                {
                    { "@OrderID", orderIDInt },
                    { "@ProductID", item.ProductID },
                    { "@Quantity", item.Quantity },
                    { "@UnitPrice", item.UnitPrice },
                    { "@TotalPrice", item.UnitPrice * item.Quantity }
                };

                await _databaseService.ExecuteNonQueryAsync(itemQuery, itemParams);
            }

            // Send notification to distributor
            await _notificationService.CreateNotificationAsync(new CreateNotificationRequest
            {
                DistributorID = request.DistributorID,
                Title = "New Order Received",
                Message = $"You have received a new order (Order #: {orderNumber}) with {request.Items.Count} items.",
                Type = "Order"
            });

            return orderIDInt;
        }

        public async Task<bool> UpdateOrderStatusAsync(UpdateOrderStatusRequest request)
        {
            var query = "UPDATE Orders SET Status = @Status";
            var parameters = new Dictionary<string, object>
            {
                { "@Status", request.Status }
            };

            if (!string.IsNullOrEmpty(request.OrderNumber))
            {
                query += ", OrderNumber = @OrderNumber";
                parameters.Add("@OrderNumber", request.OrderNumber);
            }

            query += " WHERE OrderID = @OrderID";
            parameters.Add("@OrderID", request.OrderID);

            var result = await _databaseService.ExecuteNonQueryAsync(query, parameters);

            if (result > 0)
            {
                // Send notification to customer
                var order = await GetOrderByIdAsync(request.OrderID);
                if (order != null)
                {
                    await _notificationService.CreateNotificationAsync(new CreateNotificationRequest
                    {
                        CustomerID = order.CustomerID,
                        Title = $"Order {request.Status}",
                        Message = $"Your order (Order #: {order.OrderNumber}) has been {request.Status.ToLower()}.",
                        Type = "Order"
                    });
                }
            }

            return result > 0;
        }

        public async Task<Order?> GetOrderByIdAsync(int orderID)
        {
            var query = @"
                SELECT o.OrderID, o.QuotationID, o.CustomerID, o.DistributorID, o.OrderDate, 
                       o.Status, o.TotalAmount, o.EstimatedDeliveryDate, o.ActualDeliveryDate, o.OrderNumber,
                       c.FirstName + ' ' + c.LastName as CustomerName, c.Email as CustomerEmail,
                       d.DistributorName, d.Email as DistributorEmail
                FROM Orders o
                INNER JOIN Customers c ON o.CustomerID = c.CustomerID
                INNER JOIN Distributors d ON o.DistributorID = d.DistributorID
                WHERE o.OrderID = @OrderID";

            var parameters = new Dictionary<string, object>
            {
                { "@OrderID", orderID }
            };

            var result = await _databaseService.ExecuteQueryAsync(query, parameters);

            if (result.Rows.Count > 0)
            {
                var row = result.Rows[0];
                var order = new Order
                {
                    OrderID = Convert.ToInt32(row["OrderID"]),
                    QuotationID = Convert.ToInt32(row["QuotationID"]),
                    CustomerID = Convert.ToInt32(row["CustomerID"]),
                    DistributorID = Convert.ToInt32(row["DistributorID"]),
                    OrderDate = Convert.ToDateTime(row["OrderDate"]),
                    Status = row["Status"].ToString()!,
                    TotalAmount = row["TotalAmount"] != DBNull.Value ? Convert.ToDecimal(row["TotalAmount"]) : null,
                    EstimatedDeliveryDate = row["EstimatedDeliveryDate"] != DBNull.Value ? Convert.ToDateTime(row["EstimatedDeliveryDate"]) : null,
                    ActualDeliveryDate = row["ActualDeliveryDate"] != DBNull.Value ? Convert.ToDateTime(row["ActualDeliveryDate"]) : null,
                    OrderNumber = row["OrderNumber"]?.ToString(),
                    Customer = new Customer
                    {
                        CustomerID = Convert.ToInt32(row["CustomerID"]),
                        FirstName = row["CustomerName"].ToString()!.Split(' ')[0],
                        LastName = row["CustomerName"].ToString()!.Split(' ').Length > 1 ? row["CustomerName"].ToString()!.Split(' ')[1] : "",
                        Email = row["CustomerEmail"].ToString()!
                    },
                    Distributor = new Distributor
                    {
                        DistributorID = Convert.ToInt32(row["DistributorID"]),
                        DistributorName = row["DistributorName"].ToString()!,
                        Email = row["DistributorEmail"].ToString()!
                    }
                };

                // Get order items
                order.OrderItems = await GetOrderItemsAsync(orderID);

                return order;
            }

            return null;
        }

        public async Task<List<OrderSummary>> GetCustomerOrdersAsync(int customerID)
        {
            var query = @"
                SELECT o.OrderID, o.OrderNumber, o.OrderDate, o.Status, o.TotalAmount, o.EstimatedDeliveryDate,
                       c.FirstName + ' ' + c.LastName as CustomerName,
                       d.DistributorName,
                       (SELECT COUNT(*) FROM OrderItems WHERE OrderID = o.OrderID) as ItemCount
                FROM Orders o
                INNER JOIN Customers c ON o.CustomerID = c.CustomerID
                INNER JOIN Distributors d ON o.DistributorID = d.DistributorID
                WHERE o.CustomerID = @CustomerID
                ORDER BY o.OrderDate DESC";

            var parameters = new Dictionary<string, object>
            {
                { "@CustomerID", customerID }
            };

            var result = await _databaseService.ExecuteQueryAsync(query, parameters);
            var orders = new List<OrderSummary>();

            foreach (DataRow row in result.Rows)
            {
                orders.Add(new OrderSummary
                {
                    OrderID = Convert.ToInt32(row["OrderID"]),
                    OrderNumber = row["OrderNumber"]?.ToString() ?? "",
                    OrderDate = Convert.ToDateTime(row["OrderDate"]),
                    Status = row["Status"].ToString()!,
                    TotalAmount = Convert.ToDecimal(row["TotalAmount"]),
                    EstimatedDeliveryDate = row["EstimatedDeliveryDate"] != DBNull.Value ? Convert.ToDateTime(row["EstimatedDeliveryDate"]) : null,
                    CustomerName = row["CustomerName"].ToString()!,
                    DistributorName = row["DistributorName"].ToString()!,
                    ItemCount = Convert.ToInt32(row["ItemCount"])
                });
            }

            return orders;
        }

        public async Task<List<OrderSummary>> GetDistributorOrdersAsync(int distributorID)
        {
            var query = @"
                SELECT o.OrderID, o.OrderNumber, o.OrderDate, o.Status, o.TotalAmount, o.EstimatedDeliveryDate,
                       c.FirstName + ' ' + c.LastName as CustomerName,
                       d.DistributorName,
                       (SELECT COUNT(*) FROM OrderItems WHERE OrderID = o.OrderID) as ItemCount
                FROM Orders o
                INNER JOIN Customers c ON o.CustomerID = c.CustomerID
                INNER JOIN Distributors d ON o.DistributorID = d.DistributorID
                WHERE o.DistributorID = @DistributorID
                ORDER BY o.OrderDate DESC";

            var parameters = new Dictionary<string, object>
            {
                { "@DistributorID", distributorID }
            };

            var result = await _databaseService.ExecuteQueryAsync(query, parameters);
            var orders = new List<OrderSummary>();

            foreach (DataRow row in result.Rows)
            {
                orders.Add(new OrderSummary
                {
                    OrderID = Convert.ToInt32(row["OrderID"]),
                    OrderNumber = row["OrderNumber"]?.ToString() ?? "",
                    OrderDate = Convert.ToDateTime(row["OrderDate"]),
                    Status = row["Status"].ToString()!,
                    TotalAmount = Convert.ToDecimal(row["TotalAmount"]),
                    EstimatedDeliveryDate = row["EstimatedDeliveryDate"] != DBNull.Value ? Convert.ToDateTime(row["EstimatedDeliveryDate"]) : null,
                    CustomerName = row["CustomerName"].ToString()!,
                    DistributorName = row["DistributorName"].ToString()!,
                    ItemCount = Convert.ToInt32(row["ItemCount"])
                });
            }

            return orders;
        }

        public async Task<List<OrderItem>> GetOrderItemsAsync(int orderID)
        {
            var query = @"
                SELECT oi.OrderItemID, oi.OrderID, oi.ProductID, oi.Quantity, oi.UnitPrice, oi.TotalPrice,
                       p.ProductName, p.Description
                FROM OrderItems oi
                INNER JOIN Products p ON oi.ProductID = p.ProductID
                WHERE oi.OrderID = @OrderID";

            var parameters = new Dictionary<string, object>
            {
                { "@OrderID", orderID }
            };

            var result = await _databaseService.ExecuteQueryAsync(query, parameters);
            var items = new List<OrderItem>();

            foreach (DataRow row in result.Rows)
            {
                items.Add(new OrderItem
                {
                    OrderItemID = Convert.ToInt32(row["OrderItemID"]),
                    OrderID = Convert.ToInt32(row["OrderID"]),
                    ProductID = Convert.ToInt32(row["ProductID"]),
                    Quantity = Convert.ToInt32(row["Quantity"]),
                    UnitPrice = Convert.ToDecimal(row["UnitPrice"]),
                    TotalPrice = Convert.ToDecimal(row["TotalPrice"]),
                    Product = new Product
                    {
                        ProductID = Convert.ToInt32(row["ProductID"]),
                        ProductName = row["ProductName"].ToString()!,
                        Description = row["Description"]?.ToString()
                    }
                });
            }

            return items;
        }

        private async Task<string> GenerateOrderNumberAsync()
        {
            var query = "SELECT COUNT(*) FROM Orders WHERE OrderDate >= CAST(GETDATE() AS DATE)";
            var todayCount = await _databaseService.ExecuteScalarAsync(query);
            var count = Convert.ToInt32(todayCount) + 1;
            
            var today = DateTime.Now.ToString("yyyyMMdd");
            return $"ORD-{today}-{count:D4}";
        }
    }
} 