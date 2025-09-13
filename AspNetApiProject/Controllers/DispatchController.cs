using AspNetApiProject.DTO;
using AspNetApiProject.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AspNetApiProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DispatchController : ControllerBase
    {
        private readonly IDispatchService _dispatchService;
        private readonly ILogger<DispatchController> _logger;

        public DispatchController(IDispatchService dispatchService, ILogger<DispatchController> logger)
        {
            _dispatchService = dispatchService;
            _logger = logger;
        }

        [HttpPost("create")]
        public async Task<ActionResult<DispatchResponse>> CreateDispatch([FromBody] DispatchRequest request)
        {
            try //validate input -> call service return response
            {


                // Validate input parameters returns (lists of errors)
                var validationErrors = ValidateDispatchRequest(request);
                if (validationErrors.Any())
                {
                    return BadRequest(new DispatchResponse
                    {
                        Success = false,
                        Message = "Validation failed",
                        Errors = validationErrors
                    });
                }

                //getch current user ID from JWT token
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier); //STRING
                var userId = Guid.Parse(userIdClaim.Value); //STRING TO GUID
                // if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
                // {
                //     return Unauthorized(new DispatchResponse
                //     {
                //         Success = false,
                //         Message = "Invalid user token",
                //         Errors = new List<string> { "User not authenticated" }
                //     });
                // }

                _logger.LogInformation("Creating dispatch request for user {UserId} at location ({Lat}, {Lng})",
                    userId, request.Latitude, request.Longitude);

                var result = await _dispatchService.CreateDispatchAsync(request, userId);

                if (result.Success)
                {
                    return Ok(result);
                }
                else
                {
                    return BadRequest(result);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in CreateDispatch endpoint");
                return StatusCode(500, new DispatchResponse
                {
                    Success = false,
                    Message = "Internal server error",
                    Errors = new List<string> { "An unexpected error occurred" }
                });
            }
        }

        [HttpGet("hospital/all")]
        [AllowAnonymous]
        public async Task<ActionResult<HospitalInfo>> GetAllHospital()
        {
            try
            {
                var result = await _dispatchService.GetAllHospitalAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error testing ML service");
                return StatusCode(500, new { success = false, message = "Internal server error" });
            }


        }



        [HttpGet("emsbase/all")]
        [AllowAnonymous]
        public async Task<ActionResult<EmsBaseInfo>> GetAllDispatchByAllBaseAsyncEndPoint()
        {
            try
            {
                var result = await _dispatchService.GetAllDispatchByAllBaseAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error testing ML service");
                return StatusCode(500, new { success = false, message = "Internal server error" });
            }


        }





        [HttpPost("predict-only")]
        public async Task<ActionResult<DispatchResponse>> RecommendDispatch([FromBody] DispatchRequest request)
        {
            try //validate input -> call service return response
            {


                // Validate input parameters returns (lists of errors)
                var validationErrors = ValidateDispatchRequest(request);
                if (validationErrors.Any())
                {
                    return BadRequest(new DispatchResponse
                    {
                        Success = false,
                        Message = "Validation failed",
                        Errors = validationErrors
                    });
                }

                //getch current user ID from JWT token
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier); //STRING
                var userId = Guid.Parse(userIdClaim.Value); //STRING TO GUID
                // if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
                // {
                //     return Unauthorized(new DispatchResponse
                //     {
                //         Success = false,
                //         Message = "Invalid user token",
                //         Errors = new List<string> { "User not authenticated" }
                //     });
                // }

                _logger.LogInformation("Creating dispatch request for user {UserId} at location ({Lat}, {Lng})",
                    userId, request.Latitude, request.Longitude);

                var result = await _dispatchService.RecommendDispatchAsync(request, userId);

                if (result.Success)
                {
                    return Ok(result);
                }
                else
                {
                    return BadRequest(result);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in CreateDispatch endpoint");
                return StatusCode(500, new DispatchResponse
                {
                    Success = false,
                    Message = "Internal server error",
                    Errors = new List<string> { "An unexpected error occurred" }
                });
            }
        }
        private List<string> ValidateDispatchRequest(DispatchRequest request)
        {
            var errors = new List<string>();

            // Validate coordinates (Marikina bounds based on your FastAPI)
            if (request.Latitude < 14.60 || request.Latitude > 14.68)
            {
                errors.Add("Latitude must be between 14.60 and 14.68 (Marikina area)");
            }

            if (request.Longitude < 121.07 || request.Longitude > 121.13)
            {
                errors.Add("Longitude must be between 121.07 and 121.13 (Marikina area)");
            }

            // Validate severity
            var validSeverities = new[] { "low", "medium", "high" };
            if (!validSeverities.Contains(request.Severity.ToLower()))
            {
                errors.Add($"Severity must be one of: {string.Join(", ", validSeverities)}");
            }

            // Validate condition
            var validConditions = new[]
            {
                "Minor injury", "Fever", "Laceration",
                "Fracture", "Moderate respiratory distress", "Abdominal pain",
                "Heart attack", "Major trauma", "Stroke"
            };
            if (!validConditions.Contains(request.Condition))
            {
                errors.Add($"Condition must be one of: {string.Join(", ", validConditions)}");
            }

            return errors;
        }


        [HttpPatch("{id}/status")]
        public async Task<ActionResult> UpdateDispatchStatus(int id, [FromBody] UpdateDispatchStatusRequest request)
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
                var userId = Guid.Parse(userIdClaim.Value);

                var result = await _dispatchService.UpdateDispatchStatusAsync(id, request.Status, userId, request.Notes);

                if (result)
                {
                    return Ok(new { success = true, message = "Dispatch status updated successfully" });
                }
                else
                {
                    return NotFound(new { success = false, message = "Dispatch not found" });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating dispatch status for dispatch {Id}", id);
                return StatusCode(500, new { success = false, message = "Internal server error" });
            }
        }

        [HttpGet("dispatches")]
        public async Task<ActionResult<DispatchListResponse>> GetDispatches(
            [FromQuery] Models.DispatchStatus? status = null,
            [FromQuery] string? severity = null,
            [FromQuery] DateTime? fromDate = null,
            [FromQuery] DateTime? toDate = null)
        {
            try
            {
                var result = await _dispatchService.GetDispatchesAsync(status, severity, fromDate, toDate);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting dispatches");
                return StatusCode(500, new { success = false, message = "Internal server error" });
            }
        }

        [HttpGet("dispatches/v2")]
        public async Task<ActionResult<DispatchListResponseV2Preferred>> GetDispatchesV2(
            [FromQuery] Models.DispatchStatus? status = null,
            [FromQuery] string? severity = null,
            [FromQuery] DateTime? fromDate = null,
            [FromQuery] DateTime? toDate = null)
        {
            try
            {
                var result = await _dispatchService.GetDispatchesV2Async(status, severity, fromDate, toDate);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting dispatches V2");
                return StatusCode(500, new { success = false, message = "Internal server error" });
            }
        }

        [HttpGet("dispatches/user/{userId}")]
        public async Task<ActionResult<DispatchListResponse>> GetDispatchesByUser(Guid userId)
        {
            try
            {
                var result = await _dispatchService.GetDispatchesByUserAsync(userId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting dispatches for user {UserId}", userId);
                return StatusCode(500, new { success = false, message = "Internal server error" });
            }
        }

        [HttpGet("reports/response-times")]
        public async Task<ActionResult<ResponseTimeReport>> GetResponseTimeReport(
            [FromQuery] DateTime? fromDate = null,
            [FromQuery] DateTime? toDate = null)
        {
            try
            {
                var from = fromDate ?? DateTime.UtcNow.AddDays(-30);
                var to = toDate ?? DateTime.UtcNow;

                var result = await _dispatchService.GetResponseTimeReportAsync(from, to);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting response time report");
                return StatusCode(500, new { success = false, message = "Internal server error" });
            }
        }

        [HttpGet("reports/hospital-utilization")]
        public async Task<ActionResult<HospitalUtilizationReport>> GetHospitalUtilizationReport(
            [FromQuery] DateTime? fromDate = null,
            [FromQuery] DateTime? toDate = null)
        {
            try
            {
                var from = fromDate ?? DateTime.UtcNow.AddDays(-30);
                var to = toDate ?? DateTime.UtcNow;

                var result = await _dispatchService.GetHospitalUtilizationReportAsync(from, to);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting hospital utilization report");
                return StatusCode(500, new { success = false, message = "Internal server error" });
            }
        }

        [HttpGet("reports/performance-metrics")]
        public async Task<ActionResult<PerformanceMetrics>> GetPerformanceMetrics(
            [FromQuery] DateTime? fromDate = null,
            [FromQuery] DateTime? toDate = null)
        {
            try
            {
                var from = fromDate ?? DateTime.UtcNow.AddDays(-30);
                var to = toDate ?? DateTime.UtcNow;

                var result = await _dispatchService.GetPerformanceMetricsAsync(from, to);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting performance metrics");
                return StatusCode(500, new { success = false, message = "Internal server error" });
            }
        }
    }
}
