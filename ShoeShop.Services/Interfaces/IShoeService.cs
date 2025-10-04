using ShoeShop.Services.DTOs;

namespace ShoeShop.Services.Interfaces
{
    public interface IShoeService
    {
        Task<IEnumerable<ShoeDto>> GetAllShoesAsync();
        Task<IEnumerable<ShoeDto>> GetActiveShoesAsync();
        Task<ShoeDto?> GetShoeByIdAsync(int id);
        Task<ShoeDto> CreateShoeAsync(CreateShoeDto createDto);
        Task<ShoeDto?> UpdateShoeAsync(UpdateShoeDto updateDto);
        Task<bool> DeleteShoeAsync(int id);
        Task<IEnumerable<ShoeDto>> SearchShoesAsync(string searchTerm);
        Task<IEnumerable<ShoeDto>> GetLowStockShoesAsync();
    }
}
