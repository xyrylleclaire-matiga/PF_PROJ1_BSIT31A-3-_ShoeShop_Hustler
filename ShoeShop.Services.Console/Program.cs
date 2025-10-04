using Microsoft.EntityFrameworkCore;
using ShoeShop.Repository.Data;
using ShoeShop.Repository.Entities;
using ShoeShop.Repository.Enums;

namespace ShoeShop.Repository.Console
{
    class Program
    {
        static async Task Main(string[] args)
        {
            System.Console.WriteLine("╔═══════════════════════════════════════════════════════════╗");
            System.Console.WriteLine("║   SHOE SHOP REPOSITORY LAYER - TESTING CONSOLE           ║");
            System.Console.WriteLine("║   Student A: Database & Entity Framework Testing          ║");
            System.Console.WriteLine("╚═══════════════════════════════════════════════════════════╝\n");

            // Setup DbContext with SQLite for testing
            var options = new DbContextOptionsBuilder<ShoeShopDbContext>()
                .UseSqlite("Data Source=shoeshop_test.db")
                .Options;

            using var context = new ShoeShopDbContext(options);

            // Ensure database is created with fresh data
            await context.Database.EnsureDeletedAsync();
            await context.Database.EnsureCreatedAsync();
            System.Console.WriteLine("✓ Database created with seed data\n");

            // Run all tests
            await TestDisplayShoes(context);
            await TestShoesWithColors(context);
            await TestLowStockAlert(context);
            await TestDisplaySuppliers(context);
            await TestDisplayPurchaseOrders(context);
            await TestCreatePurchaseOrder(context);
            await TestDisplayPullOuts(context);
            await TestCreatePullOut(context);
            await TestReceivePurchaseOrder(context);
            await TestInventoryValueByBrand(context);
            await TestComplexQueries(context);

            System.Console.WriteLine("\n╔═══════════════════════════════════════════════════════════╗");
            System.Console.WriteLine("║   ALL TESTS COMPLETED SUCCESSFULLY! ✓                     ║");
            System.Console.WriteLine("╚═══════════════════════════════════════════════════════════╝");
            System.Console.WriteLine("\nPress any key to exit...");
            System.Console.ReadKey();
        }

        static async Task TestDisplayShoes(ShoeShopDbContext context)
        {
            System.Console.WriteLine("┌─────────────────────────────────────────────────────────┐");
            System.Console.WriteLine("│ TEST 1: Display All Shoes                               │");
            System.Console.WriteLine("└─────────────────────────────────────────────────────────┘");

            var shoes = await context.Shoes
                .Where(s => s.IsActive)
                .OrderBy(s => s.Brand)
                .ThenBy(s => s.Name)
                .ToListAsync();

            System.Console.WriteLine($"Total Active Shoes: {shoes.Count}\n");
            System.Console.WriteLine($"{"ID",-5} {"Brand",-20} {"Name",-30} {"Cost",10} {"Price",10} {"Margin",10}");
            System.Console.WriteLine(new string('─', 90));

            foreach (var shoe in shoes.Take(10))
            {
                System.Console.WriteLine($"{shoe.Id,-5} {shoe.Brand,-20} {shoe.Name,-30} ${shoe.Cost,8:F2} ${shoe.Price,8:F2} ${(shoe.Price - shoe.Cost),8:F2}");
            }

            if (shoes.Count > 10)
            {
                System.Console.WriteLine($"... and {shoes.Count - 10} more shoes");
            }
            System.Console.WriteLine();
        }

        static async Task TestShoesWithColors(ShoeShopDbContext context)
        {
            System.Console.WriteLine("┌─────────────────────────────────────────────────────────┐");
            System.Console.WriteLine("│ TEST 2: Shoes with Color Variations and Stock Levels   │");
            System.Console.WriteLine("└─────────────────────────────────────────────────────────┘");

            var shoesWithColors = await context.Shoes
                .Include(s => s.ColorVariations)
                .Where(s => s.IsActive)
                .Take(5)
                .ToListAsync();

            foreach (var shoe in shoesWithColors)
            {
                System.Console.WriteLine($"\n📦 {shoe.Brand} - {shoe.Name}");
                System.Console.WriteLine($"   Cost: ${shoe.Cost:F2} | Price: ${shoe.Price:F2}");
                System.Console.WriteLine("   Color Variations:");

                foreach (var color in shoe.ColorVariations)
                {
                    var stockIcon = color.StockQuantity <= color.ReorderLevel ? "⚠️" : "✓";
                    var stockStatus = color.StockQuantity <= color.ReorderLevel ? "LOW STOCK" : "In Stock";
                    System.Console.WriteLine($"      {stockIcon} {color.ColorName,-15} {color.HexCode,-10} Stock: {color.StockQuantity,3} units - {stockStatus}");
                }
            }
            System.Console.WriteLine();
        }

