using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ShoeShop.Services.DTOs
{
    public class SupplierDto
    {
        public int Id { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public string ContactPerson { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? Address { get; set; }
        public int TotalPurchaseOrders { get; set; }

        // --- ADDED PROPERTIES ---
        // FIXES CS0117: 'SupplierDto' does not contain a definition for 'TotalShoeSupplied'
        public int TotalShoeSupplied { get; set; }

        // Included for displaying a list of shoes supplied by this supplier
        public ICollection<ShoeDto> SuppliedShoes { get; set; } = new List<ShoeDto>();
        // --- END ADDED PROPERTIES ---
    }

    public class CreateSupplierDto
    {
        [Required]
        [StringLength(200)]
        public string CompanyName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string ContactPerson { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [Phone]
        public string Phone { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Address { get; set; }
    }
}