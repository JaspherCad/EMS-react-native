using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Authorization;
using AspNetApiProject.Services.Interfaces;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using AspNetApiProject.Models;

namespace AspNetApiProject.Hubs
{
    [Authorize]
    public class UserActivityHub : Hub
    {
        private readonly IUserSessionService _userSessionService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<UserActivityHub> _logger;

        // Static dictionary to track connected users and their connection IDs
        private static readonly Dictionary<Guid, HashSet<string>> UserConnections = new();
        private static readonly Dictionary<string, Guid> ConnectionToUser = new();

        public UserActivityHub(
            IUserSessionService userSessionService,
            UserManager<ApplicationUser> userManager,
            ILogger<UserActivityHub> logger)
        {
            _userSessionService = userSessionService;
            _userManager = userManager;
            _logger = logger;
        }

        public override async Task OnConnectedAsync()
        {
            try
            {
                var userId = GetUserId();
                if (userId == Guid.Empty)
                {
                    _logger.LogWarning("User connected without valid user ID");
                    await base.OnConnectedAsync();
                    return;
                }

                var connectionId = Context.ConnectionId;

                // Track the connection
                lock (UserConnections)
                {
                    if (!UserConnections.ContainsKey(userId))
                        UserConnections[userId] = new HashSet<string>();
                    
                    UserConnections[userId].Add(connectionId);
                    ConnectionToUser[connectionId] = userId;
                }

                // Update user session as active
                await _userSessionService.UpdateHeartbeatAsync(userId);

                // Get user info for broadcasting
                var user = await _userManager.FindByIdAsync(userId.ToString());
                if (user != null)
                {
                    var roles = await _userManager.GetRolesAsync(user);
                    
                    // Notify all clients that a user came online
                    await Clients.All.SendAsync("UserConnected", new
                    {
                        UserId = userId,
                        Email = user.Email,
                        FullName = user.FullName,
                        Roles = roles.ToList(),
                        ConnectionTime = DateTime.UtcNow
                    });

                    // Send current user count to all clients
                    await BroadcastUserCount();
                }

                _logger.LogInformation("User {UserId} connected with connection {ConnectionId}", userId, connectionId);
                await base.OnConnectedAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in OnConnectedAsync");
                await base.OnConnectedAsync();
            }
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            try
            {
                var connectionId = Context.ConnectionId;
                Guid userId = Guid.Empty;

                // Remove the connection and get user ID
                lock (UserConnections)
                {
                    if (ConnectionToUser.TryGetValue(connectionId, out userId))
                    {
                        ConnectionToUser.Remove(connectionId);
                        
                        if (UserConnections.ContainsKey(userId))
                        {
                            UserConnections[userId].Remove(connectionId);
                            
                            // If user has no more connections, they're offline
                            if (UserConnections[userId].Count == 0)
                            {
                                UserConnections.Remove(userId);
                            }
                        }
                    }
                }

                if (userId != Guid.Empty)
                {
                    // Check if user still has other connections
                    bool isStillOnline;
                    lock (UserConnections)
                    {
                        isStillOnline = UserConnections.ContainsKey(userId) && UserConnections[userId].Count > 0;
                    }

                    if (!isStillOnline)
                    {
                        // End the user session if no more connections
                        var activeSession = await _userSessionService.GetUserActiveSessionAsync(userId);
                        if (activeSession != null)
                        {
                            await _userSessionService.EndSessionAsync(activeSession.Id);
                        }

                        // Get user info for broadcasting
                        var user = await _userManager.FindByIdAsync(userId.ToString());
                        if (user != null)
                        {
                            // Notify all clients that a user went offline
                            await Clients.All.SendAsync("UserDisconnected", new
                            {
                                UserId = userId,
                                Email = user.Email,
                                FullName = user.FullName,
                                DisconnectionTime = DateTime.UtcNow
                            });

                            // Send updated user count to all clients
                            await BroadcastUserCount();
                        }
                    }
                }

                _logger.LogInformation("Connection {ConnectionId} disconnected for user {UserId}", connectionId, userId);
                await base.OnDisconnectedAsync(exception);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in OnDisconnectedAsync");
                await base.OnDisconnectedAsync(exception);
            }
        }

        // Client can call this to update their status (Active, Idle, Busy)
        public async Task UpdateStatus(string status)
        {
            try
            {
                var userId = GetUserId();
                if (userId == Guid.Empty) return;

                // Update the session status
                await _userSessionService.UpdateHeartbeatAsync(userId);

                var user = await _userManager.FindByIdAsync(userId.ToString());
                if (user != null)
                {
                    // Broadcast status update to all clients
                    await Clients.All.SendAsync("UserStatusChanged", new
                    {
                        UserId = userId,
                        Email = user.Email,
                        FullName = user.FullName,
                        Status = status,
                        Timestamp = DateTime.UtcNow
                    });
                }

                _logger.LogInformation("User {UserId} updated status to {Status}", userId, status);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user status: {Error}", ex.Message);
            }
        }

        // Get list of currently connected users
        public async Task GetConnectedUsers()
        {
            try
            {
                var activeSessions = await _userSessionService.GetActiveUsersAsync();
                var connectedUserIds = new HashSet<Guid>();
                
                lock (UserConnections)
                {
                    connectedUserIds = UserConnections.Keys.ToHashSet();
                }

                var connectedUsers = new List<object>();
                
                foreach (var session in activeSessions)
                {
                    if (session.User != null && connectedUserIds.Contains(session.UserId))
                    {
                        var roles = await _userManager.GetRolesAsync(session.User);
                        connectedUsers.Add(new
                        {
                            UserId = session.UserId,
                            Email = session.User.Email,
                            FullName = session.User.FullName,
                            Status = session.Status,
                            LoginTime = session.LoginTime,
                            LastActivity = session.LastActivity,
                            Roles = roles.ToList()
                        });
                    }
                }

                // Send to the requesting client
                await Clients.Caller.SendAsync("ConnectedUsersList", connectedUsers);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting connected users");
            }
        }

        // Broadcast current user count to all connected clients
        private async Task BroadcastUserCount()
        {
            int userCount;
            lock (UserConnections)
            {
                userCount = UserConnections.Count;
            }

            await Clients.All.SendAsync("UserCountUpdated", new
            {
                Count = userCount,
                Timestamp = DateTime.UtcNow
            });
        }

        // Helper method to get current user ID from JWT token
        private Guid GetUserId()
        {
            var userIdClaim = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return Guid.TryParse(userIdClaim, out var userId) ? userId : Guid.Empty;
        }

        // Static method to get current connected user count (can be called from other services)
        public static int GetConnectedUserCount()
        {
            lock (UserConnections)
            {
                return UserConnections.Count;
            }
        }

        // Static method to get connected users (can be called from other services)
        public static List<Guid> GetConnectedUserIds()
        {
            lock (UserConnections)
            {
                return UserConnections.Keys.ToList();
            }
        }
    }
}