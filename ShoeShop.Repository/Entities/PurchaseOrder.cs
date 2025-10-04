using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ShoeShop.Repository.Enums;

namespace ShoeShop.Repository.Entities
{
    /// <summary>
    /// Represents a purchase order for restocking inventory
    /// </summary>
    [Table("PurchaseOrders")]
    public class PurchaseOrder
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string OrderNumber { get; set; } = string.Empty;

        [Required]
        [ForeignKey(nameof(Supplier))]
        public int SupplierId { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        // Pinalitan ang 'ExpectedDate' ng 'ExpectedDeliveryDate' para tugma sa Service error
        public DateTime ExpectedDeliveryDate { get; set; }

        // Idinagdag ang 'Notes' (Kinakailangan dahil sa error CS0117)
        [MaxLength(500)]
        public string? Notes { get; set; }

        public OrderStatus Status { get; set; } = OrderStatus.Pending;

        // Idinagdag ang 'ActualDeliveryDate' (Kinakailangan dahil sa error CS1061 sa PurchaseOrderService.cs(146,44))
        public DateTime? ActualDeliveryDate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        // Navigation properties
        public virtual Supplier Supplier { get; set; } = null!;

        // Pinalitan ang 'OrderItems' ng 'PurchaseOrderItems' para tugma sa Service error CS1061
        public virtual ICollection<PurchaseOrderItem> PurchaseOrderItems { get; set; } = new List<PurchaseOrderItem>();
    }
}