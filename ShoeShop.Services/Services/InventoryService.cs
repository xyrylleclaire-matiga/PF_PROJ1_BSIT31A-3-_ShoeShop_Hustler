using Microsoft.EntityFrameworkCore;
using ShoeShop.Repository.Data;
using ShoeShop.Services.DTOs;
using ShoeShop.Services.Interfaces;
using System.ComponentModel;

namespace ShoeShop.Services.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly ShoeShopDbContext _context;

        public InventoryService(ShoeShopDbContext context)
        {
            _context = context;
        }

        public async Task<InventoryReportDto> GetInventoryReportAsync()
        {
            var shoes = await _context.Shoes
                .Include(s => s.ColorVariations)
                .Where(s => s.IsActive)
                .ToListAsync();

            var colorVariations = await _context.ShoeColorVariations
                .Include(cv => cv.Shoe)
                .Where(cv => cv.IsActive)
                .ToListAsync();

            var lowStockAlerts = await GetStockAlertsAsync();

            return new InventoryReportDto
            {
                TotalShoeModels = shoes.Count,
                TotalColorVariations = colorVariations.Count,
                TotalStock = colorVariations.Sum(cv => cv.StockQuantity),
                TotalInventoryValue = colorVariations.Sum(cv => cv.StockQuantity * (cv.Shoe?.Cost ?? 0)),
                LowStockCount = colorVariations.Count(cv => cv.StockQuantity <= cv.ReorderLevel),
                LowStockItems = lowStockAlerts.ToList(),
                ActiveShoes = shoes
                    .Select(s => new ShoeDto
                    {
                        Id = s.Id,
                        Name = s.Name,
                        Brand = s.Brand,
                        Cost = s.Cost,
                        Price = s.Price,
                        Description = s.Description,
                        ImageUrl = s.ImageUrl,
                        IsActive = s.IsActive,
                        CreatedDate = s.CreatedDate,
                        ColorVariations = s.ColorVariations.Select(cv => new ShoeColorVariationDto
                        {
                            Id = cv.Id,
                            ShoeId = cv.ShoeId,
                            ShoeName = s.Name,
                            ColorName = cv.ColorName,
                            HexCode = cv.HexCode,
                            StockQuantity = cv.StockQuantity,
                            ReorderLevel = cv.ReorderLevel,
                            IsActive = cv.IsActive
                        }).ToList()
                    })
                    .ToList()
            };
        }

        public async Task<IEnumerable<StockAlertDto>> GetStockAlertsAsync()
        {
            var variations = await _context.ShoeColorVariations
                .Include(cv => cv.Shoe)
                .Where(cv => cv.IsActive && cv.StockQuantity <= cv.ReorderLevel)
                .ToListAsync();

            var alerts = new List<StockAlertDto>();

            foreach (var variation in variations)
            {
                string alertLevel;
                // Updated logic for critical stock
                if (variation.StockQuantity == 0 || variation.StockQuantity < variation.ReorderLevel / 2)
                {
                    alertLevel = "Critical";
                }
                else if (variation.StockQuantity <= variation.ReorderLevel)
                {
                    alertLevel = "Low";
                }
                else
                {
                    continue; // Skip items not in low/critical stock
                }

                alerts.Add(new StockAlertDto
                {
                    ShoeColorVariationId = variation.Id,
                    ShoeName = variation.Shoe?.Name ?? "Unknown",
                    Brand = variation.Shoe?.Brand ?? "Unknown",
                    ColorName = variation.ColorName,
                    CurrentStock = variation.StockQuantity,
                    ReorderLevel = variation.ReorderLevel,
                    AlertLevel = alertLevel,
                    AlertDate = DateTime.Now
                });
            }

            return alerts.OrderBy(a => a.CurrentStock);
        }

        public async Task<bool> AdjustStockAsync(int colorVariationId, int quantity, string reason)
        {
            var variation = await _context.ShoeColorVariations.FindAsync(colorVariationId);

            if (variation == null) return false;

            variation.StockQuantity += quantity;

            // Optional: Log the adjustment
            // You can create a StockAdjustmentLog entity if needed

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<decimal> GetTotalInventoryValueAsync()
        {
            var colorVariations = await _context.ShoeColorVariations
                .Include(cv => cv.Shoe)
                .Where(cv => cv.IsActive)
                .ToListAsync();

            return colorVariations.Sum(cv => cv.StockQuantity * (cv.Shoe?.Cost ?? 0));
        }
    }
}

