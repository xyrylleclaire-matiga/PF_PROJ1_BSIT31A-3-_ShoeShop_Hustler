using ShoeShop.Services.DTOs;

namespace ShoeShop.Services.Interfaces
{
    public interface IInventoryService
    {
        Task<InventoryReportDto> GetInventoryReportAsync();
        Task<IEnumerable<StockAlertDto>> GetStockAlertsAsync();
        Task<bool> AdjustStockAsync(int colorVariationId, int quantity, string reason);
        Task<decimal> GetTotalInventoryValueAsync();
    }
}