using AspNetApiProject.Models;

namespace AspNetApiProject.Services.Interfaces
{
    public interface IUserSessionService
    {
        Task<UserSession> CreateSessionAsync(Guid userId, string? deviceInfo = null, string? ipAddress = null);
        Task<bool> EndSessionAsync(Guid sessionId);
        Task<bool> UpdateHeartbeatAsync(Guid userId);
        Task<IEnumerable<UserSession>> GetActiveUsersAsync();
        Task<UserSession?> GetUserActiveSessionAsync(Guid userId);
        Task<bool> CleanupExpiredSessionsAsync();
        Task<int> GetActiveUserCountAsync();
        Task<IEnumerable<UserSession>> GetUserSessionHistoryAsync(Guid userId, int limit = 10);
    }
}