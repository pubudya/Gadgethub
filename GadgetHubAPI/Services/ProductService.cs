using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using GadgetHubAPI.Data;
using GadgetHubAPI.Models;

namespace GadgetHubAPI.Services
{
    public class ProductService
    {
        private readonly DatabaseService _databaseService;

        public ProductService(DatabaseService databaseService)
        {
            _databaseService = databaseService;
        }

        public async Task<List<Product>> GetAllProductsAsync()
        {
            try
            {
                var query = @"
                    SELECT ProductId as ProductID, ProductName, Description, Category, Brand, Model, 
                           BasePrice, ImageURL, IsActive, CreatedAt as CreatedDate
                    FROM Products 
                    WHERE IsActive = 1 
                    ORDER BY ProductName";

                var dataTable = await _databaseService.ExecuteQueryAsync(query);
                var products = new List<Product>();

                foreach (DataRow row in dataTable.Rows)
                {
                    products.Add(new Product
                    {
                        ProductID = Convert.ToInt32(row["ProductID"]),
                        ProductName = row["ProductName"].ToString() ?? string.Empty,
                        Description = row["Description"].ToString() ?? string.Empty,
                        Category = row["Category"].ToString() ?? string.Empty,
                        Brand = row["Brand"].ToString() ?? string.Empty,
                        Model = row["Model"].ToString() ?? string.Empty,
                        BasePrice = Convert.ToDecimal(row["BasePrice"]),
                        ImageURL = row["ImageURL"]?.ToString(),
                        IsActive = Convert.ToBoolean(row["IsActive"]),
                        CreatedDate = Convert.ToDateTime(row["CreatedDate"])
                    });
                }

                return products;
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to get products: {ex.Message}");
            }
        }

        public async Task<Product?> GetProductByIdAsync(int productId)
        {
            try
            {
                var query = @"
                    SELECT ProductId as ProductID, ProductName, Description, Category, Brand, Model, 
                           BasePrice, ImageURL, IsActive, CreatedAt as CreatedDate
                    FROM Products 
                    WHERE ProductId = @ProductID AND IsActive = 1";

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
                    ImageURL = row["ImageURL"]?.ToString(),
                    IsActive = Convert.ToBoolean(row["IsActive"]),
                    CreatedDate = Convert.ToDateTime(row["CreatedDate"])
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to get product: {ex.Message}");
            }
        }

        public async Task<List<Product>> GetProductsByCategoryAsync(string category)
        {
            try
            {
                var query = @"
                    SELECT ProductId as ProductID, ProductName, Description, Category, Brand, Model, 
                           BasePrice, ImageURL, IsActive, CreatedAt as CreatedDate
                    FROM Products 
                    WHERE Category = @Category AND IsActive = 1 
                    ORDER BY ProductName";

                var parameters = new Dictionary<string, object>
                {
                    { "@Category", category }
                };

                var dataTable = await _databaseService.ExecuteQueryAsync(query, parameters);
                var products = new List<Product>();

                foreach (DataRow row in dataTable.Rows)
                {
                    products.Add(new Product
                    {
                        ProductID = Convert.ToInt32(row["ProductID"]),
                        ProductName = row["ProductName"].ToString() ?? string.Empty,
                        Description = row["Description"].ToString() ?? string.Empty,
                        Category = row["Category"].ToString() ?? string.Empty,
                        Brand = row["Brand"].ToString() ?? string.Empty,
                        Model = row["Model"].ToString() ?? string.Empty,
                        BasePrice = Convert.ToDecimal(row["BasePrice"]),
                        ImageURL = row["ImageURL"]?.ToString(),
                        IsActive = Convert.ToBoolean(row["IsActive"]),
                        CreatedDate = Convert.ToDateTime(row["CreatedDate"])
                    });
                }

                return products;
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to get products by category: {ex.Message}");
            }
        }

        public async Task<List<Product>> SearchProductsAsync(string searchQuery)
        {
            try
            {
                var query = @"
                    SELECT ProductID, ProductName, Description, Category, Brand, Model, 
                           BasePrice, ImageURL, IsActive, CreatedDate
                    FROM Products 
                    WHERE (ProductName LIKE @SearchQuery OR Description LIKE @SearchQuery OR 
                           Category LIKE @SearchQuery OR Brand LIKE @SearchQuery OR Model LIKE @SearchQuery)
                           AND IsActive = 1 
                    ORDER BY ProductName";

                var parameters = new Dictionary<string, object>
                {
                    { "@SearchQuery", $"%{searchQuery}%" }
                };

                var dataTable = await _databaseService.ExecuteQueryAsync(query, parameters);
                var products = new List<Product>();

                foreach (DataRow row in dataTable.Rows)
                {
                    products.Add(new Product
                    {
                        ProductID = Convert.ToInt32(row["ProductID"]),
                        ProductName = row["ProductName"].ToString() ?? string.Empty,
                        Description = row["Description"].ToString() ?? string.Empty,
                        Category = row["Category"].ToString() ?? string.Empty,
                        Brand = row["Brand"].ToString() ?? string.Empty,
                        Model = row["Model"].ToString() ?? string.Empty,
                        BasePrice = Convert.ToDecimal(row["BasePrice"]),
                        ImageURL = row["ImageURL"]?.ToString(),
                        IsActive = Convert.ToBoolean(row["IsActive"]),
                        CreatedDate = Convert.ToDateTime(row["CreatedDate"])
                    });
                }

                return products;
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to search products: {ex.Message}");
            }
        }

