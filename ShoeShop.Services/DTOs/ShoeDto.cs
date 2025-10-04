using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq; // Added this using directive

namespace ShoeShop.Services.DTOs
{
    public class ShoeDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;
        public decimal Cost { get; set; }
        public decimal Price { get; set; }
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public List<ShoeColorVariationDto> ColorVariations { get; set; } = new List<ShoeColorVariationDto>();

        // --- ADDED PROPERTIES ---
        // 'Model' is mapped from Shoe.Name in the service layer
        public string Model { get; set; } = string.Empty;

        public int StockQuantity { get; set; }
        // Renamed/used TotalStock to fix the expected 'StockQuantity' in the service mapping
     
        public int SupplierId { get; set; }
        public string SupplierName { get; set; } = string.Empty;
        // --- END ADDED PROPERTIES ---

        public int TotalStock => StockQuantity; // Still available if needed for compatibility
        public bool IsLowStock => TotalStock < 10;
    }

    public class CreateShoeDto
    {
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Brand { get; set; } = string.Empty;

        [Required]
        [Range(0.01, 999999.99)]
        public decimal Cost { get; set; }

        public int SupplierId { get; set; } // Required for creating a shoe

        [Required]
        [Range(0.01, 999999.99)]
        public decimal Price { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }

        [StringLength(500)]
        public string? ImageUrl { get; set; }
    }

    public class UpdateShoeDto
    {
        [Required]
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Brand { get; set; } = string.Empty;

        public int SupplierId { get; set; } // Required for updating a shoe

        [Required]
        [Range(0.01, 999999.99)]
        public decimal Cost { get; set; }

        [Required]
        [Range(0.01, 999999.99)]
        public decimal Price { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }

        [StringLength(500)]
        public string? ImageUrl { get; set; }

        public bool IsActive { get; set; }
    }
}