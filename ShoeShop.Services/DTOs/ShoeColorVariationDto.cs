using System.ComponentModel.DataAnnotations;

namespace ShoeShop.Services.DTOs
{
    public class ShoeColorVariationDto
    {
        public int Id { get; set; }
        public int ShoeId { get; set; }
        public string? ShoeName { get; set; }
        public string ColorName { get; set; } = string.Empty;
        public string? HexCode { get; set; }
        public int StockQuantity { get; set; }
        public int ReorderLevel { get; set; }
        public bool IsActive { get; set; }
        public bool IsLowStock => StockQuantity <= ReorderLevel;
    }

    public class CreateColorVariationDto
    {
        [Required]
        public int ShoeId { get; set; }

        [Required]
        [StringLength(50)]
        public string ColorName { get; set; } = string.Empty;

        [StringLength(7)]
        public string? HexCode { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int StockQuantity { get; set; }

        [Range(0, int.MaxValue)]
        public int ReorderLevel { get; set; } = 5;
    }
}