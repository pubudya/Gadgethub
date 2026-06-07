using System.ComponentModel.DataAnnotations;

namespace GadgetHubAPI.Models
{
    public class Order
    {
        public int OrderID { get; set; }
        public int QuotationID { get; set; }
        public int CustomerID { get; set; }
        public int DistributorID { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public string Status { get; set; } = "Pending"; // Pending, Confirmed, Cancelled, Delivered
        public decimal? TotalAmount { get; set; }
        public DateTime? EstimatedDeliveryDate { get; set; }
        public DateTime? ActualDeliveryDate { get; set; }
        public string? OrderNumber { get; set; }
        
        // Navigation properties
        public Customer? Customer { get; set; }
        public Distributor? Distributor { get; set; }
        public Quotation? Quotation { get; set; }
        public List<OrderItem>? OrderItems { get; set; }
    }

    public class OrderItem
    {
        public int OrderItemID { get; set; }
        public int OrderID { get; set; }
        public int ProductID { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
        
        // Navigation properties
        public Product? Product { get; set; }
    }

    public class CreateOrderRequest
    {
        public int QuotationID { get; set; }
        public int CustomerID { get; set; }
        public int DistributorID { get; set; }
        public List<OrderItemRequest> Items { get; set; } = new();
    }

    public class OrderItemRequest
    {
        public int ProductID { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }

    public class UpdateOrderStatusRequest
    {
        public int OrderID { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? OrderNumber { get; set; }
    }

    public class OrderSummary
    {
        public int OrderID { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public DateTime? EstimatedDeliveryDate { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string DistributorName { get; set; } = string.Empty;
        public int ItemCount { get; set; }
    }
} 