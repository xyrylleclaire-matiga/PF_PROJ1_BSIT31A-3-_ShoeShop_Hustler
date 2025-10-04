using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShoeShop.Repository.Entities
{
    /// <summary>
    /// Represents a supplier that provides shoe inventory
    /// </summary>
    [Table("Suppliers")]
    public class Supplier
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        // Pinalitan ang 'Name' ng 'CompanyName' para tugma sa Service error CS0117/CS1061
        public string CompanyName { get; set; } = string.Empty;

        [MaxLength(200)]
        // Idinagdag ang 'ContactPerson'
        public string? ContactPerson { get; set; }

        [MaxLength(200)]
        // Pinalitan ang 'ContactEmail' ng 'Email' para tugma sa Service error
        public string? Email { get; set; }

        [MaxLength(20)]
        // Pinalitan ang 'ContactPhone' ng 'Phone' para tugma sa Service error
        public string? Phone { get; set; }

        [MaxLength(500)]
        public string? Address { get; set; }

        public bool IsActive { get; set; } = true;

        // Navigation property (Kinakailangan dahil sa error 'Supplier' does not contain a definition for 'Shoes')
        public virtual ICollection<Shoe> Shoes { get; set; } = new List<Shoe>();

        // Navigation property
        public virtual ICollection<PurchaseOrder> PurchaseOrders { get; set; } = new List<PurchaseOrder>();
    }
}