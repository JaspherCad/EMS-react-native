using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AspNetApiProject.Services.Interfaces;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using AspNetApiProject.Models;
using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Authorization;

namespace AspNetApiProject.Hubs
{
    [Authorize]
    public class DispatchesHub : Hub
    {
        private readonly IDispatchService _dispatchService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<DispatchesHub> _logger;

        public DispatchesHub(
            IDispatchService dispatchService,
            UserManager<ApplicationUser> userManager,
            ILogger<DispatchesHub> logger)
        {
            _dispatchService = dispatchService;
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
                    _logger.LogWarning("User connected to DispatchesHub without valid user ID");
                    await base.OnConnectedAsync();
                    return;
                }

                var user = await _userManager.FindByIdAsync(userId.ToString());
                if (user != null)
                {
                    var roles = await _userManager.GetRolesAsync(user);
                    
                    // Join role-specific groups
                    foreach (var role in roles)
                    {
                        await Groups.AddToGroupAsync(Context.ConnectionId, $"Role_{role}");
                    }

                    // Send current dispatches to the newly connected user
                    await SendCurrentDispatches();
                }

                _logger.LogInformation("User {UserId} connected to DispatchesHub", userId);
                await base.OnConnectedAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in DispatchesHub OnConnectedAsync");
                await base.OnConnectedAsync();
            }
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            try
            {
                var userId = GetUserId();
                if (userId != Guid.Empty)
                {
                    var user = await _userManager.FindByIdAsync(userId.ToString());
                    if (user != null)
                    {
                        var roles = await _userManager.GetRolesAsync(user);
                        
                        // Remove from role-specific groups
                        foreach (var role in roles)
                        {
                            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"Role_{role}");
                        }
                    }
                }

                _logger.LogInformation("User {UserId} disconnected from DispatchesHub", userId);
                await base.OnDisconnectedAsync(exception);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in DispatchesHub OnDisconnectedAsync");
                await base.OnDisconnectedAsync(exception);
            }
        }

        // Client can call this to get current dispatches
        public async Task GetDispatches(DispatchStatus? status = null, string? severity = null)
        {
            try
            {
                var dispatches = await _dispatchService.GetDispatchesV2Async(status, severity);
                await Clients.Caller.SendAsync("DispatchesList", dispatches);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting dispatches for client");
                await Clients.Caller.SendAsync("Error", "Failed to get dispatches");
            }
        }

        // Client can call this to update dispatch status
        public async Task UpdateDispatchStatus(int dispatchId, DispatchStatus status, string? notes = null)
        {
            try
            {
                var userId = GetUserId();
                if (userId == Guid.Empty)
                {
                    await Clients.Caller.SendAsync("Error", "Invalid user");
                    return;
                }

                var success = await _dispatchService.UpdateDispatchStatusAsync(dispatchId, status, userId, notes);
                if (success)
                {
                    // Broadcast to all clients that dispatch was updated
                    await BroadcastDispatchUpdate(dispatchId, status, userId);
                }
                else
                {
                    await Clients.Caller.SendAsync("Error", "Failed to update dispatch status");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating dispatch status");
                await Clients.Caller.SendAsync("Error", "Failed to update dispatch status");
            }
        }

        // Send current dispatches to caller
        private async Task SendCurrentDispatches()
        {
            try
            {
                var dispatches = await _dispatchService.GetDispatchesV2Async();
                await Clients.Caller.SendAsync("DispatchesList", dispatches);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending current dispatches");
            }
        }

        // Broadcast dispatch update to all clients
        private async Task BroadcastDispatchUpdate(int dispatchId, DispatchStatus status, Guid updatedBy)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(updatedBy.ToString());
                var updateInfo = new
                {
                    DispatchId = dispatchId,
                    Status = status,
                    UpdatedAt = DateTime.UtcNow,
                    UpdatedBy = user?.FullName ?? user?.Email ?? "Unknown"
                };

                // Send to all connected clients
                await Clients.All.SendAsync("DispatchStatusUpdated", updateInfo);

                // Refresh the dispatches list for all clients
                var dispatches = await _dispatchService.GetDispatchesV2Async();
                await Clients.All.SendAsync("DispatchesList", dispatches);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error broadcasting dispatch update");
            }
        }

        // Method to be called from service when new dispatch is created
        public static async Task BroadcastNewDispatch(IHubContext<DispatchesHub> hubContext, int dispatchId, IDispatchService dispatchService)
        {
            try
            {
                // Get updated dispatches list
                var dispatches = await dispatchService.GetDispatchesV2Async();
                
                // Broadcast to all clients
                await hubContext.Clients.All.SendAsync("NewDispatchCreated", new { DispatchId = dispatchId });
                await hubContext.Clients.All.SendAsync("DispatchesList", dispatches);
            }
            catch (Exception ex)
            {
                // Log error but don't throw to avoid breaking the original operation
                Console.WriteLine($"Error broadcasting new dispatch: {ex.Message}");
            }
        }

        // Helper method to get current user ID from JWT token
        private Guid GetUserId()
        {
            var userIdClaim = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return Guid.TryParse(userIdClaim, out var userId) ? userId : Guid.Empty;
        }
    }
}