        public async Task<Product> CreateProductAsync(CreateProductRequest request, string? imageUrl = null)
        {
            try
            {
                var query = @"
                    INSERT INTO Products (ProductName, Description, Category, Brand, Model, BasePrice, ImageURL, IsActive, CreatedDate)
                    VALUES (@ProductName, @Description, @Category, @Brand, @Model, @BasePrice, @ImageURL, @IsActive, @CreatedDate);
                    SELECT SCOPE_IDENTITY();";

                var parameters = new Dictionary<string, object>
                {
                    { "@ProductName", request.ProductName },
                    { "@Description", request.Description ?? "" },
                    { "@Category", request.Category ?? "" },
                    { "@Brand", request.Brand ?? "" },
                    { "@Model", request.Model ?? "" },
                    { "@BasePrice", request.BasePrice },
                    { "@ImageURL", imageUrl ?? "" },
                    { "@IsActive", request.IsActive },
                    { "@CreatedDate", DateTime.Now }
                };

                var result = await _databaseService.ExecuteScalarAsync(query, parameters);
                var productId = Convert.ToInt32(result);

                return new Product
                {
                    ProductID = productId,
                    ProductName = request.ProductName,
                    Description = request.Description,
                    Category = request.Category,
                    Brand = request.Brand,
                    Model = request.Model,
                    BasePrice = request.BasePrice,
                    ImageURL = imageUrl,
                    IsActive = request.IsActive,
                    CreatedDate = DateTime.Now
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to create product: {ex.Message}");
            }
        }

        public async Task<Product?> UpdateProductAsync(int productId, UpdateProductRequest request, string? imageUrl = null)
        {
            try
            {
                // First check if product exists
                var existingProduct = await GetProductByIdAsync(productId);
                if (existingProduct == null)
                    return null;

                var updateFields = new List<string>();
                var parameters = new Dictionary<string, object>
                {
                    { "@ProductID", productId }
                };

                if (request.ProductName != null)
                {
                    updateFields.Add("ProductName = @ProductName");
                    parameters["@ProductName"] = request.ProductName;
                }

                if (request.Description != null)
                {
                    updateFields.Add("Description = @Description");
                    parameters["@Description"] = request.Description;
                }

                if (request.Category != null)
                {
                    updateFields.Add("Category = @Category");
                    parameters["@Category"] = request.Category;
                }

                if (request.Brand != null)
                {
                    updateFields.Add("Brand = @Brand");
                    parameters["@Brand"] = request.Brand;
                }

                if (request.Model != null)
                {
                    updateFields.Add("Model = @Model");
                    parameters["@Model"] = request.Model;
                }

                if (request.BasePrice.HasValue)
                {
                    updateFields.Add("BasePrice = @BasePrice");
                    parameters["@BasePrice"] = request.BasePrice.Value;
                }

                if (imageUrl != null)
                {
                    updateFields.Add("ImageURL = @ImageURL");
                    parameters["@ImageURL"] = imageUrl;
                }

                if (request.IsActive.HasValue)
                {
                    updateFields.Add("IsActive = @IsActive");
                    parameters["@IsActive"] = request.IsActive.Value;
                }

                if (updateFields.Count == 0)
                    return existingProduct; // No changes

                var query = $"UPDATE Products SET {string.Join(", ", updateFields)} WHERE ProductID = @ProductID";

                await _databaseService.ExecuteNonQueryAsync(query, parameters);

                // Return updated product
                return await GetProductByIdAsync(productId);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to update product: {ex.Message}");
            }
        }

        public async Task<bool> DeleteProductAsync(int productId)
        {
            try
            {
                var query = "UPDATE Products SET IsActive = 0 WHERE ProductID = @ProductID";

                var parameters = new Dictionary<string, object>
                {
                    { "@ProductID", productId }
                };

                var rowsAffected = await _databaseService.ExecuteNonQueryAsync(query, parameters);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to delete product: {ex.Message}");
            }
        }

        public async Task<bool> HardDeleteProductAsync(int productId)
        {
            try
            {
                var query = "DELETE FROM Products WHERE ProductID = @ProductID";

                var parameters = new Dictionary<string, object>
                {
                    { "@ProductID", productId }
                };

                var rowsAffected = await _databaseService.ExecuteNonQueryAsync(query, parameters);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to hard delete product: {ex.Message}");
            }
        }
    }
} 