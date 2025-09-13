using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using AspNetApiProject.Models;
using AspNetApiProject.Services.Interfaces;

// #note
//we define service here
//BUT on program.cs we register it with <IUserService, UserService>
//because controllers just use Interface.. not service for easier testing. 
// // #end-note
namespace AspNetApiProject.Services
{
    public class UserService : IUserService
    {
        //DI
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<UserService> _logger;

        public UserService(UserManager<ApplicationUser> userManager, ILogger<UserService> logger)
        {
            _userManager = userManager;
            _logger = logger;
        }





        



        public async Task<IEnumerable<ApplicationUser>> GetAllUsersAsync()
        {
            try
            {
                return await _userManager.Users.ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching users");
                throw;
            }
        }

        public async Task<ApplicationUser> CreateUserAsync(ApplicationUser user, string password)
        {
            try
            {
                var result = await _userManager.CreateAsync(user, password);

                if (result.Succeeded)
                {
                    return user;
                }
                return null;
            }

            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating user");
                throw;
            }
        }
        public async Task<ApplicationUser> GetUserByIdAsync(Guid userId)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(userId.ToString());

                if (user == null)
                {
                    _logger.LogWarning($"User with ID {userId} not found.");
                    return null;
                }
                return user;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error occurred while fetching user with ID {userId}");
                throw;
            }
        }


    }
}