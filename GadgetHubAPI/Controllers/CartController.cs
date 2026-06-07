using Microsoft.AspNetCore.Mvc;
using GadgetHubAPI.Services;
using GadgetHubAPI.Models;
using System.Threading.Tasks;

namespace GadgetHubAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CartController : ControllerBase
    {
        private readonly CartService _cartService;

        public CartController(CartService cartService)
        {
            _cartService = cartService;
        }

        [HttpGet("{customerId}")]
        public async Task<IActionResult> GetCustomerCart(int customerId)
        {
            try
            {
                var cartItems = await _cartService.GetCustomerCartAsync(customerId);
                return Ok(cartItems);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddToCart([FromBody] AddToCartRequest request)
        {
            try
            {
                var result = await _cartService.AddToCartAsync(request.CustomerID, request.ProductID, request.Quantity);
                var cartItemCount = await _cartService.GetCartItemCountAsync(request.CustomerID);
                var productInfo = await _cartService.GetProductInfoAsync(request.ProductID);
                
                return Ok(new { 
                    success = true, 
                    message = "Item added to cart successfully",
                    cartItemCount = cartItemCount,
                    productName = productInfo?.ProductName ?? "Product",
                    quantity = request.Quantity
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateCartItem([FromBody] UpdateCartRequest request)
        {
            try
            {
                var result = await _cartService.UpdateCartItemAsync(request);
                return Ok(new { success = true, message = "Cart item updated successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpDelete("remove/{customerId}/{productId}")]
        public async Task<IActionResult> RemoveFromCart(int customerId, int productId)
        {
            try
            {
                var result = await _cartService.RemoveFromCartAsync(customerId, productId);
                return Ok(new { success = true, message = "Item removed from cart successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpDelete("clear/{customerId}")]
        public async Task<IActionResult> ClearCart(int customerId)
        {
            try
            {
                var result = await _cartService.ClearCartAsync(customerId);
                return Ok(new { success = true, message = "Cart cleared successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpGet("count/{customerId}")]
        public async Task<IActionResult> GetCartItemCount(int customerId)
        {
            try
            {
                var count = await _cartService.GetCartItemCountAsync(customerId);
                return Ok(new { count = count });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }


} 