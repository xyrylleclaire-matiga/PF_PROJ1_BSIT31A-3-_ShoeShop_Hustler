using ShoeShop.Services.DTOs;

namespace ShoeShop.Services.Interfaces
{
    public interface IShoeColorVariationService
    {
        Task<IEnumerable<ShoeColorVariationDto>> GetAllColorVariationsAsync();
        Task<IEnumerable<ShoeColorVariationDto>> GetColorVariationsByShoeIdAsync(int shoeId);
        Task<ShoeColorVariationDto?> GetColorVariationByIdAsync(int id);
        Task<ShoeColorVariationDto> CreateColorVariationAsync(CreateColorVariationDto createDto);
        Task<ShoeColorVariationDto?> UpdateColorVariationAsync(int id, CreateColorVariationDto updateDto);
        Task<bool> DeleteColorVariationAsync(int id);
        Task<bool> UpdateStockAsync(int colorVariationId, int quantity);
        Task<IEnumerable<ShoeColorVariationDto>> GetLowStockVariationsAsync();
    }
}