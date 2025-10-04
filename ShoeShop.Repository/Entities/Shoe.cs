using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShoeShop.Repository.Entities
{
    /// <summary>
    /// Represents a shoe product in the inventory
    /// </summary>
    [Table("Shoes")]
    public class Shoe
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        // [ADDED] Foreign Key to Supplier (Kinakailangan ng Service project)
        [Required]
        [ForeignKey(nameof(Supplier))]
        public int SupplierId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Brand { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Cost { get; set; } // Purchase cost from supplier

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; } // Selling price

        [MaxLength(1000)]
        public string? Description { get; set; }

        [MaxLength(500)]
        public string? ImageUrl { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // [ADDED] Navigation property for Supplier (Fixes CS1061)
        public virtual Supplier Supplier { get; set; } = null!;

        // Navigation property for color variations
        public virtual ICollection<ShoeColorVariation> ColorVariations { get; set; } = new List<ShoeColorVariation>();
    }
}