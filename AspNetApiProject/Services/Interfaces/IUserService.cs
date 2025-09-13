using AspNetApiProject.Models;
using AspNetApiProject.DTO;  // Add this
using System.Collections.Generic;
namespace AspNetApiProject.Services.Interfaces
{
    public interface IUserService
    {
        Task<IEnumerable<ApplicationUser>> GetAllUsersAsync();
        Task<ApplicationUser> GetUserByIdAsync(Guid userId);
        Task<ApplicationUser> CreateUserAsync(ApplicationUser user, string password);
        // Task UpdateUserAsync(ApplicationUser user);
        // Task DeleteUserAsync(Guid userId);
    }

    public interface IAuthService
    {
        Task<AuthResponse> LoginAsync(LoginRequest request);
        Task<AuthResponse> RegisterAsync(RegisterRequest request);
        string GenerateToken(string userId, string email, string name, IList<string> roles = null);
    }
}