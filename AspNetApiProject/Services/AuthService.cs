//#info JWT PART

using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AspNetApiProject.Models;
using AspNetApiProject.Services.Interfaces;
using AspNetApiProject.DTO;


namespace AspNetApiProject.Services
{
    public class AuthService : IAuthService //inside IUserSerivce
    {
        //usermaanger, signingmanager, jwtsettings, logger
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthService> _logger;
        private readonly IUserSessionService _userSessionService;

        public AuthService(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IConfiguration configuration,
            ILogger<AuthService> logger,
            IUserSessionService userSessionService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _configuration = configuration;
            _logger = logger;
            _userSessionService = userSessionService;
        }



        // Task<AuthResponse> LoginAsync(LoginRequest request);
        // Task<AuthResponse> RegisterAsync(RegisterRequest request);
        // string GenerateJwtToken(ApplicationUser user, IList<string> roles);


        //#note:
        /*
        1: define GenerateJwtToken

        2: login{
        var user = _userManager.FindByEmailAsync(request.Email);
        //check passowrd
        var result = SignInManager.CheckPasswordSignInAsync(user, request.Password);

        if (result.Succeeded)
        {
            var token = GenerateJwtToken(user, await _userManager.GetRolesAsync(user));
            return new AuthResponse { Token = token };
        }
        return new AuthResponse { Errors = new[] { "Invalid login attempt." } };
    }
         */
        //// #end-note


        public string GenerateToken(string userId, string email, string name, IList<string> roles = null)
        {
            //put all possible user info into claims. we can decrypt this JWT later for frontend
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, userId),
                new Claim(ClaimTypes.Email, email),
                new Claim(ClaimTypes.Name, name),
                new Claim(ClaimTypes.MobilePhone, "09764926311"),

                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()) 
            };


            //loop roles array.
            if (roles != null)
            {
                foreach (var role in roles)
                {
                    claims.Add(new Claim(ClaimTypes.Role, role));
                }
            }

            // Get JWT settings from appsettings.json
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JwtSettings:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["JwtSettings:Issuer"],
                audience: _configuration["JwtSettings:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(Convert.ToInt32(_configuration["JwtSettings:ExpiryInMinutes"])),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }



        //create new user
        public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
        {
            try
            {
                // Check if user already exists
                var existingUser = await _userManager.FindByEmailAsync(request.Email);
                if (existingUser != null)
                {
                    throw new InvalidOperationException("A user with this email already exists");
                }

                var user = new ApplicationUser
                {
                    UserName = request.Email,
                    Email = request.Email,
                    FullName = request.FullName,
                    EmailConfirmed = true 
                    //no passwordLoginAsync
                };

                var result = await _userManager.CreateAsync(user, request.Password);
                if (result.Succeeded)
                {

                    // assign user role upon registration
                    await _userManager.AddToRoleAsync(user, request.UserRole);
                    
                    // Get roles for token generation
                    var roles = await _userManager.GetRolesAsync(user);
                    var token = GenerateToken(user.Id.ToString(), user.Email, user.FullName, roles);
                    
                    return new AuthResponse
                    {
                        Success = true,
                        Message = "Registration successful",
                        Token = token,
                        Email = user.Email,
                        FullName = user.FullName,
                        Errors = new List<string>()
                    };
                }
                else
                {
                    // Throw exception with Identity errors
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"Registration failed: {errors}");
                }
            }
            catch (InvalidOperationException)
            {
                // Re-throw business logic exceptions so controller can handle them
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while registering.");
                throw new InvalidOperationException("An unexpected error occurred during registration", ex);
            }
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest request)
        {
            try
            {
                _logger.LogInformation("Login attempt for email: {Email}", request.Email);

                //findByEmail -> signInManager.checkpasswordSinginasync -> generate token
                var user = await _userManager.FindByEmailAsync(request.Email);

                if (user == null)
                {
                    _logger.LogWarning("Login failed: User not found for email: {Email}", request.Email);
                    throw new UnauthorizedAccessException("Invalid email or password");
                }

                var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, false);
                if (result.Succeeded)
                {
                    var roles = await _userManager.GetRolesAsync(user);
                    var token = GenerateToken(user.Id.ToString(), user.Email, user.UserName, roles);
                    
                    // Create a new user session
                    await _userSessionService.CreateSessionAsync(user.Id, "Web App", null);
                    
                    _logger.LogInformation("Login successful for email: {Email}", request.Email);
                    
                    return new AuthResponse
                    {
                        Success = true,
                        Message = "Login successful",
                        Token = token,
                        Email = user.Email,
                        FullName = user.FullName,
                        Roles = roles.ToList(),
                        Errors = new List<string>()
                    };
                }

                _logger.LogWarning("Login failed: Invalid password for email: {Email}", request.Email);
                throw new UnauthorizedAccessException("Invalid email or password");
            }
            catch (UnauthorizedAccessException ex)
            {
                throw ex;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while logging in for email: {Email}", request.Email);
                // Only catch unexpected exceptions, not auth exceptions
                throw new InvalidOperationException("An unexpected error occurred during login", ex);
            }
        }

        public string GenerateJwtToken(ApplicationUser user, IList<string> roles)
        {
            // Just delegate to the simpler GenerateToken method
            return GenerateToken(user.Id.ToString(), user.Email ?? "", user.FullName ?? "");
        }


    }
}