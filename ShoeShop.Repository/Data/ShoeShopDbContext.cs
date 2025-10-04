using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ShoeShop.Repository.Entities;
using ShoeShop.Repository.Enums;
using System;
using System.Collections.Generic; // Added for Dictionary/Collection initialization if needed later

namespace ShoeShop.Repository.Data
{
    /// <summary>
    /// Database context for the Shoe Shop inventory system
    /// </summary>
    public class ShoeShopDbContext : IdentityDbContext<ApplicationUser>
    {
        public ShoeShopDbContext(DbContextOptions<ShoeShopDbContext> options)
            : base(options)
        {
        }

        // DbSets for all entities
        public DbSet<Shoe> Shoes { get; set; }
        public DbSet<ShoeColorVariation> ShoeColorVariations { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<PurchaseOrder> PurchaseOrders { get; set; }
        public DbSet<PurchaseOrderItem> PurchaseOrderItems { get; set; }
        public DbSet<StockPullOut> StockPullOuts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure relationships using Fluent API

            // Shoe -> ShoeColorVariations (One-to-Many)
            modelBuilder.Entity<Shoe>()
                .HasMany(s => s.ColorVariations)
                .WithOne(cv => cv.Shoe)
                .HasForeignKey(cv => cv.ShoeId)
                .OnDelete(DeleteBehavior.Cascade);

            // Supplier -> PurchaseOrders (One-to-Many)
            modelBuilder.Entity<Supplier>()
                .HasMany(s => s.PurchaseOrders)
                .WithOne(po => po.Supplier)
                .HasForeignKey(po => po.SupplierId)
                .OnDelete(DeleteBehavior.Restrict);

            // PurchaseOrder -> PurchaseOrderItems (One-to-Many)
            // INAYOS: 'OrderItems' ay pinalitan ng 'PurchaseOrderItems' (Line 49 error)
            modelBuilder.Entity<PurchaseOrder>()
                .HasMany(po => po.PurchaseOrderItems)
                .WithOne(poi => poi.PurchaseOrder)
                .HasForeignKey(poi => poi.PurchaseOrderId)
                .OnDelete(DeleteBehavior.Cascade);

            // ShoeColorVariation -> PurchaseOrderItems (One-to-Many)
            modelBuilder.Entity<ShoeColorVariation>()
                .HasMany(cv => cv.PurchaseOrderItems)
                .WithOne(poi => poi.ShoeColorVariation)
                .HasForeignKey(poi => poi.ShoeColorVariationId)
                .OnDelete(DeleteBehavior.Restrict);

            // ShoeColorVariation -> StockPullOuts (One-to-Many)
            modelBuilder.Entity<ShoeColorVariation>()
                .HasMany(cv => cv.StockPullOuts)
                .WithOne(spo => spo.ShoeColorVariation)
                .HasForeignKey(spo => spo.ShoeColorVariationId)
                .OnDelete(DeleteBehavior.Restrict);

            // Seed initial data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed Suppliers
            modelBuilder.Entity<Supplier>().HasData(
                // INAYOS: Pinalitan ang 'Name', 'ContactEmail', at 'ContactPhone'
                // ng 'CompanyName', 'Email', at 'Phone' (Line 76-78 errors)
                // Idinagdag ang 'ContactPerson' na kailangan sa Services project.
                new Supplier { Id = 1, CompanyName = "Nike Wholesale Inc.", ContactPerson = "Michael Jordan", Email = "orders@nike-wholesale.com", Phone = "+1-555-0101", Address = "123 Nike Street, Portland, OR", IsActive = true },
                new Supplier { Id = 2, CompanyName = "Adidas Distribution Co.", ContactPerson = "Adi Dassler", Email = "sales@adidas-dist.com", Phone = "+1-555-0102", Address = "456 Adidas Ave, Herzogenaurach, Germany", IsActive = true },
                new Supplier { Id = 3, CompanyName = "Puma Supply Chain", ContactPerson = "Rudi Dassler", Email = "contact@puma-supply.com", Phone = "+1-555-0103", Address = "789 Puma Blvd, Herzogenaurach, Germany", IsActive = true }
            );

            // Seed Shoes (Walang pagbabago sa code na ito)
            modelBuilder.Entity<Shoe>().HasData(
                // Nike Shoes
                new Shoe { Id = 1, Name = "Nike Air Max 90", Brand = "Nike", Cost = 65.00m, Price = 120.00m, Description = "Classic Nike Air Max with visible cushioning", ImageUrl = "/images/nike-air-max-90.jpg", IsActive = true, CreatedDate = DateTime.Now },
                new Shoe { Id = 2, Name = "Nike Air Force 1", Brand = "Nike", Cost = 55.00m, Price = 110.00m, Description = "Iconic basketball shoe turned streetwear staple", ImageUrl = "/images/nike-air-force-1.jpg", IsActive = true, CreatedDate = DateTime.Now },
                new Shoe { Id = 3, Name = "Nike Zoom Pegasus", Brand = "Nike", Cost = 70.00m, Price = 130.00m, Description = "Performance running shoe with responsive cushioning", ImageUrl = "/images/nike-pegasus.jpg", IsActive = true, CreatedDate = DateTime.Now },
                new Shoe { Id = 4, Name = "Nike React Infinity", Brand = "Nike", Cost = 85.00m, Price = 160.00m, Description = "Maximum cushioning for long-distance running", ImageUrl = "/images/nike-react.jpg", IsActive = true, CreatedDate = DateTime.Now },
                new Shoe { Id = 5, Name = "Nike Blazer Mid", Brand = "Nike", Cost = 60.00m, Price = 100.00m, Description = "Retro basketball style with premium materials", ImageUrl = "/images/nike-blazer.jpg", IsActive = true, CreatedDate = DateTime.Now },

                // Adidas Shoes
                new Shoe { Id = 6, Name = "Adidas Ultra Boost", Brand = "Adidas", Cost = 90.00m, Price = 180.00m, Description = "Premium running shoe with Boost technology", ImageUrl = "/images/adidas-ultraboost.jpg", IsActive = true, CreatedDate = DateTime.Now },
                new Shoe { Id = 7, Name = "Adidas Stan Smith", Brand = "Adidas", Cost = 45.00m, Price = 85.00m, Description = "Timeless tennis-inspired sneaker", ImageUrl = "/images/adidas-stansmith.jpg", IsActive = true, CreatedDate = DateTime.Now },
                new Shoe { Id = 8, Name = "Adidas Superstar", Brand = "Adidas", Cost = 50.00m, Price = 90.00m, Description = "Classic shell-toe design from the 1970s", ImageUrl = "/images/adidas-superstar.jpg", IsActive = true, CreatedDate = DateTime.Now },
                new Shoe { Id = 9, Name = "Adidas NMD R1", Brand = "Adidas", Cost = 75.00m, Price = 140.00m, Description = "Modern street style with Boost cushioning", ImageUrl = "/images/adidas-nmd.jpg", IsActive = true, CreatedDate = DateTime.Now },
                new Shoe { Id = 10, Name = "Adidas Samba", Brand = "Adidas", Cost = 55.00m, Price = 95.00m, Description = "Indoor soccer shoe with vintage appeal", ImageUrl = "/images/adidas-samba.jpg", IsActive = true, CreatedDate = DateTime.Now },

                // Puma Shoes
                new Shoe { Id = 11, Name = "Puma Suede Classic", Brand = "Puma", Cost = 40.00m, Price = 75.00m, Description = "Iconic suede sneaker from 1968", ImageUrl = "/images/puma-suede.jpg", IsActive = true, CreatedDate = DateTime.Now },
                new Shoe { Id = 12, Name = "Puma RS-X", Brand = "Puma", Cost = 60.00m, Price = 110.00m, Description = "Bold retro running style", ImageUrl = "/images/puma-rsx.jpg", IsActive = true, CreatedDate = DateTime.Now },
                new Shoe { Id = 13, Name = "Puma Clyde Court", Brand = "Puma", Cost = 70.00m, Price = 130.00m, Description = "Basketball performance shoe", ImageUrl = "/images/puma-clyde.jpg", IsActive = true, CreatedDate = DateTime.Now },
                new Shoe { Id = 14, Name = "Puma Future Rider", Brand = "Puma", Cost = 50.00m, Price = 90.00m, Description = "Lightweight runner with vibrant colors", ImageUrl = "/images/puma-future.jpg", IsActive = true, CreatedDate = DateTime.Now },
                new Shoe { Id = 15, Name = "Puma California", Brand = "Puma", Cost = 45.00m, Price = 80.00m, Description = "West coast inspired casual sneaker", ImageUrl = "/images/puma-california.jpg", IsActive = true, CreatedDate = DateTime.Now }
            );

            // Seed ShoeColorVariations with stock levels (Walang pagbabago sa code na ito)
            int colorVarId = 1;
            for (int shoeId = 1; shoeId <= 15; shoeId++)
            {
                // Each shoe gets 3-4 color variations
                modelBuilder.Entity<ShoeColorVariation>().HasData(
                    new ShoeColorVariation { Id = colorVarId++, ShoeId = shoeId, ColorName = "White", HexCode = "#FFFFFF", StockQuantity = 25, ReorderLevel = 5, IsActive = true },
                    new ShoeColorVariation { Id = colorVarId++, ShoeId = shoeId, ColorName = "Black", HexCode = "#000000", StockQuantity = 30, ReorderLevel = 5, IsActive = true },
                    new ShoeColorVariation { Id = colorVarId++, ShoeId = shoeId, ColorName = "Red", HexCode = "#FF0000", StockQuantity = 15, ReorderLevel = 5, IsActive = true }
                );

                // Add a 4th color for some shoes
                if (shoeId % 2 == 0)
                {
                    modelBuilder.Entity<ShoeColorVariation>().HasData(
                        new ShoeColorVariation { Id = colorVarId++, ShoeId = shoeId, ColorName = "Blue", HexCode = "#0000FF", StockQuantity = 20, ReorderLevel = 5, IsActive = true }
                    );
                }
            }

            // Seed Sample Purchase Orders
            modelBuilder.Entity<PurchaseOrder>().HasData(
                // INAYOS: Pinalitan ang 'ExpectedDate' ng 'ExpectedDeliveryDate' (Line 127-128 errors)
                // INAYOS: Idinagdag ang 'Notes' at 'ActualDeliveryDate' (batay sa PurchaseOrder.cs updates)
                new PurchaseOrder { Id = 1, OrderNumber = "PO-2025-001", SupplierId = 1, OrderDate = DateTime.Now.AddDays(-10), ExpectedDeliveryDate = DateTime.Now.AddDays(5), Status = OrderStatus.Confirmed, TotalAmount = 5500.00m, Notes = "Priority order for Q3 restock", ActualDeliveryDate = null },
                new PurchaseOrder { Id = 2, OrderNumber = "PO-2025-002", SupplierId = 2, OrderDate = DateTime.Now.AddDays(-5), ExpectedDeliveryDate = DateTime.Now.AddDays(10), Status = OrderStatus.Pending, TotalAmount = 4200.00m, Notes = "Standard replenishment order", ActualDeliveryDate = null }
            );

            // Seed Sample Purchase Order Items (Walang pagbabago sa code na ito)
            modelBuilder.Entity<PurchaseOrderItem>().HasData(
                new PurchaseOrderItem { Id = 1, PurchaseOrderId = 1, ShoeColorVariationId = 1, QuantityOrdered = 50, QuantityReceived = 0, UnitCost = 65.00m },
                new PurchaseOrderItem { Id = 2, PurchaseOrderId = 1, ShoeColorVariationId = 2, QuantityOrdered = 30, QuantityReceived = 0, UnitCost = 65.00m },
                new PurchaseOrderItem { Id = 3, PurchaseOrderId = 2, ShoeColorVariationId = 19, QuantityOrdered = 40, QuantityReceived = 0, UnitCost = 90.00m }
            );

            // Seed Sample Pull-Outs (Walang pagbabago sa code na ito)
            modelBuilder.Entity<StockPullOut>().HasData(
                new StockPullOut { Id = 1, ShoeColorVariationId = 1, Quantity = 2, Reason = "Damaged", ReasonDetails = "Water damage in storage", RequestedBy = "John Doe", ApprovedBy = "Jane Manager", PullOutDate = DateTime.Now.AddDays(-2), Status = PullOutStatus.Completed },
                new StockPullOut { Id = 2, ShoeColorVariationId = 3, Quantity = 5, Reason = "Promotional", ReasonDetails = "Store opening giveaway", RequestedBy = "Alice Staff", Status = PullOutStatus.Pending, PullOutDate = DateTime.Now.AddDays(-1) }
            );
        }
    }
}