using ShoeShop.Repository.Enums;
using System.ComponentModel.DataAnnotations;

namespace ShoeShop.Services.DTOs
{
    public class PurchaseOrderDto
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public int SupplierId { get; set; }
        public string? SupplierName { get; set; }
        public OrderStatus Status { get; set; }
        public string StatusDisplay => Status.ToString();
        public decimal TotalAmount { get; set; }
        public DateTime? ExpectedDeliveryDate { get; set; }
        public DateTime? ActualDeliveryDate { get; set; }
        public string? Notes { get; set; }
        public List<PurchaseOrderItemDto> Items { get; set; } = new List<PurchaseOrderItemDto>();
    }

    public class PurchaseOrderItemDto
    {
        public int Id { get; set; }
        public int ShoeColorVariationId { get; set; }
        public string? ColorName { get; set; }
        public string? ShoeName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitCost { get; set; }
        public decimal TotalCost => Quantity * UnitCost;
    }

    public class CreatePurchaseOrderDto
    {
        [Required]
        public int SupplierId { get; set; }

        public DateTime? ExpectedDeliveryDate { get; set; }

        [StringLength(1000)]
        public string? Notes { get; set; }

        [Required]
        public List<CreatePurchaseOrderItemDto> Items { get; set; } = new List<CreatePurchaseOrderItemDto>();
    }

    public class CreatePurchaseOrderItemDto
    {
        [Required]
        public int ShoeColorVariationId { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        [Required]
        [Range(0.01, 999999.99)]
        public decimal UnitCost { get; set; }
    }
}