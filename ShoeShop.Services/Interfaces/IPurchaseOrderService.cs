using ShoeShop.Repository.Enums;
using ShoeShop.Services.DTOs;

namespace ShoeShop.Services.Interfaces
{
    public interface IPurchaseOrderService
    {
        Task<IEnumerable<PurchaseOrderDto>> GetAllOrdersAsync();
        Task<PurchaseOrderDto?> GetOrderByIdAsync(int id);
        Task<PurchaseOrderDto> CreateOrderAsync(CreatePurchaseOrderDto createDto);
        Task<bool> UpdateOrderStatusAsync(int orderId, OrderStatus newStatus);
        Task<bool> DeleteOrderAsync(int id);
        Task<IEnumerable<PurchaseOrderDto>> GetOrdersBySupplierAsync(int supplierId);
        Task<IEnumerable<PurchaseOrderDto>> GetPendingOrdersAsync();
    }
}
