using System.Collections.Generic;
using System.Threading.Tasks;
using ShoeShop.Services.DTOs;

namespace ShoeShop.Services.Interfaces
{
    public interface ISupplierService
    {
        Task<IEnumerable<SupplierDto>> GetAllSuppliersAsync();
        Task<SupplierDto?> GetSupplierByIdAsync(int id);
        Task<SupplierDto> CreateSupplierAsync(CreateSupplierDto createDto);
        Task<SupplierDto?> UpdateSupplierAsync(int id, CreateSupplierDto updateDto);
        Task<bool> DeleteSupplierAsync(int id);
    }
}