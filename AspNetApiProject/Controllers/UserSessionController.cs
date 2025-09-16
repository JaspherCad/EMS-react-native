using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using AspNetApiProject.Services.Interfaces;
using AspNetApiProject.DTO;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using AspNetApiProject.Models;

namespace AspNetApiProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UserSessionController : ControllerBase
    {
        private readonly IUserSessionService _userSessionService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<UserSessionController> _logger;

        public UserSessionController(
            IUserSessionService userSessionService, 
            UserManager<ApplicationUser> userManager,
            ILogger<UserSessionController> logger)
        {
            _userSessionService = userSessionService;
            _userManager = userManager;
            _logger = logger;
        }

        [HttpPost("heartbeat")]
        public async Task<IActionResult> SendHeartbeat([FromBody] HeartbeatRequest request)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (userId == null) return Unauthorized();

                var success = await _userSessionService.UpdateHeartbeatAsync(Guid.Parse(userId));
                
                if (success)
                {
                    return Ok(new { success = true, timestamp = DateTime.UtcNow });
                }
                else
                {
                    // If no active session exists, this might indicate the user needs to re-login
                    return Ok(new { success = false, message = "No active session found" });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing heartbeat");
                return StatusCode(500, new { success = false, message = "Internal server error" });
            }
        }

        [HttpGet("active-users")]
        public async Task<IActionResult> GetActiveUsers()
        {
            try
            {
                var activeSessions = await _userSessionService.GetActiveUsersAsync();
                var activeUsers = new List<ActiveUserResponse>();

                foreach (var session in activeSessions)
                {
                    var user = session.User;
                    if (user != null)
                    {
                        var roles = await _userManager.GetRolesAsync(user);
                        var minutesActive = (int)(DateTime.UtcNow - session.LoginTime).TotalMinutes;

                        activeUsers.Add(new ActiveUserResponse
                        {
                            UserId = user.Id,
                            Email = user.Email ?? "",
                            FullName = user.FullName ?? "",
                            Status = session.Status,
                            LoginTime = session.LoginTime,
                            LastActivity = session.LastActivity,
                            DeviceInfo = session.DeviceInfo,
                            MinutesActive = minutesActive,
                            Roles = roles.ToList()
                        });
                    }
                }

                var response = new ActiveUsersListResponse
                {
                    ActiveUsers = activeUsers,
                    TotalActiveUsers = activeUsers.Count,
                    Timestamp = DateTime.UtcNow
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting active users");
                return StatusCode(500, new { success = false, message = "Internal server error" });
            }
        }

        [HttpGet("activity-stats")]
        public async Task<IActionResult> GetActivityStats()
        {
            try
            {
                var activeSessions = await _userSessionService.GetActiveUsersAsync();
                var stats = new UserActivityStats
                {
                    TotalActiveUsers = activeSessions.Count()
                };

                foreach (var session in activeSessions)
                {
                    var user = session.User;
                    if (user != null)
                    {
                        var roles = await _userManager.GetRolesAsync(user);
                        
                        if (roles.Contains("Admin")) stats.AdminsOnline++;
                        if (roles.Contains("Dispatcher")) stats.DispatchersOnline++;
                        if (roles.Contains("EmsOperator")) stats.EmsOperatorsOnline++;
                        if (roles.Contains("Driver")) stats.DriversOnline++;
                    }
                }

                return Ok(stats);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting activity stats");
                return StatusCode(500, new { success = false, message = "Internal server error" });
            }
        }

        [HttpGet("my-sessions")]
        public async Task<IActionResult> GetMySessionHistory([FromQuery] int limit = 10)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (userId == null) return Unauthorized();

                var sessions = await _userSessionService.GetUserSessionHistoryAsync(Guid.Parse(userId), limit);
                var response = sessions.Select(s => new UserSessionResponse
                {
                    SessionId = s.Id,
                    LoginTime = s.LoginTime,
                    LogoutTime = s.LogoutTime,
                    LastActivity = s.LastActivity,
                    Status = s.Status,
                    DeviceInfo = s.DeviceInfo,
                    IpAddress = s.IpAddress,
                    DurationMinutes = s.LogoutTime.HasValue 
                        ? (int)(s.LogoutTime.Value - s.LoginTime).TotalMinutes
                        : (int)(DateTime.UtcNow - s.LoginTime).TotalMinutes
                }).ToList();

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user session history");
                return StatusCode(500, new { success = false, message = "Internal server error" });
            }
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (userId == null) return Unauthorized();

                var activeSession = await _userSessionService.GetUserActiveSessionAsync(Guid.Parse(userId));
                if (activeSession != null)
                {
                    await _userSessionService.EndSessionAsync(activeSession.Id);
                }

                return Ok(new { success = true, message = "Logged out successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during logout");
                return StatusCode(500, new { success = false, message = "Internal server error" });
            }
        }

        [HttpPost("cleanup-expired")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CleanupExpiredSessions()
        {
            try
            {
                var success = await _userSessionService.CleanupExpiredSessionsAsync();
                return Ok(new { success, message = "Expired sessions cleaned up" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cleaning up expired sessions");
                return StatusCode(500, new { success = false, message = "Internal server error" });
            }
        }
    }
}