        static async Task TestLowStockAlert(ShoeShopDbContext context)
        {
            System.Console.WriteLine("┌─────────────────────────────────────────────────────────┐");
            System.Console.WriteLine("│ TEST 3: Low Stock Alert System                         │");
            System.Console.WriteLine("└─────────────────────────────────────────────────────────┘");

            var lowStock = await context.ShoeColorVariations
                .Include(cv => cv.Shoe)
                .Where(cv => cv.StockQuantity <= cv.ReorderLevel && cv.IsActive)
                .OrderBy(cv => cv.StockQuantity)
                .ToListAsync();

            System.Console.WriteLine($"⚠️  Items Requiring Reorder: {lowStock.Count}\n");

            if (lowStock.Any())
            {
                System.Console.WriteLine($"{"ID",-5} {"Product",-40} {"Color",-15} {"Stock",8} {"Reorder",8}");
                System.Console.WriteLine(new string('─', 80));

                foreach (var item in lowStock.Take(10))
                {
                    var productName = $"{item.Shoe.Brand} {item.Shoe.Name}";
                    System.Console.WriteLine($"{item.Id,-5} {productName,-40} {item.ColorName,-15} {item.StockQuantity,8} {item.ReorderLevel,8}");
                }
            }
            else
            {
                System.Console.WriteLine("✓ All items are adequately stocked!");
            }
            System.Console.WriteLine();
        }

        static async Task TestDisplaySuppliers(ShoeShopDbContext context)
        {
            System.Console.WriteLine("┌─────────────────────────────────────────────────────────┐");
            System.Console.WriteLine("│ TEST 4: Display All Suppliers                          │");
            System.Console.WriteLine("└─────────────────────────────────────────────────────────┘");

            var suppliers = await context.Suppliers
                .Where(s => s.IsActive)
                .ToListAsync();

            System.Console.WriteLine($"Total Active Suppliers: {suppliers.Count}\n");

            foreach (var supplier in suppliers)
            {
                // FIXES CS1061: Name -> CompanyName, ContactEmail -> Email, ContactPhone -> Phone
                System.Console.WriteLine($"🏢 [{supplier.Id}] {supplier.CompanyName}");
                System.Console.WriteLine($"   📧 Email: {supplier.Email}");
                System.Console.WriteLine($"   📞 Phone: {supplier.Phone}");
                System.Console.WriteLine($"   📍 Address: {supplier.Address}\n");
            }
        }

        static async Task TestDisplayPurchaseOrders(ShoeShopDbContext context)
        {
            System.Console.WriteLine("┌─────────────────────────────────────────────────────────┐");
            System.Console.WriteLine("│ TEST 5: Display Purchase Orders with Details           │");
            System.Console.WriteLine("└─────────────────────────────────────────────────────────┘");

            var orders = await context.PurchaseOrders
                .Include(po => po.Supplier)
                // FIXES CS1061: OrderItems -> PurchaseOrderItems
                .Include(po => po.PurchaseOrderItems)
                    .ThenInclude(oi => oi.ShoeColorVariation)
                        .ThenInclude(cv => cv.Shoe)
                .ToListAsync();

            System.Console.WriteLine($"Total Purchase Orders: {orders.Count}\n");

            foreach (var order in orders)
            {
                // FIXES CS1061: order.Supplier.Name -> order.Supplier.CompanyName
                System.Console.WriteLine($"📋 {order.OrderNumber} - {order.Supplier.CompanyName}");
                System.Console.WriteLine($"   Status: {order.Status} | Total: ${order.TotalAmount:F2}");
                // FIXES CS0117/CS1061: ExpectedDate -> ExpectedDeliveryDate
                System.Console.WriteLine($"   Order Date: {order.OrderDate:yyyy-MM-dd} | Expected: {order.ExpectedDeliveryDate:yyyy-MM-dd}");
                System.Console.WriteLine("   Items:");

                // FIXES CS1061: order.OrderItems -> order.PurchaseOrderItems
                foreach (var item in order.PurchaseOrderItems)
                {
                    var productName = $"{item.ShoeColorVariation.Shoe.Name} ({item.ShoeColorVariation.ColorName})";
                    System.Console.WriteLine($"      • {productName,-45} Qty: {item.QuantityOrdered,3} @ ${item.UnitCost,8:F2} = ${(item.QuantityOrdered * item.UnitCost),10:F2}");
                }
                System.Console.WriteLine();
            }
        }

