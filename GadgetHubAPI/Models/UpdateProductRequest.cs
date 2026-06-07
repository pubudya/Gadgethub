using System.ComponentModel.DataAnnotations;

namespace GadgetHubAPI.Models
{
    public class UpdateProductRequest
    {
        [StringLength(100)]
        public string? ProductName { get; set; }
        
        [StringLength(500)]
        public string? Description { get; set; }
        
        [StringLength(50)]
        public string? Category { get; set; }
        
        [StringLength(50)]
        public string? Brand { get; set; }
        
        [StringLength(50)]
        public string? Model { get; set; }
        
        [Range(0.01, double.MaxValue, ErrorMessage = "Base price must be greater than 0")]
        public decimal? BasePrice { get; set; }
        
        public bool? IsActive { get; set; }
    }
} 