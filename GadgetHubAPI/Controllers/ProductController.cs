using Microsoft.AspNetCore.Mvc;
using GadgetHubAPI.Services;
using GadgetHubAPI.Models;
using System.Threading.Tasks;

namespace GadgetHubAPI.Controllers
{
    [ApiController]
    [Route("api/products")]
    public class ProductController : ControllerBase
    {
        private readonly ProductService _productService;
        private readonly FileUploadService _fileUploadService;

        public ProductController(ProductService productService, FileUploadService fileUploadService)
        {
            _productService = productService;
            _fileUploadService = fileUploadService;
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            try
            {
                var products = await _productService.GetAllProductsAsync();
                return Ok(products);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProduct(int id)
        {
            try
            {
                var product = await _productService.GetProductByIdAsync(id);
                if (product == null)
                    return NotFound(new { error = "Product not found" });

                return Ok(product);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpGet("category/{category}")]
        public async Task<IActionResult> GetProductsByCategory(string category)
        {
            try
            {
                var products = await _productService.GetProductsByCategoryAsync(category);
                return Ok(products);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchProducts([FromQuery] string query)
        {
            try
            {
                var products = await _productService.SearchProductsAsync(query);
                return Ok(products);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromForm] CreateProductRequest request, IFormFile? image)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                string? imageUrl = null;
                if (image != null)
                {
                    imageUrl = await _fileUploadService.UploadProductImageAsync(image);
                }

                var product = await _productService.CreateProductAsync(request, imageUrl);
                return CreatedAtAction(nameof(GetProduct), new { id = product.ProductID }, product);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromForm] UpdateProductRequest request, IFormFile? image)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                string? imageUrl = null;
                if (image != null)
                {
                    imageUrl = await _fileUploadService.UploadProductImageAsync(image);
                }

                var updatedProduct = await _productService.UpdateProductAsync(id, request, imageUrl);
                if (updatedProduct == null)
                    return NotFound(new { error = "Product not found" });

                return Ok(updatedProduct);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            try
            {
                var success = await _productService.DeleteProductAsync(id);
                if (!success)
                    return NotFound(new { error = "Product not found" });

                return Ok(new { message = "Product deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpDelete("{id}/hard")]
        public async Task<IActionResult> HardDeleteProduct(int id)
        {
            try
            {
                var success = await _productService.HardDeleteProductAsync(id);
                if (!success)
                    return NotFound(new { error = "Product not found" });

                return Ok(new { message = "Product permanently deleted" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpPost("{id}/image")]
        public async Task<IActionResult> UpdateProductImage(int id, IFormFile image)
        {
            try
            {
                if (image == null)
                    return BadRequest(new { error = "Image file is required" });

                var imageUrl = await _fileUploadService.UploadProductImageAsync(image);
                var updatedProduct = await _productService.UpdateProductAsync(id, new UpdateProductRequest(), imageUrl);
                
                if (updatedProduct == null)
                    return NotFound(new { error = "Product not found" });

                return Ok(new { imageUrl = imageUrl });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpDelete("{id}/image")]
        public async Task<IActionResult> RemoveProductImage(int id)
        {
            try
            {
                var product = await _productService.GetProductByIdAsync(id);
                if (product == null)
                    return NotFound(new { error = "Product not found" });

                if (string.IsNullOrEmpty(product.ImageURL))
                    return BadRequest(new { error = "Product has no image to remove" });

                // Remove the image file
                _fileUploadService.DeleteProductImage(product.ImageURL);

                // Update the product to remove the image URL
                var updatedProduct = await _productService.UpdateProductAsync(id, new UpdateProductRequest(), "");
                
                return Ok(new { message = "Product image removed successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
} 