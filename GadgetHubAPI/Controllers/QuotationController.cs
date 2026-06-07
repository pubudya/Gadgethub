using Microsoft.AspNetCore.Mvc;
using GadgetHubAPI.Services;
using GadgetHubAPI.Models;

namespace GadgetHubAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class QuotationController : ControllerBase
    {
        private readonly QuotationService _quotationService;
        private readonly CustomerService _customerService;
        private readonly DistributorService _distributorService;

        public QuotationController(QuotationService quotationService, CustomerService customerService, DistributorService distributorService)
        {
            _quotationService = quotationService;
            _customerService = customerService;
            _distributorService = distributorService;
        }

        [HttpPost("create-from-cart")]
        public async Task<IActionResult> CreateQuotationFromCart([FromBody] int customerID)
        {
            try
            {
                var quotationID = await _quotationService.CreateQuotationFromCartAsync(customerID);
                return Ok(new
                {
                    success = true,
                    message = "Quotation created successfully",
                    quotationID = quotationID
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while creating quotation",
                    error = ex.Message
                });
            }
        }

        [HttpGet("items/{quotationID}")]
        public async Task<IActionResult> GetQuotationItems(int quotationID)
        {
            try
            {
                var items = await _quotationService.GetQuotationItemsAsync(quotationID);
                return Ok(new
                {
                    success = true,
                    items = items
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while retrieving quotation items",
                    error = ex.Message
                });
            }
        }

        [HttpPost("distributor/submit")]
        public async Task<IActionResult> SubmitDistributorQuotation([FromBody] DistributorQuotationRequest request)
        {
            try
            {
                var success = await _quotationService.SubmitDistributorQuotationAsync(request);
                if (success)
                {
                    return Ok(new
                    {
                        success = true,
                        message = "Quotation submitted successfully"
                    });
                }

                return BadRequest(new
                {
                    success = false,
                    message = "Failed to submit quotation"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while submitting quotation",
                    error = ex.Message
                });
            }
        }

        [HttpGet("distributor/{quotationID}")]
        public async Task<IActionResult> GetDistributorQuotations(int quotationID)
        {
            try
            {
                var quotations = await _quotationService.GetDistributorQuotationsAsync(quotationID);
                return Ok(new
                {
                    success = true,
                    quotations = quotations
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while retrieving distributor quotations",
                    error = ex.Message
                });
            }
        }

        [HttpGet("compare/{quotationID}")]
        public async Task<IActionResult> CompareQuotations(int quotationID)
        {
            try
            {
                var comparisonResults = await _quotationService.CompareQuotationsAsync(quotationID);
                return Ok(new
                {
                    success = true,
                    comparisonResults = comparisonResults
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while comparing quotations",
                    error = ex.Message
                });
            }
        }

        [HttpGet("pending/{distributorID}")]
        public async Task<IActionResult> GetPendingQuotationsForDistributor(int distributorID)
        {
            try
            {
                var quotations = await _distributorService.GetPendingQuotationsForDistributorAsync(distributorID);
                return Ok(new
                {
                    success = true,
                    quotations = quotations
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while retrieving pending quotations",
                    error = ex.Message
                });
            }
        }
    }
} 