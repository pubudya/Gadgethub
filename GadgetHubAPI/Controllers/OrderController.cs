using Microsoft.AspNetCore.Mvc;
using GadgetHubAPI.Services;
using GadgetHubAPI.Models;

namespace GadgetHubAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly OrderService _orderService;
        private readonly QuotationService _quotationService;

        public OrderController(OrderService orderService, QuotationService quotationService)
        {
            _orderService = orderService;
            _quotationService = quotationService;
        }

        [HttpGet("customer/{customerId}")]
        public async Task<IActionResult> GetCustomerOrders(int customerId)
        {
            try
            {
                var orders = await _orderService.GetCustomerOrdersAsync(customerId);
                return Ok(new { success = true, orders });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpGet("{orderId}")]
        public async Task<IActionResult> GetOrder(int orderId)
        {
            try
            {
                var order = await _orderService.GetOrderByIdAsync(orderId);
                if (order != null)
                {
                    return Ok(new { success = true, order });
                }

                return NotFound(new { success = false, message = "Order not found" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request)
        {
            try
            {
                var orderId = await _orderService.CreateOrderAsync(request);
                if (orderId > 0)
                {
                    return Ok(new { success = true, message = "Order created successfully", orderId });
                }

                return BadRequest(new { success = false, message = "Failed to create order" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpPost("quotation/{quotationId}/confirm")]
        public async Task<IActionResult> ConfirmQuotation(int quotationId, [FromBody] ConfirmQuotationRequest request)
        {
            try
            {
                // Since ConfirmQuotationAsync doesn't exist, we'll need to implement this logic
                // For now, let's create a simple order from the quotation
                var quotation = await _quotationService.GetQuotationByIdAsync(quotationId);
                if (quotation == null)
                {
                    return BadRequest(new { success = false, message = "Quotation not found" });
                }

                var createOrderRequest = new CreateOrderRequest
                {
                    QuotationID = quotationId,
                    CustomerID = quotation.CustomerID,
                    DistributorID = request.DistributorID,
                    Items = new List<OrderItemRequest>()
                };

                var orderId = await _orderService.CreateOrderAsync(createOrderRequest);
                if (orderId > 0)
                {
                    return Ok(new { success = true, message = "Quotation confirmed and order created", orderId });
                }

                return BadRequest(new { success = false, message = "Failed to confirm quotation" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpPut("{orderId}/status")]
        public async Task<IActionResult> UpdateOrderStatus(int orderId, [FromBody] OrderStatusUpdateRequest request)
        {
            try
            {
                var updateRequest = new UpdateOrderStatusRequest
                {
                    OrderID = orderId,
                    Status = request.Status
                };
                
                var success = await _orderService.UpdateOrderStatusAsync(updateRequest);
                if (success)
                {
                    return Ok(new { success = true, message = "Order status updated successfully" });
                }

                return BadRequest(new { success = false, message = "Failed to update order status" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpGet("distributor/{distributorId}")]
        public async Task<IActionResult> GetDistributorOrders(int distributorId)
        {
            try
            {
                var orders = await _orderService.GetDistributorOrdersAsync(distributorId);
                return Ok(new { success = true, orders });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpGet("{orderId}/items")]
        public async Task<IActionResult> GetOrderItems(int orderId)
        {
            try
            {
                var items = await _orderService.GetOrderItemsAsync(orderId);
                return Ok(new { success = true, items });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpPut("status")]
        public async Task<IActionResult> UpdateOrderStatus([FromBody] UpdateOrderStatusRequest request)
        {
            try
            {
                var success = await _orderService.UpdateOrderStatusAsync(request);
                if (success)
                {
                    return Ok(new { success = true, message = "Order status updated successfully" });
                }

                return BadRequest(new { success = false, message = "Failed to update order status" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpDelete("{orderId}")]
        public async Task<IActionResult> CancelOrder(int orderId)
        {
            try
            {
                var updateRequest = new UpdateOrderStatusRequest
                {
                    OrderID = orderId,
                    Status = "Cancelled"
                };
                
                var success = await _orderService.UpdateOrderStatusAsync(updateRequest);
                if (success)
                {
                    return Ok(new { success = true, message = "Order cancelled successfully" });
                }

                return BadRequest(new { success = false, message = "Failed to cancel order" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
    }

    public class ConfirmQuotationRequest
    {
        public int DistributorID { get; set; }
    }
} 