        static async Task TestCreatePurchaseOrder(ShoeShopDbContext context)
        {
            System.Console.WriteLine("┌─────────────────────────────────────────────────────────┐");
            System.Console.WriteLine("│ TEST 6: Create New Purchase Order                      │");
            System.Console.WriteLine("└─────────────────────────────────────────────────────────┘");

            var newOrder = new PurchaseOrder
            {
                OrderNumber = $"PO-2025-TEST-{DateTime.Now.Ticks.ToString().Substring(10)}",
                SupplierId = 1,
                OrderDate = DateTime.Now,
                // FIXES CS0117/CS1061: ExpectedDate -> ExpectedDeliveryDate
                ExpectedDeliveryDate = DateTime.Now.AddDays(14),
                Status = OrderStatus.Pending,
                TotalAmount = 0
            };

            var orderItems = new List<PurchaseOrderItem>
            {
                new PurchaseOrderItem
                {
                    ShoeColorVariationId = 1,
                    QuantityOrdered = 50,
                    QuantityReceived = 0,
                    UnitCost = 65.00m
                },
                new PurchaseOrderItem
                {
                    ShoeColorVariationId = 2,
                    QuantityOrdered = 40,
                    QuantityReceived = 0,
                    UnitCost = 65.00m
                },
                new PurchaseOrderItem
                {
                    ShoeColorVariationId = 3,
                    QuantityOrdered = 30,
                    QuantityReceived = 0,
                    UnitCost = 65.00m
                }
            };

            // FIXES CS1061: OrderItems -> PurchaseOrderItems
            newOrder.PurchaseOrderItems = orderItems;
            newOrder.TotalAmount = orderItems.Sum(oi => oi.QuantityOrdered * oi.UnitCost);

            context.PurchaseOrders.Add(newOrder);
            await context.SaveChangesAsync();

            System.Console.WriteLine($"✓ Successfully created order: {newOrder.OrderNumber}");
            System.Console.WriteLine($"   Supplier: Nike Wholesale");
            System.Console.WriteLine($"   Total Items: {orderItems.Count}");
            System.Console.WriteLine($"   Total Quantity: {orderItems.Sum(oi => oi.QuantityOrdered)} units");
            System.Console.WriteLine($"   Total Amount: ${newOrder.TotalAmount:F2}");
            // FIXES CS1061: ExpectedDate -> ExpectedDeliveryDate
            System.Console.WriteLine($"   Expected Delivery: {newOrder.ExpectedDeliveryDate:yyyy-MM-dd}\n");
        }

        static async Task TestDisplayPullOuts(ShoeShopDbContext context)
        {
            System.Console.WriteLine("┌─────────────────────────────────────────────────────────┐");
            System.Console.WriteLine("│ TEST 7: Display Pull-Out Requests                      │");
            System.Console.WriteLine("└─────────────────────────────────────────────────────────┘");

            var pullOuts = await context.StockPullOuts
                .Include(po => po.ShoeColorVariation)
                    .ThenInclude(cv => cv.Shoe)
                .OrderByDescending(po => po.PullOutDate)
                .ToListAsync();

            System.Console.WriteLine($"Total Pull-Out Requests: {pullOuts.Count}\n");

            foreach (var pullOut in pullOuts)
            {
                var statusIcon = pullOut.Status switch
                {
                    PullOutStatus.Pending => "⏳",
                    PullOutStatus.Approved => "✓",
                    PullOutStatus.Completed => "✔️",
                    PullOutStatus.Rejected => "❌",
                    _ => "?"
                };

                System.Console.WriteLine($"{statusIcon} [{pullOut.Id}] {pullOut.ShoeColorVariation.Shoe.Brand} {pullOut.ShoeColorVariation.Shoe.Name} - {pullOut.ShoeColorVariation.ColorName}");
                System.Console.WriteLine($"   Status: {pullOut.Status} | Quantity: {pullOut.Quantity} units");
                System.Console.WriteLine($"   Reason: {pullOut.Reason}");
                if (!string.IsNullOrEmpty(pullOut.ReasonDetails))
                {
                    System.Console.WriteLine($"   Details: {pullOut.ReasonDetails}");
                }
                System.Console.WriteLine($"   Requested By: {pullOut.RequestedBy} | Date: {pullOut.PullOutDate:yyyy-MM-dd}");
                if (!string.IsNullOrEmpty(pullOut.ApprovedBy))
                {
                    System.Console.WriteLine($"   Approved By: {pullOut.ApprovedBy}");
                }
                System.Console.WriteLine();
            }
        }

