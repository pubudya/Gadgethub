using System.ComponentModel.DataAnnotations;

namespace GadgetHubAPI.Models
{
    public class Distributor
    {
        public int DistributorID { get; set; }
        
        [Required]
        [StringLength(100)]
        public string DistributorName { get; set; } = string.Empty;
        
        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;
        
        [Required]
        [StringLength(100)]
        public string Password { get; set; } = string.Empty;
        
        [StringLength(20)]
        public string? Phone { get; set; }
        
        [StringLength(255)]
        public string? Address { get; set; }
        
        [StringLength(100)]
        public string? ContactPerson { get; set; }
        
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;
    }

    public class DistributorLoginRequest
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        
        [Required]
        public string Password { get; set; } = string.Empty;
    }
} 