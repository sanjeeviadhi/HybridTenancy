// File: Application/Models/LoginResponse.cs
namespace HybridTenancy.Application.Models
{
    public class LoginResponse
    {
        public string Token { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
    }
}