        static async Task TestCreatePullOut(ShoeShopDbContext context)
        {
            System.Console.WriteLine("┌─────────────────────────────────────────────────────────┐");
            System.Console.WriteLine("│ TEST 8: Create New Pull-Out Request                    │");
            System.Console.WriteLine("└─────────────────────────────────────────────────────────┘");

            var pullOut = new StockPullOut
            {
                ShoeColorVariationId = 10,
                Quantity = 5,
                Reason = "Quality Control",
                ReasonDetails = "Minor stitching defects found during inspection",
                RequestedBy = "John Warehouse Manager",
                PullOutDate = DateTime.Now,
                Status = PullOutStatus.Pending
            };

            context.StockPullOuts.Add(pullOut);
            await context.SaveChangesAsync();

            var created = await context.StockPullOuts
                .Include(p => p.ShoeColorVariation)
                    .ThenInclude(cv => cv.Shoe)
                .FirstAsync(p => p.Id == pullOut.Id);

            System.Console.WriteLine($"✓ Successfully created pull-out request #{created.Id}");
            System.Console.WriteLine($"   Product: {created.ShoeColorVariation.Shoe.Name} ({created.ShoeColorVariation.ColorName})");
            System.Console.WriteLine($"   Reason: {created.Reason}");
            System.Console.WriteLine($"   Quantity: {created.Quantity} units");
            System.Console.WriteLine($"   Status: {created.Status}\n");
        }

        static async Task TestReceivePurchaseOrder(ShoeShopDbContext context)
        {
            System.Console.WriteLine("┌─────────────────────────────────────────────────────────┐");
            System.Console.WriteLine("│ TEST 9: Receive Purchase Order & Update Stock          │");
            System.Console.WriteLine("└─────────────────────────────────────────────────────────┘");

            var order = await context.PurchaseOrders
                // FIXES CS1061: OrderItems -> PurchaseOrderItems
                .Include(po => po.PurchaseOrderItems)
                    .ThenInclude(oi => oi.ShoeColorVariation)
                        .ThenInclude(cv => cv.Shoe)
                .FirstOrDefaultAsync(po => po.Status == OrderStatus.Pending || po.Status == OrderStatus.Confirmed);

            if (order == null)
            {
                System.Console.WriteLine("⚠️  No pending orders to receive.\n");
                return;
            }

            System.Console.WriteLine($"Receiving Order: {order.OrderNumber}");
            System.Console.WriteLine($"{"Product",-50} {"Before",10} {"Received",10} {"After",10}");
            System.Console.WriteLine(new string('─', 80));

            // FIXES CS1061: order.OrderItems -> order.PurchaseOrderItems
            foreach (var item in order.PurchaseOrderItems)
            {
                var beforeStock = item.ShoeColorVariation.StockQuantity;

                item.QuantityReceived = item.QuantityOrdered;
                item.ShoeColorVariation.StockQuantity += item.QuantityOrdered;

                var afterStock = item.ShoeColorVariation.StockQuantity;
                var productName = $"{item.ShoeColorVariation.Shoe.Name} ({item.ShoeColorVariation.ColorName})";

                System.Console.WriteLine($"{productName,-50} {beforeStock,10} {item.QuantityOrdered,10} {afterStock,10}");
            }

            order.Status = OrderStatus.Received;
            await context.SaveChangesAsync();

            System.Console.WriteLine(new string('─', 80));
            System.Console.WriteLine($"✓ Order {order.OrderNumber} successfully received and stock updated!\n");
        }

