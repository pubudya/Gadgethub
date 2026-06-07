using System.ComponentModel.DataAnnotations;

namespace GadgetHubAPI.Models
{
    public class Notification
    {
        public int NotificationID { get; set; }
        public int? CustomerID { get; set; }
        public int? DistributorID { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;
        
        [Required]
        [StringLength(500)]
        public string Message { get; set; } = string.Empty;
        
        [Required]
        [StringLength(20)]
        public string Type { get; set; } = string.Empty; // Order, Quotation, System
        
        public bool IsRead { get; set; } = false;
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        
        // Navigation properties
        public Customer? Customer { get; set; }
        public Distributor? Distributor { get; set; }
    }

    public class CreateNotificationRequest
    {
        public int? CustomerID { get; set; }
        public int? DistributorID { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
    }

    public class NotificationSummary
    {
        public int NotificationID { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public bool IsRead { get; set; }
        public DateTime CreatedDate { get; set; }
    }
} 