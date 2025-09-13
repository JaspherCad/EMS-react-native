using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using AspNetApiProject.Services.Interfaces;
using AspNetApiProject.DTO;
using Microsoft.Extensions.Logging;

using System.Security.Claims;


namespace AspNetApiProject.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ILogger _logger;

        public AuthController(IAuthService authService, ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }


        [HttpGet("userStatus")]
        [Authorize]
        public IActionResult GetUserStatus()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier).ToString();
            var email = User.FindFirstValue(ClaimTypes.Email).ToString();
            var roles = User.FindAll(ClaimTypes.Role).Select(r => r.Value).ToList();

            return Ok(new { UserId = userId, Email = email, Roles = roles });
        }


        //login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            try
            {
                var result = await _authService.LoginAsync(request);
                return Ok(result);
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex, "Login failed for email: {Email}", request.Email);
                return Unauthorized(new 
                { 
                    success = false,
                    message = ex.Message,
                    errors = new[] { ex.Message }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while logging in.");
                return StatusCode(500, new 
                { 
                    success = false,
                    message = "Internal server error",
                    errors = new[] { "An unexpected error occurred. Please try again later." }
                });
            }
        }


        [Authorize(Roles = "Dispatcher")]
        [HttpGet("testAuth")]
        public async Task<IActionResult> TestAuthUsingJwtLogin()
        {
            //get jwt token from headers
            var token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
            if (string.IsNullOrEmpty(token))
            {
                return Unauthorized();
            }
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier).ToString();
            var role = User.FindFirstValue(ClaimTypes.Role); //Ilist<string> roles = null

            // Validate the token (you can use a service for this)

            return Ok(new { Message = $" {userId} Token is valid with role {role}" });
        }


        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            try
            {
                var result = await _authService.RegisterAsync(request);
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Registration failed for email: {Email}", request.Email);
                return BadRequest(new 
                { 
                    success = false,
                    message = ex.Message,
                    errors = new[] { ex.Message }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while registering.");
                return StatusCode(500, new 
                { 
                    success = false,
                    message = "Internal server error",
                    errors = new[] { "An unexpected error occurred. Please try again later." }
                });
            }
        }
    }
}