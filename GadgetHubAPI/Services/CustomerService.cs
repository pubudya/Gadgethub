using GadgetHubAPI.Data;
using GadgetHubAPI.Models;
using System.Data;

namespace GadgetHubAPI.Services
{
    public class CustomerService
    {
        private readonly DatabaseService _databaseService;

        public CustomerService(DatabaseService databaseService)
        {
            _databaseService = databaseService;
        }

        public async Task<Customer?> AuthenticateCustomerAsync(CustomerLoginRequest request)
        {
            var query = @"
                SELECT CustomerID, FirstName, LastName, Email, Phone, Address, CreatedDate, IsActive
                FROM Customers 
                WHERE Email = @Email AND Password = @Password AND IsActive = 1";

            var parameters = new Dictionary<string, object>
            {
                { "@Email", request.Email },
                { "@Password", request.Password }
            };

            var result = await _databaseService.ExecuteQueryAsync(query, parameters);

            if (result.Rows.Count > 0)
            {
                var row = result.Rows[0];
                return new Customer
                {
                    CustomerID = Convert.ToInt32(row["CustomerID"]),
                    FirstName = row["FirstName"].ToString()!,
                    LastName = row["LastName"].ToString()!,
                    Email = row["Email"].ToString()!,
                    Phone = row["Phone"]?.ToString(),
                    Address = row["Address"]?.ToString(),
                    CreatedDate = Convert.ToDateTime(row["CreatedDate"]),
                    IsActive = Convert.ToBoolean(row["IsActive"])
                };
            }

            return null;
        }

        public async Task<bool> RegisterCustomerAsync(CustomerRegistrationRequest request)
        {
            // Check if email already exists
            var checkQuery = "SELECT COUNT(*) FROM Customers WHERE Email = @Email";
            var checkParams = new Dictionary<string, object> { { "@Email", request.Email } };
            var existingCount = await _databaseService.ExecuteScalarAsync(checkQuery, checkParams);

            if (Convert.ToInt32(existingCount) > 0)
            {
                return false; // Email already exists
            }

            var query = @"
                INSERT INTO Customers (FirstName, LastName, Email, Password, Phone, Address, CreatedDate, IsActive)
                VALUES (@FirstName, @LastName, @Email, @Password, @Phone, @Address, GETDATE(), 1)";

            var parameters = new Dictionary<string, object>
            {
                { "@FirstName", request.FirstName },
                { "@LastName", request.LastName },
                { "@Email", request.Email },
                { "@Password", request.Password },
                { "@Phone", request.Phone ?? (object)DBNull.Value },
                { "@Address", request.Address ?? (object)DBNull.Value }
            };

            var result = await _databaseService.ExecuteNonQueryAsync(query, parameters);
            return result > 0;
        }

        public async Task<Customer?> GetCustomerByIdAsync(int customerID)
        {
            var query = @"
                SELECT CustomerID, FirstName, LastName, Email, Phone, Address, CreatedDate, IsActive
                FROM Customers 
                WHERE CustomerID = @CustomerID AND IsActive = 1";

            var parameters = new Dictionary<string, object>
            {
                { "@CustomerID", customerID }
            };

            var result = await _databaseService.ExecuteQueryAsync(query, parameters);

            if (result.Rows.Count > 0)
            {
                var row = result.Rows[0];
                return new Customer
                {
                    CustomerID = Convert.ToInt32(row["CustomerID"]),
                    FirstName = row["FirstName"].ToString()!,
                    LastName = row["LastName"].ToString()!,
                    Email = row["Email"].ToString()!,
                    Phone = row["Phone"]?.ToString(),
                    Address = row["Address"]?.ToString(),
                    CreatedDate = Convert.ToDateTime(row["CreatedDate"]),
                    IsActive = Convert.ToBoolean(row["IsActive"])
                };
            }

            return null;
        }

