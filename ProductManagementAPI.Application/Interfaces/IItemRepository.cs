using ProductManagementAPI.Domain.Entities;

namespace ProductManagementAPI.Application.Interfaces
{
    public interface IItemRepository
    {
        Task<IEnumerable<Item>> GetAllAsync();

        Task<Item?> GetByIdAsync(int id);

        Task AddAsync(Item item);

        Task UpdateAsync(Item item);

        Task DeleteAsync(Item item);
    }
}