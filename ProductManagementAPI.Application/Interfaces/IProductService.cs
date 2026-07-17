using ProductManagementAPI.Application.DTOs;

namespace ProductManagementAPI.Application.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<ProductResponseDto>> GetAllAsync();

        Task<ProductResponseDto?> GetByIdAsync(int id);

        Task AddAsync(ProductRequestDto productDto);

        Task UpdateAsync(int id, ProductRequestDto productDto);

        Task DeleteAsync(int id);
    }
}