using ShoeShop.Repository.Data;
using ShoeShop.Repository.Entities;
using ShoeShop.Services.DTOs;
using ShoeShop.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ShoeShop.Services.Services
{
    public class ShoeService : IShoeService
    {
        private readonly ShoeShopDbContext _context;

        public ShoeService(ShoeShopDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ShoeDto>> GetAllShoesAsync()
        {
            var shoes = await _context.Shoes
                .Include(s => s.ColorVariations)
                .ToListAsync();

            return shoes.Select(s => MapToDto(s));
        }

        public async Task<IEnumerable<ShoeDto>> GetActiveShoesAsync()
        {
            var shoes = await _context.Shoes
                .Include(s => s.ColorVariations)
                .Where(s => s.IsActive)
                .ToListAsync();

            return shoes.Select(s => MapToDto(s));
        }

        public async Task<ShoeDto?> GetShoeByIdAsync(int id)
        {
            var shoe = await _context.Shoes
                .Include(s => s.ColorVariations)
                .FirstOrDefaultAsync(s => s.Id == id);

            return shoe != null ? MapToDto(shoe) : null;
        }

        public async Task<ShoeDto> CreateShoeAsync(CreateShoeDto createDto)
        {
            var shoe = new Shoe
            {
                Name = createDto.Name,
                Brand = createDto.Brand,
                Cost = createDto.Cost,
                Price = createDto.Price,
                Description = createDto.Description,
                ImageUrl = createDto.ImageUrl,
                IsActive = true,
                CreatedDate = DateTime.Now
            };

            _context.Shoes.Add(shoe);
            await _context.SaveChangesAsync();

            return (await GetShoeByIdAsync(shoe.Id))!;
        }

        public async Task<ShoeDto?> UpdateShoeAsync(UpdateShoeDto updateDto)
        {
            var shoe = await _context.Shoes.FindAsync(updateDto.Id);
            if (shoe == null) return null;

            shoe.Name = updateDto.Name;
            shoe.Brand = updateDto.Brand;
            shoe.Cost = updateDto.Cost;
            shoe.Price = updateDto.Price;
            shoe.Description = updateDto.Description;
            shoe.ImageUrl = updateDto.ImageUrl;
            shoe.IsActive = updateDto.IsActive;

            await _context.SaveChangesAsync();
            return await GetShoeByIdAsync(shoe.Id);
        }

        public async Task<bool> DeleteShoeAsync(int id)
        {
            var shoe = await _context.Shoes.FindAsync(id);
            if (shoe == null) return false;

            shoe.IsActive = false;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<ShoeDto>> SearchShoesAsync(string searchTerm)
        {
            var shoes = await _context.Shoes
                .Include(s => s.ColorVariations)
                .Where(s => s.Name.Contains(searchTerm) || s.Brand.Contains(searchTerm))
                .ToListAsync();

            return shoes.Select(s => MapToDto(s));
        }

        public async Task<IEnumerable<ShoeDto>> GetLowStockShoesAsync()
        {
            var shoes = await _context.Shoes
                .Include(s => s.ColorVariations)
                .Where(s => s.IsActive && s.ColorVariations.Any(cv => cv.StockQuantity <= cv.ReorderLevel))
                .ToListAsync();

            return shoes.Select(s => MapToDto(s));
        }

        private ShoeDto MapToDto(Shoe shoe)
        {
            return new ShoeDto
            {
                Id = shoe.Id,
                Name = shoe.Name,
                Brand = shoe.Brand,
                Cost = shoe.Cost,
                Price = shoe.Price,
                Description = shoe.Description,
                ImageUrl = shoe.ImageUrl,
                IsActive = shoe.IsActive,
                CreatedDate = shoe.CreatedDate,
                ColorVariations = shoe.ColorVariations?.Select(cv => new ShoeColorVariationDto
                {
                    Id = cv.Id,
                    ShoeId = cv.ShoeId,
                    ShoeName = shoe.Name,
                    ColorName = cv.ColorName,
                    HexCode = cv.HexCode,
                    StockQuantity = cv.StockQuantity,
                    ReorderLevel = cv.ReorderLevel,
                    IsActive = cv.IsActive
                }).ToList() ?? new List<ShoeColorVariationDto>()
            };
        }
    }
}