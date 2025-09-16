using AspNetApiProject.Data;
using AspNetApiProject.Models;
using AspNetApiProject.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.SignalR;
using AspNetApiProject.Hubs;

namespace AspNetApiProject.Services
{
    public class UserSessionService : IUserSessionService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<UserSessionService> _logger;
        private readonly IHubContext<UserActivityHub> _hubContext;

        public UserSessionService(
            ApplicationDbContext context, 
            ILogger<UserSessionService> logger,
            IHubContext<UserActivityHub> hubContext)
        {
            _context = context;
            _logger = logger;
            _hubContext = hubContext;
        }

        public async Task<UserSession> CreateSessionAsync(Guid userId, string? deviceInfo = null, string? ipAddress = null)
        {
            try
            {
                // End any existing active sessions for this user
                var existingSession = await GetUserActiveSessionAsync(userId);
                if (existingSession != null)
                {
                    await EndSessionAsync(existingSession.Id);
                }

                var session = new UserSession
                {
                    UserId = userId,
                    LoginTime = DateTime.UtcNow,
                    LastActivity = DateTime.UtcNow,
                    Status = "Active",
                    DeviceInfo = deviceInfo,
                    IpAddress = ipAddress
                };

                _context.UserSessions.Add(session);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Created session {SessionId} for user {UserId}", session.Id, userId);
                return session;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating session for user {UserId}", userId);
                throw;
            }
        }

        public async Task<bool> EndSessionAsync(Guid sessionId)
        {
            try
            {
                var session = await _context.UserSessions.FindAsync(sessionId);
                if (session == null) return false;

                session.LogoutTime = DateTime.UtcNow;
                session.Status = "Offline";

                await _context.SaveChangesAsync();
                _logger.LogInformation("Ended session {SessionId}", sessionId);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error ending session {SessionId}", sessionId);
                return false;
            }
        }

        public async Task<bool> UpdateHeartbeatAsync(Guid userId)
        {
            try
            {
                var session = await _context.UserSessions
                    .Where(s => s.UserId == userId && s.LogoutTime == null)
                    .OrderByDescending(s => s.LoginTime)
                    .FirstOrDefaultAsync();

                if (session == null) return false;

                session.LastActivity = DateTime.UtcNow;
                session.Status = "Active";

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating heartbeat for user {UserId}", userId);
                return false;
            }
        }

        public async Task<IEnumerable<UserSession>> GetActiveUsersAsync()
        {
            try
            {
                var cutoffTime = DateTime.UtcNow.AddMinutes(-30); // Consider inactive after 30 minutes
                
                // Get connected user IDs from SignalR hub
                var connectedUserIds = UserActivityHub.GetConnectedUserIds();

                return await _context.UserSessions
                    .Include(s => s.User)
                    .Where(s => s.LogoutTime == null 
                             && s.LastActivity > cutoffTime
                             && connectedUserIds.Contains(s.UserId)) // Only return SignalR connected users
                    .OrderByDescending(s => s.LastActivity)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting active users");
                return new List<UserSession>();
            }
        }

        public async Task<UserSession?> GetUserActiveSessionAsync(Guid userId)
        {
            try
            {
                return await _context.UserSessions
                    .Where(s => s.UserId == userId && s.LogoutTime == null)
                    .OrderByDescending(s => s.LoginTime)
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting active session for user {UserId}", userId);
                return null;
            }
        }

        public async Task<bool> CleanupExpiredSessionsAsync()
        {
            try
            {
                var expiredTime = DateTime.UtcNow.AddHours(-24); // Mark as expired after 24 hours
                
                var expiredSessions = await _context.UserSessions
                    .Where(s => s.LogoutTime == null && s.LastActivity < expiredTime)
                    .ToListAsync();

                foreach (var session in expiredSessions)
                {
                    session.LogoutTime = DateTime.UtcNow;
                    session.Status = "Expired";
                }

                await _context.SaveChangesAsync();
                _logger.LogInformation("Cleaned up {Count} expired sessions", expiredSessions.Count);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cleaning up expired sessions");
                return false;
            }
        }

        public async Task<int> GetActiveUserCountAsync()
        {
            try
            {
                // Return count directly from SignalR hub for real-time accuracy
                return UserActivityHub.GetConnectedUserCount();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting active user count");
                return 0;
            }
        }

        public async Task<IEnumerable<UserSession>> GetUserSessionHistoryAsync(Guid userId, int limit = 10)
        {
            try
            {
                return await _context.UserSessions
                    .Where(s => s.UserId == userId)
                    .OrderByDescending(s => s.LoginTime)
                    .Take(limit)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting session history for user {UserId}", userId);
                return new List<UserSession>();
            }
        }
    }
}