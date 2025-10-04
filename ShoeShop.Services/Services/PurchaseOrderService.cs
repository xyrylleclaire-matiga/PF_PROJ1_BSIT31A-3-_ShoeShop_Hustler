// PurchaseOrderService.cs (UPDATED)

using Microsoft.EntityFrameworkCore;
using ShoeShop.Repository.Data;
using ShoeShop.Repository.Entities;
using ShoeShop.Repository.Enums;
using ShoeShop.Services.DTOs;
using ShoeShop.Services.Interfaces;
using System.ComponentModel;

namespace ShoeShop.Services.Services
{
    public class PurchaseOrderService : IPurchaseOrderService
    {
        private readonly ShoeShopDbContext _context;

        public PurchaseOrderService(ShoeShopDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PurchaseOrderDto>> GetAllOrdersAsync()
        {
            var orders = await _context.PurchaseOrders
                .Include(po => po.Supplier)
                .Include(po => po.PurchaseOrderItems)
                    .ThenInclude(i => i.ShoeColorVariation)
                        .ThenInclude(cv => cv.Shoe)
                .ToListAsync();

            return orders.Select(o => MapToDto(o));
        }

        public async Task<PurchaseOrderDto?> GetOrderByIdAsync(int id)
        {
            var order = await _context.PurchaseOrders
                .Include(po => po.Supplier)
                .Include(po => po.PurchaseOrderItems)
                    .ThenInclude(i => i.ShoeColorVariation)
                        .ThenInclude(cv => cv.Shoe)
                .FirstOrDefaultAsync(po => po.Id == id);

            return order != null ? MapToDto(order) : null;
        }

        public async Task<PurchaseOrderDto> CreateOrderAsync(CreatePurchaseOrderDto createDto)
        {
            var order = new PurchaseOrder
            {
                OrderNumber = GenerateOrderNumber(),
                OrderDate = DateTime.Now,
                SupplierId = createDto.SupplierId,
                Status = OrderStatus.Pending,
                // Handled CS0266 by using null-coalescing (assuming ExpectedDeliveryDate is non-nullable in entity)
                ExpectedDeliveryDate = createDto.ExpectedDeliveryDate ?? DateTime.Now.AddDays(7),
                Notes = createDto.Notes,
                PurchaseOrderItems = createDto.Items.Select(i => new PurchaseOrderItem
                {
                    ShoeColorVariationId = i.ShoeColorVariationId,
                    // FIX: Changed 'Quantity' to 'QuantityOrdered' (CS0117)
                    QuantityOrdered = i.Quantity,
                    UnitCost = i.UnitCost
                }).ToList()
            };

            // FIX: Changed 'i.Quantity' to 'i.QuantityOrdered' (CS1061)
            order.TotalAmount = order.PurchaseOrderItems.Sum(i => i.QuantityOrdered * i.UnitCost);

            _context.PurchaseOrders.Add(order);
            await _context.SaveChangesAsync();

            return (await GetOrderByIdAsync(order.Id))!;
        }

        public async Task<bool> UpdateOrderStatusAsync(int orderId, OrderStatus newStatus)
        {
            var order = await _context.PurchaseOrders
                .Include(po => po.PurchaseOrderItems)
                    .ThenInclude(i => i.ShoeColorVariation)
                .FirstOrDefaultAsync(po => po.Id == orderId);

            if (order == null) return false;

            order.Status = newStatus;

            if (newStatus == OrderStatus.Received)
            {
                order.ActualDeliveryDate = DateTime.Now;

                foreach (var item in order.PurchaseOrderItems)
                {
                    if (item.ShoeColorVariation != null)
                    {
                        // FIX: Changed 'item.Quantity' to 'item.QuantityOrdered' (CS1061)
                        item.ShoeColorVariation.StockQuantity += item.QuantityOrdered;
                    }
                }
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteOrderAsync(int id)
        {
            var order = await _context.PurchaseOrders.FindAsync(id);
            if (order == null) return false;

            _context.PurchaseOrders.Remove(order);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<PurchaseOrderDto>> GetOrdersBySupplierAsync(int supplierId)
        {
            var orders = await _context.PurchaseOrders
                .Include(po => po.Supplier)
                .Include(po => po.PurchaseOrderItems)
                    .ThenInclude(i => i.ShoeColorVariation)
                        .ThenInclude(cv => cv.Shoe)
                .Where(po => po.SupplierId == supplierId)
                .ToListAsync();

            return orders.Select(o => MapToDto(o));
        }

        public async Task<IEnumerable<PurchaseOrderDto>> GetPendingOrdersAsync()
        {
            var orders = await _context.PurchaseOrders
                .Include(po => po.Supplier)
                .Include(po => po.PurchaseOrderItems)
                    .ThenInclude(i => i.ShoeColorVariation)
                        .ThenInclude(cv => cv.Shoe)
                .Where(po => po.Status == OrderStatus.Pending)
                .ToListAsync();

            return orders.Select(o => MapToDto(o));
        }

        private PurchaseOrderDto MapToDto(PurchaseOrder order)
        {
            return new PurchaseOrderDto
            {
                Id = order.Id,
                OrderNumber = order.OrderNumber,
                OrderDate = order.OrderDate,
                SupplierId = order.SupplierId,
                SupplierName = order.Supplier?.CompanyName,
                Status = order.Status,
                TotalAmount = order.TotalAmount,
                ExpectedDeliveryDate = order.ExpectedDeliveryDate,
                ActualDeliveryDate = order.ActualDeliveryDate,
                Notes = order.Notes,
                Items = order.PurchaseOrderItems?.Select(i => new PurchaseOrderItemDto
                {
                    Id = i.Id,
                    ShoeColorVariationId = i.ShoeColorVariationId,
                    ColorName = i.ShoeColorVariation?.ColorName,
                    ShoeName = i.ShoeColorVariation?.Shoe?.Name,
                    // FIX: Changed 'i.Quantity' to 'i.QuantityOrdered' (CS1061)
                    Quantity = i.QuantityOrdered,
                    UnitCost = i.UnitCost
                }).ToList() ?? new List<PurchaseOrderItemDto>()
            };
        }

        private string GenerateOrderNumber()
        {
            return $"PO-{DateTime.Now:yyyyMMdd}-{new Random().Next(1000, 9999)}";
        }
    }
}