        public async Task<bool> AddToCartAsync(AddToCartRequest request)
        {
            // Check if item already exists in cart
            var checkQuery = @"
                SELECT CartID, Quantity FROM Cart 
                WHERE CustomerID = @CustomerID AND ProductID = @ProductID";

            var checkParams = new Dictionary<string, object>
            {
                { "@CustomerID", request.CustomerID },
                { "@ProductID", request.ProductID }
            };

            var existingItem = await _databaseService.ExecuteQueryAsync(checkQuery, checkParams);

            if (existingItem.Rows.Count > 0)
            {
                // Update existing item quantity
                var cartID = Convert.ToInt32(existingItem.Rows[0]["CartID"]);
                var currentQuantity = Convert.ToInt32(existingItem.Rows[0]["Quantity"]);
                var newQuantity = currentQuantity + request.Quantity;

                var updateQuery = "UPDATE Cart SET Quantity = @Quantity WHERE CartID = @CartID";
                var updateParams = new Dictionary<string, object>
                {
                    { "@Quantity", newQuantity },
                    { "@CartID", cartID }
                };

                var result = await _databaseService.ExecuteNonQueryAsync(updateQuery, updateParams);
                return result > 0;
            }
            else
            {
                // Add new item to cart
                var insertQuery = @"
                    INSERT INTO Cart (CustomerID, ProductID, Quantity, CreatedDate)
                    VALUES (@CustomerID, @ProductID, @Quantity, GETDATE())";

                var insertParams = new Dictionary<string, object>
                {
                    { "@CustomerID", request.CustomerID },
                    { "@ProductID", request.ProductID },
                    { "@Quantity", request.Quantity }
                };

                var result = await _databaseService.ExecuteNonQueryAsync(insertQuery, insertParams);
                return result > 0;
            }
        }

        public async Task<List<CartItem>> GetCustomerCartAsync(int customerID)
        {
            var query = @"
                SELECT c.CartID, c.ProductID, c.Quantity, c.CreatedDate,
                       p.ProductName, p.Description, p.BasePrice, p.ImageURL
                FROM Cart c
                INNER JOIN Products p ON c.ProductID = p.ProductID
                WHERE c.CustomerID = @CustomerID
                ORDER BY c.CreatedDate DESC";

            var parameters = new Dictionary<string, object>
            {
                { "@CustomerID", customerID }
            };

            var result = await _databaseService.ExecuteQueryAsync(query, parameters);
            var cartItems = new List<CartItem>();

            foreach (DataRow row in result.Rows)
            {
                cartItems.Add(new CartItem
                {
                    CartID = Convert.ToInt32(row["CartID"]),
                    ProductID = Convert.ToInt32(row["ProductID"]),
                    Quantity = Convert.ToInt32(row["Quantity"]),
                    CreatedDate = Convert.ToDateTime(row["CreatedDate"]),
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

            return cartItems;
        }

        public async Task<bool> UpdateCartItemAsync(UpdateCartRequest request)
        {
            if (request.Quantity <= 0)
            {
                // Remove item from cart
                var deleteQuery = "DELETE FROM Cart WHERE CartID = @CartID";
                var deleteParams = new Dictionary<string, object> { { "@CartID", request.CartID } };
                var result = await _databaseService.ExecuteNonQueryAsync(deleteQuery, deleteParams);
                return result > 0;
            }
            else
            {
                // Update quantity
                var updateQuery = "UPDATE Cart SET Quantity = @Quantity WHERE CartID = @CartID";
                var updateParams = new Dictionary<string, object>
                {
                    { "@Quantity", request.Quantity },
                    { "@CartID", request.CartID }
                };

                var result = await _databaseService.ExecuteNonQueryAsync(updateQuery, updateParams);
                return result > 0;
            }
        }

        public async Task<bool> RemoveFromCartAsync(int cartID)
        {
            var query = "DELETE FROM Cart WHERE CartID = @CartID";
            var parameters = new Dictionary<string, object> { { "@CartID", cartID } };
            var result = await _databaseService.ExecuteNonQueryAsync(query, parameters);
            return result > 0;
        }

        public async Task<bool> ClearCustomerCartAsync(int customerID)
        {
            var query = "DELETE FROM Cart WHERE CustomerID = @CustomerID";
            var parameters = new Dictionary<string, object> { { "@CustomerID", customerID } };
            var result = await _databaseService.ExecuteNonQueryAsync(query, parameters);
            return result > 0;
        }
    }
} 