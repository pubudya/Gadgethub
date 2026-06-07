using System.ComponentModel.DataAnnotations;

namespace GadgetHubAPI.Models
{
    public class Cart
    {
        public int CartID { get; set; }
        public int CustomerID { get; set; }
        public int ProductID { get; set; }
        public int Quantity { get; set; } = 1;
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        
        // Navigation properties
        public Customer? Customer { get; set; }
        public Product? Product { get; set; }
    }

    public class CartItem
    {
        public int CartID { get; set; }
        public int CustomerID { get; set; }
        public int ProductID { get; set; }
        public int Quantity { get; set; }
        public DateTime CreatedDate { get; set; }
        public Product? Product { get; set; }
        public decimal TotalPrice => Product?.BasePrice * Quantity ?? 0;
    }

    public class AddToCartRequest
    {
        public int CustomerID { get; set; }
        public int ProductID { get; set; }
        public int Quantity { get; set; } = 1;
    }

    public class UpdateCartRequest
    {
        public int CartID { get; set; }
        public int Quantity { get; set; }
    }
} 