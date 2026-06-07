using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using GadgetHubAPI.Data;
using GadgetHubAPI.Models;

namespace GadgetHubAPI.Services
{
    public class CartService
    {
        private readonly DatabaseService _databaseService;

        public CartService(DatabaseService databaseService)
        {
            _databaseService = databaseService;
        }

        public async Task<List<CartItem>> GetCustomerCartAsync(int customerId)
        {
            try
            {
                var query = @"
                    SELECT c.CartID, c.CustomerID, c.ProductID, c.Quantity, c.CreatedDate,
                           p.ProductName, p.Description, p.Category, p.Brand, p.Model, 
                           p.BasePrice, p.ImageURL
                    FROM Cart c
                    INNER JOIN Products p ON c.ProductID = p.ProductID
                    WHERE c.CustomerID = @CustomerID
                    ORDER BY c.CreatedDate DESC";

                var parameters = new Dictionary<string, object>
                {
                    { "@CustomerID", customerId }
                };

                var dataTable = await _databaseService.ExecuteQueryAsync(query, parameters);
                var cartItems = new List<CartItem>();

                foreach (DataRow row in dataTable.Rows)
                {
                    cartItems.Add(new CartItem
                    {
                        CartID = Convert.ToInt32(row["CartID"]),
                        CustomerID = Convert.ToInt32(row["CustomerID"]),
                        ProductID = Convert.ToInt32(row["ProductID"]),
                        Quantity = Convert.ToInt32(row["Quantity"]),
                        CreatedDate = Convert.ToDateTime(row["CreatedDate"]),
                        Product = new Product
                        {
                            ProductID = Convert.ToInt32(row["ProductID"]),
                            ProductName = row["ProductName"].ToString() ?? string.Empty,
                            Description = row["Description"].ToString() ?? string.Empty,
                            Category = row["Category"].ToString() ?? string.Empty,
                            Brand = row["Brand"].ToString() ?? string.Empty,
                            Model = row["Model"].ToString() ?? string.Empty,
                            BasePrice = Convert.ToDecimal(row["BasePrice"]),
                            ImageURL = row["ImageURL"]?.ToString()
                        }
                    });
                }

                return cartItems;
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to get customer cart: {ex.Message}");
            }
        }

        public async Task<bool> AddToCartAsync(int customerId, int productId, int quantity)
        {
            try
            {
                // Check if item already exists in cart
                var existingItemQuery = @"
                    SELECT CartID, Quantity FROM Cart 
                    WHERE CustomerID = @CustomerID AND ProductID = @ProductID";

                var existingParameters = new Dictionary<string, object>
                {
                    { "@CustomerID", customerId },
                    { "@ProductID", productId }
                };

                var existingData = await _databaseService.ExecuteQueryAsync(existingItemQuery, existingParameters);

                if (existingData.Rows.Count > 0)
                {
                    // Update existing item quantity
                    var existingRow = existingData.Rows[0];
                    var cartId = Convert.ToInt32(existingRow["CartID"]);
                    var currentQuantity = Convert.ToInt32(existingRow["Quantity"]);
                    var newQuantity = currentQuantity + quantity;

                    var updateQuery = @"
                        UPDATE Cart 
                        SET Quantity = @Quantity 
                        WHERE CartID = @CartID";

                    var updateParameters = new Dictionary<string, object>
                    {
                        { "@Quantity", newQuantity },
                        { "@CartID", cartId }
                    };

                    await _databaseService.ExecuteNonQueryAsync(updateQuery, updateParameters);
                }
                else
                {
                    // Add new item to cart
                    var insertQuery = @"
                        INSERT INTO Cart (CustomerID, ProductID, Quantity, CreatedDate)
                        VALUES (@CustomerID, @ProductID, @Quantity, GETDATE())";

                    var insertParameters = new Dictionary<string, object>
                    {
                        { "@CustomerID", customerId },
                        { "@ProductID", productId },
                        { "@Quantity", quantity }
                    };

                    await _databaseService.ExecuteNonQueryAsync(insertQuery, insertParameters);
                }

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to add to cart: {ex.Message}");
            }
        }

        public async Task<bool> UpdateCartItemAsync(UpdateCartRequest request)
        {
            try
            {
                if (request.Quantity <= 0)
                {
                    // Remove item if quantity is 0 or negative
                    var query = "DELETE FROM Cart WHERE CartID = @CartID";
                    var parameters = new Dictionary<string, object> { { "@CartID", request.CartID } };
                    var deleteRowsAffected = await _databaseService.ExecuteNonQueryAsync(query, parameters);
                    return deleteRowsAffected > 0;
                }

                var updateQuery = @"
                    UPDATE Cart 
                    SET Quantity = @Quantity 
                    WHERE CartID = @CartID";

                var updateParameters = new Dictionary<string, object>
                {
                    { "@Quantity", request.Quantity },
                    { "@CartID", request.CartID }
                };

                var updateRowsAffected = await _databaseService.ExecuteNonQueryAsync(updateQuery, updateParameters);
                return updateRowsAffected > 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to update cart item: {ex.Message}");
            }
        }

        public async Task<bool> RemoveFromCartAsync(int customerId, int productId)
        {
            try
            {
                var query = @"
                    DELETE FROM Cart 
                    WHERE CustomerID = @CustomerID AND ProductID = @ProductID";

                var parameters = new Dictionary<string, object>
                {
                    { "@CustomerID", customerId },
                    { "@ProductID", productId }
                };

                var rowsAffected = await _databaseService.ExecuteNonQueryAsync(query, parameters);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to remove from cart: {ex.Message}");
            }
        }

        public async Task<bool> ClearCartAsync(int customerId)
        {
            try
            {
                var query = @"
                    DELETE FROM Cart 
                    WHERE CustomerID = @CustomerID";

                var parameters = new Dictionary<string, object>
                {
                    { "@CustomerID", customerId }
                };

                await _databaseService.ExecuteNonQueryAsync(query, parameters);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to clear cart: {ex.Message}");
            }
        }

        public async Task<int> GetCartItemCountAsync(int customerId)
        {
            try
            {
                var query = @"
                    SELECT COUNT(*) FROM Cart 
                    WHERE CustomerID = @CustomerID";

                var parameters = new Dictionary<string, object>
                {
                    { "@CustomerID", customerId }
                };

                var result = await _databaseService.ExecuteScalarAsync(query, parameters);
                return Convert.ToInt32(result);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to get cart item count: {ex.Message}");
            }
        }

        public async Task<Product?> GetProductInfoAsync(int productId)
        {
            try
            {
                var query = @"
                    SELECT ProductID, ProductName, Description, Category, Brand, Model, BasePrice, ImageURL
                    FROM Products 
                    WHERE ProductID = @ProductID";

                var parameters = new Dictionary<string, object>
                {
                    { "@ProductID", productId }
                };

                var dataTable = await _databaseService.ExecuteQueryAsync(query, parameters);
                
                if (dataTable.Rows.Count == 0)
                    return null;

                var row = dataTable.Rows[0];
                return new Product
                {
                    ProductID = Convert.ToInt32(row["ProductID"]),
                    ProductName = row["ProductName"].ToString() ?? string.Empty,
                    Description = row["Description"].ToString() ?? string.Empty,
                    Category = row["Category"].ToString() ?? string.Empty,
                    Brand = row["Brand"].ToString() ?? string.Empty,
                    Model = row["Model"].ToString() ?? string.Empty,
                    BasePrice = Convert.ToDecimal(row["BasePrice"]),
                    ImageURL = row["ImageURL"]?.ToString()
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to get product info: {ex.Message}");
            }
        }
    }
} 