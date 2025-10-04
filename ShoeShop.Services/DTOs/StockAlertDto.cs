using System.ComponentModel;

namespace ShoeShop.Services.DTOs
{
    public class StockAlertDto
    {
        public int ShoeColorVariationId { get; set; }
        public string ShoeName { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;
        public string ColorName { get; set; } = string.Empty;
        public int CurrentStock { get; set; }
        public int ReorderLevel { get; set; }
        public string AlertLevel { get; set; } = string.Empty;
        public DateTime AlertDate { get; set; }
        public int QuantityNeeded => Math.Max(0, ReorderLevel - CurrentStock);
    }

    public class InventoryReportDto
    {
        public int TotalShoeModels { get; set; }
        public int TotalColorVariations { get; set; }
        public int TotalStock { get; set; }
        public decimal TotalInventoryValue { get; set; }
        public int LowStockCount { get; set; }
        public List<StockAlertDto> LowStockItems { get; set; } = new List<StockAlertDto>();
        public List<ShoeDto> ActiveShoes { get; set; } = new List<ShoeDto>();
    }
}
