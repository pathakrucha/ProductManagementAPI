using ProductManagementAPI.Application.DTOs;

namespace ProductManagementAPI.Application.Interfaces
{
    public interface IItemService
    {
        Task<IEnumerable<ItemResponseDto>> GetAllAsync();

        Task<ItemResponseDto?> GetByIdAsync(int id);

        Task AddAsync(ItemRequestDto itemDto);

        Task UpdateAsync(int id, ItemRequestDto itemDto);

        Task DeleteAsync(int id);
    }
}