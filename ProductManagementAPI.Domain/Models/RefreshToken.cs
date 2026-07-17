namespace ProductManagementAPI.Domain.Models
{
    public class RefreshToken
    {
        public string Token { get; set; } = string.Empty;

        public DateTime Expires { get; set; }

        public DateTime Created { get; set; }

        public bool IsExpired => DateTime.UtcNow >= Expires;
    }
}