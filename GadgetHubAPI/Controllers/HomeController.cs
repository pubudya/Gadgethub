using Microsoft.AspNetCore.Mvc;

namespace GadgetHubAPI.Controllers
{
    public class HomeController : Controller
    {
        [HttpGet("/")]
        public IActionResult Index()
        {
            return Content(@"
<!DOCTYPE html>
<html lang=""en"">
<head>
    <meta charset=""utf-8"" />
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"" />
    <title>GadgetHub API</title>
    <style>
        body {
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            margin: 0;
            padding: 0;
            background-color: #f5f5f5;
        }
        .header {
            background-color: #333;
            color: white;
            padding: 1rem 2rem;
            display: flex;
            justify-content: space-between;
            align-items: center;
        }
        .header h1 {
            margin: 0;
            font-size: 1.5rem;
        }
        .nav-links {
            display: flex;
            gap: 2rem;
        }
        .nav-links a {
            color: white;
            text-decoration: none;
            padding: 0.5rem 1rem;
            border-radius: 4px;
            transition: background-color 0.3s;
        }
        .nav-links a:hover {
            background-color: #555;
        }
        .hero {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            text-align: center;
            padding: 4rem 2rem;
        }
        .hero h2 {
            font-size: 3rem;
            margin-bottom: 1rem;
        }
        .hero p {
            font-size: 1.2rem;
            margin-bottom: 2rem;
            max-width: 600px;
            margin-left: auto;
            margin-right: auto;
        }
        .btn {
            display: inline-block;
            padding: 0.75rem 1.5rem;
            background-color: #007bff;
            color: white;
            text-decoration: none;
            border-radius: 4px;
            transition: background-color 0.3s;
        }
        .btn:hover {
            background-color: #0056b3;
        }
        .btn-secondary {
            background-color: white;
            color: #333;
            border: 1px solid #ddd;
        }
        .btn-secondary:hover {
            background-color: #f8f9fa;
        }
        .content {
            padding: 3rem 2rem;
            max-width: 1200px;
            margin: 0 auto;
        }
        .columns {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(300px, 1fr));
            gap: 2rem;
            margin-top: 2rem;
        }
        .column {
            background: white;
            padding: 2rem;
            border-radius: 8px;
            box-shadow: 0 2px 4px rgba(0,0,0,0.1);
        }
        .column h3 {
            color: #333;
            margin-bottom: 1rem;
        }
        .column p {
            color: #666;
            line-height: 1.6;
        }
        .status {
            background: #28a745;
            color: white;
            padding: 0.5rem 1rem;
            border-radius: 4px;
            display: inline-block;
            margin-bottom: 1rem;
        }
    </style>
</head>
<body>
    <div class=""header"">
        <h1>🚀 GadgetHub API</h1>
        <div class=""nav-links"">
            <a href=""#overview"">Overview</a>
            <a href=""#endpoints"">Endpoints</a>
            <a href=""#status"">Status</a>
        </div>
    </div>
    
    <div class=""hero"">
        <h2>Welcome to GadgetHub API</h2>
        <p>Your comprehensive solution for gadget marketplace management. Connect, manage, and scale your gadget business with our powerful REST API.</p>
        <a href=""#endpoints"" class=""btn"">Explore Endpoints</a>
        <a href=""#docs"" class=""btn btn-secondary"">View Documentation</a>
    </div>
    
    <div class=""content"">
        <div class=""status"">✅ API is running successfully</div>
        
        <div class=""columns"">
            <div class=""column"">
                <h3>🔐 Authentication</h3>
                <p>Secure customer and distributor authentication with JWT tokens and role-based access control.</p>
            </div>
            <div class=""column"">
                <h3>🛒 Shopping Cart</h3>
                <p>Complete cart management with add, update, remove, and checkout functionality.</p>
            </div>
            <div class=""column"">
                <h3>📦 Product Management</h3>
                <p>Comprehensive product catalog with categories, search, and inventory tracking.</p>
            </div>
            <div class=""column"">
                <h3>📋 Order Processing</h3>
                <p>End-to-end order management from quotation to delivery with status tracking.</p>
            </div>
            <div class=""column"">
                <h3>🔔 Notifications</h3>
                <p>Real-time notifications for order updates, price changes, and system alerts.</p>
            </div>
            <div class=""column"">
                <h3>📊 Analytics</h3>
                <p>Business intelligence with sales reports, customer analytics, and performance metrics.</p>
            </div>
        </div>
        
        <div id=""endpoints"">
            <h2>API Endpoints</h2>
            <p>Our API provides comprehensive endpoints for managing products, customers, distributors, orders, quotations, and shopping carts. All endpoints are RESTful and return JSON responses.</p>
            
            <h3>Authentication Endpoints</h3>
            <ul>
                <li><strong>POST /api/auth/customer/login</strong> - Customer login</li>
                <li><strong>POST /api/auth/customer/register</strong> - Customer registration</li>
                <li><strong>POST /api/auth/distributor/login</strong> - Distributor login</li>
            </ul>
            
            <h3>Customer Endpoints</h3>
            <ul>
                <li><strong>GET /api/customer/{id}</strong> - Get customer details</li>
                <li><strong>GET /api/customer/{id}/cart</strong> - Get customer cart</li>
                <li><strong>GET /api/customer/{id}/orders</strong> - Get customer orders</li>
                <li><strong>GET /api/customer/{id}/notifications</strong> - Get customer notifications</li>
            </ul>
            
            <h3>Product Endpoints</h3>
            <ul>
                <li><strong>GET /api/products</strong> - Get all products</li>
                <li><strong>GET /api/products/{id}</strong> - Get product by ID</li>
                <li><strong>GET /api/products/category/{category}</strong> - Get products by category</li>
                <li><strong>GET /api/products/search?query={query}</strong> - Search products</li>
            </ul>
            
            <h3>Cart Endpoints</h3>
            <ul>
                <li><strong>GET /api/cart/{customerId}</strong> - Get customer cart</li>
                <li><strong>POST /api/cart/add</strong> - Add item to cart</li>
                <li><strong>PUT /api/cart/update</strong> - Update cart item</li>
                <li><strong>DELETE /api/cart/remove/{customerId}/{productId}</strong> - Remove item from cart</li>
                <li><strong>DELETE /api/cart/clear/{customerId}</strong> - Clear customer cart</li>
            </ul>
        </div>
    </div>
</body>
</html>");
        }

        [HttpGet("/api/test")]
        public IActionResult Test()
        {
            return Ok(new { 
                message = "API is working!", 
                timestamp = DateTime.UtcNow,
                status = "success"
            });
        }
    }
} 