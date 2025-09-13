using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using AspNetApiProject.Services.Interfaces;
using AspNetApiProject.DTO;
using AspNetApiProject.Models;

namespace AspNetApiProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DriverController : ControllerBase
    {
        private readonly IDispatchService _dispatchService;
        private readonly ILogger<DriverController> _logger;
        private readonly UserManager<ApplicationUser> _userManager;

        public DriverController(IDispatchService dispatchService, ILogger<DriverController> logger, UserManager<ApplicationUser> userManager)
        {
            _dispatchService = dispatchService;
            _logger = logger;
            _userManager = userManager;
        }

        /// <summary>
        /// Assigns a driver to a specific dispatch
        /// </summary>
        [HttpPost("assign-driver")]
        [Authorize(Roles = "Dispatcher,Admin")]
        public async Task<IActionResult> AssignDriverToDispatch([FromBody] AssignDriverRequest request)
        {
            try
            {
                // Get the current user ID as assignedBy
                var currentUser = await _userManager.GetUserAsync(User);
                if (currentUser == null)
                {
                    return Unauthorized(new { error = "Unable to identify current user" });
                }

                var result = await _dispatchService.AssignDriverToDispatchAsync(request.DispatchId, request.DriverId, currentUser.Id);
                
                if (!result)
                {
                    return BadRequest(new { error = "Failed to assign driver" });
                }
                
                _logger.LogInformation("Driver {DriverId} assigned to dispatch {DispatchId}", 
                    request.DriverId, request.DispatchId);

                return Ok(new { message = "Driver assigned successfully" });
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning("Invalid driver assignment: {Message}", ex.Message);
                return BadRequest(new { error = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning("Driver assignment failed: {Message}", ex.Message);
                return Conflict(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to assign driver {DriverId} to dispatch {DispatchId}", 
                    request.DriverId, request.DispatchId);
                return StatusCode(500, new { error = "An error occurred while assigning the driver" });
            }
        }

        /// <summary>
        /// Updates the current location of a driver for a specific dispatch
        /// </summary>
        [HttpPatch("update-location")]
        [Authorize(Roles = "Driver,Admin")]
        public async Task<IActionResult> UpdateDriverLocation([FromBody] UpdateDriverLocationRequest request)
        {
            try
            {
                await _dispatchService.UpdateDriverLocationAsync(
                    request.DispatchId, 
                    request.Latitude, 
                    request.Longitude);

                _logger.LogInformation("Driver location updated for dispatch {DispatchId} to ({Lat}, {Lng})", 
                    request.DispatchId, request.Latitude, request.Longitude);

                return Ok(new { message = "Driver location updated successfully" });
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning("Invalid location update: {Message}", ex.Message);
                return BadRequest(new { error = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning("Location update failed: {Message}", ex.Message);
                return Conflict(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update driver location for dispatch {DispatchId}", 
                    request.DispatchId);
                return StatusCode(500, new { error = "An error occurred while updating the driver location" });
            }
        }

        /// <summary>
        /// Gets the current location of a driver for a specific dispatch
        /// </summary>
        [HttpGet("location/{dispatchId}")]
        [Authorize(Roles = "Dispatcher,Driver,Admin")]
        public async Task<IActionResult> GetDriverLocation(int dispatchId)
        {
            try
            {
                var location = await _dispatchService.GetDriverLocationAsync(dispatchId);
                
                if (location == null)
                {
                    return NotFound(new { error = "Driver location not found for this dispatch" });
                }

                return Ok(location);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning("Invalid driver location request: {Message}", ex.Message);
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get driver location for dispatch {DispatchId}", dispatchId);
                return StatusCode(500, new { error = "An error occurred while retrieving the driver location" });
            }
        }

        /// <summary>
        /// Gets all active driver locations for real-time tracking
        /// </summary>
        [HttpGet("all-locations")]
        [Authorize(Roles = "Dispatcher,Admin")]
        public async Task<IActionResult> GetAllActiveDriverLocations()
        {
            try
            {
                var locations = await _dispatchService.GetAllActiveDriverLocationsAsync();
                
                _logger.LogInformation("Retrieved {Count} active driver locations", locations.Count());

                return Ok(locations);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get all active driver locations");
                return StatusCode(500, new { error = "An error occurred while retrieving driver locations" });
            }
        }

        /// <summary>
        /// Removes driver assignment from a dispatch (unassigns driver)
        /// </summary>
        [HttpDelete("unassign/{dispatchId}")]
        [Authorize(Roles = "Dispatcher,Admin")]
        public async Task<IActionResult> UnassignDriver(int dispatchId)
        {
            try
            {
                await _dispatchService.UnassignDriverFromDispatchAsync(dispatchId);
                
                _logger.LogInformation("Driver unassigned from dispatch {DispatchId}", dispatchId);

                return Ok(new { message = "Driver unassigned successfully" });
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning("Invalid driver unassignment: {Message}", ex.Message);
                return BadRequest(new { error = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning("Driver unassignment failed: {Message}", ex.Message);
                return Conflict(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to unassign driver from dispatch {DispatchId}", dispatchId);
                return StatusCode(500, new { error = "An error occurred while unassigning the driver" });
            }
        }

        /// <summary>
        /// Gets dispatch history for a specific driver
        /// </summary>
        [HttpGet("history/{driverId}")]
        [Authorize(Roles = "Driver,Dispatcher,Admin")]
        public async Task<IActionResult> GetDriverDispatchHistory(Guid driverId)
        {
            try
            {
                var history = await _dispatchService.GetDriverDispatchHistoryAsync(driverId);
                
                _logger.LogInformation("Retrieved {Count} dispatch records for driver {DriverId}", 
                    history.Count(), driverId);

                return Ok(history);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning("Invalid driver history request: {Message}", ex.Message);
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get dispatch history for driver {DriverId}", driverId);
                return StatusCode(500, new { error = "An error occurred while retrieving driver history" });
            }
        }
    }
}
