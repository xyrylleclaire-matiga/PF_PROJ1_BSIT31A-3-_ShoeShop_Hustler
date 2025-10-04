using Microsoft.EntityFrameworkCore;
using ShoeShop.Repository.Data;
using ShoeShop.Repository.Entities;
using ShoeShop.Services.DTOs;
using ShoeShop.Services.Interfaces;
using System.ComponentModel;

namespace ShoeShop.Services.Services
{
    public class ShoeColorVariationService : IShoeColorVariationService
    {
        private readonly ShoeShopDbContext _context;

        public ShoeColorVariationService(ShoeShopDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ShoeColorVariationDto>> GetAllColorVariationsAsync()
        {
            var variations = await _context.ShoeColorVariations
                .Include(cv => cv.Shoe)
                .ToListAsync();

            return variations.Select(cv => MapToDto(cv));
        }

        public async Task<IEnumerable<ShoeColorVariationDto>> GetColorVariationsByShoeIdAsync(int shoeId)
        {
            var variations = await _context.ShoeColorVariations
                .Include(cv => cv.Shoe)
                .Where(cv => cv.ShoeId == shoeId)
                .ToListAsync();

            return variations.Select(cv => MapToDto(cv));
        }

        public async Task<ShoeColorVariationDto?> GetColorVariationByIdAsync(int id)
        {
            var variation = await _context.ShoeColorVariations
                .Include(cv => cv.Shoe)
                .FirstOrDefaultAsync(cv => cv.Id == id);

            return variation != null ? MapToDto(variation) : null;
        }

        public async Task<ShoeColorVariationDto> CreateColorVariationAsync(CreateColorVariationDto createDto)
        {
            var variation = new ShoeColorVariation
            {
                ShoeId = createDto.ShoeId,
                ColorName = createDto.ColorName,
                HexCode = createDto.HexCode,
                StockQuantity = createDto.StockQuantity,
                ReorderLevel = createDto.ReorderLevel,
                IsActive = true
            };

            _context.ShoeColorVariations.Add(variation);
            await _context.SaveChangesAsync();

            return (await GetColorVariationByIdAsync(variation.Id))!;
        }

        public async Task<ShoeColorVariationDto?> UpdateColorVariationAsync(int id, CreateColorVariationDto updateDto)
        {
            var variation = await _context.ShoeColorVariations.FindAsync(id);
            if (variation == null) return null;

            variation.ColorName = updateDto.ColorName;
            variation.HexCode = updateDto.HexCode;
            variation.StockQuantity = updateDto.StockQuantity;
            variation.ReorderLevel = updateDto.ReorderLevel;

            await _context.SaveChangesAsync();
            return await GetColorVariationByIdAsync(variation.Id);
        }

        public async Task<bool> DeleteColorVariationAsync(int id)
        {
            var variation = await _context.ShoeColorVariations.FindAsync(id);
            if (variation == null) return false;

            variation.IsActive = false;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateStockAsync(int colorVariationId, int quantity)
        {
            var variation = await _context.ShoeColorVariations.FindAsync(colorVariationId);
            if (variation == null) return false;

            variation.StockQuantity += quantity;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<ShoeColorVariationDto>> GetLowStockVariationsAsync()
        {
            var variations = await _context.ShoeColorVariations
                .Include(cv => cv.Shoe)
                .Where(cv => cv.IsActive && cv.StockQuantity <= cv.ReorderLevel)
                .ToListAsync();

            return variations.Select(cv => MapToDto(cv));
        }

        private ShoeColorVariationDto MapToDto(ShoeColorVariation variation)
        {
            return new ShoeColorVariationDto
            {
                Id = variation.Id,
                ShoeId = variation.ShoeId,
                ShoeName = variation.Shoe?.Name,
                ColorName = variation.ColorName,
                HexCode = variation.HexCode,
                StockQuantity = variation.StockQuantity,
                ReorderLevel = variation.ReorderLevel,
                IsActive = variation.IsActive
            };
        }
    }
}
