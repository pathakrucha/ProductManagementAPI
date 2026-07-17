using ProductManagementAPI.Domain.Entities;

namespace ProductManagementAPI.Application.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByUsernameAsync(string username);

        Task<User?> GetByIdAsync(int id);

        Task<User?> GetByRefreshTokenAsync(string refreshToken);

        Task AddAsync(User user);

        Task UpdateAsync(User user);

        Task SaveChangesAsync();
    }
}