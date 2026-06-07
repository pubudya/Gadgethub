using System.ComponentModel.DataAnnotations;

namespace GadgetHubAPI.Models
{
    public class Product
    {
        public int ProductID { get; set; }
        
        [Required]
        [StringLength(100)]
        public string ProductName { get; set; } = string.Empty;
        
        [StringLength(500)]
        public string? Description { get; set; }
        
        [StringLength(50)]
        public string? Category { get; set; }
        
        [StringLength(50)]
        public string? Brand { get; set; }
        
        [StringLength(50)]
        public string? Model { get; set; }
        
        [StringLength(255)]
        public string? ImageURL { get; set; }
        
        public decimal BasePrice { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;
    }
} 