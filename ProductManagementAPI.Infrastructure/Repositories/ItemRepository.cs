using Microsoft.EntityFrameworkCore;
using ProductManagementAPI.Application.Interfaces;
using ProductManagementAPI.Domain.Entities;
using ProductManagementAPI.Infrastructure.Data;

namespace ProductManagementAPI.Infrastructure.Repositories
{
    public class ItemRepository : IItemRepository
    {
        private readonly ApplicationDbContext _context;

        public ItemRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Item>> GetAllAsync()
        {
            return await _context.Items
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Item?> GetByIdAsync(int id)
        {
            return await _context.Items.FindAsync(id);
        }

        public async Task AddAsync(Item item)
        {
            await _context.Items.AddAsync(item);
        }

        public Task UpdateAsync(Item item)
        {
            _context.Items.Update(item);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(Item item)
        {
            _context.Items.Remove(item);
            return Task.CompletedTask;
        }
    }
}