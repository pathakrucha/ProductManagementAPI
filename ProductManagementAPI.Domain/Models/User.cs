using System.Collections.Generic;

namespace ProductManagementAPI.Domain.Models
{
    public class User
    {
        public string Username { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public string Role { get; set; } = "Admin";

        public List<RefreshToken> RefreshTokens { get; set; } = new();
    }
}