        static async Task TestInventoryValueByBrand(ShoeShopDbContext context)
        {
            System.Console.WriteLine("┌─────────────────────────────────────────────────────────┐");
            System.Console.WriteLine("│ TEST 10: Inventory Value Analysis by Brand             │");
            System.Console.WriteLine("└─────────────────────────────────────────────────────────┘");

            var inventoryByBrand = await context.ShoeColorVariations
                .Include(cv => cv.Shoe)
                .Where(cv => cv.IsActive && cv.Shoe.IsActive)
                .GroupBy(cv => cv.Shoe.Brand)
                .Select(g => new
                {
                    Brand = g.Key,
                    TotalUnits = g.Sum(cv => cv.StockQuantity),
                    TotalCostValue = g.Sum(cv => cv.StockQuantity * cv.Shoe.Cost),
                    TotalRetailValue = g.Sum(cv => cv.StockQuantity * cv.Shoe.Price),
                    PotentialProfit = g.Sum(cv => cv.StockQuantity * (cv.Shoe.Price - cv.Shoe.Cost))
                })
                .OrderByDescending(x => x.TotalRetailValue)
                .ToListAsync();

            System.Console.WriteLine($"\n{"Brand",-20} {"Units",10} {"Cost Value",15} {"Retail Value",15} {"Profit",15}");
            System.Console.WriteLine(new string('═', 75));

            foreach (var brand in inventoryByBrand)
            {
                System.Console.WriteLine($"{brand.Brand,-20} {brand.TotalUnits,10:N0} ${brand.TotalCostValue,13:N2} ${brand.TotalRetailValue,13:N2} ${brand.PotentialProfit,13:N2}");
            }

            System.Console.WriteLine(new string('═', 75));
            System.Console.WriteLine($"{"GRAND TOTAL",-20} {inventoryByBrand.Sum(b => b.TotalUnits),10:N0} ${inventoryByBrand.Sum(b => b.TotalCostValue),13:N2} ${inventoryByBrand.Sum(b => b.TotalRetailValue),13:N2} ${inventoryByBrand.Sum(b => b.PotentialProfit),13:N2}");
            System.Console.WriteLine();
        }

        static async Task TestComplexQueries(ShoeShopDbContext context)
        {
            System.Console.WriteLine("┌─────────────────────────────────────────────────────────┐");
            System.Console.WriteLine("│ TEST 11: Complex Database Queries                      │");
            System.Console.WriteLine("└─────────────────────────────────────────────────────────┘");

            System.Console.WriteLine("\n🏆 Top 5 Most Expensive Shoes:");
            var expensiveShoes = await context.Shoes
                .Where(s => s.IsActive)
                .OrderByDescending(s => s.Price)
                .Take(5)
                .Select(s => new { s.Brand, s.Name, s.Price })
                .ToListAsync();

            foreach (var shoe in expensiveShoes)
            {
                System.Console.WriteLine($"   {shoe.Brand} {shoe.Name} - ${shoe.Price:F2}");
            }

            System.Console.WriteLine("\n⏳ Pending Pull-Out Approvals:");
            var pendingApprovals = await context.StockPullOuts
                .Include(p => p.ShoeColorVariation.Shoe)
                .Where(p => p.Status == PullOutStatus.Pending)
                .CountAsync();
            System.Console.WriteLine($"   Total Pending: {pendingApprovals}");

            System.Console.WriteLine("\n📊 Inventory Statistics:");
            var totalModels = await context.Shoes.CountAsync(s => s.IsActive);
            var totalColors = await context.ShoeColorVariations.CountAsync(cv => cv.IsActive);
            var totalUnits = await context.ShoeColorVariations.Where(cv => cv.IsActive).SumAsync(cv => cv.StockQuantity);

            System.Console.WriteLine($"   Shoe Models: {totalModels}");
            System.Console.WriteLine($"   Color Variations: {totalColors}");
            System.Console.WriteLine($"   Total Stock Units: {totalUnits:N0}");

            System.Console.WriteLine("\n📦 Purchase Orders by Status:");
            var ordersByStatus = await context.PurchaseOrders
                .GroupBy(po => po.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToListAsync();

            foreach (var status in ordersByStatus)
            {
                System.Console.WriteLine($"   {status.Status}: {status.Count}");
            }

            System.Console.WriteLine();
        }
    }
}