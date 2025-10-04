using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ShoeShop.Repository.Enums;

namespace ShoeShop.Repository.Entities
{
    [Table("StockPullOuts")]
    public class StockPullOut
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [ForeignKey(nameof(ShoeColorVariation))]
        public int ShoeColorVariationId { get; set; }

        public int Quantity { get; set; }

        [Required]
        [MaxLength(100)]
        public string Reason { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? ReasonDetails { get; set; }

        [Required]
        [MaxLength(100)]
        public string RequestedBy { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? ApprovedBy { get; set; }

        public DateTime PullOutDate { get; set; } = DateTime.Now;

        public PullOutStatus Status { get; set; } = PullOutStatus.Pending;

        public virtual ShoeColorVariation ShoeColorVariation { get; set; } = null!;
    }
}
