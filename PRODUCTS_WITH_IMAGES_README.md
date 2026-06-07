# 🛍️ GadgetHub Products with Images

This document describes the new product management functionality with image uploads that has been added to the GadgetHub system.

## ✨ Features Added

### 1. **File Upload Service** (`FileUploadService.cs`)
- Handles image uploads for products
- Supports multiple image formats: JPG, JPEG, PNG, GIF, WEBP
- Maximum file size: 5MB
- Generates unique filenames to prevent conflicts
- Stores images in `wwwroot/images/products/` directory

### 2. **Enhanced Product Models**
- **`CreateProductRequest`**: DTO for creating new products
- **`UpdateProductRequest`**: DTO for updating existing products
- **`Product`**: Enhanced with image URL support

### 3. **New API Endpoints**

#### Create Product with Image
```
POST /api/products
Content-Type: multipart/form-data

Form data:
- Product details (JSON)
- image file (optional)
```

#### Update Product with Image
```
PUT /api/products/{id}
Content-Type: multipart/form-data

Form data:
- Product details (JSON)
- image file (optional)
```

#### Update Product Image Only
```
POST /api/products/{id}/image
Content-Type: multipart/form-data

Form data:
- image file (required)
```

#### Remove Product Image
```
DELETE /api/products/{id}/image
```

#### Delete Product (Soft Delete)
```
DELETE /api/products/{id}
```

#### Hard Delete Product
```
DELETE /api/products/{id}/hard
```

### 4. **Enhanced Product Service**
- `CreateProductAsync()`: Create new products with optional images
- `UpdateProductAsync()`: Update existing products with optional images
- `DeleteProductAsync()`: Soft delete (sets IsActive = false)
- `HardDeleteProductAsync()`: Permanently remove from database

## 🚀 Getting Started

### 1. **Database Setup**
Run the SQL script to update existing products with image URLs:
```sql
-- Run this script in your GadgetHubDB database
-- File: Database/Update_Products_With_Images.sql
```

### 2. **Image Directory Structure**
```
GadgetHubAPI/wwwroot/
└── images/
    └── products/
        ├── iphone15pro.jpg
        ├── samsung-galaxy-s24.jpg
        ├── macbook-pro-m3.jpg
        ├── dell-xps-13.jpg
        ├── ipad-air.jpg
        ├── samsung-galaxy-tab-s9.jpg
        ├── airpods-pro.jpg
        ├── sony-wh1000xm5.jpg
        ├── apple-watch-series9.jpg
        └── samsung-galaxy-watch6.jpg
```

### 3. **Test the Functionality**
Visit the test page: `http://localhost:5000/test-products.html`

## 📱 API Usage Examples

### Create a New Product with Image

```csharp
// Using HttpClient
using var formData = new MultipartFormDataContent();

// Add product details
formData.Add(new StringContent("Gaming Laptop"), "ProductName");
formData.Add(new StringContent("High-performance gaming laptop"), "Description");
formData.Add(new StringContent("Laptops"), "Category");
formData.Add(new StringContent("ASUS"), "Brand");
formData.Add(new StringContent("ROG Strix"), "Model");
formData.Add(new StringContent("1499.99"), "BasePrice");

// Add image file
if (imageFile != null)
{
    var imageContent = new StreamContent(imageFile.OpenReadStream());
    formData.Add(imageContent, "image", imageFile.FileName);
}

var response = await httpClient.PostAsync("/api/products", formData);
```

### Update Product Image Only

```csharp
using var formData = new MultipartFormDataContent();
var imageContent = new StreamContent(imageFile.OpenReadStream());
formData.Add(imageContent, "image", imageFile.FileName);

var response = await httpClient.PostAsync("/api/products/1/image", formData);
```

### Get All Products

```csharp
var response = await httpClient.GetAsync("/api/products");
var products = await response.Content.ReadFromJsonAsync<List<Product>>();
```

## 🔧 Configuration

### File Upload Settings
The `FileUploadService` is configured with:
- **Allowed Extensions**: `.jpg`, `.jpeg`, `.png`, `.gif`, `.webp`
- **Max File Size**: 5MB
- **Storage Path**: `wwwroot/images/products/`

### CORS Configuration
CORS is enabled to allow cross-origin requests for image uploads.

## 🗄️ Database Schema

The `Products` table already includes the `ImageURL` field:
```sql
CREATE TABLE Products (
    ProductID INT IDENTITY(1,1) PRIMARY KEY,
    ProductName NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500),
    Category NVARCHAR(50),
    Brand NVARCHAR(50),
    Model NVARCHAR(50),
    ImageURL NVARCHAR(255),  -- ← This field stores image URLs
    BasePrice DECIMAL(10,2),
    CreatedDate DATETIME DEFAULT GETDATE(),
    IsActive BIT DEFAULT 1
);
```

## 🧪 Testing

### 1. **Test Page**
- Visit: `http://localhost:5000/test-products.html`
- Shows all products with sample data
- Demonstrates the UI for products with images

### 2. **API Testing**
Use tools like Postman or curl to test the endpoints:

```bash
# Get all products
curl http://localhost:5000/api/products

# Create product with image
curl -X POST http://localhost:5000/api/products \
  -F "ProductName=Test Product" \
  -F "Description=Test Description" \
  -F "Category=Test" \
  -F "Brand=Test Brand" \
  -F "Model=Test Model" \
  -F "BasePrice=99.99" \
  -F "image=@/path/to/image.jpg"
```

## 🔒 Security Considerations

1. **File Validation**: Only allowed image types are accepted
2. **File Size Limits**: Maximum 5MB per image
3. **Unique Filenames**: Prevents filename conflicts
4. **Path Validation**: Images are stored in designated directory only

## 🚨 Error Handling

The API provides comprehensive error handling:
- **400 Bad Request**: Invalid file type, size, or product data
- **404 Not Found**: Product doesn't exist
- **500 Internal Server Error**: Server-side errors

## 📝 Future Enhancements

Potential improvements for the future:
1. **Image Resizing**: Automatically resize images to standard dimensions
2. **Thumbnail Generation**: Create smaller versions for listings
3. **Multiple Images**: Support for multiple images per product
4. **Image Compression**: Optimize image file sizes
5. **CDN Integration**: Store images on a content delivery network

## 🆘 Troubleshooting

### Common Issues

1. **Images not displaying**
   - Check if the `wwwroot/images/products/` directory exists
   - Verify image file permissions
   - Check browser console for 404 errors

2. **File upload fails**
   - Ensure file is under 5MB
   - Check file extension is supported
   - Verify form data is properly formatted

3. **Database connection issues**
   - Run the database update script
   - Check connection string in `appsettings.json`

### Debug Information
- Check API logs for detailed error messages
- Use browser developer tools to inspect network requests
- Verify file paths and permissions

## 📞 Support

If you encounter issues:
1. Check the API logs for error messages
2. Verify database connectivity
3. Test with the provided test page
4. Review the API endpoints documentation above

---

**Happy coding! 🎉** 