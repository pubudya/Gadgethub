using System.ComponentModel.DataAnnotations;

namespace GadgetHubAPI.Models
{
    public class Quotation
    {
        public int QuotationID { get; set; }
        public int CustomerID { get; set; }
        public DateTime QuotationDate { get; set; } = DateTime.Now;
        public string Status { get; set; } = "Pending"; // Pending, Completed, Cancelled
        public decimal? TotalAmount { get; set; }
        
        // Navigation properties
        public Customer? Customer { get; set; }
        public List<QuotationItem>? QuotationItems { get; set; }
        public List<DistributorQuotation>? DistributorQuotations { get; set; }
    }

    public class QuotationItem
    {
        public int QuotationItemID { get; set; }
        public int QuotationID { get; set; }
        public int ProductID { get; set; }
        public int Quantity { get; set; }
        
        // Navigation properties
        public Product? Product { get; set; }
    }

    public class DistributorQuotation
    {
        public int DistributorQuotationID { get; set; }
        public int QuotationID { get; set; }
        public int DistributorID { get; set; }
        public int ProductID { get; set; }
        public decimal Price { get; set; }
        public int Availability { get; set; }
        public DateTime DeliveryDate { get; set; }
        public int DeliveryTime { get; set; } // in days
        public string Status { get; set; } = "Pending"; // Pending, Submitted, Selected
        public DateTime? SubmittedDate { get; set; }
        
        // Navigation properties
        public Distributor? Distributor { get; set; }
        public Product? Product { get; set; }
    }

    public class CreateQuotationRequest
    {
        public int CustomerID { get; set; }
        public List<QuotationItemRequest> Items { get; set; } = new();
    }

    public class QuotationItemRequest
    {
        public int ProductID { get; set; }
        public int Quantity { get; set; }
    }

    public class DistributorQuotationRequest
    {
        public int QuotationID { get; set; }
        public int DistributorID { get; set; }
        public int ProductID { get; set; }
        public decimal Price { get; set; }
        public int Availability { get; set; }
        public DateTime DeliveryDate { get; set; }
        public int DeliveryTime { get; set; }
    }

    public class QuotationComparisonResult
    {
        public int QuotationID { get; set; }
        public int ProductID { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public List<DistributorQuote> DistributorQuotes { get; set; } = new();
        public DistributorQuote? BestQuote { get; set; }
    }

    public class DistributorQuote
    {
        public int DistributorID { get; set; }
        public string DistributorName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Availability { get; set; }
        public int DeliveryTime { get; set; }
        public DateTime DeliveryDate { get; set; }
        public decimal Score { get; set; }
        public bool IsSelected { get; set; }
    }
} 