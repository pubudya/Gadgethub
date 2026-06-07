using Microsoft.AspNetCore.Mvc;
using GadgetHubAPI.Services;
using GadgetHubAPI.Models;
using System.Threading.Tasks;

namespace GadgetHubAPI.Controllers
{
    [ApiController]
    [Route("api/customer")]
    public class CustomerController : ControllerBase
    {
        private readonly CustomerService _customerService;
        private readonly CartService _cartService;
        private readonly OrderService _orderService;
        private readonly NotificationService _notificationService;

        public CustomerController(
            CustomerService customerService, 
            CartService cartService, 
            OrderService orderService, 
            NotificationService notificationService)
        {
            _customerService = customerService;
            _cartService = cartService;
            _orderService = orderService;
            _notificationService = notificationService;
        }

        [HttpGet("{customerId}")]
        public async Task<IActionResult> GetCustomer(int customerId)
        {
            try
            {
                var customer = await _customerService.GetCustomerByIdAsync(customerId);
                if (customer == null)
                    return NotFound(new { error = "Customer not found" });

                return Ok(new
                {
                    CustomerID = customer.CustomerID,
                    Name = $"{customer.FirstName} {customer.LastName}",
                    FirstName = customer.FirstName,
                    LastName = customer.LastName,
                    Email = customer.Email,
                    Phone = customer.Phone,
                    Address = customer.Address
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpGet("{customerId}/cart")]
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

        [HttpGet("{customerId}/orders")]
        public async Task<IActionResult> GetCustomerOrders(int customerId)
        {
            try
            {
                var orders = await _orderService.GetCustomerOrdersAsync(customerId);
                return Ok(orders);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpGet("{customerId}/notifications")]
        public async Task<IActionResult> GetCustomerNotifications(int customerId)
        {
            try
            {
                var notifications = await _notificationService.GetCustomerNotificationsAsync(customerId);
                return Ok(notifications);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
} 