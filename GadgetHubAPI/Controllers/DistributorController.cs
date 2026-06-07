using Microsoft.AspNetCore.Mvc;
using GadgetHubAPI.Services;
using GadgetHubAPI.Models;

namespace GadgetHubAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DistributorController : ControllerBase
    {
        private readonly DistributorService _distributorService;
        private readonly QuotationService _quotationService;
        private readonly OrderService _orderService;

        public DistributorController(DistributorService distributorService, QuotationService quotationService, OrderService orderService)
        {
            _distributorService = distributorService;
            _quotationService = quotationService;
            _orderService = orderService;
        }

        [HttpGet("{distributorId}")]
        public async Task<IActionResult> GetDistributor(int distributorId)
        {
            try
            {
                var distributor = await _distributorService.GetDistributorByIdAsync(distributorId);
                if (distributor != null)
                {
                    return Ok(new
                    {
                        success = true,
                        distributor = new
                        {
                            distributor.DistributorID,
                            distributor.DistributorName,
                            distributor.Email,
                            distributor.Phone,
                            distributor.Address,
                            distributor.ContactPerson
                        }
                    });
                }

                return NotFound(new { success = false, message = "Distributor not found" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpGet("{distributorId}/quotations")]
        public async Task<IActionResult> GetDistributorQuotations(int distributorId)
        {
            try
            {
                var quotations = await _quotationService.GetDistributorQuotationsAsync(distributorId);
                return Ok(new { success = true, quotations });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpGet("{distributorId}/orders")]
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

        [HttpPost("quotation/respond")]
        public async Task<IActionResult> RespondToQuotation([FromBody] DistributorQuotationRequest request)
        {
            try
            {
                var success = await _quotationService.SubmitDistributorQuotationAsync(request);
                if (success)
                {
                    return Ok(new { success = true, message = "Quotation response submitted successfully" });
                }

                return BadRequest(new { success = false, message = "Failed to submit quotation response" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpPut("order/{orderId}/status")]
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
    }
} 