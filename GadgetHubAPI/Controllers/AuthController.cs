using Microsoft.AspNetCore.Mvc;
using GadgetHubAPI.Services;
using GadgetHubAPI.Models;

namespace GadgetHubAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly CustomerService _customerService;
        private readonly DistributorService _distributorService;

        public AuthController(CustomerService customerService, DistributorService distributorService)
        {
            _customerService = customerService;
            _distributorService = distributorService;
        }

        [HttpPost("customer/login")]
        public async Task<IActionResult> CustomerLogin([FromBody] CustomerLoginRequest request)
        {
            try
            {
                var customer = await _customerService.AuthenticateCustomerAsync(request);
                if (customer != null)
                {
                    return Ok(new
                    {
                        success = true,
                        message = "Login successful",
                        customer = new
                        {
                            customer.CustomerID,
                            customer.FirstName,
                            customer.LastName,
                            customer.Email,
                            customer.Phone,
                            customer.Address
                        }
                    });
                }

                return Unauthorized(new
                {
                    success = false,
                    message = "Invalid email or password"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred during login",
                    error = ex.Message
                });
            }
        }

        [HttpPost("customer/register")]
        public async Task<IActionResult> CustomerRegister([FromBody] CustomerRegistrationRequest request)
        {
            try
            {
                var success = await _customerService.RegisterCustomerAsync(request);
                if (success)
                {
                    return Ok(new
                    {
                        success = true,
                        message = "Registration successful"
                    });
                }

                return BadRequest(new
                {
                    success = false,
                    message = "Email already exists"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred during registration",
                    error = ex.Message
                });
            }
        }

        [HttpPost("distributor/login")]
        public async Task<IActionResult> DistributorLogin([FromBody] DistributorLoginRequest request)
        {
            try
            {
                var distributor = await _distributorService.AuthenticateDistributorAsync(request);
                if (distributor != null)
                {
                    return Ok(new
                    {
                        success = true,
                        message = "Login successful",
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

                return Unauthorized(new
                {
                    success = false,
                    message = "Invalid email or password"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred during login",
                    error = ex.Message
                });
            }
        }
    }
} 