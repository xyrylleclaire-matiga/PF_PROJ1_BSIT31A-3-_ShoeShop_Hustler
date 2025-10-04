using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShoeShop.Repository.Entities
{
    /// <summary>
    /// Represents an individual item within a purchase order
    /// </summary>
    [Table("PurchaseOrderItems")]
    public class PurchaseOrderItem
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [ForeignKey(nameof(PurchaseOrder))]
        public int PurchaseOrderId { get; set; }

        [Required]
        [ForeignKey(nameof(ShoeColorVariation))]
        public int ShoeColorVariationId { get; set; }

        public int QuantityOrdered { get; set; }

        public int QuantityReceived { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitCost { get; set; }

        // Navigation properties
        public virtual PurchaseOrder PurchaseOrder { get; set; } = null!;
        public virtual ShoeColorVariation ShoeColorVariation { get; set; } = null!;
    }
}
