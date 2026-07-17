using ProductManagementAPI.Domain.Entities;
using ProductManagementAPI.Application.Interfaces;

namespace ProductManagementAPI.Infrastructure.Identity
{
    public interface ITokenService
    {
        string GenerateToken(User user);

        RefreshToken GenerateRefreshToken();
    }
}