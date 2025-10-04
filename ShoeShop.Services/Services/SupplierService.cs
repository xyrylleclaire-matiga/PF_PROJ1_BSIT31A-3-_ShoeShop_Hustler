using ShoeShop.Repository.Data;
using ShoeShop.Repository.Entities;
using ShoeShop.Services.DTOs;
using ShoeShop.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq; // Added for Sum()

namespace ShoeShop.Services.Services
{
    public class SupplierService : ISupplierService
    {
        private readonly ShoeShopDbContext _context;

        public SupplierService(ShoeShopDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<SupplierDto>> GetAllSuppliersAsync()
        {
            var suppliers = await _context.Suppliers
                .Include(s => s.Shoes)
                    .ThenInclude(shoe => shoe.ColorVariations) // Include ColorVariations para sa Stock calculation
                .ToListAsync();

            return suppliers.Select(s => MapToDto(s));
        }

        // FIX: Changed return type to SupplierDto? to match interface (Fixes CS8613)
        public async Task<SupplierDto?> GetSupplierByIdAsync(int id)
        {
            var supplier = await _context.Suppliers
                .Include(s => s.Shoes)
                    .ThenInclude(shoe => shoe.ColorVariations)
                .FirstOrDefaultAsync(s => s.Id == id);

            // FIX: Already returns null correctly
            return supplier != null ? MapToDto(supplier) : null;
        }

        public async Task<SupplierDto> CreateSupplierAsync(CreateSupplierDto createDto)
        {
            var supplier = new Supplier
            {
                CompanyName = createDto.CompanyName,
                ContactPerson = createDto.ContactPerson,
                Email = createDto.Email,
                Phone = createDto.Phone,
                Address = createDto.Address
            };

            _context.Suppliers.Add(supplier);
            await _context.SaveChangesAsync();

            // FIX: Using ! to assert non-null return since a successful create operation should always return a DTO
            return (await GetSupplierByIdAsync(supplier.Id))!;
        }

        // FIX: Changed return type to SupplierDto? to match interface (Fixes CS8613)
        public async Task<SupplierDto?> UpdateSupplierAsync(int id, CreateSupplierDto updateDto)
        {
            var supplier = await _context.Suppliers.FindAsync(id);
            // FIX: Returns null directly, now that the signature is correct (Fixes CS8603)
            if (supplier == null) return null;

            supplier.CompanyName = updateDto.CompanyName;
            supplier.ContactPerson = updateDto.ContactPerson;
            supplier.Email = updateDto.Email;
            supplier.Phone = updateDto.Phone;
            supplier.Address = updateDto.Address;

            await _context.SaveChangesAsync();
            return await GetSupplierByIdAsync(supplier.Id);
        }

        public async Task<bool> DeleteSupplierAsync(int id)
        {
            var supplier = await _context.Suppliers.FindAsync(id);
            if (supplier == null) return false;

            _context.Suppliers.Remove(supplier);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<ShoeDto>> GetShoesBySupplierId(int supplierId)
        {
            var shoes = await _context.Shoes
                .Include(s => s.Supplier)
                .Include(s => s.ColorVariations)
                .Where(s => s.SupplierId == supplierId)
                .ToListAsync();

            return shoes.Select(s => new ShoeDto
            {
                Id = s.Id,
                Brand = s.Brand,
                // FIX: Changed s.Model to s.Name (Fixes CS1061)
                Model = s.Name,
                Price = s.Price,
                // FIX: Changed s.StockQuantity to calculation (Fixes CS1061)
                StockQuantity = s.ColorVariations.Sum(cv => cv.StockQuantity),
                Description = s.Description,
                SupplierId = s.SupplierId,
                SupplierName = s.Supplier?.CompanyName
            });
        }

        private SupplierDto MapToDto(Supplier supplier)
        {
            // Map the collection of Shoes to DTOs
            var suppliedShoes = supplier.Shoes?.Select(s => new ShoeDto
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

                // Mapping properties used in the service logic (CS0117/CS1061)
                Model = s.Name,
                StockQuantity = s.ColorVariations.Sum(cv => cv.StockQuantity),
                SupplierId = s.SupplierId,
                SupplierName = supplier.CompanyName,

                // Assuming ShoeColorVariationDto exists and is mapped elsewhere/not needed here
                ColorVariations = new List<ShoeColorVariationDto>()
            }).ToList() ?? new List<ShoeDto>();

            return new SupplierDto
            {
                Id = supplier.Id,
                CompanyName = supplier.CompanyName,
                // Using null-coalescing for string properties to avoid CS8601 warnings
                ContactPerson = supplier.ContactPerson ?? string.Empty,
                Email = supplier.Email ?? string.Empty,
                Phone = supplier.Phone ?? string.Empty,
                Address = supplier.Address,
                TotalPurchaseOrders = supplier.PurchaseOrders?.Count ?? 0, // Assuming PurchaseOrders exists

                // FIX: Added and mapped properties needed in SupplierDto (CS0117)
                TotalShoeSupplied = suppliedShoes.Count,
                SuppliedShoes = suppliedShoes
            };
        }
    }
}